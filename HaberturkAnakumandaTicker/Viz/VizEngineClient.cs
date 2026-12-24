using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace HaberturkAnakumandaTicker.Viz
{
    /// <summary>Viz Engine'in "ERROR ..." cevabı ya da güvenlik kuralı ihlali.</summary>
    public class VizException : Exception
    {
        public VizException(string message) : base(message) { }
    }

    // Motorun komutu reddetmesi ile bağlantının kopması farklı durumlardır.
    internal sealed class VizCommandException : VizException
    {
        public VizCommandException(string message) : base(message) { }
    }

    /// <summary>
    /// Viz Engine komut istemcisi (TCP, "id komut\0" protokolü).
    ///
    /// GÜVENLİK KURALLARI:
    ///  1) Varsayılan hedef 127.0.0.1:6100. Başka hedef yalnızca App.config'teki "VizHosts"
    ///     izin listesinde yazılıysa ve bağlantı kapalıyken SetHost ile seçilebilir.
    ///     Liste boşsa / yoksa tek izinli hedef 127.0.0.1'dir.
    ///  2) Bağlantıdan sonra uç noktanın seçili hedef olduğu doğrulanır.
    ///  3) ReadOnly = true iken (varsayılan) sadece GET / VERSION komutları gider.
    ///  4) İçinde 127.0.0.1 dışında IPv4 adresi geçen komut hiçbir durumda gönderilmez.
    /// </summary>
    public sealed class VizEngineClient : IDisposable
    {
        public const string Loopback = "127.0.0.1";
        public const int Port = 6100;

        /// <summary>Seçili hedef engine. Varsayılan 127.0.0.1; yalnızca SetHost ile değişir.</summary>
        public string Host { get; private set; }

        public bool IsLocal
        {
            get { return Host == Loopback; }
        }

        /// <summary>
        /// İzinli hedefler: her zaman 127.0.0.1 + App.config appSettings "VizHosts" (virgülle ayrılmış IPv4).
        /// Geçersiz yazılmış adresler yok sayılır.
        /// </summary>
        public static System.Collections.Generic.List<string> AllowedHosts()
        {
            var list = new System.Collections.Generic.List<string> { Loopback };
            string raw = System.Configuration.ConfigurationManager.AppSettings["VizHosts"] ?? "";
            foreach (var part in raw.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            { 
                IPAddress a;
                if (!IPAddress.TryParse(part, out a) || a.AddressFamily != AddressFamily.InterNetwork ||
                    a.ToString() != part) continue;
                string s = a.ToString();
                if (IPAddress.IsLoopback(a)) s = Loopback;
                if (!list.Contains(s)) list.Add(s);
            }
            return list;
        }

        /// <summary>Hedef engine'i değiştirir. Bağlıyken ya da izin listesinde olmayan adresle çağrılamaz.</summary>
        public void SetHost(string host)
        {
            host = (host ?? "").Trim();
            lock (_lock)
            {
                if (host == Host) return;
                if (IsConnected)
                    throw new VizException("Hedef değiştirmeden önce bağlantıyı kesin.");
                if (!AllowedHosts().Contains(host))
                    throw new VizException("Güvenlik: " + host + " izinli hedefler arasında değil (App.config > VizHosts).");
                Host = host;
                ReadOnly = true;   // yeni hedefte yazma izni yeniden verilmeli
            }
        }

        private const int ConnectTimeoutMs = 2000;
        private const int ReadTimeoutMs = 5000;

        private static readonly Regex Ipv4Regex = new Regex(@"\b(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})\b", RegexOptions.Compiled);

        private readonly object _lock = new object();
        private TcpClient _client;
        private Stream _stream;
        private readonly bool _externalStream;
        private int _commandId;

        public VizEngineClient()
        {
            ReadOnly = true;
            Host = Loopback;
        }

        // Protokolü gerçek bir Engine'e bağlanmadan sınamak için.
        internal VizEngineClient(Stream stream) : this()
        {
            _externalStream = true;
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        /// <summary>true iken sadece okuma komutlarına izin verilir.</summary>
        public bool ReadOnly { get; set; }

        public bool IsConnected
        {
            get { return _stream != null && (_client == null || _client.Connected); }
        }

        /// <summary>Son gönderilen komut ve cevap (log/hata ayıklama için).</summary>
        public event Action<string, string> CommandSent;

        public void Connect()
        {
            lock (_lock)
            {
                if (IsConnected) return;
                if (_externalStream) throw new VizException("Test akışı kapandı.");
                Disconnect();

                if (!AllowedHosts().Contains(Host))
                    throw new VizException("Güvenlik: " + Host + " izinli hedefler arasında değil.");
                var address = IPAddress.Parse(Host);

                var client = new TcpClient(AddressFamily.InterNetwork);
                try
                {
                    var ar = client.BeginConnect(address, Port, null, null);
                    using (var wait = ar.AsyncWaitHandle)
                    {
                        if (!wait.WaitOne(ConnectTimeoutMs))
                            throw new VizException("Viz Engine'e bağlanılamadı (" + Host + ":" + Port + ", zaman aşımı).");
                    }
                    client.EndConnect(ar);
                    var remote = client.Client.RemoteEndPoint as IPEndPoint;
                    if (remote == null || !remote.Address.Equals(address) || remote.Port != Port)
                        throw new VizException("Güvenlik: bağlanılan uç nokta seçili hedef değil.");
                    client.NoDelay = true;
                    var stream = client.GetStream();
                    stream.ReadTimeout = ReadTimeoutMs;
                    stream.WriteTimeout = ReadTimeoutMs;
                    _stream = stream;
                    _client = client;
                }
                catch (SocketException ex)
                {
                    throw new VizException("Viz Engine'e bağlanılamadı (" + Host + ":" + Port + "): " + ex.Message);
                }
                finally
                {
                    if (_client != client) client.Close();
                }
            }
        }

        public void Disconnect()
        {
            lock (_lock)
            {
                if (_stream != null) _stream.Dispose();
                if (_client != null) _client.Close();
                _stream = null;
                _client = null;
            }
        }

        public void Dispose()
        {
            Disconnect();
        }

        /// <summary>
        /// Komutu gönderir, cevabı döndürür (baştaki id atılmış hali).
        /// Viz "ERROR" dönerse VizException fırlatır.
        /// </summary>
        public string Send(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("Komut boş.");
            if (command.IndexOfAny(new[] { '\0', '\r', '\n' }) >= 0)
                throw new VizException("Viz komutunda satır sonu veya NUL karakteri bulunamaz.");
            command = command.Trim();

            lock (_lock)
            {
                EnsureAllowed(command);
                if (!IsConnected)
                    throw new VizException("Viz Engine'e bağlı değil.");

                if (_commandId == int.MaxValue) _commandId = 0;
                int id = ++_commandId;
                byte[] data = Encoding.UTF8.GetBytes(id + " " + command + "\0");
                string answer;
                try
                {
                    _stream.Write(data, 0, data.Length);
                    answer = ReadAnswer();
                    string prefix = id + " ";
                    if (answer.StartsWith(prefix, StringComparison.Ordinal)) answer = answer.Substring(prefix.Length);
                    else if (answer.TrimEnd('\r', '\n') == id.ToString()) answer = "";
                    else throw new IOException("Viz yanıtının numarası gönderilen komutla eşleşmedi.");
                }
                catch (IOException ex)
                {
                    Disconnect();
                    throw new VizException("Viz bağlantısı koptu: " + ex.Message);
                }

                var handler = CommandSent;
                if (handler != null) handler(command, answer);

                if (answer.TrimStart().StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
                    throw new VizCommandException(answer);
                return answer;
            }
        }

        private string ReadAnswer()
        {
            using (var ms = new MemoryStream())
            {
                while (true)
                {
                    int b = _stream.ReadByte();
                    if (b < 0) throw new IOException("Bağlantı kapandı.");
                    if (b == 0) break;
                    if (ms.Length >= 1024 * 1024) throw new IOException("Viz yanıtı 1 MB sınırını aştı.");
                    ms.WriteByte((byte)b);
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        /// <summary>Güvenlik kuralları 3 ve 4.</summary>
        private void EnsureAllowed(string command)
        {
            foreach (Match m in Ipv4Regex.Matches(command))
            {
                if (m.Value != Loopback)
                    throw new VizException("Güvenlik: komut içinde yerel olmayan IP adresi var (" + m.Value + "). Gönderilmedi.");
            }

            if (ReadOnly && !IsReadCommand(command))
                throw new VizException("Salt okunur mod: yazma komutu gönderilmedi.\n" + command);
        }

        public static bool IsReadCommand(string command)
        {
            return command == "VERSION" || (command != null && Regex.IsMatch(command, @"\A[^\s;\x00]+ GET\z"));
        }

        // ------------------------------------------------------------------ okuma yardımcıları

        public string GetVersion()
        {
            return Send("VERSION");
        }

        /// <summary>Ana katmandaki sahne adı (örnek: HT_TICKER_2026_V03).</summary>
        public string GetMainSceneName()
        {
            return Send("MAIN_SCENE*NAME GET");
        }

        /// <summary>
        /// Container yolundaki text geometrisinin değeri. Yol örneği: HIDDEN_CONTROLLERS$tobleronStatus
        /// Viz cevabın sonuna satır sonu ekliyor; kırpılarak döndürülür.
        /// </summary>
        public string GetText(string containerPath)
        {
            return Send("MAIN_SCENE*TREE*$" + containerPath + "*GEOM*TEXT GET").TrimEnd('\r', '\n');
        }

        /// <summary>Container yolundaki text geometrisine değer yazar. Yazma komutudur.</summary>
        public void SetText(string containerPath, string value)
        {
            Send("MAIN_SCENE*TREE*$" + containerPath + "*GEOM*TEXT SET " + (value ?? ""));
        }

        /// <summary>
        /// Viz shared memory'ye (VizCommunication.Map) değer yazar. Yazma komutudur.
        /// Bu engine'de shared memory ağ paylaşımı kapalı (smm_udp/tcp_service = NONE), değer yerelde kalır.
        /// </summary>
        public void SetSharedMemory(string key, string value)
        {
            if (!IsLocal) throw new VizException("Shared memory yalnızca yerel Viz Engine'e yazılabilir.");
            if (string.IsNullOrEmpty(key) || key.IndexOfAny(new[] { '"', ';', '\0' }) >= 0 || (value ?? "").IndexOfAny(new[] { '"', ';', '\0' }) >= 0)
                throw new ArgumentException("Geçersiz shared memory anahtarı/değeri.");
            Send("VIZ_COMMUNICATION*MAP SET_STRING_ELEMENT \"" + key + "\" " + (value ?? ""));
        }

        /// <summary>
        /// Layer director'ını bir durak noktasından diğerine götürür (Media Sequencer'ın yaptığı gibi).
        /// Yazma komutudur: ReadOnly = false olmalı.
        /// </summary>
        public void GotoTrio(string directorName, string fromStop, string toStop)
        {
            Send("MAIN_SCENE*STAGE*DIRECTOR*" + directorName + " GOTO_TRIO $" + fromStop + " $" + toStop);
        }

        /// <summary>
        /// Director'ın şu an hangi durakta olduğunu zamanından bulur (zaman → durak tablosuyla).
        /// Durak üzerinde değilse (animasyon sürüyor) null döner.
        /// </summary>
        public string GetCurrentStop(string directorName, System.Collections.Generic.IDictionary<int, string> stopsByTime)
        {
            double t;
            string raw = GetDirectorTime(directorName).Trim();
            if (!double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out t))
                return null;
            foreach (var kv in stopsByTime)
            {
                if (Math.Abs(t - kv.Key) < 0.05) return kv.Value;   // ör. 9.98 → 10
            }
            return null;
        }

        /// <summary>Director'ın şu anki zamanı (saniye).</summary>
        public string GetDirectorTime(string directorName)
        {
            return Send("MAIN_SCENE*STAGE*DIRECTOR*" + directorName + "*TIME GET");
        }
    }
}

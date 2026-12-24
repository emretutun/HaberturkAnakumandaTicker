using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using VIZTICKERLib;

namespace HaberturkAnakumandaTicker.Viz
{
    /// <summary>6301 tickertalk olayı. Örnek: "* run 1 LCL_TICKER", "* run SCROLLER_EMPTY LCL_TICKER".</summary>
    public sealed class TickerEvent
    {
        public string Raw;
        public string Kind;    // run / event / protocol
        public string Arg;     // grup adı, at_end, empty, SCROLLER_EMPTY...
        public string Ticker;  // ticker (element source) adı

        public bool IsScrollerEmpty
        {
            get { return Kind == "run" && Arg == "SCROLLER_EMPTY"; }
        }

        public static TickerEvent Parse(string line)
        {
            var e = new TickerEvent { Raw = line };
            var p = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length >= 2) e.Kind = p[1];
            if (p.Length >= 3) e.Arg = p[2];
            if (p.Length >= 4) e.Ticker = p[3];
            return e;
        }

        // Bir TCP okuması birden çok satır ya da tek bir UTF-8 karakterinin yarısını içerebilir.
        internal static IEnumerable<TickerEvent> ReadEvents(Stream stream)
        {
            using (var reader = new StreamReader(stream, Encoding.UTF8, false, 4096, true))
            {
                var line = new StringBuilder();
                int ch;
                while ((ch = reader.Read()) >= 0)
                {
                    if (ch == '\n' || ch == '\0')
                    {
                        var text = line.ToString().Trim();
                        line.Clear();
                        if (text.Length > 0) yield return Parse(text);
                    }
                    else
                    {
                        if (line.Length >= 65536)
                            throw new IOException("Tickertalk satırı izin verilen uzunluğu aştı.");
                        line.Append((char)ch);
                    }
                }
            }
        }
    }

    /// <summary>
    /// VizTickerService (COM) yöneticisi. Akış eski HTSPOR uygulamasıyla aynı ve 2026-10-05'te
    /// sahnede doğrulandı:
    ///  - new VizTickers() → AddTicker/GetTicker (ticker adı = Scroller Element Source)
    ///  - StartVizCommunication ÇAĞRILMAZ (çağrılınca veri sahneye gelmiyordu)
    ///  - 127.0.0.1:6301'e "* protocol tickertalk" ile bağlanıp olaylar dinlenir
    ///
    /// GÜVENLİK:
    ///  - COM nesnesi sadece bu makinedeki TickerService.exe'ye bağlanır (LocalServer32).
    ///  - Tam olarak 1 TickerService süreci yoksa bağlanılmaz (COM yeni süreç başlatmasın).
    ///  - Konsol bağlantısı sadece loopback'e açılır.
    ///  - COM nesneleri uygulama açık kaldığı sürece tutulur; bırakılınca servis ticker'ı kapatır.
    /// Bütün çağrılar UI thread'inden yapılmalı (COM STA).
    /// </summary>
    public sealed class VizTickerManager : IDisposable
    {
        private const string ServiceProcessName = "TickerService";
        private const int ConsolePort = 6301;

        private readonly SynchronizationContext _ui;
        private readonly Func<bool> _canWrite;
        private readonly Dictionary<string, IVizTickerControl> _controls = new Dictionary<string, IVizTickerControl>();
        private readonly HashSet<string> _filled = new HashSet<string>();
        private IVizTickers _tickers;
        private int _serviceId;
        private TcpClient _console;
        private volatile bool _disposed;

        public VizTickerManager() : this(() => true) { }

        public VizTickerManager(Func<bool> canWrite)
        {
            _canWrite = canWrite ?? throw new ArgumentNullException(nameof(canWrite));
            _ui = SynchronizationContext.Current;
        }

        /// <summary>6301'den gelen olaylar (UI thread'ine aktarılır).</summary>
        public event Action<TickerEvent> EventReceived;

        /// <summary>Eski liste silinmeden önce ekranlardaki listeye bağlı bilgileri geçersiz kılar.</summary>
        internal event Action<string> ContentChanging;

        /// <summary>Bilgi/log mesajları.</summary>
        public event Action<string> Log;

        public bool IsConnected
        {
            get { return !_disposed && _tickers != null && Volatile.Read(ref _console) != null && _canWrite(); }
        }

        /// <summary>Bu servis oturumunda uygulamanın doldurduğu ve henüz temizlemediği ticker.</summary>
        public bool HasData(string tickerName)
        {
            return IsConnected && _filled.Contains(tickerName);
        }

        /// <summary>Son başarılı bağlantının adım süreleri (açılış ölçümü için).</summary>
        internal string LastConnectTiming { get; private set; }

        /// <summary>
        /// Servis COM nesnesini yaklaşık 7 saniyede veriyor (2026-12-24 ölçümü) ve bu süre UI iş parçacığında
        /// pencereyi donduruyor. Açılışta nesne arka planda oluşturulur; sonraki bütün çağrılar yine UI
        /// iş parçacığından yapılır. Arka planda oluşturulan nesne kullanılamazsa bırakılır ve
        /// <see cref="Connect"/> eskisi gibi kendisi oluşturur.
        /// </summary>
        internal async System.Threading.Tasks.Task PrewarmAsync()
        {
            if (_disposed || _tickers != null || !_canWrite()) return;
            int serviceId;
            var procs = Process.GetProcessesByName(ServiceProcessName);
            try
            {
                if (procs.Length != 1) return;   // hata mesajını Connect verir
                serviceId = procs[0].Id;
            }
            finally
            {
                foreach (var process in procs) process.Dispose();
            }

            IVizTickers created;
            try
            {
                created = await System.Threading.Tasks.Task.Run(() => (IVizTickers)new VizTickers());
            }
            catch (Exception ex) when (ex is COMException || ex is InvalidCastException)
            {
                return;
            }
            if (_disposed || _tickers != null || !_canWrite())
            {
                try { Marshal.FinalReleaseComObject(created); } catch { }
                return;
            }
            try
            {
                created.ListTickers();   // nesne UI iş parçacığından çağrılabiliyor mu
            }
            catch (Exception ex) when (ex is COMException || ex is InvalidCastException || ex is InvalidComObjectException)
            {
                try { Marshal.FinalReleaseComObject(created); } catch { }
                RaiseLog("Ticker ön bağlantısı kullanılamadı, normal bağlantıya dönülüyor. " + ex.Message);
                return;
            }
            _tickers = created;
            _serviceId = serviceId;
        }

        public void Connect()
        {
            EnsureWritable();
            if (IsConnected) return;

            var timer = Stopwatch.StartNew();
            var procs = Process.GetProcessesByName(ServiceProcessName);
            int serviceId;
            try
            {
                if (procs.Length == 0)
                    throw new VizException("VizTickerService çalışmıyor. Masaüstündeki kısayolla (yönetici olarak) başlatın.");
                if (procs.Length > 1)
                    throw new VizException("Birden fazla TickerService çalışıyor (" + procs.Length + "). Fazla olanları kapatın.");
                serviceId = procs[0].Id;
            }
            finally
            {
                foreach (var process in procs) process.Dispose();
            }

            // Yalnızca olay soketi koptuysa COM nesnelerini bırakmak yayındaki ticker'ı kapatır.
            if (_serviceId != serviceId) ReleaseCom();
            long processMs = timer.ElapsedMilliseconds, comMs, listMs;
            string names;
            try
            {
                if (_tickers == null) _tickers = new VizTickers();
                _serviceId = serviceId;
                comMs = timer.ElapsedMilliseconds;
                names = (_tickers.ListTickers() ?? "").Replace("\n", " ").Trim();
                listMs = timer.ElapsedMilliseconds;
            }
            catch (COMException ex)
            {
                ReleaseCom();
                throw new VizException("VizTickerService'e COM ile bağlanılamadı. Uygulama yönetici olarak mı çalışıyor?\n" + ex.Message);
            }

            ConnectConsole();
            LastConnectTiming = "süreç arama " + processMs + " ms, COM nesnesi " + (comMs - processMs) +
                " ms, ticker listesi " + (listMs - comMs) + " ms, olay bağlantısı " + (timer.ElapsedMilliseconds - listMs) + " ms";
            RaiseLog("VizTicker bağlandı (" + LastConnectTiming + "). Tanımlı ticker'lar: " + names);
        }

        public string ListTickers()
        {
            EnsureConnected();
            return (_tickers.ListTickers() ?? "").Replace("\n", " ").Trim();
        }

        /// <summary>Ticker'ı (yoksa oluşturup) döndürür ve açık tutar.</summary>
        private IVizTickerControl GetControl(string tickerName)
        {
            EnsureConnected();
            IVizTickerControl ctl;
            if (_controls.TryGetValue(tickerName, out ctl)) return ctl;

            ctl = _tickers.GetTicker(tickerName);
            if (ctl == null)
            {
                int result = _tickers.AddTicker(tickerName);
                ctl = _tickers.GetTicker(tickerName);
                if (ctl == null)
                    throw new VizException("Ticker oluşturulamadı: " + tickerName + " (AddTicker=" + result + ").");
            }
            _controls[tickerName] = ctl;
            return ctl;
        }

        /// <summary>Ticker'ın içeriğini tamamen verilen gruplarla değiştirir.</summary>
        public void ReplaceAll(string tickerName, IList<TickerGroup> groups)
        {
            EnsureWritable();
            var xml = TickerXml.PrepareGroups(groups);
            var ctl = GetControl(tickerName);
            _filled.Remove(tickerName);
            ContentChanging?.Invoke(tickerName);
            int clear = ctl.ClearAll();
            var results = new HashSet<int>();
            string previous = "";
            for (int i = 0; i < groups.Count; i++)
            {
                results.Add(ctl.AddGroupAfterGroup(previous, xml[i]));
                previous = groups[i].Name;
            }
            var status = "ClearAll=" + clear + ", AddGroupAfterGroup=" + string.Join("/", results);
            CheckGroups(ctl, tickerName, groups.Select(g => g.Name), status);
            _filled.Add(tickerName);
            RaiseLog(tickerName + ": " + groups.Count + " grup gönderildi (" + status + ").");
        }

        public void Clear(string tickerName)
        {
            var ctl = GetControl(tickerName);
            _filled.Remove(tickerName);
            ContentChanging?.Invoke(tickerName);
            var status = "ClearAll=" + ctl.ClearAll();
            CheckGroups(ctl, tickerName, Enumerable.Empty<string>(), status);
            RaiseLog(tickerName + ": temizlendi (" + status + ").");
        }

        /// <summary>Tekrar sayısı dolan öğeleri servis kendisi siler; bant yeniden verilmeden önce liste gönderilmeli.</summary>
        internal void MarkEmpty(string tickerName)
        {
            _filled.Remove(tickerName);
            ContentChanging?.Invoke(tickerName);
        }

        // COM int dönüşlerinin anlamı sürüme göre belirsiz. Destekleniyorsa isim listesini geri oku.
        private void CheckGroups(IVizTickerControl ctl, string tickerName, IEnumerable<string> names, string status)
        {
            try
            {
                var reader = ctl as IVizTickerControl2;
                if (reader == null) return;
                var expected = new HashSet<string>(names);
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    if (attempt > 0) Thread.Sleep(50);
                    if (GroupNamesMatch(expected, reader.GetGroupNames()) != false) return;
                }
            }
            catch (Exception ex) when (ex is COMException || ex is SafeArrayTypeMismatchException || ex is MarshalDirectiveException)
            {
                RaiseLog(tickerName + ": grup adları okunamadı. " + ex.Message);
                return;
            }
            throw new VizException(tickerName + ": servisteki grup listesi gönderilenle eşleşmiyor (" + status + ").");
        }

        // COM'dan isim dizisi yerine farklı bir tür gelirse eski servis davranışını koru.
        internal static bool? GroupNamesMatch(ISet<string> expected, object result)
        {
            var actual = result as Array;
            if (actual == null || actual.Cast<object>().Any(v => !(v is string))) return null;
            return actual.Length == expected.Count && expected.SetEquals(actual.Cast<string>());
        }

        public string ListGroups(string tickerName)
        {
            return (GetControl(tickerName).ListGroups() ?? "").Replace("\n", " ").Trim();
        }

        // ------------------------------------------------------------------ 6301 tickertalk

        private void ConnectConsole()
        {
            var client = new TcpClient(AddressFamily.InterNetwork);
            try
            {
                client.Connect(IPAddress.Loopback, ConsolePort);
                var remote = (IPEndPoint)client.Client.RemoteEndPoint;
                if (!IPAddress.IsLoopback(remote.Address))
                    throw new VizException("Güvenlik: ticker konsolu yerel değil.");

                var stream = client.GetStream();
                byte[] cmd = Encoding.ASCII.GetBytes("* protocol tickertalk\n");
                stream.Write(cmd, 0, cmd.Length);

                var reader = new Thread(() => ReadLoop(client, stream)) { IsBackground = true, Name = "TickerTalkReader" };
                Volatile.Write(ref _console, client);
                reader.Start();
            }
            catch
            {
                Interlocked.CompareExchange(ref _console, null, client);
                client.Close();
                throw;
            }
        }

        private void ReadLoop(TcpClient client, NetworkStream stream)
        {
            string reason = "Servis bağlantıyı kapattı.";
            try
            {
                foreach (var e in TickerEvent.ReadEvents(stream))
                {
                    if (Volatile.Read(ref _console) != client) break;
                    Post(() =>
                    {
                        // Kuyrukta kalmış eski bir run, yeni oturumda Tobleron'u ilerletmesin.
                        if (IsConnected && _console == client) EventReceived?.Invoke(e);
                    });
                }
            }
            catch (IOException ex) { reason = ex.Message; }
            catch (ObjectDisposedException) { }
            finally
            {
                if (Interlocked.CompareExchange(ref _console, null, client) == client)
                {
                    client.Close();
                    RaiseLog("Ticker konsolu bağlantısı kesildi. " + reason);
                }
            }
        }

        private void Post(Action action)
        {
            if (_disposed) return;
            if (_ui == null) action();
            else
            {
                try { _ui.Post(_ => { if (!_disposed) action(); }, null); }
                catch (InvalidOperationException) when (_disposed) { } // Form kapatıldı.
            }
        }

        private void RaiseLog(string message)
        {
            Post(() => Log?.Invoke(message));
        }

        private void EnsureWritable()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(VizTickerManager));
            if (!_canWrite())
                throw new VizException("Ticker için 127.0.0.1 hedefini seçin ve yazma iznini açın.");
        }

        private void EnsureConnected()
        {
            EnsureWritable();
            if (!IsConnected)
                throw new VizException("VizTicker'a bağlı değil.");
        }

        public void Dispose()
        {
            _disposed = true;
            Interlocked.Exchange(ref _console, null)?.Close();
            ReleaseCom();
        }

        private void ReleaseCom()
        {
            _filled.Clear();
            foreach (var ctl in _controls.Values)
            {
                try { Marshal.FinalReleaseComObject(ctl); } catch { }
            }
            _controls.Clear();
            if (_tickers != null)
            {
                try { Marshal.FinalReleaseComObject(_tickers); } catch { }
                _tickers = null;
            }
        }
    }
}

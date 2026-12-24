using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    /// <summary>
    /// Operatör ekranlarının kullandığı tek giriş noktası: bağlan, mesaj gönder, yayına al, yayından al.
    /// Viz komutları seçili hedefe, ticker verisi yalnızca yerel servise gider.
    /// </summary>
    public sealed class Broadcaster
    {
        public VizEngineClient Viz { get; private set; }
        public VizTickerManager Ticker { get; private set; }
        internal PanelExits PanelExits { get; } = new PanelExits();

        public Broadcaster(VizEngineClient viz, VizTickerManager ticker)
        {
            Viz = viz;
            Ticker = ticker;
            Ticker.ContentChanging += source => _autoOut.Remove(source);
            Ticker.EventReceived += OnTickerEvent;
        }

        // ------------------------------------------------------------------ tekrar sayısı dolunca otomatik AL

        private sealed class AutoOut
        {
            internal MessageType Type;
            internal bool Armed;     // gönderimden önce kuyruğa girmiş eski olaylar işlendi
            internal bool Started;   // gönderimden sonra en az bir öğe banda girdi
            internal bool Emptied;   // liste bitti, son metnin ekrandan çıkması bekleniyor
            internal double PassSeconds;                          // ardışık iki girişin arası
            internal readonly Stopwatch SinceRun = new Stopwatch();
        }

        /// <summary>
        /// Liste bittikten sonra son metnin bandı boydan boya geçme süresi. App.config'te
        /// "OtoAlGecikmeSn" ile değiştirilebilir (sahnedeki hız ya da kare hızı farklıysa).
        /// </summary>
        internal static double AutoOutDelaySeconds
        {
            get
            {
                double s;
                string raw = System.Configuration.ConfigurationManager.AppSettings["OtoAlGecikmeSn"];
                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out s) && s >= 0 && s <= 120)
                    return s;
                return SceneConfig.OverlayAutoOutSeconds;
            }
        }

        private void ArmAutoOut(string source, MessageType type)
        {
            var pending = new AutoOut { Type = type };
            _autoOut[source] = pending;
            // Olaylar UI kuyruğundan gelir; önceki listenin bekleyen olayları bu işaretten önce işlenir.
            var ui = SynchronizationContext.Current;
            if (ui == null) pending.Armed = true;
            else ui.Post(_ => pending.Armed = true, null);
        }

        private readonly Dictionary<string, AutoOut> _autoOut = new Dictionary<string, AutoOut>();

        /// <summary>Tekrar sayısı dolup bant boşalınca ana banda dönüldü (UI durumu yenilesin).</summary>
        public event Action<MessageType> AutoTakenOut;

        /// <summary>
        /// Öğeler tekrar sayısı (TTL) kadar gösterilince servis onları siler ve scroller boşalınca
        /// "run SCROLLER_EMPTY" gönderir. Son metin ekrandan çıkmış olur; bant o anda alınır.
        /// </summary>
        private async void OnTickerEvent(TickerEvent e)
        {
            AutoOut pending;
            if (e.Kind != "run" || e.Ticker == null || !_autoOut.TryGetValue(e.Ticker, out pending)) return;
            if (!pending.Armed || pending.Emptied) return;
            if (!e.IsScrollerEmpty)
            {
                if (pending.Started) pending.PassSeconds = pending.SinceRun.Elapsed.TotalSeconds;
                pending.Started = true;
                pending.SinceRun.Restart();
                return;
            }
            // Liste gönderilirken (ClearAll) gelen boşalma olayı sayılmaz.
            if (!pending.Started) return;
            pending.Emptied = true;
            try
            {
                // Olay, servisteki liste bitince gelir; son metin o anda banda yeni girmiştir.
                // Karşı kenardan çıkana kadar beklenir. Olay metin girmeye başlarken geldiyse
                // (önceki turlara göre çok erken) metnin kendi giriş süresi de eklenir.
                double wait = AutoOutDelaySeconds;
                double sinceRun = pending.SinceRun.Elapsed.TotalSeconds;
                if (pending.PassSeconds > 0 && sinceRun < pending.PassSeconds / 2)
                    wait += pending.PassSeconds - sinceRun;
                Ticker.MarkEmpty(e.Ticker);          // ContentChanging kaydı siler; bekleme için geri konur
                _autoOut[e.Ticker] = pending;
                await Task.Delay(TimeSpan.FromSeconds(wait));
                AutoOut current;
                // Bu arada yeni liste gönderildiyse ya da bant temizlendiyse bu alma geçersiz.
                if (!_autoOut.TryGetValue(e.Ticker, out current) || current != pending) return;
                _autoOut.Remove(e.Ticker);
                if (!Viz.IsConnected || Viz.ReadOnly) return;
                var layers = ReadLayerStates();
                if (layers == null || layers[0] != StopFor(pending.Type)) return;
                await TakeOutAsync(pending.Type);
                RaiseLog(SceneConfig.For(pending.Type).ElementSource + ": tekrar sayısı doldu, bant alındı (bekleme " +
                    wait.ToString("0.0", CultureInfo.InvariantCulture) + " sn).");
                AutoTakenOut?.Invoke(pending.Type);
            }
            catch (Exception ex)
            {
                RaiseLog("Otomatik AL yapılamadı: " + ex.Message);
            }
        }

        /// <summary>Bilgi mesajları (UI'da gösterilir).</summary>
        public event Action<string> Log;
        public event Action<bool> SonDakikaBusyChanged;
        private CancellationTokenSource _sdTransition;
 
        public bool IsReady
        {
            get { return Viz.IsConnected && (Ticker.IsConnected || !Viz.IsLocal); }
        }

        /// <summary>Viz Engine'e, yerel ve yazma izni açık ise ayrıca VizTicker'a bağlanır.</summary>
        public void Connect(bool replaceOtherScene = false)
        {
            if (!Viz.IsConnected) Viz.Connect();
            EnsureSceneLoaded(replaceOtherScene);
            // VizTickerService yalnızca bu makinedeki engine'i besler; uzak hedefte ticker'a bağlanılmaz.
            if (Viz.IsLocal && !Viz.ReadOnly && !Ticker.IsConnected) Ticker.Connect();
        }

        /// <summary>Bağlantıyı keser ve hedef engine'i değiştirir (izin listesi VizEngineClient'ta denetlenir).</summary>
        public void ChangeHost(string host)
        {
            if (host == Viz.Host) return;
            if (_sdTransition != null) throw new VizException("Son dakika geçişi devam ediyor.");
            if (_sponsor != null)
                throw new VizException("Canlı pencerenin geri gelebilmesi için önce sponsoru alın veya bitmesini bekleyin.");
            if (!VizEngineClient.AllowedHosts().Contains(host))
                throw new VizException("Hedef izin listesinde yok.");
            Viz.Disconnect();
            Viz.SetHost(host);
            _onAirFlags.Clear();
            _graphicTransitions.Clear();
            _azSonraOutUtc = DateTime.MinValue;
            _azSonraEntering = false;
        }

        /// <summary>Ticker verisi yalnızca yerel hedefte gönderilebilir.</summary>
        internal void EnsureLocalForTicker()
        {
            if (!Viz.IsLocal)
                throw new VizException("Ticker verisi yalnızca 127.0.0.1 hedefinde gönderilir (VizTickerService yereldir). Seçili hedef: " + Viz.Host);
            EnsureWriteAccess();
        }

        private void EnsureWriteAccess()
        {
            if (Viz.ReadOnly)
                throw new VizException("Salt okunur mod. Yönetim ekranından yazma iznini açın.");
        }

        /// <summary>
        /// Sadece boş ana katmana yükler. Başka sahnenin üzerine yazmaz.
        /// </summary>
        public void EnsureSceneLoaded() { EnsureSceneLoaded(false); }

        /// <summary>
        /// Ticker sahnesi ana katmanda değilse yükler. Katmanda başka sahne varsa yalnızca
        /// <paramref name="replaceOther"/> ile (operatör Bağlan'da onayladıysa) değiştirir.
        /// </summary>
        public void EnsureSceneLoaded(bool replaceOther)
        {
            string current = LayerSceneName("MAIN_SCENE");
            if (current == SceneConfig.SceneName) return;
            _onAirFlags.Clear();
            _graphicTransitions.Clear();
            if (current != "" && !replaceOther) throw WrongScene(current);
            EnsureWriteAccess();
            Viz.Send("RENDERER SET_OBJECT SCENE*" + SceneConfig.ScenePath);
            WaitForScene("MAIN_SCENE", SceneConfig.SceneName, 15000);
            RaiseLog("Sahne ana katmana yüklendi: " + SceneConfig.ScenePath +
                (current == "" ? "" : " (önceki: " + current + ")"));
        }

        /// <summary>Ana katmanda ticker sahnesinden başka bir sahne varsa adı; yoksa (boş ya da doğru sahne) null.</summary>
        public string OtherMainScene()
        {
            if (!Viz.IsConnected) Viz.Connect();
            string current = LayerSceneName("MAIN_SCENE");
            return current == "" || current == SceneConfig.SceneName ? null : current;
        }

        private static VizException WrongScene(string current)
        {
            return new VizException("Ana katmanda " + SceneConfig.SceneName + " yüklü değil. Mevcut sahne: " +
                (current == "" ? "(boş)" : current) + ". Katman değiştirilmedi. Ticker sahnesini yüklemek için üstteki Bağlan düğmesine basın.");
        }

        private void WaitForScene(string layer, string name, int timeoutMs)
        {
            var timer = Stopwatch.StartNew();
            do
            {
                Thread.Sleep(100);
                if (LayerSceneName(layer) == name) return;
            } while (timer.ElapsedMilliseconds < timeoutMs);
            throw new VizException(layer + " katmanında sahne yüklenmesi doğrulanamadı: " + name);
        }

        // ------------------------------------------------------------------ veri

        /// <summary>Verilen mesajları tipin ticker'ına gönderir (önceki içerik silinir).</summary>
        public void Send(MessageType type, IEnumerable<TickerMessage> messages)
        {
            Send(type, messages, -1);
        }

        /// <summary>
        /// <paramref name="repeat"/> kez gösterilecek şekilde gönderir (-1 = sürekli). Sayılı gönderimde
        /// bant boşalınca kendiliğinden alınır; yalnızca ana bandın üstündeki bantlar (SD Tek, Birazdan) için.
        /// </summary>
        public void Send(MessageType type, IEnumerable<TickerMessage> messages, int repeat)
        {
            if (repeat != -1 && type != MessageType.SD_TEK && type != MessageType.BIRAZDAN)
                throw new VizException("Tekrar sayısı yalnızca Son Dakika Tek ve Birazdan bandında kullanılır.");
            EnsureLocalForTicker();
            Connect();
            var def = SceneConfig.For(type);
            Ticker.ReplaceAll(def.ElementSource, TickerPlaylistBuilder.BuildSimple(type, messages, repeat));
            if (repeat != -1) ArmAutoOut(def.ElementSource, type);
        }

        // ------------------------------------------------------------------ yayına al / yayından al

        /// <summary>Tipin grafiğini ekrana alır.</summary>
        public async Task TakeInAsync(MessageType type)
        {
            EnsureEngine();
            if (Viz.IsLocal && !Ticker.HasData(SceneConfig.For(type).ElementSource))
                throw new VizException("Önce bu bant için geçerli bir liste gönderin.");
            switch (type)
            {
                case MessageType.MAIN:
                    EnsureBandBackground();
                    GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopMainTicker); break;
                case MessageType.SD_TEK:
                    EnsureMainOnAir();
                    GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopSdTek); break;
                case MessageType.BIRAZDAN:
                    EnsureMainOnAir();
                    GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopBirazdan); break;
                case MessageType.SD_KJ:
                    await MoveSonDakikaAsync(SceneConfig.StopSdKj); break;
            }
        }

        /// <summary>Tipin grafiğini ekrandan alır. Ana banttaki grafikler (SD Tek, Birazdan) ana haber bandına döner.</summary>
        public async Task TakeOutAsync(MessageType type)
        {
            // AL için çalışan bir ticker servisi gerekmez. Aynı katmandaki başka grafiği kesme.
            EnsureEngine();
            string layer = SceneConfig.For(type).Layer;
            if (layer == SceneConfig.LayerSonDakika)
            {
                await MoveSonDakikaAsync(SceneConfig.StopOut, StopFor(type));
                return;
            }
            var stops = SceneConfig.MainLayerStopsByTime;
            string current = WaitForStop(layer, stops);
            if (current == SceneConfig.StopOut) return;
            bool overlay = type == MessageType.SD_TEK || type == MessageType.BIRAZDAN;
            if (overlay && current == SceneConfig.StopMainTicker) return;
            if (current != StopFor(type))
                throw new VizException("Bu katmanda başka bir grafik yayında (" + current + "). AL komutu gönderilmedi.");
            GoLayer(layer, stops, overlay ? SceneConfig.StopMainTicker : SceneConfig.StopOut);
        }

        internal static string StopFor(MessageType type)
        {
            switch (type)
            {
                case MessageType.MAIN: return SceneConfig.StopMainTicker;
                case MessageType.SD_TEK: return SceneConfig.StopSdTek;
                case MessageType.BIRAZDAN: return SceneConfig.StopBirazdan;
                case MessageType.SD_KJ: return SceneConfig.StopSdKj;
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        /// <summary>Bu oturumda ana banda (LCL_TICKER) veri gönderildi mi.</summary>
        public bool MainHasData { get { return Ticker.HasData(SceneConfig.Main.ElementSource); } }

        /// <summary>Ana bant listesini gönderir (Yayın Listesi ekranı bunu kullanır).</summary>
        public void SendMain(IList<TickerGroup> groups)
        {
            EnsureLocalForTicker();
            Connect();
            Ticker.ReplaceAll(SceneConfig.Main.ElementSource, groups);
        }

        /// <summary>
        /// SD Tek / Birazdan ana bandın üstünde durur: bant boşsa yayındaki haberlerle doldurur,
        /// ekranda değilse önce ana bandı ekrana alır (yoksa bandın arkası boş görünür).
        /// </summary>
        private void EnsureMainOnAir()
        {
            if (Viz.IsLocal && !MainHasData)
            {
                var cats = new Data.CategoryRepository().GetAll(true);
                string skipped;
                var msgs = new Data.TickerMessageRepository().GetPlayable(MessageType.MAIN, out skipped, cats);
                if (skipped != "") RaiseLog(skipped);
                if (msgs.Count == 0)
                    throw new VizException("Ana bantta yayınlanabilir haber yok.");
                SendMain(TickerPlaylistBuilder.BuildMain(cats, msgs));
                var h = Log;
                if (h != null) h("Ana bant boştu, yayındaki " + msgs.Count + " haberle dolduruldu.");
            }
            EnsureBandBackground();
            string cur = WaitForStop(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime);
            if (cur == SceneConfig.StopOut)
                GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopMainTicker);
        }

        /// <summary>
        /// Bant zemini (kırmızı/beyaz bant, saat) TICKER_IN director'ı ile gelir.
        /// Mevcut bantta zemin kapalı kaldıysa burada da başlatılır.
        /// </summary>
        private void EnsureBandBackground()
        {
            double t;
            string raw = Viz.GetDirectorTime(SceneConfig.DirectorTickerIn).Trim();
            if (double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out t)
                && t >= SceneConfig.TickerInEnd - 0.01)
                return;
            Viz.Send("MAIN_SCENE*STAGE*DIRECTOR*" + SceneConfig.DirectorTickerIn + " START");
            var h = Log;
            if (h != null) h(SceneConfig.DirectorTickerIn + " başlatıldı (bant zemini).");
        }

        // Kısa ana bant ve Tobleron geçişleri.
        private string WaitForStop(string layer, IDictionary<int, string> stopsByTime, string target = null)
        {
            var timer = Stopwatch.StartNew();
            do
            {
                string cur = Viz.GetCurrentStop(layer, stopsByTime);
                if (cur != null && (target == null || cur == target)) return cur;
                Thread.Sleep(100);
            } while (timer.ElapsedMilliseconds < 4000);
            throw new VizException(layer + " geçişi doğrulanamadı. Beklenen durak: " + (target ?? "geçerli bir durak"));
        }

        // Son dakika katmanındaki animasyon sırasında UI, F12, sponsor ve
        // Tobleron zamanlayıcıları çalışmaya devam etmeli. COM çağrıları UI iş parçacığında kalır.
        private async Task MoveSonDakikaAsync(string target, string expected = null, bool allOut = false)
        {
            if (_sdTransition != null)
            {
                if (!allOut) throw new VizException("Son dakika geçişi devam ediyor.");
                _sdTransition.Cancel();
            }
            using (var transition = new CancellationTokenSource())
            {
                _sdTransition = transition;
                try
                {
                    SonDakikaBusyChanged?.Invoke(true);
                    string current = await WaitForSonDakikaAsync(null, transition.Token);
                    if (current == target) return;
                    if (expected != null && current != expected)
                        throw new VizException("Bu katmanda başka bir grafik yayında (" + current + "). AL komutu gönderilmedi.");
                    EnsureEngine();
                    Viz.GotoTrio(SceneConfig.LayerSonDakika, current, target);
                    await WaitForSonDakikaAsync(target, transition.Token);
                    RaiseLog(SceneConfig.LayerSonDakika + ": " + current + " → " + target);
                }
                finally
                {
                    if (_sdTransition == transition)
                    {
                        _sdTransition = null;
                        SonDakikaBusyChanged?.Invoke(false);
                    }
                }
            }
        }

        private async Task<string> WaitForSonDakikaAsync(string target, CancellationToken token)
        {
            var timer = Stopwatch.StartNew();
            do
            {
                token.ThrowIfCancellationRequested();
                var stop = Viz.GetCurrentStop(SceneConfig.LayerSonDakika, SceneConfig.SonDakikaLayerStopsByTime);
                if (stop != null && (target == null || stop == target)) return stop;
                await Task.Delay(100, token);
            } while (timer.ElapsedMilliseconds < 10000);
            throw new VizException("Son dakika geçişi doğrulanamadı. Beklenen durak: " + (target ?? "geçerli bir durak"));
        }

        // ------------------------------------------------------------------ ticker dışı grafikler

        /// <summary>AL'ı ayrı director olan grafiklerin (sol üst yazı) ekranda olup olmadığı; engine'den okunamıyor.</summary>
        private readonly HashSet<string> _onAirFlags = new HashSet<string>();

        // START'ın ilk karesinde zaman hâlâ sıfır, ters oynatırken ise bir süre pozitiftir.
        private sealed class GraphicTransition
        {
            internal bool Target;
            internal readonly Stopwatch Elapsed = Stopwatch.StartNew();
        }

        private readonly Dictionary<string, GraphicTransition> _graphicTransitions =
            new Dictionary<string, GraphicTransition>();

        internal enum GraphicState { Unknown, Off, Entering, On, Leaving }

        internal GraphicState ReadGraphicState(SceneConfig.GraphicDef g)
        {
            if (!Viz.IsConnected)
            {
                _graphicTransitions.Clear();
                return GraphicState.Unknown;
            }
            bool on = IsGraphicOn(g);
            GraphicTransition pending;
            if (_graphicTransitions.TryGetValue(g.Key, out pending))
            {
                if (pending.Target != on && pending.Elapsed.ElapsedMilliseconds < 3000)
                    return pending.Target ? GraphicState.Entering : GraphicState.Leaving;
                _graphicTransitions.Remove(g.Key);
            }
            return on ? GraphicState.On : GraphicState.Off;
        }

        // İlk karede AL veya çıkış sırasında VER gelirse önceki hedefi değiştirebilmeliyiz.
        private bool GraphicRequestedOn(SceneConfig.GraphicDef g)
        {
            var state = ReadGraphicState(g);
            return state == GraphicState.On || state == GraphicState.Entering;
        }

        /// <summary>Yalnızca engine bağlantısı (TickerService kapalı olsa da çalışır), yazma izni ve sahne.</summary>
        internal void EnsureEngine(bool loadMissingMain = false)
        {
            EnsureWriteAccess();
            if (!Viz.IsConnected) Viz.Connect();
            if (loadMissingMain)
            {
                EnsureSceneLoaded();
                return;
            }
            string current = LayerSceneName("MAIN_SCENE");
            if (current != SceneConfig.SceneName) throw WrongScene(current);
        }

        private static string DirectorCmd(string director, string verb)
        {
            return "MAIN_SCENE*STAGE*DIRECTOR*" + director + " " + verb;
        }

        // A custom widget may play the same director as the standard graphics panel.
        // Keep the first-frame protection in sync even if the two controls are used together.
        internal void PanelDirectorSent(PanelStep step)
        {
            if (step.Layer != "MAIN_SCENE" || (step.Operation != "START" && step.Operation != "CONTINUE REVERSE")) return;
            foreach (var g in SceneConfig.Graphics)
            {
                if (g.IsMode) continue;
                bool entering = step.Operation == "START";
                if (g.OutDirectors != null && entering && Array.IndexOf(g.OutDirectors,step.Target) >= 0)
                    entering = false;
                else if (Array.IndexOf(g.InDirectors,step.Target) < 0) continue;
                if (g.OutDirectors == null)
                    _graphicTransitions[g.Key] = new GraphicTransition { Target = entering };
                else if (entering) _onAirFlags.Add(g.Key);
                else _onAirFlags.Remove(g.Key);
                if (!entering) PanelExits.GraphicRemoved(g, DirectorCmd(step.Target,step.Operation));
            }
        }

        private bool DirectorStarted(string director)
        {
            double t;
            if (!double.TryParse(Viz.GetDirectorTime(director).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out t))
                throw new VizException(director + " zamanı okunamadı.");
            return t > 0.01;
        }

        /// <summary>Grafik ekranda mı (mod açık mı). Bağlı değilse false.</summary>
        public bool IsGraphicOn(SceneConfig.GraphicDef g)
        {
            if (!Viz.IsConnected) return false;
            if (g.OutDirectors != null) return _onAirFlags.Contains(g.Key);
            return DirectorStarted(g.InDirectors[0]);
        }

        /// <summary>Grafiğin sahnedeki şu anki metni (yoksa boş).</summary>
        public string ReadGraphicText(SceneConfig.GraphicDef g)
        {
            if (g.TextPath == null || !Viz.IsConnected) return "";
            try { return Viz.GetText(g.TextPath); }
            catch (VizException) { return ""; }
        }

        /// <summary>
        /// Grafiği verir. Metni varsa önce yazılır. Ekrandaysa yeniden oynatılmaz (metin yine güncellenir).
        /// Canlı / lokasyon / reklam director'ları reji makinelerine komut gönderen scriptleri tetiklediği için
        /// önce sahnedeki IP alanları doğrulanır.
        /// </summary>
        public void GraphicIn(SceneConfig.GraphicDef g, string text)
        {
            EnsureEngine();
            EnsureRemoteIpsLocal();
            if (g.TextPath != null)
            {
                text = (text ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
                if (text == "") throw new VizException(g.Label + ": metin boş olamaz.");
                Viz.SetText(g.TextPath, text);
            }
            if (g.ContentPath != null)
                Viz.Send("MAIN_SCENE*TREE*$" + g.ContentPath + "*ACTIVE SET 1");
            if (GraphicRequestedOn(g)) return;
            foreach (var d in g.InDirectors) Viz.Send(DirectorCmd(d, "START"));
            if (g.OutDirectors != null) _onAirFlags.Add(g.Key);
            else _graphicTransitions[g.Key] = new GraphicTransition { Target = true };
            RaiseLog(g.Label + " verildi");
        }

        /// <summary>Grafiği alır (ekranda değilse bir şey göndermez).</summary>
        public void GraphicOut(SceneConfig.GraphicDef g) => GraphicOut(g, null);

        private void GraphicOut(SceneConfig.GraphicDef g, HashSet<string> sent)
        {
            EnsureEngine();
            EnsureRemoteIpsLocal();
            if (!GraphicRequestedOn(g)) return;
            foreach (var director in g.OutDirectors ?? g.InDirectors)
            {
                string command = DirectorCmd(director, g.OutDirectors == null ? "CONTINUE REVERSE" : "START");
                Viz.Send(command);
                sent?.Add(command);
                if (Viz.IsLocal) PanelExits.GraphicRemoved(g, command);
            }
            if (g.OutDirectors != null) _onAirFlags.Remove(g.Key);
            else _graphicTransitions[g.Key] = new GraphicTransition { Target = false };
            RaiseLog(g.Label + " alındı");
        }

        /// <summary>Akıllı işaretlerden hangilerinin görüneceğini yazar (container ACTIVE).</summary>
        public void SetSmartSigns(ICollection<string> visibleNames)
        {
            EnsureEngine();
            EnsureRemoteIpsLocal();
            foreach (var s in SceneConfig.SmartSigns)
                Viz.Send("MAIN_SCENE*TREE*$" + SceneConfig.SmartSignsPath + "$" + s[0] + "*ACTIVE SET " + (visibleNames.Contains(s[0]) ? "1" : "0"));
        }

        /// <summary>
        /// Ekrandaki her şeyi alır: son dakika katmanı, ana bant, tobleron (verilen işlemle) ve grafikler.
        /// Modlara (yas modu, reklam geçişi) dokunmaz. Bir adım hata verse de diğerleri denenir;
        /// hatalar toplanıp tek VizException olarak fırlatılır.
        /// </summary>
        public async Task TakeAllOutAsync(Action tobleronOut, CancellationToken cancel = default(CancellationToken))
        {
            cancel.ThrowIfCancellationRequested();
            EnsureEngine();
            var errors = new List<string>();
            var sent = new HashSet<string>();
            Action<string, Action> step = (name, a) =>
            {
                if (!Viz.IsConnected) { errors.Add(name + ": Viz bağlantısı kesildi."); return; }
                try { a(); }
                catch (Exception ex) { errors.Add(name + ": " + ex.Message); }
            };

            var sdOut = MoveSonDakikaAsync(SceneConfig.StopOut, allOut: true);
            if (tobleronOut != null) step("Tobleron", tobleronOut);
            step("Ana bant", () => GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopOut));
            step("Az sonra", AzSonraOut);
            step("Sponsor", SponsorOut);
            foreach (var g in SceneConfig.Graphics)
            {
                if (g.IsMode) continue;
                var graphic = g;
                step(g.Label, () => GraphicOut(graphic, sent));
            }
            await PanelExits.RemoveAllAsync(this, sent, errors, cancel);
            try { await sdOut; }
            catch (Exception ex) { errors.Add("Son dakika: " + ex.Message); }
            RaiseLog(errors.Count == 0 ? "Tümü alındı" : "Tümünü al işlemi tamamlanamadı (" + errors.Count + " hata)");
            if (errors.Count > 0)
                throw new VizException("Bazı grafikler alınamadı:\n\n" + string.Join("\n", errors.ToArray()));
        }

        // ------------------------------------------------------------------ az sonra (ön katman)

        private static string CleanText(string text)
        {
            return (text ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private void AzSonraSetText(string path, string value)
        {
            Viz.Send(SceneConfig.AzSonraScene + "*TREE*$" + path + "*GEOM*TEXT SET " + value);
        }

        private void AzSonraDirector(string director, string verb)
        {
            Viz.Send(SceneConfig.AzSonraScene + "*STAGE*DIRECTOR*" + director + " " + verb);
        }

        private DateTime _azSonraOutUtc = DateTime.MinValue;
        private bool _azSonraEntering;
        private const double AzSonraOutSeconds = 2.0;   // çıkış animasyonu 1,2 → 1,82 sn

        /// <summary>Ön katmanda yüklü sahnenin adı (yoksa boş).</summary>
        public string AzSonraLoadedScene()
        {
            return LayerSceneName(SceneConfig.AzSonraScene);
        }

        private static bool IsAzSonraScene(string name)
        {
            foreach (var s in SceneConfig.AzSonraScenes) if (s[0] == name) return true;
            return false;
        }

        /// <summary>Az sonra ekranda mı: ön katmanda az sonra sahnesi var ve director giriş durağında.</summary>
        public bool IsAzSonraOn()
        {
            // AL'dan hemen sonra director hâlâ giriş durağının yanındadır; çıkış animasyonu bitene kadar
            // zamana bakmak "ekranda" dedirtir. Çıkış başladıysa grafik alınmış sayılır.
            if ((DateTime.UtcNow - _azSonraOutUtc).TotalSeconds < AzSonraOutSeconds) return false;
            if (!IsAzSonraScene(AzSonraLoadedScene())) return false;
            double t = AzSonraTime();
            if (t >= SceneConfig.AzSonraOnAirTime) _azSonraEntering = false;
            return (_azSonraEntering || t > 0.01) && t < SceneConfig.AzSonraOnAirTime + 0.06;
        }

        private double AzSonraTime()
        {
            double t;
            string raw = Viz.Send(SceneConfig.AzSonraScene + "*STAGE*DIRECTOR*" + SceneConfig.AzSonraDirector + "*TIME GET");
            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out t))
                throw new VizException("Az sonra director zamanı okunamadı.");
            return t;
        }

        /// <summary>
        /// Az sonra'yı verir. Ekrandaysa (aynı sahne) yalnızca metinleri günceller; sahnedeki ChangeControl
        /// değişen satırı animasyonla değiştirir. Ekranda başka bir az sonra sahnesi varsa önce alınmalıdır.
        /// </summary>
        public void AzSonraIn(string sceneName, string header, string top, string bottom)
        {
            if (!IsAzSonraScene(sceneName)) throw new VizException("Bilinmeyen az sonra sahnesi: " + sceneName);
            header = CleanText(header);
            top = CleanText(top);
            bottom = CleanText(bottom);
            if (header == "") header = SceneConfig.AzSonraDefaultHeader;
            if (top == "") throw new VizException("Az sonra: üst satır boş olamaz.");

            EnsureEngine(loadMissingMain: true);
            string loaded = AzSonraLoadedScene();
            if (loaded != "" && !IsAzSonraScene(loaded))
                throw new VizException("Ön katmanda başka bir sahne yüklü: " + loaded + ". Sahne değiştirilmedi.");
            bool onAir = IsAzSonraOn();
            if (onAir && loaded != sceneName)
                throw new VizException("Ekranda başka bir az sonra sahnesi var (" + loaded + "). Önce AL'a basın.");

            if (onAir)
            {
                AzSonraSetText(SceneConfig.AzSonraHeaderInput, header);
                AzSonraSetText(SceneConfig.AzSonraTopInput, top);
                AzSonraSetText(SceneConfig.AzSonraBottomInput, bottom);
                AzSonraDirector(SceneConfig.AzSonraChangeDirector, "START");
                RaiseLog("Az sonra metni güncellendi");
                return;
            }

            if (loaded != sceneName)
            {
                Viz.Send(SceneConfig.AzSonraLayerObject + " SET_OBJECT SCENE*" + SceneConfig.AzSonraFolder + sceneName);
                // Yükleme eşzamansız; bitmeden yazılan metinleri ezer
                WaitForScene(SceneConfig.AzSonraScene, sceneName, 8000);
            }

            AzSonraSetText(SceneConfig.AzSonraHeaderInput, header);
            AzSonraSetText(SceneConfig.AzSonraHeaderOnAir, header);
            AzSonraSetText(SceneConfig.AzSonraTopInput, top);
            AzSonraSetText(SceneConfig.AzSonraTopOnAir, top);
            AzSonraSetText(SceneConfig.AzSonraBottomInput, bottom);
            AzSonraSetText(SceneConfig.AzSonraBottomOnAir, bottom);
            AzSonraDirector(SceneConfig.AzSonraShowHideDirector, "SHOW 0");
            AzSonraDirector(SceneConfig.AzSonraDirector, "START");
            _azSonraEntering = true;
            _azSonraOutUtc = DateTime.MinValue;
            RaiseLog("Az sonra verildi (" + sceneName + ")");
        }

        /// <summary>Az sonra'yı alır (ekranda değilse bir şey göndermez). Sahne ön katmanda yüklü kalır.</summary>
        public void AzSonraOut()
        {
            EnsureEngine();
            if (!IsAzSonraOn()) return;
            // Giriş sırasında CONTINUE göndermek 1,20 sn'deki durağı atlatmaz.
            var timer = Stopwatch.StartNew();
            double t;
            while ((t = AzSonraTime()) < SceneConfig.AzSonraOnAirTime - 0.005)
            {
                if (timer.ElapsedMilliseconds >= 2000)
                    throw new VizException("Az sonra giriş durağına ulaşmadı. AL tekrar denenmeli.");
                Thread.Sleep(40);
            }
            if (t > SceneConfig.AzSonraOnAirTime + 0.05) return;
            AzSonraDirector(SceneConfig.AzSonraDirector, "CONTINUE");
            _azSonraEntering = false;
            _azSonraOutUtc = DateTime.UtcNow;
            RaiseLog("Az sonra alındı");
        }

        // ------------------------------------------------------------------ sponsor (arka katman)

        private SceneConfig.SponsorDef _sponsor;
        private readonly Stopwatch _sponsorTimer = new Stopwatch();

        /// <summary>Bu uygulamanın verdiği, süresi dolmamış sponsor (yoksa null).</summary>
        public SceneConfig.SponsorDef ActiveSponsor { get { return _sponsor; } }
        public bool SponsorRestorePending { get { return _sponsor != null && !_sponsorTimer.IsRunning; } }

        /// <summary>Verilen sponsorun bitmesine kalan saniye.</summary>
        public double SponsorRemaining
        {
            get { return _sponsor == null ? 0 : _sponsor.Seconds - _sponsorTimer.Elapsed.TotalSeconds; }
        }

        internal string LayerSceneName(string scene)
        {
            if (!Viz.IsConnected) throw new VizException("Viz bağlantısı yok. Katman durumu okunamadı.");
            string query = scene + "*NAME GET";
            try
            {
                return Viz.Send(query).Trim();
            }
            catch (VizCommandException ex) when (
                // Viz 3.14 boş katmanda sorguyu hata metnine ekler. Yalnız aynı NAME GET için kabul et.
                Regex.IsMatch(ex.Message, @"^\s*ERROR\s*<\s*" + Regex.Escape(query) +
                    @"\s*>\s*:\s*object not found\.?\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) ||
                ex.Message.IndexOf("no scene", StringComparison.OrdinalIgnoreCase) >= 0 ||
                ex.Message.IndexOf("no object", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "";
            }
        }

        private static SceneConfig.SponsorDef FindSponsor(string sceneName)
        {
            foreach (var s in SceneConfig.Sponsors) if (s.Name == sceneName) return s;
            return null;
        }

        /// <summary>Arka katmanda bir sponsor sahnesi var mı (adı; yoksa boş).</summary>
        public string SponsorLoadedScene()
        {
            string name = LayerSceneName(SceneConfig.SponsorScene);
            return FindSponsor(name) != null ? name : "";
        }

        private void LoadBackScene(string path, string name)
        {
            Viz.Send(SceneConfig.SponsorLayerObject + " SET_OBJECT SCENE*" + path);
            WaitForScene(SceneConfig.SponsorScene, name, 10000);
        }

        /// <summary>Ticker sahnesindeki canlı pencere durumu: KJ / V2 / V3; tam ekransa boş.</summary>
        private string LiveStatus()
        {
            string s = Viz.GetText(SceneConfig.LiveStatusPath).Trim();
            if (s == SceneConfig.StopOut) return "";
            if (Array.IndexOf(SceneConfig.LiveStatuses, s) < 0)
                throw new VizException("Canlı pencere durumu bilinmiyor: " + s);
            return s;
        }

        /// <summary>Yeni yüklenen arka sahnenin ölçeğini ticker'ın canlı pencere durumuna getirir.</summary>
        private void SyncBackScale(string director)
        {
            string status = LiveStatus();
            if (status == "") return;
            Viz.Send(SceneConfig.SponsorScene + "*STAGE*DIRECTOR*" + director + " GOTO_TRIO $" + SceneConfig.StopOut + " $" + status);
        }

        /// <summary>
        /// Sponsoru verir: sahneyi arka katmana (canlı pencerenin yerine) yükler ve başlatır.
        /// Sahne kendi kendine oynar; süresi dolunca <see cref="SponsorTick"/> canlı pencereyi geri getirir.
        /// </summary>
        public void SponsorIn(SceneConfig.SponsorDef sponsor)
        {
            SponsorIn(sponsor, Data.BistRepository.Read);
        }

        internal void SponsorIn(SceneConfig.SponsorDef sponsor, Func<List<BistQuote>> readQuotes)
        {
            if (sponsor == null) throw new VizException("Sponsor seçilmedi.");
            List<BistRow> rows = null;
            if (sponsor.NeedsData)
            {
                EnsureLocalForTicker();
                rows = BistBoard.Build(readQuotes(), sponsor.Layout);
            }
            EnsureEngine(loadMissingMain: true);
            string loaded = LayerSceneName(SceneConfig.SponsorScene);
            if (_sponsor != null || FindSponsor(loaded) != null)
                throw new VizException("Ekranda bir sponsor var. Önce AL'a basın ya da bitmesini bekleyin.");
            if (loaded != "" && loaded != SceneConfig.BackLiveSceneName)
                throw new VizException("Arka katmanda başka bir sahne yüklü: " + loaded + ". Sahne değiştirilmedi.");

            LiveStatus();
            Viz.Send(SceneConfig.SponsorLayerObject + " SET_OBJECT SCENE*" + SceneConfig.SponsorFolder + sponsor.Path);
            _sponsor = sponsor;
            _sponsorTimer.Reset();
            try
            {
                WaitForScene(SceneConfig.SponsorScene, sponsor.Name, 10000);
                if (rows != null) BistSponsor.Fill(Viz, rows);
                SyncBackScale(SceneConfig.SponsorScaleDirector);
                foreach (var d in sponsor.StartDirectors)
                    Viz.Send(SceneConfig.SponsorScene + "*STAGE*DIRECTOR*" + d + " START");
                _sponsorTimer.Restart();
            }
            catch (VizException startError)
            {
                try
                {
                    if (!Viz.IsConnected) throw new VizException("Viz bağlantısı yok.");
                    SponsorOut();
                }
                catch (VizException restoreError)
                {
                    throw new VizException("Sponsor başlatılamadı: " + startError.Message +
                        "\nCanlı pencereye dönüş doğrulanamadı. AL ile tekrar deneyin.\n" + restoreError.Message);
                }
                throw;
            }
            RaiseLog("Sponsor verildi: " + sponsor.Label + " (" + sponsor.Name + ")");
        }

        /// <summary>Sponsoru keser ve canlı pencere sahnesini arka katmana geri yükler. Sponsor yoksa bir şey göndermez.</summary>
        public void SponsorOut()
        {
            EnsureEngine();
            string loaded = LayerSceneName(SceneConfig.SponsorScene);
            if (_sponsor == null && FindSponsor(loaded) == null) return;
            if (_sponsor != null && loaded != _sponsor.Name && loaded != SceneConfig.BackLiveSceneName)
            {
                _sponsor = null;
                throw new VizException("Sponsor sırasında arka katman değişmiş. Yeni sahneye dokunulmadı.");
            }
            if (loaded != SceneConfig.BackLiveSceneName)
                LoadBackScene(SceneConfig.BackLiveScenePath, SceneConfig.BackLiveSceneName);
            SyncBackScale(SceneConfig.BackLiveDirector);
            _sponsor = null;
            _sponsorTimer.Reset();
            RaiseLog("Sponsor alındı, canlı pencere geri yüklendi");
        }

        /// <summary>Süresi dolan sponsoru alır. Sponsor yokken engine'e bir şey göndermez. Aldıysa true.</summary>
        public bool SponsorTick()
        {
            if (_sponsor == null || !_sponsorTimer.IsRunning || SponsorRemaining > -0.5) return false;
            _sponsorTimer.Stop();
            SponsorOut();
            return true;
        }

        private void RaiseLog(string message)
        {
            var h = Log;
            if (h != null) h(message);
        }

        // ------------------------------------------------------------------ logo

        /// <summary>Logoyu ekrana verir / reklamdan döndürür (REKLAM_DONUS ileri).</summary>
        public void LogoIn() { PlayGuarded(SceneConfig.DirectorLogo, false); }

        /// <summary>Logoyu ekrandan alır (REKLAM_DONUS geri).</summary>
        public void LogoOut() { PlayGuarded(SceneConfig.DirectorLogo, true); }

        /// <summary>Logoyu reklam görünümüne alır (REKLAM_VER ileri).</summary>
        public void LogoReklam() { PlayGuarded(SceneConfig.DirectorReklamLogo, false); }

        /// <summary>Director'ı oynatır; önce uzak komut gönderen scriptlerin IP alanlarını doğrular.</summary>
        private void PlayGuarded(string director, bool reverse)
        {
            // Sadece engine gerekir (TickerService kapalı olsa da çalışsın)
            EnsureEngine();
            EnsureRemoteIpsLocal();
            Viz.Send("MAIN_SCENE*STAGE*DIRECTOR*" + director + (reverse ? " CONTINUE REVERSE" : " START"));
            var h = Log;
            if (h != null) h(director + (reverse ? " geri" : " ileri"));
        }

        /// <summary>Sahnedeki reji/reklam IP alanlarının tamamı yerel olmalı.</summary>
        internal void EnsureRemoteIpsLocal()
        {
            foreach (var path in SceneConfig.RemoteIpFieldPaths)
            {
                string ip;
                try { ip = Viz.GetText(path).Trim(); }
                catch (VizException ex) { throw new VizException(path + " okunamadı. Komut gönderilmedi.\n" + ex.Message); }
                if (ip != VizEngineClient.Loopback)
                    throw new VizException("Güvenlik: " + path + " alanında 127.0.0.1 doğrulanamadı. Komut gönderilmedi.");
            }
        }

        /// <summary>Ana bant ve son dakika katmanlarının şu anki durakları (salt okuma). Bağlı değilse null.</summary>
        public string[] ReadLayerStates()
        {
            if (!Viz.IsConnected) return null;
            if (LayerSceneName("MAIN_SCENE") != SceneConfig.SceneName) return null;
            return new[]
            {
                Viz.GetCurrentStop(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime),
                Viz.GetCurrentStop(SceneConfig.LayerSonDakika, SceneConfig.SonDakikaLayerStopsByTime)
            };
        }

        /// <summary>
        /// Layer director'ını bulunduğu duraktan hedef durağa götürür. Bulunduğu durak director
        /// zamanından okunur; böylece butonlar hangi sırayla basılırsa basılsın doğru çalışır.
        /// </summary>
        public void GoLayer(string layer, IDictionary<int, string> stopsByTime, string targetStop)
        {
            string current = WaitForStop(layer, stopsByTime);
            if (current == targetStop) return;
            Viz.GotoTrio(layer, current, targetStop);
            // Hedef durağa varana kadar bekle (ardışık geçişler birbirini kesmesin)
            WaitForStop(layer, stopsByTime, targetStop);
            var h = Log;
            if (h != null) h(layer + ": " + current + " → " + targetStop);
        }
    }
}

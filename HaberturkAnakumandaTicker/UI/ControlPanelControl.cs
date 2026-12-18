using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>
    /// Yayın kontrol sekmesi: VizTicker bağlantısı, ana ticker gönder / ver / al.
    /// Viz'e giden yazma komutları sadece "izin ver" kutusu işaretliyken gönderilir.
    /// </summary>
    public partial class ControlPanelControl : UserControl
    {
        private const int MaxLogLines = 500;

        private readonly TickerMessageRepository _messages = new TickerMessageRepository();
        private readonly CategoryRepository _categories = new CategoryRepository();

        private VizEngineClient _viz;
        private VizTickerManager _ticker;
        private Broadcaster _broadcaster;

        public ControlPanelControl()
        {
            InitializeComponent();
            UpdateState();
        }

        /// <summary>MainForm'daki ortak bağlantıları verir.</summary>
        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            _viz = broadcaster.Viz;
            _ticker = broadcaster.Ticker;
            _broadcaster.Log += AddLog;
            _ticker.Log += AddLog;
            _ticker.EventReceived += OnTickerEvent;
            chkAllowWrite.Checked = !_viz.ReadOnly;
            UpdateState();
        }

        // ------------------------------------------------------------------ bağlantı

        private void btnTickerConnect_Click(object sender, EventArgs e)
        {
            try
            {
                _ticker.Connect();
            }
            catch (Exception ex)
            {
                AddLog("HATA: " + ex.Message);
                Ui.Error(ex);
            }
            UpdateState();
        }

        private void chkAllowWrite_CheckedChanged(object sender, EventArgs e)
        {
            if (_viz == null) return;
            if (!chkAllowWrite.Checked && _broadcaster.ActiveSponsor != null)
            {
                chkAllowWrite.Checked = true;
                Ui.Info("Canlı pencereye dönüş için önce sponsoru alın veya bitmesini bekleyin.");
                return;
            }
            _viz.ReadOnly = !chkAllowWrite.Checked;
            AddLog(_viz.ReadOnly ? "Viz: salt okunur mod." : "Viz: yazma komutlarına izin verildi (" + _viz.Host + ":" + VizEngineClient.Port + ").");
            UpdateState();
        }

        private void chkLegacyTr_CheckedChanged(object sender, EventArgs e)
        {
            TickerXml.LegacyTurkishEncoding = chkLegacyTr.Checked;
            AddLog("Eski Türkçe dönüşümü: " + (chkLegacyTr.Checked ? "açık" : "kapalı"));
        }

        // ------------------------------------------------------------------ ana ticker

        private void btnSendMain_Click(object sender, EventArgs e)
        {
            Run("Ana ticker gönder", () =>
            {
                var categories = _categories.GetAll(true);
                string skipped;
                var messages = _messages.GetPlayable(MessageType.MAIN, out skipped, categories);
                if (skipped != "") AddLog(skipped);
                var groups = TickerPlaylistBuilder.BuildMain(categories, messages);
                if (groups.Count == 0)
                {
                    throw new VizException("Yayına gidecek aktif ana ticker mesajı yok.\n" + skipped);
                }
                _ticker.ReplaceAll(SceneConfig.Main.ElementSource, groups);
            });
        }

        private void btnMainIn_Click(object sender, EventArgs e)
        {
            RunViz("Ticker VER", () => _broadcaster.TakeInAsync(MessageType.MAIN));
        }

        private void btnMainOut_Click(object sender, EventArgs e)
        {
            RunViz("Ticker AL", () => _broadcaster.TakeOutAsync(MessageType.MAIN));
        }

        // ------------------------------------------------------------------ son dakika tek

        private void btnSdTekSend_Click(object sender, EventArgs e)
        {
            Run("SD Tek gönder", () =>
            {
                var groups = TickerPlaylistBuilder.BuildSimple(MessageType.SD_TEK, _messages.GetPlayable(MessageType.SD_TEK));
                if (groups.Count == 0)
                {
                    throw new VizException("Yayına gidecek aktif 'Son Dakika Tek' mesajı yok.");
                }
                _ticker.ReplaceAll(SceneConfig.SdTek.ElementSource, groups);
            });
        }

        /// <summary>Son dakika bandı ana bandın yerine gelir (MainTickerLayer → SDTEK).</summary>
        private void btnSdTekIn_Click(object sender, EventArgs e)
        {
            RunViz("SD Tek VER", () => _broadcaster.TakeInAsync(MessageType.SD_TEK));
        }

        /// <summary>Ana haber bandına geri döner (MainTickerLayer → TICKER).</summary>
        private void btnSdTekOut_Click(object sender, EventArgs e)
        {
            RunViz("SD Tek AL", () => _broadcaster.TakeOutAsync(MessageType.SD_TEK));
        }

        private void btnSdTekClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Son Dakika Tek mesajları silinsin mi?")) return;
            Run("SD Tek temizle", () => _ticker.Clear(SceneConfig.SdTek.ElementSource));
        }

        // ------------------------------------------------------------------ birazdan

        private void btnBirazdanSend_Click(object sender, EventArgs e)
        {
            Run("Birazdan gönder", () =>
            {
                var groups = TickerPlaylistBuilder.BuildSimple(MessageType.BIRAZDAN, _messages.GetPlayable(MessageType.BIRAZDAN));
                if (groups.Count == 0)
                {
                    throw new VizException("Yayına gidecek aktif 'Birazdan' mesajı yok.");
                }
                _ticker.ReplaceAll(SceneConfig.Birazdan.ElementSource, groups);
            });
        }

        /// <summary>Birazdan bandı ana bandın yerine gelir (MainTickerLayer → BIRAZDAN).</summary>
        private void btnBirazdanIn_Click(object sender, EventArgs e)
        {
            RunViz("Birazdan VER", () => _broadcaster.TakeInAsync(MessageType.BIRAZDAN));
        }

        /// <summary>Ana haber bandına geri döner (MainTickerLayer → TICKER).</summary>
        private void btnBirazdanOut_Click(object sender, EventArgs e)
        {
            RunViz("Birazdan AL", () => _broadcaster.TakeOutAsync(MessageType.BIRAZDAN));
        }

        private void btnBirazdanClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Birazdan mesajları silinsin mi?")) return;
            Run("Birazdan temizle", () => _ticker.Clear(SceneConfig.Birazdan.ElementSource));
        }

        // ------------------------------------------------------------------ son dakika çift

        private void btnSdCiftSend_Click(object sender, EventArgs e)
        {
            Run("SD Çift gönder", () =>
            {
                var groups = TickerPlaylistBuilder.BuildSimple(MessageType.SD_CIFT, _messages.GetPlayable(MessageType.SD_CIFT));
                if (groups.Count == 0)
                {
                    throw new VizException("Yayına gidecek aktif 'Son Dakika Çift' mesajı yok.");
                }
                _ticker.ReplaceAll(SceneConfig.SdCift.ElementSource, groups);
            });
        }

        /// <summary>
        /// Büyük son dakika ekrana gelir (SonDakikaLayerContainer → TickerBuyukSonDakika).
        /// Giriş animasyonu güncel tobleronStatus ile seçilir.
        /// </summary>
        private void btnSdCiftIn_Click(object sender, EventArgs e)
        {
            RunViz("SD Çift VER", () => _broadcaster.TakeInAsync(MessageType.SD_CIFT));
        }

        private void btnSdCiftOut_Click(object sender, EventArgs e)
        {
            RunViz("SD Çift AL", () => _broadcaster.TakeOutAsync(MessageType.SD_CIFT));
        }

        private void btnSdCiftClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Son Dakika Çift mesajları silinsin mi?")) return;
            Run("SD Çift temizle", () => _ticker.Clear(SceneConfig.SdCift.ElementSource));
        }

        // ------------------------------------------------------------------ son dakika KJ

        private void btnSdKjSend_Click(object sender, EventArgs e)
        {
            Run("SD KJ gönder", () =>
            {
                var groups = TickerPlaylistBuilder.BuildSimple(MessageType.SD_KJ, _messages.GetPlayable(MessageType.SD_KJ));
                if (groups.Count == 0)
                {
                    throw new VizException("Yayına gidecek aktif 'Son Dakika KJ' mesajı yok.");
                }
                _ticker.ReplaceAll(SceneConfig.SdKj.ElementSource, groups);
            });
        }

        /// <summary>
        /// Kırmızı iki satırlı son dakika ekrana gelir (SonDakikaLayerContainer → KJSonDakika).
        /// Ekrandayken yeni mesaj gönderilirse sahnedeki INTRO_SD_KJ_CHECK döngüsü onu kendisi
        /// fark edip geçiş animasyonuyla değiştirir.
        /// </summary>
        private void btnSdKjIn_Click(object sender, EventArgs e)
        {
            RunViz("SD KJ VER", () => _broadcaster.TakeInAsync(MessageType.SD_KJ));
        }

        private void btnSdKjOut_Click(object sender, EventArgs e)
        {
            RunViz("SD KJ AL", () => _broadcaster.TakeOutAsync(MessageType.SD_KJ));
        }

        private void btnSdKjClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Son Dakika KJ mesajları silinsin mi?")) return;
            Run("SD KJ temizle", () => _ticker.Clear(SceneConfig.SdKj.ElementSource));
        }

        private void btnMainClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Ana ticker'daki tüm mesajlar silinsin mi?")) return;
            Run("Ana ticker temizle", () => _ticker.Clear(SceneConfig.Main.ElementSource));
        }

        // ------------------------------------------------------------------ yardımcılar

        private void Run(string name, Action action)
        {
            try
            {
                _broadcaster.EnsureLocalForTicker();
                _broadcaster.EnsureEngine();
                if (!_ticker.IsConnected) _ticker.Connect();
                action();
                AddLog(name + ": tamam");
            }
            catch (Exception ex)
            {
                AddLog(name + " HATA: " + ex.Message);
                Ui.Error(ex);
            }
            UpdateState();
        }

        private async void RunViz(string name, Func<Task> action)
        {
            try
            {
                await action();
                AddLog(name + ": tamam");
            }
            catch (OperationCanceledException) { AddLog(name + " beklemesi F12 ile iptal edildi."); }
            catch (Exception ex)
            {
                AddLog(name + " HATA: " + ex.Message);
                Ui.Error(ex);
            }
        }

        private void OnTickerEvent(TickerEvent e)
        {
            lblLastEvent.Text = "Son ticker olayı: " + DateTime.Now.ToString("HH:mm:ss") + "  " + e.Raw;
            // "run <grup>" her geçişte gelir; log'u doldurmasın diye sadece diğerlerini yaz
            if (e.Kind != "run" || e.IsScrollerEmpty)
                AddLog("Ticker: " + e.Raw);
        }

        private void AddLog(string message)
        {
            lstLog.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") + "  " + message);
            while (lstLog.Items.Count > MaxLogLines)
                lstLog.Items.RemoveAt(lstLog.Items.Count - 1);
        }

        internal void SetDatabaseAvailable(bool available)
        {
            btnSendMain.Enabled = btnSdTekSend.Enabled = btnBirazdanSend.Enabled =
                btnSdKjSend.Enabled = btnSdCiftSend.Enabled = available;
        }

        internal void UpdateState()
        {
            bool connected = _ticker != null && _ticker.IsConnected;
            bool allowed = _viz != null && _viz.IsLocal && !_viz.ReadOnly;
            if (_viz != null) chkAllowWrite.Text = "Yazma izni (" + _viz.Host + ":" + VizEngineClient.Port + ")";
            lblTickerStatus.Text = connected ? "VizTicker: bağlı" : allowed ? "VizTicker: bağlı değil" : "VizTicker: devre dışı";
            lblTickerStatus.ForeColor = connected ? btnMainIn.BackColor : lblLastEvent.ForeColor;
            btnTickerConnect.Enabled = allowed && !connected;
        }
    }
}

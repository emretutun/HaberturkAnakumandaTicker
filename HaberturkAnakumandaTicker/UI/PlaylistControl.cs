using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class PlaylistControl : UserControl, IReloadable
    {
        private Broadcaster _broadcaster;
        private MainFeed _shown, _sent;
        private readonly NewscastListener _listener = new NewscastListener();
        private bool _running, _pending, _available, _targetReady;
        private Func<bool> _allowed;
        private NewscastTcp _tcp;
        private int _generation;
        // Aynı aktif az sonra kaydı yeniden VER tetiklemez. AL yalnızca dinleyicinin verdiği grafik içindir.
        private AzSonraRequest _azSeen;
        private bool _azOwned;

        /// <summary>Dinleyici az sonra'yı verdi, güncelledi ya da aldı (Az Sonra sekmesi durumunu yeniler).</summary>
        internal event Action<AzSonraRequest> AzSonraChanged;

        public PlaylistControl() { InitializeComponent(); }

        internal void ShowPanelPreview()
        {
            chkListen.Checked = false;
            lblFeed.Text = "Prova • Dinleyici kapalı";
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            broadcaster.Ticker.ContentChanging += source =>
            {
                if (source == SceneConfig.Main.ElementSource) _sent = null;
                _listener.ForgetOwner(source);
            };
        }

        internal void InvalidateSentList() { _sent = null; }

        internal void SetDatabaseAvailable(bool available)
        {
            _available = available;
            btnPreview.Enabled = btnMainIn.Enabled = available;
            if (!available) lblSummary.Text = "MySQL bağlantısını kontrol edin.";
        }

        public void ReloadData()
        {
            if (_tcp != null) { RequestRefresh(); return; }
            try { Display(MainFeed.Read()); }
            catch (Exception ex) { lblSummary.Text = Ui.FriendlyError(ex); }
        }

        private void Display(MainFeed feed)
        {
            if (!feed.SameAs(_shown))
            {
                var titles = feed.Categories.ToDictionary(c => c.Id, c => c.Title);
                dgvQueue.Rows.Clear();
                foreach (var m in feed.Messages)
                    dgvQueue.Rows.Add(titles[m.CategoryId.Value], m.CreatedAt.ToString("dd.MM HH:mm"), m.Text1);
                dgvQueue.ClearSelection();
                _shown = feed;
            }
            lblSummary.Text = feed.Messages.Count + " haber   •   Kategori içinde en yeni önce. " + feed.Skipped;
        }

        private void Send(MainFeed feed)
        {
            if (feed.Messages.Count == 0) throw new InvalidOperationException("Yayınlanabilir haber yok. " + feed.Skipped);
            _broadcaster.SendMain(TickerPlaylistBuilder.BuildMain(feed.Categories, feed.Messages));
            _sent = feed;
        }

        private void btnPreview_Click(object sender, EventArgs e) { ReloadData(); }

        private async void btnMainIn_Click(object sender, EventArgs e)
        {
            try
            {
                var feed = MainFeed.Read();
                Display(feed);
                Send(feed);
                await _broadcaster.TakeInAsync(MessageType.MAIN);
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private async void btnMainOut_Click(object sender, EventArgs e)
        {
            try { await _broadcaster.TakeOutAsync(MessageType.MAIN); }
            catch (Exception ex) { Ui.Error(ex); }
        }

        internal void PauseListener() { chkListen.Checked = false; }

        internal void StartListening(Func<bool> allowed)
        {
            _allowed = allowed;
            Disposed += (s, e) => _tcp?.Dispose();
            UpdateListener();
        }

        internal void SetTargetReady(bool ready)
        {
            if (_targetReady == ready) return;
            _targetReady = ready;
            if (ready) RequestRefresh();
        }

        private void chkListen_CheckedChanged(object sender, EventArgs e)
        {
            if (_allowed != null) UpdateListener();
        }

        private void UpdateListener()
        {
            _generation++;
            _pending = false;
            _tcp?.Dispose();
            _tcp = null;
            lblFeed.Text = "Dinleyici kapalı";
            if (!chkListen.Checked || IsDisposed) return;
            try
            {
                NewscastTcp source = null;
                source = new NewscastTcp(() =>
                {
                    if (IsDisposed || !IsHandleCreated || !_available) return false;
                    BeginInvoke(new Action(() => { if (_tcp == source) RequestRefresh(); }));
                    return true;
                });
                _tcp = source;
                _listener.Recheck();
                _azSeen = null;
                lblFeed.Text = "TCP 5000 • Dinleniyor";
                RequestRefresh();
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                chkListen.Checked = false;
                lblFeed.Text = "TCP 5000 açılamadı • " + ex.SocketErrorCode;
            }
        }

        // UI iş parçacığında seri çalışır. İşlem sırasında gelen bildirimler son durumu tekrar okutur.
        private async void RequestRefresh()
        {
            if (_tcp == null || !_available || IsDisposed) return;
            _pending = true;
            if (_running) return;
            _running = true;
            try
            {
                while (_pending && _tcp != null && _available && !IsDisposed)
                {
                    _pending = false;
                    await RefreshFromDbAsync();
                }
            }
            finally { _running = false; }
        }

        private async Task RefreshFromDbAsync()
        {
            int generation = _generation;
            Func<bool> current = () => !IsDisposed && _available && _generation == generation;
            Func<bool> ready = () => current() && _allowed() && _broadcaster.Viz.IsConnected &&
                _broadcaster.Viz.IsLocal && !_broadcaster.Viz.ReadOnly;
            try
            {
                if (chkListen.Checked)
                {
                    try
                    {
                        var active = await Task.Run(NewscastFeed.Read);
                        if (!current()) return;
                        AzSonraRequest az = null;
                        string azNote = null;
                        try { az = await Task.Run(NewscastFeed.ReadAzSonra); }
                        catch (Exception ex) { azNote = Ui.FriendlyError(ex); }
                        if (!current()) return;
                        if (ready() && _broadcaster.ReadLayerStates() != null)
                        {
                            _listener.CheckSources(type => _broadcaster.Ticker.HasData(SceneConfig.For(type).ElementSource));
                            await _listener.ApplyAsync(active, PublishAsync, RemoveAsync, ready);
                            if (!current()) return;
                            if (azNote == null && ready())
                            {
                                try { await ApplyAzSonraAsync(az, ready); }
                                catch (Exception ex) { azNote = Ui.FriendlyError(ex); }
                                if (!current()) return;
                            }
                            var shown = active.Keys.Select(k => k.ToString()).ToList();
                            if (az != null) shown.Add("Az sonra");
                            lblFeed.Text = "TCP 5000 • " + (shown.Count == 0 ? "Beklemede" : string.Join(", ", shown)) +
                                (azNote == null ? "" : " • " + azNote);
                        }
                        else lblFeed.Text = "TCP 5000 • Viz bekleniyor";
                    }
                    catch (Exception ex) { if (current()) lblFeed.Text = Ui.FriendlyError(ex); }
                }
                if (!current()) return;
                var feed = await Task.Run(MainFeed.Read);
                if (!current()) return;
                Display(feed);
                if (!ready() || !_broadcaster.IsReady || feed.SameAs(_sent)) return;
                string main = _broadcaster.ReadLayerStates()?[0];
                if (main != SceneConfig.StopMainTicker && main != SceneConfig.StopSdTek && main != SceneConfig.StopBirazdan) return;
                if (feed.Messages.Count > 0) Send(feed);
                else if (main == SceneConfig.StopMainTicker && _sent != null)
                    await _broadcaster.TakeOutAsync(MessageType.MAIN);
            }
            catch (Exception ex) { if (current()) lblSummary.Text = Ui.FriendlyError(ex); }

        }

        private async Task ApplyAzSonraAsync(AzSonraRequest request, Func<bool> ready)
        {
            if (request == null)
            {
                if (!_azOwned) { _azSeen = null; return; }
                _broadcaster.AzSonraOut();
                _azOwned = false;
                _azSeen = null;
            }
            else
            {
                if (request.SameAs(_azSeen)) return;
                // Canlıdan logoluya (ya da tersi) geçişte önce kendi verdiğimiz grafiği al, çıkış bitince yenisini ver.
                if (_azOwned && _broadcaster.IsAzSonraOn() && _broadcaster.AzSonraLoadedScene() != request.Scene)
                {
                    _broadcaster.AzSonraOut();
                    _azOwned = false;
                    await Task.Delay(2100);
                    if (!ready()) return;
                }
                _broadcaster.AzSonraIn(request.Scene, "", request.Top, request.Bottom);
                _azSeen = request;
                _azOwned = true;
            }
            AzSonraChanged?.Invoke(request);
        }

        private async Task PublishAsync(MessageType type, List<TickerMessage> messages)
        {
            if (!_broadcaster.IsReady) throw new VizException("Ticker bağlantısı bekleniyor.");
            if (LayerIndex(type) == 0 && (!_broadcaster.MainHasData || _sent == null))
                Send(MainFeed.Read());
            _broadcaster.Send(type, messages);
            if (_broadcaster.ReadLayerStates()?[LayerIndex(type)] != Broadcaster.StopFor(type))
                await _broadcaster.TakeInAsync(type);
        }

        private Task RemoveAsync(MessageType type)
        {
            var states = _broadcaster.ReadLayerStates();
            if (states == null) throw new VizException("Sahne okunamadı.");
            string stop = states[LayerIndex(type)];
            if (stop == Broadcaster.StopFor(type)) return _broadcaster.TakeOutAsync(type);
            if (string.IsNullOrEmpty(stop)) throw new VizException("Katman geçişte.");
            return Task.CompletedTask;
        }

        private static int LayerIndex(MessageType type)
        {
            return SceneConfig.For(type).Layer == SceneConfig.LayerMain ? 0 : 1;
        }
    }
}

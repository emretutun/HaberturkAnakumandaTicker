using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>
    /// Operatör ekranı: mesajı yaz → listeye ekle → seç → YAYINA AL / YAYINDAN AL.
    /// Yayına al = seçili mesajı ilgili ticker'a gönder + grafiği ekrana al.
    /// </summary>
    public partial class QuickBroadcastControl : UserControl, IReloadable
    {
        private readonly TickerMessageRepository _repo = new TickerMessageRepository();
        private Broadcaster _broadcaster;
        private QuickMode _mode = QuickMode.SonDakika;
        private bool _busy;
        private bool _databaseAvailable;

        public QuickBroadcastControl()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cmbBumper.SelectedIndex = 0;
            cmbRepeat.SelectedIndex = 0;
            ApplyMode();
        }

        private static readonly int[] RepeatCounts = { -1, 1, 3, 5 };

        /// <summary>Seçili tekrar sayısı; -1 = operatör alana kadar döner. KJ bandında kullanılmaz.</summary>
        private int Repeat
        {
            get { return IsKj ? -1 : RepeatCounts[Math.Max(0, cmbRepeat.SelectedIndex)]; }
        }

        internal void SetDatabaseAvailable(bool available)
        {
            _databaseAvailable = available;
            btnRefresh.Enabled = available;
            UpdateDraft();
            UpdateSelection();
        }

        [Category("Ticker")]
        [DefaultValue(QuickMode.SonDakika)]
        public QuickMode Mode
        {
            get { return _mode; }
            set { _mode = value; ApplyMode(); }
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            _broadcaster.Ticker.ContentChanging += source =>
            {
                if (_lastSent != null && SceneConfig.For(_lastSent.MessageType).ElementSource == source)
                    _lastSent = null;
            };
            _broadcaster.AutoTakenOut += type =>
            {
                if (IsDisposed || type != CurrentType) return;
                try { RefreshOnAir(_broadcaster.ReadLayerStates()); }
                catch (VizException) { /* durum bir sonraki yenilemede okunur */ }
            };
        }

        /// <summary>Şu an seçili mesaj tipi.</summary>
        private MessageType CurrentType
        {
            get
            {
                if (_mode == QuickMode.Birazdan) return MessageType.BIRAZDAN;
                return rbKj.Checked ? MessageType.SD_KJ : MessageType.SD_TEK;
            }
        }

        private bool IsKj { get { return CurrentType == MessageType.SD_KJ; } }

        private void ApplyMode()
        {
            bool sd = _mode == QuickMode.SonDakika;
            lblTitle.Text = sd ? "Son Dakika" : "Birazdan";
            rbTek.Visible = rbKj.Visible = sd;

            lblText1.Text = IsKj ? "Üst satır" : "Metin";
            lblText2.Visible = txtText2.Visible = lblCount2.Visible = IsKj;
            lblBumper.Visible = cmbBumper.Visible = IsKj;
            lblRepeat.Visible = cmbRepeat.Visible = !IsKj;
            lblListHint.Visible = !IsKj;
            colText1.HeaderText = IsKj ? "Üst satır" : "Metin";
            colText2.Visible = colBumper.Visible = IsKj;
            UpdateDraft();
            UpdateSelection();
        }

        private void draft_TextChanged(object sender, EventArgs e)
        {
            UpdateDraft();
        }

        private void UpdateDraft()
        {
            // Yapıştırılan metni kesmeden fazla karakteri göster.
            int limit = IsKj ? 40 : 500;
            int first = txtText1.Text.Trim().Length;
            int second = txtText2.Text.Trim().Length;
            bool tooLong = first > limit || (IsKj && second > 62);
            lblCount1.Text = first + " / " + limit;
            lblCount2.Text = second + " / 62";
            lblCount1.ForeColor = first > limit ? btnOff.BackColor : lblSelected.ForeColor;
            lblCount2.ForeColor = second > 62 ? btnOff.BackColor : lblSelected.ForeColor;
            lblModeHint.Text = tooLong ? "Sınır aşıldı" : "Yeni mesaj";
            lblModeHint.ForeColor = tooLong ? btnOff.BackColor : lblSelected.ForeColor;
            btnSave.Enabled = btnSaveAir.Enabled = _databaseAvailable && !_busy && first > 0 && !tooLong;
        }

        private void action_EnabledChanged(object sender, EventArgs e)
        {
            var button = (Button)sender;
            button.BackColor = button.Enabled ? button.FlatAppearance.BorderColor : dgvList.ColumnHeadersDefaultCellStyle.BackColor;
        }

        // ------------------------------------------------------------------ liste

        public void ReloadData()
        {
            if (!_databaseAvailable || _broadcaster == null) return;
            try
            {
                var keep = Selected;
                var list = _repo.GetPlayable(CurrentType)
                    .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
                    .ToList();
                dgvList.Rows.Clear();
                foreach (var m in list)
                {
                    var r = dgvList.Rows[dgvList.Rows.Add(
                        m.CreatedAt.ToString("dd.MM HH:mm"), m.Text1, m.Text2,
                        m.BumperType == BumperType.Yok ? "" : m.BumperType.ToString())];
                    r.Tag = m;
                }
                dgvList.ClearSelection();
                if (keep != null) SelectById(keep.Id);
            }
            catch (Exception ex)
            {
                dgvList.Rows.Clear();
                Ui.Error(ex);
            }
            UpdateSelection();
        }

        private void dgvList_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var selected = Selected;
            bool valid = selected != null && selected.MessageType == CurrentType;
            btnDelete.Enabled = btnAir.Enabled = _databaseAvailable && !_busy && valid;
            lblMessagesTitle.Text = "Kayıtlı mesajlar (" + dgvList.Rows.Count + ")";
            lblListHint.Text = !_databaseAvailable ? "MySQL bağlantısını yeniden sınayın." : dgvList.Rows.Count == 0
                ? "Listeye mesaj eklemek için yukarıdaki alanı doldurun."
                : "Metni giriş alanına kopyalamak için mesaja çift tıklayın.";
            lblSelected.Text = valid ? "Seçili  •  " + selected.Text1 : "Yayın için listeden bir mesaj seçin.";
        }

        private TickerMessage Selected
        {
            get { return dgvList.SelectedRows.Count > 0 ? dgvList.SelectedRows[0].Tag as TickerMessage : null; }
        }

        private void SelectById(int id)
        {
            foreach (DataGridViewRow r in dgvList.Rows)
            {
                if (((TickerMessage)r.Tag).Id == id) { r.Selected = true; dgvList.CurrentCell = r.Cells[0]; return; }
            }
        }

        // ------------------------------------------------------------------ olaylar

        private void rbType_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;
            ApplyMode();
            RefreshOnAir(_lastLayers);
            ReloadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var m = SaveNew();
            if (m != null) txtText1.Focus();
        }

        private void btnSaveAir_Click(object sender, EventArgs e)
        {
            var m = SaveNew();
            if (m != null) Air(m);
        }

        private void btnAir_Click(object sender, EventArgs e)
        {
            var m = Selected;
            if (m == null) { Ui.Info("Önce listeden bir mesaj seçin."); return; }
            Air(m);
        }

        private void dgvList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Çift tıklama: metni giriş alanına kopyalar (düzeltip yeniden eklemek için)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var m = dgvList.Rows[e.RowIndex].Tag as TickerMessage;
            if (m == null) return;
            txtText1.Text = m.Text1;
            txtText2.Text = m.Text2 ?? "";
            cmbBumper.SelectedIndex = (int)m.BumperType;
            txtText1.Focus();
        }

        private void btnOff_Click(object sender, EventArgs e)
        {
            DoAsync(async () =>
            {
                await _broadcaster.TakeOutAsync(CurrentType);
                RefreshOnAir(_broadcaster.ReadLayerStates());
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var m = Selected;
            if (m == null) return;
            if (!Ui.Confirm("Seçili mesaj silinsin mi?\n\n" + m.Text1)) return;
            try
            {
                _repo.Delete(m.Id);
                ReloadData();
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        // ------------------------------------------------------------------ işlemler

        private TickerMessage SaveNew()
        {
            if (txtText1.Text.Trim() == "")
            {
                Ui.Info((IsKj ? "Üst satır" : "Metin") + " boş olamaz.");
                return null;
            }
            var m = new TickerMessage
            {
                MessageType = CurrentType,
                Text1 = txtText1.Text.Trim(),
                Text2 = IsKj ? txtText2.Text.Trim() : null,
                BumperType = IsKj ? (BumperType)Math.Max(0, cmbBumper.SelectedIndex) : BumperType.Yok,
                IsActive = true
            };
            try
            {
                _repo.Insert(m);
                txtText1.Text = "";
                txtText2.Text = "";
                cmbBumper.SelectedIndex = 0;
                ReloadData();
                SelectById(m.Id);
                return m;
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
                return null;
            }
        }

        /// <summary>Mesajı gönderir ve grafiği ekrana alır.</summary>
        private void Air(TickerMessage m)
        {
            DoAsync(async () =>
            {
                if (m.MessageType != CurrentType) throw new VizException("Mesaj tipi değişti. Yeniden seçin.");
                m = _repo.RequireCurrent(m);
                _broadcaster.Send(m.MessageType, new[] { m }, Repeat);
                await _broadcaster.TakeInAsync(m.MessageType);
                _lastSent = m;
                RefreshOnAir(_broadcaster.ReadLayerStates());
            });
        }

        private string[] _lastLayers;
        private TickerMessage _lastSent;

        internal void RefreshOnAir(string[] layers)
        {
            _lastLayers = layers;
            var type = CurrentType;
            var current = layers == null ? null : layers[SceneConfig.For(type).Layer == SceneConfig.LayerMain ? 0 : 1];
            bool on = current == Broadcaster.StopFor(type);
            if (layers == null || _broadcaster == null || !_broadcaster.Ticker.IsConnected) _lastSent = null;
            lblOnAir.Text = layers == null ? "Durum bilinmiyor" :
                current == null ? "Geçişte…" : on ? "Seçili bant YAYINDA" : "Seçili bant yayında değil";
            if (on && _lastSent?.MessageType == type)
            {
                lblOnAir.Text = "YAYINDA  •  " + _lastSent.Text1;
            }
            lblOnAir.ForeColor = on ? btnOff.BackColor : lblSelected.ForeColor;
        }

        private async void DoAsync(Func<Task> action)
        {
            if (_busy) return;
            if (_broadcaster == null) { Ui.Info("Yayın bağlantısı hazır değil."); return; }
            _busy = true;
            UpdateDraft();
            UpdateSelection();
            btnOff.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                await action();
            }
            catch (OperationCanceledException) { /* F12 bekleyen geçişin yerini aldı. */ }
            catch (Exception ex)
            {
                Ui.Error(ex);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed)
                {
                    btnOff.Enabled = true;
                    UpdateDraft();
                    UpdateSelection();
                    Cursor = Cursors.Default;
                }
            }
        }
    }

    public enum QuickMode
    {
        SonDakika,
        Birazdan
    }
}

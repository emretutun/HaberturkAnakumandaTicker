using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>
    /// Yayın listesi (ana ticker kuyruğu):
    ///  1) Tarih aralığı (haberin girildiği tarih) ve kategori başına adet seçilir.
    ///  2) "Listele ve seç" aralıktaki haberleri kategori başına en yeni 500 kayıtla sınırlar,
    ///     her kategoride en yeni N tanesi otomatik işaretlenir.
    ///  3) Operatör işaretleri düzeltebilir (ör. dünün 11. haberini de ekler).
    ///  4) "Ana Ticker'a Gönder": sadece işaretliler, kategori sırasıyla gönderilir.
    /// Adet + saat ayarları isimli şablon olarak saklanabilir.
    /// </summary>
    public partial class PlaylistControl : UserControl, IReloadable
    {
        private const int MaxListPerCategory = 500;

        /// <summary>
        /// Kulakçıklı (ayraçlı) kategorilerde en az bu kadar haber gönderilir. Sahnede yeni kategorinin
        /// ayracı önceki başlığı "SHOW 0" ile anında kapatıyor; kategori kısa kalırsa kulakçık
        /// ekrandan çıkmadan kesiliyor. Kulakçıksız (ayraçsız) kategoriler bu kurala tabi değil.
        /// </summary>
        public const int MinPerTaggedCategory = Category.MinPerTaggedCategory;

        /// <summary>Kulakçıklı kategoride 1..(min-1) girilirse min'e çıkarır; 0 = gönderme.</summary>
        private static int NormalizeCount(Category c, int n)
        {
            if (n <= 0) return 0;
            return c.TooFewMessages(n) ? MinPerTaggedCategory : n;
        }

        private readonly CategoryRepository _categories = new CategoryRepository();
        private readonly TickerMessageRepository _messages = new TickerMessageRepository();
        private readonly PlaylistTemplateRepository _templates = new PlaylistTemplateRepository();

        private Broadcaster _broadcaster;
        private List<Category> _cats = new List<Category>();
        private Dictionary<int, int> _previewCounts;
        private bool _filling;
        private bool _rangeInitialized;

        public PlaylistControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// "ANA BANDI VER" ancak bu oturumda liste ana banda gönderildikten sonra açılır;
        /// böylece reji boş/eski bandı yanlışlıkla ekrana veremez.
        /// </summary>
        private void SetMainInEnabled(bool enabled)
        {
            btnMainIn.Enabled = enabled;
        }

        private void action_EnabledChanged(object sender, EventArgs e)
        {
            var button = (Button)sender;
            button.BackColor = button.Enabled ? button.FlatAppearance.BorderColor : dgvQueue.ColumnHeadersDefaultCellStyle.BackColor;
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
            _broadcaster.Ticker.ContentChanging += source =>
            {
                if (source == SceneConfig.Main.ElementSource) InvalidateSentList();
            };
        }

        internal void InvalidateSentList()
        {
            if (btnMainIn.Enabled) lblSummary.Text = "Ana bant içeriği değişti. Seçili listeyi tekrar gönderin.";
            SetMainInEnabled(false);
        }

        internal void SetDatabaseAvailable(bool available)
        {
            if (tlpFilters.Enabled == available) return;
            tlpFilters.Enabled = tlpSelection.Enabled = available;
            dgvQueue.Visible = lblQueueCount.Visible = btnClearChecks.Visible = available;
            if (available)
            {
                if (dgvQueue.Rows.Count == 0) ResetQueue();
                else UpdateSelection();
            }
            else
            {
                btnSend.Enabled = false;
                lblSummary.Text = "MySQL bağlantısını alt çubuktan yeniden sınayın.";
            }
        }

        private async void btnMainIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_broadcaster == null || !_broadcaster.MainHasData)
                {
                    SetMainInEnabled(false);
                    throw new InvalidOperationException("Önce listeyi seçili hedefe gönderin.");
                }
                await _broadcaster.TakeInAsync(MessageType.MAIN);
                lblSummary.Text = DateTime.Now.ToString("HH:mm:ss") + "  Ana bant ekranda.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private async void btnMainOut_Click(object sender, EventArgs e)
        {
            try
            {
                if (_broadcaster == null) throw new InvalidOperationException("Yayın bağlantısı hazır değil.");
                await _broadcaster.TakeOutAsync(MessageType.MAIN);
                lblSummary.Text = DateTime.Now.ToString("HH:mm:ss") + "  Ana bant ekrandan alındı.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Ui.Error(ex); }
        }

        // ------------------------------------------------------------------ yükleme

        public void ReloadData()
        {
            if (_broadcaster == null) return;
            try
            {
                if (!_rangeInitialized)
                {
                    ApplyHours((int)numHours.Value);
                    _rangeInitialized = true;
                }
                var oldCounts = ReadCounts();
                var current = _categories.GetAll(true);
                if (!SameCategories(_cats, current)) ResetQueue();
                _cats = current;
                _filling = true;
                dgvCounts.Rows.Clear();
                foreach (var c in _cats)
                {
                    int count;
                    oldCounts.TryGetValue(c.Id, out count);
                    var r = dgvCounts.Rows[dgvCounts.Rows.Add(c.Title, "", NormalizeCount(c, count))];
                    r.Tag = c;
                }
                _filling = false;
                RefreshAvailability();
                LoadTemplateList(cmbTemplate.SelectedItem as PlaylistTemplate);
            }
            catch (Exception ex)
            {
                _filling = false;
                Ui.Error(ex);
            }
        }

        private void LoadTemplateList(PlaylistTemplate keep)
        {
            _filling = true;
            cmbTemplate.Items.Clear();
            cmbTemplate.Items.Add("Şablon seçin");
            foreach (var t in _templates.GetAll())
                cmbTemplate.Items.Add(t);
            cmbTemplate.SelectedIndex = 0;
            if (keep != null)
            {
                for (int i = 1; i < cmbTemplate.Items.Count; i++)
                {
                    if (((PlaylistTemplate)cmbTemplate.Items[i]).Id == keep.Id) { cmbTemplate.SelectedIndex = i; break; }
                }
            }
            _filling = false;
        }

        /// <summary>Her kategori için aralıkta kaç uygun haber olduğunu gösterir.</summary>
        private void RefreshAvailability()
        {
            var from = TickerMessageRepository.Minute(dtpFrom.Value);
            var to = TickerMessageRepository.Minute(dtpTo.Value);
            btnPreview.Enabled = from <= to && dgvCounts.Rows.Count > 0;
            if (dgvCounts.Rows.Count == 0)
            {
                lblSummary.Text = "Önce Yönetim ekranında bir kategoriyi etkinleştirin.";
                return;
            }
            if (from > to) lblSummary.Text = "Başlangıç tarihi bitişten sonra olamaz.";
            var counts = from <= to ? _messages.CountForPlaylist(from, to) : new Dictionary<int, int>();
            foreach (DataGridViewRow r in dgvCounts.Rows)
            {
                int n;
                counts.TryGetValue(((Category)r.Tag).Id, out n);
                var cell = r.Cells[colAvailable.Index];
                cell.Value = n;
                cell.ToolTipText = n > MaxListPerCategory ? "En yeni " + MaxListPerCategory + " kayıt listelenir." : "";
            }
        }

        // ------------------------------------------------------------------ olaylar

        private void btnApplyHours_Click(object sender, EventArgs e)
        {
            ApplyHours((int)numHours.Value);
            Safe(RefreshAvailability);
        }

        private void dtpRange_ValueChanged(object sender, EventArgs e)
        {
            if (_filling || _broadcaster == null) return;
            ResetQueue();
            Safe(RefreshAvailability);
        }

        private void dgvCounts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_filling || e.RowIndex < 0 || e.ColumnIndex != colCount.Index) return;
            var row = dgvCounts.Rows[e.RowIndex];
            var cell = row.Cells[colCount.Index];
            int n;
            if (!int.TryParse(Convert.ToString(cell.Value), out n)) n = 0;
            int fixedN = NormalizeCount((Category)row.Tag, n);
            cell.Value = fixedN;
            if (_previewCounts != null)
            {
                int previous;
                _previewCounts.TryGetValue(((Category)row.Tag).Id, out previous);
                if (fixedN != previous) ResetQueue();
            }
            if (fixedN != n && n > 0)
                lblSummary.Text = ((Category)row.Tag).Title + ": kulakçıklı kategoride en az " + MinPerTaggedCategory + " haber gönderilir, " + MinPerTaggedCategory + " yapıldı.";
        }

        private void cmbTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sel = cmbTemplate.SelectedItem as PlaylistTemplate;
            btnTplDelete.Enabled = sel != null;
            if (_filling || sel == null || _broadcaster == null) return;
            Safe(() =>
            {
                ResetQueue();
                var t = _templates.Get(sel.Id);
                if (t == null)
                {
                    LoadTemplateList(null);
                    throw new InvalidOperationException("Seçilen şablon artık mevcut değil.");
                }
                txtTplName.Text = t.Name;
                numHours.Value = Math.Max(numHours.Minimum, Math.Min(numHours.Maximum, t.HoursBack));
                ApplyHours((int)numHours.Value);
                foreach (DataGridViewRow r in dgvCounts.Rows)
                {
                    int count;
                    t.Counts.TryGetValue(((Category)r.Tag).Id, out count);
                    r.Cells[colCount.Index].Value = NormalizeCount((Category)r.Tag, count);
                }
                RefreshAvailability();
                if (btnPreview.Enabled) lblSummary.Text = "Şablon yüklendi. Listele ve seç ile haberleri kontrol edin.";
            });
        }

        private void txtTplName_TextChanged(object sender, EventArgs e)
        {
            btnTplSave.Enabled = !string.IsNullOrWhiteSpace(txtTplName.Text);
        }

        private void btnTplSave_Click(object sender, EventArgs e)
        {
            Safe(() =>
            {
                dgvCounts.EndEdit();
                var t = new PlaylistTemplate
                {
                    Name = txtTplName.Text.Trim(),
                    HoursBack = (int)numHours.Value,
                    Counts = ReadCounts()
                };
                _templates.Save(t);
                LoadTemplateList(t);
                lblSummary.Text = "Şablon kaydedildi: " + t.Name;
            });
        }

        private void btnTplDelete_Click(object sender, EventArgs e)
        {
            var sel = cmbTemplate.SelectedItem as PlaylistTemplate;
            if (sel == null) return;
            if (!Ui.Confirm("'" + sel.Name + "' şablonu silinsin mi?")) return;
            Safe(() =>
            {
                _templates.Delete(sel.Id);
                txtTplName.Text = "";
                LoadTemplateList(null);
            });
        }

        /// <summary>"Listele ve seç"</summary>
        private void btnPreview_Click(object sender, EventArgs e)
        {
            Safe(LoadQueue);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            Safe(() =>
            {
                if (_previewCounts == null) return;
                dgvQueue.EndEdit();

                var selection = CheckedMessages();
                if (selection.Count == 0)
                {
                    Ui.Info("Kuyrukta işaretli haber yok.");
                    return;
                }

                // Kulakçıklı kategorilerde 1-2 haber varsa gönderme: kulakçık ekrandan çıkmadan kesilir.
                var tooFew = _cats
                    .Select(c => new { Category = c, N = selection.Count(m => m.CategoryId == c.Id) })
                    .Where(x => x.Category.TooFewMessages(x.N))
                    .ToList();
                if (tooFew.Count > 0)
                {
                    Ui.Info("Kulakçıklı kategorilerden en az " + MinPerTaggedCategory + " haber gönderilmeli:\n\n" +
                            string.Join("\n", tooFew.Select(x => "• " + x.Category.Title + ": " + x.N + " haber")) +
                            "\n\nKuyrukta bu kategorilerden haber ekleyin ya da hepsinin işaretini kaldırın.");
                    return;
                }
                if (_broadcaster == null) throw new InvalidOperationException("Yayın bağlantısı hazır değil.");
                SetMainInEnabled(false);
                if (!SameCategories(_cats, _categories.GetAll(true)))
                {
                    ResetQueue();
                    ReloadData();
                    throw new InvalidOperationException("Kategoriler değişti. Listeyi yeniden oluşturun.");
                }
                var current = _messages.GetLatestForPlaylist(dtpFrom.Value, dtpTo.Value, MaxListPerCategory);
                if (!SameSelection(selection, current))
                    throw new InvalidOperationException("Seçili haber değişmiş, silinmiş veya artık yayın aralığında değil. Listeyi yeniden oluşturun.");

                var groups = TickerPlaylistBuilder.BuildMain(_cats, selection);
                if (groups.Count != selection.Count)
                    throw new InvalidOperationException("Seçili haberlerin tamamı eşleşmedi. Listeyi yeniden oluşturun.");
                _broadcaster.SendMain(groups);
                SetMainInEnabled(true);
                lblSummary.Text = DateTime.Now.ToString("HH:mm:ss") + "  Gönderildi: " + SummaryText(selection) + "  (" + groups.Count + " grup)";
            });
        }

        // Onay kutusu tıklanınca değer hemen işlensin (yoksa hücreden çıkana kadar beklenir)
        private void dgvQueue_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvQueue.IsCurrentCellDirty && dgvQueue.CurrentCell is DataGridViewCheckBoxCell)
                dgvQueue.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvQueue_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_filling || e.RowIndex < 0 || e.ColumnIndex != colSend.Index) return;
            SetMainInEnabled(false);
            StyleRow(dgvQueue.Rows[e.RowIndex]);
            UpdateSelection();
        }

        private void btnClearChecks_Click(object sender, EventArgs e)
        {
            dgvQueue.EndEdit();
            SetMainInEnabled(false);
            _filling = true;
            try
            {
                foreach (DataGridViewRow row in dgvQueue.Rows)
                {
                    row.Cells[colSend.Index].Value = false;
                    StyleRow(row);
                }
            }
            finally { _filling = false; }
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var selected = CheckedMessages();
            lblQueueCount.Text = selected.Count + " / " + dgvQueue.Rows.Count + " haber seçili";
            btnClearChecks.Enabled = selected.Count > 0;
            btnSend.Enabled = _previewCounts != null && selected.Count > 0;
            lblSummary.Text = dgvQueue.Rows.Count == 0 ? "Bu aralıkta uygun haber bulunamadı." :
                selected.Count == 0 ? "Yayın listesinden göndereceğiniz haberleri işaretleyin." :
                SummaryText(selected);
        }

        // ------------------------------------------------------------------ kuyruk

        // Tarih/adet değişince önceki işaretler farklı bir aralık adına gönderilmemeli.
        private void ResetQueue()
        {
            _previewCounts = null;
            btnSend.Enabled = false;
            btnClearChecks.Enabled = false;
            lblQueueCount.Text = "0 haber seçili";
            SetMainInEnabled(false);
            dgvQueue.Rows.Clear();
            lblSummary.Text = "Şablon seçin veya adetleri girip haberleri listeleyin.";
        }

        private static bool SameCategories(List<Category> previous, List<Category> current)
        {
            return previous.Count == current.Count && previous.Zip(current, (a, b) =>
                a.Id == b.Id && a.Title == b.Title && a.SortOrder == b.SortOrder &&
                a.SeparatorTemplate == b.SeparatorTemplate).All(same => same);
        }

        internal static bool SameSelection(IEnumerable<TickerMessage> selected, IEnumerable<TickerMessage> available)
        {
            var current = available.ToDictionary(m => m.Id);
            return selected.All(m =>
            {
                TickerMessage item;
                return current.TryGetValue(m.Id, out item) && m.MatchesContent(item);
            });
        }

        /// <summary>
        /// Aralıktaki haberleri kategori sırasıyla (kategori içinde en yeni üstte) listeler,
        /// her kategoride en yeni N tanesini işaretler. Adet 0 olan kategoriler de listelenir
        /// (elle eklenebilsin diye) ama işaretlenmez.
        /// </summary>
        private void LoadQueue()
        {
            dgvCounts.EndEdit();
            ResetQueue();
            var from = TickerMessageRepository.Minute(dtpFrom.Value);
            var to = TickerMessageRepository.Minute(dtpTo.Value);
            if (from > to) throw new ArgumentException("Başlangıç tarihi bitişten sonra olamaz.");
            var counts = ReadCounts();
            if (counts.Values.Any(n => n > MaxListPerCategory))
                throw new ArgumentException("Her kategoriden en fazla " + MaxListPerCategory + " haber seçilebilir.");
            var missing = new List<string>();
            var byCategory = _messages.GetLatestForPlaylist(from, to, MaxListPerCategory).ToLookup(m => m.CategoryId);

            _filling = true;
            foreach (var c in _cats.OrderBy(x => x.SortOrder))
            {
                int wanted;
                counts.TryGetValue(c.Id, out wanted);
                wanted = NormalizeCount(c, wanted);
                var list = byCategory[c.Id].ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    var m = list[i];
                    var r = dgvQueue.Rows[dgvQueue.Rows.Add(i < wanted, c.Title, m.CreatedAt.ToString("dd.MM HH:mm"), m.Text1)];
                    r.Tag = m;
                    StyleRow(r);
                }
                if (wanted > list.Count) missing.Add(c.Title + " (" + list.Count + "/" + wanted + ")");
            }
            _filling = false;
            _previewCounts = counts;
            UpdateSelection();
            if (missing.Count > 0) lblSummary.Text += "   Eksik: " + string.Join(", ", missing);
        }

        /// <summary>İşaretli haberler, kuyruktaki sırayla (kategori sırası, en yeni önce).</summary>
        private List<TickerMessage> CheckedMessages()
        {
            var result = new List<TickerMessage>();
            foreach (DataGridViewRow r in dgvQueue.Rows)
            {
                if (Convert.ToBoolean(r.Cells[colSend.Index].Value))
                    result.Add((TickerMessage)r.Tag);
            }
            return result;
        }

        private string SummaryText(List<TickerMessage> selection)
        {
            var parts = new List<string>();
            foreach (var c in _cats.OrderBy(x => x.SortOrder))
            {
                int n = selection.Count(m => m.CategoryId == c.Id);
                if (n > 0) parts.Add(c.Title + " " + n);
            }
            return selection.Count + " haber" + (parts.Count > 0 ? " (" + string.Join(", ", parts) + ")" : "");
        }

        private void StyleRow(DataGridViewRow r)
        {
            bool on = Convert.ToBoolean(r.Cells[colSend.Index].Value);
            r.DefaultCellStyle.ForeColor = on ? dgvQueue.DefaultCellStyle.ForeColor : lblSummary.ForeColor;
        }

        // ------------------------------------------------------------------ yardımcılar

        private void ApplyHours(int hours)
        {
            ResetQueue();
            _filling = true;
            var now = DateTime.Now;
            dtpTo.Value = now;
            dtpFrom.Value = now.AddHours(-hours);
            _filling = false;
        }

        private Dictionary<int, int> ReadCounts()
        {
            var d = new Dictionary<int, int>();
            foreach (DataGridViewRow r in dgvCounts.Rows)
            {
                int n;
                if (int.TryParse(Convert.ToString(r.Cells[colCount.Index].Value), out n) && n > 0)
                    d[((Category)r.Tag).Id] = n;
            }
            return d;
        }

        private void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                _filling = false;
                Ui.Error(ex);
            }
        }
    }
}

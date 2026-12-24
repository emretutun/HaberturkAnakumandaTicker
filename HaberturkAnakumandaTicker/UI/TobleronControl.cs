using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>
    /// Operatör ekranı: ekonomi değerlerini yaz → kaydet ve gönder → TOBLERON VER / AL.
    /// Ad, logo kodu, ondalık ve sıra Yönetim > Ekonomi'den düzenlenir.
    /// </summary>
    public partial class TobleronControl : UserControl, IReloadable
    {
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");
        private const int ChangeUp = 0, ChangeDown = 1, ChangeSame = 2;   // colChange öğe sırası

        private readonly EconomyItemRepository _repo = new EconomyItemRepository();
        private TobleronController _tob;
        private bool _filling;
        private bool _dirty;
        private bool _databaseAvailable;

        /// <summary>
        /// Operatörün tabloda değiştirdiği satırlar. Kaydederken sadece bunlar DB'ye yazılır;
        /// diğer satırlar DB'den taze okunur (DB'de elle yapılan değişiklik ezilmesin).
        /// </summary>
        private readonly HashSet<int> _edited = new HashSet<int>();
        private readonly HashSet<int> _editedValues = new HashSet<int>();

        public TobleronControl()
        {
            InitializeComponent();
        }

        public void Initialize(TobleronController tobleron)
        {
            _tob = tobleron;
            _tob.ItemSent += item =>
            {
                lblNow.Text = "Sırada: " + item.DisplayName;
                lblNow.ForeColor = btnIn.BackColor;
            };
            _tob.Error += msg =>
            {
                lblNow.Text = "HATA: " + msg;
                lblNow.ForeColor = btnOut.BackColor;
            };
            _tob.Stopped += () =>
            {
                lblNow.Text = "Döngü durdu";
                lblNow.ForeColor = ForeColor;
            };
            SetDatabaseAvailable(_databaseAvailable);
        }

        internal void SetDatabaseAvailable(bool available)
        {
            _databaseAvailable = available;
            btnSaveSend.Enabled = btnIn.Enabled = available;
            btnSaveSend.BackColor = available ? btnSaveSend.FlatAppearance.BorderColor : dgvItems.ColumnHeadersDefaultCellStyle.BackColor;
            btnIn.BackColor = available ? btnIn.FlatAppearance.BorderColor : dgvItems.ColumnHeadersDefaultCellStyle.BackColor;
            tmrPoll.Enabled = available && chkAuto.Checked && _tob != null && !DesignMode &&
                System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime;
            lblPoll.Text = !available ? "Veritabanı bağlı değil" :
                chkAuto.Checked ? "Güncelleme bekleniyor" : "Otomatik güncelleme kapalı";
        }

        internal void ResetSession()
        {
            if (_tob == null) return;
            if (_tob.Running) _tob.StopRotation();
            _sent.Clear();
            lblNow.Text = "Durum bilinmiyor";
            lblNow.ForeColor = ForeColor;
        }

        // ------------------------------------------------------------------ otomatik güncelleme

        /// <summary>Viz'e en son yazılan hali (id → imza). Değişeni bulmak için.</summary>
        private readonly Dictionary<int, EconomyItem> _sent = new Dictionary<int, EconomyItem>();

        private static string Signature(EconomyItem i)
        {
            return i.ShmBaseKey + "|" + i.DisplayName + "|" + i.DecimalPlaces + "|" +
                   (i.Value.HasValue ? i.Value.Value.ToString(CultureInfo.InvariantCulture) : "") + "|" +
                   Math.Sign(i.Change) + "|" + i.IsActive + "|" + i.SortOrder;
        }

        private void Remember(IEnumerable<EconomyItem> items)
        {
            _sent.Clear();
            foreach (var i in items) _sent[i.Id] = i.Clone();
        }

        private void chkAuto_CheckedChanged(object sender, EventArgs e)
        {
            SetDatabaseAvailable(_databaseAvailable);
        }

        /// <summary>
        /// 2 sn'de bir DB'yi okur; değişen veri varsa yerel Viz'e yazar. Değer değişip yön
        /// değişmemişse yön eski/yeni değere göre otomatik belirlenir (▲ / ▼ / =) ve DB'ye kaydedilir.
        /// </summary>
        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            if (!tmrPoll.Enabled) return;
            if (_tob == null || !_tob.IsReady) { lblPoll.Text = "Yayın bağlantısı bekleniyor"; return; }
            try
            {
                var items = _repo.GetAll();
                var changed = new List<string>();
                foreach (var i in items)
                {
                    EconomyItem old;
                    if (!_sent.TryGetValue(i.Id, out old)) { changed.Add(i.DisplayName); continue; }
                    if (Signature(old) == Signature(i)) continue;
                    // Finans tablosundan gelen kalemin yönü de oradan gelir; hesaplanmaz.
                    if (!i.IsLive && i.Value.HasValue && old.Value.HasValue && i.Value != old.Value && Math.Sign(i.Change) == Math.Sign(old.Change))
                    {
                        int direction = Math.Sign(i.Value.Value - old.Value.Value);
                        if (direction != i.Change && !_repo.TryUpdateDirection(i, direction))
                        {
                            lblPoll.Text = "Veri değişti. Sonraki kontrolde tekrar okunacak.";
                            return;
                        }
                    }
                    changed.Add(i.DisplayName);
                }
                if (changed.Count > 0 || _sent.Count != items.Count)
                {
                    _tob.WriteValues(items);
                    Remember(items);
                    if (!_dirty && !dgvItems.IsCurrentCellInEditMode) FillGrid(items);
                    else RefreshUntouchedRows(items);
                    lblPoll.Text = DateTime.Now.ToString("HH:mm:ss") + " güncellendi: " + string.Join(", ", changed);
                }
                else
                {
                    lblPoll.Text = DateTime.Now.ToString("HH:mm:ss") + " değişiklik yok";
                }
            }
            catch (Exception ex)
            {
                lblPoll.Text = "HATA: " + ex.Message;
            }
        }

        // ------------------------------------------------------------------ liste

        public void ReloadData()
        {
            if (_dirty && !Ui.Confirm("Kaydedilmemiş değişiklikler var. Yeniden yüklensin mi?")) return;
            try
            {
                FillGrid(_repo.GetAll());
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
            }
        }

        private void FillGrid(List<EconomyItem> items)
        {
            _filling = true;
            try
            {
                dgvItems.Rows.Clear();
                foreach (var i in items)
                {
                    var r = dgvItems.Rows[dgvItems.Rows.Add(i.DisplayName, FormatValue(i), colChange.Items[ChangeIndex(i.Change)], i.IsActive, i.LogoCode)];
                    r.Tag = i;
                    LockLiveCells(r, i);
                }
                _edited.Clear();
                _editedValues.Clear();
                SetDirty(false);
            }
            finally { _filling = false; }
        }

        /// <summary>Operatörün dokunmadığı satırları DB'deki güncel değerlerle yeniler.</summary>
        private void RefreshUntouchedRows(List<EconomyItem> fresh)
        {
            var byId = fresh.ToDictionary(i => i.Id);
            _filling = true;
            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                var old = (EconomyItem)r.Tag;
                EconomyItem i;
                if (_edited.Contains(old.Id) || !byId.TryGetValue(old.Id, out i)) continue;
                if (r.Cells[colValue.Index].IsInEditMode) continue;
                r.Cells[colName.Index].Value = i.DisplayName;
                r.Cells[colValue.Index].Value = FormatValue(i);
                r.Cells[colChange.Index].Value = colChange.Items[ChangeIndex(i.Change)];
                r.Cells[colActive.Index].Value = i.IsActive;
                r.Cells[colLogo.Index].Value = i.LogoCode;
                r.Tag = i;
                LockLiveCells(r, i);
            }
            _filling = false;
        }

        /// <summary>Fiyatı finans tablosundan gelen satırda değer ve yön elle değiştirilemez.</summary>
        private void LockLiveCells(DataGridViewRow r, EconomyItem i)
        {
            r.Cells[colValue.Index].ReadOnly = i.IsLive;
            r.Cells[colChange.Index].ReadOnly = i.IsLive;
            r.Cells[colValue.Index].ToolTipText = i.IsLive ? "Finans tablosundan geliyor: " + i.SecCode : "";
        }

        internal static string FormatValue(EconomyItem i)
        {
            return i.Value.HasValue ? i.Value.Value.ToString("F" + (i.DecimalPlaces ?? 2), Tr) : "";
        }

        private static int ChangeIndex(int change)
        {
            return change > 0 ? ChangeUp : change < 0 ? ChangeDown : ChangeSame;
        }

        /// <summary>
        /// "14.300,55" ve "14300,55" (Türkçe) ile "48.7001" (nokta ondalık) kabul edilir:
        /// virgül varsa ondalık ayracı virgüldür, yoksa nokta.
        /// </summary>
        internal static bool TryParseValue(string s, out decimal value)
        {
            s = (s ?? "").Trim();
            value = 0;
            if (s.Contains(","))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(s, @"^[+-]?(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+),[0-9]+$"))
                    return false;
                s = s.Replace(".", "").Replace(",", ".");
            }
            return decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Tablodaki değerleri doğrular ve model listesine çevirir. Hata varsa null.</summary>
        private List<EconomyItem> ReadGrid()
        {
            dgvItems.EndEdit();
            var list = new List<EconomyItem>();
            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                var i = ((EconomyItem)r.Tag).Clone();
                if (!_edited.Contains(i.Id)) continue;
                string text = Convert.ToString(r.Cells[colValue.Index].Value);
                // Yalnız yön veya aktiflik değiştiyse gösterim için yuvarlanan fiyatı DB'ye yazma.
                if (_editedValues.Contains(i.Id) && text.Trim() == "") i.Value = null;
                else if (_editedValues.Contains(i.Id))
                {
                    decimal v;
                    if (!TryParseValue(text, out v))
                    {
                        Ui.Info(i.DisplayName + ": değer sayı olmalı (örnek: 14.300,55 ya da 48,7001).");
                        dgvItems.CurrentCell = r.Cells[colValue.Index];
                        return null;
                    }
                    i.Value = v;
                }
                int idx = colChange.Items.IndexOf(r.Cells[colChange.Index].Value);
                i.Change = idx == ChangeUp ? 1 : idx == ChangeDown ? -1 : 0;
                i.IsActive = Convert.ToBoolean(r.Cells[colActive.Index].Value);
                list.Add(i);
            }
            return list;
        }

        private void SetDirty(bool dirty)
        {
            _dirty = dirty;
            btnSaveSend.Text = dirty ? "Kaydet ve gönder *" : "Kaydet ve gönder";
        }

        // ------------------------------------------------------------------ olaylar

        private void dgvItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Onay kutusu / açılır liste değişince hemen işlensin
            if (dgvItems.IsCurrentCellDirty && !(dgvItems.CurrentCell is DataGridViewTextBoxCell))
                dgvItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_filling || e.RowIndex < 0) return;
            _edited.Add(((EconomyItem)dgvItems.Rows[e.RowIndex].Tag).Id);
            SetDirty(true);

            // Değer değişince yönü kayıtlı değere göre öner (operatör yine elle değiştirebilir)
            if (e.ColumnIndex == colValue.Index)
            {
                var row = dgvItems.Rows[e.RowIndex];
                var item = (EconomyItem)row.Tag;
                _editedValues.Add(item.Id);
                decimal v;
                if (item.Value.HasValue && TryParseValue(Convert.ToString(row.Cells[colValue.Index].Value), out v))
                {
                    _filling = true;
                    row.Cells[colChange.Index].Value = colChange.Items[ChangeIndex(decimal.Compare(v, item.Value.Value))];
                    _filling = false;
                }
            }
        }

        private void btnSaveSend_Click(object sender, EventArgs e)
        {
            SaveAndSend();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            var items = Save();
            if (items == null) return;
            Do(() =>
            {
                _tob.TakeIn(items);
                Remember(items);
                lblNow.ForeColor = btnIn.BackColor;
            });
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            Do(() =>
            {
                _tob.TakeOut();
                lblNow.Text = "Yayında değil";
                lblNow.ForeColor = ForeColor;
            });
        }

        // ------------------------------------------------------------------ işlemler

        /// <summary>Değerleri DB'ye kaydeder. Hata varsa null.</summary>
        private List<EconomyItem> Save()
        {
            var items = ReadGrid();
            if (items == null) return null;
            try
            {
                if (items.Count > 0) _repo.UpdateValues(items);
                var fresh = _repo.GetAll();
                FillGrid(fresh);
                return fresh;
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
                return null;
            }
        }

        private void SaveAndSend()
        {
            var items = Save();
            if (items == null) return;
            Do(() =>
            {
                _tob.WriteValues(items);
                Remember(items);
                if (!_tob.Running) lblNow.Text = "Değerler gönderildi (tobleron ekranda değil)";
            });
        }

        private void Do(Action action)
        {
            if (_tob == null) { Ui.Info("Yayın bağlantısı hazır değil."); return; }
            Cursor = Cursors.WaitCursor;
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Ui.Error(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}

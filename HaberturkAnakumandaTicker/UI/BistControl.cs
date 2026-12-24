using System;
using System.Linq;
using HaberturkAnakumandaTicker.Viz;
using System.Globalization;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class BistControl : UserControl, IReloadable
    {
        private static CultureInfo DisplayCulture => CultureInfo.CurrentCulture;

        public BistControl()
        {
            InitializeComponent();
            foreach (var sponsor in SceneConfig.Sponsors.Where(s => s.NeedsData))
            {
                int index = previewSponsor.Items.Add(sponsor.Label);
                if (sponsor.Layout == BistLayout.Ziraat) previewSponsor.SelectedIndex = index;
            }
        }

        private BistQuote Selected => quotes.CurrentRow?.Tag as BistQuote;

        public void ReloadData()
        {
            string keep = Selected?.Symbol;
            preview.Rows.Clear();
            quotes.Rows.Clear();
            btnSave.Enabled = false;
            try
            {
                var data = BistRepository.Read();
                int focus = 0;
                foreach (var q in data)
                {
                    int i = quotes.Rows.Add(q.Symbol, q.Last.ToString("N2", DisplayCulture), q.Close.ToString("N2", DisplayCulture),
                        q.Close > 0 ? q.Percent.ToString("+0.00;-0.00;0.00", DisplayCulture) : "—",
                        q.IndexSlot == 0 ? q.Volume.ToString("N0", DisplayCulture) : "—");
                    quotes.Rows[i].Tag = q;
                    if (q.Symbol == keep) focus = i;
                }
                if (quotes.Rows.Count > 0) quotes.CurrentCell = quotes.Rows[focus].Cells[0];
                ShowSelection();
                RefreshPreview();
            }
            catch (Exception ex)
            {
                lblStatus.Text = Ui.FriendlyError(ex);
            }
        }

        private void previewSponsor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (quotes.Rows.Count != 0) RefreshPreview();
        }

        private void RefreshPreview()
        {
            preview.Rows.Clear();
            var sponsor = SceneConfig.Sponsors.FirstOrDefault(s => s.Label == previewSponsor.SelectedItem as string);
            if (sponsor == null) return;
            try
            {
                var data = quotes.Rows.Cast<DataGridViewRow>().Select(r => (BistQuote)r.Tag).ToList();
                foreach (var row in BistBoard.Build(data, sponsor.Layout))
                {
                    var q = row.Quote;
                    int i = preview.Rows.Add(row.Page + " · " + row.Title, row.Position, q.Symbol,
                        q.Last.ToString("N2", DisplayCulture), q.Percent.ToString("+0.00;-0.00;0.00", DisplayCulture),
                        q.Difference.ToString("+0.00;-0.00;0.00", DisplayCulture), row.Code);
                    if (row.Page % 2 == 0) preview.Rows[i].DefaultCellStyle.BackColor = BackColor;
                }
                preview.ClearSelection();
                lblStatus.Text = sponsor.Label + " için " + preview.Rows.Count + " satır hazır. Sponsor VER kayıtlı değerleri yeniden okur.";
            }
            catch (Exception ex)
            {
                preview.Rows.Clear();
                lblStatus.Text = sponsor.Label + " hazır değil. " + Ui.FriendlyError(ex);
            }
        }

        private void ShowSelection()
        {
            var q = Selected;
            // Finans tablosundan gelen endeks burada düzenlenmez.
            btnSave.Enabled = q != null && !q.IsLive;
            lblSymbol.Text = q == null ? "Kayıt seçin" : q.IsLive ? q.Symbol + " (finans tablosundan)" : q.Symbol;
            if (q == null) return;
            numLast.Value = Math.Min(numLast.Maximum, Math.Max(numLast.Minimum, q.Last));
            numClose.Value = Math.Min(numClose.Maximum, Math.Max(numClose.Minimum, q.Close));
            numVolume.Value = q.Volume;
            numVolume.Enabled = q.IndexSlot == 0;
        }

        private void quotes_CurrentCellChanged(object sender, EventArgs e) { ShowSelection(); }
        private void btnRefresh_Click(object sender, EventArgs e) { ReloadData(); }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var q = Selected;
            if (q == null) return;
            try
            {
                BistRepository.Update(q, numLast.Value, numClose.Value, (long)numVolume.Value);
                ReloadData();
            }
            catch (Exception ex) { Ui.Error(ex); }
        }
    }
}

using System;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;

internal static class DesignerTests
{
    private static T Find<T>(Control parent, string name) where T : Control
    {
        return (T)parent.Controls.Find(name, true).Single();
    }

    private static void Check(bool ok, string description)
    {
        if (!ok) throw new Exception(description);
    }

    public static void Run()
    {
        // Form gösterilmez. Load, Shown ve yayın bağlantıları çalışmaz.
        using (var form = new MainForm())
        {
            var main = Find<TableLayoutPanel>(form, "deskLayout");
            var admin = Find<TabControl>(form, "tabYonetim");
            Check(main.ColumnCount == 3 && admin.TabCount == 9, "Kumanda sütunları ve yönetim");
            var panels = main.Controls.Cast<TableLayoutPanel>().SelectMany(c => c.Controls.Cast<Control>()).ToList();
            Check(panels.Count == 7 && panels.All(c => c is UserControl && c.Dock == DockStyle.Fill), "Tek ekran yerleşimi");
            foreach (var page in admin.TabPages.Cast<TabPage>())
                Check(page.Controls.Count == 1 && page.Controls[0].Dock == DockStyle.Fill, page.Name + " yerleşimi");

            var quick = Find<QuickBroadcastControl>(main, "quickSonDakika");
            Check(quick.Mode == QuickMode.SonDakika &&
                Find<QuickBroadcastControl>(main, "quickBirazdan").Mode == QuickMode.Birazdan, "Hızlı yayın türleri");
            Check(Find<MessageCrudControl>(admin, "msgSdKj").MessageType == MessageType.SD_KJ, "SD KJ liste türü");
            foreach (var removed in new[] { "rbCift", "msgSdCift", "tpSdCift", "pnlSdCift" })
                Check(form.Controls.Find(removed, true).Length == 0, removed + " kaldırılmadı");

            var playlist = Find<PlaylistControl>(main, "playlistControl");
            playlist.SetDatabaseAvailable(false);
            Check(!Find<Button>(playlist, "btnPreview").Enabled && Find<Button>(playlist, "btnMainOut").Enabled,
                "DB bağlantısı yokken liste hazırlanmamalı, AL çalışabilmeli");
            var publish = Find<Button>(quick, "btnSaveAir");
            var draft = Find<TextBox>(quick, "txtText1");
            quick.SetDatabaseAvailable(false);
            draft.Text = "Test";
            Check(!publish.Enabled, "Bağlantısız kayıt");
            quick.SetDatabaseAvailable(true);
            Check(publish.Enabled, "Bağlantı sonrası geçerli taslak");
            Find<RadioButton>(quick, "rbKj").Checked = true;
            draft.Text = new string('a', 41);
            Check(!publish.Enabled, "KJ üst satır sınırı");
            draft.Text = new string('a', 40);
            Check(publish.Enabled, "KJ üst satır geçerli");
            Find<TextBox>(quick, "txtText2").Text = new string('b', 63);
            Check(!publish.Enabled, "KJ alt satır sınırı");
            var sponsor = Find<SponsorControl>(main, "_sponsor");
            sponsor.Initialize(null);
            Check(Find<DataGridView>(sponsor, "gridSponsors").Rows.Count ==
                HaberturkAnakumandaTicker.Viz.SceneConfig.Sponsors.Length, "Sponsor seçenekleri");
        }
        using (var help = new GuideForm())
        {
            Check(help.AcceptButton != null && help.CancelButton != null, "Enter ve Esc");
        }
    }
}

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;

internal static class PanelCopyTests
{
    private sealed class Studio : DashboardStudio
    {
        internal bool DuplicateKey()
        {
            var msg = new Message();
            return ProcessCmdKey(ref msg, Keys.Control | Keys.Shift | Keys.D);
        }
    }

    private static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    private static void Reject(PanelLayout layout, PanelTile tile)
    {
        string previous = layout.Encode();
        try { layout.Duplicate(tile); }
        catch (InvalidOperationException)
        {
            Check(previous == layout.Encode(), "Kopyalanamayan kutu taslağı değiştirdi.");
            return;
        }
        throw new Exception("Geçersiz kopyalamaya izin verildi.");
    }

    public static void Run()
    {
        var layout = PanelLayout.Standard();
        Reject(layout, layout.Tiles.First());
        var button = new PanelTile { Key="button", Title=new string('A',44), Tone=3, Shortcut=5, W=3, H=2 };
        button.Steps.Add(new PanelStep { Target="GIRIS" });
        button.OutSteps.Add(new PanelStep { Target="CIKIS" });
        Check(layout.Insert(button, Point.Empty), "Özel buton eklenemedi.");
        var copy = layout.Duplicate(button);
        Check(copy.Shortcut == 0 && button.Shortcut == 5 && copy.Tone == 3 && copy.Title.Length == 44 &&
            copy.Cells == new Rectangle(3,16,3,2), "Kopyanın kısayolu, adı veya yerleşimi yanlış.");
        copy.Steps[0].Target = "YENI";
        copy.OutSteps[0].Target = "YENI_AL";
        Check(button.Steps[0].Target == "GIRIS" && button.OutSteps[0].Target == "CIKIS", "Adımlar ortak.");
        Check(PanelLayout.Decode(layout.Encode()).Tiles.Count == 9, "Kopyalı düzen kaydedilemedi.");
        var full = new PanelLayout();
        copy.Cells = new Rectangle(0,0,PanelLayout.Columns,PanelLayout.MaxRows);
        full.Tiles.Add(copy);
        Reject(full,copy);

        using (var panel = new Studio())
        {
            panel.CreateControl();
            void click(string name) => ((Button)panel.Controls[name]).PerformClick();
            var grid = (WidgetGrid)panel.Controls["grid"];
            click("clear");
            click("insert");
            Check(!panel.Controls["duplicate"].Enabled && panel.DuplicateKey() &&
                grid.Draft.Tiles.Count == 1, "Hazır kutu kopyalandı.");
            click("clear");
            click("addWidget");
            var surface = panel.Controls["widgetStudio"].Controls["easySetup"];
            Check(surface.Visible, "Kolay ekleme açılmadı.");
            ((Button)surface.Controls.Find("save",true).First()).PerformClick();
            var original = grid.Selected;
            Check(original?.Designed == true && panel.Controls["duplicate"].Enabled, "Widget seçimi");
            click("duplicate");
            var second = grid.Selected;
            Check(second != original && second.Title == "Lokasyon (Kopya)" &&
                second.Cells == new Rectangle(6,0,6,3), "Widget konumu veya adı");
            var parts = second.Widget.Parts;
            var first = original.Widget.Parts;
            Check(!parts.Select(p=>p.Id).Intersect(first.Select(p=>p.Id)).Any(), "Kimlikler yenilenmedi.");
            parts[0].Binding.Target = "$Yeni";
            parts[1].Action.OutSteps[0].Target = "YENI_AL";
            Check(first[0].Binding.Target != "$Yeni" && first[1].Action.OutSteps[0].Target == "LOKASYON_VER",
                "Kopya asıl widget’ı değiştirdi.");
            Check(panel.DuplicateKey() && grid.Selected.Title == "Lokasyon (Kopya 2)", "Kopyalama kısayolu");
            click("checkPanel");
            var report = panel.Controls["verification"];
            Check(report.Visible && !grid.Visible && report.Controls["summary"].Text.Contains("Çevrimdışı"),
                "Toplu doğrulama açılmadı.");
            panel.Back();
            Check(!report.Visible && grid.Visible && grid.Selected != null,"Rapor kapanınca seçim kayboldu.");
            click("modify");
            panel.DuplicateKey();
            Check(grid.Draft.Tiles.Count == 3, "Widget editörü açıkken gizli panelde kopya oluşturuldu.");
            panel.Back();
            PanelLayout applied = null;
            panel.Applied += (draft,name)=>applied=draft;
            click("apply");
            Check(applied?.Tiles.Count == 3 && applied.Tiles[2].Widget.Parts[0].Binding.Target == "$Yeni",
                "Geçici düzene kopya aktarılamadı.");
        }
    }
}

using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;

internal static class WidgetUndoTests
{
    private sealed class Studio : WidgetStudio
    {
        internal bool Shortcut(Keys key)
        {
            var msg = new Message();
            return ProcessCmdKey(ref msg, Keys.Control | key);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Widget geri alma — " + message);
    }

    public static void Run()
    {
        using (var studio = new Studio())
        {
            studio.Open(null, null);
            studio.CreateControl();
            var surface = studio.Controls["surface"];
            Control field(string name) => surface.Controls.Find(name, true).First();
            void click(string name) => ((Button)field(name)).PerformClick();
            var canvas = (WidgetCanvas)field("canvas");
            var undo = field("undoWidget");
            var redo = field("redoWidget");
            Check(!undo.Enabled && !redo.Enabled && field("canvasTitle").Right <= undo.Left &&
                undo.Right <= redo.Left && redo.Right <= field("inspectorTitle").Left, "İlk açılış ya da yerleşim.");

            click("locationPreset");
            click("undoWidget");
            Check(field("title").Text == "Yeni widget" && field("example").Enabled && !undo.Enabled,
                "Lokasyon tek seferde geri alınamadı.");
            click("redoWidget");
            Check(canvas.Selected.Kind == "TEXT" && field("title").Text == "Lokasyon", "Örnek yineleme.");
            click("delete");
            Check(canvas.Selected == null && studio.Shortcut(Keys.Z) && canvas.Selected?.Kind == "TEXT" &&
                field("target").Text == "$CANLI_LOKASYON$LOKASYON$text", "Silinen metin veya bağı.");
            Check(studio.Shortcut(Keys.Y) && canvas.Selected == null, "Silme yinelenmedi.");
            click("undoWidget");

            field("target").Text = "$New";
            field("target").Text = "$New$Title";
            click("undoWidget");
            Check(field("target").Text == "$CANLI_LOKASYON$LOKASYON$text", "Yazma tek işlemde geri alınmadı.");
            field("initial").Text = "ANKARA";
            Check(!redo.Enabled, "Farklı değişiklikten sonra eski yineleme açık.");
            string scene = field("scene").Text;
            ((ComboBox)field("layer")).SelectedItem = "FRONT_SCENE";
            click("undoWidget");
            Check(field("layer").Text == "MAIN_SCENE" && field("scene").Text == scene,
                "Katman ve sahne birlikte geri alınmadı.");
            studio.ActiveControl = field("initial");
            studio.Shortcut(Keys.Z);
            Check(canvas.Selected?.Value == "ANKARA", "Metin alanının geri alma kısayolu ele geçirildi.");
            canvas.Focus();

            var keyDown = typeof(WidgetCanvas).GetMethod("OnKeyDown", BindingFlags.NonPublic | BindingFlags.Instance);
            void key(Keys keys) => keyDown.Invoke(canvas, new object[] { new KeyEventArgs(keys) });
            key(Keys.Shift | Keys.Left);
            key(Keys.Right);
            Check(canvas.Selected.W == 11 && canvas.Selected.X == 1, "Boyut veya konum değişmedi.");
            click("undoWidget");
            Check(canvas.Selected.W == 11 && canvas.Selected.X == 0, "Taşıma geri alınmadı.");
            click("undoWidget");
            Check(canvas.Selected.W == 12 && canvas.Selected.Value == "ANKARA", "Boyut geri alınmadı.");

            click("trial");
            Check(!undo.Enabled && !redo.Enabled, "Önizlemede tasarım geçmişi açık kaldı.");
            var parts = field("previewCard").Controls.Find("surface", true).First().Controls.Cast<DesignedPart>();
            var button = parts.Single(p => p.Part.Kind == "BUTTON").Part;
            click("trial");
            canvas.Selected = button;
            click("clearActions");
            Check(canvas.Selected.Action == null, "Director kaldırılmadı.");
            click("undoWidget");
            Check(canvas.Selected.Action?.OutSteps.Single().Target == "LOKASYON_VER", "Director geri alınmadı.");
            field("quickDirector").Text = "YENI";
            click("linkDirector");
            click("undoWidget");
            Check(canvas.Selected.Action.Steps.Single().Target == "LOKASYON_VER", "Bağlama geri alınmadı.");

            PanelTile saved = null;
            studio.Done += t => saved = t;
            click("save");
            Check(saved?.Widget.Parts.Count == 2, "Geri alınan taslak kaydedilemedi.");
            studio.Open(saved, null);
            Check(!undo.Enabled && !redo.Enabled, "Yeniden açınca eski taslak geri alınabiliyor.");
            click("pickTEXT");
            click("undoWidget");
            Check(canvas.Selected?.Kind == "TEXT" && redo.Enabled, "Bileşen ekleme geri alınmadı.");
            click("delete");
            studio.Back();
            Check(saved.Widget.Parts.Count == 2, "İptal edilen işlem asıl widget’ı değiştirdi.");
        }
    }
}

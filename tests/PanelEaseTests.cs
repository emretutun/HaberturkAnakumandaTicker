using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;

internal static class PanelEaseTests
{
    private sealed class Studio : DashboardStudio
    {
        internal bool UndoKey()
        {
            var message = new Message();
            return ProcessCmdKey(ref message, Keys.Control | Keys.Z);
        }
    }

    private static void Check(bool ok, string error)
    {
        if (!ok) throw new Exception("Panel düzeni — " + error);
    }

    public static void Run()
    {
        using (var panel = new Studio())
        {
            panel.CreateControl();
            var grid = (WidgetGrid)panel.Controls["grid"];
            void Click(string id) => ((Button)panel.Controls[id]).PerformClick();
            void Mouse(string method, int x, int y) => typeof(WidgetGrid)
                .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(grid,new object[]{ new MouseEventArgs(MouseButtons.Left, 1, x, y, 0) });
            Click("clear");
            Check(!panel.Controls["undo"].Enabled, "Boş taslakta geçmiş oluştu.");
            typeof(WidgetGrid).GetMethod("OnMouseDown",BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(grid,new object[] { new MouseEventArgs(MouseButtons.Left,2,grid.Width/2,12,0) });
            var easy = panel.Controls["widgetStudio"].Controls["easySetup"];
            Check(easy.Visible,"Boş hücrede çift tık kolay ekranı açmadı.");
            ((Button)easy.Controls.Find("save",true).Single()).PerformClick();
            Check(grid.Selected.Title == "Lokasyon" && grid.Selected.X == 12,"Tıklanan hücreye ekleme");
            Click("modify");
            easy.Controls.Find("initial",true).Single().Text = "BURSA";
            ((Button)easy.Controls.Find("save",true).Single()).PerformClick();
            Check(grid.Selected.Widget.Parts.First().Value == "BURSA","Kolay düzenleme");
            Click("undo");
            Check(grid.Selected.Widget.Parts.First().Value == "İSTANBUL","Kolay düzenlemeyi geri alma");
            Click("undo");
            Check(grid.Draft.Tiles.Count == 0,"Hızlı widget eklemeyi geri alma");
            Mouse("OnMouseDown", 5, 5);
            Click("insert");
            Check(panel.UndoKey() && grid.Draft.Tiles.Count == 0, "Eklemeyi geri alma");
            Click("insert");
            Click("remove");
            Click("undo");
            Check(grid.Selected == grid.Draft.Tiles.Single() && grid.Selected.Key == "news", "Gizlenen kutu seçimi");
            var original = grid.Selected.Cells;
            Mouse("OnMouseDown", 12, 12);
            Mouse("OnMouseMove", grid.Width/2, 12);
            Mouse("OnMouseUp", grid.Width/2, 12);
            Check(grid.Selected.X == 12, "Kutuyu sürükleme");
            var moved = grid.Selected.Cells;
            int right = moved.Right * grid.Width / PanelLayout.Columns - 5;
            int bottom = moved.Bottom * grid.Height / (PanelLayout.MinRows + 2) - 5;
            Mouse("OnMouseDown", right, bottom);
            Mouse("OnMouseMove", right - 42, bottom);
            Mouse("OnMouseUp", right - 42, bottom);
            Check(grid.Selected.W < moved.Width, "Kutu boyutlandırma");
            Click("clear");
            Check(grid.Draft.Tiles.Count == 0, "Boş düzen");
            Click("undo");
            Click("undo");
            Check(grid.Selected.Cells == moved, "Taşıma sonrası boyut geri alınamadı.");
            Click("undo");
            Check(grid.Selected.Cells == original, "Taşıma geri alınamadı.");

            var button = new PanelTile { Key="button", Title="Saat", W=6, H=2 };
            button.Steps.Add(new PanelStep { Target="SAAT" });
            Check(grid.Draft.Insert(button, new Point(12,0)), "Buton yerleştirilemedi.");
            Mouse("OnMouseDown", grid.Width/2+10, 8);
            Mouse("OnMouseUp", grid.Width/2+10, 8);
            Click("duplicate");
            Check(grid.Draft.Tiles.Count == 3, "Kopyalama");
            Click("undo");
            Check(grid.Selected == button && grid.Draft.Tiles.Count == 2, "Kopyalamayı geri alma");
            Click("modify");
            var editor = panel.Controls["editor"];
            editor.Controls.Find("caption",true).Single().Text = "Yeni saat";
            ((Button)editor.Controls.Find("save",true).Single()).PerformClick();
            Check(grid.Selected.Title == "Yeni saat", "Düzenlenen buton");
            Click("undo");
            Check(grid.Selected.Title == "Saat" && grid.Selected.Steps.Single().Target == "SAAT", "Buton düzenlemesi geri alınamadı.");
            Click("remove");
            Click("undo");
            Check(grid.Selected.Title == "Saat", "Silinen özel buton kurtarılamadı.");
            foreach (var size in new [] { new Size(1140,520), new Size(1670,840) })
            {
                panel.Size = size;
                var controls = panel.Controls.Cast<Control>().Where(c => c.Visible).ToArray();
                foreach (var c in controls)
                    Check(panel.ClientRectangle.Contains(c.Bounds) &&
                        !controls.Any(other => c != other && c.Bounds.IntersectsWith(other.Bounds)), "Yerleşim hatası " + c.Name);
            }
        }
    }
}

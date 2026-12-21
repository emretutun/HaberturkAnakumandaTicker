using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static partial class OfflineTests
{
    private sealed class SceneContext : SynchronizationContext
    {
        private readonly Control _owner;
        internal SceneContext(Control owner) { _owner = owner; }
        public override void Post(SendOrPostCallback d, object state) => _owner.BeginInvoke(d,state);
    }

    private static void SceneUiTests()
    {
        // Tests have no outer Application.Run. DoEvents can reset the WinForms context
        // after each pump, so install a fresh one before each asynchronous check.
        void CheckScene(Button check, Control report)
        {
            var old = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(new SceneContext(check));
            try
            {
                check.PerformClick();
                var clock = Stopwatch.StartNew();
                while (report.Controls["summary"].Text.Contains("okunuyor") && clock.ElapsedMilliseconds < 3000)
                {
                    Application.DoEvents();
                    Thread.Sleep(2);
                }
                Check(report.Visible && !report.Controls["summary"].Text.Contains("okunuyor"),"Sahne raporu tamamlanmadı.");
            }
            finally { SynchronizationContext.SetSynchronizationContext(old); }
        }

        using (var f = new Fixture())
        using (var widget = new WidgetStudio())
        using (var button = new ButtonStudio())
        {
            f.B.Viz.ReadOnly = true;
            f.Wire.Reply = cmd => cmd.EndsWith("$text*NAME GET") ? "text" :
                cmd.Contains("*CIKIS_YOK*TIME GET") ? "ERROR missing" : f.Wire.Handle(cmd);
            widget.Open(null,null);
            widget.CreateControl();
            var surface = widget.Controls["surface"];
            var report = surface.Controls["verification"];
            var check = (Button)surface.Controls["verifyScene"];
            Check(check.Left > surface.Controls["locationPreset"].Right && check.Right < surface.Controls["trial"].Left,
                "Widget doğrulama düğmesi diğer düğmelerle çakışıyor.");
            ((Button)surface.Controls["locationPreset"]).PerformClick();
            check.PerformClick();
            Check(report.Visible && report.Controls["summary"].Text.Contains("Çevrimdışı") &&
                report.Controls["details"].Text.Contains("kontrol edilmedi"),"Prova modu gerçek kontrol gibi gösterildi.");
            widget.Back();
            Check(widget.Visible && !report.Visible && surface.Controls["canvas"].Visible,
                "Esc ile rapordan widget tasarımına dönülemedi.");
            ((Button)surface.Controls["trial"]).PerformClick();
            Check(!check.Enabled,"Prova ekranından Viz sorgulanabiliyor.");

            widget.Open(null,f.B);
            ((Button)surface.Controls["locationPreset"]).PerformClick();
            Check(check.Enabled && f.Wire.Commands.Count == 0,"Widget açılırken otomatik sorgu yapıldı.");
            CheckScene(check,report);
            string result = report.Controls["details"].Text;
            Check(result.Contains("VER 1") && result.Contains("AL 1") && result.Contains("$LOKASYON$text") &&
                !result.Contains("HATA"),"Lokasyon raporu eksik. "+result);
            surface.Controls.Find("target",true).First().Text = "$Farkli";
            Check(!report.Visible,"Düzenlemeden sonra önceki rapor görünür kaldı.");
            int reads = f.Wire.Commands.Count;
            surface.Controls.Find("target",true).First().Text = "";
            check.PerformClick();
            Check(report.Visible && report.Controls["summary"].Text.Contains("taslağı") &&
                f.Wire.Commands.Count == reads,"Hatalı bir alanla Viz sorgulandı.");

            var tile = new PanelTile { Key="button", Title="Prova" };
            tile.Steps.Add(new PanelStep { Operation="START", Target="GIRIS" });
            tile.OutSteps.Add(new PanelStep { Operation="START", Target="CIKIS_YOK" });
            button.Open(tile,f.B);
            button.CreateControl();
            surface = button.Controls["surface"];
            report = surface.Controls["verification"];
            check = (Button)surface.Controls["verifyScene"];
            Check(check.Left > surface.Controls["preview"].Right && check.Right < surface.Controls["trial"].Left,
                "Buton doğrulama düğmesi diğer düğmelerle çakışıyor.");
            CheckScene(check,report);
            result = report.Controls["details"].Text;
            Check(result.Contains("AL 1") && result.Contains("CIKIS_YOK") && result.Contains("HATA"),
                "Özel butonda AL hatası gösterilmedi. "+result);
            button.Back();
            Check(button.Visible && !report.Visible && surface.Controls["steps"].Visible,
                "Esc ile rapordan buton tasarımına dönülemedi.");
            Check(f.Wire.Commands.All(VizEngineClient.IsReadCommand),"Sahne doğrulama yayın komutu gönderdi.");
        }
    }
}

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static class WidgetSetupTests
{
    private static void Check(bool ok, string reason)
    {
        if (!ok) throw new Exception("Kolay widget — " + reason);
    }

    public static void Run()
    {
        using (var f = new OfflineTests.Fixture())
        using (var editor = new WidgetStudio())
        {
            editor.Size = new Size(1140,520);
            editor.CreateControl();
            PanelTile saved = null;
            editor.Done += tile => saved = tile;
            Control setup = editor.Controls["easySetup"];
            Control field(string name) => setup.Controls.Find(name,true).First();
            void click(string name) => ((Button)field(name)).PerformClick();
            editor.OpenEasy(null,f.B);
            Check(setup.Visible && !editor.Controls["surface"].Visible && !editor.VerticalScroll.Visible &&
                !editor.HorizontalScroll.Visible, "Küçük ekranda kolay düzen");
            Check(field("caption").Text == "Lokasyon" && field("initial").Text == "İSTANBUL" &&
                field("card").Visible && !field("vizFields").Visible, "Lokasyon ayarları hazır değil");
            field("initial").Text = "ANKARA";
            var card = field("card");
            var input = card.Controls.Find("field",true).Single(c=>c.Visible);
            Check(input.Text == "ANKARA","Önizleme güncel değil");
            input.Text = "İZMİR";
            ((Button)card.Controls.Find("give",true).Single(c=>c.Visible)).PerformClick();
            Check(field("demoStatus").Text.Contains("İZMİR"), "Prova yanlış metni kullandı");
            ((Button)card.Controls.Find("take",true).Single(c=>c.Visible)).PerformClick();
            Check(field("demoStatus").Text.Contains("AL"),"Prova AL");
            click("pick_canli");
            Check(field("director").Text == "CANLI_VER", "Canlı director");
            click("pick_lokasyon");
            Check(field("initial").Text == "ANKARA","Şablon değişince taslak silindi");
            click("save");
            Check(saved != null && saved.Widget.Parts[0].Value == "ANKARA" && saved.W == 6 && saved.H == 3,
                "Başlangıç metni yerine prova metni kaydedildi");
            var original = saved;
            editor.OpenEasy(original,f.B);
            field("initial").Text = "BURSA";
            click("advanced");
            Check(!setup.Visible && editor.Controls["surface"].Visible,"Gelişmiş tasarım açılmadı");
            editor.Back();
            Check(setup.Visible && field("initial").Text == "BURSA","Gelişmişten dönüşte taslak korunmadı");
            click("cancel");
            Check(original.Widget.Parts[0].Value == "ANKARA", "Vazgeç özgün düzeni değiştirdi");

            foreach (var key in new[] { "lokasyon","canli","twitter","saat" })
            {
                editor.OpenEasy(null,f.B);
                click("pick_"+key);
                click("save");
                var draft = new PanelLayout();
                draft.Tiles.Add(saved);
                var tile = PanelLayout.Decode(draft.Encode()).Tiles.Single();
                Check(WidgetTemplates.Match(tile) == key, "Şablon yeniden açılamadı " + key);
                var button = tile.Widget.Parts.Single(p=>p.Kind == "BUTTON");
                var action = tile.Widget.BuildAction(button,null);
                Check(action.OutSteps.Count == 1 && action.OutSteps[0].Operation == "CONTINUE REVERSE" &&
                    WidgetMonitor.Source(button)?.Target == SceneConfig.Graphics.Single(g=>g.Key==key).InDirectors[0],
                    "Çıkış veya director eşleşmedi " + key);
                if (key == "twitter") Check(action.Steps.Select(s=>s.Operation).SequenceEqual(
                    new[]{"TEXT","ACTIVE","START"}), "Sosyal medya ACTIVE eksik");
            }
            editor.OpenEasy(null,f.B);
            click("pick_text");
            Check(!field("save").Enabled && field("vizFields").Visible, "Eksik yol kaydedilebildi");
            field("caption").Text = "Şehir";
            field("path").Text = "$Root$City";
            field("director").Text = "GEÇERSİZ KOMUT";
            Check(!field("save").Enabled, "Geçersiz director");
            field("director").Text = "CITY_IN";
            Check(field("save").Enabled,"Director otomatik bağlanmadı");
            click("save");
            var linked = saved.Widget.Parts.Single(p=>p.Kind=="BUTTON");
            Check(saved.Title == "Şehir" && WidgetMonitor.Source(linked)?.Target=="CITY_IN" &&
                saved.Widget.Parts.First().Binding.Target == "$Root$City", "Özel alan kayboldu");
            linked.Action.OutSteps[0].Target = "CITY_OUT";
            linked.Action.OutSteps[0].Operation = "START";
            editor.OpenEasy(saved,f.B);
            Check(!setup.Visible && editor.Controls["surface"].Visible,"Özel çıkış basit sırayla ezildi");
            editor.Back();
            Check(f.Wire.Commands.Count == 0,"Şablon veya prova sırasında Viz komutu gönderildi");
        }
    }
}

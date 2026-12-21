using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;

internal static class ButtonEaseTests
{
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception("Buton düzenleme — " + message);
    }

    public static void Run()
    {
        using (var editor = new ButtonStudio())
        {
            editor.Size = new Size(1150,600);
            editor.CreateControl();
            PanelTile saved = null;
            editor.Done += button => saved = button;
            Control field(string name) => editor.Controls.Find(name,true).Single();
            void click(string name) => ((Button)field(name)).PerformClick();
            var steps = (ListBox)field("steps");
            var target = (ComboBox)field("target");

            editor.Open(null,null);
            Check(field("makePair").Visible && !steps.Visible && !field("update").Visible, "Kolay başlangıç görünmüyor.");
            Check(field("pairPanel").Bottom <= field("help").Top && field("append").Bottom < field("feedback").Top,
                "Küçük ekranda kontroller çakıştı.");
            target.Text = "HATALI AD";
            click("makePair");
            Check(steps.Items.Count == 0 && field("makePair").Visible,"Geçersiz ad bir adım ekledi.");
            target.Text = "LOKASYON_VER";
            Check(field("pairIn").Text.Contains("LOKASYON_VER") && field("pairOut").Text.Contains("CONTINUE REVERSE"),
                "VER ve AL önizlemesi");
            click("makePair");
            Check(!field("makePair").Visible && steps.Visible && steps.Enabled && steps.Items.Count == 1 &&
                field("command").Text.Contains("CONTINUE REVERSE"),field("feedback").Text);
            click("save");
            Check(saved != null && saved.Title == "LOKASYON_VER" && saved.Steps.Single().Operation == "START" &&
                saved.OutSteps.Single().Operation == "CONTINUE REVERSE" &&
                saved.OutSteps.Single().Target == saved.Steps.Single().Target,field("feedback").Text);

            var original = saved;
            editor.Open(original,null);
            Check(!field("makePair").Visible, "Hazır adımların üzerine yazılabilir.");
            click("take");
            target.Text = "DENEME";
            Check(!steps.Enabled && field("update").Enabled && field("revert").Visible,"Değişiklik iptal edilemiyor.");
            click("revert");
            Check(steps.Enabled && target.Text=="LOKASYON_VER", "Adım değişikliği geri alınamadı.");
            click("delete");
            Check(field("makePair").Text == "Ters oynatma ile AL ekle" && steps.Items.Count == 0 && field("revert").Visible,
                "AL adımı silindikten sonra geri alma veya çıkış önerisi görünmedi.");
            click("revert");
            Check(steps.Items.Count == 1 && ((PanelStep)steps.SelectedItem).Target == "LOKASYON_VER","Silinen adım kayboldu.");
            target.Text = "CIKIS";
            click("update");
            Check(steps.Items.Count == 1 && ((PanelStep)steps.SelectedItem).Target=="CIKIS","Güncelleme yeni adım ekledi.");
            click("save");
            Check(saved != original && original.OutSteps.Single().Target=="LOKASYON_VER" &&
                saved.OutSteps.Single().Target=="CIKIS","Asıl buton değişti.");

            editor.Open(null,null);
            target.Text = "SONRA";
            click("append");
            click("take");
            Check(field("makePair").Visible && field("command").Text.EndsWith("SONRA CONTINUE REVERSE"),
                "Tek adımlı VER için eşleşen çıkış önerilmedi.");
            click("makePair");
            click("save");
            Check(saved.Steps.Single().Target=="SONRA" && saved.OutSteps.Single().Target=="SONRA" &&
                saved.OutSteps.Single().Operation=="CONTINUE REVERSE", "Hazır VER adımı ezildi.");

            editor.Open(null,null);
            field("caption").Text="Özel yayın";
            ((ComboBox)field("layer")).SelectedItem = "FRONT_SCENE";
            Check(!field("makePair").Visible,"Yanlış katmana otomatik director atandı.");
            click("pickHAZIR");
            target.SelectedItem = "DİJİTAL SAAT VER";
            click("append");
            click("take");
            Check(target.Text == "DİJİTAL SAAT AL","Hazır çıkış önerisi korunmadı.");
            click("append");
            click("save");
            Check(saved.Title == "Özel yayın" && saved.OutSteps.Single().Target == "DİJİTAL SAAT AL",
                "Hazır işlev kaydedilmedi.");
        }
    }
}

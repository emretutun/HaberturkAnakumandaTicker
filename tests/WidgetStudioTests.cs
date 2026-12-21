using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static class WidgetStudioTests
{
    private static void Check(bool condition,string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static T Find<T>(Control parent, string name) where T : Control =>
        (T)parent.Controls.Find(name,true).First();

    public static void Run()
    {
        using (var studio = new WidgetStudio())
        {
            PanelTile saved=null;
            studio.Done += t => saved=t;
            studio.Open(null,null);
            studio.CreateControl();
            var surface = studio.Controls["surface"];
            Control field(string id) => Find<Control>(surface,id);
            void click(string name) => ((Button)field(name)).PerformClick();
            var canvas = (WidgetCanvas)field("canvas");
            click("example");
            Check(canvas.Selected.Kind=="TEXT" && ((PictureBox)field("icon")).Image!=null &&
                field("operation").Text=="TEXT" && field("layer").Text=="MAIN_SCENE","Metin / ikon");
            click("choose");
            field("filter").Text = "Text";
            var itemsList=(ListBox)field("list");
            Check(field("gallery").Visible && itemsList.Items[0].ToString()=="TEXT","Text galerisi");
            click("use");
            Check(!field("gallery").Visible && canvas.Visible,"Galeri kapanmadı.");
            click("save");
            Check(saved==null,"Boş container kaydedildi.");
            field("target").Text="$Root$Lokasyon";
            Check(field("output").Text=="MAIN_SCENE*TREE*$Root$Lokasyon*GEOM*TEXT SET İSTANBUL","Elle girilen yol");
            click("trial");
            var preview=(DesignedWidget)field("previewCard");
            var items=Find<TableLayoutPanel>(preview,"surface").Controls.Cast<DesignedPart>().ToArray();
            var button=items.Single(p=>p.Part.Kind=="BUTTON");
            var input=items.Single(p=>p.Part.Kind=="TEXT");
            Find<TextBox>(input,"field").Text="ANKARA";
            Find<Button>(button,"give").PerformClick();
            Check(field("output").Text=="MAIN_SCENE*TREE*$Root$Lokasyon*GEOM*TEXT SET ANKARA","Prova güncel metni almadı.");
            click("trial");
            canvas.Selected=button.Part;
            click("editActions");
            var editor=studio.Controls["actions"];
            void press(string name) => Find<Button>(editor,name).PerformClick();
            press("pickSTART");
            Find<ComboBox>(editor,"target").Text="GIRIS";
            press("append");
            press("take");
            Find<ComboBox>(editor,"target").Text="CIKIS";
            press("append");
            press("save");
            Check(canvas.Selected.Action?.OutSteps.Count==1,"Çıkış director kaydı");
            click("save");
            Check(saved?.Widget.Parts.Count==2,field("feedback").Text);
            var layout = PanelLayout.Standard();
            Check(layout.Insert(saved, Point.Empty),"Panele ekleme");
            var tile = PanelLayout.Decode(layout.Encode()).Tiles.Last();
            Check(tile.Widget.Parts[0].Value=="İSTANBUL","Önizleme varsayılanı değiştirdi.");
            studio.Open(tile,null);
            field("target").Text="$New";
            studio.Back();
            Check(tile.Widget.Parts[0].Binding.Target=="$Root$Lokasyon","İptal edilen taslak ana paneli değiştirdi.");
            using (var live = new DesignedWidget())
            {
                int count=0;
                string[] sent=null;
                live.Bind(tile,(action,takeOut,receive)=>{
                    count++;
                    sent=(takeOut ? action.OutSteps : action.Steps).Select(PanelActions.Command).ToArray();
                });
                live.CreateControl();
                Check(count==0,"Yüklenirken komut gönderildi.");
                var controls = Find<TableLayoutPanel>(live,"surface").Controls.Cast<DesignedPart>();
                var current=Find<TextBox>(controls.First(p=>p.Part.Kind=="TEXT"),"field");
                var pair=controls.Single(p=>p.Part.Kind=="BUTTON");
                current.Text="İZMİR";
                Find<Button>(pair,"give").PerformClick();
                Check(count==1 && sent.Length==2 && sent[0].EndsWith("SET İZMİR") && sent[1].EndsWith("GIRIS START"),"VER sırası");
                current.Text="hatalı;";
                Find<Button>(pair,"give").PerformClick();
                Check(count==1,"Geçersiz VER");
                Find<Button>(pair,"take").PerformClick();
                Check(count==2 && sent.Single().EndsWith("CIKIS START"),"Girişten bağımsız AL");
            }

            studio.Open(null,null);
            click("locationPreset");
            Check(field("target").Text=="$CANLI_LOKASYON$LOKASYON$text" && field("title").Text=="Lokasyon","Lokasyon şablonu");
            click("trial");
            var pairButton=Find<TableLayoutPanel>(preview,"surface").Controls.Cast<DesignedPart>().Single(p=>p.Part.Kind=="BUTTON");
            var give=Find<Button>(pairButton,"give");
            var take=Find<Button>(pairButton,"take");
            Check(Math.Abs(give.Width-take.Width)<=2 && give.Height<=40 && give.Width>=100,"VER / AL boyutları");
            give.PerformClick();
            Check(field("output").Text.EndsWith("LOKASYON_VER START") &&
                field("statusBadge").Text=="PROVA • VER","Giriş provası");
            take.PerformClick();
            Check(field("output").Text.EndsWith("LOKASYON_VER CONTINUE REVERSE") &&
                field("statusBadge").Text=="PROVA • AL","Çıkış provası");
            click("trial");
            canvas.Selected=pairButton.Part;
            Check(field("quickDirector").Text=="LOKASYON_VER","Director bağlantısı");
            field("quickDirector").Text="DIGITAL";
            click("linkDirector");
            Check(canvas.Selected.Action.Steps.Single().Target=="DIGITAL" && canvas.Selected.Action.OutSteps.Single().Target=="DIGITAL",
                "Tek director ile otomatik bağlama");
            click("save");
            Check(saved.W==6 && saved.H==3,"Kompakt kart");
            var legacy=PanelLayout.Standard();
            saved.W=8; saved.H=6; saved.Widget.LayoutVersion=0;
            saved.Widget.Parts.Single(p=>p.Kind=="BUTTON").W=6;
            legacy.Insert(saved,Point.Empty);
            var upgraded=PanelLayout.Decode(legacy.Encode()).Tiles.Last();
            Check(upgraded.W==6 && upgraded.H==3 && upgraded.Widget.Parts.Last().W==6,"Eski lokasyon düzeni");
            saved.W=7;
            Check(PanelLayout.Decode(legacy.Encode()).Tiles.Last().W==7,"Özel boyut değişti");
            saved.W=8; saved.Widget.LayoutVersion=1;
            Check(PanelLayout.Decode(legacy.Encode()).Tiles.Last().W==8,"Yeni düzen değişti");

            foreach (var kind in new[]{"TEXT","NUMBER","SLIDER","CHOICE","COLOR","IMAGE","TOGGLE","LABEL","BUTTON"})
            {
                studio.Open(null,null);
                click("pick"+kind);
                Check(canvas.Selected.Kind==kind,"Bileşen "+kind);
                if (kind=="BUTTON") continue;
                field("target").Text="$Root$Demo";
                click("trial");
                Check(field("previewHost").Visible && field("previewCard").Visible,kind+" "+field("feedback").Text);
                click("trial");
            }
            studio.Open(null,null);
            click("pickTEXT");
            ((ComboBox)field("operation")).SelectedItem="PLUGIN";
            field("target").Text="TREE*$Root$Foto";
            field("plugin").Text="ControlImage";
            field("parameter").Text="input";
            field("initial").Text="IMAGE*/HT/Logo";
            Check(field("output").Text.EndsWith("*FUNCTION*ControlImage*input SET IMAGE*/HT/Logo"),"Plugin bağlama");
            click("save");
            Check(saved.Widget.Parts.Single().Binding.Plugin=="ControlImage","Plugin kaydı");
        }
        using (var panel = new DashboardStudio())
        {
            panel.CreateControl();
            PanelLayout applied = null;
            panel.Applied += (layout,name)=>applied=layout;
            void press(string name) => ((Button)panel.Controls[name]).PerformClick();
            press("clear");
            press("addWidget");
            var studio=(WidgetStudio)panel.Controls["widgetStudio"];
            var surface=studio.Controls["surface"];
            var easy=studio.Controls["easySetup"];
            Find<Button>(easy,"blank").PerformClick();
            Find<Button>(surface,"example").PerformClick();
            Find<TextBox>(surface,"target").Text="$Root$Text";
            Find<Button>(surface,"save").PerformClick();
            Check(!studio.Visible && panel.SelectedIndex==0 && panel.Controls["modify"].Enabled,"Düzenleme ekranına dönüş");
            press("modify");
            Check(studio.Visible && easy.Visible && Find<ComboBox>(easy,"path").Text=="$Root$Text","Widget yeniden açma");
            panel.Back();
            press("apply");
            Check(applied!=null && applied.Tiles.Single().Designed,"Geçici uygulama");
        }
    }
}

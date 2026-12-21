using System;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static class PluginTests
{
    private static void Check(bool ok, string reason)
    {
        if (!ok) throw new Exception(reason);
    }

    private static void Invalid(PanelStep s)
    {
        try { PanelActions.Command(s); } catch (InvalidOperationException) { return; }
        throw new Exception("Geçersiz işlem kabul edildi: "+s);
    }

    public static void Run()
    {
        Check(PanelActions.TreePaths("{1 111 Root 1} {1/1 222 A 0} {2/4 333 Missing}").SequenceEqual(new[]{"$Root","$Root$A"}),"TREE");
        Check(PanelActions.Functions("{1 ControlImage} {2 ControlText}").Length==2,"FUNCTION");
        var s = new PanelStep { Operation="POSITION",Target="MAIN_SCENE*TREE*$Root$A",Value="1 -2.5 0" };
        Check(PanelActions.Command(s)=="MAIN_SCENE*TREE*$Root$A*TRANSFORMATION*POSITION SET 1 -2.5 0","XYZ");
        s.Operation="MATERIAL"; Invalid(s);
        s.Value="0 1 0 0.2";
        Check(PanelActions.Command(s).EndsWith("MATERIAL*COLOR SET 0 1 0 0.2"),"RGBA");
        s.Operation="IMAGE"; Invalid(s);
        s.Value="IMAGE*/HT/Logo";
        Check(PanelActions.Command(s).EndsWith("*IMAGE SET IMAGE*/HT/Logo"),"IMAGE");
        s.Read=true; Invalid(s);
        s.Operation="PLUGIN"; s.Plugin="ControlImage"; s.Property="input";
        Check(PanelActions.Command(s).EndsWith("*FUNCTION*ControlImage*input GET"),"GET");
        s.Property="input SET 1"; Invalid(s);
        s.Property="input"; s.Target="$Root$tcpIP"; Invalid(s);
        s.Target="FRONT_SCENE*TREE*$A"; Invalid(s);
        using(var editor = new ButtonStudio())
        {
            PanelTile saved = null;
            editor.Done += t => saved=t;
            editor.Open(null,null);
            Control field(string name) => editor.Controls.Find(name,true).Single();
            void click(string name) => ((Button)field(name)).PerformClick();
            field("caption").Text="Logo";
            click("pickPLUGIN");
            field("target").Text="$Root$Photo";
            field("plugin").Text="ControlImage";
            field("property").Text="input";
            field("value").Text="IMAGE*/HT/Logo";
            click("append");
            click("take");
            click("pickACTIVE");
            field("target").Text="$Root$Photo";
            field("value").Text="0";
            click("append");
            click("give");
            Check(field("plugin").Text=="ControlImage" && field("command").Text.Contains("input SET"),field("feedback").Text);
            click("trial");
            Check(field("command").Text.Contains("ACTIVE SET 0"),field("feedback").Text);
            click("save");
            Check(saved!=null && saved.Steps.Count==1 && saved.OutSteps.Count==1,field("feedback").Text);
            var layout = new PanelLayout();
            layout.Tiles.Add(saved);
            var restored=PanelLayout.Decode(layout.Encode()).Tiles.Single();
            Check(restored.OutSteps.Single().Value=="0" && restored.Steps.Single().Plugin=="ControlImage","Profil");
            using(var host = new WidgetHost())
            {
                bool clicked=false;
                host.Bind(restored,al=>clicked=al);
                ((Button)host.Controls["remove"]).PerformClick();
                Check(clicked,"AL");
            }
        }
    }
}

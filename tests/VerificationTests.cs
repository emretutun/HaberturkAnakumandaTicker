using System;
using System.Linq;
using System.Threading;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

internal static class VerificationTests
{
    private static void Check(bool ok, string reason)
    {
        if (!ok) throw new Exception("Sahne doğrulama — " + reason);
    }

    internal static void Run()
    {
        using (var f = new OfflineTests.Fixture())
        {
            f.B.Viz.ReadOnly = true;
            var wire = f.Wire;
            const string root = "MAIN_SCENE*TREE*$Root$Title";
            const string director = "MAIN_SCENE*STAGE*DIRECTOR*LOKASYON_VER*TIME GET";
            wire.Reply = cmd =>
            {
                switch (cmd)
                {
                    case root + "*NAME GET": return "Title\r\n";
                    case root + "*GEOM*TEXT GET": return ""; // Boş metin geçerlidir.
                    case root + "*FUNCTION GET": return "{1 ControlText}";
                    case root + "*FUNCTION*ControlText*input GET": return "içerik";
                    case root + "*FUNCTION*ControlText*bad GET": return "ERROR missing parameter";
                    case "MAIN_SCENE*TREE*$Missing*NAME GET": return "ERROR object not found";
                    case "MAIN_SCENE*STAGE*DIRECTOR*Unknown*TIME GET": return "ERROR object not found";
                    case "MAIN_SCENE*STAGE*DIRECTOR*Invalid*TIME GET": return "NaN";
                    case "FRONT_SCENE*LOCATION_PATH GET": return "SCENE*/Other/Overlay";
                    default: return wire.Handle(cmd);
                }
            };
            var button = new PanelTile { Key = "button", Title = "Göster" };
            button.Steps.Add(new PanelStep { Target = "LOKASYON_VER" });
            button.OutSteps.Add(new PanelStep { Operation = "CONTINUE REVERSE", Target = "LOKASYON_VER" });
            var widget = new WidgetDefinition();
            var input = new PanelStep { Operation = "TEXT", Target = "$Root$Title" };
            widget.Parts.Add(new WidgetPart { Id = "a", Kind = "TEXT", Title = "İl", Binding = input,
                Value = "İstanbul", W = 6, H = 3 });
            widget.Parts.Add(new WidgetPart { Id = "b", Kind = "BUTTON", Title = "Göster", Action = button,
                W = 6, H = 3, Y = 3 });
            var report = PanelVerification.Check(f.B, new PanelTile { Key = "widget", Widget = widget });
            Check(report.Passed && report.Verified == 3 && report.Details.Contains("İl") &&
                report.Details.Contains("AL 1") && !input.Read, report.Details);
            Check(wire.Commands.Count(c => c == director) == 1 &&
                wire.Commands.Count(c => c == "MAIN_SCENE*NAME GET") == 1 &&
                !wire.Commands.Any(c => c.EndsWith("*TREE GET")), "Gizli dal ve yinelenen hedefler");

            var panel = PanelLayout.Standard();
            panel.Tiles.Add(new PanelTile { Key = "widget", Title = "Konum", Widget = widget });
            panel.Tiles.Add(button);
            int calls = wire.Commands.Count;
            report = PanelVerification.CheckPanel(f.B,panel.Tiles);
            Check(report.Passed && report.Verified == 5 && report.Details.Contains("Konum / İl") &&
                report.Details.Contains("Göster / AL 1") && wire.Commands.Skip(calls).Count(c=>c==director)==1,
                "Toplu panel doğrulaması aynı hedefi paylaşmadı. " + report.Details);

            var plugin = new PanelStep { Operation = "PLUGIN", Target = "$Root$Title", Plugin = "ControlText",
                Property = "input", Value = "örnek" };
            button.Steps.Add(plugin);
            button.Steps.Add(new PanelStep { Operation = "IMAGE", Target = "$Root$Title", Value = "IMAGE*/HT/Test" });
            button.Steps.Add(new PanelStep { Operation = "SHM", Target = "/test", Value = "1" });
            button.Steps.Add(new PanelStep { Operation = "BEKLE", Value = "30000" });
            report = PanelVerification.Check(f.B, button);
            Check(report.Passed && report.Verified == 4 && report.Skipped == 3 &&
                !report.Details.Contains("içerik") && !wire.Commands.Any(c => c.EndsWith("*IMAGE GET")), report.Details);
            plugin.Property = "bad";
            report = PanelVerification.Check(f.B, button);
            Check(report.Failed == 1 && report.Details.Contains("ControlText.bad"), report.Details);
            plugin.Plugin = "MissingPlugin";
            button.OutSteps.Add(new PanelStep { Target = "Unknown" });
            button.OutSteps.Add(new PanelStep { Operation = "ACTIVE", Target = "$Missing", Value = "0" });
            button.OutSteps.Add(new PanelStep { Target = "Invalid" });
            report = PanelVerification.Check(f.B, button);
            Check(!report.Passed && report.Failed == 4 && report.Verified == 3 &&
                report.Details.Contains("MissingPlugin") && report.Details.Contains("AL 2") &&
                report.Details.Contains("$Missing") && report.Details.Contains("Invalid"), report.Details);

            wire.Front = "Overlay";
            var overlay = new PanelTile { Key = "button", Title = "Ön katman" };
            overlay.Steps.Add(new PanelStep { Layer = "FRONT_SCENE", Scene = "SCENE*/HT/Overlay", Target = "In" });
            report = PanelVerification.Check(f.B, overlay);
            Check(report.Failed == 1 && report.Details.Contains("klasör") &&
                !wire.Commands.Any(c => c.StartsWith("FRONT_SCENE*STAGE")), report.Details);
            wire.Main = "OTHER";
            report = PanelVerification.Check(f.B, overlay);
            Check(report.Failed == 1 && report.Details.Contains("MAIN_SCENE"), report.Details);
            wire.Main = SceneConfig.SceneName;
            overlay.Steps[0] = new PanelStep { Operation = "HAZIR", Target = "REKLAM GEÇİŞİ VER" };
            report = PanelVerification.Check(f.B, overlay);
            Check(report.Passed && report.Verified == 2, "Hazır işlemin director’ları");

            int count = wire.Commands.Count;
            bool rejected = false;
            try { PanelVerification.Check(f.B, widget, new CancellationToken(true)); }
            catch (OperationCanceledException) { rejected = true; }
            Check(rejected && count == wire.Commands.Count, "İptal");
            input.Target = "$Root$Bad GET;SET";
            rejected = false;
            try { PanelVerification.Check(f.B, widget); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected && count == wire.Commands.Count, "Geçersiz taslak için sorgu gitti");
            Check(wire.Commands.All(VizEngineClient.IsReadCommand) && f.B.Viz.ReadOnly, "Salt okuma");
        }
    }
}

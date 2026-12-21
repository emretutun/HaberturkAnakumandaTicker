using System;
using System.Linq;
using System.Threading;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

internal static partial class OfflineTests
{
    private const string Stage = "MAIN_SCENE*STAGE*DIRECTOR*";

    private static PanelTile Button(string name)
    {
        var button = new PanelTile { Key = "button", Title = name };
        button.Steps.Add(new PanelStep { Target = name });
        button.OutSteps.Add(new PanelStep { Target = name, Operation = "CONTINUE REVERSE" });
        return button;
    }

    private static void Press(Fixture fixture, PanelTile button, bool takeOut = false)
    {
        PanelActions.RunAsync(button,fixture.B,CancellationToken.None,null,takeOut).GetAwaiter().GetResult();
    }

    private static void WidgetAllOut()
    {
        using (var f = new Fixture())
        {
            var action = Button("LOKASYON_VER");
            action.OutSteps.Add(new PanelStep { Operation = "ACTIVE", Target = "$Root$Badge", Value = "0" });
            var widget = new WidgetDefinition();
            var part = new WidgetPart { Id = "ver", Kind = "BUTTON", Title = "Lokasyon", Action = action };
            widget.Parts.Add(part);
            Press(f,widget.BuildAction(part,null));
            Press(f,widget.BuildAction(part,null));
            // Even with the director clock still at zero, F12 must issue exactly one reversal.
            Press(f,Button("GUEST"));
            var copy = Button("GUEST");
            copy.Title = "Kopya";
            Press(f,copy);
            copy.OutSteps[0].Target = "CHANGED";
            var removed = Button("REMOVED");
            Press(f,removed);
            Press(f,removed,true);
            var oneWay = Button("NO_OUT");
            oneWay.OutSteps.Clear();
            Press(f,oneWay);
            var read = Button("READ_ONLY");
            read.Steps[0] = new PanelStep { Operation = "TEXT", Target = "$Root$Text", Read = true };
            Press(f,read);
            Press(f,Button("YAS_MOD"));
            Press(f,Button(SceneConfig.DirectorLogo));
            var preset = Button("CUSTOM");
            preset.OutSteps[0] = new PanelStep { Operation = "HAZIR", Target = "REKLAM GEÇİŞİ AL" };
            Press(f,preset);
            f.Wire.Commands.Clear();
            f.B.TakeAllOutAsync(null).GetAwaiter().GetResult();
            f.B.TakeAllOutAsync(null).GetAwaiter().GetResult();
            var writes = f.Wire.Commands.Where(c => !VizEngineClient.IsReadCommand(c)).ToList();
            Check(writes.Count(c => c == Stage + "LOKASYON_VER CONTINUE REVERSE") == 1 &&
                writes.Count(c => c.EndsWith("$Root$Badge*ACTIVE SET 0")) == 1 &&
                writes.Count(c => c == Stage + "GUEST CONTINUE REVERSE") == 1 &&
                writes.Count == 3, "F12 yanlış hedef veya tekrarlı AL: " + string.Join(", ",writes));
        }
    }

    private static void WidgetAllOutFailures()
    {
        using (var f = new Fixture())
        {
            var bad = Button("BROKEN");
            bad.Steps.Insert(0,new PanelStep { Operation="TEXT", Target="$Root$Text", Value="TEST" });
            f.Wire.Reply = cmd => cmd == Stage+"BROKEN START" ? "ERROR start" : f.Wire.Handle(cmd);
            Rejected(() => Press(f,bad),"start");
            var first = Button("BUG");
            first.OutSteps.Add(new PanelStep { Target = "EXIT", Operation = "START" });
            Press(f,first);
            Press(f,Button("GOOD"));
            f.Wire.Front="Overlay";
            var layer = Button("LAYER");
            layer.OutSteps[0].Layer = "FRONT_SCENE";
            layer.OutSteps[0].Scene = "Overlay";
            Press(f,layer);
            f.Wire.Front="OTHER";
            f.Wire.Commands.Clear();
            f.B.Viz.ReadOnly = true;
            Rejected(() => f.B.TakeAllOutAsync(null).GetAwaiter().GetResult(),"Salt okunur");
            Check(!f.Wire.Commands.Any(),"F12 salt okunur modda komut gönderdi");
            f.B.Viz.ReadOnly = false;
            f.Wire.Reply = cmd => cmd == Stage+"EXIT START" ? "ERROR retry" : f.Wire.Handle(cmd);
            Rejected(() => f.B.TakeAllOutAsync(null).GetAwaiter().GetResult(),"retry");
            Check(f.Wire.Commands.Contains(Stage+"GOOD CONTINUE REVERSE") &&
                !f.Wire.Commands.Any(c=>c.Contains("*LAYER ") || c.Contains("*BROKEN ")),
                "Hata diğer çıkışı durdurdu veya yanlış sahneye / başarısız VER’e AL gönderildi.");
            f.Wire.Reply = null;
            f.Wire.Front="Overlay";
            f.B.TakeAllOutAsync(null).GetAwaiter().GetResult();
            Check(f.Wire.Commands.Count(c=>c==Stage+"BUG CONTINUE REVERSE")==1 &&
                f.Wire.Commands.Count(c=>c==Stage+"EXIT START")==2 &&
                f.Wire.Commands.Count(c=>c==Stage+"GOOD CONTINUE REVERSE")==1 &&
                f.Wire.Commands.Count(c=>c=="FRONT_SCENE*STAGE*DIRECTOR*LAYER CONTINUE REVERSE")==1,
                "Hatalı AL kaldığı yerden devam etmedi.");
        }
    }

    private static void WidgetAllOutInterrupt()
    {
        using (var f = new Fixture())
        using (var cancel = new CancellationTokenSource())
        {
            var cue = Button("DURING");
            cue.Steps.Add(new PanelStep { Operation="BEKLE", Value="30000" });
            cue.Steps.Add(new PanelStep { Target="LATE" });
            var pending = PanelActions.RunAsync(cue,f.B,cancel.Token,null);
            Check(!pending.IsCompleted,"VER beklemeye girmedi.");
            cancel.Cancel();
            f.B.TakeAllOutAsync(null).GetAwaiter().GetResult();
            try { pending.GetAwaiter().GetResult(); }
            catch (OperationCanceledException) { }
            Check(pending.IsCanceled && !f.Wire.Commands.Contains(Stage+"LATE START") &&
                f.Wire.Commands.Contains(Stage+"DURING CONTINUE REVERSE"),"Yarım kalan VER alınmadı.");
        }
        using (var f = new Fixture())
        using (var cancel = new CancellationTokenSource())
        {
            var waiting = Button("WAIT");
            waiting.OutSteps.Insert(0,new PanelStep { Operation="BEKLE", Value="30000" });
            Press(f,waiting);
            var twoStops = Button("TWO_STOPS");
            twoStops.OutSteps[0].Operation = "CONTINUE";
            twoStops.OutSteps.Add(twoStops.OutSteps[0].Copy());
            Press(f,twoStops);
            var all = f.B.TakeAllOutAsync(null,cancel.Token);
            Check(!all.IsCompleted && f.Wire.Commands.Count(c=>c==Stage+"TWO_STOPS CONTINUE")==2,
                "Bağımsız AL bekletildi veya aynı sıradaki ikinci durak atlandı.");
            cancel.Cancel();
            try { all.GetAwaiter().GetResult(); }
            catch (OperationCanceledException) { }
            Check(all.IsCanceled && !f.Wire.Commands.Contains(Stage+"WAIT CONTINUE REVERSE"),
                "Kapatılan oturumda gecikmeli komut çalıştı.");
        }
    }
}

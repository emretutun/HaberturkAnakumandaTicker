using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

internal static class WidgetDefinitionTests
{
    private static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    private static void Reject(Action run)
    {
        try { run(); }
        catch (InvalidOperationException) { return; }
        throw new Exception("Geçersiz widget kabul edildi.");
    }

    private static WidgetPart Field(string kind, string op, int row)
    {
        return new WidgetPart
        {
            Id = "p" + row, Title = kind, Kind = kind, W = 12, H = 1, Y = row,
            Binding = new PanelStep { Operation = op, Target = "$Root$Alan" + row }
        };
    }

    public static void Run()
    {
        var legacy = PanelLayout.Decode(@"{""Tiles"":[{""Key"":""button"",""Title"":""Eski"",""W"":3,""H"":1,
            ""Steps"":[{""Operation"":""START"",""Target"":""IN""}]}]}");
        Check(legacy.Tiles.Single().Custom && legacy.Tiles[0].OutSteps.Count == 0, "Eski buton yüklenemedi");

        var widget = new WidgetDefinition();
        var title = Field("TEXT", "TEXT", 0);
        title.Value = "İSTANBUL";
        var toggle = Field("TOGGLE", "ACTIVE", 1);
        var label = Field("LABEL", "TEXT", 2);
        var button = new WidgetPart
        {
            Id = "ver", Title = "Lokasyon", Kind = "BUTTON", W = 6, H = 1, Y = 3,
            Action = new PanelTile { Key = "button", Title = "Lokasyon" }
        };
        button.Action.Steps.Add(new PanelStep { Operation = "START", Target = "IN" });
        button.Action.OutSteps.Add(new PanelStep { Operation = "START", Target = "OUT" });
        widget.Parts.AddRange(new[] { title, toggle, label, button });
        widget.Validate();

        var values = new Dictionary<string,string> { [title.Id] = "İZMİR", [toggle.Id] = "1" };
        var result = widget.BuildAction(button, values);
        Check(result.Steps.Count == 2 && PanelActions.Command(result.Steps.First()).EndsWith("*GEOM*TEXT SET İZMİR") &&
            result.Steps.Last().Target == "IN" && result.OutSteps.Single().Target == "OUT", "VER ve AL sırası");
        result.Steps[1].Target = result.OutSteps[0].Target = "X";
        Check(button.Action.Steps[0].Target == "IN" && button.Action.OutSteps[0].Target == "OUT" &&
            title.Value == "İSTANBUL" && title.Binding.Value == "", "Şablon değiştirildi");
        Check(widget.BuildAction(label, values).Steps.Single().Read &&
            widget.BuildAction(toggle, values).Steps.Single().Value == "1", "Etiket ve işaret kutusu");
        button.ApplyInputs = false;
        Check(widget.BuildAction(button, values).Steps.Single().Target == "IN", "Alanlar hariç");
        button.ApplyInputs = true;
        values[title.Id] = "A; B";
        Reject(() => widget.BuildAction(button, values));
        Check(widget.BuildAction(button, null).OutSteps.Single().Target == "OUT", "AL girişten bağımsız");
        values.Clear();

        var choice = Field("CHOICE", "TEXT", 4);
        choice.Options = "A\r\nB\nA\n";
        var number = Field("NUMBER", "TEXT", 5);
        var slider = Field("SLIDER", "PLUGIN", 6);
        slider.Binding.Plugin = "ControlParameter";
        slider.Binding.Property = "input";
        widget.Parts.AddRange(new[] { choice, number, slider, Field("COLOR", "MATERIAL", 7), Field("IMAGE", "IMAGE", 8) });
        widget.Validate();
        Check(widget.BuildAction(choice, values).Steps.Single().Value == "A" &&
            WidgetDefinition.Choices(choice).SequenceEqual(new[] { "A", "B" }), "Seçenekler");
        values[choice.Id] = "C";
        Reject(() => widget.BuildAction(choice, values));
        values.Clear();
        values[slider.Id] = "101";
        Reject(() => widget.BuildAction(button, values));
        slider.Min = slider.Max;
        Reject(widget.Validate);
        slider.Min = int.MinValue;
        Reject(widget.Validate);
        slider.Min = 0;
        number.Min = 101;
        Reject(widget.Validate);
        number.Min = 0;
        choice.Options = "";
        Reject(widget.Validate);
        choice.Options = "A\nB";
        button.Action = null;
        Check(widget.BuildAction(button, null).Steps.Count == 6, "Sadece alanları gönderen buton");

        var part = new WidgetPart { Id = "ver", X = 6, Y = 3, W = 6, H = 1 };
        Check(WidgetDefinition.Fits(widget.Parts, part), "Kendi konumunu değiştirme");
        part.X = 7;
        Check(!WidgetDefinition.Fits(widget.Parts, part), "Izgara dışı");
        part.X = 0;
        part.Y = 1;
        Check(!WidgetDefinition.Fits(widget.Parts, part), "Çakışan konum");

        var panel = PanelLayout.Standard();
        for (int i = 0; i < 2; i++)
            Check(panel.Insert(new PanelTile { Title = "Kutu", Key = "widget", Widget = widget, W = 6, H = 4 }, Point.Empty),
                "İkinci özel widget");
        var loaded = PanelLayout.Decode(panel.Encode());
        Check(loaded.Tiles.Count(t => t.Designed) == 2 && loaded.Tiles.Last().Widget.Parts[0].Value == "İSTANBUL",
            "Widget düzeni geri yüklenmedi");
        loaded.Tiles.Last().Widget.Parts[0].Binding.Target = "$Root$tcpIP";
        Reject(() => PanelLayout.Decode(loaded.Encode()));
        panel.Tiles[0].Widget = widget;
        Reject(() => PanelLayout.Decode(panel.Encode()));
        choice.Id = title.Id;
        Reject(widget.Validate);
    }
}

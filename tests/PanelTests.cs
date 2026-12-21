using System;
using System.Drawing;
using System.Linq;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

internal static class PanelTests
{
    private static void Reject(Action test)
    {
        try { test(); } catch (InvalidOperationException) { return; }
        throw new Exception("Geçersiz panel kabul edildi.");
    }

    public static void Run()
    {
        var standard = PanelLayout.Standard();
        var layout = PanelLayout.Decode(standard.Encode());
        var a = layout.Tiles[0];
        var b = layout.Tiles[1];
        if (layout.Tiles.Count != 7 || layout.CanPlace(a,b.Cells,false,out _) ||
            !layout.CanPlace(a,b.Cells,true,out var other) || other != b ||
            layout.CanPlace(a,new Rectangle(20,1,9,4),false,out _) ||
            layout.CanPlace(a,new Rectangle(0,0,1,2),false,out _))
            throw new Exception("Izgara sınırları");
        var initial = a.Cells;
        a.Cells = b.Cells;
        b.Cells = initial;
        var button = new PanelTile { Key="button", Title="Saat", Tone=3, Shortcut=5, W=4,H=2 };
        button.Steps.Add(new PanelStep { Operation="HAZIR", Target="DİJİTAL SAAT VER" });
        if (!layout.Insert(button,Point.Empty) || button.Y != 16 || layout.Insert(a,Point.Empty))
            throw new Exception("Kutu ekleme");
        var clone = PanelLayout.Decode(layout.Encode());
        if (clone.Tiles.Last().Steps[0].Target != "DİJİTAL SAAT VER" || standard.Tiles[0].Cells != initial)
            throw new Exception("Taslak düzeni değiştirdi.");
        layout.Insert(clone.Tiles.Last(), Point.Empty);
        Reject(()=>PanelLayout.Decode(layout.Encode()));
        button.Steps[0] = new PanelStep { Operation="START", Target="TEST START;STOP" };
        Reject(()=>PanelActions.Validate(button));
        button.Steps[0] = new PanelStep { Operation="TEXT", Target="Root$tcpIP", Value="test" };
        Reject(()=>PanelActions.Validate(button));
        button.Steps[0] = new PanelStep { Operation="BEKLE", Value="-1" };
        Reject(()=>PanelActions.Validate(button));
    }
}

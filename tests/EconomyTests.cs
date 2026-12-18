using System;
using HaberturkAnakumandaTicker.Models;

internal static class EconomyTests
{
    public static void Run()
    {
        var item = new EconomyItem { DisplayName = "BİST", ShmBaseKey = "/economy/1604" };
        item.Validate(); // Fiyat ve gösterim hassasiyeti boş olabilir.
        item.ShmBaseKey = "/economy/Bist_100-A.1";
        item.DecimalPlaces = 0;
        item.Value = 999999999999.999999m;
        item.Validate();
        item.DecimalPlaces = 6;
        item.Value = -999999999999.999999m;
        item.Validate();
        item.Change = -1;
        item.IsActive = true;
        item.RememberValues();
        var edit = item.Clone();
        edit.Value = null;
        edit.Change = 0;
        edit.IsActive = false;
        if (edit.OriginalValue != item.Value || edit.OriginalChange != -1 || !edit.OriginalActive)
            throw new Exception("Düzenleme sırasında eski piyasa değerleri kayboldu.");

        foreach (var key in new[] { null, "/other/1", "/economy/", "/economy/1/2", "/economy/1\n",
                                    "/economy/Ü", "/economy/1 2", "/economy/\";", "/economy/" + new string('x', 92) })
            Invalid(item, i => i.ShmBaseKey = key);
        Invalid(item, i => i.DisplayName = "  ");
        Invalid(item, i => i.DisplayName = new string('A', 51));
        Invalid(item, i => i.DecimalPlaces = 7);
        Invalid(item, i => i.Value = 1000000000000m);
        Invalid(item, i => i.Value = -1000000000000m);
        Invalid(item, i => i.Value = 0.0000001m);
    }

    private static void Invalid(EconomyItem valid, Action<EconomyItem> change)
    {
        var item = valid.Clone();
        change(item);
        try { item.Validate(); }
        catch (ArgumentException) { return; }
        throw new Exception("Geçersiz ekonomi kaydı kabul edildi: " + item.ShmBaseKey + " " + item.Value);
    }
}

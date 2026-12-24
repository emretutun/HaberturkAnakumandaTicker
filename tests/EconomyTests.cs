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
        Invalid(item, i => i.SecCode = new string('x', 101));

        // Finans tablosundan gelen fiyat: yön değişimin işaretinden, ondalık elle verilmediyse tablodan.
        var dolar = new EconomyItem { DisplayName = "DOLAR", ShmBaseKey = "/economy/1590", SecCode = "USDTRY Curncy", Value = 1m, Change = 1 };
        HaberturkAnakumandaTicker.Data.EconomyItemRepository.ApplyLive(dolar,
            new HaberturkAnakumandaTicker.Data.EconomyItemRepository.SecurityPrice { LastPrice = 51.6275m, PriceChange = -0.0829m, Decimals = 4 });
        if (dolar.Value != 51.6275m || dolar.Change != -1 || dolar.DecimalPlaces != 4 || !dolar.IsLive)
            throw new Exception("Finans fiyatı kaleme uygulanmadı.");
        var altin = new EconomyItem { DisplayName = "ALTIN", ShmBaseKey = "/economy/1415", DecimalPlaces = 2 };
        HaberturkAnakumandaTicker.Data.EconomyItemRepository.ApplyLive(altin,
            new HaberturkAnakumandaTicker.Data.EconomyItemRepository.SecurityPrice { LastPrice = 6046.751m, PriceChange = 0m, Decimals = 3 });
        if (altin.DecimalPlaces != 2 || altin.Change != 0) throw new Exception("Elle verilen ondalık sayısı korunmadı.");
        altin.Validate();

        // Sponsor endeksi: önceki kapanış = son fiyat - değişim.
        var bist = new BistQuote { Symbol = "BIST 100", IndexSlot = 1, Last = 1m, Close = 1m };
        HaberturkAnakumandaTicker.Data.BistRepository.ApplyLive(bist, 11069.85m, 120.42m);
        if (bist.Last != 11069.85m || bist.Close != 10949.43m || !bist.IsLive || Math.Round(bist.Percent, 2) != 1.10m)
            throw new Exception("Endeks fiyatı finans tablosundan uygulanmadı.");
        HaberturkAnakumandaTicker.Data.BistRepository.ApplyLive(bist, 0m, 0m);
        if (bist.Last != 11069.85m) throw new Exception("Geçersiz endeks fiyatı kabul edildi.");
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

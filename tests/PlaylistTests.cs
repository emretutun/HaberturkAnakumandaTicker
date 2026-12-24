using System;
using System.Linq;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static class PlaylistTests
{
    public static void Run()
    {
        foreach (var name in new[] { "DUNYA", "EKONOMI", "GUNDEM", "SPOR" })
            Check(CategoryRepository.SeparatorFor(name) == "LCL_" + name + "_IN", "Kategori kodundan ayraç");
        Check(CategoryRepository.SeparatorFor("HAVA_YOL") == "LCL_HAVAYOL_IN" && CategoryRepository.SeparatorFor("HABER") == "LCL_GUNDEM_IN",
            "Yayın veritabanındaki kod yazımı");
        Check(CategoryRepository.SeparatorFor("BUGUN") == "" && CategoryRepository.SeparatorFor(null) == "", "Kulakçıksız kategori");

        // Yayın veritabanı: grup tablosunda 2, 3, 6 var; gündem (7) yalnızca haberlerde geçer. Sıra ilk haberden gelir.
        var live = CategoryRepository.Merge(new[]
        {
            new Category { Id = 2, Code = "EKONOMI", Title = "EKONOMİ", IsActive = true },
            new Category { Id = 3, Code = "SPOR", Title = "SPOR", IsActive = true },
            new Category { Id = 5, Code = "BUGUN", Title = "BUGÜN", IsActive = true },
            new Category { Id = 6, Code = "DUNYA", Title = "DÜNYA", IsActive = true }
        }, new System.Collections.Generic.Dictionary<int, int> { { 7, 0 }, { 2, 12 }, { 6, 23 }, { 3, 36 }, { 9, 50 } });
        Check(live.Select(c => c.Id).SequenceEqual(new[] { 7, 2, 6, 3, 9, 5 }), "Kategoriler bant sırasıyla, habersiz kategori sonda");
        Check(live[0].Title == "GÜNDEM" && live[0].SeparatorTemplate == "LCL_GUNDEM_IN" && live[0].IsActive, "Tabloda olmayan gündem grubu");
        Check(live[4].SeparatorTemplate == "" && live[4].IsActive, "Tanınmayan grup kulakçıksız");
        Check(CategoryRepository.Merge(new Category[0], new System.Collections.Generic.Dictionary<int, int>()).Single().Id == 7,
            "Haber yokken de gündem seçilebilir");
        Check(TickerMessageRepository.Bumper("2") == BumperType.Sesli && TickerMessageRepository.Bumper("1") == BumperType.Sessiz &&
            TickerMessageRepository.Bumper("") == BumperType.Yok && TickerMessageRepository.Bumper("9") == BumperType.Yok &&
            TickerMessageRepository.Bumper(null) == BumperType.Yok, "yazi3 bumper türü");
        Check(TickerMessageRepository.OrderSlots(new[] { 14, 12, 13 }).SequenceEqual(new[] { 12, 13, 14 }), "Sıra numaraları grupta kalır");
        Check(TickerMessageRepository.OrderSlots(new[] { 5, 5, 5 }).SequenceEqual(new[] { 5, 6, 7 }), "Aynı sıra numarası ayrışır");

        var tagged = new Category { Id = 2, SortOrder = 1, IsActive = true, SeparatorTemplate = "LCL_DUNYA_IN", Title = "DÜNYA" };
        var shortGroup = new Category { Id = 3, IsActive = true, SeparatorTemplate = "LCL_SPOR_IN", Title = "SPOR" };
        var categories = new[]
        {
            tagged, shortGroup,
            new Category { Id = 4, IsActive = false },
            new Category { Id = 1, IsActive = true }
        };
        var ordered = new[] { News(8, 2), News(9, 3), News(4, 2), News(1, 1), News(5, 2), News(7, 3), News(6, 4) };
        string skipped;
        var playable = TickerMessageRepository.SelectAutomatic(categories, ordered, out skipped);
        Check(skipped == "" && playable.Select(m => m.Id).SequenceEqual(new[] { 1, 7, 9, 4, 5, 8 }),
            "Otomatik dolum, kategori sırası, kısa kategori ve pasif kategori");
        var groups = TickerPlaylistBuilder.BuildMain(categories, playable);
        Check(groups.Count == 6 && groups[1].Elements[0].Design == "LCL_SPOR_IN" && groups[3].Elements[0].Design == "LCL_DUNYA_IN" &&
            groups.Select(g => g.Elements.Count).SequenceEqual(new[] { 1, 2, 1, 2, 1, 1 }), "İlk haber önünde tek ayraç");
        Check(groups[3].Elements[1].Values[0].Value == "Haber 4", "Kategori içi seçim sırası");
        ordered[2].SortOrder = 5;
        Check(TickerMessageRepository.SelectAutomatic(categories, ordered, out skipped)
            .Select(m => m.Id).SequenceEqual(new[] { 1, 7, 9, 5, 8, 4 }), "Sıra numarası önceliği ve aynı sırada küçük kayıt numarası");
        ordered[2].SortOrder = 0;

        var selected = new[] { News(8, 2) };
        Check(selected[0].MatchesContent(playable.Single(m => m.Id == 8)), "Güncel haber");
        Check(!selected[0].MatchesContent(null), "Silinen veya süresi biten haber");
        Check(!selected[0].MatchesContent(News(8, 1)), "Kategorisi değişen haber");
        selected[0].Text1 = "Değişti";
        Check(!selected[0].MatchesContent(playable.Single(m => m.Id == 8)), "Metni değişen haber");

        var kj = new TickerMessage { MessageType = MessageType.SD_KJ, Text1 = new string('İ', 42), Text2 = new string('ç', 64) };
        Check(TickerPlaylistBuilder.BuildSimple(MessageType.SD_KJ, new[] { kj }).Single().Elements.Single().Values.Count == 3,
            "SD KJ sınırdaki iki satır ve bumper");
        kj.Text2 += "!";
        Expect<ArgumentException>(() => TickerPlaylistBuilder.BuildSimple(MessageType.SD_KJ, new[] { kj }));
        kj.Text2 = "";
        kj.Text1 += "!";
        Expect<ArgumentException>(kj.ValidateText);
        kj.MessageType = MessageType.SD_TEK;
        kj.Text1 = new string('a', 500);
        kj.ValidateText();
        kj.Text1 += "!";
        Expect<ArgumentException>(kj.ValidateText);
        kj.Text1 = "tekrar";
        Check(TickerPlaylistBuilder.BuildSimple(MessageType.SD_TEK, new[] { kj }).Single().ToXml().Contains("<ttl>-1</ttl>"),
            "tekrar sayısı verilmezse sürekli döner");
        Check(TickerPlaylistBuilder.BuildSimple(MessageType.SD_TEK, new[] { kj }, 3).Single().ToXml().Contains("<ttl>3</ttl>"),
            "tekrar sayısı öğeye yazılır");
        Expect<ArgumentOutOfRangeException>(() => TickerPlaylistBuilder.BuildSimple(MessageType.SD_TEK, new[] { kj }, 0));
        kj.Text1 = "a\nb";
        Expect<ArgumentException>(kj.ValidateText);
    }

    private static TickerMessage News(int id, int category)
    {
        return new TickerMessage { Id = id, CategoryId = category, Text1 = "Haber " + id, IsActive = true };
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("Yayın listesi testi başarısız: " + name);
    }

    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception("Beklenen hata alınamadı: " + typeof(T).Name);
    }
}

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
        foreach (var name in new[] { "DUNYA_IN", "EKONOMI_IN", "GUNDEM_IN", "HAVAYOL_IN", "SPOR_IN" })
        {
            Check(CategoryRepository.SceneSeparator(name) == "LCL_" + name, "V02 ayraç dönüşümü");
            Check(CategoryRepository.SceneSeparator("LCL_" + name) == "LCL_" + name, "V03 ayraç adı");
        }
        Check(CategoryRepository.SceneSeparator("") == "" && CategoryRepository.SceneSeparator("TEST") == "TEST",
            "Boş ve özel ayraç");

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
        Check(skipped == "" && playable.Select(m => m.Id).SequenceEqual(new[] { 1, 9, 7, 8, 5, 4 }),
            "Otomatik dolum, kategori sırası, kısa kategori ve pasif kategori");
        var groups = TickerPlaylistBuilder.BuildMain(categories, playable);
        Check(groups.Count == 6 && groups[1].Elements[0].Design == "LCL_SPOR_IN" && groups[3].Elements[0].Design == "LCL_DUNYA_IN" &&
            groups.Select(g => g.Elements.Count).SequenceEqual(new[] { 1, 2, 1, 2, 1, 1 }), "İlk haber önünde tek ayraç");
        Check(groups[3].Elements[1].Values[0].Value == "Haber 8", "Kategori içi seçim sırası");
        ordered[2].CreatedAt = DateTime.Today;
        Check(TickerMessageRepository.SelectAutomatic(categories, ordered, out skipped)
            .Select(m => m.Id).SequenceEqual(new[] { 1, 9, 7, 4, 8, 5 }), "Tarih önceliği ve aynı saniyede büyük id");

        var selected = new[] { News(8, 2) };
        Check(selected[0].MatchesContent(playable.Single(m => m.Id == 8)), "Güncel haber");
        Check(!selected[0].MatchesContent(null), "Silinen veya süresi biten haber");
        Check(!selected[0].MatchesContent(News(8, 1)), "Kategorisi değişen haber");
        selected[0].Text1 = "Değişti";
        Check(!selected[0].MatchesContent(playable.Single(m => m.Id == 8)), "Metni değişen haber");
        var minute = new DateTime(2026, 12, 18, 23, 59, 0);
        Check(TickerMessageRepository.Minute(minute.AddSeconds(59.999)) == minute, "Gizli saniyeler");

        var kj = new TickerMessage { MessageType = MessageType.SD_KJ, Text1 = new string('İ', 40), Text2 = new string('ç', 62) };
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

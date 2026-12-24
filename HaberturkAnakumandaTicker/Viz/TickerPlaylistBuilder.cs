using System;
using System.Collections.Generic;
using System.Linq;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    /// <summary>DB kayıtlarını VizTicker gruplarına çevirir.</summary>
    public static class TickerPlaylistBuilder
    {
        /// <summary>
        /// Ana ticker: kategori sırasıyla, her kategorinin İLK haberinin önüne kategori ayracı
        /// (LCL_GUNDEM_IN vb.) eklenir. Ayraç Scroller'a girince ScrollerAction ile kategori
        /// director'ını (EKONOMI_IN...) oynatır ve o kategorinin kulakçığı çıkar.
        /// Her haber ayrı bir gruptur.
        /// </summary>
        public static List<TickerGroup> BuildMain(IEnumerable<Category> categories, IEnumerable<TickerMessage> playable)
        {
            var def = SceneConfig.Main;
            var groups = new List<TickerGroup>();
            var messages = playable.ToLookup(m => m.CategoryId);
            int n = 0;

            foreach (var cat in categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ThenBy(c => c.Id))
            {
                var items = messages[cat.Id];
                if (items.Any() && !string.IsNullOrWhiteSpace(cat.SeparatorTemplate) &&
                    !cat.SeparatorTemplate.StartsWith("LCL_", StringComparison.Ordinal))
                    throw new InvalidOperationException(cat.Title + " için V03 ayraç şablonunu seçin.");
                bool first = true;
                // SelectAutomatic her kategoride en yeni haberi öne alır.
                foreach (var m in items)
                {
                    if (m.MessageType != MessageType.MAIN)
                        throw new ArgumentException("Ana banda yalnızca ana bant haberleri gönderilebilir.");
                    m.ValidateText();
                    var g = new TickerGroup("main_" + (++n));
                    int key = 1;
                    if (first && !string.IsNullOrWhiteSpace(cat.SeparatorTemplate))
                        g.Add(new TickerElement(key++, cat.SeparatorTemplate));
                    g.Add(new TickerElement(key, def.Template).Value(def.Label1, m.Text1));
                    groups.Add(g);
                    first = false;
                }
            }
            return groups;
        }

        /// <summary>Tek template'li tipler (SD_TEK, BIRAZDAN, SD_KJ).</summary>
        public static List<TickerGroup> BuildSimple(MessageType type, IEnumerable<TickerMessage> playable)
        {
            return BuildSimple(type, playable, -1);
        }

        /// <summary><paramref name="repeat"/>: her mesaj kaç kez gösterilsin (-1 = sürekli).</summary>
        public static List<TickerGroup> BuildSimple(MessageType type, IEnumerable<TickerMessage> playable, int repeat)
        {
            if (repeat == 0 || repeat < -1) throw new ArgumentOutOfRangeException(nameof(repeat));
            var def = SceneConfig.For(type);
            if (def == null || type == MessageType.MAIN)
                throw new ArgumentException("Tek şablonlu bant tipi seçin.");
            var groups = new List<TickerGroup>();
            int n = 0;
            foreach (var m in playable.OrderBy(x => x.SortOrder))
            {
                if (m.MessageType != type)
                    throw new ArgumentException("Seçili mesajın tipi hedef bantla uyuşmuyor.");
                m.ValidateText();
                var e = new TickerElement(1, def.Template) { Ttl = repeat }.Value(def.Label1, m.Text1);
                if (type == MessageType.SD_KJ)
                {
                    e.Value(def.Label2, m.Text2 ?? "");
                    e.Value(def.Label3, ((int)m.BumperType).ToString());
                }
                groups.Add(new TickerGroup(type.ToString().ToLowerInvariant() + "_" + (++n)).Add(e));
            }
            return groups;
        }
    }
}

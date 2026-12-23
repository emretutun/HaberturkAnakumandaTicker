using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    internal static class NewscastFeed
    {
        internal static Dictionary<MessageType,List<TickerMessage>> Read()
        {
            using (var db = Db.Open()) return Read(db);
        }

        internal static Dictionary<MessageType,List<TickerMessage>> Read(MySqlConnection db)
        {
            var result = new Dictionary<MessageType,List<TickerMessage>>();
            using (var cmd = new MySqlCommand(@"SELECT sd_type, sd_value1, sd_value2
                FROM tbl_son_dakika_state WHERE is_debug=1 AND status=1 AND sd_type NOT LIKE 'AzSonra%' ORDER BY sd_type", db))
            {
                cmd.CommandTimeout = 3;
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        Add(result, reader.GetString(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2));
            }
            return result;
        }

        internal static void Add(Dictionary<MessageType,List<TickerMessage>> result, string key, string text, string bottom)
        {
            MessageType type;
            switch (key)
            {
                case "SonDakikaTicker": case "SD_TEK": type = MessageType.SD_TEK; break;
                case "BirazdanTicker": case "BIRAZDAN": type = MessageType.BIRAZDAN; break;
                case "SD_CIFT": return; // Eski prova kaydını yok say.
                case "KJSonDakika": case "SD_KJ": type = MessageType.SD_KJ; break;
                default: throw new InvalidOperationException("Tanımsız Newscast türü: " + key);
            }
            if (result.Keys.Any(t => SceneConfig.For(t).Layer == SceneConfig.For(type).Layer))
                throw new InvalidOperationException("Aynı katmanda iki aktif Newscast kaydı var: " + key);
            var lines = Lines(text);
            var lower = type == MessageType.SD_KJ ? Lines(bottom) : null;
            if (lines.Length == 0 || (lower != null && lower.Length != lines.Length))
                throw new InvalidOperationException("Newscast satır sayısını kontrol edin: " + key);
            var messages = new List<TickerMessage>();
            for (int i = 0; i < lines.Length; i++)
            {
                var item = new TickerMessage { MessageType = type, Text1 = lines[i], Text2 = lower?[i],
                    IsActive = true, SortOrder = i };
                item.ValidateText();
                messages.Add(item);
            }
            result.Add(type, messages);
        }

        /// <summary>Aktif az sonra isteği (yoksa null). Ticker kayıtlarından ayrı okunur; ön katmanda oynar.</summary>
        internal static AzSonraRequest ReadAzSonra()
        {
            using (var db = Db.Open())
            using (var cmd = new MySqlCommand(@"SELECT sd_type, sd_value1, sd_value2
                FROM tbl_son_dakika_state WHERE is_debug=1 AND status=1 AND sd_type LIKE 'AzSonra%' ORDER BY sd_type", db))
            {
                cmd.CommandTimeout = 3;
                AzSonraRequest result = null;
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        result = AzSonra(result, reader.GetString(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2));
                return result;
            }
        }

        // Tür adları prova içindir; gerçek Newscast adları öğrenilince yalnızca burası değişir.
        internal static AzSonraRequest AzSonra(AzSonraRequest current, string key, string text, string bottom)
        {
            string scene;
            switch (key)
            {
                case "AzSonraCanli": scene = SceneConfig.AzSonraScenes[0][0]; break;
                case "AzSonraLogolu": scene = SceneConfig.AzSonraScenes[1][0]; break;
                case "AzSonraVideo":
                    throw new InvalidOperationException("Az sonra video için video kaynağı henüz tanımlı değil.");
                default: throw new InvalidOperationException("Tanımsız Newscast türü: " + key);
            }
            if (current != null)
                throw new InvalidOperationException("Aynı anda iki aktif az sonra kaydı var: " + key);
            var top = Lines(text);
            var low = Lines(bottom);
            if (top.Length != 1 || low.Length != 1 || string.IsNullOrWhiteSpace(top[0]))
                throw new InvalidOperationException("Newscast satır sayısını kontrol edin: " + key);
            return new AzSonraRequest { Scene = scene, Top = top[0].Trim(), Bottom = (low[0] ?? "").Trim() };
        }

        private static string[] Lines(string value)
        {
            if (value != null && value.TrimStart().StartsWith("[", StringComparison.Ordinal))
                return new JavaScriptSerializer().Deserialize<string[]>(value);
            return new[] { value };
        }
    }

    internal sealed class AzSonraRequest
    {
        internal string Scene, Top, Bottom;

        internal bool SameAs(AzSonraRequest other)
        {
            return other != null && Scene == other.Scene && Top == other.Top && Bottom == other.Bottom;
        }
    }

    internal sealed class MainFeed
    {
        internal List<Category> Categories;
        internal List<TickerMessage> Messages;
        internal string Skipped;

        internal static MainFeed Read()
        {
            var data = new MainFeed { Categories = new CategoryRepository().GetAll(true) };
            data.Messages = new TickerMessageRepository().GetPlayable(MessageType.MAIN, out data.Skipped, data.Categories);
            return data;
        }

        internal bool SameAs(MainFeed other)
        {
            return other != null && Skipped == other.Skipped && Categories.Count == other.Categories.Count &&
                Categories.Zip(other.Categories, (a,b) => a.Id == b.Id && a.Title == b.Title &&
                    a.SortOrder == b.SortOrder && a.SeparatorTemplate == b.SeparatorTemplate).All(x => x) &&
                Messages.Count == other.Messages.Count && Messages.Zip(other.Messages, (a,b) =>
                    a.MatchesContent(b) && a.CreatedAt == b.CreatedAt).All(x => x);
        }
    }
}

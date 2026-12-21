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
                FROM tbl_son_dakika_state WHERE is_debug=1 AND status=1 ORDER BY sd_type", db))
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

        private static string[] Lines(string value)
        {
            if (value != null && value.TrimStart().StartsWith("[", StringComparison.Ordinal))
                return new JavaScriptSerializer().Deserialize<string[]>(value);
            return new[] { value };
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

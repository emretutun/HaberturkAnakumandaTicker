using System;
using System.Collections.Generic;
using System.Linq;
using HaberturkAnakumandaTicker.Models;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    public class TickerMessageRepository
    {
        private const string SelectSql =
            "SELECT id, message_type, category_id, text1, text2, bumper_type, sort_order, is_active, " +
            "valid_from, valid_to, created_at, updated_at FROM ticker_messages";

        private const string Playable =
            "is_active = 1 AND (valid_from IS NULL OR valid_from <= NOW())" +
            " AND (valid_to IS NULL OR valid_to >= NOW())";

        private const string ActiveCategory = " AND category_id IN (SELECT id FROM categories WHERE is_active = 1)";

        private const string PlaylistWhere =
            " WHERE message_type = 'MAIN' AND " + Playable +
            " AND created_at >= @from AND created_at < @until" + ActiveCategory;

        public List<TickerMessage> GetAll()
        {
            return Query(SelectSql + " ORDER BY message_type, category_id, sort_order, id", null);
        }

        /// <summary>Bir template tipinin tum mesajlari (CRUD listeleri icin).</summary>
        public List<TickerMessage> GetByType(MessageType type)
        {
            return Query(SelectSql + " WHERE message_type = @type ORDER BY category_id, sort_order, id",
                cmd => cmd.Parameters.AddWithValue("@type", type.ToString()));
        }

        /// <summary>
        /// Yayina gidebilecek mesajlar: aktif ve su an gecerlilik araliginda.
        /// MAIN icin kategori sirasina gore gelir (ayrac -> haberler -> ayrac -> ...).
        /// </summary>
        public List<TickerMessage> GetPlayable(MessageType type)
        {
            string skipped;
            return GetPlayable(type, out skipped);
        }

        public List<TickerMessage> GetPlayable(MessageType type, out string skipped, IEnumerable<Category> categories = null)
        {
            skipped = "";
            var messages = Query(SelectSql + " WHERE message_type = @type AND " + Playable +
                (type == MessageType.MAIN ? ActiveCategory : " ORDER BY sort_order, id"),
                cmd => cmd.Parameters.AddWithValue("@type", type.ToString()));
            if (type != MessageType.MAIN) return messages;
            return SelectAutomatic(categories ?? new CategoryRepository().GetAll(true), messages, out skipped);
        }

        // Otomatik dolumda yetersiz kategoriyi atla, diğer kategorilerin yayınını engelleme.
        internal static List<TickerMessage> SelectAutomatic(IEnumerable<Category> categories,
            IEnumerable<TickerMessage> playable, out string skipped)
        {
            var byCategory = playable.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
                .ToLookup(m => m.CategoryId);
            var result = new List<TickerMessage>();
            var missing = new List<string>();
            foreach (var c in categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ThenBy(c => c.Id))
            {
                var items = byCategory[c.Id];
                int count = items.Count();
                if (c.TooFewMessages(count))
                    missing.Add(c.Title + " (" + count + ")");
                else
                    result.AddRange(items);
            }
            skipped = missing.Count == 0 ? "" : string.Join(", ", missing) +
                " için gerekli " + Category.MinPerTaggedCategory + " haber bulunmadığından bu kategoriler atlandı.";
            return result;
        }

        /// <summary>Yönetim veya hızlı yayın ekranında seçilen mesajı göndermeden önce tekrar denetler.</summary>
        public TickerMessage RequireCurrent(TickerMessage selected, bool requirePlayable = true)
        {
            string sql = SelectSql + " WHERE id = @id" + (requirePlayable ? " AND " + Playable : "");
            var current = Query(sql, cmd => cmd.Parameters.AddWithValue("@id", selected.Id)).SingleOrDefault();
            if (!selected.MatchesContent(current))
                throw new InvalidOperationException("Mesaj değişmiş, silinmiş veya yayın için geçersiz. Listeyi yenileyip tekrar seçin.");
            return current;
        }

        /// <summary>Aralıkta girilmiş ve şu an geçerli haberlerden kategori başına en yeni N kayıt (MySQL 8).</summary>
        public List<TickerMessage> GetLatestForPlaylist(DateTime from, DateTime to, int limit)
        {
            if (limit <= 0) return new List<TickerMessage>();
            const string sql =
                "SELECT * FROM (SELECT m.*, ROW_NUMBER() OVER (PARTITION BY category_id ORDER BY created_at DESC, id DESC) AS rn" +
                " FROM ticker_messages m" + PlaylistWhere + ") ranked WHERE rn <= @limit ORDER BY category_id, rn";
            return Query(sql, cmd =>
            {
                AddRange(cmd, from, to);
                cmd.Parameters.AddWithValue("@limit", limit);
            });
        }

        public Dictionary<int, int> CountForPlaylist(DateTime from, DateTime to)
        {
            const string sql = "SELECT category_id, COUNT(*) AS n FROM ticker_messages" + PlaylistWhere + " GROUP BY category_id";
            var result = new Dictionary<int, int>();
            using (var conn = Db.Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddRange(cmd, from, to);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) result.Add(r.GetInt("category_id"), r.GetInt("n"));
            }
            return result;
        }

        // Seçiciler dakikayı gösterir. Gizli saniyeler ilk ve son dakikadaki haberleri dışlamasın.
        internal static DateTime Minute(DateTime value)
        {
            return value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMinute));
        }

        private static void AddRange(MySqlCommand cmd, DateTime from, DateTime to)
        {
            cmd.Parameters.AddWithValue("@from", Minute(from));
            cmd.Parameters.AddWithValue("@until", Minute(to).AddMinutes(1));
        }

        public TickerMessage GetById(int id)
        {
            var list = Query(SelectSql + " WHERE id = @id", cmd => cmd.Parameters.AddWithValue("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(TickerMessage m)
        {
            Validate(m);
            const string sql =
                "INSERT INTO ticker_messages (message_type, category_id, text1, text2, bumper_type, sort_order, is_active, valid_from, valid_to) " +
                "VALUES (@type, @cat, @t1, @t2, @bumper, @sort, @active, @from, @to)";
            using (var conn = Db.Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, m);
                cmd.ExecuteNonQuery();
                m.Id = (int)cmd.LastInsertedId;
                return m.Id;
            }
        }

        public bool Update(TickerMessage m)
        {
            Validate(m);
            const string sql =
                "UPDATE ticker_messages SET message_type = @type, category_id = @cat, text1 = @t1, text2 = @t2, " +
                "bumper_type = @bumper, sort_order = @sort, is_active = @active, valid_from = @from, valid_to = @to " +
                "WHERE id = @id";
            using (var conn = Db.Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, m);
                cmd.Parameters.AddWithValue("@id", m.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = new MySqlCommand("DELETE FROM ticker_messages WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Sıralama sırasında diğer editörlerin haber metni veya yayın bilgisi ezilmez.</summary>
        public void SaveOrder(IList<TickerMessage> ordered)
        {
            const string sql = "UPDATE ticker_messages SET sort_order = @next " +
                "WHERE id = @id AND sort_order = @previous AND message_type = @type AND category_id <=> @cat";
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                for (int i = 0; i < ordered.Count; i++)
                {
                    var m = ordered[i];
                    int next = (i + 1) * 10;
                    if (m.SortOrder == next) continue;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@next", next);
                    cmd.Parameters.AddWithValue("@id", m.Id);
                    cmd.Parameters.AddWithValue("@previous", m.SortOrder);
                    cmd.Parameters.AddWithValue("@type", m.MessageType.ToString());
                    cmd.Parameters.AddWithValue("@cat", Db.ToDb(m.CategoryId));
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Haber sırası değişmiş. Listeyi yenileyip tekrar deneyin.");
                }
                tx.Commit();
            }
        }

        /// <summary>Tip kurallari: MAIN kategorisiz olamaz, text2/bumper sadece SD_KJ'de anlamli.</summary>
        private static void Validate(TickerMessage m)
        {
            m.ValidateText();
            if (m.MessageType == MessageType.MAIN && !m.CategoryId.HasValue)
                throw new ArgumentException("MAIN mesajinin kategorisi secilmeli.");
            if (m.ValidFrom.HasValue && m.ValidTo.HasValue && m.ValidFrom > m.ValidTo)
                throw new ArgumentException("Baslangic tarihi bitis tarihinden sonra olamaz.");

            if (m.MessageType != MessageType.MAIN)
                m.CategoryId = null;
            if (m.MessageType != MessageType.SD_KJ)
            {
                m.Text2 = null;
                m.BumperType = BumperType.Yok;
            }
        }

        private static void AddParams(MySqlCommand cmd, TickerMessage m)
        {
            cmd.Parameters.AddWithValue("@type", m.MessageType.ToString());
            cmd.Parameters.AddWithValue("@cat", Db.ToDb(m.CategoryId));
            cmd.Parameters.AddWithValue("@t1", m.Text1);
            cmd.Parameters.AddWithValue("@t2", Db.ToDb(string.IsNullOrWhiteSpace(m.Text2) ? null : m.Text2));
            cmd.Parameters.AddWithValue("@bumper", (byte)m.BumperType);
            cmd.Parameters.AddWithValue("@sort", m.SortOrder);
            cmd.Parameters.AddWithValue("@active", m.IsActive);
            cmd.Parameters.AddWithValue("@from", Db.ToDb(m.ValidFrom));
            cmd.Parameters.AddWithValue("@to", Db.ToDb(m.ValidTo));
        }

        private static List<TickerMessage> Query(string sql, Action<MySqlCommand> addParams)
        {
            var list = new List<TickerMessage>();
            using (var conn = Db.Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                addParams?.Invoke(cmd);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        if (r.GetString("message_type") != "SD_CIFT") list.Add(Map(r));
                }
            }
            return list;
        }

        private static TickerMessage Map(MySqlDataReader r)
        {
            return new TickerMessage
            {
                Id = r.GetInt("id"),
                MessageType = (MessageType)Enum.Parse(typeof(MessageType), r.GetString("message_type")),
                CategoryId = r.GetIntOrNull("category_id"),
                Text1 = r.GetString("text1"),
                Text2 = r.GetStringOrNull("text2"),
                BumperType = (BumperType)r.GetInt("bumper_type"),
                SortOrder = r.GetInt("sort_order"),
                IsActive = r.GetBool("is_active"),
                ValidFrom = r.GetDateTimeOrNull("valid_from"),
                ValidTo = r.GetDateTimeOrNull("valid_to"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}

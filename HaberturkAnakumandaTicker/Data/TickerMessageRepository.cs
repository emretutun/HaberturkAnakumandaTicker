using System;
using System.Collections.Generic;
using System.Linq;
using HaberturkAnakumandaTicker.Models;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    /// <summary>
    /// Haberler yayın veritabanının (haberturktv_news) tablo düzeninden okunur. Her bandın kendi tablosu var:
    /// ana bant tbl_kayan_yazi, tek satır son dakika tbl_sondakika_ticker, birazdan tbl_sondakika_ticker_birazdan,
    /// iki satırlı son dakika tbl_son_dakika. Kayıt silinmez; durum sütunu -1 yapılır.
    /// </summary>
    public class TickerMessageRepository
    {
        /// <summary>Ana bantta yayına giren haber: kaldırılmamış, onaylı ve süresi dolmamış.</summary>
        internal const string MainPlayable =
            "status = 1 AND onay = 1 AND (kayan_yazi_expire_date IS NULL OR kayan_yazi_expire_date >= NOW())";

        private const string KjTypeCode = "SonDakikaKJ2021";

        private static string Table(MessageType type)
        {
            switch (type)
            {
                case MessageType.MAIN: return "tbl_kayan_yazi";
                case MessageType.SD_TEK: return "tbl_sondakika_ticker";
                case MessageType.BIRAZDAN: return "tbl_sondakika_ticker_birazdan";
                case MessageType.SD_KJ: return "tbl_son_dakika";
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        private static string StatusColumn(MessageType type)
        {
            return type == MessageType.SD_KJ ? "rec_status" : "status";
        }

        private static string OrderColumn(MessageType type)
        {
            return type == MessageType.SD_KJ ? "sira_no" : "`order`";
        }

        // Dört tablo aynı sütun adlarıyla okunur.
        private static string Select(MessageType type)
        {
            switch (type)
            {
                case MessageType.MAIN:
                    return "SELECT rec_id AS id, kayan_yazi_group_id AS category_id, title AS text1, NULL AS text2, " +
                        "'0' AS bumper, `order` AS sort_order, (status = 1 AND onay = 1) AS is_active, " +
                        "kayan_yazi_expire_date AS valid_to, kayan_yazi_date AS created_at FROM tbl_kayan_yazi";
                case MessageType.SD_KJ:
                    return "SELECT rec_id AS id, NULL AS category_id, yazi1 AS text1, yazi2 AS text2, " +
                        "yazi3 AS bumper, sira_no AS sort_order, (rec_status = 1) AS is_active, " +
                        "NULL AS valid_to, rec_time AS created_at FROM tbl_son_dakika";
                default:
                    return "SELECT rec_id AS id, NULL AS category_id, title AS text1, NULL AS text2, " +
                        "'0' AS bumper, `order` AS sort_order, (status = 1) AS is_active, " +
                        "NULL AS valid_to, kayan_yazi_date AS created_at FROM " + Table(type);
            }
        }

        /// <summary>Kaldırılmamış kayıtlar (yönetim listeleri).</summary>
        private static string Listed(MessageType type)
        {
            return StatusColumn(type) + " >= 0";
        }

        private static string Playable(MessageType type)
        {
            return type == MessageType.MAIN ? MainPlayable : StatusColumn(type) + " = 1";
        }

        private static string Order(MessageType type)
        {
            return " ORDER BY " + OrderColumn(type) + ", rec_id";
        }

        /// <summary>Bir bandın kaldırılmamış bütün mesajları (yönetim listeleri için).</summary>
        public List<TickerMessage> GetByType(MessageType type)
        {
            return Query(type, Select(type) + " WHERE " + Listed(type) + Order(type), null);
        }

        /// <summary>Yayına gidebilecek mesajlar, yayın sırasıyla.</summary>
        public List<TickerMessage> GetPlayable(MessageType type)
        {
            string skipped;
            return GetPlayable(type, out skipped);
        }

        public List<TickerMessage> GetPlayable(MessageType type, out string skipped, IEnumerable<Category> categories = null)
        {
            skipped = "";
            var messages = Query(type, Select(type) + " WHERE " + Playable(type) + Order(type), null);
            if (type != MessageType.MAIN) return messages;
            return SelectAutomatic(categories ?? new CategoryRepository().GetAll(true), messages, out skipped);
        }

        // Kategoriler sırayla, her kategoride haberler sıra numarasıyla. skipped şimdilik hep boş döner.
        internal static List<TickerMessage> SelectAutomatic(IEnumerable<Category> categories,
            IEnumerable<TickerMessage> playable, out string skipped)
        {
            var byCategory = playable.OrderBy(m => m.SortOrder).ThenBy(m => m.Id).ToLookup(m => m.CategoryId);
            var result = new List<TickerMessage>();
            foreach (var c in categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ThenBy(c => c.Id))
            {
                result.AddRange(byCategory[c.Id]);
            }
            skipped = "";
            return result;
        }

        /// <summary>Yönetim veya hızlı yayın ekranında seçilen mesajı göndermeden önce tekrar denetler.</summary>
        public TickerMessage RequireCurrent(TickerMessage selected, bool requirePlayable = true)
        {
            var type = selected.MessageType;
            string sql = Select(type) + " WHERE rec_id = @id AND " + (requirePlayable ? Playable(type) : Listed(type));
            var current = Query(type, sql, cmd => cmd.Parameters.AddWithValue("@id", selected.Id)).SingleOrDefault();
            if (!selected.MatchesContent(current))
                throw new InvalidOperationException("Mesaj değişmiş, silinmiş veya yayın için geçersiz. Listeyi yenileyip tekrar seçin.");
            return current;
        }

        public int Insert(TickerMessage m)
        {
            Validate(m);
            string sql;
            switch (m.MessageType)
            {
                case MessageType.MAIN:
                    sql = "INSERT INTO tbl_kayan_yazi (kayan_yazi_group_id, title, `order`, onay, kayan_yazi_date, " +
                        "kayan_yazi_expire_date, status) VALUES (@cat, @t1, @sort, @active, NOW(), @to, 1)";
                    break;
                case MessageType.SD_KJ:
                    sql = "INSERT INTO tbl_son_dakika (type_code, yazi1, yazi2, yazi3, rec_date, sira_no, rec_status) " +
                        "VALUES (@code, @t1, @t2, @bumper, CURDATE(), @sort, @active)";
                    break;
                default:
                    sql = "INSERT INTO " + Table(m.MessageType) + " (title, `order`, onay, kayan_yazi_date, status) " +
                        "VALUES (@t1, @sort, 0, NOW(), @active)";
                    break;
            }
            using (var conn = Db.OpenNews())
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
            string sql;
            switch (m.MessageType)
            {
                case MessageType.MAIN:
                    sql = "UPDATE tbl_kayan_yazi SET kayan_yazi_group_id = @cat, title = @t1, `order` = @sort, " +
                        "onay = @active, kayan_yazi_expire_date = @to WHERE rec_id = @id AND status >= 0";
                    break;
                case MessageType.SD_KJ:
                    sql = "UPDATE tbl_son_dakika SET yazi1 = @t1, yazi2 = @t2, yazi3 = @bumper, sira_no = @sort, " +
                        "rec_status = @active WHERE rec_id = @id AND rec_status >= 0";
                    break;
                default:
                    sql = "UPDATE " + Table(m.MessageType) + " SET title = @t1, `order` = @sort, status = @active " +
                        "WHERE rec_id = @id AND status >= 0";
                    break;
            }
            using (var conn = Db.OpenNews())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, m);
                cmd.Parameters.AddWithValue("@id", m.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Yayın veritabanındaki gibi satır silinmez, kaldırıldı (-1) olarak işaretlenir.</summary>
        public bool Delete(TickerMessage m)
        {
            string status = StatusColumn(m.MessageType);
            string sql = "UPDATE " + Table(m.MessageType) + " SET " + status + " = -1 WHERE rec_id = @id AND " + status + " >= 0";
            using (var conn = Db.OpenNews())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", m.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Ana bantta sıra numarası bütün bant için tektir. Bu yüzden yer değiştiren haberler
        /// grubun mevcut numaralarını paylaşır; diğer kategorilerin sırası bozulmaz.
        /// </summary>
        public void SaveOrder(IList<TickerMessage> ordered)
        {
            if (ordered.Count == 0) return;
            var type = ordered[0].MessageType;
            string column = OrderColumn(type);
            string sql = "UPDATE " + Table(type) + " SET " + column + " = @next WHERE rec_id = @id AND " + column + " = @previous";
            var slots = OrderSlots(ordered.Select(m => m.SortOrder));
            using (var conn = Db.OpenNews())
            using (var tx = conn.BeginTransaction())
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                for (int i = 0; i < ordered.Count; i++)
                {
                    var m = ordered[i];
                    if (m.MessageType != type) throw new ArgumentException("Sıralanan mesajlar aynı bantta olmalı.");
                    if (m.SortOrder == slots[i]) continue;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@next", slots[i]);
                    cmd.Parameters.AddWithValue("@id", m.Id);
                    cmd.Parameters.AddWithValue("@previous", m.SortOrder);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Haber sırası değişmiş. Listeyi yenileyip tekrar deneyin.");
                }
                tx.Commit();
            }
        }

        // Mevcut numaralar küçükten büyüğe dağıtılır. Aynı numara birden çok haberdeyse ilkinden başlayıp ardışık verilir.
        internal static List<int> OrderSlots(IEnumerable<int> current)
        {
            var slots = current.OrderBy(x => x).ToList();
            if (slots.Distinct().Count() != slots.Count)
                slots = Enumerable.Range(slots[0], slots.Count).ToList();
            return slots;
        }

        /// <summary>Tip kuralları: ana bant haberi kategorisiz olamaz, alt satır ve bumper yalnızca SD KJ'de anlamlı.</summary>
        private static void Validate(TickerMessage m)
        {
            m.ValidateText();
            if (m.MessageType == MessageType.MAIN && !m.CategoryId.HasValue)
                throw new ArgumentException("Ana bant haberinin kategorisi seçilmeli.");

            // Yayın veritabanında başlangıç tarihi yok; bitiş tarihi yalnızca ana bantta var.
            m.ValidFrom = null;
            if (m.MessageType != MessageType.MAIN)
            {
                m.CategoryId = null;
                m.ValidTo = null;
            }
            if (m.MessageType != MessageType.SD_KJ)
            {
                m.Text2 = null;
                m.BumperType = BumperType.Yok;
            }
        }

        private static void AddParams(MySqlCommand cmd, TickerMessage m)
        {
            cmd.Parameters.AddWithValue("@t1", m.Text1);
            cmd.Parameters.AddWithValue("@sort", m.SortOrder);
            // Ana bantta bu değer onay sütununa, diğerlerinde durum sütununa (1 yayında, 0 beklemede) yazılır.
            cmd.Parameters.AddWithValue("@active", m.IsActive ? 1 : 0);
            if (m.MessageType == MessageType.MAIN)
            {
                cmd.Parameters.AddWithValue("@cat", m.CategoryId.Value);
                cmd.Parameters.AddWithValue("@to", Db.ToDb(m.ValidTo));
            }
            else if (m.MessageType == MessageType.SD_KJ)
            {
                cmd.Parameters.AddWithValue("@code", KjTypeCode);
                cmd.Parameters.AddWithValue("@t2", m.Text2 ?? "");
                cmd.Parameters.AddWithValue("@bumper", ((int)m.BumperType).ToString());
            }
        }

        private static List<TickerMessage> Query(MessageType type, string sql, Action<MySqlCommand> addParams)
        {
            var list = new List<TickerMessage>();
            using (var conn = Db.OpenNews())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                addParams?.Invoke(cmd);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Map(type, r));
                }
            }
            return list;
        }

        private static TickerMessage Map(MessageType type, MySqlDataReader r)
        {
            DateTime created = r.GetDateTimeOrNull("created_at") ?? DateTime.MinValue;
            string text2 = r.GetStringOrNull("text2");
            return new TickerMessage
            {
                Id = r.GetInt("id"),
                MessageType = type,
                CategoryId = r.GetIntOrNull("category_id"),
                Text1 = r.GetString("text1"),
                Text2 = string.IsNullOrEmpty(text2) ? null : text2,
                BumperType = Bumper(r.GetStringOrNull("bumper")),
                SortOrder = r.GetInt("sort_order"),
                IsActive = r.GetBool("is_active"),
                ValidTo = r.GetDateTimeOrNull("valid_to"),
                CreatedAt = created,
                UpdatedAt = created
            };
        }

        /// <summary>tbl_son_dakika.yazi3: 0 bumper yok, 1 sessiz, 2 sesli. Tanınmayan değer bumper'sız sayılır.</summary>
        internal static BumperType Bumper(string value)
        {
            int n;
            return int.TryParse((value ?? "").Trim(), out n) && n >= 0 && n <= 2 ? (BumperType)n : BumperType.Yok;
        }
    }
}

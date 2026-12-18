using System;
using System.Collections.Generic;
using HaberturkAnakumandaTicker.Models;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    public class EconomyItemRepository
    {
        private const string SelectSql =
            "SELECT id, display_name, shm_base_key, decimal_places, value_num, change_dir, sort_order, is_active, updated_at FROM economy_items";

        private static bool _schemaChecked;

        /// <summary>Eski şemada olmayan value_num / change_dir sütunlarını ekler (bir kez).</summary>
        private static void EnsureSchema(MySqlConnection conn)
        {
            if (_schemaChecked) return;
            AddColumnIfMissing(conn, "value_num", "DECIMAL(18,6) NULL AFTER decimal_places");
            AddColumnIfMissing(conn, "change_dir", "TINYINT NOT NULL DEFAULT 0 AFTER value_num");
            _schemaChecked = true;
        }

        private static void AddColumnIfMissing(MySqlConnection conn, string column, string definition)
        {
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() " +
                "AND table_name = 'economy_items' AND column_name = @c", conn))
            {
                cmd.Parameters.AddWithValue("@c", column);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;
            }
            using (var cmd = new MySqlCommand("ALTER TABLE economy_items ADD COLUMN " + column + " " + definition, conn))
                cmd.ExecuteNonQuery();
        }

        private static MySqlConnection Open()
        {
            var conn = Db.Open();
            try
            {
                EnsureSchema(conn);
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public List<EconomyItem> GetAll(bool onlyActive = false)
        {
            string sql = SelectSql + (onlyActive ? " WHERE is_active = 1" : "") + " ORDER BY sort_order, id";
            var list = new List<EconomyItem>();
            using (var conn = Open())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    list.Add(Map(r));
            }
            return list;
        }

        public EconomyItem GetById(int id)
        {
            using (var conn = Open())
            using (var cmd = new MySqlCommand(SelectSql + " WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int Insert(EconomyItem e)
        {
            e.Validate();
            const string sql =
                "INSERT INTO economy_items (display_name, shm_base_key, decimal_places, value_num, change_dir, sort_order, is_active) " +
                "VALUES (@name, @shm, @dec, @val, @chg, @sort, @active)";
            using (var conn = Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddMetadata(cmd, e);
                cmd.Parameters.AddWithValue("@val", Db.ToDb(e.Value));
                cmd.Parameters.AddWithValue("@chg", Math.Sign(e.Change));
                cmd.ExecuteNonQuery();
                e.Id = (int)cmd.LastInsertedId;
                return e.Id;
            }
        }

        /// <summary>Yönetim ekranı fiyat ve yönü düzenlemez. Güncel piyasa verisi korunur.</summary>
        public bool Update(EconomyItem e)
        {
            e.Validate();
            const string sql =
                "UPDATE economy_items SET display_name = @name, shm_base_key = @shm, decimal_places = @dec, " +
                "sort_order = @sort, is_active = @active WHERE id = @id";
            using (var conn = Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddMetadata(cmd, e);
                cmd.Parameters.AddWithValue("@id", e.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Otomatik hesaplanan yön yalnızca okunan satır hâlâ güncelse yazılır.</summary>
        public bool TryUpdateDirection(EconomyItem readItem, int newDirection)
        {
            readItem.Validate();
            const string sql = "UPDATE economy_items SET change_dir = @new " +
                "WHERE id = @id AND value_num <=> @val AND change_dir = @old AND is_active = @active " +
                "AND shm_base_key = @shm AND updated_at = @updated";
            using (var conn = Open())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@new", Math.Sign(newDirection));
                cmd.Parameters.AddWithValue("@val", Db.ToDb(readItem.Value));
                cmd.Parameters.AddWithValue("@old", readItem.Change);
                cmd.Parameters.AddWithValue("@active", readItem.IsActive);
                cmd.Parameters.AddWithValue("@id", readItem.Id);
                cmd.Parameters.AddWithValue("@shm", readItem.ShmBaseKey);
                cmd.Parameters.AddWithValue("@updated", readItem.UpdatedAt);
                if (cmd.ExecuteNonQuery() != 1) return false;
                readItem.Change = Math.Sign(newDirection);
                readItem.RememberValues();
                return true;
            }
        }

        /// <summary>Tobleron'da düzenlenen satırları tek işlemde kaydeder.</summary>
        public void UpdateValues(IEnumerable<EconomyItem> edited)
        {
            var rows = new List<EconomyItem>(edited);
            if (rows.Count == 0) return;
            var ids = new HashSet<int>();
            foreach (var item in rows)
            {
                if (item == null || item.Id <= 0 || !ids.Add(item.Id))
                    throw new ArgumentException("Geçersiz veya yinelenen ekonomi satırı.");
                item.Validate();
            }

            const string sql = "UPDATE economy_items SET value_num = @val, change_dir = @chg, is_active = @active " +
                "WHERE id = @id AND shm_base_key = @shm AND value_num <=> @oldVal " +
                "AND change_dir = @oldChg AND is_active = @oldActive";
            using (var conn = Open())
            using (var tx = conn.BeginTransaction())
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                foreach (var item in rows)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@val", Db.ToDb(item.Value));
                    cmd.Parameters.AddWithValue("@chg", Math.Sign(item.Change));
                    cmd.Parameters.AddWithValue("@active", item.IsActive);
                    cmd.Parameters.AddWithValue("@id", item.Id);
                    cmd.Parameters.AddWithValue("@shm", item.ShmBaseKey);
                    cmd.Parameters.AddWithValue("@oldVal", Db.ToDb(item.OriginalValue));
                    cmd.Parameters.AddWithValue("@oldChg", item.OriginalChange);
                    cmd.Parameters.AddWithValue("@oldActive", item.OriginalActive);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException(item.DisplayName + " değişmiş veya silinmiş. Listeyi yenileyip tekrar deneyin.");
                }
                tx.Commit();
            }
        }

        public bool Delete(int id)
        {
            using (var conn = Open())
            using (var cmd = new MySqlCommand("DELETE FROM economy_items WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static void AddMetadata(MySqlCommand cmd, EconomyItem e)
        {
            cmd.Parameters.AddWithValue("@name", e.DisplayName);
            cmd.Parameters.AddWithValue("@shm", e.ShmBaseKey);
            cmd.Parameters.AddWithValue("@dec", Db.ToDb(e.DecimalPlaces));
            cmd.Parameters.AddWithValue("@sort", e.SortOrder);
            cmd.Parameters.AddWithValue("@active", e.IsActive);
        }

        private static EconomyItem Map(MySqlDataReader r)
        {
            int? dec = r.GetIntOrNull("decimal_places");
            int vi = r.GetOrdinal("value_num");
            var item = new EconomyItem
            {
                Id = r.GetInt("id"),
                DisplayName = r.GetString("display_name"),
                ShmBaseKey = r.GetString("shm_base_key"),
                DecimalPlaces = dec.HasValue ? (byte?)dec.Value : null,
                Value = r.IsDBNull(vi) ? (decimal?)null : r.GetDecimal(vi),
                Change = r.GetInt("change_dir"),
                SortOrder = r.GetInt("sort_order"),
                IsActive = r.GetBool("is_active"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
            item.RememberValues();
            return item;
        }
    }
}

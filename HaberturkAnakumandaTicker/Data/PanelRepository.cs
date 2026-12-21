using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Data
{
    // Tek profilin kutuları ve adımları aynı JSON belgesinde, birlikte kaydedilir.
    internal sealed class PanelRepository
    {
        private readonly string _station;
        internal PanelRepository(string station = null) { _station = station ?? Environment.MachineName; }

        internal Dictionary<string,string> Read(out string active)
        {
            active = null;
            var result = new Dictionary<string,string>(StringComparer.Ordinal);
            try
            {
                using (var db = Db.Open())
                using (var cmd = new MySqlCommand(@"SELECT profile_name, body, selected FROM panel_layouts
                    WHERE station=@station ORDER BY profile_name", db))
                {
                    cmd.Parameters.AddWithValue("@station", _station);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            string key = r.GetString(0);
                            result[key] = r.GetString(1);
                            if (r.GetBoolean(2)) active = key;
                        }
                }
            }
            catch (MySqlException e) when (e.Number == 1146) { }
            return result;
        }

        internal void Save(string name, PanelLayout layout)
        {
            if (layout != null && (string.IsNullOrWhiteSpace(name) || name.Length > 48))
                throw new InvalidOperationException("Düzen adı 1–48 karakter olmalı.");
            string json = layout?.Encode();
            if (json != null) PanelLayout.Decode(json);
            using (var db = Db.Open())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS panel_layouts (
                    station VARCHAR(64) NOT NULL, profile_name VARCHAR(48) NOT NULL,
                    body MEDIUMTEXT NOT NULL, selected TINYINT(1) NOT NULL DEFAULT 0,
                    PRIMARY KEY(station,profile_name)
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_bin";
                cmd.ExecuteNonQuery();
                using (var tx = db.BeginTransaction())
                {
                    cmd.Transaction = tx;
                    cmd.Parameters.AddWithValue("@station", _station);
                    cmd.CommandText = "UPDATE panel_layouts SET selected=0 WHERE station=@station";
                    cmd.ExecuteNonQuery();
                    if (json != null)
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@body", json);
                        cmd.CommandText = @"INSERT INTO panel_layouts(station,profile_name,body,selected)
                            VALUES(@station,@name,@body,1) ON DUPLICATE KEY UPDATE body=@body,selected=1";
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }
    }
}

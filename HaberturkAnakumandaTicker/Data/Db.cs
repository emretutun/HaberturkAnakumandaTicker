using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    /// <summary>
    /// MySQL baglanti yardimcisi. Baglanti cumlesi App.config -> connectionStrings["HtTicker"].
    /// </summary>
    public static class Db
    {
        private const string ConnectionName = "HtTicker";
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new ConfigurationErrorsException("App.config icinde '" + ConnectionName + "' baglanti cumlesi yok.");
                return cs.ConnectionString;
            }
        }

        /// <summary>Acilmis bir baglanti dondurur; using ile kullanin.</summary>
        public static MySqlConnection Open()
        {
            return Open(ConnectionString);
        }

        /// <summary>
        /// Haber tablolarının (tbl_kayan_yazi, tbl_sondakika_ticker, tbl_son_dakika...) bağlantısı.
        /// App.config'te "HaberDb" bağlantı cümlesi varsa o, yoksa programın kendi veritabanı kullanılır.
        /// </summary>
        public static MySqlConnection OpenNews()
        {
            var cs = ConfigurationManager.ConnectionStrings["HaberDb"];
            var b = new MySqlConnectionStringBuilder(
                cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString) ? cs.ConnectionString : ConnectionString);
            // Haber tablolarında 0000-00-00 tarihleri olabilir.
            b.ConvertZeroDateTime = true;
            return Open(b.ConnectionString);
        }

        /// <summary>
        /// Finans tablosunun (tbl_security) bağlantısı. App.config'te "FinansDb" bağlantı cümlesi
        /// varsa o, yoksa programın kendi veritabanı kullanılır.
        /// </summary>
        public static MySqlConnection OpenFinance()
        {
            var cs = ConfigurationManager.ConnectionStrings["FinansDb"];
            var b = new MySqlConnectionStringBuilder(
                cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString) ? cs.ConnectionString : ConnectionString);
            b.ConvertZeroDateTime = true;
            return Open(b.ConnectionString);
        }

        private static MySqlConnection Open(string connectionString)
        {
            var conn = new MySqlConnection(connectionString);
            try
            {
                conn.Open();
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        /// <summary>Baglanti testi. Basariliysa MySQL surumunu dondurur.</summary>
        public static string TestConnection()
        {
            using (var conn = Open())
            {
                return conn.ServerVersion;
            }
        }

        // --- DataReader yardimcilari (NULL kontrolu) ---

        public static string GetStringOrNull(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static int? GetIntOrNull(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? (int?)null : Convert.ToInt32(r.GetValue(i));
        }

        public static DateTime? GetDateTimeOrNull(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? (DateTime?)null : r.GetDateTime(i);
        }

        public static int GetInt(this IDataRecord r, string column)
        {
            return Convert.ToInt32(r[column]);
        }

        public static bool GetBool(this IDataRecord r, string column)
        {
            return Convert.ToInt32(r[column]) != 0;
        }

        /// <summary>C# null -> DBNull.Value</summary>
        public static object ToDb(object value)
        {
            return value ?? DBNull.Value;
        }
    }
}

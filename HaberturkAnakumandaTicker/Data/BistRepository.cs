using System;
using System.Collections.Generic;
using HaberturkAnakumandaTicker.Models;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    internal static class BistRepository
    {
        internal static List<BistQuote> Read()
        {
            var quotes = new List<BistQuote>();
            try
            {
                using (var connection = Db.Open())
                using (var cmd = new MySqlCommand(@"SELECT symbol, COALESCE(index_slot,0), last_price,
                    previous_close, volume_tl FROM bist_demo_quotes ORDER BY index_slot IS NULL,index_slot,symbol", connection))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        quotes.Add(new BistQuote { Symbol = r.GetString(0), IndexSlot = r.GetInt32(1),
                            Last = r.GetDecimal(2), Close = r.GetDecimal(3), Volume = r.GetInt64(4) });
                }
            }
            catch (MySqlException ex) when (ex.Number == 1146)
            {
                throw new InvalidOperationException("Örnek BIST tablosu yok. ht_ticker üzerinde veritabani/4_bist_demo.sql çalıştırın.", ex);
            }
            ApplyLiveIndices(quotes);
            return quotes;
        }

        /// <summary>Endeksler sayfasındaki dört satırın finans tablosundaki (tbl_security) kodları, sıra 1-4.</summary>
        internal static readonly string[] IndexSecCodes = { "XU100 Index", "XU030 Index", "XBANK Index", "XUSIN Index" };

        /// <summary>
        /// Dört endeksin fiyatını finans tablosundan okur. Tabloda etkin kaydı olmayan endeks
        /// örnek değeriyle kalır. Hisseler (artan, düşen, hacim) bu tabloda güncel tutulmuyor.
        /// </summary>
        private static void ApplyLiveIndices(List<BistQuote> quotes)
        {
            using (var connection = Db.OpenFinance())
            using (var cmd = new MySqlCommand("SELECT sec_code, last_price, price_change FROM tbl_security " +
                "WHERE is_enabled = 1 AND sec_code IN (@c1, @c2, @c3, @c4)", connection))
            {
                for (int i = 0; i < IndexSecCodes.Length; i++) cmd.Parameters.AddWithValue("@c" + (i + 1), IndexSecCodes[i]);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int slot = Array.FindIndex(IndexSecCodes, c => string.Equals(c, r.GetString(0), StringComparison.OrdinalIgnoreCase)) + 1;
                        var q = quotes.Find(x => x.IndexSlot == slot);
                        if (slot > 0 && q != null) ApplyLive(q, r.GetDecimal(1), r.GetDecimal(2));
                    }
                }
            }
        }

        /// <summary>Önceki kapanış tabloda yok: son fiyattan değişim çıkarılarak bulunur.</summary>
        internal static void ApplyLive(BistQuote q, decimal lastPrice, decimal priceChange)
        {
            if (lastPrice <= 0 || lastPrice - priceChange <= 0) return;
            q.Last = lastPrice;
            q.Close = lastPrice - priceChange;
            q.IsLive = true;
        }

        internal static void Update(BistQuote original, decimal last, decimal close, long volume)
        {
            using (var connection = Db.Open())
            using (var cmd = new MySqlCommand(@"UPDATE bist_demo_quotes SET last_price=@last,
                previous_close=@close,volume_tl=@volume WHERE symbol=@symbol AND last_price=@oldLast
                AND previous_close=@oldClose AND volume_tl=@oldVolume", connection))
            {
                cmd.Parameters.AddWithValue("@symbol", original.Symbol);
                cmd.Parameters.AddWithValue("@last", last);
                cmd.Parameters.AddWithValue("@close", close);
                cmd.Parameters.AddWithValue("@volume", volume);
                cmd.Parameters.AddWithValue("@oldLast", original.Last);
                cmd.Parameters.AddWithValue("@oldClose", original.Close);
                cmd.Parameters.AddWithValue("@oldVolume", original.Volume);
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Kayıt değişmiş. Yenileyip tekrar deneyin.");
            }
        }
    }
}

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
                throw new InvalidOperationException("Örnek BIST tablosu yok. ht_ticker üzerinde bist_demo.sql çalıştırın.", ex);
            }
            return quotes;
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

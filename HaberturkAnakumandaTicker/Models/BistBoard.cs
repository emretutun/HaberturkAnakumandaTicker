using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HaberturkAnakumandaTicker.Models
{
    internal enum BistLayout { None, Volume5, Movers4, Movers5, Ziraat }

    internal sealed class BistQuote
    {
        public string Symbol { get; set; }
        public int IndexSlot { get; set; }
        public decimal Last { get; set; }
        public decimal Close { get; set; }
        public long Volume { get; set; }
        /// <summary>Değer finans tablosundan (tbl_security) geldi; elle düzenlenmez.</summary>
        public bool IsLive { get; set; }
        public decimal Difference => Last - Close;
        public decimal Percent => Difference * 100m / Close;
    }

    internal sealed class BistRow
    {
        public int Page { get; }
        public int Position { get; }
        public int Code { get; }
        public BistQuote Quote { get; }
        public string Title { get; }

        internal BistRow(int page, string title, int position, int code, BistQuote quote)
        {
            Page = page;
            Title = title;
            Position = position;
            Code = code;
            Quote = quote;
        }
    }

    internal static class BistBoard
    {
        internal static readonly string[] Titles = { "Endeksler", "En çok artan", "En çok düşen", "İşlem hacmi" };
        private static readonly int[] IndexCodes = { 1604, 1603, 3115, 2937 };

        internal static List<BistRow> Build(List<BistQuote> quotes, BistLayout layout = BistLayout.Ziraat)
        {
            if (quotes.Any(q => !Regex.IsMatch(q.Symbol ?? "", @"\A[A-Z0-9][A-Z0-9 ]{0,19}\z") ||
                q.Last <= 0 || q.Close <= 0 || q.Last >= 100000000 || q.Close >= 100000000 ||
                q.Volume < 0 || q.IndexSlot < 0 || q.IndexSlot > 4) ||
                quotes.Select(q => q.Symbol).Distinct().Count() != quotes.Count)
                throw new InvalidOperationException("BIST örnek verilerinde geçersiz veya tekrarlanan kayıt var.");

            var indices = quotes.Where(q => q.IndexSlot != 0).OrderBy(q => q.IndexSlot).ToList();
            var stocks = quotes.Where(q => q.IndexSlot == 0).ToList();
            if (stocks.Count != 100)
                throw new InvalidOperationException("100 örnek hisse gerekli.");

            var rows = new List<BistRow>();
            bool full = layout == BistLayout.Ziraat;
            if (full)
            {
                if (!indices.Select(q => q.IndexSlot).SequenceEqual(new[] { 1, 2, 3, 4 }))
                    throw new InvalidOperationException("Ziraat için dört endeks gerekli.");
                for (int i = 0; i < 4; i++) rows.Add(new BistRow(1, Titles[0], i + 1, IndexCodes[i], indices[i]));
            }
            if (full || layout == BistLayout.Movers4 || layout == BistLayout.Movers5)
            {
                int count = layout == BistLayout.Movers4 ? 4 : 5;
                AddPage(rows, full ? 2 : 1, 2, count, stocks.Where(q => q.Last > q.Close).OrderByDescending(q => q.Percent));
                AddPage(rows, full ? 3 : 2, 3, count, stocks.Where(q => q.Last < q.Close).OrderBy(q => q.Percent));
            }
            if (full || layout == BistLayout.Volume5)
                AddPage(rows, full ? 4 : 1, 4, 5, stocks.Where(q => q.Volume > 0).OrderByDescending(q => q.Volume));
            if (rows.Count == 0) throw new ArgumentException("Piyasa düzeni seçilmedi.");
            return rows;
        }

        private static void AddPage(List<BistRow> rows, int page, int sourcePage, int count, IOrderedEnumerable<BistQuote> ranked)
        {
            var top = ranked.ThenBy(q => q.Symbol, StringComparer.Ordinal).Take(count).ToList();
            if (top.Count != count)
                throw new InvalidOperationException(Titles[sourcePage - 1] + " sayfası için " + count + " uygun hisse gerekli.");
            for (int i = 0; i < count; i++)
                rows.Add(new BistRow(page, Titles[sourcePage - 1], i + 1, 4106 + (sourcePage - 2) * 5 + i, top[i]));
        }
    }
}

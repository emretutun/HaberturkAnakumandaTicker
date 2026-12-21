using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    internal static class BistSponsor
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private static string Path(BistRow row)
        {
            return SceneConfig.SponsorScene + "*TREE*$Root$ic_tasarim$sayfa_" + row.Page +
                "$" + row.Position + "$Root$ASHM";
        }

        // Yalnızca yüklenen BACK_SCENE örneğinin bağlantısı değiştirilir. Graphic Hub'a kaydedilmez.
        internal static void Fill(VizEngineClient viz, List<BistRow> rows)
        {
            foreach (var row in rows)
            {
                string plugin = Path(row) + "*FUNCTION*ApplySharedMemory*shmbasekey";
                string key = "/ht_ticker_demo/bist/" + row.Code;
                viz.Send(plugin + " SET " + key);
                if (viz.Send(plugin + " GET").Trim() != key)
                    throw new VizException("Piyasa test anahtarı bağlanamadı. Sayfa " + row.Page + ", satır " + row.Position);

                var q = row.Quote;
                viz.SetSharedMemory(key + "/decimalVal", "2");
                viz.SetSharedMemory(key + "/CF_LAST", q.Last.ToString("F2", Invariant));
                viz.SetSharedMemory(key + "/PCTCHNG", q.Percent.ToString("F2", Invariant));
                viz.SetSharedMemory(key + "/price_change", q.Difference.ToString("F2", Invariant));
                viz.SetSharedMemory(key + "/change", Math.Sign(q.Difference).ToString(Invariant));
                // Bu yazım VIA'daki ControlText field_id ile birebir aynıdır.
                viz.SetSharedMemory(key + "/orginalDisplayName", q.Symbol);
            }

            // Shared Memory güncellemesi bir sonraki karede görünebilir.
            var pending = new List<BistRow>(rows);
            var timer = Stopwatch.StartNew();
            do
            {
                pending.RemoveAll(row => viz.Send(Path(row) + "$orginalDisplayName*GEOM*TEXT GET").Trim() == row.Quote.Symbol);
                if (pending.Count == 0) return;
                Thread.Sleep(40);
            } while (timer.ElapsedMilliseconds < 1500);
            throw new VizException("Piyasa satırı doğrulanamadı. Sayfa " + pending[0].Page +
                ", satır " + pending[0].Position + ". Jenerik başlatılmadı.");
        }
    }
}

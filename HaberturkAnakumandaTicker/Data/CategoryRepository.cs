using System;
using System.Collections.Generic;
using System.Linq;
using HaberturkAnakumandaTicker.Models;
using MySql.Data.MySqlClient;

namespace HaberturkAnakumandaTicker.Data
{
    /// <summary>
    /// Ana bant kategorileri yayın veritabanındaki tbl_kayan_yazi_group tablosundan okunur.
    /// Tabloda kulakçık şablonu ve sıra yoktur: şablon kategori kodundan, sıra o kategorinin
    /// yayındaki ilk haberinin sıra numarasından çıkarılır (bantta sıra bütün haberler için tektir).
    /// </summary>
    public class CategoryRepository
    {
        /// <summary>Yayın veritabanında haberleri olan ama grup tablosunda satırı bulunmayan gündem grubu.</summary>
        internal const int GundemId = 7;

        private const int NoNewsOrder = 100000;

        public List<Category> GetAll(bool onlyActive = false)
        {
            var listed = new List<Category>();
            var firstOrder = new Dictionary<int, int>();
            using (var conn = Db.OpenNews())
            {
                using (var cmd = new MySqlCommand("SELECT kyg_id, kyg_name, kyg_name_tr, kyg_status FROM tbl_kayan_yazi_group", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        listed.Add(new Category
                        {
                            Id = r.GetInt("kyg_id"),
                            Code = r.GetString("kyg_name"),
                            Title = r.GetString("kyg_name_tr"),
                            SeparatorTemplate = SeparatorFor(r.GetString("kyg_name")),
                            IsActive = r.GetInt("kyg_status") == 1
                        });
                }
                using (var cmd = new MySqlCommand("SELECT kayan_yazi_group_id AS id, MIN(`order`) AS first_order FROM tbl_kayan_yazi WHERE " +
                    TickerMessageRepository.MainPlayable + " GROUP BY kayan_yazi_group_id", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) firstOrder[r.GetInt("id")] = r.GetInt("first_order");
                }
            }
            var all = Merge(listed, firstOrder);
            return onlyActive ? all.Where(c => c.IsActive).ToList() : all;
        }

        /// <summary>Tablodaki kategorilere tabloda olmayan grupları ekler ve yayın sırasına dizer.</summary>
        internal static List<Category> Merge(IEnumerable<Category> listed, IDictionary<int, int> firstOrder)
        {
            var all = listed.ToList();
            foreach (int id in firstOrder.Keys.Concat(new[] { GundemId }).Distinct())
                if (all.All(c => c.Id != id)) all.Add(Unlisted(id));
            foreach (var c in all)
            {
                int order;
                c.SortOrder = firstOrder.TryGetValue(c.Id, out order) ? order : NoNewsOrder + c.Id;
            }
            return all.OrderBy(c => c.SortOrder).ThenBy(c => c.Id).ToList();
        }

        private static Category Unlisted(int id)
        {
            bool gundem = id == GundemId;
            return new Category
            {
                Id = id,
                Code = gundem ? "GUNDEM" : "GRUP_" + id,
                Title = gundem ? "GÜNDEM" : "GRUP " + id,
                SeparatorTemplate = gundem ? SeparatorFor("GUNDEM") : "",
                IsActive = true
            };
        }

        /// <summary>Kategori kodunun sahnedeki kulakçık ayracı. Karşılığı olmayan kategori kulakçıksız geçer.</summary>
        internal static string SeparatorFor(string code)
        {
            switch ((code ?? "").Trim().Replace("_", "").ToUpperInvariant())
            {
                case "GUNDEM":
                case "HABER": return "LCL_GUNDEM_IN";
                case "EKONOMI": return "LCL_EKONOMI_IN";
                case "DUNYA": return "LCL_DUNYA_IN";
                case "SPOR": return "LCL_SPOR_IN";
                case "HAVAYOL": return "LCL_HAVAYOL_IN";
                default: return "";
            }
        }

        // Kategoriler yayın veritabanında tanımlıdır ve bu programdan değiştirilmez.
        public int Insert(Category c) { throw ReadOnly(); }
        public bool Update(Category c) { throw ReadOnly(); }
        public bool Delete(int id) { throw ReadOnly(); }

        private static Exception ReadOnly()
        {
            return new InvalidOperationException(
                "Kategoriler haber veritabanındaki tbl_kayan_yazi_group tablosunda tanımlıdır; bu ekrandan değiştirilemez. " +
                "Kulakçık ve sıra, kategori kodundan ve haberlerin sıra numarasından çıkarılır.");
        }
    }
}

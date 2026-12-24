using System;
using System.Text.RegularExpressions;

namespace HaberturkAnakumandaTicker.Models
{
    /// <summary>
    /// economy_items tablosu. Tobleron'da (TobleronLayerContainer$EKONOMI_DATA) dönen bir veri.
    /// </summary>
    public class EconomyItem
    {
        public int Id { get; set; }

        /// <summary>Ekranda görünen ad (template'teki user_info alanı).</summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Shared memory anahtarı, örnek: "/economy/1604". Sahne script'i "/" ile bölüp
        /// 3. parçayı (index 2) EKONOMI_LOGOS altındaki logo adı olarak kullanıyor.
        /// </summary>
        public string ShmBaseKey { get; set; }

        /// <summary>Boş ise sahne 2 basamak kullanır.</summary>
        public byte? DecimalPlaces { get; set; }

        /// <summary>Son değer (boşsa Viz'e değer yazılmaz).</summary>
        public decimal? Value { get; set; }

        /// <summary>Yön: 1 artış, -1 düşüş, 0 değişim yok (sahnedeki change container'ı).</summary>
        public int Change { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Finans tablosundaki (tbl_security) kayıt kodu, örnek: "USDTRY Curncy". Doluysa fiyat,
        /// yön ve ondalık sayısı o kayıttan okunur. Boşsa değer elle girilir.
        /// </summary>
        public string SecCode { get; set; }

        /// <summary>Değer bu okumada finans tablosundan geldi (elle düzenlenmez).</summary>
        public bool IsLive { get; internal set; }

        // updated_at saniye hassasiyetinde. Aynı saniyedeki fiyat değişikliklerini de koru.
        internal decimal? OriginalValue { get; private set; }
        internal int OriginalChange { get; private set; }
        internal bool OriginalActive { get; private set; }

        internal void RememberValues()
        {
            OriginalValue = Value;
            OriginalChange = Change;
            OriginalActive = IsActive;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(DisplayName) || DisplayName.Length > 50)
                throw new ArgumentException("Görünen ad boş olamaz ve en fazla 50 karakter olabilir.");
            if (ShmBaseKey == null || ShmBaseKey.Length > 100 ||
                !Regex.IsMatch(ShmBaseKey, @"\A/economy/[A-Za-z0-9_.-]+\z"))
                throw new ArgumentException(DisplayName + ": SHM anahtarı /economy/LOGO_KODU biçiminde olmalı (örnek /economy/1604).");
            if (SecCode != null && SecCode.Length > 100)
                throw new ArgumentException(DisplayName + ": fiyat kodu en fazla 100 karakter olabilir.");
            if (DecimalPlaces > 6)
                throw new ArgumentException(DisplayName + ": ondalık basamak sayısı 0 ile 6 arasında olmalı.");
            const decimal max = 999999999999.999999m;
            if (Value.HasValue && (Value < -max || Value > max || decimal.Round(Value.Value, 6) != Value.Value))
                throw new ArgumentException(DisplayName + ": değer en fazla 12 tam ve 6 ondalık basamak içerebilir.");
        }

        public EconomyItem Clone()
        {
            return (EconomyItem)MemberwiseClone();
        }

        /// <summary>Logo kodu (anahtarın son parçası, örnek: 1604).</summary>
        public string LogoCode
        {
            get
            {
                var p = (ShmBaseKey ?? "").Split('/');
                return p.Length >= 3 ? p[2] : "";
            }
        }
    }
}

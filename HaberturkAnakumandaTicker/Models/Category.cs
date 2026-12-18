namespace HaberturkAnakumandaTicker.Models
{
    /// <summary>
    /// categories tablosu. Ana ticker kategorisi ve sahnedeki ayrac template'i.
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        /// <summary>DUNYA, EKONOMI, GUNDEM, HAVAYOL, SPOR</summary>
        public string Code { get; set; }

        /// <summary>Ekranda gorunen baslik (GÜNDEM, DÜNYA...)</summary>
        public string Title { get; set; }

        /// <summary>Sahnedeki ayraç template adı (LCL_DUNYA_IN vb.). Boşsa kulakçık yok.</summary>
        public string SeparatorTemplate { get; set; }

        // Kısa kategoride sıradaki ayraç, önceki kulakçığı ekrandan çıkmadan keser.
        public const int MinPerTaggedCategory = 3;

        public bool TooFewMessages(int count)
        {
            return !string.IsNullOrWhiteSpace(SeparatorTemplate) && count > 0 && count < MinPerTaggedCategory;
        }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}

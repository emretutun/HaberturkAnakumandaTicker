using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    /// <summary>
    /// HT_TICKER_2026_V03 sahnesindeki isimler. Sahne değişirse sadece burası güncellenir.
    ///
    /// Template container adları "LCL_" ön ekli: ticker verisi yanlışlıkla başka bir
    /// engine'e ulaşsa bile oradaki sahnede bu template'ler olmadığı için gösterilemez.
    /// </summary>
    public static class SceneConfig
    {
        public const string SceneName = "HT_TICKER_2026_V03";

        /// <summary>Graphic Hub yolu; bağlanınca ana katmanda değilse bu sahne yüklenir.</summary>
        public const string ScenePath = "HABERTURK_2026/ANAKUMANDA/TICKER/" + SceneName;

        // ---- Layer director'ları (Scroller "Layer" ayarı)
        public const string LayerMain = "MainTickerLayer";
        public const string LayerSonDakika = "SonDakikaLayerContainer";
        public const string LayerTobleron = "TobleronLayerContainer";

        // ---- Layer director durakları
        public const string StopOut = "O";              // tüm layer'larda out durağı
        public const string StopMainTicker = "TICKER";  // MainTickerLayer: ana haber bandı
        public const string StopSdTek = "SDTEK";        // MainTickerLayer: son dakika tek satır bandı
        public const string StopBirazdan = "BIRAZDAN";  // MainTickerLayer: birazdan bandı

        // ---- SonDakikaLayerContainer durakları
        internal const string StopLegacySd = "TickerBuyukSonDakika";
        public const string StopSdKj = "KJSonDakika";

        /// <summary>
        /// SonDakikaLayerContainer: zaman → durak (2026-10-06 engine'de ölçüldü).
        /// 0=O, 1=KJSonDakika, 9=TickerBuyukSonDakika, ~9.98=O.
        /// </summary>
        public static readonly System.Collections.Generic.Dictionary<int, string> SonDakikaLayerStopsByTime =
            new System.Collections.Generic.Dictionary<int, string>
            {
                { 0, StopOut },
                { 1, StopSdKj },
                { 9, StopLegacySd },
                { 10, StopOut }
            };

        // ---- TobleronLayerContainer (2026-10-06 engine'de ölçüldü: 0=O, 1=Tobleron)
        public const string StopTobleron = "Tobleron";

        public static readonly System.Collections.Generic.Dictionary<int, string> TobleronLayerStopsByTime =
            new System.Collections.Generic.Dictionary<int, string>
            {
                { 0, StopOut },
                { 1, StopTobleron }
            };

        /// <summary>
        /// Tobleron kutuları: TOBANIM$1 ↔ TOBANIM$2 kendini tekrarlayan zincir. Her geçişte
        /// ticker_tobleron_onair değişir, Scroller reinitialize edilir ve LCL_TOBLERON'daki TEK öğe
        /// boştaki kutuya yüklenir. Bu yüzden uygulama her geçişten sonra sıradaki öğeyi gönderir.
        /// </summary>
        public const string DirectorTobAnim1 = "TOBANIM$1";
        public const string DirectorTobAnim2 = "TOBANIM$2";

        /// <summary>Shared memory alt anahtarları: anahtar + "/" + alan. Sadece yerel Viz'e yazılır.</summary>
        public const string EconomyValueField = "LCL_CF_LAST";   // ControlNum field_id (gerçek yayındaki CF_LAST'tan ayrı)
        public const string EconomyChangeField = "change";       // ControlSignContainer field_id
        public const string EconomyDecimalField = "decimalVal";  // template script'i okuyor

        // ---- Köşe logosu (LOGO_SCENE$LOGO_MAIN). Engine'e doğrudan director komutu gider.
        public const string DirectorLogo = "REKLAM_DONUS";      // ileri: logo normal (reklamdan dönüş), geri: logo al
        public const string DirectorReklamLogo = "REKLAM_VER";  // ileri: logo reklam görünümü

        /// <summary>
        /// Logo director'larının action'ları reji / reklam makinelerine uzaktan komut gönderen
        /// scriptleri tetikleyebilir (SetCornerLogo*, branding_send). Bu alanlardaki IP'lerin hepsi
        /// 127.0.0.1 olarak doğrulanmadan logo ve grafik komutu gönderilmez.
        /// </summary>
        public static readonly string[] RemoteIpFieldPaths =
        {
            "reji_control_scripts$program_logo_kontrol$HIDDEN_CONTROLLERS$Reji1IP",
            "reji_control_scripts$program_logo_kontrol$HIDDEN_CONTROLLERS$Reji2IP",
            "reji_control_scripts$program_logo_kontrol$HIDDEN_CONTROLLERS$Reji3IP",
            "reji_control_scripts$program_logo_kontrol$HIDDEN_CONTROLLERS$Reji4IP",
            "reji_control_scripts$program_logo_kontrol$HIDDEN_CONTROLLERS$tcpIP",
            "LOGO_SCENE$REKLAM_GROUP$reklam_scene$REKLAM_CONTROLLERS$tcpIP"
        };

        /// <summary>Tobleron durum alanı: ON = tobleron ekranda, OFF = değil.</summary>
        public const string TobleronStatusPath = "HIDDEN_CONTROLLERS$tobleronStatus";

        /// <summary>Bant zeminini (bant, saat) getiren director ve bitiş zamanı (sn).</summary>
        public const string DirectorTickerIn = "TICKER_IN";
        public const double TickerInEnd = 0.6;

        // SDTEK ve BIRAZDAN scroller'ları (sahne arşivinden okundu): genişlik 720, hız 1,2 birim/alan.
        // Hesapla 12 sn (600 alan, 50 alan/sn) çıkıyor ama engine'de 13 sn beklenince bant 8-9 sn boş kaldı
        // (2026-12-24, kullanıcı denemesi). Liste bittikten sonra son metnin çıkması için ölçülen süre:
        // 4,5 sn'de son metin yaklaşık 1 sn erken kesildi; 5,5 sn'ye çıkarıldı.
        // 5,5 sn'de çok az erken kaldı; 0,25 sn daha eklendi.
        public const double OverlayAutoOutSeconds = 8.25;

        /// <summary>
        /// MainTickerLayer director'ında durakların zamanı (saniye) → durak adı.
        /// Her durağın birden fazla kopyası var (geçiş animasyonları farklı). 2026-10-05'te engine'de
        /// her duraktan her hedefe GOTO_TRIO yapılıp varılan zaman okunarak çıkarıldı.
        /// Katman bu duraklara gidince sahne ilgili Scroller'ı kendisi açıp kapatıyor (active).
        /// </summary>
        public static readonly System.Collections.Generic.Dictionary<int, string> MainLayerStopsByTime =
            new System.Collections.Generic.Dictionary<int, string>
            {
                { 0, StopOut },
                { 1, StopMainTicker },
                { 2, StopSdTek },
                { 3, StopOut },
                { 4, StopBirazdan },
                { 5, StopMainTicker },
                { 6, StopBirazdan },
                { 7, StopSdTek }
            };

        // ---- Ticker dışı grafikler (2026-12-18'de V03 arşivinden okundu: director action'ları ve track değerleri).
        // Hepsi doğrudan engine director komutuyla verilir; VizTickerService gerekmez.

        /// <summary>Director ile verilip alınan grafik ya da mod.</summary>
        public sealed class GraphicDef
        {
            public string Key;
            public string Label;
            public string Hint;            // kartta küçük açıklama
            public string[] InDirectors;   // VER: hepsi START
            public string[] OutDirectors;  // AL: null ise InDirectors CONTINUE REVERSE, doluysa bunlar START
            public string TextPath;        // VER'den önce yazılacak metin container'ı (yoksa null)
            public string ContentPath;     // V03 arşivinde kapalı olan iç grup. Üst grup reklam kontrolünde kalır.
            public string DefaultText;
            public bool IsMode;            // true: TÜMÜNÜ AL dokunmaz (yas modu, reklam geçişi)
        }

        /// <summary>AKILLI_ISARETLER altındaki işaretler: container adı → panel yazısı.</summary>
        public const string SmartSignsPath = "LOGO_SCENE$AKILLI_ISARETLER";
        public static readonly string[][] SmartSigns =
        {
            new[] { "genel_izleyici", "Genel izleyici" },
            new[] { "yas_7", "7+" },
            new[] { "yas_13", "13+" },
            new[] { "yas_18", "18+" },
            new[] { "siddet", "Şiddet" },
            new[] { "cinsellik", "Cinsellik" },
            new[] { "olumsuz", "Olumsuz örnek" }
        };

        public const string GraphicSmartSignKey = "akilli";

        /// <summary>CANLI ve LOKASYON'u birlikte alan director (sahnedeki CANLI_LOKASYON_AL).</summary>
        public const string DirectorCanliLokasyonAl = "CANLI_LOKASYON_AL";

        public static readonly GraphicDef[] Graphics =
        {
            new GraphicDef { Key = "canli", Label = "CANLI", InDirectors = new[] { "CANLI_VER" },
                TextPath = "CANLI_LOKASYON$CANLI$text", DefaultText = "CANLI" },
            new GraphicDef { Key = "lokasyon", Label = "LOKASYON", InDirectors = new[] { "LOKASYON_VER" },
                TextPath = "CANLI_LOKASYON$LOKASYON$text" },
            new GraphicDef { Key = "solust", Label = "SOL ÜST YAZI", InDirectors = new[] { "SOL_UST_TEXT_IN" },
                OutDirectors = new[] { "SOL_UST_TEXT_OUT" }, ContentPath = "SOL_UST_TEXT$noname",
                TextPath = "SOL_UST_TEXT$noname$TEXT_BG$UST_TEXT", DefaultText = "SON DURUM" },
            new GraphicDef { Key = "twitter", Label = "SOSYAL MEDYA", InDirectors = new[] { "TWITTER_IN" },
                ContentPath = "LOGO_SCENE$twitter$TWITTER",
                TextPath = "LOGO_SCENE$twitter$TWITTER$twitter_group$noname$twitter_text", DefaultText = "@HaberturkTV" },
            new GraphicDef { Key = "saat", Label = "DİJİTAL SAAT", InDirectors = new[] { "DIJITAL_SAAT_VER" } },
            new GraphicDef { Key = GraphicSmartSignKey, Label = "AKILLI İŞARETLER", InDirectors = new[] { "AKILLI_ISARET_VER" } },
            new GraphicDef { Key = "secimsayac", Label = "SEÇİM SAYACI", InDirectors = new[] { "HT_SECIM_SAYAC" } },
            new GraphicDef { Key = "29ekim", Label = "29 EKİM LOGO", InDirectors = new[] { "29_EKIM_LOGO" } },
            new GraphicDef { Key = "yas", Label = "YAS MODU", InDirectors = new[] { "YAS_MOD" }, IsMode = true,
                Hint = "Bant, kulakçık ve son dakika görsellerini yas görünümüne çevirir." },
            new GraphicDef { Key = "reklam", Label = "REKLAM GEÇİŞİ", IsMode = true,
                InDirectors = new[] { "REKLAM_CONTROLLER", "REKLAM_CONTROLLER_HIDE" },
                Hint = "VER: bant ve tüm grafikler gizlenir (reklama giriş). AL: geri gelir." }
        };

        // ---- Az sonra (2026-12-18'de httickerazsonra.via arşivinden okundu).
        // Ticker ana katmandayken ön katmana yüklenir; ikisi ekranda birlikte durur, üst üste gelmez.
        // Dört sahne de aynı kumanda edilir; video (CLIP) ve resim (IMAGE) sahneleri görüntü kaynağı
        // belli olunca eklenecek (CLIP'in varsayılan videosu bir ağ paylaşımını gösteriyor).

        public const string AzSonraFolder = "HABERTURK_2026/ANAKUMANDA/AZ_SONRA/";
        public const string AzSonraLayerObject = "RENDERER*FRONT_LAYER";   // sahne yükleme
        public const string AzSonraScene = "FRONT_SCENE";                  // ağaç ve stage komutları

        /// <summary>Sahne adı → panel yazısı.</summary>
        public static readonly string[][] AzSonraScenes =
        {
            new[] { "AZ_SONRA_LIVE_v03", "Canlı görüntülü" },
            new[] { "AZ_SONRA_LOGOLU_v02", "Logolu" }
        };

        public const string AzSonraDirector = "Default";          // START: giriş, 1,2 sn'de durur; CONTINUE: çıkış
        public const double AzSonraOnAirTime = 1.2;
        public const string AzSonraChangeDirector = "ChangeControl"; // ekrandayken değişen metni animasyonla günceller
        public const string AzSonraShowHideDirector = "SHOW_HIDE";   // ileri: gizle
        public const string AzSonraDefaultHeader = "AZ SONRA";

        // Operatörün yazdığı alanlar (sahne scriptleri bunları ekrandaki metinle karşılaştırır)
        public const string AzSonraHeaderInput = "root$temp_header";
        public const string AzSonraTopInput = "root$ust_text";
        public const string AzSonraBottomInput = "root$alt_text";
        // Ekrandaki metinler (ilk verişte doğrudan yazılır)
        public const string AzSonraHeaderOnAir = "root$header";
        public const string AzSonraTopOnAir = "main_text$text";
        public const string AzSonraBottomOnAir = "sub_text$text";

        // ---- Sponsor (2026-12-18'de htsponsorsahne.via arşivinden okundu).
        // Sahneler kendi kendine oynar: giriş jeneriği → içerik → çıkış jeneriği. Canlı pencerenin
        // yerine geçecek şekilde tasarlanmış (SCALE_SPONSOR, canlı pencere durumuna göre ölçekler),
        // bu yüzden arka katmana yüklenir ve bitince BACK_LIVE_V2 geri yüklenir.
        // Yayındaki düzen GFX kanalı 1 olabilir (sahne scripti RENDERER*GFX*1 diyor): BILGI_GEREKENLER.md.

        public const string SponsorFolder = "HABERTURK_2026/ANAKUMANDA/SPONSOR_SAHNELER/";
        public const string SponsorLayerObject = "RENDERER*BACK_LAYER";
        public const string SponsorScene = "BACK_SCENE";
        public const string SponsorScaleDirector = "SCALE_SPONSOR";   // duraklar: O, KJ, V2, V3
        public const string BackLiveScenePath = "HABERTURK_2026/ANAKUMANDA/TICKER/BACK_LIVE_V2";
        public const string BackLiveSceneName = "BACK_LIVE_V2";
        public const string BackLiveDirector = "LIVE_LAYER";          // duraklar: O, KJ, V2, V3
        public const string LiveStatusPath = "HIDDEN_CONTROLLERS$LiveStatus";
        public static readonly string[] LiveStatuses = { "KJ", "V2", "V3" };   // "O" = tam ekran

        public sealed class SponsorDef
        {
            internal BistLayout Layout;
            public string Path;        // SponsorFolder altındaki yol
            public string Name;        // sahne adı
            public string Label;
            public string Kind;        // panelde görünen tür
            public double Seconds;     // giriş + içerik + çıkış toplamı
            public bool NeedsData => Layout != BistLayout.None;
            public string[] StartDirectors;
        }

        private static SponsorDef Clip(string path, string label, double seconds)
        {
            // Üç director aynı zaman çizgisinde; ayrı ayrı başlatılır (STAGE START ölçek director'ını da oynatırdı)
            return new SponsorDef
            {
                Path = path, Name = path.Substring(path.LastIndexOf('/') + 1), Label = label, Kind = "Reklam filmi",
                Seconds = seconds, StartDirectors = new[] { "giris_jenerik", "anim", "cikis_jenerik" }
            };
        }

        private static SponsorDef Data(string path, string label, string kind, double seconds, BistLayout layout)
        {
            // giris_jenerik sonunda içeriği, içerik de çıkış jeneriğini kendisi başlatır
            return new SponsorDef
            {
                Path = path, Name = path.Substring(path.LastIndexOf('/') + 1), Label = label, Kind = kind,
                Seconds = seconds, Layout = layout, StartDirectors = new[] { "giris_jenerik" }
            };
        }

        public static readonly SponsorDef[] Sponsors =
        {
            Data("AKYOL/AKYOL_1SAYFA_V2", "Akyol", "Piyasa tablosu, 1 sayfa", 24.8, BistLayout.Volume5),
            Data("ANKER/ANKER_1SAYFA_V1", "Anker (1 sayfa)", "Piyasa tablosu, 1 sayfa", 24.7, BistLayout.Volume5),
            Data("ANKER/ANKER_2SAYFA_V1", "Anker (2 sayfa)", "Piyasa tablosu, 2 sayfa", 19.8, BistLayout.Movers5),
            Data("BITAY/BITAY_4LU_V1", "Bitay (4'lü)", "Piyasa tablosu, 2 sayfa", 19.8, BistLayout.Movers4),
            Data("BITAY/BITAY_5LI_V1", "Bitay (5'li)", "Piyasa tablosu, 2 sayfa", 19.8, BistLayout.Movers5),
            Data("GOLDMAN/GOLDMAN_5LI_V1", "Goldman", "Piyasa tablosu, 1 sayfa", 30.7, BistLayout.Volume5),
            Clip("ISONEM/ISONEM_CUSTOM_V2", "İsonem", 24.9),
            Clip("MEDIAMARKT/MediaMarkt_Sponsor_V1", "MediaMarkt", 27.9),
            Clip("SARIYER_KOLA/SARIYER_KOLA_CUSTOM_V2", "Sarıyer Kola", 24.9),
            Clip("SIESTA/SIESTA_CUSTOM_V1", "Siesta", 33.2),
            Data("ZIRAAT/ZIRAAT_4SAYFA_V2", "Ziraat", "Borsa tablosu, 4 sayfa", 29.9, BistLayout.Ziraat)
        };

        /// <summary>Bir ticker tipinin sahnedeki karşılığı.</summary>
        public sealed class TickerDef
        {
            public string Layer;          // Scroller Layer (director)
            public string ElementSource;  // Scroller Element Source = VizTicker ticker adı
            public string Template;       // ticker_templates altındaki container adı (<design>)
            public string Label1;         // <value label=...>: template içindeki ControlText'li container'ın adı
            public string Label2;         // 2. alanın container adı (yoksa null)
            public string Label3;         // 3. alanın container adı (yoksa null)
        }

        // Label = container adı (2026-10-05 testte doğrulandı: "text").
        // ControlText açıklaması, field_id ve template adı eşleşmedi ("property setting failed").
        // V03 arşivindeki altı scroller'ın Element Source ve template adları LCL_ ile başlıyor.

        public static readonly TickerDef Main = new TickerDef
        {
            Layer = LayerMain, ElementSource = "LCL_TICKER",
            Template = "LCL_MainTicker_Template", Label1 = "text"
        };

        public static readonly TickerDef SdTek = new TickerDef
        {
            Layer = LayerMain, ElementSource = "LCL_SDTEK",
            Template = "LCL_SD_Tek", Label1 = "text"
        };

        public static readonly TickerDef Birazdan = new TickerDef
        {
            Layer = LayerMain, ElementSource = "LCL_BIRAZDAN",
            Template = "LCL_Birazdan", Label1 = "text"
        };

        public static readonly TickerDef SdKj = new TickerDef
        {
            Layer = LayerSonDakika, ElementSource = "LCL_SDKJ",
            Template = "LCL_SD_KJ", Label1 = "ust_satir", Label2 = "alt_satir", Label3 = "bumper_type"
        };

        public static readonly TickerDef Tobleron = new TickerDef
        {
            Layer = LayerTobleron, ElementSource = "LCL_TOBLERON",
            Template = "LCL_Tobleron_Template", Label1 = "user_info", Label2 = "text"
        };

        /// <summary>DB'deki mesaj tipinin ticker tanımı.</summary>
        public static TickerDef For(MessageType type)
        {
            switch (type)
            {
                case MessageType.MAIN: return Main;
                case MessageType.SD_TEK: return SdTek;
                case MessageType.BIRAZDAN: return Birazdan;
                case MessageType.SD_KJ: return SdKj;
                default: return null;
            }
        }
    }
}

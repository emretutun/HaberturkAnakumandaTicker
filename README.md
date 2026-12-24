# Habertürk Anakumanda Ticker 2026

Bu bir test projesidir gerçekliği bulunmamaktadır.

`HT_TICKER_2026_V03` Viz sahnesini **VizTickerService** ve Viz Engine komutlarıyla yöneten
Windows Forms (.NET Framework 4.8) anakumanda uygulaması. Veriler yerel MySQL'den gelir.

> **Test / öğrenme projesi.** Varsayılan hedef `127.0.0.1:6100`. İzin listesinden uzak bir Viz Engine
> seçilebilir. Ticker ve ekonomi verileri yalnızca yerel hedefe gönderilir. [Güvenlik](#güvenlik)

## Özellikler

Ana kumandada solda Ana Bant ve Tobleron, ortada Son Dakika, Birazdan ve Az Sonra, sağda Grafikler ve Sponsor bulunur. Full HD ekranda tüm bölümler aynı anda görünür. Küçük pencerelerde kumanda alanı kaydırılabilir.

| Bölüm | Ne yapar |
|---|---|
| **Ana Bant** | Aktif haberleri kategori sırasıyla, her kategoride en yeni önce gösterir. **ANA BANDI VER** ile başlatın. |
| **Son Dakika** | Tek satır (SD Tek) veya iki satır (SD KJ). *Listeye ekle* mesajı kaydeder. *Ekle ve yayına ver* kaydeder ve hemen yayınlar. *Yayından al* seçilen bandı kapatır. |
| **Birazdan** | Birazdan bandı, Son Dakika ile aynı akış. |
| **Tobleron** | Ekonomi verileri (BIST, dolar, euro, altın…). Değerler Viz shared memory'ye yazılır, kutular sırayla döner. DB 2 sn'de bir kontrol edilir; değişen değer ekranda canlı güncellenir, yön (▲/▼) otomatik belirlenir. |
| **Az Sonra** | Canlı görüntülü ya da logolu sahnede başlığı ve iki satırı önizleyin. VER grafiği ön katmana getirir. GÜNCELLE aynı sahnenin metnini değiştirir. Sahneyi değiştirmeden önce AL ile grafiği kaldırın. |
| **Sponsor** | 11 sponsor sahnesi arka katmanda oynar. Süre bitince canlı pencere geri yüklenir. Yedi piyasa tablosu yerel prova verisi alır. SPONSOR VER veya satıra çift tıklama onay sormadan oynatır. |
| **Grafikler** | Canlı, lokasyon, sol üst yazı, sosyal medya, dijital saat, akıllı işaretler, seçim sayacı, 29 Ekim logosu, yas modu ve reklam geçişi. Designer'daki düğmeler `SceneConfig.Graphics` içindeki sahne tanımlarına anahtarla bağlanır. |
| **Yönetim** | Haber, kategori, son dakika / birazdan listeleri, ekonomi verileri, ayarlar ve gelişmiş işlem günlüğü. |

Üst panelde hedef, bağlantı ve katman durumları ile logo komutları bulunur. **TÜMÜNÜ AL (F12)**
ana bant, son dakika, Tobleron, Az Sonra, sponsor ve Grafikler bölümündeki mod dışı grafikleri alır.
Bu oturumda VER yapılan özel buton ve widget’ların tanımlı AL adımları da çalışır.
Yas modu, reklam geçişi ve ayrı köşe logosunun hazır komutları ve director’ları F12’nin dışında kalır.
**F1** hızlı kullanım kılavuzunu açar. **Alt+1** ile **Alt+7** sırasıyla Ana Bant, Son Dakika, Birazdan, Tobleron, Az Sonra, Sponsor ve Grafikler bölümüne gider. **Alt+8** Yönetim ekranını açar veya kapatır. **Esc** ile kumandaya dönülür.

Uygulama açılışta kayıtlı MySQL ayarlarıyla ve Viz hedefiyle otomatik bağlantı kurmayı dener. Ana katman boşsa V03 yüklenir. Farklı bir ana sahne yüklüyse otomatik bağlantı ona dokunmaz; **Bağlan** düğmesi onay sorar ve V03'ü onun yerine yükler.

Grafik ve logo düğmeleri doğrudan Viz'e komut gönderebilir. Sadece ayrı bir test ortamında kullanın.

### Panel düzeni ve özel butonlar

Repoda `PanelProva.cmd` dosyasını açın veya uygulamayı `--panel-prova` ile başlatın. Bu modda Viz, Newscast ve ticker bağlantıları açılmaz. Hazır kutular pasiftir. Özel butonlar adımlarını alt çubukta gösterir. MySQL düzenlerini okumak ve kaydetmek mümkündür.

1. Normal uygulamada **Ctrl+D** veya **Paneli düzenle** ile taslağı açın. Kutuyu sürükleyin, başka bir kutunun üzerine bırakarak yer değiştirin veya sağ alt köşesinden boyutlandırın. **Gizle** ile çıkardığınız kutuyu soldan geri ekleyebilirsiniz. Gizlenen kutunun mevcut yayın işlemleri sürer.
2. Boş hücreye sağ tıklayın veya **Özel buton ekle** seçin. Aynı director ile giriş ve ters çıkış için adını yazıp **VER ve AL oluştur** düğmesine basın. Ad, renk ve isterseniz F2–F11 kısayolu verin. Hazır işlev, director, metin, ACTIVE, Shared Memory ve bekleme adımlarını **Adım ekle** ile sıraya koyun. Mevcut satırı düzenlerken adım numarasını taşıyan güncelleme düğmesini kullanın. Son silinen adımı **Silineni geri al** ile kurtarabilirsiniz.
3. **Viz’den oku** director için isimleri, container işlemlerinde sahne ağacını getirir. Çift tıklayarak veya Enter ile yolu seçin. Kapalı dallar eksik olabilir. **Plugin** için **Pluginleri oku** seçili container üzerindeki FUNCTION listesini sorgular. Plugin ve parametre adlarını elle de yazabilirsiniz. **Komutları gör** yerel biçim kontrolü yapar. Yüklü sahneyi sorgulamak için **Sahneyi doğrula** kullanın. Özel butonlar yalnızca yerel Viz ve beklenen ana sahnede çalışır.
4. **Geçici uygula** değişiklikleri oturumla sınırlar. **Kaydet ve uygula** ilk kayıtta MySQL'de `panel_layouts` tablosunu oluşturur. Düzen ve butonlar bilgisayar adı ve profil adına göre saklanır. Aynı adla kaydetmek profili günceller. **Varsayılana dön** kayıtları silmeden orijinal ekranı açar. **Esc** taslaktan vazgeçer.

#### Hızlı widget kurulumu

1. **Ctrl+D → Widget ekle** yolunu izleyin veya panelde boş bir yere çift tıklayın. Lokasyon hazır seçili gelir. Canlı, Sosyal medya ve Dijital saat de hazırdır.
2. Ortada kutunun adını ve varsa başlangıç metnini yazın. Sağdaki gerçek kumanda kutusunda **VER** ve **AL** deneyin. Bu prova Viz’e komut göndermez. Sağda denediğiniz metin başlangıç değerini değiştirmez.
3. Kendi grafiğiniz için **Kendi metnim** seçin. Ana sahnedeki metin yolunu yazın veya **Viz’den seç** kullanın. Director girerseniz VER ve ters AL birlikte hazırlanır. Alanı boş bırakırsanız yalnızca metni gönderen bir düğme oluşur.
4. **Panele ekle** ile taslağa dönün. **Geçici uygula** bu oturum içindir. Sonraki açılışta da kullanmak için **Kaydet ve uygula** seçin.

**Gelişmiş tasarım** kutunun mevcut ayarlarıyla ızgarayı açar. **Geri** ile kolay ekrandaki taslağa dönebilirsiniz. Özel adımları, farklı katmanları veya farklı yerleşimleri bulunan kutular doğrudan gelişmiş editörde açılır.

Panel düzeninde **Geri al** veya **Ctrl+Z** ile son 30 taslak değişikliğini geri alabilirsiniz. Gelişmiş widget editörünün ayrı bir geri alma geçmişi ve **Ctrl+Y** ile yineleme özelliği vardır. Metin yazarken alanın kendi kısayolları geçerlidir.

#### Kopyalama ve sahne doğrulama

1. **Ctrl+D** ile düzeni açın. Özel bir widget veya özel buton seçin. **Kopyala** ya da **Ctrl+Shift+D** ilk uygun boş alana bağımsız bir kopya ekler. Hazır kutular tek örnektir. Klavye kısayolu kopyalanmaz.
2. Kopya başlangıçta aynı Viz hedeflerini kullanır. Örneğin ikinci bir Lokasyon kutusu için **Düzenle** ile adı, metin yolunu ve gerekiyorsa VER ve AL director’larını değiştirin. Özgün kutu değişmez.
3. Editörde **Sahneyi doğrula** seçili taslağın girişlerini ve iki işlem sırasını kontrol eder. Panel düzenindeki **Viz hedeflerini doğrula** tüm özel kutuları denetler. Ortak hedefler aynı kontrol sırasında tek sorguyu paylaşır. Hatalar raporun başında kutu adı ve ilgili adımla gösterilir. **Esc** ile raporu kapatın.
4. Denetim yerel Viz’e yalnızca GET gönderir. Sahne yüklemez, animasyon oynatmaz, kayıt veya yayın yapmaz. Katman, sahne adı, tam yol verilmişse klasör, container, okunabilen özellikler, plugin parametreleri ve director denetlenir. IMAGE için yalnızca container kontrol edilir. SHM ve beklemeler kontrol dışıdır. Çevrimdışıyken yalnızca taslağın biçimi kontrol edilir. Olumlu rapor görsel sonucu veya yazma iznini doğrulamaz.

#### Özel çıkışlar ve F12

- Her özel butonun **AL** listesine gereken çıkış adımlarını ekleyin. F12 bir işlemin tersini tahmin etmez. AL listesi boşsa o buton için ek bir komut üretilmez.
- Yerel Viz’in kabul ettiği VER işleminin çıkışı oturum boyunca bellekte tutulur. Panel değişse bile o sıradaki AL tanımı kullanılır. Elle AL yapıldıysa aynı çıkış yinelenmez. Uygulama yeniden açıldığında önceki oturumun özel çıkışları hatırlanmaz.
- **F12** Newscast dinlemeyi durdurur, sürmekte olan özel işlem sırasını keser ve standart grafiklerle birlikte bekleyen AL işlemlerini yürütür. Aynı AL sırası bir kez çalışır. Örneğin standart Lokasyon ile özel Lokasyon aynı director’a iki ters oynatma göndermez. Hazır VER işlemleri, köşe logosu, yas ve reklam modu director’ları F12 sırasında atlanır.
- Bir çıkış hata verirse diğer kutular denenir. Hatalı çıkış sonraki F12’de tamamlanmamış adımdan yeniden denenir. Sahne ve yazma kontrolleri geçerlidir.

#### Lokasyon ve durum takibi

- **Ctrl+D → Widget ekle → Lokasyon** ile V03 metin yolu, giriş ve çıkış tek seferde hazırlanır. Başlangıç metnini ortada düzenleyin. Sağdaki kutuda prova yapabilirsiniz. VER önce metni yazar ve ardından `LOKASYON_VER START` çalıştırır. AL yalnızca `LOKASYON_VER CONTINUE REVERSE` üretir. Prova sırasında Viz’e komut gönderilmez. **Panele ekle → Geçici uygula** ile operatör ekranında deneyin.
- Yeni metin ve buton kutuları 6×3 hücrede başlar. Eski 8×6 Lokasyon kutuları aynı standart yerleşimdeyse açılışta 6×3 gösterilir. Konumu ve farklı ölçüler korunur. Düzen, veritabanında ancak **Kaydet ve uygula** ile değişir.
- Tek director için butonu seçin, **Tek director / Ana sahne** alanında adı seçin veya yazın ve **Bağla** düğmesine basın. Giriş ve ters çıkış otomatik eklenir. Diğer katmanlar ve özel sıralar için **Gelişmiş** kullanılabilir.
- Yerel Viz’e bağlıyken aynı director’ı START ile açıp CONTINUE REVERSE ile kapatan butonlar otomatik izlenir. Zamanı 0,01 saniyeyi aşan ve duraklamış director yayında kabul edilir. İlgili Engine sürümü STATUS yanıtı vermiyorsa TIME kullanılır. Bu gösterge program çıkışındaki görüntüyü doğrulamaz. Bağlantı ve okuma hataları ayrı gösterilir.
- Farklı giriş ve çıkış director’ları, tek yönlü ya da karışık makrolar için otomatik yayın durumu çıkarılmaz. ACTIVE göstergesi container’ın açık veya kapalı olduğunu bildirir. Denetim ana durum yenilemesinde ve geçişin ilk üç saniyesinde yapılır. Aynı hedefin birden çok göstergesi tek sorguyu paylaşır. Bu izleme Newscast veya MySQL sorgusu yapmaz.

#### Tasarımcının kendi widget’ını oluşturması

1. **Ctrl+D → Widget ekle → Boş tasarımla başla** ekranını açın. **Metin ve buton** örneğiyle başlayın veya soldan bileşen sürükleyin. Seçili bileşeni oklarla taşıyabilir, Shift ve oklarla boyutlandırabilirsiniz.
2. Metin kutusunu seçin. **Plugin seç** içinde **TEXT** satırı doğrudan `GEOM*TEXT` özelliğidir. **ControlText** ise FUNCTION eklentisidir ve parametre adı gerektirir. Galeride yerel kurulumdaki ikonlar da görünür. Bunların her biri seçili container üzerinde bulunmayabilir.
3. Katmanı, sahneyi ve container yolunu elle girin. Örneğin ana V03 sahnesinde Lokasyon metninin yolu `$CANLI_LOKASYON$LOKASYON$text`. Bağlı bir Viz’de **Viz’den ağaç oku** ile yol da seçilebilir. **PLUGIN** işleminde **Container üzerindeki pluginleri oku** yalnızca o hedefin FUNCTION yanıtını gösterir.
4. Örnekte **VER** yalnızca alanları gönderir. Giriş ve çıkış animasyonu gerekiyorsa butona çift tıklayın, VER ve AL adımlarını ekleyin. **VER ile bu widget’taki girişleri gönder** işaretliyse metin, seçim, sayı, kaydırıcı, renk ve görsel alanları eklenme sırasıyla VER adımlarından önce gönderilir. AL girişleri uygulamaz. Birçok bağımsız grup gerekiyorsa ayrı widget’lar oluşturun.
5. **Önizle** ile operatörün göreceği kutuda deneme yapın. Bu alandaki değişiklikler kaydedilmez ve komutlar Viz’e gönderilmez. **Panele ekle** ile panel taslağına dönün, **Geçici uygula** ile oturumda deneyin. Kalıcı olması için **Kaydet ve uygula** kullanın.
6. Operatör ekranında toplu VER bulunmuyorsa her girişte **Uygula** görünür. **Aç / Kapat** operatör tıkladığında ACTIVE gönderir. İşaret son seçimi, yanındaki etiket Viz’den okunan durumu gösterir. **Değer oku** bileşeni yalnızca **Oku** ile sorgulanır.

#### Viz yolları ve özel butonlar

- **Sahne / yol** alanı yüklü sahne adını veya `SCENE*/Klasor/Sahne` biçiminde yolu kabul eder. Tam yol yazılırsa klasör de kontrol edilir. Bu alan sahne yüklemez. MAIN için mevcut V03 koruması sürer.
- **Container / Viz Path** alanına `$Root$Baslik`, `Root$Baslik` veya seçilen katmanla uyumlu `MAIN_SCENE*TREE*$Root$Baslik` yazılabilir. İşlem türü komutun kalanını belirler. Örneğin **Text** için `*GEOM*TEXT` otomatik eklenir.
- **Plugin** ile örneğin `ControlImage` ve `input` girilebilir. Parametre adını ve kabul ettiği değeri sahnede kontrol edin. Görseller için **Image** işlemi `IMAGE*/HT/Logo` biçiminde yol kullanır ve yalnızca SET destekler. Material için 0–1 arasında RGB veya RGBA, Position, Scaling ve Rotation için boşlukla ayrılmış üç sayı girin.
- **GET** seçilen özelliğin değerini buton çalıştırıldığında alt çubukta gösterir. **SET** değeri değiştirir. **Komutları gör** iki sırayı komut önizlemesinde gösterir. Hazır işlemler isimleriyle özetlenir.
- **VER** için en az bir adım ekleyin. **AL** listesine çıkış adımları eklerseniz butonun yanında ayrı AL görünür. Kısayol VER çalıştırır. **Düzene ekle** sonrasında **Geçici uygula** veya **Kaydet ve uygula** seçin. Yeni buton yer kalmazsa en alta eklenir.
- İkonlar yerel Viz3 kurulumundan okunur. Bulunamayan ikonların yerine simgeler gösterilir. İkonlar işlem türünü temsil eder, ilgili plugin'in sahneye eklenmiş olduğunu göstermez.

Normal uygulamada düzenleme ekranı otomasyonu durdurmaz. İzole denemeler için panel provasını kullanın.

### Yerel Newscast sitesi

1. Kurulu pakette ASP.NET Core Runtime 8 ile `derlenmis_uygulama/NewscastTest/NewscastTest.exe` çalıştırın. Kaynaktan başlatmak için .NET 8 veya üstü SDK ile `dotnet run --project NewscastTest` kullanın. Site, anakumandanın MySQL bağlantısını okur.
2. [Haber masasını açın](http://127.0.0.1:5080). Normal haberleri kategoriyle ekleyin. Kapalı ana bandı kumandadan VER ile başlatın. Son dakika ve Birazdan için Yayına ver ve AL kullanılabilir. Aynı katmandaki eski istek tek işlemde kapatılır.
3. Kayıt tamamlandıktan sonra site `127.0.0.1:5000` bağlantısına ASCII `NEWSCAST/1 REFRESH\n` gönderir. `QUEUED\n` yanıtı bildirimin sıraya alındığını gösterir. Görüntü Viz üzerinden doğrulanır. `NEWSCAST/1 PING\n` yalnızca `PONG\n` döner. Haber metni TCP üzerinden taşınmaz.
4. Anakumanda açılırken, bağlantı hazır olduğunda, bildirimde ve elle yenilemede güncel kayıtları okur. Periyodik haber sorgusu yoktur. Elle SQL değişiklikleri, geçerlilik tarihinin dolması veya kaçan bildirimler için **Tekrar bildir** kullanın. Bu işlem yeni kayıt eklemez. TCP ve site yalnızca aynı bilgisayara açıktır.

### Yayına hazırlarken

1. **ANA BANDI VER** geçerli haberleri okuyup başlatır. Kategori sırası korunur. Kategori içinde önce eklenme tarihi, sonra kayıt numarası azalan sıradadır. Yayında değişen liste otomatik yenilenir.
2. `ht_ticker` üzerinde `newscast_demo.sql` çalıştırın. **Newscast dinle** açılışta açıktır. Yalnızca `is_debug=1` durumları işlenir.
3. `status=1` kaydı otomatik verilir. Aynı içerik tekrar tetiklenmez. Değişen metin yenilenir. `status=0` olunca dinleyicinin verdiği içerik alınır. Dinleyici kapatılınca otomatik işlemler durur. F12 dinlemeyi kapatır ve grafikleri alır. Yeniden açıldığında aktif kayıtlar tekrar değerlendirilir.
4. `SonDakikaTicker` ve `BirazdanTicker` ana katmanı paylaşır. `KJSonDakika` ikinci katmanı kullanır. Her katmanda aynı anda bir türü aktif tutun. Çakışma veya okuma hatasında otomatik komut gönderilmez. Metinler `sd_value1` içinde düz yazı veya JSON dizisi olabilir. KJ alt satırı `sd_value2` alanındadır.
5. `AzSonraLogolu` ve `AzSonraCanli` az sonra grafiğini ön katmanda verir; üst satır `sd_value1`, isteğe bağlı alt satır `sd_value2` alanındadır. İkisinden yalnızca biri aktif olabilir. `AzSonraVideo` video kaynağı tanımlanana kadar reddedilir. Bu tür adları prova içindir.

SD KJ üst satırı 42, alt satırı 64 karakterle sınırlıdır. Geçerlilik gönderim sırasında kontrol edilir.
Yönetim'deki tek mesaj gönderiminde pasif veya süresi geçmiş kayıt için ayrıca onay istenir.

Tobleron boş fiyatlı ürünleri atlar. Döngüde fiyatı olan aktif ürün kalmazsa Tobleron kapanır.
Bağlantı kaybından sonra **Bağlan** ile durumu kontrol edin. Servis yeniden başladıysa listeleri tekrar gönderin ve gerekiyorsa Tobleron döngüsünü **VER** ile başlatın.

Sahnede olup henüz eklenmeyen grafikler ve yanıt bekleyen sorular: [BILGI_GEREKENLER.md](BILGI_GEREKENLER.md).

## Gereksinimler

- Windows, Visual Studio 2022+ (.NET Framework 4.8 hedefi)
- Viz Engine 3.14 (aynı makinede, `127.0.0.1:6100`)
- VizTickerService 3.1 (aynı makinede, yönetici olarak çalışıyor)
- MySQL 8 (yerel)
- Graphic Hub'da `HABERTURK_2026/ANAKUMANDA/TICKER/HT_TICKER_2026_V03` sahnesi

## Kurulum

1. **Veritabanı** için `ht_ticker_db.sql` yalnızca boş test ortamında çalıştırılır. Mevcut kurulumda yeniden çalıştırmayın. V02'de kullanılan beş kategori ayracı okunurken V03 adına çevrilir.
   Sponsor provası için kurulu `ht_ticker` üzerinde `bist_demo.sql` çalıştırın. Yönetim > BIST 100 ekranında son fiyat, önceki kapanış ve TL hacmini düzenleyin. Yayın Sırası listesinden önizleme için sponsor seçin. VER kayıtları yeniden okur. Tek sayfalılar hacme göre ilk beşi, iki sayfalılar önce artanları sonra düşenleri gösterir. Bitay 4’lü sayfa başına dört hisse gösterir. Ziraat’ın ilk sayfasında dört örnek endeks yer alır. Takip eden sayfalarda yüzdeye göre en çok artan, en çok düşen ve TL hacmine göre en yüksek beşer hisse bulunur. Hacim sıralama ölçütüdür. Gerçek piyasa bağlantısı yoktur.
2. Veritabanı adresi ve adı `HaberturkAnakumandaTicker/App.config` içinde tanımlıdır. Kayıtlı kullanıcı adı ve parola otomatik kullanılır.
3. `HaberturkAnakumandaTicker.slnx` dosyasını açıp **Debug** veya **Release** derleyin. Projenin AnyCPU yapılandırması iki durumda da x86 çıktı üretir.
   VizTicker COM interop'u `HaberturkAnakumandaTicker/lib/Interop.VIZTICKERLib.dll` olarak projede.
4. **Çalıştırma:** Uygulama **yönetici olarak** çalışır (`app.manifest` → `requireAdministrator`),
   çünkü VizTickerService yönetici olarak çalışıyor; aksi halde COM bağlantısı `CO_E_SERVER_EXEC_FAILURE` verir.
5. Viz Engine **On Air** modunda olmalı (director komutları başka modda reddedilir).

## Sahne ayarları (V03)

Yayındaki sahneyi bozmamak için test sahnesi V02'den kopyalandı ve şu isimler `LCL_` ile değiştirildi.
Veri yanlışlıkla başka bir engine'e gitse bile oradaki sahnede bu isimler olmadığı için gösterilmez.

| Ne | Değer |
|---|---|
| Scroller Element Source'ları | `LCL_TICKER`, `LCL_SDTEK`, `LCL_BIRAZDAN`, `LCL_SDKJ`, `LCL_TOBLERON` |
| Template'ler | `ticker_templates` altında `LCL_…` |
| Tobleron değer alanı | ControlNum field `LCL_CF_LAST` (her iki kutuda) |
| Uzak IP alanları | `Reji1IP`–`Reji4IP`, `tcpIP` (2 adet) = `127.0.0.1` |

Bütün sahne isimleri tek yerde: `Viz/SceneConfig.cs`.

## Nasıl çalışır (kısa)

- **Ticker verisi:** `VizTickerManager` → VizTickerService COM (`AddTicker` / `AddGroupAfterGroup`), olaylar `127.0.0.1:6301` tickertalk üzerinden dinlenir. Türkçe karakterler XML'de sayısal referans (`&#304;`) olarak gönderilir.
- **Grafik ver/al:** `Broadcaster` → layer director'larında `GOTO_TRIO` (bulunduğu durak director zamanından okunur). Bant zemini için `TICKER_IN` oynatılır.
- **Tobleron:** Değerler `/economy/<logo>/LCL_CF_LAST`, `/change`, `/decimalVal` shared memory anahtarlarına yazılır. `LCL_TOBLERON`'da her zaman tek öğe olur; `TOBANIM` her geçişte scroller'ı yeniler, uygulama servisten gelen `run` olayından 2 sn sonra sıradaki öğeyi gönderir.
- **Logo:** `REKLAM_DONUS` (ileri = logo ver / reklamdan dönüş, geri = logo al), `REKLAM_VER` (reklam logo).

## Güvenlik

Uygulama yayın ağındaki bir makinede çalıştığı için şu kurallar kodda zorunlu:

- Viz Engine hedefi varsayılan olarak `127.0.0.1:6100`. Üst paneldeki hedef kutusunda yalnızca `App.config` > `VizHosts` listesindeki adresler çıkar (`127.0.0.1` her zaman var, başka adres elle eklenmedikçe seçilemez). Yerel olmayan hedef seçilirken onay istenir; ticker verisi (VizTickerService) yalnızca yerel hedefte gönderilir. İçinde `127.0.0.1` dışında IPv4 adresi geçen komut hiçbir hedefe gönderilmez.
- VizTickerService'e yalnızca aynı makinedeki COM sunucusu üzerinden bağlanılır; tam olarak 1 `TickerService` süreci yoksa bağlanılmaz. Tickertalk bağlantısı yalnızca loopback'e açılır.
- Logo ve Grafikler komutlarından önce sahnedeki altı IP alanının tamamı `127.0.0.1` olarak doğrulanır. Okuma hatasında işlem durur.
- Yazma izni yerel test hedefinde başlangıçta açıktır. Yönetim'de kapatıldığında Viz ve ticker komutları, otomatik gönderim ve F12 engellenir. Veritabanı düzenleme ayrı çalışır.
- Shared memory verileri yalnızca yerel motora yazılır. Test motorunda `smm_udp_service` ve `smm_tcp_service` değerlerinin `NONE` olduğunu ayrıca kontrol edin.
- Uygulama Viz ve VizTickerService ayarlarını değiştirmez.

## Çevrimdışı test

NuGet paketlerini geri yükledikten sonra proje kökünde PowerShell ile `./tests/Run-OfflineTests.ps1` çalıştırın.
Testler sahte bir komut akışı kullanır. Formlar gösterilmeden oluşturulur. Viz Engine, VizTickerService ve MySQL bağlantısı açılmaz.
Gerçek görüntü, COM servisinin grup okuma desteği ve sponsor katmanı için [prova listesine](BILGI_GEREKENLER.md) bakın.

## Ekran düzenleme ve paylaşım

Visual Studio'da çözümü derledikten sonra üst çubuk ve üç sütunlu kumanda için `MainForm.cs` dosyasını seçip **Shift+F7** tuşlarına basın. Bölüm içeriği için `UI` klasöründeki ilgili kontrolü aynı şekilde açın. Ana Bant için `PlaylistControl.cs`, Son Dakika ve Birazdan için `QuickBroadcastControl.cs` kullanılır. Yerleşimler `.Designer.cs` dosyalarındadır. Normal C# dosyaları olayları, verileri ve anlık ekran durumunu yönetir.

Proje kökünde `./PaylasimHazirla.ps1` Release derleyip geçici klasöre temiz bir kaynak kopyası ve kullanıcı ZIP'i üretir. **Masaüstündeki htanakumanda klasörünü yenilemek** için asıl proje kökünden `./PaylasimHazirla.ps1 -MasaustunuGuncelle` çalıştırın. Önceki uygulama, kod ve yenilenen belgeler `%LOCALAPPDATA%\HaberturkAnakumandaTicker\Yedekler` altında tutulur. Eski yedeklerde kişisel bağlantı ayarları olabilir. Bunları paylaşmayın.

**ZIP ve kaynak kopyası kayıtlı MySQL parolasını içerir. Paketi kişisel kullanım için saklayın.** Kurulum yönergesi [ILK_OKU.txt](ILK_OKU.txt) içindedir. ZIP uygulama, bağımlılıklar ve boş bir test ortamı için SQL dosyasını içerir. VIA arşivleri ve analizler ayrı kalır.

## Proje yapısı

```
HaberturkAnakumandaTicker/
  Data/      MySQL repository'leri (Db.cs, *Repository.cs)
  Models/    Veri sınıfları
  Viz/       VizEngineClient, VizTickerManager, Broadcaster, TobleronController, SceneConfig, TickerXml
  UI/        Ekranlar (UserControl + .Designer.cs, Visual Studio Designer ile düzenlenebilir)
  lib/       Interop.VIZTICKERLib.dll
ht_ticker_db.sql   Veritabanı şeması ve örnek veriler
```

Kaynak dosyalar **UTF-8 (BOM'lu)** kaydedilir (`.editorconfig`); Türkçe karakterler için bu gerekli.

## Haber veritabanı (yayın düzeni)

Haberler yayın veritabanındaki (`haberturktv_news`) tablo düzeninden okunur. Yerelde aynı tablolar `ht_ticker` içinde durur; `haber_db_kurulum.sql` onları kurar (yalnızca yerel MySQL'de çalıştırılır).

| Bant | Tablo | Yayına giren kayıt | Sıra |
|---|---|---|---|
| Ana bant | `tbl_kayan_yazi` | `status = 1`, `onay = 1`, bitiş tarihi geçmemiş | `order` (bütün bant için tek) |
| Kategoriler | `tbl_kayan_yazi_group` | `kyg_status = 1` | ilk haberin sıra numarası |
| Son dakika (tek satır) | `tbl_sondakika_ticker` | `status = 1` | `order` |
| Birazdan | `tbl_sondakika_ticker_birazdan` | `status = 1` | `order` |
| Son dakika KJ | `tbl_son_dakika` | `rec_status = 1` (`yazi1` üst, `yazi2` alt, `yazi3` bumper 0/1/2) | `sira_no` |

- Kayıt silinmez; durum sütunu `-1` yapılır.
- Kulakçık ayracı kategori kodundan çıkarılır (`EKONOMI`, `DUNYA`, `SPOR`, `HAVA_YOL`, `HABER`/`GUNDEM`). 7 numaralı grup yayın veritabanında grup tablosunda yoktur; program onu GÜNDEM olarak tanır.
- Kategoriler bu programdan değiştirilmez.
- Programın kendi tabloları (panel düzenleri, ayarlar, ekonomi kalemleri) `HtTicker` bağlantısında kalır.

Yayın veritabanına geçiş: `App.config` içinde `connectionStrings` altına `HaberDb` adlı ikinci bir bağlantı eklenir. Bu bağlantı yoksa haberler de `HtTicker` bağlantısından okunur.

```xml
<add name="HaberDb"
     connectionString="Server=SUNUCU;Port=3306;Database=haberturktv_news;Uid=KULLANICI;Pwd=SIFRE;CharSet=utf8mb4;SslMode=None;"
     providerName="MySql.Data.MySqlClient" />
```

Finans verileri (tobleron fiyatları) `tbl_security` tablosundan okunur. Yönetim > Ekonomi'de bir kalemin "Fiyat kodu" alanına tablodaki `sec_code` yazılırsa (örnek `USDTRY Curncy`) değer, yön ve ondalık sayısı oradan gelir; alan boşsa değer elle girilir. Tablo yayında başka bir veritabanında durduğu için `FinansDb` adlı üçüncü bir bağlantı eklenir; yoksa tablo `HtTicker` bağlantısında aranır. Yerelde tablo `finans_db_kurulum.sql` ile kurulur.

```xml
<add name="FinansDb"
     connectionString="Server=SUNUCU;Port=3306;Database=haberturktv;Uid=KULLANICI;Pwd=SIFRE;CharSet=utf8mb4;SslMode=None;"
     providerName="MySql.Data.MySqlClient" />
```

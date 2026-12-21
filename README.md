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
Yas modu, reklam geçişi ve ayrı köşe logosu komutlarına dokunmaz.
**F1** hızlı kullanım kılavuzunu açar. **Alt+1** ile **Alt+7** sırasıyla Ana Bant, Son Dakika, Birazdan, Tobleron, Az Sonra, Sponsor ve Grafikler bölümüne gider. **Alt+8** Yönetim ekranını açar veya kapatır. **Esc** ile kumandaya dönülür.

Uygulama açılışta kayıtlı MySQL ayarlarıyla ve Viz hedefiyle otomatik bağlantı kurmayı dener. Ana katman boşsa V03 yüklenir. Farklı bir ana sahne yüklüyse otomatik bağlantı ona dokunmaz; **Bağlan** düğmesi onay sorar ve V03'ü onun yerine yükler.

Grafik ve logo düğmeleri doğrudan Viz'e komut gönderebilir. Sadece ayrı bir test ortamında kullanın.

### Yerel Newscast sitesi

1. Kurulu pakette ASP.NET Core Runtime 8 ile `derlenmis_uygulama/NewscastTest/NewscastTest.exe` çalıştırın. Kaynaktan başlatmak için .NET 8 veya üstü SDK ile `dotnet run --project NewscastTest` kullanın. Site, anakumandanın MySQL bağlantısını okur.
2. [Haber masasını açın](http://127.0.0.1:5080). Normal haberleri kategoriyle ekleyin. Kapalı ana bandı kumandadan VER ile başlatın. Son dakika ve Birazdan için Yayına ver ve AL kullanılabilir. Aynı katmandaki eski istek tek işlemde kapatılır.
3. Kayıt tamamlandıktan sonra site `127.0.0.1:5000` bağlantısına ASCII `NEWSCAST/1 REFRESH\n` gönderir. `QUEUED\n` yanıtı bildirimin sıraya alındığını gösterir. Görüntü Viz üzerinden doğrulanır. `NEWSCAST/1 PING\n` yalnızca `PONG\n` döner. Haber metni TCP üzerinden taşınmaz.
4. Anakumanda açılırken, bağlantı hazır olduğunda, bildirimde ve elle yenilemede güncel kayıtları okur. Periyodik haber sorgusu yoktur. Elle SQL değişiklikleri, geçerlilik tarihinin dolması veya kaçan bildirimler için **Tekrar bildir** kullanın. Bu işlem yeni kayıt eklemez. TCP ve site yalnızca aynı bilgisayara açıktır.

### Yayına hazırlarken

1. **ANA BANDI VER** geçerli haberleri okuyup başlatır. Kategori sırası korunur. Kategori içinde önce eklenme tarihi, sonra kayıt numarası azalan sıradadır. Kulakçıklı kategoride üçten az haber varsa o kategori atlanır. Yayında değişen liste otomatik yenilenir.
2. `ht_ticker` üzerinde `newscast_demo.sql` çalıştırın. **Newscast dinle** açılışta açıktır. Yalnızca `is_debug=1` durumları işlenir.
3. `status=1` kaydı otomatik verilir. Aynı içerik tekrar tetiklenmez. Değişen metin yenilenir. `status=0` olunca dinleyicinin verdiği içerik alınır. Dinleyici kapatılınca otomatik işlemler durur. F12 dinlemeyi kapatır ve grafikleri alır. Yeniden açıldığında aktif kayıtlar tekrar değerlendirilir.
4. `SonDakikaTicker` ve `BirazdanTicker` ana katmanı paylaşır. `KJSonDakika` ikinci katmanı kullanır. Her katmanda aynı anda bir türü aktif tutun. Çakışma veya okuma hatasında otomatik komut gönderilmez. Metinler `sd_value1` içinde düz yazı veya JSON dizisi olabilir. KJ alt satırı `sd_value2` alanındadır.

SD KJ üst satırı 40, alt satırı 62 karakterle sınırlıdır. Geçerlilik gönderim sırasında kontrol edilir.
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

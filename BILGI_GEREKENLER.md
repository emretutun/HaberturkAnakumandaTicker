# Bilgi gerekenler

## V03 için güncel prova listesi

Üç VIA arşivi çevrimdışı incelendi. Aşağıdaki maddeler kod değişikliklerinden sonra ayrı bir test çıkışında doğrulanmalı.
Sayfanın devamındaki eski deneme sonuçları önceki sürüme aittir.

- [ ] Ana katmanda başka sahne varken uygulamayı aç: otomatik bağlantı sahneyi değiştirmemeli. Bağlan düğmesi onay sorup V03'ü yüklemeli. Ana katman boşken V03 sormadan yüklenmeli.
- [ ] Ana bant, SD Tek ve Birazdan arasında geçiş yap. Yanlış sekmeden AL diğer grafiği kesmemeli. Ticker servisi kesildiğinde Viz bağlantısı açıksa AL çalışmalı.
- [ ] SD KJ geçişi sırasında F12'yi dene. KJ katmanının `O` durağını, diğer bantları ve modların korunmasını kontrol et.
- [ ] Sol üst yazıda `SOL_UST_TEXT$noname`, sosyal medyada `LOGO_SCENE$twitter$TWITTER` arşivde kapalı. VER artık metni tam yola yazıp yalnız bu iç grubu açıyor. Görüntüyü ve reklam dönüşünü kontrol et. Akıllı işaretlerin görünmeme nedeni hâlâ belirsiz.
- [ ] Az Sonra'da giriş sırasında AL'a bas. Çıkışın 1,20 saniyedeki duraktan sonra oynadığını doğrula.
- [ ] Sponsorun erken AL, süre sonu ve oynatma hatası sonrasında canlı pencereye dönüşünü kontrol et. Geri dönüş doğrulanamazsa paneldeki uyarıyı ve tekrar AL işlevini dene. Piyasa tabloları örnek veri içerebilir.
- [ ] VizTickerService 3.1 ile grup adlarının geri okunabildiğini ve `6301` yeniden bağlandığında Tobleron sırasını kontrol et. COM aktarımı yarıda kesilirse servis kısmi liste tutabilir. Yeniden bağlanıp tam listeyi gönder.

## Bekleyen grafikler

`HT_TICKER_2026_V03` sahnesinde olup uygulamaya henüz eklenmeyen grafikler. Her biri için aşağıdaki
sorular yanıtlanınca eklenecek. Sahne bilgisi 2026-12-18'de `haberturkticker.via` arşivinden okundu.

Durum: **bekliyor** = soru yanıtlanmadı, **hazır** = bilgi geldi, eklenebilir, **yapılmayacak** = kapsam dışı.

## 1. Ceza ticker — bekliyor

Sahnede: `CEZA_TICKER_VER` director'ı, `CEZA_TICKER > Root > Scroller` (kendi scroller'ı ve `template > text` alanı).
Verilirken ana bandı gizliyor (`REKLAM_CONTROLLER$TICKER_ALPHA`), çıkarken geri getiriyor.

- [ ] Yazıyı kim veriyor: operatör mü yazıyor, sabit bir metin mi dönüyor?
- [ ] Scroller'ın Element Source adı ne? (Artist'te Scroller eklentisinde "Element Source".)
      VizTickerService'ten besleniyorsa diğerleri gibi `LCL_` ile adlandırılmalı.
- [ ] Ekranda ne kadar kalıyor: metin bir kez geçince kendisi mi çıkıyor, elle mi alınıyor?

## 2. Bant reklam videosu (`REKLAM`) — bekliyor

Sahnede: `REKLAM` director'ı `REKLAM_VIDEO` klibini oynatıyor (10 sn), bitince `EmptyWorks` → `EmptyPlay` →
`branding_send` scripti `REKLAM_CONTROLLERS$tcpIP` adresinin `9001` portuna "Bant Reklam Out Cmd" gönderiyor.
V03'te `tcpIP` = `127.0.0.1`.

- [ ] Anakumandadan mı tetiklenecek, yoksa reklam otomasyonu mu veriyor? Otomasyon veriyorsa eklenmeyecek.
- [ ] Eklenecekse: klip dosyası nereden seçiliyor?
- [ ] `9001` portunu hangi program dinliyor? (Test makinesinde dinleyen yoksa komut boşa gider.)

## 3. Ramazan banner — bekliyor

Sahnede: `RAMAZAN_BANNER_ANIM` (10 sn bekleyip kendisi çıkıyor), `CalculateIftar` / `CalculateImsak` director'ları,
şehir saatleri `DataRoot > DATA_LIST` altında (81 şehir, `imsak` / `aksam` alanları), `ramazanStatus` alanı.

- [ ] Kullanılacak mı?
- [ ] Kullanılacaksa iftar / imsak saatlerini kim dolduruyor (elle, dosyadan, servisten)?

## 4. NATO geri sayım — bekliyor

Sahnede: `NATO_GERISAYIM_IN` / `NATO_GERISAYIM_OUT`, `NATO_CD` geri sayımı. Geçmiş bir etkinliğe ait görünüyor.

- [ ] Kullanılacak mı, yoksa sahnede kalmış eski bir grafik mi?

## 5. Canlı yukarı / aşağı (`CANLI_UP_DOWN`) — bekliyor

Sahnede: canlı / lokasyon grubunu 0,6 sn'de kaydırıyor ve sosyal medya yazısını gizliyor.

- [ ] Hangi durumda kullanılıyor? (Tahmin: son dakika KJ ekrandayken üst üste binmesin diye; doğrulanmadı.)
- [ ] Operatör mü basacak, yoksa başka bir grafik verilince kendiliğinden mi oynamalı?

## 6. Seçim modu (`SECIM_MOD`) — bekliyor

Sahnede: canlı / lokasyon, saat, akıllı işaretler, reklam grubu ve son dakika KJ'yi küçültüp C-ekran maskesini açıyor;
`GFX_SCENE_V02` sahnesindeki `SECIM_MOD` director'ını da oynatıyor.

- [ ] Seçim gecesi düzeni mi? Öyleyse yas modu gibi "mod" olarak eklenecek.
- [ ] `GFX_SCENE_V02` hangi katmanda ve ne zaman yükleniyor?

## Eski anakumandadan kalmış olabilir — şimdilik böyle kalacak

2026-12-18 testinde bu üçü verildi, engine komutları kabul etti (konsolda hata yok, cevap boş = tamam) ama
ekranda bir şey görünmedi. Sahnede eski anakumandadan kalmış, artık kullanılmayan grafikler olabilir.
Kartlar panelde tutuldu. Sol üst yazı ve sosyal medya için son değişiklik yukarıdaki prova listesinde.

| Grafik | Gönderilen komut | Sonuç |
|---|---|---|
| Sol üst yazı | `$SOL_UST_TEXT$UST_TEXT*GEOM*TEXT SET SON DURUM`, `SOL_UST_TEXT_IN START` | Komut kabul edildi, ekranda yok |
| Sosyal medya | `TWITTER_IN START` | Komut kabul edildi, ekranda yok |
| Akıllı işaretler | `AKILLI_ISARETLER$...*ACTIVE SET`, `AKILLI_ISARET_VER START` | Komut kabul edildi, ekranda yok |

- [ ] Bu üçü yeni yayında kullanılıyor mu, yoksa eski anakumandadan mı kalmış? (Tasarımcıya / rejiye sorulacak.)
- [ ] Kullanılıyorsa neden görünmediğine bakılacak. İlk bakılacak yerler: üst container'ın `ACTIVE` durumu
      (`twitter`, `AKILLI_ISARETLER`, `SOL_UST_TEXT`; `REKLAM_CONTROLLER_HIDE` ve `CANLI_UP_DOWN` bunları kapatabiliyor)
      ve grafiğin kadraj içinde olup olmadığı.
- [ ] Kullanılmayan bir grafik kaldırılırsa `SceneConfig.Graphics` kaydını, `GraphicsControl` içindeki eşleşmeyi ve Designer'daki ilgili alanı birlikte güncelle.

Aynı testte görülen ayrı bir konu: lokasyon director'ı sahnede olmayan bir scripti çağırıyor, engine konsoluna
`failed to process command ...$SetCornerLogoDelay*SCRIPT` düşüyor. Sahne tarafında eksik bir container; uygulamadan
kaynaklanmıyor, grafiği engellemiyor.

## Denendi, çalışıyor

2026-12-18'de yerel engine'de V03 ile denendi:

- [x] Grafikler sekmesi: canlı, lokasyon, dijital saat, seçim sayacı, 29 Ekim logo
- [x] Modlar: yas modu, reklam geçişi
- [x] TÜMÜNÜ AL (F12)
- [x] Hedef engine seçimi (üst paneldeki kutu)

Görünmeyen üçü (sol üst yazı, sosyal medya, akıllı işaretler) yukarıdaki bölümde.

## Az sonra — canlı ve logolu eklendi, video ve resim bekliyor

Sahneler 2026-12-18'de `httickerazsonra.via` arşivinden okundu. Klasör: `HABERTURK_2026/ANAKUMANDA/AZ_SONRA`.

| Sahne | Çerçevedeki görüntü |
|---|---|
| `AZ_SONRA_CLIP_v03` | Video dosyası (`clip_group > clip`, SoftClip `clipFile`) |
| `AZ_SONRA_IMAGE_v03` | Resim (`clip_group > image`) |
| `AZ_SONRA_LIVE_v03` | Canlı giriş (`clip_group > live`) |
| `AZ_SONRA_LOGOLU_v02` | Görüntü yok, logolu zemin |

Dördü de aynı şekilde kumanda ediliyor:

- Metinler: `ust_text`, `alt_text`, `temp_header` (başlık, varsayılan "AZ SONRA").
- VER: sahne director'ı `START` (1,2 sn'de durur). AL: `CONTINUE` (çıkış animasyonu).
- Ekrandayken metin değişimi: metinler yazılır, `ChangeControl START` değişeni animasyonla günceller.
- `SHOW_HIDE`: grafiği geçici gizler. `YAS_MOD`: yas görünümü.

Uygulamada: "Az Sonra" sekmesi, canlı görüntülü ve logolu sahneler. Ön katmana yüklenir
(2026-12-18 kararı: ticker ile birlikte ekranda durur, üst üste gelmez). TÜMÜNÜ AL az sonra'yı da alır.

2026-12-18'de yerel engine'de denendi: sorun görülmedi, canlı yayına bir şey gitmedi.

Yanıt bekleyenler:

- [ ] Video ve resim sahneleri: görüntü nereden seçilecek? (2026-12-18: şimdilik eklenmedi)
- [ ] **Uzmana sorulacak:** `AZ_SONRA_CLIP_v03` içindeki varsayılan video bir ağ paylaşımını gösteriyor
      (`//192.168.140.103/newscast/ht-birazdan-video-out/...`). Sahne yüklenince engine bu adrese kendisi erişmeye çalışır.
      Uygulama bu sahneyi yüklemiyor. Eklenecekse test sahnesinde bu yol yerel bir dosyayla değiştirilmeli
      (ticker'daki IP alanları gibi).

## Sponsor — eklendi, sorular bekliyor

Sahneler 2026-12-18'de `htsponsorsahne.via` arşivinden okundu (11 sahne). Klasör: `HABERTURK_2026/ANAKUMANDA/SPONSOR_SAHNELER`.
Kullanılıp kullanılmadıkları bilinmiyor; önce uygulamaya kondu, sonra revize edilecek.

| Tür | Sahneler | İçerik |
|---|---|---|
| Reklam filmi | İsonem, MediaMarkt, Sarıyer Kola, Siesta | Giriş jeneriği, video, çıkış jeneriği. Veri gerekmez. |
| Piyasa tablosu | Akyol, Anker (1 ve 2 sayfa), Bitay (4'lü ve 5'li), Goldman, Ziraat (4 sayfa) | Giriş jeneriği, başlık + veri satırları, çıkış jeneriği. |

Hepsi kendi kendine oynar: `giris_jenerik START` (reklam filmlerinde ayrıca `anim` ve `cikis_jenerik`) yeter, sahne sonuna kadar gider.
Scriptlerde IP ya da ağ yolu yok; videolar ve jenerikler `D:/MATERIALS_HT/...` altından
(Siesta: `D:/isoft/STORAGES/HT-VIZ-MCR/SIESTA/Siesta-001.avi`). Bu dosyalar test makinesinde yoksa görüntü boş çıkar.

Uygulamada: "Sponsor" sekmesi. Sahne arka katmana (canlı pencerenin yerine) yüklenir, ölçeği ticker'ın canlı pencere
durumuna getirilir, süre dolunca `BACK_LIVE_V2` geri yüklenir. AL erken keser, TÜMÜNÜ AL sponsoru da alır.

Denenecek (derlendi, engine'de henüz çalıştırılmadı):

- [ ] VER: sponsor canlı pencerenin yerinde oynuyor, ticker üstte kalıyor
- [ ] Bitince canlı pencere kendiliğinden geri geliyor (süreler sahnelerden hesaplandı, yaklaşık)
- [ ] AL ile erken kesme
- [ ] Jenerik ve video dosyaları bu makinede var mı

Yanıt bekleyenler (uzmana sorulacak):

- [ ] **Hangi katman / kanal?** Sahne scripti kendisine `RENDERER*GFX*1` diye sesleniyor; yayında büyük olasılıkla
      GFX kanalı 1'de, `GFX_SCENE_V02` üzerinden gösteriliyor. Uygulama şimdilik arka katmanı kullanıyor (tahmin).
- [ ] **Piyasa verisi nereden geliyor?** Satırlar shared memory'den okunuyor: `/economy/<kod>/` altında
      `orginalDisplayName`, `CF_LAST`, `PCTCHNG`, `price_change`, `decimalVal`, `change`.
      Ziraat'te kodlar dolu (1604, 1603, 3115, 2937, 4106–4120); diğerlerinde örnek kod var (2196, 15),
      Yedi piyasa tablosunda yüklenen arka sahnenin satırları `/ht_ticker_demo/bist/<kod>` altına bağlanır.
      VER sırasında isimler okunarak doğrulanır. Viz'de her sayfanın fiyat, yüzde, fark ve yönlerini önizlemeyle karşılaştırın.
      Akyol, tek sayfalık Anker ve Goldman 5, iki sayfalık Anker ve Bitay 5’li 10, Bitay 4’lü 8, Ziraat 19 satır alır.
- [ ] Başlıklar (`baslik_yazi`, varsayılan "PİYASALARDA BUGÜN") panelden değiştirilecek mi?
- [ ] Hangi sponsorlar hâlâ kullanılıyor?

## Kulakçık kısa haberde erken kapanıyor — karar bekliyor

- **Belirti:** Bir kategorinin haberi çok kısaysa kulakçığı açılır açılmaz kapanıyor. Örnek: kısa bir spor
  haberinin hemen ardından gündem geliyorsa spor kulakçığı kaybolup gündem açılıyor, spor haberi hâlâ ekranda.
- **Neden (sahne):** Her kategori ayracı (`LCL_SPOR_IN` vb.) banda sağdan **girdiği anda** kendi director'ını
  oynatıyor; bu director `KULAKCIKLAR$<kategori>` için START, diğer dördü için CONTINUE REVERSE gönderiyor.
  Kulakçık haberin ekrandaki yerine göre değil, ayracın girişine göre değişiyor. Kulakçık animasyonu 0,6 sn.
- **Uygulamada:** Kategori başına en az 3 haber kuralı 2026-12-23'te kaldırıldı; sınır yok, operatör kısa girmemeye dikkat edecek.
- [ ] **Uzmana sorulacak:** Ayraç kulakçığı girişte değil, bandın sol tarafına (kulakçığın durduğu yere)
      ulaştığında tetikleyebilir mi? Böyle olursa haber uzunluğu fark etmez.
- [ ] Sahne değişmezse uygulama tarafındaki seçenekler: kısa kategorinin haberlerini yeterli genişliğe kadar
      otomatik tekrarlamak (öneri) ya da kısa kategoride bant hızını düşürmek (riskli, engine'de denenmeli).

## Newscast az sonra — logolu ve canlı eklendi, video bekliyor

- 2026-12-23: Newscast dinleyicisi `AzSonraLogolu` ve `AzSonraCanli` kayıtlarını ön katmanda veriyor, metin değişince güncelliyor, `status=0` olunca alıyor. Engine'de denenecek.
- [ ] **Uzmana sorulacak:** Gerçek Newscast'te az sonra kayıtları `tbl_son_dakika_state` içinde hangi `sd_type` adlarıyla ve hangi alanlarla geliyor? Şimdiki adlar prova için uyduruldu.
- [ ] Az sonra video (`AZ_SONRA_CLIP_v03`): video dosyasının nereden geleceği belli olunca eklenecek. `AzSonraVideo` kaydı şimdilik hata verir.

## Sıradaki sahneler

- [x] Az sonra klasörü (4 sahne): canlı ve logolu eklendi, denendi
- [x] Sponsor klasörü (11 sahne): eklendi, denenecek
- [x] Yayın akışı: sahnesi yok, yapılacak bir şey kalmadı

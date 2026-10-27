# Online yol haritası

Kaynak: `reports/Borsacı Paniği online Steam fikirleri.md` (sıralama tablosu, "Yeni modlar en ucuzdan en pahalıya").
Dal: `online`. Her adım ayrı test edilir; bir adım geçmeden sonrakine başlanmaz.

Teknik karar: Netcode for GameObjects **2.13.3** (3.x Unity 6000.7 istiyor) + Unity Transport. Sahnede ağ nesnesi yok:
simülasyon kurucuda (host) döner, istemcilere saniyede 10–20 kez "durum aynası" gider, istemciler eylem isteği yollar.
Önce doğrudan IP ile (test kolay), Steam lobileri ve Facepunch Transport 8. adımda aynı katmanın altına girer.

## A. Online çekirdek (raporda 1. sıra)

| Adım | İş | Test |
|---|---|---|
| 1 ✅ | Paketler, bağlantı katmanı (`Scripts/Ag/Ag.cs`), ana menüde Online mod → geçici lobi: ofis kur / IP ile katıl / ofistekiler / ayrıl | İki pencere bağlanır, listeler eşleşir, ayrılınca düşer. Otomatik: `-agTest kurucu` + `-agTest katil` |
| 2 ✅ | Birlikte vardiya: kurucu bölüm seçip başlatır, herkes aynı sahne ve bölümde açılır; diğer oyuncuların avatarı görünür (konum + bakış). Online'da `Time.timeScale` yok, Esc yalnız yerel menü | Herkes aynı ofiste birbirini yürürken görür |
| 3 ✅ | Durum aynası: fiyat, hız, alarm, sayaçlar, elektrik, müfettiş, bilgisayarlar, raflar kurucudan gelir; altyazı/ses/bildirim olayları herkese yayılır. İstemcide simülasyon kapalı | İki ekranda aynı fiyat ve aynı olaylar |
| 4 ✅ | Eylemler: yumruk, telefon, geri alım, tekme, şartel, modem, oturma istemciden istenir, kurucu uygular | İstemcinin sahte haberi kurucunun fiyatını düşürür |
| 5 ✅ | Eşyalar: dosya, damacana, anahtar, kupa kurucuda fizik; al / bırak / fırlat istek, elde tutulan oyuncuya bağlı; öğütme ve damacana kurucuda | İstemci dosyayı öğütür, damacana sunucuyu ıslatır |
| 6 ✅ | Müfettiş çok oyunculu: en yakın görünen oyuncuyu görür / takip eder, oturma her oyuncuya ayrı, karanlık kuralı herkes için | Kaçak eşyalı istemci yakalanır |
| 7 ✅ | Oyuncu sayısıyla ölçek (`botYukselis` 0,22 + 0,2·(N−1), dosya, damacana, ödül, müfettiş sıklığı) + oyun sonu gazetesi herkese, kayıt kurucuda | 3 kişide 1. bölüm baştan sona oynanır. **Dikey kesit testi: iki damacana üst üste → "dur!" diye bağırılıyor mu?** |
| 8 ✅ | Steam: Facepunch.Steamworks + Facepunch Transport + Steam lobileri, arkadaş daveti (deneme App ID 480) | İki farklı evden Steam davetiyle bağlanılır |
| 9 | Roller: Borsacı (sayacı yalnız o görür, damacana taşıyamaz) / Sahacı (renk lambası + teleks sesi, terminale dokunamaz) / Gözcü; her vardiya dönen rol çarkı | 3 kişilik oyunda bilgi asimetrisi çalışır |

### Steam ile elle deneme (8. adım; iki ayrı Steam hesabı gerekir)

Aynı Steam hesabıyla açılan iki kopya birbirine bağlanamaz; otomatik test yalnız kurucu tarafını (Steam açılır, lobi
kurulur, ofis Steam'den açılır) doğrular. Asıl bağlantı iki bilgisayarda, iki hesapla denenir:

1. İki taraf da Steam'de giriş yapmış ve birbirinin arkadaşı olmalı.
2. İkisi de oyunu açıp **Online mod**'a girer (Steam yalnız bu ekranda açılır; arkadaşlar seni "Spacewar oynuyor" görür).
3. Kurucu **Steam ile ofis kur** → sağdaki listede arkadaşının yanındaki **DAVET**.
4. Arkadaşın lobi ekranında sağda **GELEN DAVETLER** altında kurucu görünür → **KATIL** (ya da "Ofisi açık arkadaşlar"dan
   davetsiz katılır). Oyun kurucuya Steam Datagram Relay üzerinden bağlanır.
5. Kurucu vardiyayı başlatır.

Steam arayüzü (Shift+Tab, Steam'in davet penceresi) yalnız Steam'in başlattığı oyunlara bağlanır: exe doğrudan açılınca
çalışmaz (`SteamUtils.IsOverlayEnabled` false). Bu yüzden davetler oyunun kendi listesinden. Oyun kapalıyken Steam
sohbetindeki davete tıklamak 480 numarası yüzünden Spacewar'ı açar: önce oyunu açıp Online moda girin. Kendi App ID'miz
ve Steam'den başlatma gelince Shift+Tab da çalışır.

Not: Deneme App ID'si 480 (Spacewar). Steamworks hesabı açılıp kendi App ID'miz alınınca `AgSteam.UYGULAMA` değişir.

## B. Lobi ve dost oyunu (raporda 2. sıra)

10. Asıl tasarımlı lobi ekranı, herkese açık / özel lobi, oyuncu atma (kick)
11. Ping çarkı: DUR / ŞİMDİ / MÜFETTİŞ / BURAYA
12. Sandalye kapmaca (boş masa = oyuncu sayısı − 1)
13. Çift imzalı geri alım (iki terminale aynı anda)

## C. Ses (raporda 3. sıra)

14. Yakınlık sesi (önce Discord yeter; sonra Steam Voice ya da Dissonance)
15. "Müfettiş konuşmayı duyar": yalnız ses yüksekliği, tanıma yok, ses diske yazılmaz

## D. Tekrar oynanırlık (raporda 4. sıra)

16. Kriz Masası (sonsuz şirket zinciri), Özel Vardiya (lobide `Ayarlar`)
17. Sosyal sonuç ekranı ("Kırmızıya en çok iten: …"), oyuncu adlı manşet, PNG kaydet

## E. Sonrası (raporda 5–9. sıra)

18. Köstebek Vardiyası + içeriden bilgi kartları · 19. Küçük Yatırımcı Forumu (Twitch) · 20. Boğa vs Ayı ·
21. Yeni mekanlar (sanat bütçesi) · 22. Müfettiş Sensin (1v3)

## Koddan bağımsız, paralel yürüyecek işler

- macOS `say` replikleri → kayıtlı seslendirme (Apple lisansı ticari kullanıma kapalı; Steam'den önce şart)
- İngilizce yerelleştirme (`unity:localization`), sonra PT-BR, ZH-CN, RU
- Kasım 2026 şirket + Steamworks, Aralık 2026 Coming Soon sayfası ve haftalık "added X to the office" klipleri
- Şubat 2027 Steam Playtest, 25 Nisan 2027'ye kadar Haziran Next Fest kaydı

# Steam 2026 co-op / parti / "friendslop" hitleri ve küçük stüdyo sürümleri — Borsacı Paniği'ni online co-op'a taşımak için pazar kanıtı

> Veri anı: **26 Ekim 2026** (yaklaşık 14:30 UTC). Steam verileri Steam'in kendi uçlarından alındı: mağaza sayfası (İngilizce inceleme özeti), `appreviewhistogram` (tüm diller, haftalık inceleme sayıları), `GetNumberOfCurrentPlayers` (anlık oyuncu) ve SteamCharts (aylık ortalama/zirve). Satış ve gelir sayıları **Gamalytic tahminidir** (aralık verilmiş). Bu tahminler resmî değildir. SteamDB bu IP'yi engelledi ("You have been banned on SteamDB"), Raijin de Cloudflare ile engelledi; SteamDB rakamları yalnız basın alıntıları üzerinden var. Steam'in `appreviews` JSON ucu bu ağdan ana sayfaya 302 yönlendirmesi verdi. Bu yüzden inceleme metinleri `steamcommunity.com/app/ID/{positive|negative}reviews/?browsefilter=toprated` sayfalarından alındı ("en faydalı" sıralaması). Apify kullanılmadı ($0 harcandı).
> "(arama özeti)" etiketli bulgular, sayfası açılmadan yalnızca arama sonucu özetinden geldi. Bunlar daha düşük güvenilirlikte.
> Not: `GetNumberOfCurrentPlayers` bazı oyunlarda 0 döndürdü (Gamble With Your Friends, Super Battle Golf, Shift At Midnight vb.). Bu muhtemelen API hatası, gerçek sayı değil. O oyunlar için SteamCharts'ın 24 saatlik zirvesi kullanıldı.

## 1) BOMBANANA! (Steam 4656000; Lefto Studio / TARK)

### Takeaway
BOMBANANA! bir **Türk** yapımı: Lefto Studio İstanbul'da, TARK da İstanbul'da 2025'te kurulmuş, VC destekli bir yayıncı. 2 Eylül 2026'da $7.99'a (lansmanda %38 indirimle $4.95) çıktı. Tam 3 kişilik asimetrik iletişim co-op'u olarak Haziran 2026 Next Fest'in **en çok oynanan demosu** oldu (6M+ demo oyuncusu, 1M+ istek listesi). Firma 3 günde 500 bin, 10 günde 1M satış açıkladı ve satışların %99'u Türkiye dışından geldi. İncelemeler %96 olumlu. Ancak inceleme sayısı (~4,1 bin) satış iddiasına göre alışılmadık derecede düşük, zirve eşzamanlı oyuncu da ~17–23 bin civarında. Yani satış güçlü ama "oynanma" ölçeği How to Fish / MECCHA CHAMELEON'un çok altında.

### Cited Findings
**Temel künye**
- Çıkış 2 Eylül 2026, liste fiyatı $7.99. Türler Casual/Indie. Kategoriler Multi-player, Co-op, **Online Co-op** (yerel co-op yok). Tam kontrolcü desteği var. 15 dil destekleniyor, **Türkçe dahil**. Kısa açıklama: "Work together as a 3-player co-op team of blind, deaf, and mute monkeys. Each player has only part of the needed information." — [Steam mağaza / appdetails](https://store.steampowered.com/app/4656000/)
- Lansman indirimi %38'di: $7.99 → $4.95, 9 Eylül'e kadar — [Notebookcheck, 7 Eyl 2026](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)
- Mağaza metnine göre içerik: "3-Player Co-op - No more, no less. Exactly three monkeys required". Üç mod var: Campaign (30 el yapımı seviye), Endless (prosedürel, dalga tabanlı) ve Custom (bomba zorluğu, süre, modül tipleri, çevresel tehlikeler, hata hakkı ayarlanabilir). Diğer özellikler: emote çarkı, "Slapping", minibüs ve uçak gibi mekânlar, elektrik kesintisi / engel / gürültü gibi çevresel tehlikeler, role göre değişen sesli sohbet. Mağaza metni kendini "anti-friendslop, or perhaps an argument simulator" diye tanımlıyor — [Steam mağaza](https://store.steampowered.com/app/4656000/)
- Rol mekaniği mağaza metninde şöyle anlatılıyor:
  - Kör maymun bombayı göremiyor ama dokunabiliyor; renkleri ve ekranları okuyamıyor.
  - Dilsiz maymun bomba imha el kitabını okuyabilen tek kişi ama anlatamıyor.
  - Sağır maymun bombayı ve arkadaşlarının el kol hareketlerini görüyor ama duyamıyor.
  - "We don't impose any methods: wave, shout, throw bananas."
  - Kaynak: [Steam mağaza](https://store.steampowered.com/app/4656000/)
- 80.lv oyunu *Keep Talking and Nobody Explodes*'a "chaotic twist" eklenmiş hâli olarak tarif ediyor. Tam sürüm demoya göre yeni ortamlar, tehlikeler, bulmacalar ve modifikatörler ekledi — [80.lv, 4 Eyl 2026](https://80.lv/articles/chaotic-monkey-puzzle-co-op-bombanana-launches-on-steam-to-positive-reviews)

**Ekip, uyruk, yayıncı**
- Lefto Studio İstanbul merkezli bir indie ekip ve başında Ufuk Girit var. Girit daha önce **Liar's Bar** ve **We Are So Cooked** üzerinde çalışmış. TARK yerel bir Türk PC/konsol yatırımcı-yayıncısı. Ek yayın desteği Claire Barilla ve Steve Stopps'tan geliyor (Ranch Sim, Still Wakes the Deep) — [Game Developer basın bülteni, 11 Ağu 2026](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-)
- Ufuk Girit 25 yaşında. Ekibi kendisi "küçük ve bağımsız" diye tanımlıyor: "Küçük ve bağımsız bir ekip olarak bugün ulaştığımız noktadan çok mutluyuz." Kişi sayısı açıklanmamış — [CHIP Online, 9 Eyl 2026](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)
- TARK'ı 2025'te İlker Ergen ve İbrahim Yıldırım kurdu. 2025'te Ludus Ventures liderliğinde, APY Ventures ve Maxis Ventures katılımıyla 2,5 milyon dolar yatırım aldı; "Türkiye'nin ilk VC destekli PC ve konsol oyun yayıncısı" olarak anılıyor. Stüdyolardan hisse almıyor; finansman, prodüksiyon, pazarlama ve platform ilişkilerinde destek veriyor. BOMBANANA! TARK'ın ilk oyunu. Sıradaki proje İzmir merkezli Team Machiavelli'nin *Monster Cuisine*'i — [CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)
- TARK'ın boru hattında 10 oyun var, yaklaşık yarısı Türkiye dışındaki stüdyolardan. İbrahim Yıldırım: "We want the studio and its future to remain in the hands of its founders." — [Mobidictum, 22 Eyl 2026](https://mobidictum.com/?p=409375)
- Motor: hiçbir kaynakta belirtilmemiş (bkz. Gaps).

**İstek listesi, demo, Next Fest**
- Haziran 2026 Steam Next Fest'in **en çok oynanan demosu** (#1). İlk 10'un geri kalanı: IRON NEST, Echoes of Aincrad, Mistfall Hunter, over the hill, EMPULSE, Dust Front RTS, The Mound, XenoFeels, Embers of the Uncrowned — [80.lv, 25 Haz 2026](https://80.lv/articles/the-top-10-most-played-steam-next-fest-demos-display-a-ton-of-variety)
- 1M istek listesi bülten tarihinden (11 Ağu) yaklaşık 2 hafta önce aşıldı, yani Temmuz sonu. Bülten "more than 6 million unique players" diyor. Girit'in sözleri: "winning first place at Next Fest was a huge surprise for me." — [Game Developer bülteni](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-)
- Demo Haziran–Ağustos 2026 arasında Steam'in en çok oynanan **2. demosuydu**. Ekip 50.000 kişilik Discord topluluğu ve 1.000 testçiden söz ediyor. Çıkıştan bir gün önce, 1 Eylül'de "1 Day To Go!" duyurusu yapıldı — [jeu.video, 2 Eyl 2026](https://jeu.video/es/article/bombanana-lanzamiento-inminente-1-millon-listas-deseos)
- Demo geri bildiriminin geliştirmeyi şekillendirdiği söyleniyor. Girit: "The reception during the demo far exceeded our initial expectations" (Çince kaynaktan çeviri) — [Gcores, 23 Eyl 2026 (kullanıcı gönderimi)](https://www.gcores.com/articles/220100)

**Satış / gelir**
- Firma açıklamaları: 3 günde 500 bin, satışların %99'u Türkiye dışından — [CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html). 10 günde 1 milyon — [Mobidictum](https://mobidictum.com/?p=409375); [Gcores](https://www.gcores.com/articles/220100)
- Gamalytic tahmini, 26 Eki 2026:
  - Satış ve gelir: **1,4M kopya** (aralık 793K–2,1M), **$6,5M brüt** ($3,6M–$9,4M).
  - Oyuncu ve etkileşim: ortalama oyun süresi 2,9 saat, günlük ortalama eşzamanlı oyuncu 3,1K, takipçi 36,8K.
  - Son 7 günde 167,9K kopya. Bu sayı yüksek; mobil/konsol duyurusu veya güncellemeyle ilgili olabilir, nedeni doğrulanmadı.
  - Oyuncu örtüşmesi: PEAK %61, R.E.P.O. %57, Machine Party %12, Gamble With Your Friends %11, How to Fish %9.
  - Kaynak: [Gamalytic](https://gamalytic.com/game/4656000)

**İncelemeler**
- Tüm dillerde toplam ~**4.080 inceleme**, %96,4 olumlu (3.933/147). İnceleme sayısı haftalara göre şöyle dağılıyor:

  | Hafta | İnceleme |
  |---|---|
  | 2 Eyl | 1.493 |
  | 9 Eyl | 807 |
  | 16 Eyl | 421 |
  | 23 Eyl | 290 |
  | 30 Eyl | 211 |
  | 7 Eki | 331 |
  | 14 Eki | 311 |

  Kaynak: [Steam review histogram](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0)
- İngilizce: "96% of the 1,301 user reviews in your language are positive" → İngilizce dışı inceleme payı yaklaşık 2/3 — [Steam mağaza](https://store.steampowered.com/app/4656000/)
- Notebookcheck 7 Eylül'de 1.300+ inceleme, %96 olumlu bildirdi. Oyuncuların 30 seviyelik kampanyayı 4–5 saatte bitirip daha fazla içerik istediğini, oyunun yabancılarla bile iyi işlediğini yazdı — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)
- **Çelişki:** 1M+ satış iddiasına karşılık yaklaşık 4,1K inceleme var. Bu, satış/inceleme oranını yaklaşık 250–340:1 yapıyor; sektörde sık kullanılan 30–60:1 oranının çok üstünde. Gamalytic'in 1,4M tahmini firma rakamıyla uyumlu, ama inceleme yoğunluğu düşük — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0); [Gamalytic](https://gamalytic.com/game/4656000)

**Eşzamanlı oyuncu (CCU)**
- SteamDB'ye göre çıkıştan yaklaşık 2 gün sonra 17.000'i aştı — [80.lv](https://80.lv/articles/chaotic-monkey-puzzle-co-op-bombanana-launches-on-steam-to-positive-reviews)
- Raijin, 4 Eki 2026 anlık görüntüsü: tüm zamanların zirvesi **22.811**, o anda yaklaşık 2.758 oyuncu (arama özeti; sayfa Cloudflare engelliydi) — [Raijin](https://raijin.gg/app/4656000/BOMBANANA)
- Anlık oyuncu 26 Eki 2026'da **2.371** — [Steam GetNumberOfCurrentPlayers](https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid=4656000). SteamCharts bu oyunu henüz listelemiyor.
- Roblox'ta "[UPD] BOMBANANA!" adlı bir sürüm/uyarlama var; 27 Eyl 2026'da 7K zirve gördü. Resmî olup olmadığı doğrulanmadı (arama özeti) — [RoWatcher](https://rowatcher.com/games/10753487407/upd-bombanana)
- Mobil sürüm Ekim 2026'ya planlanmıştı. Konsol sürümleri geliştiriliyor, tarih yok — [Mobidictum](https://mobidictum.com/?p=409375); [CHIP](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)

**En faydalı olumlu incelemeler (İngilizce, toprated)** — [Steam topluluk, olumlu](https://steamcommunity.com/app/4656000/positivereviews/?browsefilter=toprated&filterLanguage=english)
- (263 faydalı, 2,1 saat) "Well I have no friends to play this game with, so i went to play in the lobby browser, got a perfect team of 3 mokneys, and somehow we communicated perfectly to clear 9 levels back to back in one sitting, perfect game to cure social anxiety"
- (99 faydalı) "Now THIS is how you release a game. Plenty of levels on release. Endless mode on release. Custom mode on release. A Public lobby browser on release."
- (117 faydalı, 9,3 saat) "Good for 4 hours or so. After that WE NEED STEAM WORKSHOP PLEASE or more module."
- (247 faydalı / 316 komik) "Deaf dumbass starts telling me the numbers… in Spanish. I don't speak Spanish… Then we exploded."
- (64 faydalı) "My friends and I did all 30 levels in 5 hours… i will have to be VERY drunk to replay this. 10/10"

**En faydalı olumsuz incelemeler** — [Steam topluluk, olumsuz](https://steamcommunity.com/app/4656000/negativereviews/?browsefilter=toprated&filterLanguage=english)
- (12 faydalı, iade edilmiş) Erişilebilirlik sorunu: "The game seriously lacks accessibility for deaf gamers… the Symbol Module requires players to hear specific sounds"
- (5 faydalı, 3,8 saat) "The game is fun in about 6/30 levels. Only when a new module is introduced… Otherwise its just too easy… All 30 levels are basically the same."
- (7 faydalı) "if your team is good enough and everyones doing textbook what they're supposed to do extremely efficiently, then its not funny anymore"
- (6 faydalı) "If you haven't done a particular puzzle yet, it's pretty much impossible to communicate what you need… sitting there for 4 minutes unable to continue."
- Olumsuz incelemeler sayıca çok az (toplam 147) ve düşük oy almış — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0)

### Inferences
- BOMBANANA'nın başarısı büyük ölçüde **demo + Next Fest #1 + 1M istek listesi** zincirinden geliyor. Lansmandan önce oyunun "kancası" (her oyuncunun bilginin yalnız bir parçasına sahip olması) demo ile milyonlarca kişiye denetildi. Türk küçük ekibi için en doğrudan emsal bu.
- Asimetrik bilgi + iletişim kaosu, düşük üretim maliyetiyle çok yüksek "klip / yayın değeri" üretiyor. Borsacı Paniği'nin "sarı bölge" (çok hızlı = baskın, çok yavaş = mesai biter) gerilimi de rol bölüşümüyle aynı mantığa oturtulabilir. Örnek: biri grafiği görür, biri sabotaj yapar, biri müfettişi izler.
- Eleştiriler yol gösteriyor. Ekip "verimli" oynadığında komedi ölüyor, 30 seviye 4–5 saatte bitiyor, workshop/modül isteniyor ve sese dayalı modüller sağırları dışlıyor. Kalıcılık için prosedürel / özel mod ve erişilebilirlik baştan düşünülmeli.
- "Tam 3 oyuncu" kısıtı (ne eksik ne fazla) oyuncu bulmayı zorlaştırabilirdi. Herkese açık lobi tarayıcısı bu sorunu dengelemiş görünüyor; olumlu incelemelerde açıkça övülüyor.

### Gaps
- Motor (Unity mi?) ve ekip kişi sayısı hiçbir kaynakta yok.
- Demonun ilk yayın tarihi ve demonun hangi Next Fest'ten önce çıktığı tam belirlenemedi.
- Satış ile inceleme oranı arasındaki büyük farkın nedeni doğrulanamadı (Çin/Asya ağırlığı mı, paket mi, başka bir şey mi?). Gamalytic ilk 3 ülkeyi bayraksız gösterdi.
- Kesin zirve CCU için SteamDB'ye erişilemedi; 22.811 yalnız arama özeti.
- Mobil sürümün Ekim'de çıkıp çıkmadığı doğrulanmadı.

## 2) How to Fish (Steam 4001890; Dazed Games)

### Takeaway
İsveçli küçük stüdyo Dazed Games'in $7.99'luk (lansmanda $4.95) 1–4 kişilik fizik tabanlı "balık + silah + boss + kumar" co-op'u 20 Ağustos 2026'da çıktı. 25–26 Ağustos'ta **~374 bin eşzamanlı oyuncuya** ulaşarak 2026'nın en büyük friendslop zirvelerinden biri oldu. 10M "oyuncu" (12 Eki) açıklandı; Gamalytic tahmini 8,8M kopya / $41,9M brüt. Ancak oyuncu sayısı çabuk eridi: Ağustos ortalaması 148,6 bin, Eylül 32,4 bin, son 30 gün ~19,9 bin, bugün ~12,8 bin.

### Cited Findings
**Künye ve döngü**
- Çıkış 20 Ağu 2026, fiyat $7.99, geliştirici ve yayıncı Dazed Games. Tam sürüm (Early Access değil). Kategoriler: Single-player, Online Co-op. 16 dilde tam ses desteği var, Türkçe dahil. Kısa açıklama: "A 1-4 player physics based fishing simulator. While drinking and boating you suddenly crash into a small island." — [Steam mağaza](https://store.steampowered.com/app/4001890/)
- Mağaza metnindeki döngü: "Fish fish, kill fish, sell fish / Start off with no gear or weapons… / Complete quests and fight bosses to progress to new islands / Try to collect the rare variant… / Hit trick shots for more money / Gamble for even more money" — [Steam mağaza](https://store.steampowered.com/app/4001890/)
- Automaton'a göre silahlar tabanca, pompalı, makineli ve keskin nişancı tüfeği; yakın dövüşte bıçak var. Havadaki trick shot'lar bonus para veriyor. Dost ateşi kaosun ana kaynağı. Martılar balığı ya da oyuncuyu kaçırıyor; boss sırasında kumarhaneye kaçılabiliyor. Lansman günü zirvesi 20 bini aşmış. Japonya fiyatı ¥545 (%38 indirimli) — [Automaton, 21 Ağu 2026](https://automaton-media.com/articles/newsjp/20260821-461559/)
- Stüdyo İsveçli; kurucular Melvin Olsson ve Carl-Vilhelm Johansson. Önceki oyunları en fazla 8 kişilik parti oyunu *Out of Hand: Deluxe*. Ekip büyüklüğü verilmemiş — [Automaton](https://automaton-media.com/articles/newsjp/20260821-461559/); [Player.One, 28 Ağu 2026](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- Lansman fiyatı 27 Ağustos'a kadar $4.95'ti. 1.0.4 yamasıyla lobi **8 kişiye** çıkarıldı, sonra davetle girilen özel oturumlar eklendi. Yamalar ayrıca stabilite düzeltmeleri ve zorluk ayarları getirdi — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910). Mağaza açıklaması 26 Ekim'de hâlâ "1-4 player" diyor — [Steam mağaza](https://store.steampowered.com/app/4001890/)

**Neden patladı (basın yorumları)**
- Player.One'a göre: "Fishing gives new players an instantly understandable objective."; "Low pricing doesn't only make a game more affordable. It removes friction from multiplayer word of mouth."; "Buy a cheap game. Invite some friends. See what happens." — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- Hangi yayıncı veya TikTok hesabının yaydığı hiçbir kaynakta adıyla geçmiyor; makale yalnızca "work particularly well in streams, clips and group chats" diyor — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)

**CCU, birden fazla kaynak ve çelişki**
- 23 Ağustos'ta 268.101 (arama özeti; görevdeki "260k+" bu ara değer) — [eGamers](https://egamers.io/under-5-and-rated-9-10-steams-newest-breakout-just-hit-268101-concurrent-players/). 24 Ağustos'ta 341.691; 25 Ağustos'ta 370.901 zirve — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- SteamDB'ye göre tüm zamanların zirvesi **373.971** (26 Ağu). 11 Eylül'de anlık ~27.000, 24 saatlik zirve ~59.500 — [DLCompare, 11 Eyl 2026](https://www.dlcompare.com/gaming-news/how-to-fish-player-count-drops-but-isn-t-that-normal)
- SteamCharts tüm zamanların zirvesini **373.887** veriyor. Aylık seyir:

  | Dönem | Ortalama | Zirve |
  |---|---|---|
  | Ağustos 2026 | 148.647 | 373.887 |
  | Eylül 2026 | 32.419 (−%78,2) | 159.604 |
  | Son 30 gün | 19.932 | – |

  26 Ekim'de 24 saatlik zirve 16.947 — [SteamCharts](https://steamcharts.com/app/4001890). Aynı gün anlık oyuncu **12.841** — [Steam API](https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid=4001890)

**Satış / oyuncu**
- "1 milyon kopya 2 günde" başlıkları var (arama özeti) — [Inven Global](https://www.invenglobal.com/articles/25105/how-to-fish-sells-1-million-copies-on-steam-in-two-days). Player.One ise geliştiricinin açıklamasının "players" dediğini, "copies" demediğini vurguluyor — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- 12 Ekim 2026: "Thank you to all 10 million players…". Önümüzdeki aylarda "larger content updates, console ports, and bug fixes" planlanıyor, tarih verilmemiş — [Inven Global, 12 Eki 2026](https://www.invenglobal.com/articles/27082/how-to-fish-reaches-10-million-players-two-months-after-launch)
- Gamalytic tahmini: **8,8M kopya** (5,2M–12,4M), **$41,9M brüt**. Ortalama oyun süresi 6,1 saat, günlük ortalama CCU 11,7K, son 7 günde 79,7K kopya — [Gamalytic](https://gamalytic.com/game/4001890)

**İncelemeler**
- Tüm dillerde 76.256 inceleme, %94,7 olumlu. Haftalık seyir:

  | Hafta | İnceleme |
  |---|---|
  | 20 Ağu | 23.210 |
  | 27 Ağu | 20.294 |
  | 3 Eyl | 8.828 |
  | 10 Eyl | 5.502 |
  | 17 Eyl | 3.483 |
  | 24 Eyl | 3.346 |
  | 1 Eki | 5.204 (sıçrama, muhtemelen güncelleme) |
  | 8 Eki | 3.487 |
  | 15 Eki | 1.958 |

  Kaynak: [Steam histogram](https://store.steampowered.com/appreviewhistogram/4001890?l=english&review_score_preference=0)
- İngilizce: 29.174 inceleme, %95 ("Overwhelmingly Positive"). Son 30 günde %94 / 14.007 — [Steam mağaza](https://store.steampowered.com/app/4001890/)

**En faydalı olumlu incelemeler** — [Steam topluluk, olumlu](https://steamcommunity.com/app/4001890/positivereviews/?browsefilter=toprated&filterLanguage=english)
- (1.748 faydalı) "A game designed by someone who's heard of a seahorse but has never seen one and did his best."
- (763 faydalı, 22,5 saat) "goofy ass game, but fun as hell with/without friends. runs on basically anything aswell"
- (655 faydalı) "Fishing, gambling and guns. Everything a man could ever want"
- (719 faydalı) "We caught 3 fish, committed 17 crimes, shot things that probably didn't need shooting and nobody knows where the boat is."
- (612 faydalı) "my girlfriend hit the nastiest trickshot of her life and i lost it all betting on red"

**En faydalı olumsuz incelemeler** — [Steam topluluk, olumsuz](https://steamcommunity.com/app/4001890/negativereviews/?browsefilter=toprated&filterLanguage=english)
- (947 faydalı) Ağ güvenliği: "someone joined our game screaming… and started exploding. Then the game ended and we were kicked… Clearly something is not secure on the backend". Lansmanda özel lobi yoktu; sonradan eklendi.
- (78 faydalı) "it was fun until my stuff would get deleted everytime id load the game back up." Kayıt kaybı.
- (17 faydalı) Çökmeler ve multiplayer hataları.
- (8 faydalı) "This game is extremely short and is possible to complete within an hour… should be published for free on Roblox."
- (7 faydalı) "feels like a Roblox game… The bosses straight up suck to fight… It's just grind"

### Inferences
- Kanca "anında anlaşılan sıradan bir eylem (balık tutmak) + absürt tırmanma (silah, kumar, boss)". Borsacı Paniği'nin "hisseyi sıfıra indir ama çok hızlı değil" fikri de tek cümlede anlaşılıyor. Absürt araçlar (dosya imha, klavye yumruklama, sunucuya su bidonu) aynı "klipe uygun kaos" rolünü oynayabilir.
- Kumar mekaniği (How to Fish, Gamble With Your Friends) 2026'da tekrar tekrar çalışan bir "paylaşılan risk" kancası. Borsa teması bunu doğal olarak taşır.
- Çöküş eğrisi "virallik normal yaşam döngüsü"ne uyuyor: 2. ayda ortalama ~%78 düştü. Ama 6. haftada hâlâ 10–20 bin CCU, devasa bir taban demek. Lansmanda içerik kısalığı ve ağ/kayıt hataları en çok oy alan şikâyetler.
- Lobi büyütme (4 → 8) ve özel oturumlar lansman sonrası hızla yapıldı. Online sürüm için **özel/arkadaş lobisi + kick/ban** lansmanda olmalı.

### Gaps
- Motor ve ekip büyüklüğü bulunamadı; röportaj yok, yalnız Steam duyuruları var.
- Demo / Next Fest geçmişi ve hangi yayıncıların yaydığı belgelenmemiş.
- 10M "oyuncu" ile kopya sayısı arasındaki fark (ücretsiz hafta sonu, family sharing vb.) açıklanmamış.

## 3) 2026'nın diğer co-op / parti / komedi breakout'ları (ve 2025 taban çizgisi)

### Takeaway
2026'nın en büyük friendslop hiti **MECCHA CHAMELEON** (Japon, 1–2 kişi, $5.99, 340K zirve, 15M kopya iddiası). Onu How to Fish, Gamble With Your Friends, Machine Party, Shift At Midnight, Far Far West, Big Walk, Super Battle Golf ve BOMBANANA! izliyor. Ortak payda: $6–10 fiyat, 3–10 kişilik online lobi, tek cümlelik komik kanca, yayıncı/klip ile yayılma ve çoğunlukla güçlü demo. Ama hepsinin oyuncu sayısı ilk 1–2 ayda %80–95 düşüyor.

### Cited Findings
**Özet tablo.** CCU = SteamCharts tüm zamanların zirvesi, aksi belirtilmedikçe; satış/gelir = Gamalytic tahmini, 26 Eki 2026; inceleme = tüm diller, Steam histogram. Her satırın kaynakları satırda verildi.

| Oyun (appid) | Çıkış / fiyat | Ekip / yayıncı | Oyuncu | Zirve CCU | İnceleme (tüm dil) | Tahmini satış / brüt | Kanca |
|---|---|---|---|---|---|---|---|
| MECCHA CHAMELEON (4704690) | 9 Haz 2026, $5.99 (EA) | lemorion_1224 (+ sanatçı Haganeiro), Japon, ~2 ay geliştirme | 2–10, PvP saklambaç | 340.534 (SteamDB, basın) | 82.243, %86,6 | 14,5M / $70,2M | Beyaz bedenini sahneye boyayıp kamufle ol |
| How to Fish (4001890) | 20 Ağu 2026, $7.99 | Dazed Games (İsveç) | 1–4 → 8 | 373.887 | 76.256, %94,7 | 8,8M / $41,9M | Balık + silah + kumar + boss |
| Gamble With Your Friends (3892270) | 1 May 2026, $7.99 (şu an $4.95) | TEAM GWYF / TENSTACK (basında "SkyBrave") | 1–6 | 24.666 (SteamCharts) / 42.848 (SteamDB, basın) | 22.345, %89,6 | 4,8M / $26,9M | Ortak banka hesabı + ortak borç, 5 dakikalık kota turu |
| Far Far West (3124540) | 28 Nis 2026, $19.99 (EA) | Evil Raptor / Fireshine | 1–4 | 47.031 | 33.227, %95,2 | (Gamalytic sayfası yüklenmedi) | Vahşi Batı büyülü co-op extraction shooter |
| Big Walk (1478500) | 4 Ağu 2026, $19.99 | House House / Panic | co-op | 46.224 | 40.057, %95,6 | 2M / $28,1M | "Walker-talker", yakınlık sesli keşif |
| Shift At Midnight (3722330) | 22 Tem 2026, $9.99 | Bun Muen (tek kişi, Avustralya) / Kwalee | 1–3 | 37.590 | 11.566, %87,7 | 2M / $15,2M | Müşterilerden hangisi insan değil? Dedektif korku |
| Machine Party (4108000) | 30 Tem 2026, $7.99 | Mike Klubnika (Buckshot Roulette) + GDeavid / Oro | 4 (2.0 ile couch co-op) | 22.629 (basın) | 4.939, %86,7 | 2,1M / $11,2M | Ölümcül mini oyun parti derlemesi |
| BOMBANANA! (4656000) | 2 Eyl 2026, $7.99 | Lefto (TR) / TARK (TR) | tam 3 | ~17K–22,8K (basın) | 4.080, %96,4 | 1,4M / $6,5M | Kör / sağır / dilsiz bomba imhası |
| Super Battle Golf (4069520) | 19 Şub 2026, $12.99 | Brimstone / Oro | 1–8 PvP | 20.395 | 9.787, %93,1 | 1,5M / $10M | Herkes aynı anda vuruyor, sabotajlı golf |
| YAPYAP (3834090) | 3 Şub 2026, $9.99 | Maison Bap | 1–6 | 14.719 | 8.891, %82,9 | 1,6M / $11,2M | Büyü ile vandalizm co-op korku |
| Roadside Research (3643170) | 12 Şub 2026, $14.99 (EA) | Cybernetic Walrus / Oro | 1–4 | 9.171 | 4.159, %84,8 | 718K / $7,1M | Kılık değiştirmiş uzaylılar benzin istasyonu işletiyor |
| Burglin' Gnomes (3844970) | 10 Haz 2026, $9.99 | Fobri | co-op | 9.767 | 5.223, %82,5 | (sayfa yüklenmedi) | Cüce olup ev soy |
| Scam With Your Friends (4954910) | 15 Eki 2026, $9.99 (EA) | JakeHub, Metater | co-op | 19,2K (üçüncü taraf) | 3.667, %76,2 | 508,7K / $4,2M | Yapay zekâ arayanları dolandıran çağrı merkezi |
| Trash Day (3314580) | 13 Eki 2026, $7.99 | Off by One Games | 6 | 1.970 | 712, %96,6 | 70K / $476K | Rakun ekibiyle çöp toplama fizik co-op |

Tablonun kaynakları:
- MECCHA CHAMELEON: [Steam](https://store.steampowered.com/app/4704690/) · [histogram](https://store.steampowered.com/appreviewhistogram/4704690?l=english&review_score_preference=0) · [Gamalytic](https://gamalytic.com/game/4704690) · [GosuGamers](https://www.gosugamers.net/entertainment/news/78702-viral-indie-hit-meccha-chameleon-reaches-10-million-sales-in-just-16-days) · [GamingOnLinux](https://www.gamingonlinux.com/2026/06/meccha-chameleon-is-a-hide-and-seek-body-painting-game-taking-over-steam/)
- How to Fish: [SteamCharts](https://steamcharts.com/app/4001890) · [Gamalytic](https://gamalytic.com/game/4001890)
- Gamble With Your Friends: [Steam](https://store.steampowered.com/app/3892270/) · [SteamCharts](https://steamcharts.com/app/3892270) · [GosuGamers](https://www.gosugamers.net/entertainment/news/78409-gamble-with-your-friends-sells-one-million-copies-in-a-week) · [Gamalytic](https://gamalytic.com/game/3892270)
- Far Far West: [Steam](https://store.steampowered.com/app/3124540/) · [SteamCharts](https://steamcharts.com/app/3124540)
- Big Walk: [Steam](https://store.steampowered.com/app/1478500/) · [SteamCharts](https://steamcharts.com/app/1478500) · [Gamalytic](https://gamalytic.com/game/1478500)
- Shift At Midnight: [Steam](https://store.steampowered.com/app/3722330/) · [SteamCharts](https://steamcharts.com/app/3722330) · [Game Developer](https://www.gamedeveloper.com/press-release/clock-in-for-the-night-shift-co-op-horror-shift-at-midnight-out-now) · [Gamalytic](https://gamalytic.com/game/3722330)
- Machine Party: [Steam](https://store.steampowered.com/app/4108000/) · [WN Hub (arama özeti)](https://wnhub.io/news/other/item-51687) · [Gamalytic](https://gamalytic.com/game/4108000)
- BOMBANANA!: bkz. Bölüm 1
- Super Battle Golf: [Steam](https://store.steampowered.com/app/4069520/) · [SteamCharts](https://steamcharts.com/app/4069520) · [Gamalytic](https://gamalytic.com/game/4069520)
- YAPYAP: [Steam](https://store.steampowered.com/app/3834090/) · [SteamCharts](https://steamcharts.com/app/3834090) · [Gamalytic](https://gamalytic.com/game/3834090)
- Roadside Research: [Steam](https://store.steampowered.com/app/3643170/) · [SteamCharts](https://steamcharts.com/app/3643170) · [Gamalytic](https://gamalytic.com/game/3643170)
- Burglin' Gnomes: [Steam](https://store.steampowered.com/app/3844970/) · [SteamCharts](https://steamcharts.com/app/3844970)
- Scam With Your Friends: [Steam](https://store.steampowered.com/app/4954910/) · [Technobezz (arama özeti)](https://status.technobezz.com/scam-with-your-friends) · [Gamalytic](https://gamalytic.com/game/4954910)
- Trash Day: [Steam](https://store.steampowered.com/app/3314580/) · [SteamCharts](https://steamcharts.com/app/3314580) · [Gamalytic](https://gamalytic.com/game/3314580)

**Ayrıntılar ve nasıl yayıldıkları**
- **MECCHA CHAMELEON**
  - Japon indie geliştirici lemorion_1224 ve sanatçı Haganeiro yaklaşık 2 ayda yaptı. "spent nothing on marketing". "spreading primarily through viral clips, streamer moments, and word of mouth". 10M satış 26 Haziran'da, çıkıştan 16 gün sonra açıklandı. Steam tarihinin 44. en yüksek CCU'su — [GosuGamers](https://www.gosugamers.net/entertainment/news/78702-viral-indie-hit-meccha-chameleon-reaches-10-million-sales-in-just-16-days)
  - Steam önerisi 2–10 oyuncu; üst sınır host'un ağına bağlı. Workshop harita modları (Minecraft tarzı) popüler. Yazar oyunu "made in Roblox pieced together with duct tape" gibi kaba buluyor ve herkese açık sunucuların "often just vanishing" olduğunu yazıyor. 22 Haz itibarıyla 7M satış — [GamingOnLinux, 22 Haz 2026](https://www.gamingonlinux.com/2026/06/meccha-chameleon-is-a-hide-and-seek-body-painting-game-taking-over-steam/)
  - Diğer satış iddiaları: ilk haftada 3M (arama özeti) — [Checkpoint Gaming](https://checkpointgaming.net/news/2026/06/meccha-chameleon-sells-3-million-copies-in-its-first-week/). Bir aydan kısa sürede 15M (arama özeti) — [Digital Citizen](https://www.digitalcitizen.life/meccha-chameleon-sells-15-million-copies-on-steam-in-less-than-a-month/)
  - Çelişki: GamingOnLinux çıkışı 10 Haziran, Steam 9 Haziran veriyor. Tek geliştirici mi iki kişi mi konusunda kaynaklar ayrışıyor — [GamingOnLinux](https://www.gamingonlinux.com/2026/06/meccha-chameleon-is-a-hide-and-seek-body-painting-game-taking-over-steam/); [GosuGamers](https://www.gosugamers.net/entertainment/news/78702-viral-indie-hit-meccha-chameleon-reaches-10-million-sales-in-just-16-days)
  - En faydalı incelemeler: (3.549 faydalı) "basically an art contest for the hider and an eye exam for the hunter"; (3.520 faydalı) "Congrats on having an original idea… PLEASE make a new HUD for the menu". Olumsuzlar: (769 faydalı) "Many custom maps have malware attached… avoid custom maps"; (62 faydalı) "cheats are out… We need anti cheat" — [Steam topluluk, olumlu](https://steamcommunity.com/app/4704690/positivereviews/?browsefilter=toprated&filterLanguage=english); [olumsuz](https://steamcommunity.com/app/4704690/negativereviews/?browsefilter=toprated&filterLanguage=english)
  - Haftalık incelemeler: 17 Haz haftası 14.328 → 14 Eki haftası 376. 26 Ekim'de anlık oyuncu 3.067 — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4704690?l=english&review_score_preference=0); [Steam API](https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid=4704690)
- **Gamble With Your Friends**
  - Mağaza tanımı: "online 1-6 player co-op 'casino crawler' where you and your friends share one bank account and one massive debt… hit your loan shark's daily quota in 5 minute[s]" — [Steam](https://store.steampowered.com/app/3892270/)
  - Bir haftada 1M satış; SteamDB tüm zamanların zirvesi 42.848. Basında geliştirici "SkyBrave", çıkış "2 May" olarak geçiyor (Steam'de TEAM GWYF / TENSTACK, 1 May) — [GosuGamers](https://www.gosugamers.net/entertainment/news/78409-gamble-with-your-friends-sells-one-million-copies-in-a-week)
  - SteamCharts aylık zirveler: Mayıs 24.397, Haziran 15.105, Temmuz 9.738, Ağustos 11.815, **Eylül 24.666** (yeniden sıçrama) — [SteamCharts](https://steamcharts.com/app/3892270)
  - En faydalı olumsuz (2.189 faydalı): "Time to gamble is very rushed, i feel each round needs to be a min of 10 minutes -There is zero point to go over quota". Olumlu (484 faydalı): "NEEDS A SANDBOX MODE WITH ALL GAMES AND NO TIME LIMIT" — [Steam topluluk, olumsuz](https://steamcommunity.com/app/3892270/negativereviews/?browsefilter=toprated&filterLanguage=english); [olumlu](https://steamcommunity.com/app/3892270/positivereviews/?browsefilter=toprated&filterLanguage=english)
- **Machine Party**
  - İlk haftada 500K+ kopya ve 20K+ günlük CCU. Basın bülteni oyunun özellikle Çin'de büyük kitle bulduğunu söylüyor (arama özeti) — [Game Developer bülteni](https://www.gamedeveloper.com/press-release/machine-party-sells-over-500-000-copies-in-its-first-week-reaching-20-000-concurrent-players)
  - 1M kopyayı 2.0 couch co-op güncellemesiyle kutladı (arama özeti) — [Niche Gamer](https://nichegamer.com/machine-party-celebrates-1-million-copies-sold-with-new-couch-co-op-update/)
  - İncelemeler: "PLEASE add more minigames"; "Please make it 6-8 players"; "almost no replayability… super good time for an hour"; "don't think it was worth the $8. It needs more minigames" — [Steam topluluk, olumlu](https://steamcommunity.com/app/4108000/positivereviews/?browsefilter=toprated&filterLanguage=english); [olumsuz](https://steamcommunity.com/app/4108000/negativereviews/?browsefilter=toprated&filterLanguage=english)
  - Gamalytic ortalama oyun süresi yalnızca 1,9 saat — [Gamalytic](https://gamalytic.com/game/4108000)
- **Shift At Midnight**
  - Tek kişilik Avustralyalı geliştirici Bun Muen, yayıncı Kwalee, $9.99. İlk günden Xbox Game Pass'te — [Game Developer bülteni](https://www.gamedeveloper.com/press-release/clock-in-for-the-night-shift-co-op-horror-shift-at-midnight-out-now)
  - Ücretsiz multiplayer demo yüz binlerce oyuncu çekti; CaseOh ve Markiplier gibi büyük korku yayıncılarının ilgisini topladı. 26 Temmuz'da yaklaşık 37K zirve (üçüncü taraf tahmini, arama özeti) — [FoxData](https://foxdata.com/en/blogs/shift-at-midnight-how-the-breakout-hit-dominated-the-steam-charts/)
  - SteamCharts: Temmuz ortalaması 15.711 → Eylül 3.000 — [SteamCharts](https://steamcharts.com/app/3722330)
- **Super Battle Golf & Roadside Research (Oro Interactive)**
  - Super Battle Golf: 28 Şubat'ta 500K, 10 Mart'ta yaklaşık 800K satış. Zirve CCU lansmandan 9 gün sonra geldi. Yayıncılar lansmandan sonraki 3 haftada oyuna 5–6 kez geri dönüp turnuva düzenledi; Jimmy Fallon lansman öncesi iletişime geçti. Aynı geliştiricinin $25'lık *Overthrown*'ı yalnızca 350 CCU görmüştü — [GameDiscoverCo, 10 Mar 2026](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience)
  - Roadside Research: 396K satış; demo 903K tekil oyuncu (medyan 1s12dk); tam oyunda medyan 3s10dk. Eylül 2025'te 250K istek listesi. Oyuncuların %47'si ABD'den. Komik röportaj formatında bir tanıtım fragmanı vardı. "very tricky" without 2+ players. Oro: "We signed it on a concept pitch." — [GameDiscoverCo](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience)
  - **Çelişki:** GameDiscoverCo fiyatları $8 ve $13 veriyor; Steam bugün $12.99 ve $14.99 gösteriyor (fiyat değişmiş ya da lansman fiyatı olabilir) — [Steam SBG](https://store.steampowered.com/app/4069520/); [Steam RR](https://store.steampowered.com/app/3643170/)
- **Scam With Your Friends (Ekim 2026)**
  - Yapay zekâ arayanlara karşı çağrı merkezi dolandırıcılığı; sesli kontrol var. Gamalytic: 508,7K kopya, son 7 günde 284,3K — [Gamalytic](https://gamalytic.com/game/4954910)
  - Büyük tepki gördü: (3.408 faydalı) "Unauthorized Microphone Access…"; (1.377) "the game saves and records your voice in a folder. Also devs asking for donation money because they cant afford the ai tokens" — [Steam topluluk, olumsuz](https://steamcommunity.com/app/4954910/negativereviews/?browsefilter=toprated&filterLanguage=english)
  - Tüm dil puanı %76,2. İlk haftaki 2.885 incelemenin 655'i olumsuz — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4954910?l=english&review_score_preference=0)
- **Dear Passengers (çıkmadı)**: "Play in co-op as the crew of the world's worst airline" — [Steam](https://store.steampowered.com/app/4534960/). 1,5M istek listesi açıklandı; SteamDB'ye göre en çok istek listesine eklenen 14. oyun (games.gg 12. diyor). Kitlesi PEAK ve Meccha Chameleon ile örtüşüyor; 2026 sonu bekleniyor (arama özeti) — [WN Hub, 20 Tem 2026](https://wnhub.io/news/other/item-51476); [games.gg](https://games.gg/news/friendslop-game-steam-top-wishlist/)

**2025 ve öncesi taban çizgisi (baseline)** — 26 Eki 2026 anlık görüntüsü
- **R.E.P.O.** (Şub 2025, $9.99, EA, 6 oyuncu): SteamCharts zirvesi 266.908. Mayıs 2026'da yeniden 115.319 zirve. 359K inceleme (%95,6). Gamalytic 20,5M kopya / $155,6M — [SteamCharts](https://steamcharts.com/app/3241660); [Gamalytic, BOMBANANA örtüşme tablosu](https://gamalytic.com/game/4656000)
- **PEAK** (Haz 2025, $7.99): zirve 169.910. **Ağustos 2026'da 122.714 zirve, 41.949 ortalamayla** yeniden canlandı. 319.784 inceleme (%93,8). Gamalytic 19,5M / $111M — [SteamCharts](https://steamcharts.com/app/3527290); [Gamalytic](https://gamalytic.com/game/4656000)
- **RV There Yet?** (21 Eki 2025, $7.99): zirve 56.960; Eylül 2026'da 23.131 sıçrama. Gamalytic 7,4M / $46M — [SteamCharts](https://steamcharts.com/app/3949040); [Gamalytic](https://gamalytic.com/game/3949040)
- **Lethal Company** (2023) zirve 239.369 · **Content Warning** (2024, $7.99) 63.320 · **Chained Together** (2024, $4.99) 92.186 · **Schedule I** (2025, $19.99) 455.652 · **Mage Arena** (2025, $2.99) 17.126 · **Escape From Duckov** (2025, tek oyunculu) 301.322 — [SteamCharts LC](https://steamcharts.com/app/1966720); [CW](https://steamcharts.com/app/2881650); [CT](https://steamcharts.com/app/2567870); [S1](https://steamcharts.com/app/3164500); [MA](https://steamcharts.com/app/3716600); [EfD](https://steamcharts.com/app/3167020)
- H1 2025'te co-op oyunlar Steam'de $4,1 milyar gelir üretti. Alinea'nın tahminleri: R.E.P.O. 16,4M kopya / $128,2M; PEAK 7M+ / $42M (Temmuz 2025 itibarıyla) — [Alinea Analytics, 31 Tem 2025](https://alineaanalytics.substack.com/p/games-with-co-op-generated-over-4)

### Inferences
- 2026 hitleri tek cümlelik, komik ve **klip üreten** bir kancaya sahip: saklambaç + boyama, kumar + ortak borç, kör/sağır/dilsiz, ölümcül mini oyunlar, "insan değil" dedektifliği. Teknik cila ikinci planda; MECCHA "duct tape" gibi bulunsa da en büyük hit oldu.
- Oro Interactive (Super Battle Golf, Roadside Research, Machine Party, yakında Screen Stocks) friendslop'ta "konsept pitch'ten imzalayan" bir seri hit yayıncısı. Küçük bir Türk ekibinin konuşabileceği yayıncılar arasında Oro ile TARK açıkça öne çıkıyor.
- Eski hitler (PEAK, R.E.P.O., RV There Yet?, Gamble) 2026'da güncellemelerle 3–5 kat CCU sıçramaları yaşadı. Uzun ömür, "lansman + birkaç büyük güncelleme" modeliyle geliyor.
- Yapay zekâ ve ses tanıma kullanan oyunlar (Scam With Your Friends, Mimic Party) hem satış hem tepki çekti: gizlilik endişesi, "AI slop" etiketi, maliyet. Mikrofon verisini dosyaya kaydetmek bile büyük güven krizine yol açtı.

### Gaps
- MECCHA CHAMELEON, Machine Party, Scam With Your Friends ve Cat Mail Co. için doğrulanmış SteamDB zirveleri alınamadı (SteamDB yasaklı, Raijin engelli).
- PEAK (Ağu 2026), R.E.P.O. (May 2026), RV There Yet? (Eyl 2026) ve Gamble With Your Friends (Eyl 2026) sıçramalarının nedenleri (güncelleme, indirim, konsol) doğrulanmadı.
- Gamalytic Far Far West ve Burglin' Gnomes sayfaları yüklenmedi, satış tahmini yok.
- Ekip büyüklükleri çoğunlukla açıklanmamış.

## 4) Steam Next Fest (Ekim 2026) ve "Popular Upcoming" co-op / parti oyunları

### Takeaway
Ekim 2026 Next Fest (19–26 Ekim, ~7.164 demo) bugün bitiyor; Valve'ın sıralı nihai listesi henüz yok. Saatlik canlı oyuncu sayımlarında #1 *Probably Stolen* (dükkân simülasyonu), **en çok oynanan co-op demo *Worst Class Ever*** (asimetrik sınıf kovalamacası, 27,7K zirve). Parti tarafında *Fart Together* ve *Among Shadows* var. Yaklaşan co-op listesinde Borsacı Paniği'ne tematik olarak çok yakın üç oyun dikkat çekiyor: *Screen Stocks* (Oro, gerçek zamanlı simüle borsa, 27 Ekim), *Office Chaos* (beceriksiz stajyerle 8 dakikalık iş günleri) ve *Gopher It: Office Intern Simulator*.

### Cited Findings
- Next Fest 19–26 Ekim 2026; SteamDB'ye göre 7.164 demo — [GamingOnLinux](https://www.gamingonlinux.com/2026/10/steam-next-fest-oct-2026-is-live-with-thousands-of-demos/)
- **Son gün (26 Eki, 09:30) canlı oyuncu sıralaması** (Steam'in açık oyuncu sayısı API'si saatlik okunarak; idle oyunlar hariç). O anda demolarda toplam 116.177 kişi vardı. Co-op ve parti oyunları kalın — [Output Lag, son gün](https://outputlag.com/news/steam-next-fest-the-final-day-the-most-played-demos-right-now/)

  | # | Demo | Oyuncu | Tür |
  |---|---|---|---|
  | 1 | Probably Stolen | 23.274 | dükkân simülasyonu |
  | 2 | **Worst Class Ever** | 9.670 | takım tabanlı sosyal çıkarım, co-op |
  | 3 | Abyssal Lapidary | 3.411 | |
  | 4 | just volleyball | 2.573 | |
  | 5 | Loftia | 2.196 | |
  | 6 | Frostrail | 2.098 | |
  | 7 | **Among Shadows** | 1.678 | Party Game |
  | 8 | **Fart Together** | 1.544 | Physics, Party Game |
  | 9 | Dungeonbound | 1.107 | |
  | 10 | Deadzone Rogue 2 | 1.096 | |

- 6. gün (24 Eki) sıralaması: Probably Stolen 31.617, **Worst Class Ever 22.740**, … Fart Together 2.288 (#7), Grr Grr Gnomes 2.182 (#8), Among Shadows 2.133 (#9) — [Output Lag, 6. gün](https://outputlag.com/news/steam-next-fest-day-6-the-most-played-demos-right-now/)
- Valve'ın sırasız "en çok oynanan 20" listesinde friendslop/parti olarak işaretlenenler:
  - Worst Class Ever (1–6 kişilik asimetrik sınıf kovalamacası; zirve 27.684; geliştirici 300K+ demo oyuncusu iddia ediyor)
  - Fart Together (2–4 kişi, osuruk gücüyle sal; EA 29 Eki)
  - Dumpster Gang (1–4 rakun soygunu; 3 Ara)
  - No Body No Problem! (4 kişilik asimetrik suç temizliği)
  - HANDS OVER (5 kişilik korku partisi; EA 30 Eki)
  - Haunted Paws
  - Grr Grr Gnomes (co-op yelken / hayatta kalma; 19 Oca 2027)
  - Kaynak: [AccountShark, 24 Eki 2026](https://accountshark.net/blog/steam-next-fest-october-2026-most-played-demos-what-to-play-before-it-ends)
- Worst Class Ever demosu 11 Ekim'de çıktı (86% / 120 inceleme), oyun "Q4 2026" — [Steam arama](https://store.steampowered.com/search/?term=Worst%20Class%20Ever)
- **Haziran 2026 Next Fest** (karşılaştırma): #1 BOMBANANA!. İlk 10'da başka co-op olarak over the hill ve The Mound (4 kişilik co-op) vardı — [80.lv](https://80.lv/articles/the-top-10-most-played-steam-next-fest-demos-display-a-ton-of-variety)
- **Steam "Popular Upcoming" + Online Co-op** (26 Eki, ilk sıralar): CRACK, ATMOSFAR, Fart Together, Loftia, S.O.N.A.R. (1–6 kişilik "Submarine Operators Not Actually Ready"), just volleyball, Finals Week, Broke Wizards, Milo, GRAVHOUNDS, Dear Passengers, Rat Game… Ayrıca:
  - Drive With Friends: 1–4 kişi tek arabanın gaz/fren/sol/sağ kontrollerini bölüşüyor.
  - Carry On Together: 4 kişilik fizik tabanlı taşınma şirketi.
  - **Screen Stocks** (27 Eki).
  - Kaynak: [Steam arama, popularcomingsoon + Online Co-op](https://store.steampowered.com/search/?tags=3843&filter=popularcomingsoon)
- **Screen Stocks** (Conradical Games / **Oro Interactive**, 27 Eki 2026): "an online multiplayer trading game featuring a real-time simulated market. Buy, short, and sell stocks… Team up with other traders or outsmart them all." — [Steam appdetails](https://store.steampowered.com/app/4356780/)
- **Office Chaos** (Evlnu GameWorks, TBA): "a 1-4 player co-op office game. Run, grab, spray and slap your way through 8-minute workdays as a clumsy intern… climb from Intern to CEO" — [Steam](https://store.steampowered.com/app/4296640/)
- **Gopher It: Office Intern Simulator** (Lys Games, 9 Kas 2026): hayvanlarla dolu bir ofiste en yeni stajyer olarak oynanan cozy iş simülasyonu; tek başına veya co-op — [Steam](https://store.steampowered.com/app/5398160/). **Out of Office!** (besszong., Q3 2027): 2–6 kişilik "mandatory-fun" kamp co-op'u, yakınlık sesli sohbetiyle — [Steam](https://store.steampowered.com/app/4883040/)

### Inferences
- "Ofis / stajyer / borsa" teması 2026–27'de kalabalıklaşıyor (Screen Stocks, Office Chaos, Gopher It, Out of Office!, Scam With Your Friends'in ofis/kota yapısı). Borsacı Paniği'nin ayırt edici yanları belirgin vurgulanmalı: 1999 nostaljisi, "hisseyi **çökert** ama polis basmasın" ters hedefi, PSX estetiği, sabotaj + fren dengesi ve müfettiş. Screen Stocks'un çıkış performansı (27 Ekim) yakından izlenmeli.
- Next Fest'te co-op parti demoları en çok oynananlar arasında. BOMBANANA ve Worst Class Ever, "asimetrik rol + sosyal kaos" demolarının Next Fest'te zirveye çıkabildiğini gösteriyor.

### Gaps
- Valve'ın Ekim 2026 Next Fest nihai sıralı listesi ve istek listesi sayıları henüz yayımlanmadı (fest bugün bitiyor).
- Popular Upcoming oyunlarının takipçi / istek listesi sayılarına SteamDB yasağı yüzünden erişilemedi.

## 5) Son ~3 ayda (Ağu–Eki 2026) küçük stüdyo co-op / parti / komedi / simülasyon sürümleri: tutanlar ve tutmayanlar

### Takeaway
Aynı etiketlerle çıkan oyunlar arasında uçurum var. How to Fish, BOMBANANA, Machine Party, Shift At Midnight, Big Walk ve Waterpark Simulator milyonlara ulaştı. Buna karşılık *Frog Sqwad, Don't Panic! It is Just Turbulence, WE ARE SO DEAD, Moo Who?, Tidy Up Together, Stream Train, MOGGED, Online: 404, Bar After Bar* yüzlerle ölçülen incelemede ve iki haneli CCU'da kaldı. Tutmayanlarda tekrar eden nedenler: klon algısı ("cheap rip off"), demoyla uyuşmayan son ürün, öğretici / kayıt / lobi eksikliği, yalnız Steam arkadaşlarıyla oynanabilme, kısa içerik, "vibe coded / AI slop" algısı ve %70'in altındaki puan.

### Cited Findings
**Tutanlar** (Ağu–Eki 2026)
- How to Fish ve BOMBANANA!: bkz. Bölüm 1–2. Machine Party ve Shift At Midnight: bkz. Bölüm 3.
- **Big Walk** (House House / Panic, $19.99): 4 Ağustos'ta çıktı; zirve 46.224. Eylül ortalaması 6.044, 26 Ekim'de anlık 5.011. Gamalytic 2M kopya, 7,7 saat ortalama oyun süresi — [SteamCharts](https://steamcharts.com/app/1478500); [Steam API](https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid=1478500); [Gamalytic](https://gamalytic.com/game/1478500)
- **Waterpark Simulator** (CayPlay, $12.99, 1.0 31 Tem 2026; EA'den çıkış): 1.0 sonrası Ağustos'ta 13.090 zirve ve 6.238 ortalama. Gamalytic 720K kopya, 15,9 saat oyun süresi, %96 olumlu — [SteamCharts](https://steamcharts.com/app/3293260); [Gamalytic](https://gamalytic.com/game/3293260)
- **Cat Mail Co.** (Maracas Studio, $14.99, 9 Tem 2026, cozy co-op): 7.377 inceleme (%92). Gamalytic 379K kopya / $4,6M — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4380490?l=english&review_score_preference=0); [Gamalytic](https://gamalytic.com/game/4380490)
- **Dub Together** (Banani, $4.99, 1 Eyl 2026; 8 kişiye kadar video dublaj partisi, Twitch chat oylaması): inceleme hızı **zamanla artıyor** (ilk hafta 77 → 13 Ekim haftası 119). 26 Ekim'de anlık 1.242. Gamalytic 167,7K kopya, son 7 günde 37,6K — [Steam histogram](https://store.steampowered.com/appreviewhistogram/5020310?l=english&review_score_preference=0); [Steam API](https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid=5020310); [Gamalytic](https://gamalytic.com/game/5020310)
- **Ekim'in yeni çıkışları:**
  - Trash Day (6 kişilik rakun fizik co-op): %96,6, 1.970 zirve, 70K kopya — [SteamCharts](https://steamcharts.com/app/3314580); [Gamalytic](https://gamalytic.com/game/3314580)
  - Barfender (1–4 co-op bar simülasyonu, EA, $12.99): %95, 653 zirve — [SteamCharts](https://steamcharts.com/app/4159680)
  - Mycopunk 1.0 (Devolver, $14.99, lansmanda %50 indirim): 3.746 zirve — [SteamCharts](https://steamcharts.com/app/3247750)
  - GONE Fishing 1.0 (1–8 kişilik balık + korku; How to Fish dalgasında): 2.195 zirve — [SteamCharts](https://steamcharts.com/app/3645890)

**Tutmayanlar / zayıf kalanlar** — Gamalytic satış tahminleri ve Steam histogramıyla
- **Frog Sqwad** (Panic Stations, $7.99, 11 Haz 2026, 8 kişilik co-op): zirve 930, Eylül ortalaması 22. %72,1 olumlu (373 inceleme). 56,6K kopya / $264K — [SteamCharts](https://steamcharts.com/app/3989960); [Gamalytic](https://gamalytic.com/game/3989960). Şikâyetler: "NOT a finished product… NO tutorial… NO saves… coming from a complete experience like R.E.P.O"; "one and done kinda deal"; hareket tutması (motion sickness) yapan kamera. Olumlu bir incelemede bile: "i keep buying these games... but i have no friends" — [Steam topluluk, olumsuz](https://steamcommunity.com/app/3989960/negativereviews/?browsefilter=toprated&filterLanguage=english); [olumlu](https://steamcommunity.com/app/3989960/positivereviews/?browsefilter=toprated&filterLanguage=english)
- **Don't Panic! It is Just Turbulence** (Harmonia Games, $7.99, 11 May 2026; pilot ve hava trafik kontrolörü iletişim bulmacası — konsept olarak BOMBANANA'nın "akrabası"): zirve 230, %73 (440 inceleme), 98,4K kopya — [SteamCharts](https://steamcharts.com/app/4187140); [Gamalytic](https://gamalytic.com/game/4187140). Şikâyetler: "it doesn't match the demo even a little bit… cheap rip off of other games"; "quick cash grab slop game trying to capture the same audience like the bomb defusal game"; "Some puzzles are literally copied from Keep Talking". Olumlu incelemeler bile "Keep Talking… but easier" ve "about 3 hours" diyor — [Steam topluluk, olumsuz](https://steamcommunity.com/app/4187140/negativereviews/?browsefilter=toprated&filterLanguage=english); [olumlu](https://steamcommunity.com/app/4187140/positivereviews/?browsefilter=toprated&filterLanguage=english)
- **WE ARE SO DEAD** (REAL PLAYERS, $7.99, EA, 17 Ağu 2026; ölen oyuncu Ouija tahtasıyla rehberlik ediyor — yine asimetrik iletişim): %73,7 (725 inceleme), 36,7K kopya / $185K; son tam haftada 9 inceleme — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4796830?l=english&review_score_preference=0); [Gamalytic](https://gamalytic.com/game/4796830). Şikâyetler: "you can't play unless its with your steam friends… ill wait for public lobbies"; "(2 people couldnt load in)… nothing made sense"; "finding out that its vibe codded, we've decided we dont want to support the dev" — [Steam topluluk, olumlu](https://steamcommunity.com/app/4796830/positivereviews/?browsefilter=toprated&filterLanguage=english); [olumsuz](https://steamcommunity.com/app/4796830/negativereviews/?browsefilter=toprated&filterLanguage=english)
- **Mimic Party** (FoliesAPP, $6.99, 27 Ağu 2026; 1–5 kişilik ses taklidi, yapay zekâ puanlıyor): **%56 (Mixed)** ama 358K kopya / $1,9M (tahmin) — [Steam histogram](https://store.steampowered.com/appreviewhistogram/5053820?l=english&review_score_preference=0); [Gamalytic](https://gamalytic.com/game/5053820). Şikâyetler: "Ai Slop, voice detection makes no sense"; "The ai does not recognise the voices correctly… A free roblox game is probably better." — [Steam topluluk, olumsuz](https://steamcommunity.com/app/5053820/negativereviews/?browsefilter=toprated&filterLanguage=english)
- **Moo Who?** ($6.99, 21 Ağu; ses taklidi saklambaç): %68, 206 inceleme, ilk haftadan sonra çöktü (128 → 22) — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4948000?l=english&review_score_preference=0)
- **Tidy Up Together** ($5.99, 14 Ağu): %75,2, 307 inceleme — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4950470?l=english&review_score_preference=0)
- **Bar After Bar** (OneMan Tim, $6.99, 24 Ağu; 5 kişilik sarhoş araba): %88 ama yalnız 402 inceleme; son haftalarda haftada ~10 — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4596010?l=english&review_score_preference=0)
- **Ekim çıkışları:**
  - MOGGED: Looksmaxx or Die (EA, $6.99): %67,8, ilk hafta 220 inceleme → sonraki 39 — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4917440?l=english&review_score_preference=0)
  - Stream Train ($7.99): %70,2, 131 inceleme — [Steam histogram](https://store.steampowered.com/appreviewhistogram/4071650?l=english&review_score_preference=0)
  - Online: 404 (EA, $17.99): %53,2, zirve 333 — [SteamCharts](https://steamcharts.com/app/4094350)
  - Moon Sweepers (16 kişilik ay temizliği): %75,2, 1.043 inceleme (ilk 3 gün) — [Steam histogram](https://store.steampowered.com/appreviewhistogram/5335510?l=english&review_score_preference=0)
- **Bilinen bir isim bile garanti değil:** Aggro Crab (PEAK'in ortak geliştiricisi) *Crashout Crew*'u yaptı ($7.99, 28 May 2026, 4 kişilik depo kaosu). Zirve yalnızca 819, Eylül ortalaması 47. Gamalytic 120K kopya / $588K — [SteamCharts](https://steamcharts.com/app/3583210); [Gamalytic](https://gamalytic.com/game/3583210)
- **Etkileşim süresi karşılaştırması** (Gamalytic ortalama oyun süresi):

  | Grup | Oyun | Ortalama süre |
  |---|---|---|
  | Hit | How to Fish | 6,1 sa |
  | Hit | MECCHA | 5,9 sa |
  | Hit | Gamble | 4,9 sa |
  | Hit | Shift | 4,3 sa |
  | Hit | BOMBANANA | 2,9 sa |
  | Hit | Machine Party | 1,9 sa |
  | Flop | Frog Sqwad | 2,3 sa |
  | Flop | Don't Panic | 2,2 sa |
  | Flop | WE ARE SO DEAD | 2,2 sa |
  | Flop | Mimic Party | 2,1 sa |

  Kaynak: [Gamalytic HtF](https://gamalytic.com/game/4001890); [Meccha](https://gamalytic.com/game/4704690); [Gamble](https://gamalytic.com/game/3892270); [Shift](https://gamalytic.com/game/3722330); [BOMBANANA](https://gamalytic.com/game/4656000); [Machine Party](https://gamalytic.com/game/4108000); [Frog Sqwad](https://gamalytic.com/game/3989960); [Don't Panic](https://gamalytic.com/game/4187140); [WASD](https://gamalytic.com/game/4796830); [Mimic Party](https://gamalytic.com/game/5053820)

### Inferences
- **Asimetrik iletişim alt türü 2026'da üç kez denendi:** BOMBANANA (hit), Don't Panic (flop) ve WE ARE SO DEAD (flop). Farkı fikir değil, uygulama belirledi. BOMBANANA'da 30 seviye + Endless + Custom + herkese açık lobi + 15 dil + 6M kişilik demo testi vardı. Ötekiler demoyla uyuşmayan, kopyalanmış bulmacalı ya da yalnız arkadaşla oynanabilen ürünlerdi. Fikri bulmak kolay, cilalı "ilk 10 dakika" ve lobi altyapısı belirleyici.
- "Arkadaş bulma" sorunu somut. Herkese açık lobi ve tek oyuncu ya da bot desteği olmayan oyunlar ilk haftadan sonra ölüyor. Borsacı Paniği'nin mevcut tek oyunculu modu, online'a geçişte bir avantaj olarak korunmalı.
- Fiyat tek başına kurtarmıyor. $5.99–$7.99 flop'lar da çok; belirleyici, kanca + ilk izlenim + yayıncıya uygunluk.

### Gaps
- PSX / retro / ofis etiketli küçük co-op sürümlere özel sistematik bir liste çıkarılamadı. Steam aramasında bu etiketlerin kesişimi çok seyrek; "Office" ve "stock" aramalarında çoğu oyun henüz çıkmamış.
- Flop oyunların pazarlama bütçesi, demo geçmişi ve ekip büyüklükleri bilinmiyor.
- Gamalytic tahminleri inceleme tabanlı modeller. Mimic Party'nin %56 puana rağmen 358K tahmini gibi uç değerler doğrulanamadı.

## 6) Türk indie stüdyolarının Steam başarıları (2024–2026)

### Takeaway
Türk ekiplerin Steam'deki büyük çıkışları üç oyunda toplanıyor: *Supermarket Simulator* (Nokta Games; ~3,6M kopya, 51K zirve), *Liar's Bar* (Curve Animation; ~8,3M kopya, 109K zirve) ve 2026'nın *BOMBANANA!*'sı (Lefto / TARK; 1M+ satış, Next Fest #1). *Kebab Chefs!* (Biotech Gameworks, İzmit) ise daha küçük ama istikrarlı bir co-op simülasyon örneği (~448K kopya). Ortak noktalar: global hedef (çok dilli), düşük-orta fiyat, co-op/multiplayer ve uzun Early Access ya da demo ile topluluk kurma. BOMBANANA'nın satışlarının %99'u yurt dışından geldi.

### Cited Findings
- **BOMBANANA!** (Lefto Studio, İstanbul / TARK, İstanbul): bkz. Bölüm 1. TARK kurucu ortağı İlker Ergen'in yorumu: Supermarket Simulator ve Liar's Bar'ın ardından BOMBANANA'nın sonucu, "Türk ekiplerin global PC ve konsol pazarında daha fazla başarı yaratabileceğini" gösteriyor — [CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)
- **Liar's Bar** (Curve Animation)
  - Çıkış 2 Eki 2024, $6.99, Early Access. 4 kişilik masada Liar's Dice / Liar's Deck. Online PvP + co-op. Yalnız 4 dil — [Steam](https://store.steampowered.com/app/3097560/)
  - SteamCharts zirvesi 109.419; Eylül 2026 ortalaması 513 — [SteamCharts](https://steamcharts.com/app/3097560)
  - Tüm dillerde 51.960 inceleme (%89,2). Gamalytic 8,3M kopya / $42,2M, 10,3 saat ortalama süre — [Steam histogram](https://store.steampowered.com/appreviewhistogram/3097560?l=english&review_score_preference=0); [Gamalytic](https://gamalytic.com/game/3097560)
  - Türk başarısı olarak anılması TARK kurucusunun açıklamasına ve Gcores'a dayanıyor — [CHIP](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html); [Gcores](https://www.gcores.com/articles/220100). Ufuk Girit daha önce Liar's Bar'da çalışmış — [Game Developer](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-)
- **Supermarket Simulator** (Nokta Games)
  - Steam'de 1.0 tarihi 19 Haz 2025; inceleme histogramı Şubat 2024'te başlıyor (EA). $19.99. Single + Online Co-op. 20 dil — [Steam](https://store.steampowered.com/app/2670630/); [Steam histogram](https://store.steampowered.com/appreviewhistogram/2670630?l=english&review_score_preference=0)
  - SteamCharts zirvesi 51.353; 2026'da aylık ortalama ~2,6K–4,6K ile istikrarlı — [SteamCharts](https://steamcharts.com/app/2670630)
  - Gamalytic 3,6M kopya / $39,6M; ortalama oyun süresi **63,1 saat**; takipçi 133,2K — [Gamalytic](https://gamalytic.com/game/2670630)
  - Nokta Games 2017'de Yusuf Toptan ve Aslıhan Öztürk tarafından kurulmuş bir Türk stüdyosu. Ekip büyüklüğü konusunda çelişki var: "tek geliştirici" de deniyor, "4 çalışan" da (arama özeti) — [Game World Observer](https://gameworldobserver.com/?p=23296); [WN Hub](https://wnhub.io/news/stores-and-publishing/item-43033)
- **Kebab Chefs! – Restaurant Simulator** (Biotech Gameworks / Flagship Interactive)
  - Histogram Ocak 2024'te başlıyor (EA); 1.0 tarihi 11 Haz 2026. $17.99, 4 kişiye kadar co-op, 16 dil — [Steam](https://store.steampowered.com/app/1001270/); [Steam histogram](https://store.steampowered.com/appreviewhistogram/1001270?l=english&review_score_preference=0)
  - SteamCharts zirvesi 5.159; 1.0 ayında (Haziran 2026) 1.461 zirve, Eylül 2026 ortalaması 94 — [SteamCharts](https://steamcharts.com/app/1001270)
  - Gamalytic 447,5K kopya / $6,1M; 13,3 saat ortalama — [Gamalytic](https://gamalytic.com/game/1001270)
  - Stüdyo İzmit merkezli, dış yatırım bilinmiyor — [Dealroom](https://app.dealroom.co/companies/biotech_gameworks)
- **Internet Cafe Simulator 2** (Cheesecake Dev): Ocak 2022, şu an $5.99 (%70 indirimli; liste fiyatı $19.99). %73,5 (13.655 inceleme), zirve 3.497 — [Steam](https://store.steampowered.com/app/1563180/); [SteamCharts](https://steamcharts.com/app/1563180). Stüdyonun Türk olduğu bu araştırmada kaynakla doğrulanmadı (bkz. Gaps).
- TARK'ın diğer işleri: Terrible Life Expectancy ve KORRIDOR'u destekliyor — [Game Developer](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-). Sıradaki yayın projesi Team Machiavelli'nin (İzmir) *Monster Cuisine*'i — [CHIP](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)

### Inferences
- Türk küçük ekipleri için kanıtlanmış yol: **global İngilizce-öncelikli + çok dilli** lansman. BOMBANANA 15 dil ve %99 yurt dışı satış; Supermarket Simulator 20 dil. Borsacı Paniği şu an yalnız Türkçe. Online Steam sürümünde en az İngilizce, tercihen ÇB Çince, Rusça, PT-BR ve İspanyolca gibi dillere yerelleştirme kritik. Bu bir çıkarım, ama How to Fish (16 dil) ve BOMBANANA (15 dil) gibi hitlerin hepsi bunu yaptı.
- TARK (hisse almadan, finansman + pazarlama + platform ilişkileri) BOMBANANA'yı Next Fest #1'e taşıyan ekosistemin parçası. Benzer bir yerli yayıncı / yatırım kanalı Borsacı Paniği ekibi için açık bir seçenek.

### Gaps
- Curve Animation (Liar's Bar) ve Cheesecake Dev'in (Internet Cafe Simulator) Türk olduğu ikincil beyanlara dayanıyor ya da doğrulanamadı.
- 2024–2026 arası diğer Türk Steam başarıları (ör. TARK portföyündeki diğer oyunlar, Next Fest'teki yerli yapımlar) için sistematik bir liste bulunamadı.

## 7) Kalıplar: fiyat, oturum süresi, lobi büyüklüğü, lansman içeriği, EA ve tam sürüm, demo, güncelleme ritmi; 2 haftada ölenler ve yaşayanlar

### Takeaway
2026 friendslop hitlerinin tipik profili:
- **$5.99–$9.99** liste fiyatı ve lansmanda **%38 indirim** ($4.95).
- **3–8 kişilik online lobi**, herkese açık lobi tarayıcısı.
- 5–10 dakikalık tur ya da seviye; ortalama 2–6 saat oyun süresi.
- Lansmandan önce çok büyük demo kitlesi, yayıncı ve klip ile yayılma.

Niş "doymuş" değil, aç bir kitle var. Ama her hit, nişin yaklaşık %50'sini alıp 3–9 ayda ~%10'a düşüyor. Uzun yaşayanlar büyük güncellemelerle tekrar tekrar zirve yapanlar (PEAK, R.E.P.O., Gamble, RV There Yet?). Ölenler ise içerik kısalığı, lobi / ağ / güvenlik hataları, klon algısı ve "arkadaşsız oynanamaz" sorunuyla düşüyor.

### Cited Findings
**Fiyat**
- $7.99 olanlar: BOMBANANA!, How to Fish, Gamble With Your Friends (liste), Machine Party, Trash Day, Pratfall, Frog Sqwad. $9.99: Shift At Midnight, YAPYAP, Burglin' Gnomes. $5.99: MECCHA CHAMELEON — [Steam mağaza sayfaları; Steam arama, 26 Eki](https://store.steampowered.com/search/?tags=3843&filter=popularnew)
- Lansman indirimi %38 → $4.95: How to Fish (27 Ağu'ya kadar) — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910); BOMBANANA (9 Eyl'e kadar) — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)
- Daha pahalı çıkıp tutanlar ($12.99–$19.99) genelde ya yapımcı geçmişi ya da daha derin içerikle öne çıkıyor: Big Walk (House House) $19.99, Far Far West $19.99 (EA), Super Battle Golf $12.99, Roadside Research $14.99, Waterpark $12.99, Cat Mail $14.99 — [Steam](https://store.steampowered.com/app/1478500/); [Steam](https://store.steampowered.com/app/3124540/)
- "Low pricing… removes friction from multiplayer word of mouth" — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)

**Lobi büyüklüğü**

| Oyun | Lobi |
|---|---|
| BOMBANANA | tam 3 |
| Shift At Midnight | 1–3 |
| How to Fish | 1–4 (yamayla 8) |
| Machine Party | 4 (oyuncular 6–8 istiyor) |
| Gamble | 1–6 |
| YAPYAP | 1–6 |
| Trash Day | 6 |
| Super Battle Golf | 1–8 |
| Dub Together | 8 |
| MECCHA | 2–10 |
| Moon Sweepers | 16 |

Kaynak: [Steam BOMBANANA](https://store.steampowered.com/app/4656000/); [Steam Shift](https://store.steampowered.com/app/3722330/); [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910); [Steam Machine Party incelemeleri](https://steamcommunity.com/app/4108000/positivereviews/?browsefilter=toprated&filterLanguage=english); [Steam Gamble](https://store.steampowered.com/app/3892270/); [GamingOnLinux](https://www.gamingonlinux.com/2026/06/meccha-chameleon-is-a-hide-and-seek-body-painting-game-taking-over-steam/)

**Oturum ve içerik**
- Gamble With Your Friends'te 5 dakikalık kota turları var; en çok oylanan şikâyet turların fazla aceleci olması ("min of 10 minutes") ve sandbox / süresiz mod talebi — [Steam topluluk](https://steamcommunity.com/app/3892270/negativereviews/?browsefilter=toprated&filterLanguage=english)
- BOMBANANA 30 seviyesi 4–5 saatte bitiyor — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)
- How to Fish için "complete within an hour" eleştirisi var — [Steam topluluk](https://steamcommunity.com/app/4001890/negativereviews/?browsefilter=toprated&filterLanguage=english)
- Machine Party için "super good time for an hour" deniyor — [Steam topluluk](https://steamcommunity.com/app/4108000/negativereviews/?browsefilter=toprated&filterLanguage=english)

**Early Access ve tam sürüm**
- Hitlerin bir kısmı EA: MECCHA CHAMELEON, Far Far West, Roadside Research, R.E.P.O., Lethal Company, Liar's Bar, Schedule I.
- Bir kısmı tam sürüm: How to Fish, BOMBANANA, Machine Party, Shift At Midnight, Big Walk, PEAK.
- Kaynak: Steam appdetails türleri — [Steam MECCHA](https://store.steampowered.com/app/4704690/); [Steam HtF](https://store.steampowered.com/app/4001890/)
- Etiket tek başına belirleyici görünmüyor. Ama Frog Sqwad'ın en çok oylanan olumsuz incelemesi tam olarak bunu söylüyor: "If it were advertised/tagged as early access I would have my review be positive" — [Steam topluluk](https://steamcommunity.com/app/3989960/negativereviews/?browsefilter=toprated&filterLanguage=english)

**Demo**
- BOMBANANA 6M+ demo oyuncusu, Next Fest #1 — [Game Developer](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-)
- Roadside Research demosu 903K tekil oyuncu — [GameDiscoverCo](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience)
- Shift At Midnight demosu yüz binlerce oyuncu ve CaseOh / Markiplier (arama özeti) — [FoxData](https://foxdata.com/en/blogs/shift-at-midnight-how-the-breakout-hit-dominated-the-steam-charts/)
- Worst Class Ever 300K+ demo oyuncusu iddia ediyor — [AccountShark](https://accountshark.net/blog/steam-next-fest-october-2026-most-played-demos-what-to-play-before-it-ends)
- Don't Panic! bunun tersine: "doesn't match the demo" — [Steam topluluk](https://steamcommunity.com/app/4187140/negativereviews/?browsefilter=toprated&filterLanguage=english)

**Doygunluk ve çürüme (Chris Zukowski, 30 Tem 2026)**
- "A genre doesn't get 'Saturated.' Instead the audience is 'Hungry.'"
- Friendslop nişinin toplam eşzamanlı oyuncusu: Lethal Company'de ~197K → R.E.P.O.'da ~281K → MECCHA CHAMELEON'da ~350K.
- Hitler nişin yaklaşık %50'sini alıyor (Content Warning ~%47, Chained Together ~%48, PEAK ~%50, RV There Yet ~%50), 3–9 ayda ~%10'a düşüyor.
- Mage Arena nişin yalnız %11,75'ini aldı ama ilk haftada ~624K kopya ve ~$3,7M net sattı.
- "As long as you present a funny fantasy, your controls, physics, collision detection don't have to be perfect."
- Kaynak: [How To Market A Game](https://howtomarketagame.com/2026/07/30/is-friendslop-saturated)

**Çürüme hızı (inceleme hızı ölçüsü).** Son tam haftanın inceleme sayısının ilk haftaya oranı:

| Grup | Oyun | Son hafta / ilk hafta | Not |
|---|---|---|---|
| Hit | BOMBANANA | %20,8 | 6. hafta |
| Hit | Gamble | %17,5 | 24. hafta |
| Hit | Big Walk | %13,4 | |
| Hit | How to Fish | %8,4 | 8. hafta |
| Hit | MECCHA | %6,0 | |
| Hit | Shift | %4,8 | |
| Hit | Machine Party | %4,0 | |
| Hit | Super Battle Golf | %3,8 | |
| Hit | YAPYAP | %2,4 | |
| Hit | Far Far West | %0,9 | |
| Flop | Crashout Crew | %1,0 | |
| Flop | Don't Panic | %1,1 | |
| Flop | Frog Sqwad | %1,7 | |
| Flop | WE ARE SO DEAD | %2,1 | |
| Flop | Airport Security Sucks | %3,4 | |
| Ters yön | Dub Together | %154 | büyüyor |

Kaynak: Steam haftalık histogramlar (ör. [4656000](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0), [3892270](https://store.steampowered.com/appreviewhistogram/3892270?l=english&review_score_preference=0), [5020310](https://store.steampowered.com/appreviewhistogram/5020310?l=english&review_score_preference=0))

**Güncellemeyle yeniden canlanma (SteamCharts aylık zirveleri)**
- PEAK: Temmuz 2026'da 24.784 → **Ağustos 2026'da 122.714** — [SteamCharts](https://steamcharts.com/app/3527290)
- R.E.P.O.: Nisan 55.540 → **Mayıs 2026'da 115.319** — [SteamCharts](https://steamcharts.com/app/3241660)
- RV There Yet?: Ağustos 5.626 → **Eylül 23.131** — [SteamCharts](https://steamcharts.com/app/3949040)
- Gamble With Your Friends: Ağustos 11.815 → **Eylül 24.666** — [SteamCharts](https://steamcharts.com/app/3892270)
- Super Battle Golf: Haziran 3.440 → **Temmuz 14.055** — [SteamCharts](https://steamcharts.com/app/4069520)
- Machine Party 1M kopyayı 2.0 couch co-op güncellemesiyle aştı (arama özeti) — [Niche Gamer](https://nichegamer.com/machine-party-celebrates-1-million-copies-sold-with-new-couch-co-op-update/)

**Ağ, güvenlik ve güven sorunları (ölüm nedenleri)**
- How to Fish: rastgele katılan oyuncunun maçı bozması (947 faydalı); özel oturumlar sonradan eklendi — [Steam topluluk](https://steamcommunity.com/app/4001890/negativereviews/?browsefilter=toprated&filterLanguage=english); [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- MECCHA: kötü amaçlı yazılımlı özel haritalar ve hileler — [Steam topluluk](https://steamcommunity.com/app/4704690/negativereviews/?browsefilter=toprated&filterLanguage=english)
- Scam With Your Friends: mikrofon ve ses kaydı skandalı — [Steam topluluk](https://steamcommunity.com/app/4954910/negativereviews/?browsefilter=toprated&filterLanguage=english)
- WE ARE SO DEAD: yalnız Steam arkadaşlarıyla oynanabiliyor, lobiye girememe — [Steam topluluk](https://steamcommunity.com/app/4796830/positivereviews/?browsefilter=toprated&filterLanguage=english)

### Inferences
Borsacı Paniği için somut çıkarımlar (kanıta dayalı ama doğrulanmamış tasarım önerileri):
1. **Fiyat:** $6.99–$7.99 liste fiyatı ve lansmanda ~%30–40 indirim, 2026 normuyla uyumlu.
2. **Lobi:** 2–4 oyunculu çekirdek, isteğe bağlı 6–8. Herkese açık lobi tarayıcısı, özel/davetli lobi ve kick lansmanda olmalı. Tek oyunculu mod korunmalı. "Tam N oyuncu" kısıtı ancak güçlü bir lobi tarayıcısıyla işe yarıyor.
3. **Tur süresi:** Mevcut ~3 dakikalık vardiya, Gamble'ın 5 dakikalık turlarına gelen "çok aceleci" şikâyetiyle karşılaştırılınca kısa kalabilir. Ayarlanabilir süre ya da sandbox / özel mod sunmak, How to Fish ve BOMBANANA eleştirilerine de cevap verir.
4. **İçerik:** 4 seviye + kural ekleme yapısı iyi bir temel. Ama hitler bile "4–5 saatte bitti / daha fazla modül" eleştirisi aldı. Prosedürel ya da "endless" bir borsa günü ve oyuncu yapımı senaryolar (Custom/Workshop) ömrü uzatır.
5. **Kanca:** Rol asimetrisi (BOMBANANA), paylaşılan risk (Gamble'da ortak hesap, How to Fish'te kumar) ve fizik kaosu (dosya imha, su bidonu) üçlüsü Borsacı Paniği'nin mevcut mekaniklerine doğal olarak oturuyor. "Sarı bölge" ekip içinde zıt teşvik yaratabilir: biri çökertmek ister, biri frenler.
6. **Dağıtım:** Demo + Next Fest (Şubat veya Haziran 2027) + yayıncı/klip, 2026 hitlerinin hepsinde var. Demo içeriği tam sürümle tutarlı olmalı (Don't Panic dersi).
7. **Tema rekabeti:** Screen Stocks (Oro, borsa), Office Chaos (stajyer, 8 dakikalık iş günü, Intern → CEO), Gopher It (stajyer) — ayrışma şart.

### Gaps
- Güncelleme ritmi (kaç günde bir yama veya büyük güncelleme) için sistematik veri toplanamadı. Sıçramaların nedeni doğrulanmadı.
- Oturum uzunluğunun (tur başına dakika) hit/flop farkına etkisini gösteren nicel bir çalışma bulunamadı.
- Hitlerin motor dağılımı (Unity / Unreal / Godot) hiçbir kaynakta yok. Unity 6 ile online co-op yapımı için emsal motor bilgisi eksik.
- GameDiscoverCo'nun How to Fish / BOMBANANA hakkındaki bültenleri ve Zukowski'nin lansman sonrası retention verileri bulunamadı.

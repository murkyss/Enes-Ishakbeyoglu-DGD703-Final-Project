# Borsacı Paniği'ni çevrimiçi oyuna çevirmek: çok oyunculu mekanik ve mod tasarımı

Kapsam: başarılı co-op, parti ve sosyal çıkarım oyunlarından kalıplar; her birinin Borsacı Paniği'ne karşılığı ve 3 kişilik Unity ekibi için yapım zorluğu (Düşük / Orta / Yüksek). Tek oyunculu bölüm fikirleri (88888 defteri, tedbir merdiveni, kravat, B-side vb.) önceki raporda (`reports/Borsacı Paniği seviye ve süreklilik.md`) var; burada tekrarlanmadı, yalnızca çok oyunculu karşılıkları ele alındı. Tarih: 26 Ekim 2026. Kod yalnızca okundu.

## 1. İletişim kısıtı ve asimetrik roller: roller nasıl bölünür, "sarı bantta kal" sayacı neden doğal bir koordinasyon bulmacası?

### Takeaway
2026'nın en taze kanıtı BOMBANANA!: tam 3 oyuncu, her birinde bilginin bir parçası, 1 milyon oyuncu (iki haftada) ve %96 olumlu. Borsacı Paniği'nin tek paylaşılan sayacı (düşüş hızı) bu kalıba hazır oturuyor: sayacı yalnızca bir kişi görsün, sabotajı başkaları yapsın. Sabotajlar üst üste toplandığı için "herkes aynı anda bassın" ilk denemede baskın getiriyor. Takım, kimin ne zaman basacağını konuşmak zorunda kalıyor.

### Cited Findings
- BOMBANANA! (Lefto Studio / TARK, 2 Eylül 2026): "No more, no less. Exactly three monkeys required." Kör maymun bombaya dokunur ama renk ve ekran göremez. Dilsiz maymun kılavuzu okur ama konuşamaz. Sağır maymun bombayı ve jestleri görür ama duyamaz. İletişim jest, işaret, emote çarkı, tokat ve muz fırlatmayla oluyor ("We don't impose any methods"). Engeller: elektrik kesintisi, görüş engeli, yüksek ses — [Steam sayfası](https://store.steampowered.com/app/4686980/)
- BOMBANANA! modları: 30 elle yapılmış bölümlük kampanya, prosedürel ve dalga tabanlı Endless, Custom (bomba zorluğu, süre, modül türü, tehlike, izin verilen hata sayısı) — [Steam](https://store.steampowered.com/app/4686980/), [Inven Global](https://www.invenglobal.com/articles/26215/bombanana-reaches-1-million-players-in-two-weeks)
- BOMBANANA! iki haftada 1.000.000 oyuncuya ve 300.000 yeni istek listesine ulaştı. Geliştirici: "The core mechanic is conveying individual information so teammates can use it." — [Inven Global](https://www.invenglobal.com/articles/26215/bombanana-reaches-1-million-players-in-two-weeks)
- Notebookcheck'e göre çıkışta 1.300'den fazla inceleme ve %96 olumlu vardı. Oyuncular oyunun yabancılarla da iyi çalıştığını söylüyor ama daha fazla içerik istiyor: 30 bölümü 4–5 saatte bitirmişler. Fiyat çelişkisi var: Notebookcheck normal fiyatı $7.99 veriyor, Steam sayfası şu an $3.99 gösteriyor — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html), [Steam](https://store.steampowered.com/app/4686980/)
- Keep Talking and Nobody Explodes 2014 Global Game Jam'de doğdu. Bombayı çözen kılavuzu göremiyor, uzmanlar da bombayı göremiyor. Bazı modüller sözlü iletişimi bilerek zorlaştırıyor (garip semboller, "sees"/"seas" gibi sesteş kelimeler). Hata sınırı aşılınca bomba patlıyor, hatalar sayacı da hızlandırıyor. Ars Technica modüller öğrenilince oyunun "chore-like rhythm"e girdiğini yazıyor. Mart 2016'ya kadar 200.000'den fazla sattı — [Wikipedia](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)
- Ben Kane'in GDC konuşması ("Designing Asymmetric Gameplay For Keep Talking and Nobody Explodes"): bulmacalar gerilim, hata ve dostluk doğursun diye tasarlanmış (yalnızca özet okunabildi, video ücretli) — [GDC Vault](https://gdcvault.com/play/1023113/Designing-Asymmetric-Gameplay-For-Keep)
- Kane'e göre ekip oyunculara "a reason ... to talk to each other" vermek istemiş. İki taraftan biri susarsa bir şeyler ciddi biçimde ters gidiyor demektir (arama özeti, tam metin okunmadı) — [Voices of VR #98](https://voicesofvr.com/?p=927)
- Eleştiri: P1 Meltdown tasarımcısı KTANE'de en az sevdiği şeyin asimetri olduğunu söylüyor, çünkü bir oyuncu sistemi kullanırken öteki "deliberately complicated" bir kitap okuyor. Kendi oyununda herkese hem kontrolleri hem talimatları vermiş — [Mechanics of Magic](https://mechanicsofmagic.com/2025/04/25/p1-meltdown/)
- Operation: Tango (Clever Plays): ajan fiziksel mekânda, hacker dijital ağda. Stüdyo bunu "two games in one" diye tanımlıyor, temel ilkesi de iki oyuncunun sürekli meşgul kalması. Bölünmüş ekran bilerek yok, çünkü "that would negate the fun of playing two totally separate roles". İncelemeler kısa ve tekrar oynanabilirliği düşük buldu — [PlayStation Blog](https://blog.playstation.com/?p=332097), [Wikipedia](https://en.wikipedia.org/wiki/Operation:_Tango), [OutNow](https://outnow.ch/en/Games/2021/Operation-Tango/Review/)
- We Were Here: iki oyuncu ayrı yerlerde, yalnızca telsizle konuşuyor. Telsiz tek yönlü bas-konuş: konuşurken gelen ses kesiliyor. Bir lamba karşı tarafın konuştuğunu gösteriyor, ama incelemeler aynı anda konuşmanın "a lot of unnecessary frustration" yarattığını yazıyor — [Wikipedia](https://en.wikipedia.org/wiki/We_Were_Here_(series)), [Room Escape Artist](https://roomescapeartist.com/2021/02/02/we-were-here-review/), [Checkpoint Gaming](https://checkpointgaming.net/reviews/2022/05/we-were-here-forever-review-two-the-victors/)
- Overcooked: erken sürümlerde tencerenin içi görünmüyordu, oyuncular sormak zorunda kalıp sinirleniyordu. Ekip ikon ekledi ve hazırlanmamış malzemeyi engelledi. Böylece iletişim gerekli kaldı ama hata cezası hafifledi — [Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Borsacı Paniği'nin sayısı (kod): hız = `m + surukleme − (botYukselis·botlar + odul)`. `sariAlt` 0,35, `kirmiziAlt` 1,5, `alarmSure` 5 sn, `botYukselis` 0,22 $/sn. Sabotaj etkileri: dosya 0,6, haber 1,0, damacana 2,4, tekme 0,25. `m` 8 sn yarılanmayla söner. Telefon `m`'yi 0,3 ile çarpıyor (45 sn bekleme), geri alım `m`'den 1,0 düşüyor (15 sn bekleme). Devre kesici: 8 sn, bölümde 1 hak — [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 15–65, 155), [Oyun.Etkilesim.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.Etkilesim.cs) (satır 173, 187)

### Inferences
**Sarı bant neden kendiliğinden bir koordinasyon bulmacası (koddaki sayılarla):**
- Bir sabotajın fiyata toplam etkisi yaklaşık etki × τ, burada τ = 8/ln2 ≈ 11,5 sn. Dosya ≈ 6,9 $, haber ≈ 11,5 $, damacana ≈ 27,7 $ düşürür. 180 sn'de botlar ≈ 40 $ yükseltir, yani toplam ≈ 140 $ düşüş gerekir. Bu da kabaca 12 "haber eşdeğeri" eder. Tek oyuncu bunu yapabiliyor. 3 oyuncunun kapasitesi bunun ~3 katı, yani asıl zorluk "yeterince yapmak"tan "aynı anda fazla yapmamak"a dönüşür.
- Tek damacana: 2,4 − 0,22 = 2,18 $/sn, yani hemen kırmızı. 1,5'in altına inmesi ≈ 3,9 sn sürer, 5 sn'lik alarmın hemen altında kalır (bilinçli bir sınır). **İki damacana birkaç saniye arayla:** m ≈ 4,8 ve kırmızıda ≈ 11,8 sn. Telefon ya da devre kesici yoksa baskın gelir. "İki kişi aynı anda damacana atarsa polis gelir" kuralı, ilk oyunda herkesin bir kez öğrendiği komik bir ders olur.
- İki haber ve bir dosya aynı anda: m = 2,6, yani kırmızıda ≈ 4,8 sn. Alarmın eşiğindesiniz. Takımın birinin "dur, bekle!" diye bağırması için ideal bir aralık.
- Frenler doğal bir "kurtarıcı" rolü yaratıyor: telefon 4,8'i 1,44'e indirir (sarıya döner), ama yalnızca çaldığında. Geri alımın 15 sn beklemesi var. Devre kesicinin tek hakkı takımın tek jokeri olur.

**Rol önerisi (2–4 oyuncu):**

| Rol | Görür | Yapar | Yapamaz | Kanıtlayan oyun |
|---|---|---|---|---|
| **Borsacı / Ekrancı** (masa başı) | Canlı fiyat ve hız ibresi yalnızca kendi masasındaki ekranda | Geri alım terminali, kırmızı telefon, takıma anons | Masadan uzaklaşınca sayacı göremez. Damacana taşıyamaz. | KTANE kılavuz/bomba ayrımı, Operation: Tango hacker |
| **Sahacı** (1–2 kişi) | Kaba gösterge: tavandaki alarm lambası (yeşil/sarı/kırmızı), sayı yok | Öğütücü, klavye yumruğu, damacana, öğütücü tamiri | Hızı sayı olarak göremez | BOMBANANA kör maymun |
| **Gözcü / Kapı** | Ayak sesi göstergesi, buzlu cam, koridor kamerası | Müfettişi oyalar (çay ikramı, soru), kaçak eşyayı saklar, oturma yeri kapar | Görüş alanındayken sabotaj yaparsa iki kat şüphe | Operation: Tango ajanı, We Were Here ayrık konum |

- 2 oyuncu: Borsacı ve Sahacı. Gözcünün işi mevcut uyarılara (AYAK SESLERİ) kalır. 3 oyuncu: üç rol, en dengeli ölçek (BOMBANANA'nın sayısı da bu). 4 oyuncu: iki Sahacı. "Aynı anda basmama" bulmacası en sert burada olur.
- Overcooked dersi: sayıyı tümden gizlemek sinir bozar. Sahacılara kaba bir renk lambası ve ofis sesinin perdesi kalsın (hız arttıkça teleks/tıkırtı hızlanır). Kesin sayı yalnızca Borsacıda olsun.
- P1 Meltdown eleştirisi ve Operation: Tango'nun "kısa" eleştirisi için: roller her bölüm başında dönsün (lobi ekranında rol çarkı). Böylece kimse sürekli "kitap okuyan" olmaz ve aynı bölüm üç farklı deneyim verir.
- Mevcut "Canlı borsa grafiği" katalog malzemesi (alınmazsa çağrı cihazında grafik yok, `Market.cs`) bu asimetrinin hazır bir parçası. Çevrimiçinde grafik yalnız Borsacının çağrı cihazında görünür.
- Dil sorunu: oyun yalnızca Türkçe. BOMBANANA'nın yabancılarla çalışması jest ve emote sayesinde. Basit bir "işaret" (ping) sistemi (bak + tuş: "BURAYA", "DUR", "ŞİMDİ", "MÜFETTİŞ") uluslararası Steam lobilerinde dil engelini azaltır.

**Mekanik kataloğu (bu bölüm):**

| Mekanik | Kanıt | Neden eğlenceli | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Bilgi asimetrisi (sayacı tek kişi görür) | KTANE, BOMBANANA | Konuşmayı zorunlu kılar, hata komik olur | Hız ibresi yalnızca Borsacı masasında, diğerlerinde renk lambası | **Düşük** (HUD'u role göre gizlemek; ekranlar zaten `Ekranlar.cs`'te) |
| Rol başına eylem kısıtı | BOMBANANA, Operation: Tango | Herkes vazgeçilmez | Borsacı damacana taşıyamaz, Sahacı terminali kullanamaz | **Düşük** (etkileşim kontrolüne rol filtresi) |
| Ping / işaret çarkı | BOMBANANA emote çarkı | Dil bağımsız iletişim | "DUR / ŞİMDİ / MÜFETTİŞ / BURAYA" | **Düşük–Orta** |
| Tek yönlü dahili hat (interkom) | We Were Here telsizi | Uzaktan konuşmanın bir bedeli olur | Sunucu odası ile masa arası 1999 interkomu. Yalnız bas-konuş ve müfettiş duyabilir (bkz. 2. bölüm). Uyarı: zorunlu yapmayın, We Were Here'deki sinir bozukluğu tekrarlanmasın. | **Orta** (ses kanalı yönlendirme) |
| Karartmada kör hareket | BOMBANANA kesintileri | Planı önceden yapmayı zorlar | Kesintide Borsacının ekranı da söner, takım 10 sn sayaçsız kalır | **Düşük** (kural zaten var) |
| Rol rotasyonu | P1 Meltdown eleştirisi, Operation: Tango'nun replay zayıflığı | Aynı bölüm üç kez farklı | Her vardiyada rol çarkı | **Düşük** |

### Gaps
- BOMBANANA'nın rol rotasyonu ve takım büyüklüğü/geliştirme süresi Steam sayfasında yazmıyor. Kaç oyuncunun yabancılarla oynadığına dair veri yok.
- KTANE GDC konuşmasının içeriği ücretli. Yalnız özete ve ikincil röportaja dayanıldı.
- Rol asimetrisinin 2 kişilik lobilerde sıkıcı olup olmadığına dair doğrudan oyuncu verisi bulunamadı.

## 2. Yakınlık sesi + fizik komedisi: komik anlar ve klipler nereden çıkıyor, müfettiş oyuncuları "duyabilse" ne olur?

### Takeaway
2023–2026'nın "friendslop" hitleri (Lethal Company, Content Warning, R.E.P.O., PEAK, Chained Together, How to Fish) aynı reçeteyi izliyor: düşük fiyat, 4–8 kişilik lobi, yakınlık sesi ve beceriksiz fizik. Komik anlar, oyunun sesi tehlikeye çevirmesinden doğuyor (Lethal Company'de sesini duyan canavar). Borsacı Paniği'nde müfettişin konuşmayı "duyması" bu kalıbın birebir karşılığı. Fizik senkronu ise ekip için en pahalı parça.

### Cited Findings
- Lethal Company (Zeekerss, Unity): 4 kişiye kadar co-op, oyun içi yakınlık sesi ve yakınlık yazışması. Ocak 2024 itibarıyla tahmini 10 milyondan fazla satış, Kasım 2023'te 100.000 eşzamanlı oyuncu. The Streamer Awards'ta "Stream Game of the Year" aldı — [Wikipedia](https://en.wikipedia.org/wiki/Lethal_Company)
- Lethal Company'de uzaktan konuşmanın tek yolu telsiz (walkie-talkie) — [Chantilly News](https://chantillynews.org/14045/arts-and-entertainment/lethal-company-sets-a-higher-standard-for-early-access-games), [Tampere Üni. PlayLab](https://www.tuni.fi/playlab/?p=15940)
- Lethal Company'deki Eyeless Dog oyuncunun sesini duyuyor. Takım arkadaşının telsizden gelen sesi de köpeği çekebiliyor (topluluk rehberleri) — [ItemLevel](https://itemlevel.net/lethal-company-what-does-the-eyeless-dog-hear-how-to-counter), [Prima Games](https://primagames.com/?p=209196)
- Lethal Company'nin ses için Dissonance VOIP ve ağ için Unity Netcode for GameObjects kullandığı oyun dosyalarından bildiriliyor (kullanıcı beyanı, resmî değil) — [Steam tartışması](https://steamcommunity.com/app/1966720/discussions/0/4364627964252165209)
- R.E.P.O. (Semiwork, Unity, Erken Erişim 26 Şubat 2025): en fazla 6 oyuncu. Değerli eşyaları fizikle taşıyorsunuz, dikkatsiz taşırsanız hasar alıp değer kaybediyorlar. Her bölümde kota var. Vice: "6-player chaos in the greatest way possible" — [Wikipedia](https://en.wikipedia.org/wiki/R.E.P.O.)
- R.E.P.O. tek oyunculu bir temizlik-korku oyunu olarak başladı ve çok oyunculuya döndü. Ekibin bir sözü: "Lasst es uns dieses Mal wenigstens schnell vermasseln" ("bu sefer bari hızlı batıralım") — [Mein-MMO](https://mein-mmo.de/schweden-steam-repo-hit-2025/)
- R.E.P.O. Photon PUN ve Photon Voice kullandı (Landfall önerisiyle). Semiwork: "As a team with no prior experience with multiplayer, this was a breeze to get set up", ama "Making all the physics feel smooth for clients was something we struggled with for a long time" ve "Next time, we would recommend using Fusion". Ses kalitesi "very important to create fun moments" (Photon'un tanıtım yazısı) — [Photon Blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)
- R.E.P.O. satış tahminleri çok farklı: 3,1 milyon (Gamalytic) ile 1,5 milyon (VG Insights) arası (Mart 2025), sonra 14,4 milyon kopya ve 113,6 milyon $ (Alinea). Semiwork resmî rakam açıklamadı — [WN Hub](https://wnhub.io/news/indie/item-47358), [Alinea](https://alineaanalytics.com/blog/steam_may_2025/)
- Content Warning (Landfall): 5 kişilik ekip Şubat–Nisan 2024'te, çoğunu Seul'deki şirket içi bir jam'de yaptı. Oyuncular canavarları kamerayla çekiyor, görüntüleri SpookTube'a yüklüyor, izlenme ve para canavarın tehlikesine göre ölçekleniyor. 3 günde izlenme kotası tutturuluyor. Videolar .webm olarak bilgisayara kaydedilebiliyor. 24 saatlik ücretsiz dağıtımla ~6,2 milyon (başka haberlerde 6,6 milyon) hesap aldı, ayrıca 1 milyondan fazla sattı — [Wikipedia](https://en.wikipedia.org/wiki/Content_Warning), [Neowin](https://www.neowin.net/news/content-warning-still-sold-1-million-copies-on-steam-after-it-gave-away-66-million-for-free/)
- PEAK (Landfall + Aggro Crab): Güney Kore'de bir aylık jam'de yapıldı (Şubat 2025), 16 Haziran 2025'te €7,49'a çıktı. Bir haftada 1 milyon, 9 günde 2 milyon sattı. DSOGaming başarıyı düşük fiyata ve YouTube/Twitch ilgisine bağlıyor. İlk yıldönümünde 20 milyon oyuncu (satış değil). Aggro Crab'den Caelan Pollock bunu "lightning in a bottle" diye niteliyor — [Landfall basın kiti](https://landfall.se/press-kits), [DSOGaming](https://www.dsogaming.com/?p=189060), [Vandal](https://vandal.elespanol.com/noticia/1350790901/peak-celebra-su-primer-aniversario-superando-los-20-millones-de-jugadores-y-confirma-su-enorme-exito-cooperativo/)
- Chained Together (Anegar Games, ilk oyun): dört karakter fizik zinciriyle bağlı. 85.638 eşzamanlı oyuncu zirvesi (Haziran 2024). Yayıncı Haziran 2026'da Steam'de 10 milyonun üzerinde satış açıkladı. The Streamer Awards ödülü var — [Game World Observer](https://gameworldobserver.com/2024/06/25/chained-together-85k-concurrent-players-launch-steam), [PressEngine](https://app.pressengine.net/newsdesk/bastion/stories/bycategory/chained+together)
- How to Fish (Dazed Games, 20 Ağustos 2026): fizikli co-op balıkçılık. İki günde 1 milyon oyuncu. $7,99, çıkış indirimiyle $4,95. Lobi 1.0.4 yamasıyla 4'ten 8'e çıktı. Zirve oyuncu sayısı: 23 Ağustos'ta 268.101, 25 Ağustos'ta 370.901 (aynı yükselişin iki ölçümü). Player.one: "At roughly $5, the conversation becomes much easier", "developers provide the systems, but players create many of the memorable moments themselves" — [Niche Gamer](https://nichegamer.com/how-to-fish-attracts-one-million-players-in-two-days/), [Player.one](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)
- Mage Arena: büyüler mikrofona söylenerek yapılıyor ("Fireball", "Freeze"). Yanlış telaffuz istenmeyen ve komik sonuçlar doğuruyor. Bir inceleme tanımanın Kuzey Amerika aksanına göre ayarlı olduğunu, başka aksanların dezavantajlı kaldığını söylüyor. $2,99, 5 günde 2.600 incelemede %92 olumlu — [Wikipedia](https://en.wikipedia.org/wiki/Mage_Arena), [Notebookcheck](https://www.notebookcheck.net/Shout-spells-into-your-mic-to-defeat-opponents-in-this-new-2-99-PvP-Steam-game-with-92-positive-rating-from-2-600-reviews-in-only-5-days.1071875.0.html), [VaporLens](https://vaporlens.app/app/3716600/mage_arena.md)
- Unity Vivox konumsal (3D) kanallar: ses mesafe ve bakış yönüyle söner. `AudibleDistance` varsayılan 32, `ConversationalDistance` varsayılan 1 — [Unity Docs](https://docs.unity.com/en-us/vivox-unity/developer-guide/channels/positional-channels)
- Dissonance'ın kendi ağı yok, Netcode for GameObjects dahil ağ sistemlerine entegrasyonla çalışıyor — [Dissonance Docs](https://dissonance.readthedocs.io/en/latest/Basics/Choosing-A-Network.html)
- Kodda eşyalar Rigidbody ile fırlatılıyor. Müfettişin görüşü ışın (raycast) denetimiyle hesaplanıyor. Müfettiş durumu tek bir oyuncuya göre yazılmış (`takip` modu "oyuncuya yürür") — [Oyun.Etkilesim.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.Etkilesim.cs), [Oyun.Mekan.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.Mekan.cs) (satır 400–413), [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 98–108)

### Inferences
- **"Müfettiş duyar" en yüksek getirili mekanik.** Lethal Company'deki sesini duyan köpeğin ofis karşılığı. Müfettiş yakınlık sesini duyar: konuşan oyuncunun sesi eşiği aşarsa müfettiş o yöne döner ve gerekirse "Ne konuşuyorsunuz orada?" diye yaklaşır. Kaçak eşya elde değilse şüphe yazmaz, sadece yaklaşır, yani bu bir gerilim yaratıcıdır, ceza değil. Klip anı: biri "ŞİMDİ AT!" diye bağırır, müfettiş kapıdan bakar, herkes susar. Karartmada fenerli müfettiş göremez ama duyar, yani fısıldaşma zorunlu olur. Yapım: ses SDK'larının hepsi konuşma seviyesi veriyor, eşik ve yön hesabı **Orta**.
- **Yakınlık sesi ve 1999 aletleri:** Uzaktaki takım arkadaşına ulaşmanın yolu masa telefonu/interkom (Lethal Company telsizinin karşılığı). Kırmızı telefon zaten var. Ama interkom hoparlöründen çıkan ses de müfettişe duyulur, Eyeless Dog telsiz riskinin aynısı. Yapım **Orta**.
- **Fizik komedisi, kendi ölçümüzde:** Kaygan damacana, sıkışan öğütücü, anahtarla vurma, oturulan sandalyeler zaten komik. Çok oyunculu karşılığı: damacana takım arkadaşının kafasına çarpar ve onu sersemletir, öğütücüye iki kişi aynı anda dosya tıkıştırır ve hemen sıkışır, tamir için biri öğütücüyü tutar öteki vurur. R.E.P.O.'daki "değer kaybeden eşya" kalıbı burada şöyle çalışır: gizli dosyayı yere düşürürsen sayfalar saçılır, müfettişin göreceği kaçak eşyaya dönüşür.
- **Fizik senkronu en pahalı kalem (R.E.P.O.'nun açık itirafı).** Ucuz yol: fırlatılan nesneleri yalnız host simüle etsin, istemciler interpolasyonla görsün. Damacana fırlatma serbest fizik yerine önceden hesaplı bir yay ve bir "çarpma olayı" olsun. Komedi korunur, senkron hatası azalır. Yalnız ekonomi senkronu ise **Düşük**: fiyat, `m`, ödül ve sayaçlar bir avuç float.
- **Kendiliğinden klip üretimi:** Content Warning kameranın kendisini oyun yaptı ve .webm dışa aktarımı verdi. Ucuz karşılığı: bölüm sonu gazetesinin yanında "Günün grafiği" (fiyat eğrisi, kırmızı anlar, kim neyi ne zaman yaptı) ve tek tuşla PNG kaydetme. Video kaydı **Yüksek**, grafik+manşet PNG'si **Düşük**.
- **Sesle komut (Mage Arena kalıbı):** "SAT!" diye bağırınca emir giden bir alım-satım salonu çok güçlü bir klip üretir. Ama Türkçe konuşma tanıma ve aksan sorunu (Mage Arena'daki NA aksanı şikâyeti) riskli ve pahalı. Yerine ses **yüksekliği** kullanılabilir: bağırdıkça emir büyür ama müfettiş duyar. Tanıma **Yüksek**, yükseklik **Orta**.
- **Fiyat ve lobi sinyali:** Bu kategorinin hitleri $3,99–7,99 bandında ve 4–8 oyunculu. How to Fish'in yorumu fiyatı arkadaşa önermenin sürtünmesiyle açıklıyor.

| Mekanik | Kanıt | Neden eğlenceli | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Yakınlık sesi (temel) | Lethal Company, R.E.P.O., Project Winter | Ayrılınca yalnızlık, bir araya gelince kaos | Ofiste mesafeye göre sönen ses | **Düşük–Orta** (Photon Voice / Vivox 3D / Dissonance) |
| Sesini duyan düşman | Lethal Company Eyeless Dog | "SHH!" anları, klip | Müfettiş konuşmayı duyar ve yönelir. Karartmada yalnız duyar. | **Orta** |
| Riskli uzak iletişim | LC telsizi, We Were Here | İletişimin bedeli olur | İnterkom veya masa telefonu, hoparlörü müfettişe duyulur | **Orta** |
| Beceriksiz fizik etkileşimi | R.E.P.O., Chained Together, How to Fish | Hatalar komik olur | Damacana çarpınca sersemletir. Öğütücüye iki kişi tıkıştırınca sıkışır. | **Orta–Yüksek** (fizik senkronu) |
| Kırılgan değerli eşya | R.E.P.O. değer kaybı | Taşıma bir beceriye dönüşür | Düşen gizli dosya saçılır, saçılan sayfa kaçak eşya sayılır | **Orta** |
| Oyun içi paylaşım çıktısı | Content Warning SpookTube + .webm | Oyuncu kendi reklamını yapar | Gazete manşeti ve fiyat eğrisi PNG'si, "en kırmızı an" | **Düşük** (PNG) / **Yüksek** (video) |

### Gaps
- Zeekerss'in yakınlık sesiyle ilgili birincil tasarım beyanı bulunamadı. Netcode/Dissonance bilgisi kullanıcı beyanı.
- PEAK'in oyuncu sayısı sınırı ve teknoloji yığını bu turda doğrulanmadı.
- How to Fish'in komik anlarını hangi somut mekaniklerin (ragdoll, arkadaşı fırlatma vb.) ürettiğini anlatan bir birincil kaynak açılamadı (GamingOnLinux yönlendirmesi takip edilmedi).
- Vivox, Photon Voice ve Dissonance'ın güncel fiyatları ve ücretsiz kotaları doğrulanmadı.

## 3. Sosyal çıkarım / hain: bir oyuncu gizlice SPK köstebeği ya da "sadık çalışan" olabilir mi? Gizli açık/uzun pozisyonlar işe yarar mı?

### Takeaway
Evet. Borsacı Paniği'nin ikili hata alanı (fazla sabotaj = baskın, az sabotaj = süre biter) hain için mükemmel bir örtü. Köstebek "fazla hevesli" görünerek kırmızıya iter ya da "fazla temkinli" görünerek frene basar. İkisi de masum bir hata gibi okunabilir. Dead of Winter'ın "bazen hain yoktur" kuralı 3 kişilik lobide bile paranoyayı canlı tutar. Gizli pozisyon kartları (kişisel hedef + takım hedefi) ise düşük maliyetli bir tekrar oynanabilirlik katmanı.

### Cited Findings
- Among Us: Innersloth'tan Marcus Bromander konsepti çocukluğundan beri oynadığı Mafia'dan aldı. Programcı Forest Willard'a göre ilk sürümde gemi "always in crisis while the crewmates attempted to hold it together" hâlindeydi ve hainler görevleri yanlış yaparak engelleyebiliyordu. Görevler geliştirme boyunca birkaç kez değişti — [Nintendo](https://nintendo.com/whatsnew/among-us-dev-recounts-how-the-game-took-flight), [Nintendo Everything](https://nintendoeverything.com/innersloth-reveals-how-among-us-changed-during-development-and-more/)
- Among Us Reactor Meltdown sabotajı: iki oyuncu iki ayrı parmak izi okuyucusuna aynı anda basmalı ("WAITING FOR SECOND USER"). Haritaya göre 30/45/60 sn süre var, çözülemezse hainler kazanır. Hainler bu sabotajla iki kişiyi yalnız bir kurbandan uzaklaştırıyor — [Among Us Wiki](https://among-us.fandom.com/wiki/Reactor_Meltdown), [Nerdschalk](https://nerdschalk.com/among-us-how-to-kill/)
- Lockdown Protocol (Mirage Creative Lab, Erken Erişim Temmuz 2024, 1.0 Kasım 2025): oyuncular görevleri birlikte ve zamanında bitirmeli, küçük bir "dissident" grubu ise yakalanmadan durdurmaya çalışıyor. Steam sayfası 1–16 oyuncu ve İngilizce incelemelerde %82 olumlu (9.512) diyor. Bazı kaynaklar 3–8 oyuncu yazıyor — [Steam](https://store.steampowered.com/app/2780980/), [Sportskeeda](https://www.sportskeeda.com/esports/is-worth-playing-lockdown-protocol-2025)
- Lockdown Protocol inceleme özetleri: yakınlık sesi "adds layers of paranoia". Herkes aynı yeteneklere sahip, kim hain belli değil. Görevler fizikseldir, hainler yalnız kalanı yakalar. Gerçek zamanlı dövüş var. Farklı odadaki sesleri ayıran bir ses özelliği eklenmiş (arama özetleri, tek tek doğrulanmadı) — [G2A](https://www.g2a.com/news/features/best-social-deduction-video-games/), [Sportskeeda](https://www.sportskeeda.com/esports/is-worth-playing-lockdown-protocol-2025)
- Project Winter (Other Ocean): 8 oyuncu, 2 gizli hain. Hainler zayıf başlıyor, zamanla güçleniyor, birbirlerini tanıyor ve özel kırmızı telsizle konuşuyor. Ryan Hale: oyun hayatta kalanların kaçmak için birbirine muhtaç olduğu biçimde kuruldu. Yakınlık sesi: uzaklaşan kişi yardım çağıramıyor — [PC Gamer](https://www.pcgamer.com/au/project-winter-is-a-multiplayer-co-op-survival-game-with-secret-murderers)
- Unfortunate Spacemen: canavar sıradan bir mürettebat gibi görünüyor, başkalarını taklit edip dönüşebiliyor. "The Thing, but in space", 16 oyuncuya kadar — [PCGamesN](https://www.pcgamesn.com/unfortunate-spacemen/unfortunate-spacemen-steam-early-access), [Steam](https://store.steampowered.com/app/408900/Unfortunate_Spacemen/)
- Liar's Bar (Türk stüdyosu Curve Animation, Unity, Erken Erişim 2 Ekim 2024): blöf ve Rus ruleti. Tahmini 2,2 milyon satış ve 13,3 milyon $ (üçüncü taraf, Temmuz 2026), 55.893 incelemede %90 olumlu. Gamestar 82.000'den fazla eşzamanlı oyuncu zirvesini let's play'lere ve TikTok kliplerine bağlıyor — [Wikipedia](https://en.wikipedia.org/wiki/Liar%27s_Bar), [Raijin](https://raijin.gg/app/3097560/Liars_Bar), [GameStar](https://www.gamestar.de/artikel/brisanter-steam-bestseller-liars-bar,3421558.html)
- Dead of Winter (masaüstü): takımın ortak hedefi var, her oyuncunun bir de gizli hedefi. Oyuncu ancak ikisini birlikte tamamlarsa kazanır. Destede oyuncu sayısının iki katı kadar gizli hedef ve bir hain kartı var, yani bazen hiç hain yok. Hain olduğundan şüphelenilen oyuncu oylamayla sürülebiliyor. Haksız yere sürülen oyuncu masumiyetini açıklayabiliyor — [Boardgaming.com](https://boardgaming.com/games/board-games/dead-of-winter-a-crossroads-game), [RulesPal](https://rulespal.com/dead-of-winter/rulebook)
- Borsacı Paniği'nde şüphe zaten bir sayaç: müfettiş kaçak eşya görürse 1, sabotaj görürse 2 şüphe yazar ve rapor için çıkışa koşar. 3 şüphe işlem yasağı demek — [README](C:/Users/baymf/Documents/borsaci-panigi/README.md)

### Inferences
**Mod: "Köstebek Vardiyası" (4–6 oyuncu, 3'te "belki köstebek").**
- **Köstebeğin hedefi** (biri seçilir): (a) Mali Polis baskını (5 sn kırmızı), (b) 3. şüphe, ya da (c) mesai biterken fiyat ≥ $X. Köstebek SPK'nın gizli elemanıdır ya da hisseyi kurtarmak isteyen sadık muhasebecidir.
- **Örtü:** Köstebeğin araçları takımınkiyle aynı (Lockdown'daki "herkes aynı yetenekte" kalıbı). Fazla sabotaj hevesli bir çaylak hatası, fazla fren temkin gibi görünür. Ayrıca bir gizli eylemi var: **ihbar hattı**. Bir telefondan müfettişi belirli bir odaya çağırabilir, ama arama kayıtları bölüm sonunda gazetede görünür. Among Us Reactor'ın karşılığı: **çift imzalı geri alım**. Büyük geri alım iki terminale aynı anda iki kişinin basmasını ister ("İKİNCİ İMZA BEKLENİYOR"). Köstebek bunu bahane edip birini yalnız bırakabilir ya da imzayı geciktirebilir.
- **Toplantı:** "Yönetim kurulu toplantısı" düğmesi. Fiyat donar ama mesai akar (devre kesici mantığı, kodda var). Oylamayla biri "kovulur". Kovulan masum çıkarsa takım bir ceza alır, örneğin süre ya da bir şüphe. Dead of Winter'daki gibi kovulanın masumiyeti açıklanabilir.
- **Project Winter'dan:** köstebek zayıf başlar, ilk 60 sn ihbar hattı kapalıdır. 5–6 kişide iki köstebek olabilir ve birbirlerini tanırlar.
- **3 kişilik lobi için:** Dead of Winter'ın "hain kartı destede bazen yok" kuralı. Köstebek ihtimali %50 olur. Kimse emin olamaz ve her kırmızı an "kim yaptı?" tartışması doğurur. Tam deduction modu için 4+ oyuncu gerekir, ama bu varyant 3 kişide de çalışır.

**Gizli pozisyonlar ("İçeriden Bilgi" kartları), tüm co-op modlara eklenebilir.**
- Her oyuncu vardiya başında gizli bir kart çeker. Örnekler: "Açığa satış: fiyat 1:30'dan önce $50'nin altına inerse +prim", "Opsiyon: 2:00'de fiyat $40–60 arasındaysa +prim", "Kendini koru: hiç şüphe yazdırmazsan +prim". Takım hedefi ($0, baskınsız) değişmez. Kişisel prim yalnızca takım kazanırsa geçer (Dead of Winter kuralı).
- Sonuç: farklı zamanlama istekleri müzakere doğurur ("bir dakika daha yavaş gidelim, benim opsiyonum var"), ama sarı bant gerilimini bozmaz, aksine bandın içindeki hıza "kimin hızı?" sorusunu ekler. Liar's Bar'ın Türk ekibinden çıkan başarısı, blöf ve masa sohbetinin Türk mizahıyla iyi eşleştiğini gösteren yakın bir emsal.
- Uyarı (çıkarım): kişisel ödül takım hedefinden bağımsız olursa oyuncular birbirini sabote eder ve co-op çöker. Dead of Winter'ın "ancak ikisi birlikte" kuralı bu yüzden önemli.

| Mekanik | Kanıt | Neden eğlenceli | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Gizli hain, aynı araçlar | Among Us, Lockdown Protocol | Her hata şüphe doğurur | SPK köstebeği: fazla sabotaj/fren örtüsü | **Orta** (rol atama, gizli bilgi, kazanma koşulları) |
| Belki hain | Dead of Winter | Küçük grupta da paranoya | %50 köstebek kartı | **Düşük** (köstebek modu varsa) |
| İki kişilik eşzamanlı onarım | Among Us Reactor | Koordinasyon, hain için fırsat | Çift imzalı geri alım | **Düşük–Orta** |
| Acil toplantı ve oylama | Among Us | Tartışma ve klip | Yönetim kurulu toplantısı, oylama | **Orta** (UI, oylama) |
| Hainler arası özel kanal | Project Winter kırmızı telsiz | Hain koordinasyonu | Köstebeklerin çağrı cihazı (pager) mesajı | **Orta** |
| Gizli kişisel hedef | Dead of Winter | Müzakere, tekrar oynanabilirlik | İçeriden bilgi / pozisyon kartları | **Düşük** |
| Taklitçi | Unfortunate Spacemen | Kimlik paranoyası | Önerilmez: model ve animasyon maliyeti, temayla zayıf bağ | **Yüksek** |

### Gaps
- Lockdown Protocol'ün hain mekaniklerinin ayrıntısı (görev bozma biçimleri) birincil kaynakla doğrulanamadı. Steam sayfası yüzeysel.
- Dread Hunger bu turda araştırılmadı.
- Among Us'ın neden işe yaradığına dair Innersloth'un kendi gerekçesi bulunamadı, yalnız köken bilgisi var.
- 3 kişilik sosyal çıkarım oyunlarının başarısına dair veri bulunamadı. "Belki hain" önerisi masaüstü emsale dayanan bir çıkarım.

## 4. Rekabet / versus: insan müfettiş (1v3), masaya oturarak saklanma, rakip ofis yarışları, "pompa vs boşalt" halat çekmesi

### Takeaway
En temaya uygun versus, bir insanın müfettişi oynaması. SpyParty'nin "insan, yapay zekâ gibi davranarak başka bir insanı kandırır" çekirdeği ile Prop Hunt'ın saklanması, oyunun mevcut "boş masaya otur" mekaniğine zaten yakın. "Boğa vs Ayı" halat çekmesi ise mevcut frenleri (telefon, geri alım, TV ödül haberi) karşı takımın silahına çevirerek neredeyse sıfır yeni içerikle yeni bir mod verir. İkisi de "çok hızlı = polis" kuralını korumalı.

### Cited Findings
- Dead by Daylight: bir Katil ve dört Hayatta Kalan. Hayatta kalanlar beş jeneratörü birlikte onarıp çıkış kapılarını açıyor, katil onları yakalıyor — [Wikipedia](https://en.wikipedia.org/wiki/Dead_by_Daylight), [GeekDad röportajı](https://geekdad.com/2019/10/interview-with-mathieu-cote-game-director-of-dead-by-daylight/)
- SpyParty (Chris Hecker): casus yapay zekâ misafirlerin arasında görev yapıyor (elçiye böcek yerleştirmek gibi). Keskin nişancının tek mermisi var. Hecker oyunu ters Turing testi olarak tanımlıyor: bir insan, başka bir insanı kandırmak için bilgisayar gibi davranıyor — [Wikipedia](https://en.wikipedia.org/wiki/SpyParty), [Game Developer](https://www.gamedeveloper.com/design/the-reasons-behind-i-spyparty-i-)
- Prop Hunt: bir takım eşyalara bürünüp saklanıyor, öteki arıyor. Garry's Mod'da popülerleşti, sonra Call of Duty, Fortnite ve Genshin Impact gibi resmî oyunlara mod olarak girdi (köken iddiaları çelişkili) — [Garry's Mod Wikipedia](https://en.wikipedia.org/wiki/Garry%27s_Mod), [Vice](https://vice.com/en/article/what-is-fortnite-prop-hunt)
- Overwatch 2 Push: simetrik haritanın ortasındaki robotu kontrol eden takım bariyeri karşı tarafa iter. Kontrol her an el değiştirebilir, basın bunu bir "tug-of-war" olarak anlattı. Bariyeri sona kadar iten anında kazanır, yoksa süre sonunda en çok iten kazanır — [Pro Game Guides](https://progameguides.com/overwatch/what-is-the-push-game-mode-in-overwatch-2-how-to-play-strategy-more/), [GameSpot](https://gamespot.com/articles/overwatch-2-push-mode-tips-best-heroes-and-more-strategies/1100-6508126/)
- Borsacı Paniği'nde oturma: müfettiş gelirken boş masaya oturulabiliyor. Oturuyorsan kısa bir tur atıp çıkıyor, ayaktaysan yarım dakika peşine düşüp hesap soruyor. Müfettiş cam bölmelerin ardını göremiyor, fenerle görüşü dar ve kısa — [README](C:/Users/baymf/Documents/borsaci-panigi/README.md), [Oyun.Oturma.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.Oturma.cs)
- Kodda klavye yazan meslektaş kolları var (`KlavyeKollari`). Ama yürüyen yapay zekâ çalışanlar yok, müfettişin yürüyüş klibi bile koddan atılıyor — [README](C:/Users/baymf/Documents/borsaci-panigi/README.md), [MufettisYuruyus.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/MufettisYuruyus.cs)

### Inferences
**Mod A: "Müfettiş Sensin" (1v2 / 1v3, asimetrik).**
- **İnsan müfettişin araçları:** buzlu camdan bakma (mevcut kapı camı), fener, güvenlik kamerası monitörü, **üst araması**. Oturan bir oyuncuyu aratınca elinde kaçak varsa 2 şüphe çıkar. Boşsa müfettiş 10 sn "özür diler" ve ceza alır (SpyParty'nin tek mermi baskısı).
- **Kazanma:** müfettiş 3 şüphe yazdırırsa ya da takım 5 sn kırmızıda kalırsa (baskın onun zaferi olur) kazanır. Takım baskınsız $0'a inerse kazanır. Böylece müfettiş kırmızıyı da bekler ve takımın "hızlı bitirelim" isteği riske dönüşür. Çekirdek gerilim simetrik biçimde korunur.
- **Saklanma (Prop Hunt'ın ofis hâli):** boş masa sayısı = oyuncu sayısı − 1. Müfettiş gelince sandalye kapmaca başlar, ayakta kalan şüpheli olur. Yapım **Düşük** (oturma kodu var, masa sayısını sınırlamak yeter).
- **SpyParty'nin tam karşılığı** (oyuncu yapay zekâ çalışan gibi davranır, müfettiş insanı ayırt eder) yürüyen ve iş yapan NPC çalışanlar ister. Animasyon ve yapay zekâ maliyetiyle **Yüksek, büyük içerik bütçesi**. Ucuz yarı adım: oyuncuların modeli NPC "meslektaş"la aynı olsun, müfettiş kimin oyuncu olduğunu buzlu camdan yalnız silüetle tahmin etsin.
- **Denge riski (çıkarım):** Dead by Daylight'ın 1v4'ü yıllarca dengelenen bir tür. Küçük ekip için 1v3'ü bir "parti modu" olarak sunun, rekabetçi sıralama vaat etmeyin.

**Mod B: "Boğa vs Ayı" (2v2 / 3v3, aynı hisse, aynı ofis).**
- Ayılar fiyatı mesai sonunda $0'a, Boğalar $100'ün üstüne çıkarmak ister.
- **Silahlar:** Ayılar mevcut sabotajları kullanır. Boğaların silahları mevcut frenler ve olaylar: kırmızı telefon, geri alım, TV'de "ödül aldı" haberi basmak (bugün otomatik olan olay elle tetiklenir), modemi geri takmak.
- **Polis iki taraf için de var:** |hız| 1,5'i 5 sn aşarsa SPK baskını gelir ve **son işlemi yapan takım** kaybeder (ya da şüphe yer). Yukarı yönde de bir "sarı bant" doğar: pompa da fazla hızlı olamaz.
- Overwatch Push gibi bir halat çekmesi, fiziksel kaosla birlikte: Boğa damacanayı saklar, Ayı modemi çeker.
- Yapım **Orta**. Yeni içerik neredeyse yok, asıl iş bölge kuralını iki yönlü yapmak ve atıf ("son işlemi kim yaptı").

**Mod C: "Rakip Holding" (2 takım, 2 ayrı ofis, yarış).**
- Her takım kendi şirketini batırır. Takımlar birbirine "uzaktan" etki eder: rakibe sahte "ödül" faksı gönderip fiyatını yükseltmek, rakip ofise SPK'yı ihbar edip müfettiş ziyareti göndermek gibi.
- Puyo/Tetris'teki "çöp gönderme" kalıbına benzer, ama bunun için kaynak açılmadı.
- Yapım **Orta**: iki sahne örneği ya da bölünmüş harita, olay iletimi.

| Mekanik | Kanıt | Neden eğlenceli | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| 1 avcı vs çok kaçan | Dead by Daylight | Güç asimetrisi, tek kişilik "kötü adam" rolü | İnsan müfettiş | **Orta** (müfettiş kontrolcüsü, ağ) |
| Tek atış suçlama | SpyParty | Yanlış suçlama pahalı, okuma oyunu | Üst araması: boş çıkarsa müfettişe ceza | **Düşük** |
| Saklanma, eşyaya bürünme | Prop Hunt | Komik saklanma anları | Sandalye kapmaca (boş masa = N−1) | **Düşük** |
| NPC'ler arasında gizlenme | SpyParty | Ters Turing testi | Yapay zekâ meslektaşlar | **Yüksek, büyük animasyon bütçesi** |
| Halat çekme, paylaşılan nesne | Overwatch 2 Push | El değiştiren kontrol | Boğa vs Ayı, aynı hisse | **Orta** |
| Uzaktan rakibe saldırı | (kaynak yok, çıkarım) | Yarış içinde etkileşim | Rakip holdinge sahte faks / ihbar | **Orta** |

### Gaps
- Dead by Daylight'ın 1v4'ü neden seçtiğine dair Behaviour'ın birincil açıklaması doğrulanamadı.
- Rakip ofis yarışı ("çöp gönderme") için kaynaklı bir 2024–26 emsali bulunmadı.
- Pompa vs boşalt temalı bir video oyunu emsali aranmadı ya da bulunamadı.

## 5. Co-op gerilim kalıpları: paylaşılan sayaç, iş dağıtımı, rol değiştirme; ideal lobi boyutu, tur süresi, oyuncu sayısıyla zorluk

### Takeaway
Overcooked'un iki kuralı doğrudan uygulanabilir: her an oyuncudan fazla iş olsun, tur ortasında kural değişsin. Ayrıca can yerine süre limiti konmalı. Lobi boyutu için kanıt 3–4'ü işaret ediyor (BOMBANANA tam 3, Lethal Company, Content Warning ve Chained Together 4, R.E.P.O. 6). Borsacı Paniği'nin 180 sn'lik turu bu türün kısa tur ritmine uyuyor. Zorluk oyuncu sayısıyla mutlaka ölçeklenmeli. Lethal Company'nin ölçeklenmeyen kotası soloda en çok şikâyet edilen nokta.

### Cited Findings
- Overcooked: ekip "much more focused on how a team works together rather than simply adding more players" bir oyun istedi. Oyuncular baskı yoksa sabit rollere yerleşip "performing the same action on repeat" ile bölümü geçiyordu. Çözüm: "there were generally always more actions to perform than players available". Tur ortası kural değişimi "a defining moment" oldu: "players were having to really concentrate on what every member of the team was doing". Can sistemi "constantly failing" hissi verdi, yerine süre limiti kondu. Bazı bölümler malzemeyi "3 or 4 players" arasında aktarmayı istiyor — [Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Lethal Company kotası: kota tutturulunca "another three-day cycle with a higher profit goal" başlıyor. Tutturulamazsa oyuncular uzaya atılıyor — [Wikipedia](https://en.wikipedia.org/wiki/Lethal_Company)
- Lethal Company kotası oyuncu sayısıyla ölçeklenmiyor: soloda dört kişinin işini tek kişi yapıyor. Düşmanlar da ölçeklenmiyor. Topluluk önerisi kişi başına %25 kota. Oyuncular arasında solonun "daha zor" olup olmadığı tartışmalı — [Siliconera](https://www.siliconera.com/can-you-play-lethal-company-solo/), [Steam tartışması](https://steamcommunity.com/app/1966720/discussions/0/4034728215969312383)
- PlateUp! 1–4 oyuncu. Az oyuncuya para bonusu verdiği söyleniyor. Müşteri sayısının oyuncu sayısıyla nasıl ölçeklendiği doğrulanamadı — [Wikipedia](https://en.wikipedia.org/wiki/PlateUp!), [Lyndhurst Lighthouse](https://lighthouse.lyndhurstschools.net/2024/06/02/plateup-serves-up-fun-for-friends-and-family/)
- Lobi boyutları: BOMBANANA tam 3, Lethal Company en fazla 4, Content Warning en fazla 4, Chained Together 4 karakter, R.E.P.O. en fazla 6, How to Fish 4'ten 8'e çıktı, Project Winter 8, Lockdown Protocol 3–8 ya da 16 (kaynaklar çelişiyor) — [BOMBANANA Steam](https://store.steampowered.com/app/4686980/), [Lethal Company](https://en.wikipedia.org/wiki/Lethal_Company), [Content Warning](https://en.wikipedia.org/wiki/Content_Warning), [Chained Together](https://gameworldobserver.com/2024/06/25/chained-together-85k-concurrent-players-launch-steam), [R.E.P.O.](https://en.wikipedia.org/wiki/R.E.P.O.), [How to Fish](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910), [Project Winter](https://www.pcgamer.com/au/project-winter-is-a-multiplayer-co-op-survival-game-with-secret-murderers), [Lockdown Protocol](https://store.steampowered.com/app/2780980/)
- KTANE'de hata sınırı ve süre seviyeye göre değişiyor, hatalar sayacı hızlandırıyor — [Wikipedia](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)
- Kod yapısı: tek `Oyun : MonoBehaviour` ve statik `Oyun.O`. Tek bir `CharacterController oyuncu`. Durum nesnesinde tek oyunculu alanlar var (`elde`, `oturuyor`, `fener`, `hedef`). Ekonomi birkaç float'tan ibaret (`fiyat`, `m`, `odul`, sayaçlar). Pakette netcode yok — [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 114–180), [Packages/manifest.json](C:/Users/baymf/Documents/borsaci-panigi/Packages/manifest.json)
- Ağ seçenekleri: Netcode for GameObjects farklı taşıma katmanlarıyla çalışıyor — [Unity GitHub](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects). Photon PUN deneyimsiz bir ekipte hızlı kuruldu ama fizik için "not providing much ... out-of-the-box" — [Photon Blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)

### Inferences
**Paylaşılan sayaç kalıpları (Borsacı Paniği'ne özgü):**
- **"Oyuncudan fazla iş" (Overcooked):** Her an en az N+1 iş açık olsun: dosya doğdu, telefon çalıyor, öğütücü sıkıştı, müfettiş geliyor, damacana geldi. Kodda dosya üretimi (`dosyaAralik` 5 sn, `dosyaMax` 4) ve damacana gelişi (`damacanaGelis` 18 sn) ayarlı. Oyuncu sayısıyla çarpılmaları yeterli.
- **"Sırayla bas" kuralı:** Bölüm 1 bunun öğreticisi olmalı (bkz. 8. bölüm). Takım bir "sabotaj sırası" kurduğunda oyun ustalığa döner.
- **Tur ortası kural değişimi:** Modem kopması, planlı kesinti, devriye ve ödül haberi zaten bu işi görüyor. Çok oyunculuda bunlar "herkes dursun" anlarına dönüşür.
- **Süre limiti, can yok:** Oyunun yapısı zaten böyle (180 sn, 3 şüphe). Overcooked'un "constantly failing" dersi için baskın ani bitiş yerine gazete manşetiyle komik bir sonla bitmeli. Bu zaten var.

**Oyuncu sayısıyla ölçek (öneri, test edilmeli):**
- Fiyat $100 kalsın (ikonik). Ölçeklenecek parametreler `Ayarlar`'da hazır: `botYukselis` (örn. 0,22 → 0,22 + 0,2·(N−1)), `odulEtki` / `odulAralik` (daha sık pompa), `mufettisAralik` (daha sık bakış), `dosyaMax` ve `damacanaGelis` (daha çok malzeme). Sarı bandın genişliği sabit kalsın, çekirdek bu çünkü.
- Solo değerleri bugünkü tek oyunculu ayarlar olarak kalsın. Lethal Company'nin solo şikâyetinden kaçınılmış olur.
- Yıldız 2 (sarıda %65) çok oyunculuda daha zor olacak (çakışan sabotajlar). Bunu "takım sarı yüzdesi" olarak gösterin, kimin kırmızıya ittiğini sonuç ekranında listeleyin (komik suçlama anı).

**Lobi ve tur:**
- **İdeal 3**, destek 2–4. Roller 3'e göre tasarlanmalı. 4. oyuncu ikinci Sahacı ya da müfettiş modunda müfettiş olur. 5–6 kişi yalnız Köstebek modunda.
- **Tur 150–180 sn** (mevcut). Bir oturum = 4 şirket ≈ 12–15 dk ve toplantı/menü arası. "Bir tur daha" ritmi için ideal.

**Ortak altyapı maliyeti (her şeyin önkoşulu):**
- **Ekonomi ve olaylar (Düşük–Orta):** Host-yetkili simülasyon kurulur, istemci sabotaj/fren olaylarını RPC ile gönderir, host `m`'yi değiştirip saniyede ~10 kez fiyat/hız/sayaç yayınlar.
- **Oyuncu başına durum (Orta):** `elde`, `oturuyor`, `fener`, `hedef` diziye dönmeli. Müfettişin takip ve görüş hedefi "en yakın / gören" oyuncu olmalı. `Oyun.O` statik tekilliği host ve istemci için ayrılmalı.
- **Fiziksel eşyalar (Orta–Yüksek):** Damacana ve dosyalar Rigidbody. R.E.P.O. bunun en uzun süren iş olduğunu söylüyor. Önerilen kısayol: host simülasyonu + sahiplik devri, ya da fırlatmayı yay + çarpma olayına indirgemek.
- **Ses (Düşük–Orta):** Photon Voice, Vivox 3D kanalları ya da Dissonance.
- **Lobi/eşleşme (Orta):** Steam arkadaş daveti, kod ile katılım.
- **Yığın seçimi:** Unity 6'da Netcode for GameObjects ile Dissonance ya da Vivox (Lethal Company emsali, kullanıcı beyanı) veya Photon (R.E.P.O. emsali, fizik için Fusion önerisi). Seçim bu notun kapsamı dışında, ama iki emsal de deneyimsiz ve küçük ekiplerden geliyor.

| Mekanik | Kanıt | Neden eğlenceli | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Oyuncudan fazla iş | Overcooked | Rol rehaveti kırılır | Dosya, damacana ve olay sıklığını N ile ölçeklemek | **Düşük** (ayar) |
| Tur ortası kural değişimi | Overcooked | Takım birbirini izler | Modem / kesinti / devriye = "herkes dursun" anı | **Düşük** (mevcut) |
| Süre limiti, can yok | Overcooked | Başarısızlık hissi azalır | 180 sn + komik gazete sonu | **Düşük** (mevcut) |
| Artan kota döngüsü | Lethal Company | Bir tur daha | Kriz Masası endless (bkz. 9. bölüm) | **Düşük–Orta** |
| Oyuncu sayısıyla ölçek | LC solo şikâyeti | Adil zorluk | `botYukselis`, `odulAralik`, `mufettisAralik` ∝ N | **Düşük** |
| Takım istatistiği / suçlama ekranı | (çıkarım) | Sonrası sohbeti | "Kırmızıya en çok iten: Ahmet" | **Düşük** |

### Gaps
- PlateUp!'ın ve Overcooked'un oyuncu sayısıyla ölçek formülleri birincil kaynakla doğrulanamadı.
- 2 kişilik ile 4 kişilik co-op'un tutundurma (retention) farkına dair veri bulunamadı.
- Steamworks / Facepunch taşıma katmanının maliyeti ve kurulum süresi bu turda araştırılmadı.

## 6. Tekrar oynanabilirlik ve ilerleme: oyuncuların sevdiği ve sevmediği (kozmetik, kilit, koşu bazlı değiştiriciler, günlük tohum, sonsuz kriz modu, kotalar)

### Takeaway
Çok oyunculu hitlerin tekrar oynanabilirliği güç ilerlemesinden değil, artan kotadan (Lethal Company, Content Warning), prosedürel ya da Endless modlardan (BOMBANANA) ve başarımla kazanılan kozmetiklerden (PEAK rozetleri) geliyor. Önceki rapordaki bulgu da (meta-ilerleme alay konusu) bunu destekliyor. Çok oyunculuda kozmetik daha değerli, çünkü başkaları görüyor. Kalıcı güç ise arkadaşlar arasında seviye farkı yaratıyor. Oyunun mevcut kalıcı kataloğu ("Bahamalar hesabı": grafik, ayna, kırmızı hat, sigorta) çevrimiçinde vardiya başı seçilen bir takım teçhizatına çevrilmeli.

### Cited Findings
- PEAK: her rozetin bir kozmetik ödülü var, rozetler karakterin kuşağında görünüyor ("Every badge has an associated reward cosmetic item"). Kozmetikler mağazadan alınmıyor, başarıyla kazanılıyor. Rozetler tek eylemden "bir seferde şu görev"e ve co-op'a kadar uzanıyor — [PEAK Wiki](https://peak.wiki.gg/wiki/Badge), [Mobalytics](https://mobalytics.gg/gamebase/guides/peak-final-ascent-all-badges-cosmetics)
- R.E.P.O.: bölümler arasında Service Station'da kalıcı yükseltme, silah ve araç alınıyor. 0.4.0 güncellemesi (Mayıs 2026) kozmetik sistemi ekledi — [Wikipedia](https://en.wikipedia.org/wiki/R.E.P.O.)
- Content Warning: 3 günde izlenme kotası var. Tutturulamazsa ilerleme sıfırlanıyor, ekipman ve para kaybediliyor — [Wikipedia](https://en.wikipedia.org/wiki/Content_Warning)
- Lethal Company: artan kota ve 3 günlük döngü, gemi mobilyaları gizli bir "şans" değerini etkiliyor — [Wikipedia](https://en.wikipedia.org/wiki/Lethal_Company)
- BOMBANANA: 30 bölümlük kampanya 4–5 saatte bitiyor ve oyuncular daha fazla içerik istiyor. Endless prosedürel, Custom ayarlanabilir — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html), [Steam](https://store.steampowered.com/app/4686980/)
- KTANE: modüller öğrenilince "chore-like rhythm" — [Wikipedia](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)
- Oyunda kalıcı bir meta-ilerleme zaten var: "Bahamalar hesabı ve kataloğu". Her şirkette ilk kez kazanılan yıldız komisyon getiriyor (300/200/300). Katalogdan alınan malzeme kalıcı ve sonraki bütün şirketlerde işe yarıyor (PlayerPrefs): Canlı borsa grafiği (300; alınmazsa çağrı cihazında grafik görünmüyor), Koridor aynası (500; ayak sesleri 2 sn önce duyuluyor), Kırmızı hat (400; telefon beklemesi 45 yerine 30 sn), Yedek sigorta (600; her şirkette +1 devre kesici hakkı) — [Market.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Market.cs) (satır 6–27, 100–107), [Hud.Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Hud.Oyun.cs) (satır 203), [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 458)
- Önceki rapordan (tekrar değil, bağlam): meta-ilerleme esprisi 14.486 beğeni aldı. Lethal Company topluluğu "same interior… samey" diyor ve mod içeriğini "horrendously imbalanced" buluyor — [rapor](C:/Users/baymf/Documents/borsaci-panigi/reports/Borsacı%20Paniği%20seviye%20ve%20süreklilik.md), [X](https://x.com/BluebriarArts/status/2016289414935421112), [Reddit](https://www.reddit.com/r/Games/comments/1c3bi35/comment/kzg564o/)

### Inferences
- **Kozmetik = başarım (PEAK modeli):** kravat, takım elbise, kol düğmesi, masa üstü süsü (Çorap Köpek peluşu), telefon zil sesi. Her biri bir "rozet"e bağlı: "Hiç kırmızı görmeden batır", "Müfettiş 3 kez yanından geçti, görmedi", "Damacanayla iki sunucu birden". Yapım **Düşük–Orta**: renk ya da doku değişimi düşük, yeni model orta. Çok oyunculuda kozmetiğin sosyal değeri var, takım arkadaşları görüyor.
- **Kalıcı güç yükseltmesinden kaçının.** Arkadaş grubunda yeni gelen ile eski oyuncu arasında fark yaratır, sarı bant hassasiyetini de bozar (önceki rapor). R.E.P.O. bunu yapıyor ama tek bir kaydın içinde ve sıfırlanan koşu düzeninde.
- **Mevcut Bahamalar kataloğu çevrimiçinde ne olur?** Dört kalıcı malzeme (grafik, ayna, kırmızı hat, sigorta) tek oyunculu kayıtta güç ilerlemesidir ve çevrimiçinde iki sorun çıkarır: kimin kaydı geçerli, yeni oyuncu dezavantajlı mı? Önerilen çözüm, katalogu çevrimiçinde **takım teçhizatı**na çevirmek. Her vardiya başında takım ortak bir "Bahamalar bütçesi"yle (kayıttan bağımsız, sabit) malzeme seçer ya da her oyuncu bir malzeme getirir. Bu, rollere de bağlanır: "Canlı borsa grafiği" Borsacının aracı, "Koridor aynası" Gözcünün, "Kırmızı hat" ve "Yedek sigorta" takım jokeri olur. Tek oyunculu kayıt değişmez. Yapım **Düşük–Orta** (`Market.Sahip` okumaları oturum seçimine yönlendirilir).
- **Koşu bazlı değiştiriciler (yalnız o vardiya):** Lethal Company'nin kota döngüsü, Borsacı Paniği'nin şirket zinciriyle birleşebilir: "Kriz Masası" (bkz. 9. bölüm). Her şirketten sonra takım ortak bir "yönetim kararı" seçer, örneğin "Telefon 30 sn'de bir çalsın ama müfettiş 2 kat sık baksın". Takım oylaması kendiliğinden bir sosyal an yaratır.
- **Günlük tohum:** Herkese aynı olay sırası. Önceki rapor jam için çevrimiçi sıralamayı önermemişti. Steam sürümünde arkadaş listesi skoru düşük maliyetle eklenebilir (Steam Leaderboards, doğrulanmadı).
- **KTANE yorgunluğuna karşı:** BOMBANANA gibi Custom mod ekleyin. `Ayarlar` zaten tüm sayıları taşıyor, bunları lobi ekranına açmak ucuz. Oyuncular kendi "Kara Pazartesi"lerini kurar.

| Mekanik | Kanıt | Sevilir mi? | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Başarımla kozmetik | PEAK rozetleri | Evet | Kravat/takım rozetleri | **Düşük–Orta** |
| Artan kota döngüsü | Lethal Company, Content Warning | Evet ("bir tur daha") | Kriz Masası | **Düşük–Orta** |
| Endless + Custom | BOMBANANA | Evet | Sonsuz vardiya + `Ayarlar` lobi menüsü | **Düşük** |
| Kalıcı güç yükseltmesi | R.E.P.O. (kayıt içi) | Tartışmalı, meta-ilerleme alay konusu | Önerilmez | — |
| Takım oylamalı değiştirici | (çıkarım; PlateUp kartları önceki raporda) | Belirsiz | Yönetim kurulu kararı | **Düşük** |

### Gaps
- PEAK rozetlerinin oyun gücü verip vermediği doğrudan doğrulanmadı (kaynaklar yalnız kozmetikten söz ediyor).
- Co-op'ta seviye farkı şikâyetine dair doğrudan bir kaynak bu turda açılmadı. Bu madde çıkarım.
- Steam Leaderboards maliyeti ve kullanımı doğrulanmadı.

## 7. Yayıncı / Twitch özellikleri: sohbetle tetiklenen olaylar, izleyici oylaması; kim yaptı, viralliğe yardımcı oldu mu?

### Takeaway
Bu türün viralliği doğrudan Twitch entegrasyonundan çok yayında iyi görünen oyun anlarından geliyor. Lethal Company ve Chained Together Streamer Awards aldı, PEAK ve Liar's Bar'ın yükselişi yayın ve kliplere bağlanıyor. Entegrasyonun kendisi için kanıt zayıf. Ucuz ve temaya uygun bir sürüm şu: sohbet "küçük yatırımcılar" olur ve 30 sn'lik oylamalarla TV haberini ya da panik satışı seçer. Bu kararlar doğrudan sarı banda dokunduğu için yayıncıya dram üretir.

### Cited Findings
- Jackbox: oyunların çoğunda 10.000'e kadar izleyici oynayabiliyor. Oyunu yalnız bir kişinin alması yetiyor. İzleyici oylarıyla sonucu etkiliyor. Yayın gecikmesi için "extended timers" öneriliyor. Twitch Audience Kit eklentisi izleyicinin ayrı tarayıcı açmadan katılmasını sağlıyor — [Jackbox Streamer Guide](https://jackboxgames.com/the-jackbox-party-pack-5-streamers-guide/), [PlayStation Blog](https://blog.playstation.com/?p=158077), [GameSpot](https://gamespot.com/articles/the-jackbox-audience-kit-for-twitch-makes-it-easier-for-audiences-to-join-in/1100-6485516/)
- Warhammer: Vermintide 2: "Every 30, 60, or 90 seconds Chat can vote on what happens in the game" — [Twitch Blog](https://blog.twitch.com/en/2019/03/08/a-twitch-integration-lets-the-viewers-call-the-shots-b5eae972d3ef/)
- Party Hard (tinyBuild, 2016): sohbet 1/2/3 yazarak olaylara oy veriyor ve oy verdikçe yayıncıya karşı iyi ya da kötü etkiler için puan kazanıyor — [tinyBuild](https://www.tinybuild.com/single-post/2016/11/08/how-to-use-party-hards-new-twitch-integration)
- Eleştiri: Twitch Plays Pokémon sonrası entegrasyonlar izleyiciyi oyuncudan çok "influencers (griefers, really)" yaptı. Dead Nation ve Daylight erken örnekler — [Kill Screen](https://www.killscreen.com/was-twitch-plays-pokemon-anomaly-or-way-future/)
- Bir oyuncuya göre sohbet entegrasyonu 10 kişiden kalabalık sohbetlerde çalışıyor, 1–3 kişide çalışmıyor. Crowd Control 175'ten fazla oyunu destekleyen bir ara katman. Kendi pazarlama metnindeki performans iddiası satıcı beyanı — [Steam (Dead Cells)](https://steamcommunity.com/app/588650/discussions/0/3500920839586292192), [Two Average Gamers](https://www.twoaveragegamers.com/best-twitch-integration-games-in-2026-let-your-chat-ruin-your-life/), [Crowd Control](https://crowdcontrol.live/developers)
- Unity'de Twitch sohbet oyunu yapmak için adım adım bir öğretici var (IRC okuma) — [Kodeco](https://kodeco.com/24373608-how-to-create-a-twitch-chat-game-with-unity/page/4?page=1)
- Yayın kaynaklı yükselişler: Lethal Company "Stream Game of the Year" (Streamer Awards), Chained Together Streamer Awards ödülü ve "perfect for streamers and viral clips" yorumu, PEAK'te YouTube/Twitch ilgisi, Liar's Bar'da let's play ve TikTok klipleri, Content Warning'de büyük yayıncılar ve ücretsiz dağıtım — [Lethal Company](https://en.wikipedia.org/wiki/Lethal_Company), [Game World Observer](https://gameworldobserver.com/2024/06/25/chained-together-85k-concurrent-players-launch-steam), [DSOGaming](https://www.dsogaming.com/?p=189060), [GameStar](https://www.gamestar.de/artikel/brisanter-steam-bestseller-liars-bar,3421558.html), [Neowin](https://www.neowin.net/news/content-warning-still-sold-1-million-copies-on-steam-after-it-gave-away-66-million-for-free/)

### Inferences
- **"Küçük Yatırımcı Forumu" (Twitch sohbeti):** Her 30–45 sn'de bir oylama açılır (Vermintide aralığı, yayın gecikmesi için Jackbox'ın uzun süre önerisi):
  - "!1 Ödül haberi" fiyatı pompalar.
  - "!2 Panik satış" `m`'ye +0,8 ekler.
  - "!3 SPK'ya ihbar" müfettişi erken çağırır.
  - "!4 Sessizlik" hiçbir şey olmaz.
  Sohbetin seçimi doğrudan sarı banda vurur. Panik satış takımı kırmızıya itebilir, ödül haberi yeşilde bırakabilir. Kill Screen'in "griefer" eleştirisi burada bir özelliğe dönüşür: sohbet, yayıncının en büyük düşmanı olan "piyasa"yı oynar. Yapım **Düşük–Orta** (IRC okuma, sayaç, TV ekranında oy grafiği).
- **Küçük yayıncı sorunu (1–3 izleyici):** Oylamaya katılım eşiğinin altında kalırsa oyun normal rastgele olaylara döner.
- **Yayıncı modu:** Oda kodunu gizle (Jackbox), lisanslı müzik yok (müzik zaten koddan sentezleniyor), büyük okunur fiyat grafiği, gazete manşeti ekran görüntüsü. Yapım **Düşük**.
- **Önemli çıkarım:** Bu kategorideki viralliğin ana motoru entegrasyon değil, oyun anının kendisi: kırmızı alarm, polis baskını, müfettişin "duyması", sandalye kapmaca. Entegrasyon ikinci sırada kalmalı.

| Mekanik | Kanıt | Viralliğe katkı | Borsacı Paniği karşılığı | Zorluk |
|---|---|---|---|---|
| Sohbet oylaması (aralıklı) | Vermintide 2, Party Hard | Kanıt zayıf, yayıncıyı meşgul eder | Küçük yatırımcı forumu: TV haberi, panik satış, ihbar | **Düşük–Orta** |
| İzleyici seyirci modu | Jackbox (10.000) | Parti oyunlarında güçlü | Sohbet bölüm sonu "gazete manşeti"ni oylar | **Düşük** |
| Ara katman entegrasyonu | Crowd Control (175+ oyun) | Satıcı iddiası | Sonra düşünülebilir | **Orta** (SDK) |
| Yayın dostu an tasarımı | LC, Chained Together, PEAK, Liar's Bar | Güçlü (ödüller, klipler) | Alarm, baskın, "duydu!" | (mevcut ve ses işi) |

### Gaps
- Twitch entegrasyonunun satışa ya da viralliğe etkisini ölçen bağımsız bir veri bulunamadı. Choice Chamber ve Dispatch örnekleri doğrulanamadı.
- Türkçe yayıncı ekosisteminde (Kick/Twitch) bu tür oyunların performansına dair veri bu turda aranmadı.

## 8. Mevcut 4 bölüm çevrimiçi oynanınca nasıl değişir? (bölüm bölüm; modem kopması, planlı kesinti ve devriye birer koordinasyon anına nasıl döner?)

### Takeaway
Her bölümün tek kuralı çok oyunculuda bir "herkes dursun / şimdi herkes" anına dönüşüyor.
- **Modem kopması:** fren yokken itme gelir, yani "eller yukarı".
- **Planlı kesinti:** sayacın da kör olduğu 10 saniyelik planlı bir saldırı penceresi.
- **Devriye:** bir kişinin müfettişi oyalayıp diğerlerinin arkasından iş yaptığı klasik soygun dikkat dağıtması.
Yeni sanat gerekmez. Değişen şey rol, ölçek ve iletişim kuralları.

### Cited Findings
- Bölüm kuralları (kod): modem `modemAralik` 24–34 sn'de bir, `modemSure` 5 sn kopar. Koparken botlar ve terminal susar, hisse `modemPanik` 0,35 $/sn ile kayar. Fişi elle çekme beklemesi 15 sn. Planlı kesinti `kesintiZamanlari` {55, 115} sn'de, 10 sn sürer, karanlıkta hisse 0,5 $/sn kayar. Devriye: `devriyeHiz` 1,6 m/sn, `devriyeGorus` 7 m, `devriyeAci` 50° yarı açı — [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 68–84)
- README: kesintide müfettiş göremez, harita sararınca kesinti yakındır. Devriye müfettişi sunucu odasını göremez. Firar 150 sn sürer. İçerideki müfettiş sabotaj görürse 2 şüphe yazıp rapor için çıkışa koşar. Elektrik kesilince fenerle girer — [README](C:/Users/baymf/Documents/borsaci-panigi/README.md)
- Hız formülünde botlar bir çarpanla (`botlar`) sıfırlanabiliyor ve `surukleme` ayrı bir terim — [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs) (satır 155)
- BOMBANANA'da elektrik kesintisi ve gürültü iletişimi bozan tehlikeler olarak kullanılıyor — [Inven Global](https://www.invenglobal.com/articles/26215/bombanana-reaches-1-million-players-in-two-weeks)
- Overcooked'ta tur ortası kural değişimi takımın birbirini izlemesini sağladı — [Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Among Us'ta iki kişilik eşzamanlı onarım — [Among Us Wiki](https://among-us.fandom.com/wiki/Reactor_Meltdown)

### Inferences
**Bölüm 1: İflas Holding (öğretici, plaza ofisi)**
- **Çevrimiçi dersi:** "Sabotajlar toplanır." İlk 30 sn rehberli: Borsacı ekrandan "şimdi" der, Sahacı basar. Sonra iki Sahacı aynı anda damacana atmaya teşvik edilir ve devre kesici tetiklenir. Bunun komik bir öğretici anı olarak tasarlanması önerilir: hak bitmeden ilk kırmızıyı herkes görsün.
- **Rol tanıtımı:** sayaç yalnız Borsacının masasında, diğerlerinde tavan lambası. Müfettiş buzlu camdan baktığında Gözcü "camda!" der.
- **3. yıldız (takım görevi):** "Hiç iki büyük sabotaj üst üste gelmesin" ya da "Her oyuncu en az bir farklı sabotaj yapsın".
- **Yapım:** Düşük (rol HUD'u ve öğretici metinleri).

**Bölüm 2: Patiköy.com (modem kopması, garaj)**
- **Koordinasyon anı:** Modem düşünce botlar susar (−0,22 kalkar) ve +0,35 kayma eklenir. Net hız ≈ +0,57 $/sn sıçrar. Takım zaten 1,0'daysa kopma tek başına kırmızıya iter, üstelik terminal (geri alım freni) kapalıdır. Borsacının çağrısı: "Modem gitti, herkes elini çeksin!"
- **Elle çekme:** "Modemci" rolü (garajın öbür ucu, kepenk arkası). Borsacı "şimdi çek" der, modemci çeker. KTANE tipi çağrı-yanıt. Fişi yanlış anda çekmek takımı kırmızıya sokar.
- **1999 şakası (isteğe bağlı kural):** "İnternete bağlıyken telefon meşgul." Çevirmeli bağlantı hattı tutar, kırmızı telefon freni ancak modem kopukken çalabilir. Fren ile kayma aynı anda gelir, takım ikilemi kendisi yönetir. Bu tek oyunculu dengeyi değiştirir, yalnız çevrimiçi kural olarak test edilmeli.
- **3. yıldız:** "Modemi tam olarak kırmızıya girmeden çek" ya da "Modem kopukken kırmızıya girme".
- **Yapım:** Düşük (kural var, rol filtresi ve isteğe bağlı telefon kuralı).

**Bölüm 3: Kesintron Enerji (planlı kesinti, kontrol odası)**
- **Koordinasyon anı:** 0:55 ve 1:55'te 10 sn karanlık. Müfettiş göremez, hisse 0,5 $/sn kayar. Çevrimiçinde Borsacının ekranı da söner, takım 10 sn sayaçsız kalır.
- **Önceden plan:** "Kesintiden 5 sn önce damacanayı sunucu kapısına getir, karanlıkta dosya at, damacana atma." Kesinti kendisi +0,5 ekliyor, damacanayla birleşirse kör hâlde baskına gidilir.
- **Ses:** Karanlıkta fenerli müfettiş (README: kesintide içeri girer) göremez ama duyar (bkz. 2. bölüm). Fısıltı zorunlu olur.
- **Harita sararması** takımın ortak geri sayımı olur. Gözcü sayar.
- **3. yıldız:** "İki kesintide de sarıda kal" ya da "Kesintide müfettiş kimseyi duymasın".
- **Yapım:** Düşük–Orta (ekran sönmesi düşük, ses duyma orta).

**Bölüm 4: Firar Havayolları (devriye, havalimanı, 150 sn)**
- **Koordinasyon anı:** Müfettiş salonda 7 m / 50° görüş konisiyle yürür, sunucu odasını göremez.
- **Oyalama:** Gözcü müfettişin önüne çıkıp "çay ikram eder" ya da bir soru sorar. Müfettiş 6–8 sn ona döner ve konisi Gözcüye kilitlenir. Diğerleri arkada sabotaj yapar. Gözcünün elinde kaçak eşya olmamalı.
- **Raporu geciktirme:** Müfettiş sabotaj görünce çıkışa koşuyor (README). Bir oyuncu kapıda önünü kesebilir ya da sorabilir ("Bir dakika efendim!"). Rapor 3–5 sn gecikir, ama bunu yapan oyuncu da şüpheli olur. Bedava bir komedi anı (CharacterController çarpışması zaten var).
- **Sandalye kapmaca:** boş masa = N−1 (4. bölümde de geçerli).
- **Havalimanı anons sistemi:** Bir oyuncu anons mikrofonundan herkese konuşabilir (tek yönlü yayın), ama müfettiş de duyar. Kısa ve kodlu konuşmaya zorlar ("Sayın yolcularımız, kapı 3!" = şimdi damacana).
- **3. yıldız:** "Müfettiş tek bir sabotaj bile görmeden batır" ya da "Oyalama sırasında 3 sabotaj yap".
- **Yapım:** Orta (müfettişin hedef seçimi çok oyunculu olmalı, oyalama etkileşimi).

**Tüm bölümler için çok oyunculu ortak eklemeler:** rol çarkı, oyuncu sayısıyla ölçek, "kim kırmızıya itti" sonuç tablosu, gazete manşetinde oyuncu adları ("Stajyer Mehmet damacanayla tarihe geçti").

| Bölüm | Tek oyunculu kural | Çevrimiçi koordinasyon anı | Yeni rol işi | Zorluk |
|---|---|---|---|---|
| 1 İflas Holding | — | Sabotajlar toplanır: ilk ortak kırmızı | Borsacı "şimdi" der | **Düşük** |
| 2 Patiköy.com | Modem kopması | Fren yokken itme: "eller yukarı" | Modemci çağrıyla fiş çeker | **Düşük** |
| 3 Kesintron | Planlı kesinti | Sayaçsız 10 sn, fısıltı | Gözcü geri sayar | **Düşük–Orta** |
| 4 Firar | Devriye | Oyalama + rapor geciktirme | Gözcü müfettişi oyalar | **Orta** |

### Gaps
- "Modem bağlıyken telefon meşgul" kuralının dengeye etkisi test edilmedi. Yalnız sayısal çıkarım.
- Oyalamanın ideal süresi (6–8 sn) tahmindir, oyun testi gerekir.
- Müfettiş yapay zekâsının çok oyuncuya genişletilmesinin gerçek kod maliyeti yalnız kod okumasıyla tahmin edildi (`Oyun.Mekan.cs`).

## 9. Yeni çevrimiçi bölüm/mod fikirleri (3–5 sunum düzeyinde öneri)

### Takeaway
En düşük maliyetli ve en temaya uygun beş fikir:
- **Köstebek Vardiyası** ve **Kriz Masası:** yeni sanat gerektirmez.
- **Boğa vs Ayı:** mevcut eşyalarla bir versus.
- **Borsa Salonu "Tahta":** tek yeni oda, en güçlü klip potansiyeli.
- **Canlı Yayın stüdyosu:** Twitch sohbetiyle doğal eşleşme.
Hepsi "çok hızlı = polis, çok yavaş = mesai biter" gerilimini korur ya da iki yöne genişletir.

### Cited Findings
- Kanıt dayanakları önceki bölümlerde: KTANE/BOMBANANA bilgi asimetrisi ([Wikipedia](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes), [Steam](https://store.steampowered.com/app/4686980/)), Lethal Company kota döngüsü ([Wikipedia](https://en.wikipedia.org/wiki/Lethal_Company)), Overwatch 2 Push halat çekmesi ([Pro Game Guides](https://progameguides.com/overwatch/what-is-the-push-game-mode-in-overwatch-2-how-to-play-strategy-more/)), Dead of Winter belki-hain ([Boardgaming.com](https://boardgaming.com/games/board-games/dead-of-winter-a-crossroads-game)), Mage Arena sesle komut ve aksan sorunu ([Wikipedia](https://en.wikipedia.org/wiki/Mage_Arena), [VaporLens](https://vaporlens.app/app/3716600/mage_arena.md)), Jackbox seyirci oylaması ([Jackbox](https://jackboxgames.com/the-jackbox-party-pack-5-streamers-guide/)), Liar's Bar'ın Türk ekipten Unity ile çıkan blöf hiti ([Wikipedia](https://en.wikipedia.org/wiki/Liar%27s_Bar))
- `Ayarlar` sınıfı bütün denge sayılarını bölüm varlığında taşıyor. Yeni bölüm Project penceresinden *Create → Borsacı Paniği → Bölüm* ile ekleniyor — [README](C:/Users/baymf/Documents/borsaci-panigi/README.md), [Oyun.cs](C:/Users/baymf/Documents/borsaci-panigi/Assets/BorsaciPanigi/Scripts/Oyun.cs)

### Inferences
**1) "Köstebek Vardiyası" (mod, 4–6 oyuncu, 3'te "belki köstebek"). Zorluk: Orta. Sanat bütçesi: yok.**
- **Sunum cümlesi:** "Holdingi batırıyorsunuz ama aranızdan biri SPK'nın adamı."
- **Kurallar:** 3. bölümdeki köstebek kuralları, ihbar hattı, çift imzalı geri alım, yönetim kurulu toplantısı.
- **Çekirdek gerilim:** Köstebek ya kırmızıya iter (baskın ister) ya fren yapar (süreyi bitirmek ister). Her iki hata da çaylak hatası gibi görünür.
- **Mekân:** Mevcut 4 harita aynen kullanılır.

**2) "Kriz Masası" (sonsuz co-op, 2–4 oyuncu). Zorluk: Düşük–Orta. Sanat bütçesi: yok.**
- **Sunum cümlesi:** "Holdingin 12 iştiraki var, kaç tanesini aynı vardiyada batırabilirsiniz?"
- **Akış:** Lethal Company kotası gibi. Her şirkette bir öncekinin kuralı kalır, yenisi eklenir: modem + kesinti, sonra + devriye. Şüpheler şirketten şirkete taşınır. Şirket arasında takım oylamayla bir "yönetim kararı" seçer (bir avantaj ve bir dezavantaj).
- **Veri:** Rastgele `Ayarlar` kombinasyonları ve mevcut sahne dekorları.
- **Kayıt:** "Kaç şirket batırdınız" skoru arkadaş listesinde paylaşılır.

**3) "Boğa vs Ayı" (versus, 2v2 / 3v3, aynı ofis aynı hisse). Zorluk: Orta. Sanat bütçesi: yok (takım renkli kravatlar).**
- **Sunum cümlesi:** "CEO'nun yeğenleri hisseyi kurtarmaya çalışıyor, siz batırmaya. SPK ikinizi de izliyor."
- **Kurallar:** Ayılar sabotaj yapar. Boğalar telefon, geri alım, elle TV ödül haberi ve modemi geri takma kullanır. İki yönlü sarı bant var: |hız| 5 sn kırmızıdaysa baskın gelir ve son işlemi yapan takım kaybeder. Overwatch Push'taki gibi kontrol her an el değiştirir. Fiziksel sabotaj da var: damacanayı saklamak, fişi çekmek.
- **Ek gerilim:** Takımlar birbirinin sabotajını müfettişe "gösterebilir". Müfettişin görüş alanına rakibi çekmek bir taktik olur.

**4) "Tahta" (yeni bölüm: 1990'lar borsa salonu, açık artırma). Zorluk: Orta. Sanat bütçesi: Orta (tek yeni oda: tahta duvar, ahizeli kabinler, kalabalık sesi).**
- **Sunum cümlesi:** "Ekran yok, fiyatı tebeşirle tahtaya biri yazıyor."
- **Asimetri:** "Tahtacı" rolü gerçek fiyatı yalnız kendi teleksinden görür ve tahtaya elle yazar. Tahta ancak o yazınca güncellenir. Mevcut "tek fiyat" tedbirinin (10 sn'de bir güncelleme) fiziksel ve oyuncu eliyle yapılan hâli. Tahtacı yanlış ya da geç yazarsa takım yanlış zamanlarda sabotaj yapar.
- **Emir verme:** Emirler kabin telefonlarından ya da bağırarak verilir. Ses yüksekliği emir büyüklüğü olur (sesle komut tanıma değil, Mage Arena'nın aksan sorunundan kaçınmak için). Kalabalık gürültüsü de BOMBANANA'nın gürültü tehlikesinin karşılığı.
- **Kurgu notu:** İşlem salonu kurgusaldır, gerçek bir kurum adı kullanılmaz.

**5) "Canlı Yayın: Ekonomi Masası" (yeni bölüm: 1999 TV stüdyosu). Zorluk: Orta. Sanat bütçesi: Orta (stüdyo dekoru, kamera, ışık; mevcut TV/ekran sistemi yeniden kullanılır).**
- **Sunum cümlesi:** "CEO'nun şirketi canlı yayında konuşuluyor. Bir stajyer konuk koltuğunda, diğerleri kulisteki sunucu odasında."
- **Konuk oyuncu:** Teleprompterden sahte haber okur. Okudukça haber sabotajı tetiklenir (yumruk yerine okuma; QTE ile, ses tanıma değil). Kameraya bakmazsa "şüphe" kazanır.
- **Müfettişin yeri:** Yayın monitöründen izler. Kulisteki oyuncular kameraya girerse görünür olur.
- **Twitch:** Sohbet "telefonla bağlanan izleyiciler" olur (bkz. 7. bölüm). Oylamayla konuğa soru seçer ya da panik satış tetikler. Yayıncıyla en doğal eşleşen bölüm.

**Yedek fikirler (kısa):**
- **"Banka Hücumu: Karaköy Şubesi" (kurgusal 1990'lar banka şubesi):** Her oyuncu bir vezne. Toplam para çekme hızı paylaşılan sayaçtır: çok hızlı ödenirse banka çöker ve polis gelir, yavaş ödenirse mesai biter. Zorluk Orta, sanat Orta. Önceki rapordaki kripto bölümünün çok oyunculu ve Türkçe karşılığı.
- **"Rakip Holding":** İki takım iki ofiste yarışır, birbirine sahte faks ve ihbar gönderir. Zorluk Orta.

**Önerilen yapım sırası (düşük maliyet önce):**
1. Altyapı ve 2–4 oyunculu co-op, mevcut 4 bölüm, rol çarkı, oyuncu sayısıyla ölçek (Orta, zorunlu).
2. Yakınlık sesi ve "müfettiş duyar" (Orta).
3. Sandalye kapmaca, çift imzalı geri alım, ping çarkı (Düşük).
4. Kriz Masası ve Custom `Ayarlar` lobisi (Düşük–Orta).
5. Köstebek Vardiyası (Orta).
6. Twitch "Küçük Yatırımcı Forumu" (Düşük–Orta).
7. Boğa vs Ayı (Orta).
8. Yeni odalar: Tahta, Canlı Yayın (Orta, sanat bütçesi gerekir).
9. Müfettiş Sensin 1v3. NPC çalışanlı tam SpyParty sürümü (Yüksek, büyük animasyon bütçesi) en sona kalmalı.

### Gaps
- Bu fikirlerin hiçbiri oyun testinden geçmedi. Sayısal öneriler (ölçek katsayıları, oyalama süresi, oylama aralığı) tahmindir.
- Türk izleyicinin 1990'lar borsa ya da banka nostaljisine tepkisini ölçen bir kaynak aranmadı.
- "Tahta" ve "Canlı Yayın" için gereken sanat süresi ekipten alınacak bir tahminle netleşmeli. Burada yalnız göreli (Orta) olarak işaretlendi.

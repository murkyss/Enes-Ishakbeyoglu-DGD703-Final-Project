# Sarı bandı üç kişilik bulmacaya çevirin

Borsacı Paniği'ni online'a taşımanın en ucuz ve en eğlenceli yolu yeni içerik eklemek değil. Mevcut "sarı bant" sayacını BOMBANANA! usulü bölmek yeterli: canlı fiyatı ve hız ibresini yalnızca masadaki "Borsacı" görür, diğerleri sabotaj yapar, biri de müfettişi oyalar. Koddaki sayılara göre sabotaj etkileri üst üste biniyor. Bu yüzden üç oyuncuyla zorluk "yeterince batırmak"tan "aynı anda fazla batırmamak"a dönüşüyor. Birkaç saniye arayla atılan iki damacana fiyatı yaklaşık 12 saniye kırmızıda tutuyor ve Mali Polis'i getiriyor, yani "dur, bekle!" diye bağırmak oyunun kendisi oluyor. Bu kaymaya rol çarkı, oyuncu sayısıyla ölçek, yakınlık sesi ve "müfettiş konuşmayı duyar" kuralı eklenince, dört bölümün her biri yeni sanat gerektirmeden bir koordinasyon anına dönüşüyor. Pazar bu formülü ödüllendiriyor. 2026'da liste fiyatı $7.99 olan (lansmanda $4.95), tek cümleyle anlatılan online co-op'lar milyonlar sattı: Türk yapımı BOMBANANA! 10 günde 1 milyon sattı, How to Fish ~374 bin eşzamanlı oyuncuya ulaştı. Ama aynı alt türde çıkan Don't Panic! ve WE ARE SO DEAD gibi asimetrik iletişim oyunları birkaç yüz incelemede kaldı. Farkı fikir değil uygulama yarattı: herkese açık lobi, solo yedek, demoyla tutarlı ürün, yeterli içerik ve klip üreten anlar. Teknik tarafta Netcode for GameObjects 2.13, Facepunch Transport ve Steam lobileri ağ maliyetini sıfırda tutuyor. Tek geliştirici tahminiyle 1. bölümün online dikey kesiti 5–7 hafta, dört bölüm toplam 12–17 hafta sürüyor. Bu yüzden Haziran 2027 Next Fest (kayıt 25 Nisan) ve 2027'nin üçüncü çeyreğinde çıkış gerçekçi hedef. En büyük riskler şunlar: Broke Street, Screen Stocks ve Office Chaos aynı ofis/borsa temasına giriyor, friendslop hitleri birkaç ayda oyuncularının çoğunu kaybediyor ve Türkiye'de borsa mizahı taze bir yaraya dokunuyor.

## Sabotajlar üst üste bindiği için oyun zaten bir takım bulmacası

Borsacı Paniği: Hisseleri Çökert!, 1999'da tüplü monitörlü bir borsa ofisinde geçen, birinci şahıs, PSX görünümlü bir "kontrollü çöküş" oyunu. Kurgu şöyle: CEO kaçmış, oyuncu mesai bitmeden hisseyi $100'dan $0'a indirmek zorunda. Fiyat çok hızlı düşerse Mali Polis "manipülasyon" der, çok yavaş düşerse mesai biter. Sabotaj araçları üç tane: gizli dosyaları öğütmek, klavyeyi yumruklayıp sahte haber basmak ve damacanayı sunuculara fırlatmak. Frenler kırmızı telefon ve terminalden yapılan geri alım. Kaosu ise sıkışan öğütücü, TV'deki "ödül aldı" haberi, elektrik kesintisi ve buzlu camdan bakan müfettiş getiriyor. Kırmızıda 5 saniye kalmak baskın demek. Kırmızıya ilk girişte devre kesici fiyatı 8 saniye donduruyor, üçüncü şüphe ise işlem yasağıyla oyunu bitiriyor. Kampanya dört şirketten oluşuyor:

- öğretici İflas Holding,
- modem kopmalı Patiköy.com,
- 0:55 ve 1:55'te planlı kesinti yaşayan Kesintron Enerji,
- müfettişin salonda devriye gezdiği Firar Havayolları.

Kazanılan yıldızlar "Bahamalar Kataloğu"nda kalıcı malzemeye dönüşüyor: canlı grafik, koridor aynası, kırmızı hat ve yedek sigorta. Ana menüde bir "Online mod" seçeneği bile var, ama tıklanınca yalnızca boş bir bip veriyor (`README.md`).

Online için asıl keşif koddaki sayılarda. Hız `m + sürükleme − (botYükseliş·botlar + ödül)` formülüyle hesaplanıyor. Sarı bant 0,35–1,5 $/sn arası, botlar fiyatı **0,22 $/sn** yukarı itiyor. Her sabotaj `m`'ye bir darbe ekliyor ve bu darbe 8 saniyede yarıya iniyor: dosya 0,6, haber 1,0, damacana 2,4 (`Oyun.cs`, satır 15–65 ve 155). Bu sönme yüzünden bir sabotajın fiyata toplam etkisi kabaca "etki × 11,5 sn" ediyor: dosya ≈ 7 $, haber ≈ 11,5 $, damacana ≈ 28 $. Üç dakikalık vardiyada botların ≈ 40 $'lık itişi de eklenince, takımın toplamda ≈ 140 $ düşürmesi gerekiyor. Bu, yaklaşık 12 "haber eşdeğeri" sabotaj demek. Tek oyuncu bunu ancak yetiştiriyor, üç oyuncunun kapasitesi ise bunun üç katı. Bu yüzden online'da zorluk **"yeterince batırmak"tan "aynı anda fazla batırmamak"a** dönüşüyor.

Sayılarla bakınca:

- **Tek damacana:** hızı 2,18 $/sn'ye çıkarıp kırmızıya sokuyor. Kırmızıdan ≈ 3,9 saniyede çıkıyor, yani 5 saniyelik alarmın hemen altında kalıyor.
- **Birkaç saniye arayla iki damacana:** `m` ≈ 4,8'e çıkıyor ve fiyat ≈ 12 saniye kırmızıda kalıyor. Telefon ya da devre kesici yoksa polis geliyor.
- **Aynı anda iki haber ve bir dosya:** ≈ 4,8 saniye kırmızı. Tam "dur, bekle!" diye bağırma aralığı.

Frenler de kendiliğinden bir kurtarıcı rolü yaratıyor. Çalan telefon 4,8'lik bir darbeyi 1,44'e, yani sarıya indiriyor. Geri alımın 15 saniye beklemesi var. Devre kesici ise takımın tek jokeri. Bu hesaplar oyun testi değil, koddaki sabitlerden türetilmiş tahminler. Ama yön belli: oyun online'da yeni içerik istemeden kendiliğinden bir koordinasyon bulmacası üretiyor.

Kod tabanı bu dönüşüme yarı hazır. İyi haber şu: simülasyon tek yerde duruyor ve ekonomi bir avuç sayıdan ibaret (fiyat, `m`, ödül, sayaçlar). Bunları host'ta çalıştırıp istemcilere saniyede 10–20 kez bir "durum aynası" olarak göndermek ucuz. HUD, ekranlar ve durum tabanlı sesler bu aynayı değişmeden okuyabilir. Kötü haber: her şey tek oyuncu varsayımıyla yazılmış.

- Statik `Oyun.O` tekili ile `oyun.elde` (39 kullanım), `kamGoz` (17) ve `oyuncu.` (21) referansları oyuncu başına bir yapıya dönmeli.
- Duraklatma `Time.timeScale` ile yapılıyor (8 yer).
- 40 altyazı, 65 ses ve 7 konuşma çağrısı oyun mantığının içine gömülü.
- Projede netcode, Input System ya da Steam kütüphanesi yok.

Ticari sürümün önünde bir engel daha var. Türkçe replikler çalışma anında macOS `say` (Yelda) sesiyle okunuyor. Apple'ın lisans metinleri ise sistem seslerini yalnızca kişisel ve ticari olmayan kullanıma açıyor ([Apple SLA](https://www.apple.com/legal/sla/docs/macOS1012TouchID.pdf)). Bu replikler Steam'den önce kayıtlı seslendirmeyle değiştirilmeli. Son olarak oyun yalnızca Türkçe ve dört bölümlük kampanya kabaca 12–15 dakikalık bir oturum. Online hitlerde bile "4–5 saatte bitti" şikâyeti çıkıyor. Bu yüzden içerik derinliği tekrar oynanabilir modlarla çözülmeli.

## Bilgiyi bölün, sesi tehlikeye çevirin

BOMBANANA! bu kalıbın 2026'daki en taze kanıtı. Mağaza metni şöyle diyor: "No more, no less. Exactly three monkeys required." Roller şöyle kurulmuş:

- **Kör maymun** bombaya dokunur ama renkleri ve ekranları okuyamaz.
- **Dilsiz maymun** kılavuzu okuyabilen tek kişidir ama anlatamaz.
- **Sağır maymun** bombayı ve jestleri görür ama duyamaz.

Oyun bir iletişim yöntemi dayatmıyor ("wave, shout, throw bananas") ([Steam](https://store.steampowered.com/app/4656000/BOMBANANA/)). Geliştiricinin özeti de bu: "The core mechanic is conveying individual information so teammates can use it" ([Inven Global](https://www.invenglobal.com/articles/26215/bombanana-reaches-1-million-players-in-two-weeks)). Bu kalıbın atası Keep Talking and Nobody Explodes da 2014 Global Game Jam'den çıkmıştı ([Wikipedia](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)). Borsacı Paniği'nin tek paylaşılan sayacı bu kalıba hazır oturuyor.

### Sayacı tek kişi görsün, herkes vazgeçilmez olsun

Önerilen düzende üç rol var:

- **Borsacı** (masada): Canlı fiyatı ve hız ibresini yalnızca kendi ekranında görür. Geri alım terminalini ve kırmızı telefonu kullanır, ama damacana taşıyamaz.
- **Sahacılar:** Öğütücüyü, klavyeyi ve damacanayı kullanır, ama sayıyı göremez.
- **Gözcü:** Buzlu camı, ayak seslerini ve koridoru izler, müfettişi oyalar.

Sayıyı tümden gizlemek ise hata olur. Overcooked'un erken sürümlerinde tencerenin içi görünmüyordu. Oyuncular sürekli sormak zorunda kalıp sinirlendi ve ekip sonunda ikon ekledi ([Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)). Bu yüzden Sahacılara tavanda yeşil-sarı-kırmızı bir lamba ve hız arttıkça hızlanan bir teleks sesi kalmalı. Kesin sayı yalnızca Borsacıda olmalı. Mevcut katalogdaki "Canlı borsa grafiği" bu asimetrinin hazır parçası: alınmazsa çağrı cihazında grafik görünmüyor.

Asimetrinin bilinen bir bedeli de var. P1 Meltdown'ın tasarımcısı KTANE'de en az sevdiği şeyin, bir oyuncu sistemi kullanırken ötekinin "deliberately complicated" bir kitap okuması olduğunu söylüyor ([Mechanics of Magic](https://mechanicsofmagic.com/2025/04/25/p1-meltdown/)). İki rolü "two games in one" diye kuran Operation: Tango da kısa ve az tekrar oynanır bulundu ([OutNow](https://outnow.ch/en/Games/2021/Operation-Tango/Review/)). Çözüm, her vardiya başında dönen bir **rol çarkı**. Böylece aynı bölüm üç farklı deneyim verir ve kimse sürekli "kitap okuyan" olmaz.

| Rol | Görür | Yapar | Yapamaz |
|---|---|---|---|
| Borsacı (masa) | Canlı fiyat ve hız ibresi yalnızca kendi ekranında, çağrı cihazında grafik | Geri alım, kırmızı telefon, takıma anons | Masadan uzaklaşınca sayacı göremez, damacana taşıyamaz |
| Sahacı (1–2 kişi) | Tavandaki renk lambası, hızlanan teleks sesi | Öğütücü, klavye yumruğu, damacana, öğütücü tamiri | Sayıyı göremez, terminale dokunamaz |
| Gözcü | Ayak sesi göstergesi, buzlu cam, koridor aynası | Müfettişi oyalar, kaçak eşyayı saklar, masa kapar | Müfettişin görüşündeyken sabotaj yaparsa çift şüphe |

Lobi boyutu için kanıtlar 3–4 kişiyi gösteriyor. BOMBANANA tam 3 oyuncu istiyor. Herkese açık lobi tarayıcısı sayesinde yabancılarla bile işliyor. En çok oy alan övgülerden biri "got a perfect team of 3 mokneys" diye başlıyor, bir diğeri lansmanda "A Public lobby browser" olmasını övüyor ([Steam incelemeleri](https://steamcommunity.com/app/4656000/positivereviews/?browsefilter=toprated&filterLanguage=english)). Ama aynı katılık, oyunun küçük alt-forumunda "mikrofonu olan var mı?" aramalarına da yol açıyor ([Reddit](https://www.reddit.com/r/BOMBANANA/comments/1uv79t4/alguem_com_mic_ai/)).

Borsacı Paniği için daha güvenli seçenek 1–4 oyunculu esnek bir lobi:

- 2 kişide Borsacı ve Sahacı,
- 3 kişide üç rol,
- 4 kişide iki Sahacı (aynı anda basmama bulmacası en sert burada),
- 5–6 kişi yalnızca hain modunda.

Dil engeli de gerçek. BOMBANANA'nın en komik bulunan incelemelerinden biri, sağır maymun sayıları İspanyolca söylediği için patlayan bir bombayı anlatıyor ([Steam incelemeleri](https://steamcommunity.com/app/4656000/positivereviews/?browsefilter=toprated&filterLanguage=english)). Bakılan yere "DUR / ŞİMDİ / MÜFETTİŞ / BURAYA" işareti bırakan basit bir ping çarkı, oyun Türkçe ağırlıklı kaldıkça uluslararası lobilerde en ucuz köprü.

### Müfettiş konuşmayı duyunca fısıltı oyuna dönüşür

Lethal Company'den R.E.P.O.'ya uzanan hitlerin reçetesinde iki şey var: yakınlık sesi ve sesi tehlikeye çeviren düşmanlar. Lethal Company'de uzaktan konuşmanın tek yolu telsiz ([Chantilly News](https://chantillynews.org/14045/arts-and-entertainment/lethal-company-sets-a-higher-standard-for-early-access-games)). Eyeless Dog ise oyuncunun sesini, hatta telsizden gelen takım arkadaşı sesini duyup saldırıyor ([ItemLevel](https://itemlevel.net/lethal-company-what-does-the-eyeless-dog-hear-how-to-counter)). R.E.P.O. ekibi ses kalitesini "very important to create fun moments" diye tanımlıyor ([Photon Blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)). X'te bir hayatta kalma oyununu yakınlık sesiyle eşleştiren paylaşım **43.346 beğeni** aldı ([X](https://x.com/_pvtchaos/status/2082052152118096128)).

Borsacı Paniği'ndeki karşılığı, tek başına en yüksek getirili mekanik: **müfettiş konuşmayı duyar**.

- Konuşma bir eşiği aşarsa müfettiş sese döner ve "Ne konuşuyorsunuz orada?" diye yaklaşır.
- Elde kaçak eşya yoksa şüphe yazmaz. Yani bu bir ceza değil, gerilim üreticisi.
- Karartmada fenerli müfettiş göremez ama duyar. Kesintron'da fısıltı zorunlu hâle gelir.
- Masa telefonu, sunucu odası interkomu ve havalimanı anonsu uzaktan konuşmayı mümkün kılar, ama hoparlörden çıkan ses müfettişe de duyulur.

Bu uzak kanal zorunlu olmamalı. We Were Here'ın bas-konuş telsizinde aynı anda konuşmak "a lot of unnecessary frustration" yaratıyor ([Room Escape Artist](https://roomescapeartist.com/2021/02/02/we-were-here-review/)).

Sesle komut vermek (bağırınca "SAT!" emri gitmesi) cazip, ama iki kez yanmış bir alan. Mage Arena'nın konuşma tanıması Kuzey Amerika aksanına göre ayarlı bulundu ([VaporLens](https://vaporlens.app/app/3716600/mage_arena.md)). Scam With Your Friends'in en çok oy alan olumsuz incelemesi "Unauthorized Microphone Access" oldu ve oyunun sesleri bir klasöre kaydettiği ortaya çıktı ([Steam incelemeleri](https://steamcommunity.com/app/4954910/negativereviews/?browsefilter=toprated&filterLanguage=english)). Bu yüzden tanıma yerine yalnızca ses **yüksekliği** kullanılmalı. Ses asla diske yazılmamalı ve mağaza sayfası bunu açıkça söylemeli.

### Küçük dost şiddeti ve trickshot klip üretir

Klip ekonomisinin ikinci büyük kaynağı, arkadaşa zararsız müdahale. BOMBANANA'da arkadaşı tokatlayabilmek izleyiciyi en çok şaşırtan şeylerden biri oldu: "U CAN SLEP HIM? I DIDNT EVEN KNOW THAT WAS POSSIBLE" yorumu **11.622 beğeni** aldı ([TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501)). Japon basını da tam sürümü "arkadaşa sınırsız tokat" diye tanıttı ([X](https://x.com/denfaminicogame/status/2092658370281140576)). How to Fish'te havada vurulan trickshot'lar ekstra para veriyor ([Automaton](https://automaton-media.com/articles/newsjp/20260821-461559/)). Bir Reddit yorumcusu oyunun trickshot'lar olmasaydı bu kadar patlamayacağını yazıyor ([Reddit](https://www.reddit.com/r/Steam/comments/1vy7kfx/in_five_days_how_to_fish_has_reached_an_all_time/p5zfxbz/)). Bir başkası da fikrin geliştiricinin okuduğu bir TikTok yorumundan geldiğini hatırlatıyor ([Reddit](https://www.reddit.com/r/Steam/comments/1vy7kfx/in_five_days_how_to_fish_has_reached_an_all_time/p5v2x5j/)).

Borsacı Paniği'ndeki karşılıkları ucuz:

- Fırlatılan damacana takım arkadaşının kafasına çarpınca onu birkaç saniye sersemletir.
- İki kişi aynı anda öğütücüye dosya tıkıştırınca öğütücü sıkışır. Tamirde biri tutar, öteki vurur.
- Yere düşen gizli dosya saçılır ve müfettişin görebileceği kaçak eşyaya dönüşür. Bu, R.E.P.O.'da dikkatsiz taşınınca değer kaybeden ganimetin karşılığı ([Wikipedia](https://en.wikipedia.org/wiki/R.E.P.O.)).
- Uzaktan sunucuya isabet eden damacana ya da müfettişin sırtı dönükken yapılan sabotaj küçük bir "çöküş primi" verir. Böylece beceri gösterisi puanla ödüllenir.

Ama fizik senkronu en pahalı kalem. R.E.P.O. ekibi bunu açıkça söylüyor: "Making all the physics feel smooth for clients was something we struggled with for a long time" ([Photon Blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)). Ucuz yol iki adımlı: fırlatmayı yalnızca host simüle eder, damacana da serbest fizik yerine önceden hesaplanmış bir yay ve tek bir "çarpma olayı" kullanır.

### Hain, insan müfettiş ve Boğa vs Ayı aynı gerilimi iki yöne açar

Borsacı Paniği'nin iki yönlü hata alanı bir hain için kusursuz bir örtü: fazla sabotaj baskın getiriyor, az sabotaj süreyi bitiriyor. Among Us'ın ilk sürümünde gemi "always in crisis while the crewmates attempted to hold it together" hâlindeydi ve hainler görevleri yanlış yaparak işi engelliyordu ([Nintendo Everything](https://nintendoeverything.com/innersloth-reveals-how-among-us-changed-during-development-and-more/)). Bir "SPK köstebeği" de aynı şeyi yapabilir: fazla hevesli görünüp fiyatı kırmızıya iter ya da fazla temkinli görünüp frene basar. İki durumda da masum bir çaylak gibi görünür.

Köstebek için önerilen kurallar şunlar:

- Köstebek takımla aynı araçları kullanır ve tek bir gizli eylemi vardır: **ihbar hattı**. Bir telefondan müfettişi belirli bir odaya çağırır, ama arama kaydı bölüm sonu gazetesinde görünür.
- Among Us'ta iki oyuncunun aynı anda bastığı Reactor onarımının ([Among Us Wiki](https://among-us.fandom.com/wiki/Reactor_Meltdown)) karşılığı **çift imzalı geri alım**. Büyük geri alım için iki terminale aynı anda basılması gerekir. Bu da köstebeğe imzayı geciktirme fırsatı verir.
- "Yönetim kurulu toplantısı" fiyatı dondurur ama mesai akmaya devam eder (devre kesici mantığı zaten kodda var). Oylamayla biri kovulur.
- Project Winter'ın hainleri zayıf başlıyor ([PC Gamer](https://www.pcgamer.com/au/project-winter-is-a-multiplayer-co-op-survival-game-with-secret-murderers)). Köstebeğin ihbar hattı da ilk 60 saniye kapalı kalabilir.
- Üç kişilik lobide Dead of Winter'ın kuralı işe yarar: destede bazen hain kartı hiç yoktur, bu yüzden kimse emin olamaz ([Boardgaming.com](https://boardgaming.com/games/board-games/dead-of-winter-a-crossroads-game)).

Dead of Winter'ın bir kuralı daha var: kişisel prim ancak takım kazanırsa geçer. Bu kural, gizli "içeriden bilgi" kartlarına güvenli bir zemin verir. Örneğin bir kart "1:30'dan önce fiyat $50'nin altına inerse prim" diyebilir. Farklı zamanlama istekleri pazarlık doğurur ama co-op çökmez. Türk ekibi Curve Animation'ın Unity ile yaptığı blöf oyunu Liar's Bar'ın başarısı ([Wikipedia](https://en.wikipedia.org/wiki/Liar%27s_Bar)), bu tür masa sohbetinin yakın bir emsali.

Rekabet tarafında temaya en uygun mod, bir oyuncunun müfettişi oynaması. Dead by Daylight'ın bir avcıya karşı dört kaçan düzeni ([Wikipedia](https://en.wikipedia.org/wiki/Dead_by_Daylight)) ve SpyParty'nin tek mermili "ters Turing testi" ([Game Developer](https://www.gamedeveloper.com/design/the-reasons-behind-i-spyparty-i-)) burada üst aramasına dönüşür. İnsan müfettiş oturan birini aratır: elinde kaçak varsa 2 şüphe çıkar, boşsa müfettiş özür dilemek zorunda kalır ve 10 saniye kaybeder. Prop Hunt'ın saklambacı ([Wikipedia](https://en.wikipedia.org/wiki/Garry%27s_Mod)) mevcut oturma koduyla **sandalye kapmacaya** dönüşür: boş masa sayısı oyuncu sayısının bir eksiğidir, müfettiş gelince ayakta kalan şüpheli sayılır. Müfettiş 3 şüphe yazdırırsa ya da takım 5 saniye kırmızıda kalırsa kazanır. Böylece takımın "hızlı bitirelim" isteği bir riske döner.

"Boğa vs Ayı" ise neredeyse sıfır yeni içerikle bir versus modu verir. Ayılar mevcut sabotajları kullanır. Boğalar mevcut frenleri kullanır: telefon, geri alım, elle tetiklenen TV ödül haberi ve modemi geri takmak. Overwatch 2'nin Push modundaki gibi kontrol her an el değiştirir ([Pro Game Guides](https://progameguides.com/overwatch/what-is-the-push-game-mode-in-overwatch-2-how-to-play-strategy-more/)). İki yönlü bir sarı bant iki takımı da dizginler: hız 5 saniye boyunca ±1,5'i aşarsa baskın gelir ve son işlemi yapan takım kaybeder. İki versus modu da rekabetçi sıralama olarak değil, parti modu olarak sunulmalı. Birine karşı çok asimetrisi yıllarca denge ayarı ister.

| Mekanik | Kanıtlayan oyun | Borsacı Paniği karşılığı | Yapım zorluğu |
|---|---|---|---|
| Bilgi asimetrisi | KTANE, BOMBANANA! | Hız ibresi yalnızca Borsacıda, diğerlerinde renk lambası | Düşük |
| Rol başına eylem kısıtı | BOMBANANA!, Operation: Tango | Borsacı damacana taşıyamaz, Sahacı terminale dokunamaz | Düşük |
| Rol çarkı | P1 Meltdown eleştirisi | Her vardiyada roller döner | Düşük |
| Ping çarkı | BOMBANANA! emote çarkı | DUR / ŞİMDİ / MÜFETTİŞ / BURAYA | Düşük–Orta |
| Yakınlık sesi | Lethal Company, R.E.P.O. | Mesafeyle sönen ofis sesi | Düşük–Orta |
| Sesini duyan düşman | Lethal Company (Eyeless Dog) | Müfettiş konuşmayı duyar, karartmada yalnızca duyar | Orta |
| Dost müdahalesi | BOMBANANA! tokadı | Damacana sersemletir, öğütücüye çift tıkıştırma | Orta |
| Trickshot primi | How to Fish | Uzaktan isabete ve müfettişin arkasındaki sabotaja prim | Düşük |
| Kırılgan ganimet | R.E.P.O. | Düşen gizli dosya saçılır, kaçak eşya olur | Orta |
| İki kişilik eşzamanlı eylem | Among Us (Reactor) | Çift imzalı geri alım | Düşük–Orta |
| Gizli kişisel hedef | Dead of Winter | İçeriden bilgi kartları | Düşük |
| Gizli hain | Among Us, Lockdown Protocol | SPK köstebeği | Orta |
| Saklambaç | Prop Hunt, MECCHA CHAMELEON | Sandalye kapmaca (masa sayısı = N−1) | Düşük |
| Bire karşı çok | Dead by Daylight, SpyParty | Müfettiş Sensin, üst araması | Orta |
| Halat çekme | Overwatch 2 Push | Boğa vs Ayı, iki yönlü sarı bant | Orta |
| NPC'ler arasında gizlenme | SpyParty | Yapay zekâlı meslektaşlar | Yüksek |

## Dört bölüm online'da birer "herkes dursun" anına dönüşüyor

Overcooked ekibi takım oyununu üç kuralla çözdü ([Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)):

1. Her an oyuncu sayısından fazla iş olsun ("there were generally always more actions to perform than players available").
2. Tur ortasında kural değişsin.
3. Can sistemi sürekli başarısızlık hissi verdiği için yerine süre limiti gelsin.

Borsacı Paniği son ikisine zaten sahip: 180 saniyelik vardiya, komik gazete sonu ve her bölümün tek kuralı var. Eksik olan ilk kural, o da bir ayar meselesi. Dosya üretimi (`dosyaAralik` 5 sn, `dosyaMax` 4) ve damacana gelişi (`damacanaGelis` 18 sn) oyuncu sayısıyla çarpılmalı. Bunun ötesinde her bölümün tek kuralı, online'da bir "herkes dursun" ya da "şimdi herkes" anına dönüşüyor ve bunun için yeni sanat gerekmiyor.

| Bölüm | Tek oyunculu kural (kod) | Online koordinasyon anı | Yeni rol işi | Takım yıldızı (★★★) | Zorluk |
|---|---|---|---|---|---|
| 1 · İflas Holding | Yeni kural yok (öğretici) | "Sabotajlar toplanır" dersi: ilk 30 sn Borsacı "şimdi" der, sonra iki Sahacı aynı anda damacana atmaya teşvik edilir ve devre kesici patlar | Rol tanıtımı, buzlu camda "camda!" uyarısı | Hiç iki büyük sabotaj üst üste gelmesin | Düşük |
| 2 · Patiköy.com | Modem 24–34 sn'de bir 5 sn kopar, botlar ve terminal susar, hisse 0,35 $/sn kayar | Net hız ≈ +0,57 $/sn sıçrar ve fren kapalıdır: "Modem gitti, herkes elini çeksin!" | "Modemci", Borsacının çağrısıyla fişi çeker | Modem kopukken kırmızıya girme | Düşük |
| 3 · Kesintron Enerji | 0:55 ve 1:55'te 10 sn karanlık, hisse 0,5 $/sn kayar, müfettiş göremez | Borsacının ekranı da söner. 10 sn sayaçsız, planlı saldırı. Müfettiş görmez ama duyar, fısıltı şart | Gözcü, harita sararınca geri sayar | İki kesintide de sarıda kal | Düşük–Orta |
| 4 · Firar Havayolları | Devriye: 1,6 m/sn, 7 m ve 50° yarı açılı görüş, sunucu odasını göremez | Klasik soygun oyalaması: Gözcü çay ikram eder, diğerleri arkada sabotaj yapar. Rapora koşan müfettişin önü kesilir | Gözcü oyalar. Havalimanı anonsu herkese duyulur, müfettişe de | Müfettiş tek bir sabotaj görmeden batır | Orta |

Patiköy'de modem koparken botların −0,22'si kalkıyor ve +0,35 kayma ekleniyor (`Oyun.cs`, satır 68–84). Zaten 1,0 hızla giden bir takımı kopma tek başına kırmızıya sokuyor, üstelik terminal freni de kapalı. İsteğe bağlı bir 1999 şakası olarak "internete bağlıyken telefon meşgul" kuralı eklenebilir. Bu kural freni ve kaymayı aynı ana bağlar, ama dengeyi değiştirdiği için yalnızca online kuralı olarak test edilmeli.

Kesintron'da karartmanın kendisi +0,5 hız ekliyor. Karanlıkta bir de damacana atılırsa takım sayaçsız hâlde baskına gider. Bu yüzden "kesintiden 5 saniye önce damacanayı kapıya getir, karanlıkta yalnızca dosya at" gibi önceden yapılan bir plan şart.

Firar'da Gözcünün "çay ikramı" müfettişi 6–8 saniye kendine kilitler. Bu süre bir tahmin, oyun testi ister. Bu bölüm müfettişin hedef seçiminin çok oyunculu hâle getirilmesini gerektirdiği için dördünün en pahalısı.

Ölçeklemede sarı bandın genişliği sabit kalmalı, çünkü oyunun çekirdeği o. Değişmesi gerekenler şunlar:

- `botYukselis` (örneğin 0,22 + 0,2·(N−1)),
- ödül haberinin ve müfettişin sıklığı,
- dosya ve damacana miktarı.

Solo değerler bugünkü tek oyunculu ayarlar olarak kalmalı. Lethal Company'nin kotası oyuncu sayısıyla ölçeklenmiyor, bu yüzden solo oyuncu dört kişinin işini yapıyor ve topluluk kişi başına %25 kota öneriyor ([Siliconera](https://www.siliconera.com/can-you-play-lethal-company-solo/)).

Sonuç ekranı da sosyal bir an olmalı. Ekranda "takım sarı yüzdesi", "Kırmızıya en çok iten: Ahmet" gibi bir satır ve oyuncu adlarını taşıyan bir gazete manşeti ("Stajyer Mehmet damacanayla tarihe geçti") yer almalı. Content Warning, oyuncuların çektiği canavar videolarını .webm olarak dışa aktarmalarına izin vererek oyuncuyu kendi reklamcısına çevirdi ([Wikipedia](https://en.wikipedia.org/wiki/Content_Warning)). Borsacı Paniği'nde bunun ucuz hâli, manşeti ve günün fiyat eğrisini tek tuşla PNG olarak kaydetmek.

### Bahamalar kataloğu takım teçhizatına, yıldızlar kozmetiğe dönmeli

Mevcut kalıcı katalog tek oyunculu bir güç ilerlemesi: canlı grafik $300, koridor aynası $500, kırmızı hat $400, yedek sigorta $600. Online'da bu iki soru doğuruyor: kimin kaydı geçerli sayılacak ve yeni gelen oyuncu dezavantajlı mı kalacak? Çözüm, katalogu oturuma bağlı bir takım teçhizatına çevirmek. Takım her vardiya başında sabit bir "Bahamalar bütçesi"yle seçim yapar ve malzemeler rollere oturur: grafik Borsacının, ayna Gözcünün aracı olur, kırmızı hat ile sigorta takımın jokeri.

Kalıcı ödül ise PEAK'teki gibi başarımla kazanılan kozmetik olmalı. PEAK'te her rozetin bir kozmetik ödülü var ve rozetler karakterin üzerinde görünüyor ([PEAK Wiki](https://peak.wiki.gg/wiki/Badge)). Kravat, kol düğmesi, masa üstündeki Çorap Köpek peluşu ya da telefon zil sesi, "hiç kırmızı görmeden batır" veya "damacanayla iki sunucu birden" gibi rozetlere bağlanabilir. Takım arkadaşları gördüğü için çok oyunculu bir oyunda kozmetiğin sosyal değeri yüksek.

Yan seçenek olarak iki fikir birleştirilebilir: Gamble With Your Friends'in ortak banka hesabı ve ortak borcu ([Steam](https://store.steampowered.com/app/3892270/)) ile Buckshot Roulette'in "Double or Nothing"i ([Wikipedia](https://en.wikipedia.org/wiki/Buckshot_Roulette)). Sonuç bir "ortak Bahamalar hesabı" olur: vardiya sonunda takım komisyonunu bir sonraki şirketin sarı yüzdesine yatırır. Ama finans temalı co-op'ların kumar gibi algılanma riski var (aşağıdaki Broke Street yorumlarına bakın). Bu yüzden bu fikir ana yemek değil, baharat olarak kalmalı.

### Yeni modlar en ucuzdan en pahalıya sıralanabilir

Kanıtlara göre en ucuz ve en çok sevilecek iki ek, sonsuz bir "Kriz Masası" ile ayarlanabilir bir "Özel Vardiya". Lethal Company'nin her turda yükselen kotası "bir tur daha" ritmini kuruyor ([Wikipedia](https://en.wikipedia.org/wiki/Lethal_Company)). BOMBANANA'da en çok övülen şeylerden biri Endless ve Custom modlarının lansmanda hazır olması ([Steam incelemeleri](https://steamcommunity.com/app/4656000/positivereviews/?browsefilter=toprated&filterLanguage=english)). Gamble With Your Friends'in en çok oy alan olumsuz incelemesi ise turların fazla aceleci olduğunu söylüyor ve en az 10 dakikalık tur istiyor ([Steam incelemeleri](https://steamcommunity.com/app/3892270/negativereviews/?browsefilter=toprated&filterLanguage=english)).

Kriz Masası'nda holdingin şirketleri arka arkaya batırılır. Her şirket bir öncekinin kuralını taşır: önce modem, sonra kesinti, sonra devriye. Şüpheler şirketten şirkete geçer. Aralarda takım oylamayla bir "yönetim kararı" seçer: bir avantaj ve bir dezavantaj. Özel Vardiya ise bütün denge sayılarını zaten taşıyan `Ayarlar` sınıfını lobi ekranına açar, vardiya süresi de buna dahil.

Yayıncılar için bir "Küçük Yatırımcı Forumu" modu, Twitch sohbetini piyasaya çevirir. Her 30–45 saniyede bir oylama açılır ve sohbet dört seçenekten birini seçer: ödül haberi, panik satış, SPK'ya ihbar ya da sessizlik. Emsaller var: Vermintide 2 sohbete 30, 60 ya da 90 saniyede bir oy kullandırıyor ([Twitch Blog](https://blog.twitch.com/en/2019/03/08/a-twitch-integration-lets-the-viewers-call-the-shots-b5eae972d3ef/)), Jackbox 10.000'e kadar izleyiciyi oyuna katıyor ([Jackbox](https://jackboxgames.com/the-jackbox-party-pack-5-streamers-guide/)). Twitch Plays Pokémon sonrası entegrasyonların izleyiciyi "griefer"a çevirdiği eleştirisi ([Kill Screen](https://www.killscreen.com/was-twitch-plays-pokemon-anomaly-or-way-future/)) burada bir özelliğe dönüşüyor, çünkü sohbet yayıncının en büyük düşmanı olan piyasayı oynuyor.

Ama bu tür entegrasyonların satışa etkisine dair bağımsız veri yok. Bir oyuncuya göre de sistem ancak 10 kişiden kalabalık sohbetlerde çalışıyor ([Steam tartışması](https://steamcommunity.com/app/588650/discussions/0/3500920839586292192)). Bu yüzden katılım eşiğin altındaysa oyun normal rastgele olaylara dönmeli.

Yeni sanat gerektiren fikirler sona kalmalı:

- tebeşirle fiyat yazan bir "Tahtacı"nın olduğu 1990'lar borsa salonu,
- teleprompterdan sahte haber okunan bir 1999 TV stüdyosu,
- her oyuncunun bir vezne olduğu kurgusal bir "Banka Hücumu" şubesi,
- iki takımın birbirine sahte faks ve ihbar gönderdiği "Rakip Holding".

| Sıra | İş | Zorluk | Neden bu sırada |
|---|---|---|---|
| 1 | Ağ altyapısı, 2–4 kişilik co-op, mevcut 4 bölüm, rol çarkı, oyuncu sayısıyla ölçek | Orta (zorunlu) | Her şey buna dayanıyor |
| 2 | Herkese açık ve özel lobi, oyuncu atma (kick), ping çarkı, sandalye kapmaca, çift imzalı geri alım | Düşük | Flopların ölüm nedenlerini kapatır, mevcut kodu kullanır |
| 3 | Yakınlık sesi ve "müfettiş duyar" | Orta | En yüksek klip getirisi |
| 4 | Kriz Masası, Özel Vardiya, sonuç ekranı ve PNG | Düşük–Orta | "4–5 saatte bitti" şikâyetine cevap |
| 5 | Köstebek Vardiyası ve içeriden bilgi kartları | Orta | 4–6 kişilik lobilerin modu, çıkış sonrası güncelleme olabilir |
| 6 | Küçük Yatırımcı Forumu (Twitch) | Düşük–Orta | Yayıncıya dram üretir, kanıtı zayıf |
| 7 | Boğa vs Ayı | Orta | Yeni içerik gerekmeden gelen versus |
| 8 | Tahta, Canlı Yayın, Banka Hücumu | Orta + sanat bütçesi | Yeni oda ister |
| 9 | Müfettiş Sensin (1v3); NPC'li tam SpyParty sürümü en son | Orta / Yüksek | Denge ve animasyon maliyeti |

## 2026 pazarı aynı etikete uçurum kadar farklı sonuçlar verdi

### BOMBANANA! demosuyla kazandı, içeriğiyle eleştirildi

BOMBANANA! İstanbul merkezli Lefto Studio'nun işi. Stüdyonun başında, daha önce Liar's Bar ve We Are So Cooked üzerinde çalışmış 25 yaşındaki Ufuk Girit var ([Game Developer](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-), [CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)). Yayıncı TARK yine İstanbul'da, 2025'te kuruldu. Ludus Ventures liderliğindeki turda 2,5 milyon dolar yatırım aldı ve stüdyolardan hisse almıyor ([CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)).

Oyunun yolu şöyle ilerledi:

- **Haziran 2026:** Steam Next Fest'in en çok oynanan demosu oldu ([80.lv](https://80.lv/articles/the-top-10-most-played-steam-next-fest-demos-display-a-ton-of-variety)). Festival boyunca demoyu 675 binden fazla kişi oynadı ([Niche Gamer](https://nichegamer.com/bombanana-demo-tops-675000-players-during-steam-next-fest/)). Demo ayrı bir Steam uygulaması olarak duruyor ([Steam](https://store.steampowered.com/app/4747510/BOMBANANA_Demo/)).
- **Lansmana kadar:** Yayıncının iddiasına göre demo 6 milyonu aşkın oyuncuya ve 1 milyon istek listesine ulaştı ([Game Developer](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-)).
- **2 Eylül 2026:** Oyun $7.99 liste fiyatıyla çıktı. Lansman indirimi %38'di, fiyat $4.95'e indi ([Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)).
- **İlk günler:** **3 günde 500 bin** sattı ve satışların **%99'u Türkiye dışından** geldi ([CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)). 10 günde 1 milyonu geçti ([Mobidictum](https://mobidictum.com/turkish-made-bombanana-1-million-copies-10-days/)). Twitch'te 1 milyon saatten fazla izlendi ([Insider Gaming](https://insider-gaming.com/bombanana-surpassed-1-million-sales-in-10-days/)).

Gamalytic'in tahminleri 1,4 milyon kopya, 6,5 milyon dolar brüt gelir ve ortalama 2,9 saat oyun süresi. Oyuncu kitlesi PEAK ile %61, R.E.P.O. ile %57 örtüşüyor ([Gamalytic](https://gamalytic.com/game/4656000)). FXFX Studio ile yapılan resmî Roblox uyarlaması şirket rakamlarına göre 16 milyondan fazla ziyaret aldı. Mobil sürüm 9 Ekim'de çıktı ([GamesBeat](https://gamesbeat.com/?p=336135)).

Oyunu yayan şey kendi hesapları değildi. Lefto'nun X hesabının yalnızca 580 takipçisi var ve paylaşımlarının çoğu retweet ([X](https://x.com/leftostudio/status/2084297819649691722)). Oyunu taşıyan dört kanal oldu:

- **Küratörler:** IndieGameJoe'nun 2 Haziran paylaşımı 674 bin görüntülenme aldı ([X](https://x.com/IndieGameJoe/status/2061908799301038159)). Geliştirici aynı gün bu paylaşımın altına Next Fest çağrısı bıraktı ([X](https://x.com/leftostudio/status/2061910583973191887)).
- **Japon oyun medyası:** Denfaminicogamer'ın haberi 2,58 milyon görüntülenmeye ulaştı ([X](https://x.com/denfaminicogame/status/2062473336203174108)). Japonya'da kancayı "görmeyen, duymayan, konuşmayan üç maymun" atasözü taşıdı ([X](https://x.com/silkwormch/status/2061998952820637780)).
- **Yayıncılar:** VTuber'lar ve RDC gibi yayıncı grupları oyunu oynadı ([Reddit](https://www.reddit.com/r/RDCWorld/comments/1wl7yis/what_is_the_hardest_thing_you_had_to_watch_rdc_do/)).
- **Ücretli iş birlikleri:** #bombananapartner etiketli sponsorlu içerikler yapıldı ([TikTok](https://www.tiktok.com/@itskitdy/video/7682511698137320734)).

Türk medyası oyunu geç fark etti. Bir kullanıcı Haziran'da "Türk medyasında neden bu oyundan bahseden yok?" diye sordu ([X](https://x.com/bencebicayicek/status/2070148451166224544)).

Eleştiriler Borsacı Paniği için doğrudan ders. Oyun tüm dillerde yaklaşık 4.080 incelemede %96,4 olumlu ([Steam](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0)). Ama şikâyetler belli konularda toplanıyor:

- **İçerik kısa:** 30 bölüm 4–5 saatte bitiyor ([Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)). En faydalı övgülerden biri bile "Good for 4 hours or so… WE NEED STEAM WORKSHOP" diyor ([Steam incelemeleri](https://steamcommunity.com/app/4656000/positivereviews/?browsefilter=toprated&filterLanguage=english)).
- **Verimlilik komediyi öldürüyor:** Olumsuz incelemeler oyunun "fun in about 6/30 levels" olduğunu, takım iyi çalışınca da "its not funny anymore" hâline geldiğini yazıyor ([Steam incelemeleri](https://steamcommunity.com/app/4656000/negativereviews/?browsefilter=toprated&filterLanguage=english)).
- **Erişilebilirlik eksik:** Ses gerektiren sembol modülü işitme engelli oyuncuları dışlıyor (aynı kaynak).

Bir de açıklanamayan bir tutarsızlık var. 1 milyonun üzerindeki satış iddiasına karşılık inceleme sayısı çok düşük: satış/inceleme oranı 250–340'a 1, sektörde sık kullanılan 30–60'a 1'in çok üstünde. Satış rakamları bu yüzden temkinle okunmalı. Borsacı Paniği için çıkan dersler şunlar: rastgele olaylar ve iki yönlü hata alanı, iyi oynayan takımlarda bile kaosu canlı tutmalı. Yalnızca sesle verilen bilginin de mutlaka görsel bir karşılığı olmalı.

### How to Fish haftalık kliple büyüdü, güvenlik açığıyla yara aldı

How to Fish'i kurucuları Melvin Olsson ve Carl-Vilhelm Johansson olan küçük İsveç stüdyosu Dazed Games yaptı ([Automaton](https://automaton-media.com/articles/newsjp/20260821-461559/)). Oyun 20 Ağustos 2026'da $7.99'a çıktı, lansmanda fiyat $4.95'e indi ([Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)). 1–4 oyunculu, fizik tabanlı bir "balık tut, balık vur, balık sat" döngüsü var. Silahlar, bosslar, trickshot'lar ve kumar da bu döngünün parçası ([Steam](https://store.steampowered.com/app/4001890/)).

Rakamlar şöyle:

- Tüm zamanların eşzamanlı oyuncu zirvesi **373.971** ([DLCompare](https://www.dlcompare.com/gaming-news/how-to-fish-player-count-drops-but-isn-t-that-normal)).
- 12 Ekim'de 10 milyon "oyuncu" açıklandı ([Inven Global](https://www.invenglobal.com/articles/27082/how-to-fish-reaches-10-million-players-two-months-after-launch)). Gamalytic bunu 8,8 milyon kopya ve 41,9 milyon dolar brüt olarak tahmin ediyor ([Gamalytic](https://gamalytic.com/game/4001890)).
- Düşüş de hızlı. Ortalama eşzamanlı oyuncu Ağustos'ta 148.647, Eylül'de 32.419, son 30 günde 19.932. 26 Ekim'deki anlık sayı 12.841 ([SteamCharts](https://steamcharts.com/app/4001890)).

Arkada PEAK'in geliştiricisi Landfall'un finansman desteği var ([X](https://x.com/LandfallGames/status/2090461277835432311)). Ama küçük bir ekip için asıl ders stüdyonun kendi Instagram makinesi. Dazed, çıkıştan yaklaşık dört ay önce, 30 Nisan'dan itibaren haftalık 11–17 saniyelik klipler paylaştı. Her klibin üstünde tek satır "added X to the fishing game" yazıyordu. Öne çıkan örnekler:

- güneş balığı bossu (21 Mayıs): 1,58 milyon oynatma ([Instagram](https://www.instagram.com/reel/DYmE5ZzNO5n/)),
- çarkıfelek kumarı (12 Haziran): 1,07 milyon oynatma ([Instagram](https://www.instagram.com/reel/DZeul9iNd6q/)),
- çıkış klibi: 3,6 milyon oynatma ([Instagram](https://www.instagram.com/p/DcQ8eXNNNyj/)).

Stüdyo yorumlardan gelen istekleri bile videoyla cevapladı: "Add a shark boss 1v1" yorumu ekranda göründü ([Instagram](https://www.instagram.com/reel/DXwF3KmNCCn/)). IndieGameJoe'nun 19 Mayıs paylaşımı 3,19 milyon görüntülenme aldı ([X](https://x.com/IndieGameJoe/status/2056845353979171098)). Alıntılar bunu bir Subnautica 2 şakasıyla büyüttü ([X](https://x.com/Zedait/status/2056917277703032886)). Player.One başarıyı iki cümleyle özetliyor. Birincisi düşük fiyat: "Low pricing… removes friction from multiplayer word of mouth". İkincisi oyuncuların yarattığı anlar: "developers provide the systems, but players create many of the memorable moments themselves" ([Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)).

Yara aldığı yer ise ağ. En çok oy alan olumsuz inceleme (947 faydalı oy), lobiye bir yabancının bağırarak girdiğini, patlamaya başladığını ve sonunda herkesin oyundan atıldığını anlatıyor: "Clearly something is not secure on the backend" ([Steam incelemeleri](https://steamcommunity.com/app/4001890/negativereviews/?browsefilter=toprated&filterLanguage=english)). Özel oturumlar ve 8 kişilik lobi ancak sonraki yamalarla geldi ([Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910)). Kayıt kaybı ve "bir saatte bitiyor" şikâyetleri de var. Solo oyun ise "a lot flatter" bulunuyor ([GamingOnLinux](https://gamingonlinux.com/2026/08/how-to-fish-is-another-brilliantly-funny-online-co-op-game)). Ders şu: özel/arkadaş lobisi ve oyuncu atma lansmanda hazır olmalı. Host-yetkili mimari de bu tür baskınlara karşı ilk savunma.

### Tutanlarla tutmayanları fikir değil uygulama ayırdı

| Oyun | Liste fiyatı | Lobi | Zirve eşzamanlı | Tek cümlelik kanca | Sonuç | Kaynak |
|---|---|---|---|---|---|---|
| MECCHA CHAMELEON | $5.99 | 2–10 | 340.534 | Bedenini boyayıp sahneye karış | 16 günde 10M satış, pazarlama harcaması yok | [GosuGamers](https://www.gosugamers.net/entertainment/news/78702-viral-indie-hit-meccha-chameleon-reaches-10-million-sales-in-just-16-days) |
| How to Fish | $7.99 | 1–4 → 8 | 373.887 | Balık + silah + kumar | 10M oyuncu | [SteamCharts](https://steamcharts.com/app/4001890) |
| Gamble With Your Friends | $7.99 | 1–6 | 42.848 | Ortak banka hesabı, ortak borç | 1 haftada 1M | [GosuGamers](https://www.gosugamers.net/entertainment/news/78409-gamble-with-your-friends-sells-one-million-copies-in-a-week) |
| Shift At Midnight | $9.99 | 1–3 | 37.590 | Müşterilerden hangisi insan değil? | Tek kişilik geliştirici, tahmini 2M | [SteamCharts](https://steamcharts.com/app/3722330), [Gamalytic](https://gamalytic.com/game/3722330) |
| Super Battle Golf | ~$8 (lansman) | 1–8 | 20.395 | Herkesin aynı anda vurduğu bazukalı golf | Mart'ta ~800 bin | [GameDiscoverCo](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience) |
| BOMBANANA! | $7.99 | tam 3 | ~17–23 bin | Kör/sağır/dilsiz bomba imhası | 10 günde 1M | [Mobidictum](https://mobidictum.com/turkish-made-bombanana-1-million-copies-10-days/) |
| Don't Panic! It is Just Turbulence | $7.99 | co-op | 230 | Pilot ve kule iletişim bulmacası | %73 olumlu, tahmini ~98 bin | [SteamCharts](https://steamcharts.com/app/4187140), [Gamalytic](https://gamalytic.com/game/4187140) |
| WE ARE SO DEAD | $7.99 | co-op | — | Ölü oyuncu Ouija tahtasıyla yol gösterir | %73,7 olumlu, tahmini ~37 bin | [Gamalytic](https://gamalytic.com/game/4796830) |
| Frog Sqwad | $7.99 | 8 | 930 | 8 kişilik co-op | %72 olumlu, Eylül ortalaması 22 oyuncu | [SteamCharts](https://steamcharts.com/app/3989960) |
| Crashout Crew (Aggro Crab) | $7.99 | 4 | 819 | Depo kaosu | Tanınan bir stüdyo bile kurtaramadı | [SteamCharts](https://steamcharts.com/app/3583210) |

Asimetrik iletişim alt türü 2026'da üç kez denendi. BOMBANANA tuttu, Don't Panic! ve WE ARE SO DEAD tutmadı. Fark fikirde değil uygulamadaydı. BOMBANANA'nın lansmanda 30 bölümü, Endless ve Custom modları, herkese açık lobisi, 15 dili ve milyonlarca kişinin denediği bir demosu vardı. Don't Panic! için en çok oy alan şikâyetler "it doesn't match the demo even a little bit… cheap rip off" ve "Some puzzles are literally copied from Keep Talking" ([Steam incelemeleri](https://steamcommunity.com/app/4187140/negativereviews/?browsefilter=toprated&filterLanguage=english)). WE ARE SO DEAD'de oyuncular "you can't play unless its with your steam friends… ill wait for public lobbies" diye yazdı ([Steam incelemeleri](https://steamcommunity.com/app/4796830/positivereviews/?browsefilter=toprated&filterLanguage=english)). Frog Sqwad "NO tutorial… NO saves" eleştirisi aldı ([Steam incelemeleri](https://steamcommunity.com/app/3989960/negativereviews/?browsefilter=toprated&filterLanguage=english)). Yapay zekâyla sesleri puanlayan Mimic Party ise "Ai Slop, voice detection makes no sense" yorumlarıyla karışık puana düştü ([Steam incelemeleri](https://steamcommunity.com/app/5053820/negativereviews/?browsefilter=toprated&filterLanguage=english)). Kısacası fiyat tek başına kurtarmıyor. $5.99–7.99 bandında batan oyun çok.

Pazar doymuş değil, ama hızlı tüketiyor. Chris Zukowski'ye göre "A genre doesn't get 'Saturated.' Instead the audience is 'Hungry.'" Friendslop nişinin toplam eşzamanlı oyuncu sayısı Lethal Company'de ~197 binden R.E.P.O.'da ~281 bine, MECCHA'da ~350 bine çıktı. Hitler bu nişin yaklaşık yarısını alıyor, sonra 3–9 ayda ~%10'a düşüyor. Zukowski'nin bir notu da küçük ekipler için rahatlatıcı: "As long as you present a funny fantasy, your controls, physics, collision detection don't have to be perfect" ([How To Market A Game](https://howtomarketagame.com/2026/07/30/is-friendslop-saturated)). AppMagic'e göre bu oyunlarda 30 günlük tutma oranı ~%3. Bu rakam yalnızca bir arama özetinden geliyor ([Game Industry Library](https://gameindustrylibrary.com/research/shared/6-how-has-the-friendslop-genre-evolved)).

Uzun yaşayanlar büyük güncellemelerle tekrar zirve yapıyor. PEAK'in aylık zirvesi Temmuz 2026'da 24.784'ten Ağustos'ta **122.714**'e çıktı ([SteamCharts](https://steamcharts.com/app/3527290)). R.E.P.O.'nunki Nisan'da 55.540'tan Mayıs'ta **115.319**'a çıktı ([SteamCharts](https://steamcharts.com/app/3241660)). How to Fish de ilk içerik güncellemesini çıkıştan yaklaşık dört hafta sonra yayınladı ([GamingOnLinux](https://www.gamingonlinux.com/2026/09/the-truly-hilarious-co-op-game-how-to-fish-gets-a-first-content-update/)). Borsacı Paniği'nin çıkış planı da birkaç haftada bir yeni şirket ya da mod getiren bir güncelleme takvimini baştan içermeli.

### Türk hitleri evrensel fanteziye yaslandı, ofis-borsa teması kalabalıklaşıyor

Türk ekiplerin son büyük Steam başarılarından hiçbiri "Türk mizahı"na dayanmıyor. Liar's Bar'ı yapan Curve Animation, Ankara'da kurulmuş bir animasyon şirketi ve bu onun ilk tam oyunu. Oyun 21 Ekim 2024'te 113.798 eşzamanlı oyuncuya ulaştı. İncelemelerinin ~%80'i İngilizce ve Çince, Türkçe incelemelerin payı yalnızca %3,28 ([Game World Observer](https://gameworldobserver.com/2024/10/21/liars-bar-100k-ccu-steam-curve-animation-turkey-success)). Satış tahminleri ise birbirinden çok uzak: Gamalytic 8,3 milyon kopya diyor ([Gamalytic](https://gamalytic.com/game/3097560)), Raijin 2,2 milyon ([Raijin](https://raijin.gg/app/3097560/Liars_Bar)). Nokta Games'in Supermarket Simulator'ı bir yıl dolmadan 3 milyon sattı ([DonanımHaber](https://www.donanimhaber.com/supermarket-simulator-satis-rekorlari-kiriyor--184617)). Kebab Chefs! 4 kişilik co-op ve 16 dille çıktı ([Steam](https://store.steampowered.com/app/1001270/)).

Hepsinin ortak noktası evrensel bir fantezi ve çok dilli bir lansman. Kültürel tat en fazla tema düzeyinde kalıyor, kebap gibi. TARK'ın kurucu ortağı İlker Ergen, BOMBANANA'nın sonucunun Türk ekiplerin global PC ve konsol pazarında daha fazla başarı yaratabileceğini gösterdiğini söylüyor ([CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)). Yerli oyuncunun iyi niyeti de gerçek ama kısa ömürlü. Bir r/GeymingTr gönderisi zayıf bir oyuna "türk yapımı bir oyun olduğu için 10/10" verirken aynı cümlede tasarım sorunlarını sayıyor ([Reddit](https://www.reddit.com/r/GeymingTr/comments/1tp4py5/erzurumu_bitirdim/)).

Tema tarafında ise pencere daralıyor. Rakipler şunlar:

- **Screen Stocks** (Oro Interactive, 27 Ekim 2026): "an online multiplayer trading game featuring a real-time simulated market. Buy, short, and sell stocks… Team up with other traders or outsmart them all" ([Steam](https://store.steampowered.com/app/4356780/)).
- **Broke Street:** Wolf of Wall Street havasında, brokerler üzerine bir co-op. Steam sayfası 22 Eylül'de açıldı ([X](https://x.com/driko_dev/status/2102429703667630205)). TikTok tanıtımı 719,8 bin oynatma ve %4,6 paylaşım oranı aldı. Yorumlardan biri oyunu "Sooo gamble with your friends except its a job?" diye özetliyor ([TikTok](https://www.tiktok.com/@thetweek_/video/7689596530667293975)).
- **Office Chaos:** "a 1-4 player co-op office game… 8-minute workdays as a clumsy intern… climb from Intern to CEO" ([Steam](https://store.steampowered.com/app/4296640/)).
- **Gopher It: Office Intern Simulator:** 9 Kasım'da çıkıyor ([Steam](https://store.steampowered.com/app/5398160/)).

Ekim 2026 Next Fest'te en çok oynanan co-op demosu, asimetrik bir sınıf kovalamacası olan Worst Class Ever oldu: zirvede 27.684 oyuncu ([AccountShark](https://accountshark.net/blog/steam-next-fest-october-2026-most-played-demos-what-to-play-before-it-ends)).

Borsacı Paniği'nin ayrışması dört noktaya dayanmalı:

1. Amaç kazanmak değil **batırmak**.
2. Çok hızlı batırmak polisle cezalanıyor, yani ortada bir **zamanlama** oyunu var.
3. Temiz çizgi film görünümüne karşı **1999 + PSX** estetiği.
4. Oyun "kumar" değil, "sabotaj ve soygun" olarak anlatılmalı.

"Şirketi kontrollü batır" nişi hâlâ boş. Finans temalı co-op nişi ise doluyor.

## İnsanlar oyunu değil, arkadaşının hatasını paylaşıyor

### X'te alıntı, TikTok'ta paylaşım, Reddit'te espri kazanıyor

2026'nın en büyük co-op dalgası sosyal medyada üç içerik türüyle yayıldı:

- küratörlerin "you and your friends…" diye başlayan tek cümlelik tanıtımları,
- yayıncıların bölünmüş ekranlı (üstte yüz, altta oyun) başarısızlık klipleri,
- geliştiricinin kendi kısa "şunu ekledim" klipleri.

Tepe noktası Dear Passengers duyurusu oldu: @nexindie'nin paylaşımı **47,2 milyon** görüntülenmeye ulaştı ([X](https://x.com/nexindie/status/2076850974845509791)). Dexerto, fragmanın bir günden kısa sürede 40 milyon görüntülenme ve 500 bin istek listesi topladığını yazdı ([X](https://x.com/Dexerto/status/2077460713602174999)). Küçük hesaplar da patlayabiliyor. 507 takipçili bir hesabın How to Fish klibi 1,3 milyon oynatma aldı ([TikTok](https://www.tiktok.com/@missedchris/video/7676545516712316174)). 3,2 bin takipçili bir hesabın "POV: You And The Bois…" klibi 2,2 milyon oynatma ve %4,6 paylaşım oranı yakaladı ([TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358)). Yani kaldıraç hesabın büyüklüğü değil, klibin kendisi.

X'te co-op talebinin en net sinyali alıntı tweet. İnsanlar paylaşımı alıntılayıp arkadaşlarını ya da yayıncıları çağırıyor. Dear Passengers'ı alıntılayan "Have to get the boys to play this oh my gosh" paylaşımı **85.939 beğeni** ve 10,4 milyon görüntülenme aldı ([X](https://x.com/Onepeg/status/2076898262523466082)). Aynı gönderinin olumsuz alıntıları da büyük:

- "The single use plastic of game genres." (67.926 beğeni) ([X](https://x.com/ChristinaTasty/status/2076951265972543511))
- "Type of game you and your boys play for 2 days have the time of your life and never touch again" (24.608 beğeni) ([X](https://x.com/OvOBrezzzy/status/2077085697245159614))

Savunma da geliyor: "since when was fun not allowed?" (7.582 beğeni) ([X](https://x.com/AzasYT/status/2076902272932438302)). IndieGameJoe'nun formülü sabit: tek cümlelik önerme, 3–5 madde ve "It's called X". Joe bir paylaşımının altına şunu yazmış: "Couldn't find the devs here on X, so if anyone does, let me know" ([X](https://x.com/IndieGameJoe/status/2107863974343844174)). Bu da geliştiricinin bulunabilir olması ve hemen cevap vermesi gerektiğini gösteriyor.

Reddit'te öne çıkan format, tek bir mekaniği gösteren kısa video ile "We made a game where…" diye başlayan bir başlık. İki kişilik bir ekibin kötü adamı oynattığı platform oyunu klibi 17.395 puan aldı ([Reddit](https://www.reddit.com/r/IndieDev/comments/1wq043w/were_sick_of_platformers_so_we_made_one_where_you/)). En çok oy alan yorumlar "wishlisted" demiyor, ya espri yapıyor ya da somut "juice" eleştirisi getiriyor. Bir yorum "it's unsatisfying that they just vanish with no effect or animation" dedi ve 206 oy aldı. Geliştiricinin "will add some VFX" cevabı da 143 oy topladı ([Reddit](https://www.reddit.com/r/indiegames/comments/1wwluai/comment/pdlu4ou/), [Reddit](https://www.reddit.com/r/indiegames/comments/1wwluai/comment/pdlucnr/)). Bir hiciv oyununa gelen 549 oylu öneri de şöyle: "the rocket shouldn't successfully launch, it should explode in the middle and money falls out" ([Reddit](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8kqcyn/)). Borsacı Paniği için anlamı açık: hisse sıfıra indiği anda ekran sarsıntısı, ses ve kâğıt yağmuru içeren bir final şovu klipten önce hazır olmalı.

"Friendslop" etiketine Reddit'te gelen yüksek oylu tepkilerin çoğu talep tarafında. 2.816 oylu bir yorum şöyle: "took a simple gamemode, gave it a genuinely unique twist and sold it for a cheap price" ([Reddit](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otx4r6d/)). Bir başkası beş dolarlık oyunu "the cost of a single beer" diye anlatıyor ([Reddit](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otxrdru/)). Fiyat şakası bile bir eşik veriyor: "$8 is 10 bucks, but $7.99 is 5 bucks" ([Reddit](https://www.reddit.com/r/coaxedintoasnafu/comments/1t7ofcf/comment/okqoyhu/)). Yorgunluk ise türün kendisine değil, klonlara karşı: "Just like the million clones of Lethal Company" (435 oy) ([Reddit](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow23dsu/)).

r/gamedev'de oyunun kendisi değil, rakamları ve dersleri ilgi görüyor. Örnek olarak iki kişilik bir ekibin "Sir, We Have an Orc Problem" gönderisi:

- 4 ayda yapılan oyun ilk 24 saatte **361.657 dolar brüt** yaptı.
- Erken ve çirkin prototipin TikTok/Shorts klipleri 100 binden fazla izlendi.
- Konsept çizimle açılan Steam sayfası ilk gün 900 istek listesi topladı.
- Ardından açık playtest, demo ve Next Fest geldi.
- Pazarlamaya harcanan tek para $200'dı ve ekip ona bile "not worth it" diyor ([Reddit](https://www.reddit.com/r/gamedev/comments/1v9z4vi/we_made_361657_gross_revenue_in_the_first_24/)).

RV There Yet? de bir game jam projesiydi. CEO'su yılda 20 bin kopya bekliyordu, oyun 8 günde 2 milyon sattı ([Reddit](https://www.reddit.com/r/gaming/comments/1uej5y7/you_just_look_at_the_number_and_go_what_happened/)). Borsacı Paniği'nin itch.io jam kökeni de "jam'den Steam'e" diye anlatılabilir bir hikâye.

TikTok'ta co-op talebinin ölçüsü yorumdaki etiket değil, paylaşım sayısı (DM ile arkadaşa göndermek). Örnekler:

- @friendslopgaming'in How to Fish tanıtımı 5,5 milyon oynatmada 164,7 bin paylaşım aldı, yani %3 ([TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829)).
- Ücretli bir Fish & Ships tanıtımı 1,4 milyon oynatmada yalnızca 131 paylaşım aldı ([TikTok](https://www.tiktok.com/@doublemoosegames/video/7694192223742692630)). Kancasız ücretli erişim paylaşım üretmiyor.

Yayıncı kliplerindeki viral an hep rol kısıtından doğan bir yanlış anlaşılma. BOMBANANA klibinin altındaki "Muted watching them fight:" yorumu tek başına **90.070 beğeni** aldı ([TikTok](https://www.tiktok.com/@raechef/video/7682385129913765142)).

Instagram'da açık bir etiketleme çağrısı işe yarıyor. Açıklamasında "Tag the friend who's going to ruin every delivery 👇" yazan bir reelde ilk 15 yorumun 8'i arkadaş etiketiydi ([Instagram](https://www.instagram.com/p/DeRVHHYImmM/)). Tüm platformlarda aynı itirazlar tekrar ediyor:

- **Roblox kopyası beklentisi:** "yo I can't wait for a roblox copy" (5.130 beğeni) ([TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829)). Left! Left! LEFT!'in bir Roblox kopyasının klibi, IndieGameJoe'nun paylaşımından iki gün sonra 12,2 milyon oynatma aldı ([Instagram](https://www.instagram.com/p/DeQRFaWREw-/)). MECCHA'nın Roblox klonları da üç haftada toplamda orijinalin günlük oyuncu sayısını geçti ([Reddit](https://www.reddit.com/r/dataisbeautiful/comments/1uogveo/oc_peak_daily_players_the_steam_game_meccha/)).
- **Tek oyunculu oyunlara "is it multiplayer?" sorusu** ([Instagram](https://www.instagram.com/p/Db8b1rURc9R/)).
- **Bitmek bilmeyen "game name?" soruları.**

Hassas noktalar da belli. r/Games'te yapay zekâyla birebir kopyalanan oyunlara tepki gösteren bir yorum 1.942 oy aldı ([Reddit](https://www.reddit.com/r/Games/comments/1xaq26q/comment/phvjqix/)). Ekim Next Fest'in en çok etkileşim alan derlemesi, yapay zekâ kullanan oyunları kırmızıyla işaretliyordu ([X](https://x.com/MurphyObv/status/2112626170952888474)). Başlığa "(no AI)" yazmak bile pazarlama unsuru oldu ([Reddit](https://www.reddit.com/r/IndieGaming/comments/1sthkel/making_a_cat_for_my_game_from_scratch_no_ai/)). Gerçek kişilere gönderme ise virallikle birlikte ters tepiyor: Dear Passengers fragmanındaki Epstein göndermesi eleştiri topladı ([X](https://x.com/Dexerto/status/2077460713602174999)).

Türkiye'de borsa 2026 sonbaharında gerçek bir yara. Mizah gösterişçi "borsacı profil"e yöneliyor: "borsacı profiller şaşırtmıyor" paylaşımı 9.271 beğeni ve 715 bin görüntülenme aldı ([X](https://x.com/jesafarin/status/2076749315805008308)). Bir de "BATTIK BATTIK" türünden kendiyle dalga geçme var ([X](https://x.com/azadtrendanaliz/status/2112926994232930317)). Deprem sonrası geçen bir oyuna gelen "milletin travması bu" tepkisi ([TikTok](https://www.tiktok.com/@deyzdayss/video/7667656477074541845)) aynı riski gösteriyor. Borsacı Paniği'nin Türkçe mizahı kaybeden küçük yatırımcıyı değil, kaçan CEO'yu ve guruyu hedef almalı.

### Tutmuş fikri tek twist'le yeniden sunmak

Başarılı remiksler kanıtlanmış bir çekirdek döngüyü koruyup üstüne tek ve kolay anlatılan bir twist ekledi. Zukowski'nin uyarısı burada önemli: kanca oyunu ayırt ediyor, ama insanlar satın alma nedenini nadiren kanca olarak söylüyor. Genelde "because I like the genre" ya da "my friend recommended it" diyorlar ([How To Market A Game](https://howtomarketagame.com/2019/12/23/know-your-games-anchor/)). Simon Carless friendslop hitlerini "carefully placed bets on 'theme and format to have fun in'" diye tanımlıyor ([GameDiscoverCo](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience)).

Exit 8'in geliştiricisi de kopyayla türün sınırını çiziyor. Aynı mekânı ve aynı sistemi kullanmadıkları sürece taklitçilerle sorunu yok ve bu oyunlar için "Exit 8-like" adını öneriyor ([Automaton](https://automaton-media.com/en/news/20231225-24850/)). Örnekler bu sınırı doğruluyor:

- Content Warning, Lethal Company'nin "dışarı çık, topla, dön" döngüsüne viral video çekmeyi ekledi. 24 saatlik ücretsiz dağıtımdan sonra bile 1 milyon sattı ([Neowin](https://www.neowin.net/news/content-warning-still-sold-1-million-copies-on-steam-after-it-gave-away-66-million-for-free/)).
- Buckshot Roulette itch.io'dan Steam'e geçti ve iki haftada 1 milyon sattı ([Wikipedia](https://en.wikipedia.org/wiki/Buckshot_Roulette)).
- PEAK bir jam'den sonra 4 ayda bitti ([Outlook Respawn](https://respawn.outlookindia.com/gaming/gaming-news/from-game-jam-to-10-million-units-indie-hit-peak-success)) ve 6 günde 1 milyon sattı ([CGMagazine](https://www.cgmagonline.com/news/steam-peak-sells-1-million-copies/)).

Don't Panic!'in "bulmacaları Keep Talking'den kopyalanmış" eleştirisi ise sınırın öbür tarafı.

| Tutmuş fikir (oyun) | Borsacı Paniği'ndeki karşılığı | Neyi değiştiriyoruz |
|---|---|---|
| Duyu kısıtı (BOMBANANA!) | Borsacı görür ama dokunamaz, Sahacı dokunur ama göremez | Bomba yerine hisse, bulmaca yerine zamanlama |
| Biri sürer, öteki yolu söyler ([Left! Left! LEFT!](https://x.com/IndieGameJoe/status/2107862929051984015)) | Borsacı fiyatı okur, Sahacılar uygular | Ralli yerine borsa |
| Sesini duyan düşman (Lethal Company) | Müfettiş konuşmayı duyar | Canavar yerine bürokrat, ölüm yerine şüphe |
| Trickshot primi (How to Fish) | Uzaktan damacana isabetine ve müfettişin arkasındaki sabotaja prim | Silah yerine ofis eşyası |
| Artan kota (Lethal Company) | Kriz Masası | Kotayı doldurmak yerine şirket zinciri batırmak (ters kota) |
| İki kişilik onarım (Among Us) | Çift imzalı geri alım | Onarım yerine fren |
| Saklambaç (Prop Hunt, MECCHA) | Sandalye kapmaca | Eşya kılığı yerine "çalışıyormuş gibi" oturmak |
| Oyuncuya kayıt ürettirme (Content Warning) | Gazete manşeti ve günün grafiği PNG'si | Video yerine 1999 gazetesi |
| Ortak hesap (Gamble With Your Friends) | Ortak Bahamalar hesabı (yan seçenek) | Kumar yerine "çift ya da hiç" komisyon |

Borsacı Paniği'nin kendi twist'i tersine çevrilmiş kota: şirketi batır, ama çok hızlı değil. Bu twist, "Lethal Company klonu" görünme riskine karşı en güçlü kalkan. Bu yüzden her başlıkta ve klipte öne çıkarılmalı.

### Klip, pitch ve ton

Küratörlere gönderilecek tanıtım metni IndieGameJoe şablonuna uymalı ve ilk karede "online co-op" vaadini taşımalı. Tek oyunculu ofis kliplerine gelen ilk soru hep "is it multiplayer?".

```
EN (küratör): A 2–4 player co-op game where you and your friends are interns
who must crash your company's stock from $100 to $0 before the shift ends —
but crash it too fast and the Financial Police raid the office.
- One friend watches the ticker
- The others shred files, punch keyboards for fake news, throw water jugs at servers
- The inspector can HEAR you
Would you play this? It's called Borsacı Paniği.

TR: 1999. CEO kaçtı. Mesai bitmeden hisseyi sıfırlayın — ama çok hızlı
batırırsanız Mali Polis basar. Ve müfettiş sizi duyuyor.
```

30 saniyelik bir klip şablonu şöyle kurulabilir:

- **0. saniye:** Ekranda "4-PLAYER CO-OP: CRASH YOUR COMPANY'S STOCK — BUT NOT TOO FAST" yazısı. Bir arkadaş klavyeye yumruk atar, grafik sert düşer.
- **3–15. saniyeler:** Sabotaj montajı.
- **15–25. saniyeler:** İki damacana üst üste gelir, fiyat kırmızıya geçer ve "FINANCIAL POLICE" kapıyı kırar.
- **Son iki saniye:** "Borsacı Paniği on Steam 👍" ve "Tag the friend who'd crash it too fast 👇".

How to Fish'in haftalık geliştirici klibi modeli birebir uygulanabilir: 11–17 saniye, üstte tek satır ("added a fax machine you can throw at your coworker"), sabit bir açıklama. Yorumlardan gelen istekler de videoyla cevaplanır.

Uluslararası kliplerde "borsacı" kelimesi anlaşılmaz. Evrensel imge düşen grafik ve panik, polis de "Financial Police / SEC raid" olmalı. BOMBANANA Japonya'da üç maymun atasözüyle kendi kendini anlattı. Borsacı Paniği'nin dilsiz imgesi de "line goes down" mizahı. Oyunun içine bağırmaya uygun kısa komut kelimeleri ("YAVAŞ!", "SARI BÖLGE!", "POLİS!") koymak alıntılanabilir replik üretir. Viral bir klip ile Steam sayfası ve demo arasındaki süre de kısa olmalı, çünkü Roblox kopyaları birkaç gün içinde geliyor.

## Yapım ve analiz için araç kutusu

### Steam P2P yığını ağ maliyetini sıfırda tutar

Önerilen yığın şu: Netcode for GameObjects 2.13.x, Facepunch.Steamworks, Facepunch Transport, Steam lobileri ve Steam Datagram Relay. Bu yığının arkasında kanıtlanmış bir emsal var: Lethal Company'nin dosyaları arasında NGO kütüphaneleri ve NGO için bir Facepunch transport'u bulunuyor ([Advanced Uninstaller](https://www.advanceduninstaller.com/Lethal-Company-dc631c712e06f0c9f0f2575d05def46d-application.htm)).

NGO 3.0, Netcode for Entities'i zorunlu bağımlılık olarak projeye getiriyor ([GitHub](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/releases/tag/NGOv3.0.0)). Koddan kurulan küçük bir proje için 2.13 hattıyla başlamak daha güvenli. Topluluk transport'u Facepunch.Steamworks'ün eski 2.3.2 sürümünü paketliyor ([GitHub](https://github.com/Unity-Technologies/multiplayer-community-contributions/tree/main/Transports/com.community.netcode.transport.facepunch)). Bu sürüm farkı kurulumda kontrol edilmeli.

Steam tarafı neredeyse hazır. SDR oyuncuların IP adreslerini gizliyor ve bağlantı kurulduktan sonra "Steam will take care of everything else" ([Steamworks](https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay)). Lobiler 250 kullanıcıya kadar çıkabiliyor ve overlay üzerinden davet destekliyor ([Steamworks](https://partner.steamgames.com/doc/features/multiplayer/matchmaking)).

Remote Play Together bir kısayol değil. Yalnızca yerel çok oyunculu ya da bölünmüş ekranlı oyunlarda çalışıyor ([Steamworks](https://partner.steamgames.com/doc/features/remoteplay)), bu oyunsa tek kameralı. Fizik için NGO'nun modeli işe yarıyor: otorite olmayan kopyalar kinematik çalışıyor ([Unity Docs](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.7/manual/advanced-topics/physics.html)). Öğütücü ve damacana tetikleri yalnızca sunucuda çalışmalı. Unity 6.3+ ile gelen Multiplayer Play Mode 3.0, editörde 4 oyuncu ve ek olarak 4 yerel build ile test imkânı veriyor ([Unity Docs](https://docs.unity3d.com/Packages/com.unity.multiplayer.playmode@3.0/manual/index.html)).

| Yığın | Aylık ağ maliyeti (1K / 10K / 100K eşzamanlı) | Not |
|---|---|---|
| NGO 2.13 + Facepunch + Steam SDR | $0 / $0 / $0 | Lethal Company yığını. Host düşerse oturum biter, 180 sn'lik bölümde kabul edilebilir |
| NGO + Unity Relay | ≈$152 / ≈$1.592 / ≈$15.992 + bant ücreti | Steam dışı (ör. itch.io) online için B planı. İlk 50 ortalama eşzamanlı oyuncu ücretsiz ([Unity](https://unity.com/products/gaming-services/pricing)) |
| Photon Fusion 2 (Host) | $185 / ≈$2.900 / ≈$29.000 | En hızlı kurulum. Photon Voice ayrıca ücretli, fiyat sayfasının çelişkili sürümleri var ([Photon](https://www.photonengine.com/pricing)) |
| Mirror veya FishNet + Steam transport | $0 / $0 / $0 | Ücretsiz, ama Steam transport'ları 2024'ten beri güncellenmemiş |

Unity ve Photon rakamları resmî birim fiyatlardan yapılmış hesaplar. Photon zirve eşzamanlı oyuncuya, Unity Relay ise aylık ortalamaya göre fiyatlıyor, bu yüzden ikisi doğrudan karşılaştırılamaz.

R.E.P.O. ekibi PUN kullanmış ama bir dahaki sefere Fusion öneriyor ([Photon Blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)). PUN 2 artık yalnızca bakım modunda ([Photon Docs](https://doc.photonengine.com/pun/v2/getting-started/initial-setup)).

Ses için sıra şöyle olmalı: dikey kesitte Discord yeterli. Sonra ya tek seferlik ~$100–110'luk Dissonance ([Asset Store](https://assetstore.unity.com/packages/tools/audio/dissonance-voice-chat-70078)) ya da ücretsiz Steam Voice üzerine kurulacak kendi yakınlık katmanı. Vivox 5.000 eşzamanlı kullanıcıya kadar ücretsiz, sonrasında her 5.000'lik blok için ayda $2.000 alıyor ([Unity](https://unity.com/products/gaming-services/pricing)). Bu, 100 bin eşzamanlı oyuncuda ayda ≈ $33.000 eder ve viral bir başarıda öngörülemez bir faturaya dönüşür.

### Haziran 2027 Next Fest gerçekçi, Şubat riskli

Efor tahmini, ilk kez çok oyunculu oyun yapan tek bir geliştirici için yapıldı:

- 1. bölümün 2–4 oyunculu dikey kesiti: **5–7 hafta**
- dört bölümün tam online sürümü: toplam **12–17 hafta**
- hain modu: bunun üstüne **4–8 hafta**

Bunlar ölçülmüş değil, mühendislik yargısına dayanan rakamlar. Üç kişilik ekip sanat, yerelleştirme ve pazarlamayı bu sürede paralel yürütebilir, ama netcode işinin kendisi kolay bölünmez.

Steam lojistiğinin kendi süreleri var:

- Uygulama başına ücret $100. Oyun 1.000 dolar düzeltilmiş brüt gelire ulaşınca geri ödeniyor ([Steamworks](https://partner.steamgames.com/doc/gettingstarted/appfee)).
- İlk oyunlarda ödeme ile yayın arasında 30 günlük bekleme süresi var ([Steam Direct](https://partner.steamgames.com/steamdirect)).
- "Coming Soon" sayfası çıkıştan en az iki hafta önce yayında olmalı ([Steamworks](https://partner.steamgames.com/doc/store/coming_soon)).
- Demo ayrı bir App ID ve "Steam currently doesn't support multiplayer matchmaking between the full game and the demo" ([Steamworks](https://partner.steamgames.com/doc/store/application/demos)). Bu yüzden demo, demo sahiplerinin kendi aralarında oynayabileceği bir co-op olmalı.
- Playtest ücretsiz ve ayrı bir uygulama. Katılımcılar ana oyuna inceleme yazamıyor ([Steamworks](https://partner.steamgames.com/doc/features/playtest)). Online kodu stres testine sokmak için ideal.

Şubat 2027 Next Fest 22 Şubat–1 Mart arasında. Kayıt 10 Ocak'ta kapanıyor, demo ve mağaza sayfası 18 Ocak'a kadar incelemeye gitmeli. Bir oyun Next Fest'e yalnızca bir kez katılabiliyor ([Steamworks](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/feb_2027)). Haziran 2027 baskısı 14–21 Haziran'da, kayıt 25 Nisan'da kapanıyor ([Steamworks](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/june_2027)). Zukowski'nin verisine göre en az 2.000 istek listesi olmadan festivalden kayda değer bir sıçrama gelmiyor. Uyarısı da açık: "DON'T LAUNCH YOUR DEMO WITH NEXT FEST" ([How To Market A Game](https://howtomarketagame.com/2025/03/26/archive-january-2026-benchmarks-how-many-wishlists-can-i-get-from-steam-next-fest/)).

Bu yüzden takvim şöyle önerilir:

- **Kasım 2026:** şirket ve Steamworks hesabı
- **Aralık 2026:** Coming Soon sayfası ve haftalık klipler
- **Şubat 2027:** Playtest
- **25 Nisan 2027'ye kadar:** Next Fest kaydı
- **Haziran 2027:** cilalı co-op demoyla Next Fest
- **Temmuz–Eylül 2027:** çıkış

Beklentiler de gerçekçi tutulmalı. GameDiscoverCo'ya göre medyan ilk hafta satışı, çıkış günündeki istek listesinin 0,15 katı ([GameDev Reports](https://gamedevreports.substack.com/p/gamediscoverco-the-state-of-steam)). Zukowski'ye göre bir istek listesinin değeri de yarıya indi: ilk ay satış/istek listesi oranı 2020–22'de 0,45 iken 2023–25'te 0,22 ([Inven Global](https://www.invenglobal.com/articles/27273/steam-wishlist-inflation-value-of-1-wishlist-cut-in-half-but-predictive-power-remains-unchanged)). Yani 10 bin istek listesi, $7.99 fiyatla kabaca 1.500 ilk hafta satışı ve ~12 bin dolar brüt demek. Brütün net gelire nasıl eridiğini bir geliştiricinin "$560.000 brüt nasıl 73.000 dolara dönüştü" gönderisi anlatıyor ([Reddit](https://www.reddit.com/r/gamedev/comments/1wzv6kr/how_560000_in_steam_gross_revenue_turns_into_just/)).

Fiyat ve pazar için öneriler şunlar:

- **Fiyat:** $6.99–7.99 ve lansmanda %30–40 indirim.
- **Türkiye:** MENA-USD bölgesinde. Valve burada düşürülmüş USD fiyatı öneriyor ([Steam Destek](https://help.steampowered.com/faqs/view/2720-4EC7-B95A-1D2A)).
- **Almanya:** Oyunun görünmesi için yaş derecelendirmesi şart ([Steamworks](https://partner.steamgames.com/doc/gettingstarted/contentsurvey/germany)).
- **Yerelleştirme:** Önce İngilizce. Alinea'ya göre friendslop Next Fest kazananlarında demo oyuncularının %30'undan fazlası Brezilya'dan geldi ([Game Industry Library](https://gameindustrylibrary.com/research/shared/6-how-has-the-friendslop-genre-evolved)), bu yüzden ikinci sırada Brezilya Portekizcesi. Ardından Basitleştirilmiş Çince ve Rusça. BOMBANANA'nın Japon dalgası Japoncayı da düşünmeye değer kılıyor.

Yayıncı seçenekleri arasında üç isim öne çıkıyor. TARK hisse almadan finansman ve pazarlama desteği veriyor. Oro Interactive "We signed it on a concept pitch" diyor ([GameDiscoverCo](https://newsletter.gamediscover.co/p/how-two-friendslop-hits-got-the-audience)). Landfall'un yatırım kolu Evil Landfall da How to Fish'e destek verdi. Vergi tarafı ayrı bir iş. Bir muhasebeci yazısına göre bireyler W-8BEN'i doğru doldurursa ABD stopajı %30'dan %10'a iniyor ([MuhasebeTR](https://www.muhasebetr.com/yazarlarimiz/evrenozmen/0365/)). Bu konuda mali müşavire danışılmalı.

### Pazar ve trend analizi için siteler

| Araç | Ne için | Erişim |
|---|---|---|
| SteamDB | Eşzamanlı oyuncu, fiyat geçmişi, takipçi, yama geçmişi. Satış tahmini yok ([Steam Page Analyzer](https://www.steampageanalyzer.com/blog/steamdb-vs-steamspy-vs-vginsights)) | Ücretsiz. Bu araştırmada IP engeline takıldı |
| SteamCharts | Aylık ortalama ve zirve oyuncu, düşüş eğrisi | Ücretsiz |
| Steam'in kendi uçları | `GetNumberOfCurrentPlayers` (anlık oyuncu), `appreviewhistogram` (haftalık inceleme hızı), topluluk incelemelerinin "toprated" sayfaları (en faydalı övgü ve şikâyetler) ([örnek](https://store.steampowered.com/appreviewhistogram/4656000?l=english&review_score_preference=0)) | Ücretsiz |
| Gamalytic | Satış ve gelir tahmini, ortalama oyun süresi, kitle örtüşmesi ([Steam Page Analyzer](https://www.steampageanalyzer.com/blog/gamalytic-alternatives)) | $25–75/ay, ücretsiz katman var |
| VG Insights (Sensor Tower) | Çok platformlu tahmin ([Steam Page Analyzer](https://www.steampageanalyzer.com/blog/vg-insights-alternatives)) | Demo talebiyle |
| SteamSpy, Raijin, Steam Page Analyzer | Kaba sahip aralıkları, istek listesi karşılaştırması, gelir hesaplayıcı ([wishlist benchmark](https://www.steampageanalyzer.com/tools/wishlist-benchmark)) | Ücretsiz |
| GameDiscoverCo, How To Market A Game, Game Industry Library, Alinea | Bültenler, Next Fest ve istek listesi karşılaştırmaları, analist derlemeleri | Ücretsiz / ücretli katman |
| IMPRESS | İçerik üretici keşfi, otomatik basın kiti ([impress.games](https://impress.games)) | Erken erişimde ücretsiz |
| Keymailer, Lurkit, Woovit, Curator Connect | Yayıncılara anahtar dağıtımı ([Bugnet](https://bugnet.io/blog/how-to-send-steam-keys-to-streamers-safely)) | Keymailer $24,99/ay'dan başlıyor ([Creator-Hero](https://www.creator-hero.com/blog/keymailer-pricing-and-review)) |
| Stream Hatchet | Yayın izlenme verisi. Next Fest haftalarında demo kategorisi izlenmesi iki katına çıkıyor ([Stream Hatchet](https://streamhatchet.com/blog/promoting-steam-next-fest-demos-on-live-streaming/)) | Ücretli |
| Apify | Reddit, X, TikTok ve Instagram kazıyıcıları: `automation-lab/reddit-scraper`, `clearpath/reddit-post-comments-bulk-scraper`, `kaitoeasyapi/twitter-x-data-tweet-scraper-pay-per-result-cheapest`, `clockworks/free-tiktok-scraper`, `clockworks/tiktok-comments-scraper`, `apify/instagram-reel-scraper`, `apify/instagram-comment-scraper` | Kullandıkça öde. Bu araştırmanın sosyal ve Reddit taraması toplam ~$2 tuttu |

Tahminler araçlar arasında 2–5 kat ayrışabiliyor. Aynı dönem için R.E.P.O.'ya Gamalytic 3,1 milyon, VG Insights 1,5 milyon kopya dedi ([WN Hub](https://wnhub.io/news/indie/item-47358)). SteamSpy 2018'deki Steam gizlilik değişikliğinden beri yeni oyunları eksik sayıyor ([Steam Page Analyzer](https://www.steampageanalyzer.com/blog/steamspy-alternatives)). Bu yüzden her satış rakamı bir aralık olarak okunmalı. İnceleme hızı ve anlık oyuncu sayısı gibi Steam'in kendi verileri ise en güvenilir çapa.

### Bu ortamda hazır skill ve plugin'ler

Bu araştırmada üç araç doğrudan işe yaradı:

- **vidIQ bağlayıcısı:** Instagram ve TikTok'ta beklenenin üstünde performans gösteren ("outlier") içerikleri arama, profil reels'leri, yorumlar ve video dökümleri. Kancaların analizi buradan geldi.
- **Higgsfield'ın `virality_predictor` aracı:** Bir klibi yayınlamadan önce kanca gücünü, izleyici tutma riskini ve etkileşimi ölçmek için kullanılabilir.
- **Apify aktörleri:** Yukarıdaki tablodaki kazıyıcılar.

Unity tarafında şu skill'ler hazır:

- `unity:unity-package-management`: NGO ve Facepunch kurulumu.
- `unity:localization`: Gömülü Türkçe metinleri çıkarmak için. Tahmini iş 1–2 hafta.
- `unity:physics-3d-collision` ve `unity:optimize-audio`: Fizik ve ses tarafı.
- `unity:build-live-game`: Kriz Masası skor tabloları ve bulut kaydı.
- `unity:setup-multiplayer-services` ve `unity:setup-vivox-voice-chat`: Unity'nin kendi servislerine yönelik. Steam P2P yolunda gerekmiyorlar, yalnızca B planı ya da Vivox seçilirse işe yararlar.

Planlama ve analiz için de şunlar var:

- `anthropic-skills:deep-research`: bu raporun yöntemi.
- `product-management:product-brainstorming`: fikir üretimi.
- `product-management:competitive-brief`: Screen Stocks ve Broke Street takibi.
- `marketing:campaign-plan`: Next Fest öncesi plan.
- `design:research-synthesis`: playtest kayıtlarını özetlemek.
- `data:analyze`: Gamalytic'ten indirilen tabloları incelemek.

### Yeniden kullanılabilir prompt'lar

Yapay zekâ beyin fırtınasının bilinen zaafı modelin fazla "kabul edici" olması. Eleştiriyi açıkça istemek gerekiyor ([Roblox DevForum](https://devforum.roblox.com/t/game-ideation-with-chatgpt/2484078)). Ayrıca model satış rakamı uydurabiliyor, bu yüzden dış veri yapıştırmak şart.

Önerilen doğrulama sırası şöyle:

1. Prompt 4 ile etiket ve gelir taraması.
2. Prompt 1 ve 2 ile remiks ve twist seçimi.
3. MDA çerçevesiyle hedef duygunun netleştirilmesi ([MDA](https://users.cs.northwestern.edu/~hunicke/MDA.pdf)): burada hedef dostluk, meydan okuma ve komik başarısızlık.
4. Prompt 3 ile pitch'e saldırı.
5. itch.io'da iki haftalık bir co-op prototipi ve beş arkadaş grubunun kayda alınmış oturumları. Grubun en çok güldüğü an, klibin kendisi olur.

```
PROMPT 1 – Remiks soy ağacı
Rol: Steam pazarını bilen, eleştirel bir oyun tasarımcısı ve analist.
Oyunumuz: Borsacı Paniği. 1999 ofisi, CEO kaçtı; 2–4 oyuncu hisseyi mesai bitmeden
$100'dan $0'a indiriyor; çok hızlı düşerse Mali Polis basıyor (sarı bant). PSX görünüm,
Unity 6, 3 kişilik ekip, online co-op hedefi, $7.99.
1) Bize en yakın 8 başarılı Steam oyununu (2023–2026) listele: korunan çekirdek döngü,
   eklenen TEK twist, fiyat, ekip büyüklüğü, bilinen sonuç. Tahminleri "tahmin" diye
   işaretle; bilmediğin sayıyı uydurma, "bilinmiyor" yaz.
2) Aynı çekirdeği taşıyıp batmış 3 oyunu bul ve neden battıklarını yaz.
3) Hangi çekirdeği ödünç alırsak oyuncu bizi 10 saniyede anlar (anchor)?
Çıktı: tablo + en uygun 3 anchor.
```

```
PROMPT 2 – Online twist üretici ve eleyici
Anchor: "2–4 kişilik online co-op ofis kaosu, yakınlık sesi, paylaşılan sayaç".
Kısıt: yeni sanat neredeyse yok; mevcut 4 bölüm (öğretici, modem kopması, planlı kesinti,
devriye); host-yetkili Netcode for GameObjects.
20 farklı TEK twist öner (rol asimetrisi, ses, fizik, hain, versus, yayıncı). Her biri için:
- İngilizce tek cümlelik pitch ("You are... but...")
- 5 saniyelik klip anı: ekranda tam olarak ne oluyor, kim ne bağırıyor?
- Yapım maliyeti (S/M/L) ve netcode riski
- Neden SIKICI, TÜREV ya da KLON görünebilir (acımasız ol)
En iyi 5'i "klip potansiyeli × düşük maliyet × özgünlük" ile 1–5 puanla sırala.
```

```
PROMPT 3 – Acımasız yayıncı testi
Sen TARK, Oro Interactive ve Evil Landfall'da friendslop pitch'lerini değerlendirmiş,
çoğunu reddetmiş bir yayıncısın.
Pitch: [Steam kısa açıklaması + kanca cümlesi + fiyat + lobi boyutu + 30 sn'lik klibin dökümü]
(a) 10 saniyede anladın mı? (b) Bir yayıncı bunu neden ikinci kez açar?
(c) Dört arkadaş neden aynı akşam $7.99 öder? (d) Arkadaşı olmayan oyuncu ne yaşar?
(e) En güçlü 5 ret gerekçesi. (f) Her gerekçe için en ucuz düzeltme.
Övgü yazma; yalnızca risk ve düzeltme yaz.
```

```
PROMPT 4 – Steam etiket pazar boyutu ("Bunu biz yapabilir miyiz?")
Gamalytic/SteamCharts'tan yapıştırdığım tabloyu analiz et (oyun, çıkış, fiyat, inceleme,
% olumlu, zirve eşzamanlı, tahmini gelir, etiketler, lobi boyutu):
[CSV]
1) Etiket kombinasyonlarına göre medyan ve üst %25 gelir.
2) Her oyun için: "3 kişilik Unity ekibi 6–9 ayda yapabilir mi?" (evet/hayır + neden).
3) "Yapabiliriz" ve ">$50K kazandı" kesişiminde kaç oyun var, ortak özellikleri ne?
4) İnceleme hızındaki düşüş (son hafta / ilk hafta) ile 3. ay oyuncu sayısı ilişkili mi?
5) Araçlar arasında 2–5 kat fark olabileceğini her sonuçta belirt.
```

```
PROMPT 5 – Sosyal dinleme: yorum ve paylaşım analizi
Aşağıda TikTok/Instagram/X gönderilerinin metrikleri ve en çok beğenilen yorumları var
(Apify/vidIQ dışa aktarımı): [JSON/CSV: platform, hesap, takipçi, oynatma, beğeni,
paylaşım, yorum metni, yorum beğenisi]
1) Her gönderi için paylaşım/oynatma oranını hesapla; ilk 3 saniyedeki kancayı (ekran
   yazısı, ses, eylem) sınıflandır.
2) Yorumları kümele: arkadaş/yayıncı çağırma, klibe şaka, tasarım önerisi, "Roblox
   kopyası", platform/fiyat sorusu, friendslop alayı, yapay zekâ şüphesi. Her kümenin
   payını ve en çok beğenilen 3 örneğini ver.
3) Borsacı Paniği için 5 klip fikri ve 3 kaçınılacak şey yaz.
Sayı uydurma; yalnızca verilen veriden hesapla.
```

```
PROMPT 6 – Klip ve Next Fest planlayıcı
Oyun: [özet]. Hedef: Haziran 2027 Next Fest'e (kayıt 25 Nisan 2027) en az 7.000 istek
listesiyle girmek.
1) Oyundaki 10 klip anı: 3 sn'lik kanca metni (EN + TR), ekrandaki olay, bitiş
   (başarısızlık ya da ödül) ve "Tag the friend who…" çağrısı.
2) 30 haftalık takvim: haftada 3–5 dikey video, haftalık "added X to the office" klibi,
   Coming Soon, Playtest, demo, küratör ve yayıncı temasları (IndieGameJoe, friendslop
   hesapları, Japon oyun medyası, Türk öneri hesapları).
3) Haftalık metrikler (istek listesi/gün, paylaşım/oynatma, demo medyan oynama süresi)
   ve formatı değiştirme eşikleri.
4) EN, PT-BR, ZH-CN, RU, JA başlık önerileri.
```

## Sonuç

Çoğu tek oyunculu oyunu co-op'a çevirmenin zorluğu, oyunculara birlikte çalışmak için bir neden icat etmek. Borsacı Paniği'nde sorun tersine dönüyor: oyun, takımı fazla hevesle birlikte çalışmaktan alıkoymak zorunda. Bu nadir bir özellik. Lethal Company türü kotalarda oyuncu eklemek oyunu kolaylaştırır, burada ise her yeni oyuncu çekirdek gerilimi sertleştiriyor. Bu yüzden dikey kesit tek bir soruyla değerlendirilmeli: üst üste gelen iki damacana polisi getirdiğinde masadaki grup aynı anda gülüp "dur!" diye bağırıyor mu? Cevap evetse geri kalan her şey içerik ve takvim meselesi. Cevap hayırsa ne kadar mod eklenirse eklensin BOMBANANA'nın "verimli takımda komedi ölüyor" sorunu aynen tekrar eder.

İkinci çıkarım zamanlamayla ilgili. "Şirketi kontrollü batır" fikri hâlâ sahipsiz, ama finans ve ofis temalı co-op'lar art arda geliyor: Screen Stocks 27 Ekim'de çıkıyor, Broke Street 2026'nın son çeyreğine planlanmış. Steam zaten en az iki haftalık bir Coming Soon dönemi ve ilk oyunda 30 günlük bir bekleme şart koşuyor, Next Fest de yalnızca önceden kurulmuş ivmeyi paraya çeviriyor. Bu yüzden en ucuz koruyucu hamle netcode bitmeden yapılabilir: mağaza sayfası ve haftalık "added X to the office" klipleri. Ondan sonra iki ayrı hedef kitleye iki ayrı ton kullanılmalı. Dünyaya düşen grafiği ve polis baskınını göstermek yeterli. Türkiye'de ise mizahın hedefi küçük yatırımcı değil, guru ve kaçan CEO olmalı.

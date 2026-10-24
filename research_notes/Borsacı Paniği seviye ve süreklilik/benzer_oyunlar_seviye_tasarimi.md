# Benzer oyunlarda seviye/bölüm tasarımı ve süreklilik: Borsacı Paniği için aktarılabilir kalıplar

> Kapsam: Hitman, Untitled Goose Game ve Dishonored gibi sandbox ve sızma oyunları; Papers, Please ve benzeri gün/vardiya oyunları; kısa PSX ve indie hitler; borsa ve şirket oyunları; sonradan büyütülen jam oyunları; 3 dakikalık seviyeye uyan tırmanma kalıpları.
> Yöntem: Apify Google Search Scraper ile 50 SERP sorgusu çalıştırıldı, Apify Reddit Scraper Lite ile 6 Reddit başlığından 28 kayıt çekildi. Birincil sayfalar WebFetch ile açıldı. Apify Steam Reviews denemesi Steam tarafında başarısız oldu ve 0 sonuç döndü. Toplam Apify harcaması yaklaşık $0.38.
> Not: "(SERP özeti)" etiketli maddeler yalnızca Google sonuç snippet'inden alındı. Sayfanın tamamı açılamadı, bu yüzden ikincil güvenilirlikte kabul edilmeli.

## 1. Sandbox ve sızma-kaos seviyeleri: Hitman (WoA), Untitled Goose Game, Dishonored tarzı tek mekân

### Takeaway
Hitman, mekânı tek seferlik bir seviye olarak değil, tekrar tekrar oynanan bir "oyun alanı" olarak kullanır. Bunu harita başına challenge listesi, mastery seviyesi ve yeni başlangıç noktalarıyla sağlar. Untitled Goose Game ise her alanı "mekân + odak hedef + gag listesi" üçlüsüyle tasarlar ve bir yapılacaklar listesiyle yönlendirir. Dishonored 2 tek bir mekânın kendisini dönüştürmenin (Clockwork Mansion) ya da aynı mekânın iki zaman hâlinin (A Crack in the Slab) seviyeyi tek başına farklı hissettirebildiğini gösterir. Üç kalıp da tek ofisli Borsacı Paniği'ne doğrudan uyar: aynı ofis, farklı kural ve hedef listesi, farklı dönüşüm.

### Cited Findings

#### Hitman (2016) / World of Assassination
- Hitman 2016 epizodik yayınlandı. Prolog ve Paris 11 Mart 2016'da çıktı. Sapienza (26 Nisan), Marrakesh (31 Mayıs), Bangkok (16 Ağustos), Colorado (27 Eylül) ve Hokkaido (31 Ekim) aşağı yukarı aylık aralıklarla geldi. IOI bunu "living game that will expand and evolve over time" diye tanımladı. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- Paris bir "vertical slice" işlevi gördü. Sonraki bölümlerin kurallarını ve NPC sayılarını Paris belirledi. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- Sapienza, geliştiricilere göre "Swiss cheese" tasarım felsefesinin "pinnacle"ı, yani zirvesiydi. Eleştirmenler de çoğunlukla bu bölümü en iyisi saydı. Colorado ise "complete lack of public spaces and verticality" gerekçesiyle eleştirildi. Bangkok, suikastlerin daha az yaratıcı olması ve sanat stilinin daha sönük kalması yüzünden zayıf bulundu. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- Bölüm başına Metacritic puanları (PC/PS4): Paris 75/77, Sapienza 84/84, Marrakesh 79/75, Bangkok 78/71, Colorado 74/70, Hokkaido 83/81. Yani mekânın kalitesi puanı bölüm bölüm belirgin şekilde etkiledi. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- **Mastery:** Mekâna özel challenge'lar (sıra dışı öldürmeler, özel eşyayı bulmak, yeni alanlara girmek) o haritanın mastery seviyesini yükseltir. Ödüller arasında silah ve gadget'lar, ajans teslim noktaları ve yeni başlangıç konumları var. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- Hitman 3'te Dubai örneği: rank 2'de Atrium Lobby başlangıcı ve kar küresi, rank 4'te Meeting Room başlangıcı, rank 7'de Art Installation başlangıcı ve ICA Briefcase, rank 20'de Ashen Suit ve patlayıcı açılıyor. Her haritanın kendi rank'ı olduğu için aynı haritayı farklı yaklaşımlarla tekrar oynamanın bir gerekçesi oluşuyor. — [TheSixthAxis: Hitman 3 Mastery Unlocks Guide](https://www.thesixthaxis.com/2021/01/21/hitman-3-mastery-unlocks-guide/)
- **Opportunities:** Birden çok adımdan oluşan senaryolu fırsatlar. Oyuncu ipuçlarını NPC'lere kulak misafiri olarak toplar. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- **Escalation contracts:** Aynı harita üzerinde aşamalı kontrat zincirleri. Her aşama belirli bir silah ya da kılık gibi ek bir kısıt getirir ve zorluk aşamalarla artar. **Elusive Targets:** Süreli ve tek şanslı görevler. Kaybedilirse hedef bir daha gelmez, kayıt alınamaz. Geliştiriciler bunlara deneyimin "the pulse"ı, yani nabzı dedi. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- **Süreklilik:** Bölümleri birbirine "Shadow Client" bağlıyor. Her bölümün kendi alt hikâyesi var, ana hikâye yavaş ilerliyor. Geliştiriciler bunu bir TV dizisine benzetti. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- Epizodik formatın karşılanışı: ilk eleştirmenler oyunu yarım buldu. Polygon "more unfinished than episodic" dedi. Rock, Paper, Shotgun ise ayda bir gelen "impeccable chunks"ı övdü. USgamer formatın tekrar oynanabilirliğe katkı sağladığını yazdı. Game Informer seviyelerin organik keşif için fazla büyük olduğunu söyledi. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game))
- **Freelancer modu:** Roguelite unsurlar tekrar oynanabilirlik için seçildi ("Rogue-lite elements seemed to be a good combination"). Görevlerde rastgele challenge'lar var. Hardcore modifier daha fazla XP veriyor ama zorunlu bir "Prestige Objective" getiriyor. Geliştiriciler bu kuralın "punishing" olduğunu ve oyuncuyu "think outside the box" yapmaya ittiğini söylüyor. Kalıcı ve kişiselleştirilebilir bir safehouse var. — [Wccftech: Hitman Freelancer Q&A](https://wccftech.com/hitman-freelancer-qa-ioi-devs-talk-about-designing-the-game-mode-its-reception-upon-release-and-more/)
- **Oyuncu eleştirisi:** Bir r/HiTMAN gönderisine göre Hitman 3 görevleri önceki görevlere "very obvious nod" gibi duruyor. Gönderi "The WOA issue of levels feeling cookie cutter feels even worse here" diyor. — [Reddit r/HiTMAN](https://www.reddit.com/r/HiTMAN/comments/1pvnpm4/hitman_3_missions_which_i_just_did_were_pretty/)
- Aynı başlıktan bir yorum: Hitman: Contracts'taki atlatılamayan metal dedektörü "actually changes how you approach the level". WoA'daki üst aramaları ise kolayca atlatılabildiği için "might as well not exist". Yani tek bir sert kural seviyenin karakterini belirleyebiliyor. — [Reddit yorumu](https://www.reddit.com/r/HiTMAN/comments/1pvnpm4/hitman_3_missions_which_i_just_did_were_pretty/nvxnb4c/)
- IOI'nin GDC'de "Level Design in Hitman: Guiding Players in a Non-Linear Sandbox" (GDC 2016), "Level Design Workshop: 'Hitman' Levels as Social Spaces" ve "Modular Sandbox Design: Tools and Workflows for Hitman" başlıklı konuşmaları var. İçeriklerine erişilemedi (GDC Vault bakımdaydı). — [YouTube GDC](https://www.youtube.com/watch?v=hc8_W2PERZE); [GDC Vault](https://www.gdcvault.com/play/1025879/Level-Design-Workshop-Hitman-Levels)
- Hannes Seifert'in GDC Europe 2016 konuşması epizodik yayının "highs and lows"unu, gerektirdiği zihniyet değişimini ve oyuncu katılımını anlatıyor. Sayfada ayrıntılı ders bulunmuyor. — [Game Developer](https://www.gamedeveloper.com/design/video-the-highs-and-lows-of-i-hitman-s-i-episodic-release)

#### Untitled Goose Game
- Alan tasarım süreci önce mekânla başlıyor ("a pair of back gardens"), sonra alanın odağı seçiliyor. Back Gardens'ta odak, Yojimbo'dan esinlenerek iki tarafı birbirine düşürmek. Ardından mekâna ve odağa uyan gag'ler ekleniyor. Gag listesi "mostly a bunch of slapstick cliches" olarak tanımlanıyor ve ekip içerik gerektiğinde bu listeye geri dönüyor. — [Game Developer: Road to the IGF – Untitled Goose Game](https://www.gamedeveloper.com/game-platforms/road-to-the-igf-house-house-s-i-untitled-goose-game-i-)
- Seviyeler Street View'da bulunan gerçek mekânların birleşimi: "a patchwork of several different real locations all squished together". Sızma konvansiyonları da kasıtlı seçilmiş: "it was funnier when the goose tried to steal things when people weren't looking". Bu yüzden karakterlerin görüşü sınırlı ve AI'nın farkındalık durumları ayrık tutulmuş. — [Game Developer](https://www.gamedeveloper.com/game-platforms/road-to-the-igf-house-house-s-i-untitled-goose-game-i-)
- Kampanya dört alandan oluşuyor ve alanlar geçitlerle bağlı. Bir alanda yeterince görev tamamlanınca o alanın final hedefi açılıyor ve final hedef bir sonraki alana geçişi sağlıyor. Son görevde alanlardan ters sırayla geri geçiliyor ("the entire village was my sandbox"). Oyun sonrası listeler bir alandan çalınan eşyayı başka bir alanda kullanmayı istiyor. — [Geeks Under Grace incelemesi](https://www.geeksundergrace.com/gaming/review-untitled-goose-game/)
- Oyun sonundaki süreli listeler (her alan için 6 dakika) inceleyene göre "tedious". İnceleyen oyunun "overstay its welcome" yapmaya başladığını bu noktada hissettiğini söylüyor. Aynı inceleme oyun süresinin 10 saatin altında olmasını övüyor. — [Geeks Under Grace](https://www.geeksundergrace.com/gaming/review-untitled-goose-game/)
- Bir oyuncuya göre "To-Do Quickly" listelerinde mekanikler "too clunky, too imprecise and inconsistent, to make timed objectives seem fair". — [Reddit r/untitledgoosegame](https://www.reddit.com/r/untitledgoosegame/comments/enwvl4/this_game_is_full_of_charm_but_the_todo_quickly/)
- Aynı başlıkta karşı görüşler de var. Biri "It's mostly about doing things in the right order... extremely satisfying once you manage to do it" diyor. Başka biri deneme sayılarını veriyor: Garden 2, Back Gardens 10'dan fazla, Pub 5. — [Reddit yorumu 1](https://www.reddit.com/r/untitledgoosegame/comments/enwvl4/this_game_is_full_of_charm_but_the_todo_quickly/fe9frot/); [Reddit yorumu 2](https://www.reddit.com/r/untitledgoosegame/comments/enwvl4/this_game_is_full_of_charm_but_the_todo_quickly/fekzfpd/)

#### Dishonored 2: tek mekânı dönüştürmek
- **Clockwork Mansion:** Oyuncu kolları çektiğinde odalar dönüşüyor. Duvarlar dönüyor, gizli kapılar açılıyor, bir oda asansöre çevrilebiliyor. Oyuncunun yön duygusu "is changing constantly" ve ekip bunu "a huge risk" olarak gördü. Yönelim için kulis alanlarının ana mekânlarla görsel bağı korundu, odalara gerçek dünya işlevleri verildi. — [Game Developer: Level Design Deep Dive – Clockwork Mansion](https://www.gamedeveloper.com/design/level-design-deep-dive-i-dishonored-2-s-i-clockwork-mansion)
- Özellik tek bir seviyede kullanılacağı için ekip başta kuşkuluydu ve konsept duvar, gizli kapı ve mobilyayla sınırlandırıldı. Sonradan bu araçlar tüm oyunda yeniden kullanıldı: "Nearly every map in the game is touched by these features." — [Game Developer](https://www.gamedeveloper.com/design/level-design-deep-dive-i-dishonored-2-s-i-clockwork-mansion)
- **A Crack in the Slab:** Seviye aynı mekânın iki versiyonunu, yani geçmişini ve şimdisini barındırıyor. Oyuncu Timepiece ile ikisi arasında doğrudan geçiş yapabiliyor. Tasarımcı Thomas Boucher: "we wanted to push that idea a bit more, use it as a gameplay tool this time" ve "what can we offer players with this mechanic that other games have never tried to?" — [Gamereactor (PC Gamer röportajı aktarımı)](https://www.gamereactor.eu/the-time-hopping-level-in-dishonored-2-took-inspiration-from-one-great-bioshock-2-moment-1428993/)

### Inferences
- **Hitman'den alınacak en ucuz parça mastery ve challenge listesi.** Şirket başına 5-8 challenge tanımlanabilir: "Sarı bölgede %80+ kal", "Hiç baskın uyarısı alma", "Sadece sahte haberle çökert", "Müfettiş camdan bakarken kaçak eşya tutmadan bitir" gibi. Her challenge bir sonraki oynayışta küçük bir avantajın kilidini açar: farklı bir başlangıç konumu, sıkışmayan bir öğütücü, ekstra bir su bidonu. Bu, 3 dakikalık seviyeyi tekrar oynatmanın jam ölçeğindeki en ucuz yolu.
- **Paris'i "vertical slice" yapma fikri** mevcut tek seviyeye birebir uyuyor. Mevcut ofis seviyesi kuralları ve sabotaj sayılarını belirleyen "1. şirket" olur. Sonraki şirketler bu çekirdeği bozmadan tek bir değişiklik getirir.
- **"Shadow Client" ve kaçan CEO.** Kaçan CEO her seviyede telefon, telesekreter ya da faksla bir sonraki şirketi işaret eden görünmez bir yinelenen karakter olabilir. Bu, hikâye sürekliliğini neredeyse sıfır içerikle sağlar.
- **Metal dedektörü dersi.** Her yeni şirket için atlatılamayan tek bir kural, birçok küçük değişiklikten daha belirgin bir kimlik verir. Örnekler: "Bu bankada telefona açmak yasak, çünkü dinleniyor" ya da "Bu fabrikada öğütücü yok, sadece soba var".
- **Goose'un "mekân → odak → gag listesi" süreci** yeni şirket tasarlamak için bir kontrol listesi olarak kullanılabilir. Önce mekân seçilir (ör. 90'lar holding katı, banka şubesi, TV kanalı muhasebesi). Sonra odak belirlenir (ör. "iki yöneticiyi birbirine düşür" ya da "müfettiş hep içeride"). En son o mekâna özgü 3-4 sabotaj gag'i eklenir.
- **Goose'un süreli listeleri uyarı niteliğinde.** Oyunumuz zaten 180 saniyelik süreli bir oyun. Fizik tabanlı etkileşimler (bidon atma, klavye yumruklama) kesin ve tutarlı değilse süre baskısı "unfair" hissettirebilir. Fizik etkileşimlerinin tolerans aralığı geniş tutulmalı.
- **Clockwork Mansion ve Crack in the Slab tek ofis kısıtına uygun çözümler.** "Aynı ofis, gece vardiyası" ya da "aynı ofis, 1999 ve 2001 (kriz) versiyonu" varyantları yeni model gerektirmeden ışık, dekor ve kural değişimiyle yeni seviye hissi verebilir. Tam zaman atlama mekaniği jam için fazla riskli. Statik bir "kriz sonrası" varyantı ise ucuz.

### Gaps
- Hitman GDC konuşmalarının içeriği (sosyal alanlar, kılık ve NPC rutinleri) okunamadı. GDC Vault bakımdaydı, YouTube videosunun transkripti alınamadı.
- Hitman "Mission Stories" (WoA'da opportunities'in yeni adı) ile ilgili wiki sayfası 402 hatası verdi. Mission Stories'in yön gösterici tasarımı birincil kaynakla doğrulanamadı.
- Untitled Goose Game'in yapılacaklar listesinin tam madde sayıları (fandom wiki 402 verdi) ve IGN wiki içeriği (erişim engelli) alınamadı.
- Thief tarzı tek odalı immersive sim örnekleri için ayrı bir kaynak bulunamadı. Dishonored 2 örnekleri kullanıldı.

## 2. Gün/vardiya yapılı oyunlar: Papers, Please, Not For Broadcast, Do Not Feed the Monkeys, Not Tonight, Overcooked, PlateUp, PowerWash Simulator, Viscera Cleanup Detail, Universal Paperclips

### Takeaway
Bu türün altın standardı Papers, Please. Her güne bir kural ya da belge ekleniyor, bazı kurallar "yalnızca bugün" geçerli. Her gün 2-3 senaryolu karakter ve prosedürel kalabalık var. Gün sonunda bir para ve aile ekranı ile hikâye ilerliyor. Not For Broadcast "her yayında en az bir yeni mekanik" kuralını uyguluyor, ama uzun bölümleri tekrar oynatması sert eleştiriliyor. Overcooked her seviyede yeni bir mutfak düzeni ve tur ortasında devreye giren bir bozulma kullanıyor, seviyeler kısa (çoğu 4 dk). PlateUp her üç günde bir oyunu zorlaştıran kartlar seçtiriyor. Eleştirilerin ortak noktaları uzunluk ve tekrar (Not Tonight, Viscera, Not For Broadcast) ile anlaşılmaz sistemler (PlateUp).

### Cited Findings

#### Papers, Please
- Lucas Pope: zor kısım "arranging everything to carry the game through 30 days without too many dry spots or unnecessary confusion" idi. Her günün akışı ve günde 2-3 göçmen senaryolu, geri kalanlar ise "procedurally generated based on the current day's rules". — [Game Developer: Road to the IGF – Papers, Please](https://www.gamedeveloper.com/design/road-to-the-igf-lucas-pope-s-i-papers-please-i-)
- Dünya ve lore mekaniğin ihtiyacına göre büyüdü. Ek lore genellikle "to introduce a new mechanic or explain a character's motivation" amacıyla eklendi. Pope: "The player's imagination handles most of the heavy lifting." — [Game Developer](https://www.gamedeveloper.com/design/road-to-the-igf-lucas-pope-s-i-papers-please-i-)
- **Gün sayısı çelişkisi:** Pope röportajda "30 days" diyor. Wiki kaynakları ise 31 oynanabilir gün ve 20 son sayıyor. — [Game Developer](https://www.gamedeveloper.com/design/road-to-the-igf-lucas-pope-s-i-papers-please-i-); [Fextralife Days](https://papersplease.wiki.fextralife.com/Days); [Wikipedia](https://en.wikipedia.org/wiki/Papers,_Please)
- **Günlük kural takvimi** (ilk günler):
  - Gün 1: pasaport şart, sadece Arstotzkalılar ("today only").
  - Gün 2: belgeler güncel olmalı. Bir kaçak geçiş olayı yaşanıyor.
  - Gün 3: yabancılara giriş bileti şart ("today only").
  - Gün 4: vatandaşlara kimlik kartı, yabancılara giriş izni şart.
  - Gün 6: çalışanlara çalışma izni şart. İntihar bombacısı olayı.
  - Gün 7: silah ve kaçak eşya yasak, tüm Kolechialılar aranacak ("today only").
  - Gün 8: diplomatlara yetki belgesi şart.
  - Gün 13: yabancılara kimlik eki şart.
  - Gün 5, 9 ve 10'da yeni kural yok.
  — [Fextralife: Days](https://papersplease.wiki.fextralife.com/Days)
- Her gün gerçek zamanda sınırlı bir vardiya. Gün sonunda doğru işlemlerin maaşı ve rüşvetler, eksi ceza (citation) ödeniyor. Ardından kira, yemek ve ısınma gibi aile giderleri için bütçe yapılıyor. Borca düşmek oyunu bitiriyor. Komşu ülkelerle ilişkiler kötüleştikçe ülkeye göre ret gibi yeni kurallar geliyor. — [Wikipedia: Papers, Please](https://en.wikipedia.org/wiki/Papers,_Please)
- Günler boyunca EZIC adlı darbe örgütünün üyeleriyle karşılaşılıyor ve verilen kararlar sonu etkiliyor. Senaryolu modda 20 son var. Hikâyeyle ilgilenmeyenler için açılabilir bir endless mod eklendi. Geliştirme birkaç hafta olarak planlandı ama 9 ay sürdü. Bazı eleştirmenler evrak işini sıkıcı buldu. — [Wikipedia: Papers, Please](https://en.wikipedia.org/wiki/Papers,_Please)

#### Not For Broadcast
- 12 yayın ve 10'dan fazla son var. Yayınlar yaklaşık 45 dakika sürüyor ve aralarındaki zaman boşlukları büyüyor ("usually multiple months"). Her yayın "introduces at least one new mechanic, one new idea". — [Kinglink Reviews](https://kinglink-reviews.com/2023/05/17/not-for-broadcast-review-a-fun-experience-but-a-bad-re-run/)
- **Mekanikler:** İki saniye gecikmeli vision mixer, küfür bipleme, dalga formu monitörüyle parazit kontrolü, sonraki seviyelerde alkış ve kahkaha efektleri. Her yayında üç reklam ve ilk segmentin manşetleri seçiliyor. Bu seçimler Advance ve Disrupt tarafları arasındaki desteği, kazancı ve hikâye varyasyonlarını değiştiriyor. İzleyici sayacı sıfıra inerse seviye kaybediliyor. Yayın günü sonunda notlandırılıyor ve not maaşı etkiliyor. — [Wikipedia: Not For Broadcast](https://en.wikipedia.org/wiki/Not_For_Broadcast)
- **Süreklilik:** Yayınlar arasında görsel roman tarzı bir "Incident system" ile ev hayatı ve aile seçimleri yapılıyor. Yayındaki kararlar bu bölümleri etkiliyor, bu bölümlerdeki bazı seçimler de yayına geri dönüyor. Önceki kararlar sonraki bölümlerde karşılık buluyor. Toplam 14 epilog var. Metacritic puanı 82. — [Wikipedia: Not For Broadcast](https://en.wikipedia.org/wiki/Not_For_Broadcast)
- **Eleştiri:** Farklı bir sonuç için "players will have to replay that entire broadcast". Tamamlamacılar "the same pieces of footage four, five or six times in a row" izliyor. Kararların sonuçları gecikmeli geliyor ("rarely is a choice instantly rewarded or penalized"). — [Kinglink Reviews](https://kinglink-reviews.com/2023/05/17/not-for-broadcast-review-a-fun-experience-but-a-bad-re-run/)
- **Oyuncu sesi:** Bir oyuncu "I've temporarily rage quit after having to rewatch the same 8 mins broadcast 4 times only to 'die' on a particularly nasty interference spike" diyor ve "skip ahead" seçeneği istiyor. Bir başkası parazit mini oyunlarını tamamen kapattığını söylüyor. — [Reddit yorumu](https://www.reddit.com/r/patientgamers/comments/1n0mxrl/not_for_broadcast_patient_review/nb0xo51/); [Reddit yorumu 2](https://www.reddit.com/r/patientgamers/comments/1n0mxrl/not_for_broadcast_patient_review/nars4cj/)

#### Do Not Feed the Monkeys
- Oyuncu bir masaüstünden birden fazla canlı kamera yayınını izleyen bir casus. Kendisine gözetlenenlerle etkileşime girmemesi söyleniyor, ama girmek mümkün. Etkileşim bonus veriyor ama karakteri tehlikeye atıyor. Sağlık ve kira gibi yaşam simülasyonu öğeleri var. Metacritic 77. — [Wikipedia: Do Not Feed the Monkeys](https://en.wikipedia.org/wiki/Do_Not_Feed_the_Monkeys)
- Zaman gözlem, çalışma ve uyku arasında paylaştırılıyor. Bir oynayış yaklaşık 2-3 saat sürüyor. Arama yapmak her zaman gereken bilgiyi vermiyor. İnceleyen bunu "frustrating, though meaningful" olarak niteliyor. — [Janneke Parrish incelemesi](https://www.jannekeparrish.com/game/do-not-feed-the-monkeys-review/)

#### Not Tonight
- Her gece bir mekânın kapısındaki kuyruktan sorumlusunuz ve kimlikleri kural kitapçığına göre kontrol ediyorsunuz. İlerledikçe VIP listesi, tarayıcı ve blacklight ekleniyor. Her mekânın kendi kuralları ve kendi müziği var. Geceler arasında telefonla fatura ödeniyor, iş aranıyor, borç ve kira yönetiliyor. İkinci bölüm sağlık mekaniğini ekliyor. Her biri yaklaşık bir ay süren üç bölüm var. — [GameLuster incelemesi](https://gameluster.com/review-not-tonight-no-really-lets-not-tonight/)
- **Eleştiri:** Üç bölümlük yapı "gruelingly long". İnceleyen "each day felt more like a chore than a challenge" diyor ve tek başına ilk bölümün daha iyi bir oyun olacağını öne sürüyor. Yeni mekân tanıtılırken iş günü atlanamıyor. Kusursuz geceler bile notlandırma sistemi yüzünden cezalandırılabiliyor. — [GameLuster](https://gameluster.com/review-not-tonight-no-really-lets-not-tonight/)
- Bir oyuncu, oyunun sonlarında ilerlemeyi sağlayan tek bir gün planı kombinasyonu olduğunu ve oyunun bunu önceden söylemediğini yazıyor. Bu yüzden haftalarca geriye kayıt yüklemek gerekebiliyor. — [Reddit yorumu](https://www.reddit.com/r/patientgamers/comments/qmnuo1/comment/hjasrme/)

#### Overcooked / Overcooked 2
- Tur ortasında kuralların değişmesi "a defining moment for the game's design" olarak anılıyor. Örnekler: tezgâhların kaydığı gemi seviyesi, oyuncuları geçici olarak ayıran deprem, fareler, yüzen tezgâhlar, hareket eden buz kütleleri. Bu bozulmalar iletişimi ve rol değişimini zorunlu kılıyor. — [Game Developer: Overcooked Deep Dive (Phil Duncan)](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Her yeni seviye istenen deneyimden geriye doğru tasarlanıyor ("work backwards from the experience we wanted the players to have"). Puanlama başta üç can sistemiydi, sonra bir süre limiti içinde olabildiğince çok sipariş sistemine geçildi. — [Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Overcooked'da seviyeler genelde 4 dakika. 1-1 bir istisna (2:30). Festive Seasoning DLC seviyeleri 5 dakika. Kaynaklar resmi değil, fan rehberi. — [TrueAchievements walkthrough 3](https://www.trueachievements.com/game/Overcooked/walkthrough/3); [TrueAchievements walkthrough 11](https://www.trueachievements.com/game/Overcooked/walkthrough/11)
- Kampanya 30 aşama × 3 yıldız = 90 yıldız (SERP özeti). Yıldızla kilit açmanın sorunlu yanı: bir Steam oyuncusu yıldız sınırına takılınca kimsenin eski seviyeleri tekrar oynamak istemediğini söylüyor (SERP özeti). — [Overcooked Wiki](https://overcooked.fandom.com/wiki/Stars_to_Unlock); [Steam tartışması](https://steamcommunity.com/app/448510/discussions/0/1353742967822057532/)
- Overcooked 2 incelemesi: "Every level contains new elements. These include moving platforms, elevators, shifting layouts". "Every stage feels different and alive". Her temanın kendi müziği var. Atma mekaniği yeni seviye arketipleri doğuruyor. — [Confreaks and Geeks: Overcooked 2 Review](https://www.confreaksandgeeks.com/overcooked-2-review/)

#### PlateUp!
- Run başında restoran düzeni ve menü seçiliyor. Her gün bir hazırlık fazıyla başlıyor (ekipman alma ve yerleştirme). Her üç günde bir yeni yemek, kirlilik ya da büyük gruplar ekleyen bir kart seçiliyor: "In PlateUp! 'upgrade' doesn't mean 'make it easier'!". 15. günden sonra overtime ve franchise geliyor. — [LadiesGamers: PlateUp! Review](https://ladiesgamers.com/plateup-review/)
- **Eleştiri:** "Each attempt was totally new and this started to frustrate." Cihazların, yükseltmelerin ve franchise'ın nasıl çalıştığının açıklanmaması oyunun keyfini düşürüyor. — [LadiesGamers](https://ladiesgamers.com/plateup-review/)

#### PowerWash Simulator / Viscera Cleanup Detail
- PowerWash'ta oyunculara göre en kötü işler dik çatılar (Hansel ve Gretel evi), oyun parkı ve oluklar. Gerekçe erişim zorluğu ve sıkıcılık. Varyete övülüyor: "Each level had a different experience, and that was great!" ve "would get repetitive and boring if it was all the same theme." — [Steam tartışması: PowerWash Simulator](https://steamcommunity.com/app/1290000/discussions/0/3111403360735634112/)
- Viscera Cleanup Detail'de her seviyenin "a clear theme" var, ama pislik türleri büyük ölçüde aynı. Geçmek için %95 temizlik gerekiyor. Puan vardiya sonundaki "punch-out" raporunda görünüyor. Athena's Wraith'in par süresi 90 dakika. Eleştiri: "many of the levels have so many messes it becomes more tedious than fun" ve "Those last percentage points are the most frustrating part". — [Kinglink Reviews: Viscera Cleanup Detail](https://kinglink-reviews.com/2018/12/11/viscera-cleanup-detail-review/)

#### Universal Paperclips (iş ve "job sim" tırmanması)
- Oyun tek bir butonla başlıyor. Gelir platoya oturunca oyuncu bir atılıma yatırım yapmak zorunda kalıyor. İkinci aşamada borsa yatırımlarıyla rakipler satın alınıyor ve Dünya ele geçiriliyor. Son aşamada evrene sondalar gönderiliyor. Final, prestige benzeri bir bonusla yeniden başlatma seçeneği sunuyor. Hafta sonu projesi olarak başladı, 9 ay sürdü. İlk 11 günde 450.000 kişi oynadı. — [Wikipedia: Universal Paperclips](https://en.wikipedia.org/wiki/Universal_Paperclips)

### Inferences
- **Papers, Please'in "today only" kuralı 3 dakikalık seviye için ideal.** Her şirkete bir kalıcı kural ve bazen bir "yalnızca bu vardiya" kuralı eklenebilir. Örnekler: "Bugün SPK denetimde: telefonu açmazsan baskın süresi 10 sn yerine 7 sn." veya "Bugün TV'de ödül haberi yok, ama yönetim kurulu toplantısı var." Kural takvimi seyrek tutulmalı. Papers, Please'te bile 5, 9 ve 10. günlerde yeni kural yok. Yeni kuralsız "nefes" seviyeleri de gerekli.
- **"2-3 senaryolu olay + prosedürel kalabalık" formülü** kaos olaylarına aktarılabilir. Her seviyede 2-3 elle yerleştirilmiş olay olabilir (ör. 60. saniyede TV ödül haberi, 120. saniyede müfettiş). Geri kalan küçük olaylar rastgele dağıtılabilir.
- **Gün sonu ekranı en ucuz süreklilik aracı.** Papers, Please'in maaş, ceza ve aile bütçesi ekranı, Viscera'nın "punch-out" raporu ve Not For Broadcast'in notlandırması aynı işi görüyor. Önerilen ekran: 1999 gazetesi manşeti ("X Holding hisseleri kontrollü şekilde sıfırlandı"), sarı bölge yüzdesi, polis şüphe seviyesi ve kaçan CEO'dan bir faks. Bu hem skoru hem hikâyeyi taşır.
- **Not For Broadcast dersi:** Her seviyeye yeni mekanik eklemek işe yarıyor, ama başarısızlıkta uzun içeriği tekrar oynatmak oyuncuyu bezdiriyor. Bizim 3 dakikalık seviyemiz bu riski taşımıyor. Yine de seviye başı anlatı (telesekreter ve brifing) atlanabilir olmalı.
- **Not Tonight ve Viscera'nın uzunluk eleştirisi** "az ama farklı seviye" kararını destekliyor. Jam sürümünde 3-5 şirket, 15 şirketten daha iyi.
- **Overcooked'ın tur ortası bozulması** 180 saniyelik seviyeye çok uygun. Örnek: 90. saniyede elektrik kesintisi, sigorta ya da yangın alarmı tetiklenir veya ofis düzeni değişir (masa taşınır, öğütücü yer değiştirir). Mevcut "su bidonu → blackout" sistemi zaten böyle bir bozulma. Seviyeye özgü zorunlu bir bozulma olarak da kullanılabilir.
- **PlateUp'ın "upgrade zorlaştırır" kartları** jam'de "modifier kartı" olarak uygulanabilir. Seviye başında 3 karttan biri seçilir (ör. "Müfettiş 2 kat sık gelir ama skor ×1.5"). Kartların etkisi tek cümleyle ve sayısal olarak yazılmalı, çünkü PlateUp'ın açıklanmayan sistemleri eleştiri aldı.
- **Do Not Feed the Monkeys'in "müdahale etme ama edebilirsin, bonus ve risk getirir" kuralı** kontrollü çöküş temasıyla birebir örtüşüyor. "Fazla müdahale baskın getirir, az müdahale vardiyayı bitirir" gerilimi zaten çekirdek mekanik. Seviye kuralları bu dengeyi kaydırmalı, bozmamalı.

### Gaps
- PowerWash Simulator'ın kariyer modu yapısı (işler arası mesajlarla anlatılan hikâye, özel işler) için IGN incelemesine erişilemedi. Bu yüzden yalnızca Steam tartışması kullanıldı.
- PlateUp wiki ("Daily Operations") içeriği boş döndü. Kart sıklığı yalnızca bir incelemeden doğrulandı.
- Papers, Please'in gün sonu ekranındaki gider kalemlerinin tam listesi (ilaç vb.) birincil kaynakta yok. Wikipedia kira, yemek, ısınma ve "other necessities" sayıyor.
- Do Not Feed the Monkeys'te kafeslerin zamanla nasıl açıldığı ve iş sistemi kaynaklarda bulunamadı.

## 3. Kısa PSX/indie hitler: Buckshot Roulette, Fears to Fathom, Lethal Company, Iron Lung, Mouthwashing, Hotline Miami, Inscryption

### Takeaway
Kısa indie hitlerin çoğu "tek mekân + kademeli tırmanma + güçlü çerçeve" kullanıyor. Buckshot Roulette tek masada üç tur oynatıyor ve eşyaları turlara yayıyor. Fears to Fathom her bölümde yeni bir mekân ve kahraman sunuyor, bölümleri "gerçek oyuncu hikâyeleri" çerçevesiyle birbirine bağlıyor. Mouthwashing aynı gemiyi zaman atlamalarıyla dönüştürüyor. Hotline Miami her bölümü aynı ritüelle açıp kapatıyor: telesekreter mesajı, maske seçimi, skor ve tezgâhtar Beard. Lethal Company'de seviye kimliği risk sınıfları ve hava modifier'larından geliyor, ama oyuncular optimal aya yakınsıyor. Inscryption ise tür değiştiren perdelerle şaşırtıyor, ancak sonraki perdeler ilk perdenin gerisinde kaldı diye eleştirildi.

### Cited Findings

#### Buckshot Roulette
- Oyun üç turdan oluşuyor. Canlar defibrilatör şarjı ve turdan tura artıyor (Wikipedia özetine göre 1 → 3 → 4). Eşyalar 2. turda geliyor ("two are given during round 2 and four during round 3"). Elde en fazla 8 eşya tutulabiliyor. 3. turda şarj bitince ani ölüm başlıyor ve sigaralar artık iyileştirmiyor. Hapları alıp Dealer'ı yenenler endless "Double or Nothing" moduna girebiliyor. — [Wikipedia: Buckshot Roulette](https://en.wikipedia.org/wiki/Buckshot_Roulette)
- itch.io'da 28 Aralık 2023'te çıktı. Steam sürümü 4 Nisan 2024'te "to coincide with a new update" çıktı. İki haftada 1 milyon, Aralık 2024'e kadar 4 milyon kopya sattı. Metacritic 85. Çok oyunculu mod 31 Ekim 2024'te eklendi. — [Wikipedia: Buckshot Roulette](https://en.wikipedia.org/wiki/Buckshot_Roulette)
- İlk prototip Tabletop Simulator'da yapıldı ve arkadaşlarla test edildi. 80.lv popülerliği oyunun izlenebilirliğine ve basit, tıkla-oyna kurallarına bağlıyor. — [80.lv röportajı](https://80.lv/articles/buckshot-roulette-developer-on-making-the-game-solo-feedback-success)

#### Fears to Fathom
- Bölümler: Home Alone (2021, Miles, aile evi, ~20 dk), Norwood Hitchhike (2022, otoyol, benzinlik, motel), Carson House (2023, ev bakıcılığı), Ironbark Lookout (2023, yangın gözetleme kulesi), Woodbury Getaway (2024, kiralık kulübe, ~2 saat), Scratch Creek (Haziran 2026, co-op). Her bölümde farklı bir kahraman ve mekân var. "As the episodes go on they get progressively longer and larger in scale." — [Wikipedia: Fears to Fathom](https://en.wikipedia.org/wiki/Fears_to_Fathom)
- Ortak çerçeve "allegedly real stories submitted by players". İlk bölüm Steam'de ücretsizdi, sonrakiler yaklaşık $5-10. Geliştirici Hindistan'dan solo çalışan Rayll (Mukul Negi). Bazı eleştirmenler tempoyu eleştirdi. — [Wikipedia: Fears to Fathom](https://en.wikipedia.org/wiki/Fears_to_Fathom)

#### Lethal Company
- Kotalar giderek artıyor. Kota tutulursa "they will begin another three-day cycle with a higher profit goal". Kota tutmazsa oyuncular uzaya fırlatılıyor ve oyun bitiyor. Gece yarısından önce gemiye dönülmezse otopilot oyuncuları bırakıp gidiyor. — [Wikipedia: Lethal Company](https://en.wikipedia.org/wiki/Lethal_Company)
- Aylar canavar türleri ile hurdanın miktarı ve değeri bakımından farklılaşıyor. En tehlikeli ve kazançlı aylar kredi ile açılıyor. Rastgele hava olayları (sis, bataklık kumu, şimşek, sel, tutulma) ilerlemeyi zorlaştırıyor. IGN'ye göre oyun "manage to transcend its limited content". — [Wikipedia: Lethal Company](https://en.wikipedia.org/wiki/Lethal_Company)
- Aylar D'den S++'a kadar risk sınıfı taşıyor. Tesis boyutu çarpanları (0.35× ile 2.2× arası) ve iç mekân canavar bütçeleri (Experimentation'da 4, Titan'da 18) farklı. — [Fextralife: Lethal Company Moons](https://lethalcompany.wiki.fextralife.com/Lethal_Company_Moons)
- **Oyuncu eleştirisi:** "There's almost no reason to go to any moon besides Rend, Dine or Titan once you get the credits for it." Önerilen çözüm, rastgele seçilen ücretli ayların "High Risk Contracts" olarak işaretlenmesi. Başka bir oyuncu asıl çeşitlilik sorununun yalnızca iki iç mekân tipi olması olduğunu ve hava olaylarının zaten farklı aylara gitmek için bir gerekçe sunduğunu söylüyor. — [Steam tartışması](https://steamcommunity.com/app/1966720/discussions/0/4342103279871396041/)

#### Iron Lung
- Oyun tamamen tek odalı bir denizaltıda geçiyor: "The submarine lacks any viewing ports". Navigasyon kamera ve haritayla yapılıyor, belirli noktalarda fotoğraf çekiliyor. Haziran 2023'teki Titan denizaltısı olayından sonra popülerliği ve satışları arttı. — [Wikipedia: Iron Lung](https://en.wikipedia.org/wiki/Iron_Lung_(video_game))

#### Mouthwashing
- Oyun tamamen Tulpar gemisinde geçiyor. Kaza öncesinde gemi işleyen bir yük gemisi. Kazadan sonra köpük kaynakları kapatıyor, daha sonra Jimmy'nin halüsinasyonları gemiyi bir labirente ve mezarlığa çeviriyor. Sahneler kazanın öncesi ve sonrasındaki haftalara ve aylara atlıyor. Geçişler "mimic glitches designed to briefly trick the player into believing their computer or console has crashed". Unity ile yapıldı. Metacritic 88. — [Wikipedia: Mouthwashing](https://en.wikipedia.org/wiki/Mouthwashing_(video_game))
- **Eleştiri:** Dövüş ve gizlilik bölümleri "unnecessary and clunky" (Siliconera). Bulmacalar "feel like busywork" (Rely on Horror). Hardcore Gamer'a göre sınırlı mekân oyunu tekrara düşürüyor. — [Wikipedia: Mouthwashing](https://en.wikipedia.org/wiki/Mouthwashing_(video_game))
- **Oyuncu görüşü:** Oyunun farklı bölümleri farklı korku tasarımı felsefelerini kullanıyor: "Parts feel like survival horror... parts feel like a mystery/investigation game... other parts felt like shooter horror". Bölüm geçiş efektleri övülüyor. — [Reddit yorumu](https://www.reddit.com/r/Mouthwashing/comments/1he5tb6/thougths_on_the_game_game_design_wise/m219t5r/)

#### Hotline Miami
- Oyun 19 bölüm. Her bölüm telesekreter mesajıyla başlıyor. Bölümler arasında Jacket bir dükkâna ya da restorana uğruyor ve Beard ona bedava pizza, film ya da alkol veriyor. Bölüm sonunda skor ve not veriliyor, oyun stiline "coward" veya "sadist" gibi etiketler konuyor. Yüksek skorlar yeni maske ve silahların kilidini açıyor. GameMaker ile 9 ayda geliştirildi. — [Wikipedia: Hotline Miami](https://en.wikipedia.org/wiki/Hotline_Miami)
- Her seviye farklı yeteneklere sahip bir hayvan maskesinin seçilmesiyle başlıyor. **Eleştiri:** "the challenge of Hotline Miami didn't change or vary, it only escalated." Seviye ortasında durulamıyor. — [Quick Play incelemesi](https://quickplay.substack.com/p/hotline-miami)

#### Inscryption
- **Perdeler:** 1. perde Leshy'nin kulübesinde, birinci şahıs bakışla oynanan bir roguelike deste kurma oyunu. 2. perde Pokémon benzeri, piksel sanatlı bir RPG. 3. perde P03'ün robot fabrikasında geçiyor ve yine roguelike. Çerçeve, Luke Carder adlı bir içerik üreticisinin "found footage" kayıtları. Death card'lar run'lar ve perdeler arasında taşınıyor. Kaycee's Mod 1. perdeyi sonsuz tekrar oynatıyor. — [Wikipedia: Inscryption](https://en.wikipedia.org/wiki/Inscryption)
- **Eleştiri:** Destructoid "nothing gripped me as firmly as the first chapter" yazdı. PC Gamer'a göre erken gizem "fades long before it ends". Buna rağmen GDC GOTY ve IGF Grand Prize'ı birlikte kazanan ilk oyun oldu ve Ocak 2022'ye kadar 1 milyondan fazla sattı. — [Wikipedia: Inscryption](https://en.wikipedia.org/wiki/Inscryption)
- Bir oyuncu 3. perdeyi "a slog that i just had to work through" olarak tanımlıyor. Bir başkası oyuncuların çoğunun asıl satın alma sebebinin 1. perde olduğunu söylüyor. — [Reddit r/inscryption](https://www.reddit.com/r/inscryption/comments/qnmjis/anyone_else_feel_more_disappointed_in_act_3_than/); [Reddit yorumu](https://www.reddit.com/r/inscryption/comments/qnmjis/anyone_else_feel_more_disappointed_in_act_3_than/hjhc76z/)

### Inferences
- **Hotline Miami'nin ritüeli en verimli süreklilik şablonu.** Seviye girişinde CEO'nun telesekreter mesajı, ardından seviye başında bir "takım elbise/kravat" seçimi gelebilir (maske karşılığı; ör. "Kırmızı kravat: telefon frenleri 2 sn kısa"). Seviye sonunda notlandırma ve oyun stiline etiket verilir ("Panikçi", "Cerrah", "Kundakçı"). Arada yinelenen bir NPC olabilir (ör. her şirketin binasında aynı çaycı veya güvenlik görevlisi). Hepsi az içerikle seviyeler arası "aynı dünyadayız" hissini verir.
- **Hotline Miami eleştirisi uyarı niteliğinde.** Sadece zorluğu artırmak ("only escalated") yetmiyor. Her şirket yeni bir kural ya da mekân özelliğiyle niteliksel olarak farklı olmalı.
- **Buckshot Roulette'in tur içi tırmanması** 180 saniyelik seviyeye bölünebilir. Örnek: 0-60 sn sadece temel sabotaj, 60-120 sn yeni bir araç ya da olay, 120-180 sn "ani ölüm" (polis aramasında hata toleransı düşer). Eşyaları turlara yaymak da yeni oyuncuyu boğmadan öğretir.
- **Fears to Fathom ve Mouthwashing modeli:** Her seviye "yeni şirket + yeni bir anlatıcı belgesi" olabilir. Ama mekân varlıkları çoğunlukla aynı ofis olur ve yeniden boyanır (Mouthwashing'in "aynı gemi, farklı hâl" yaklaşımı). Bu PSX estetiğiyle uyumlu ve jam için ucuz.
- **Lethal Company dersi:** Şirketler zorluk ve ödül bakımından tek bir eksende sıralanırsa oyuncular tek bir "en iyi" seviyeye yakınsar. Her şirkete farklı bir avantaj ve dezavantaj profili verilmeli. Örneğin biri hızlı çöküşe izin verip polisi sertleştirmeli, diğeri yavaş ama kaotik olmalı.
- **Inscryption dersi:** Tür değiştirmek jam için riskli. Sonraki bölümler ilk bölümün çekirdeğini sulandırırsa eleştiri alıyor. Çekirdek ("fiyatı sarı bölgede tutarak sıfıra indir") her seviyede korunmalı. Değişen şey bağlam olmalı.

### Gaps
- Buckshot Roulette'in Steam Q&A gönderisi (geliştiricinin tasarım gerekçeleri) WebFetch ile okunamadı, çünkü sayfa yalnızca menüleri döndürdü. Geliştirme süresi ve "neden üç tur" gerekçesi bulunamadı.
- Fears to Fathom geliştirici röportajı (Sportskeeda) 405 hatası verdi. Epizodik yapı kararının gerekçesi birincil kaynaktan alınamadı.
- Iron Lung'ın oynanış süresi ve geliştirme süresi kaynaklarda yok.
- Steam kullanıcı incelemeleri Apify aktörüyle çekilemedi (Steam API'si geçersiz JSON döndürdü). Doğrudan curl isteği de boş döndü.

## 4. Borsa/finans/şirket oyunları ve şirket batırma/sabotaj oyunları

### Takeaway
Doğrudan "kendi şirketinin hissesini kontrollü şekilde sıfırla" hedefli bilinen bir video oyunu bulunamadı. Bu, Borsacı Paniği için belirgin bir özgünlük alanı. Yakın örneklerin hepsi seviye yapısı yerine serbest mod ve zaman ilerlemesi kullanıyor. STONKS-9800 1980'ler Japon borsası simülasyonu, Early Access'te ve henüz hikâye modu yok. Wall Street Kid günlük 9-17 döngüsüne sahip. Good Company'de kilometre taşlı kampanya seviyeleri var. Universal Paperclips'te borsa oyunun bir aşaması. İflas ise ancak yan yol olarak var (Capitalism Lab, Mad Games Tycoon).

### Cited Findings
- **STONKS-9800:** "Simulator of an 80s Japanese stock market businessman". Early Access 17 Temmuz 2023'te başladı. Mevcut modlar Free Mode ve CEO Mode: "These modes feature random events without a linear storyline." Story Mode tam sürümde gelecek. "Shady activities" ile hızlı zenginleşme mümkün. Pachinko ve at yarışı mini oyunları var. İncelemelerin %97'si olumlu (1.447 İngilizce inceleme). — [Steam: STONKS-9800](https://store.steampowered.com/app/1539140/STONKS9800_Stock_Market_Simulator/)
- STONKS-9800'de yarı rastgele olaylar (yıldız personel transferleri, ürün lansmanları, toplumsal değişimler) piyasayı oynatıyor. CEO'nun hisseyi sulandırması, ürünün başarısız olması veya şirketin çökmesi yatırımı silebiliyor. Açığa satış "Market Knowledge" statına bağlı. Eleştiri: "There are only a small handful of locales to visit, rendering their mini-games somewhat dull before long." — [Legacy of Games: First Impressions](https://legacyofgames.com/2025/12/03/first-impressions-stonks-9800/)
- PC Gamer STONKS-9800'ü "the best game you didn't play this year" olarak andı. Makale gövdesi okunamadı. — [PC Gamer](https://www.pcgamer.com/anime-finance-sim-stonks-9800-is-the-best-game-you-didnt-play-this-year/)
- **Wall Street Kid (NES, 1990):** "Every action you perform causes the time to tick by, and at 5pm game time the clock resets to 9am and it becomes the next day" (SERP özeti). Bir inceleme "The concept still holds, but the interface did not age well" diyor (SERP özeti). — [everything2](https://everything2.com/title/Wall+Street+Kid); [Steemit incelemesi](https://steemit.com/gaming/@lilrut/10-minute-1-level-game-review-wall-street-kid)
- **Good Company:** Kampanya seviyelerinde 8-13 kilometre taşı var. Bunlar bir öğretim fazı ve üç kupa fazı olarak bölünüyor. Kupa hedefleri "4.000 G kazan", "haftada 15 pil paketi üret" veya "%40 pazar payına ulaş" türünden. Sonraki seviyeler pazar payı ve ürün nitelikleri (güvenlik, pazar çekiciliği, hayırseverlik puanı) ekliyor. — [Good Company Wiki: Levels](https://wiki.goodcompanygame.com/index.php?title=Levels)
- **Universal Paperclips:** İkinci aşamada oyuncu "uses stock market investments to buy out competitors". Borsa, oyunun bir tırmanma aşaması olarak kullanılıyor. — [Wikipedia: Universal Paperclips](https://en.wikipedia.org/wiki/Universal_Paperclips)
- **İflas ve batırma oyunları:** Hedefi kendi şirketini batırmak olan bir oyun aramada bulunamadı. Capitalism Lab (Billionaire Life DLC) iflası bir seçenek olarak sunuyor: şirket tasfiye ediliyor ama oyun devam ediyor. — [Capitalism Lab](https://www.capitalismlab.com/?p=10362)
- Mad Games Tycoon 2'de bir oyuncu şirketini bilerek -$114 milyar borca sürükledi. — [Steam tartışması](https://steamcommunity.com/app/1342330/discussions/0/3113656428083196969)
- Kotaku yazarı da Mad Games Tycoon'da sanal stüdyosunu batırdığını anlatıyor. — [Kotaku](https://kotaku.com/how-i-ran-my-virtual-game-development-studio-into-the-g-1680865146)
- "BAIL OUT" GMTK 2024 jam'inde yapılmış bir şirket yönetim oyunu. — [itch.io: BAIL OUT](https://simonv.itch.io/bail-out)
- **Corporate Saboteur:** Basılıp oynanan solo bir masaüstü RPG. Oyuncu kurumsal sabotaj eylemlerini "over the final 20..." boyunca planlayıp kaydediyor (SERP özeti, cümle snippet'te kesik). Tematik olarak yakın bir analog. — [itch.io: Corporate Saboteur](https://stands-alone-games.itch.io/corporate-saboteur)
- **Not Tonight** finans dışı ama "işini yap, faturalarını öde" döngüsü için bkz. Bölüm 2. — [GameLuster](https://gameluster.com/review-not-tonight-no-really-lets-not-tonight/)

### Inferences
- Finans oyunlarının hepsi uzun ve serbest akışlı. Hiçbiri 3 dakikalık, kural değiştiren seviye yapısı kullanmıyor. Borsacı Paniği'nin seviye yapısı türde yeni bir şey olarak sunulabilir: "her şirket bir dosya" ya da "her vaka bir şirket".
- **STONKS-9800'ün yarı rastgele olayları** kaos olay havuzuna ilham verebilir. Örnek olaylar: yıldız yönetici istifası, ürün geri çağırma, hisse sulandırma, temettü haberi. Her şirket bu havuzdan farklı ağırlıklar alarak kimlik kazanabilir. Yükselten olaylar (ödül haberi ve temettü gibi) "fren" görevi gören kaos olarak kullanılır.
- **Good Company'nin "öğretim fazı + 3 kupa" yapısı** seviye başına 3 yıldız sistemine çevrilebilir: 1 yıldız fiyatı sıfıra indirmek, 2 yıldız sarı bölgede %60'ın üzerinde kalmak, 3 yıldız şirkete özel bir challenge.
- **Corporate Saboteur ve Universal Paperclips** "şirketin son günleri" ve "aşamalı çöküş" anlatısının oyun dışında da çekici olduğunu gösteriyor. Tema anlatısı seviyeler arası ekranlarda gazete küpürleriyle taşınabilir.

### Gaps
- Wall Street Kid ve Startup Company için yalnızca SERP başlıklarına ve snippet'lerine erişildi. Yapıları (amca hedefleri, kariyer ilerlemesi) birincil kaynaktan doğrulanamadı.
- "Stocks Up" adlı bir oyun bulunamadı. Bu ad doğru olmayabilir.
- Doğrudan "bilerek hisse batırma" ya da "pump-and-dump ters" temalı bir video oyunu bulunamadı. Bulunamaması kesin bir yokluk kanıtı değil.

## 5. Sonradan büyütülen jam oyunları: ilk olarak ne eklendi?

### Takeaway
Başarılı jam oyunları büyütülürken önce çekirdek mekaniği yeni bağlamlarda test eden içerik ekledi: Superhot'ta 3 seviyeden ~31 seviyeye geçiş, katana ve yeni düşmanlar; Surgeon Simulator'da aynı ameliyatın ambulans ve uzay ortamları; Keep Talking'de seviye başına modül sayısı, türü, süresi ve hata limiti. Ardından bir çerçeve ve meta anlatı geldi (Superhot'ın "superhot.exe"si, Inscryption'ın kulübe bulmacaları). En son endless veya challenge modları eklendi (Superhot, Papers, Please, Inscryption'da Kaycee's Mod, Buckshot Roulette'te Double or Nothing).

### Cited Findings
- **Superhot:** 2013 7 Day FPS Challenge'da yapıldı ve prototipte sadece üç seviye vardı. Eylül 2013'te ücretsiz tarayıcı demosu olarak çıktı. Greenlight'ta beş günde onaylandı ("the fastest... at the time"). Tam oyunda eklenenler:
  - mermiyi ikiye bölen katana,
  - yaklaşık 31 seviye,
  - yeni silahlar,
  - mermiden kaçabilen düşmanlar,
  - ağır çekimde zıplama,
  - sonlara doğru "hotswitch" (düşmanın bedenine geçme),
  - endless ve challenge modları,
  - replay editörü,
  - "superhot.exe" meta anlatısı.
  Kickstarter'da 230.000 doların üzerinde fon toplandı. — [Wikipedia: Superhot](https://en.wikipedia.org/wiki/Superhot)
- **Inscryption:** Ludum Dare 43'te ("Sacrifices Must Be Made") 48 saatte yazılan çekirdek kurallar şunlardı: çekişme tipi kazanma koşulu, kurban mekaniği ve şerit tabanlı savaş. Kulübe bulmacaları sonradan "a way of facilitating this persistent progression" olarak eklendi. Mullins: "there is an overarching system that makes each run feel like another step toward a larger goal". "much of what continues to draw the player into Inscryption exists outside of the rules of the game". — [Game Developer: How a game jam on "sacrifices" became Inscryption](https://www.gamedeveloper.com/design/how-game-jam-sacrifices-became-inscryption)
- **Surgeon Simulator 2013:** Global Game Jam 2013'te 48 saatte yapıldı, ardından 48 günde ticari sürüme dönüştürüldü. İlk ameliyatlardan sonra açılan modlar Ambulans ("surgical instruments bounce around at random") ve Uzay ("zero-g environment causes all of the instruments to free-float"). Sonraki sürümlerde hastane koridorlarında koşarken ameliyat ve göz ile diş nakilleri geldi. Şubat 2015'e kadar 2 milyon sattı. RPS: "is not a brilliant game. But it is a brilliant joke." — [Wikipedia: Surgeon Simulator 2013](https://en.wikipedia.org/wiki/Surgeon_Simulator_2013)
- **Keep Talking and Nobody Explodes:** Global Game Jam 2014'te yapıldı. Her seviye modül sayısını ve türlerini, süre limitini ve maksimum hata sayısını belirliyor. Bombalar prosedürel üretiliyor. "Needy" modüller periyodik ilgi istiyor. Işıkların sönmesi ve çalar saat gibi dikkat dağıtıcılar var. Ars Technica'ya göre modüller öğrenildikten sonra oyun "hit a chore-like rhythm". — [Wikipedia: Keep Talking and Nobody Explodes](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)
- Resmi sitede "EACH ROUND LASTS 5 MINUTES OR LESS" yazıyor. "Missions increase in difficulty as new modules are introduced" ifadesi ise SERP özetinden. — [keeptalkinggame.com: How to play remotely](https://keeptalkinggame.com/how-to-play-remotely/); [keeptalkinggame.com](https://keeptalkinggame.com/)
- Jam sırasında ekibin seviye tasarımcısı "4 complete stages (tutorial and 3 levels) on paper" hazırlamıştı (SERP özeti, r/gamedev). — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1w89ch/global_game_jam_demosresults/)
- **Baba Is You:** 2017 Nordic Game Jam'de "Not There" temasıyla yapıldı ve birinci oldu (SERP özeti). Tema "Not"un mantıktaki işlevini düşündürdü (SERP özeti). Jam ile tam sürüm arasındaki bulmaca farkları TCRF'de belgelenmiş. — [IndieGameWebsite röportajı](https://www.indiegamewebsite.com/2019/07/19/baba-is-you-developer-arvi-teikari-talks-indie-innovation-influences-and-puzzle-design/); [TCRF: Baba Is You NGJ 2017 prototipi](https://tcrf.net/Proto:Baba_Is_You/Nordic_Game_Jam_2017)
- **Celeste:** PICO-8 sürümü Ağustos 2015'te yapıldı. Süre konusunda kaynaklar çelişiyor: Wikipedia "in three days", itch.io "made in four days" diyor. Wikipedia'da jam bağlantısı belirtilmiyor. Tam oyunda 8 bölüm ve DLC var. Her bölümün B-side'ı "reuses mechanics from the main level to create a more difficult experience". C-side'lar "shorter in length but with increased difficulty". — [Wikipedia: Celeste](https://en.wikipedia.org/wiki/Celeste_(video_game)); [itch.io: Celeste Classic](https://maddymakesgamesinc.itch.io/celesteclassic)
- **Kapsamın büyümesi:** Papers, Please "birkaç hafta" olarak planlanıp 9 ay sürdü. Universal Paperclips hafta sonu projesi olarak başlayıp 9 ay sürdü. — [Wikipedia: Papers, Please](https://en.wikipedia.org/wiki/Papers,_Please); [Wikipedia: Universal Paperclips](https://en.wikipedia.org/wiki/Universal_Paperclips)

### Inferences
- **Eklenecek ilk şey: aynı görev, yeni ortam tehlikesi (Surgeon Simulator modeli).** "Aynı çökertme görevi, farklı ofis" bizim için en düşük maliyetli ve en yüksek getirili ilk genişleme. Surgeon Simulator'daki ambulans (aletler zıplıyor) ve uzay (aletler süzülüyor) birer fizik modifier'ı. Bizde karşılıkları "deprem/sarsıntı", "elektrikler sık kesiliyor" veya "klima bozuk, kâğıtlar uçuşuyor" olabilir.
- **Keep Talking'in seviye tanımı doğrudan bir veri şeması olarak kopyalanabilir.** Seviye = {aktif sabotaj araçları, aktif kaos olayları, süre, baskın eşiği (kırmızı bölge $/s ve süre), sarı bölge genişliği, müfettiş sıklığı}. Bu sayede yeni seviye çoğunlukla bir ScriptableObject satırı olur, yeni kod gerekmez.
- **Superhot'ın sırası** (önce seviye sayısı ve 1-2 yeni araç, sonra meta anlatı, sonra endless ve challenge) jam sonrası yol haritası olarak kullanılabilir. Jam süresi içinde yalnızca "3-5 şirket + 1 yeni araç + çerçeve mesajları" hedeflenmeli.
- **Celeste'in B-side'ı** (aynı mekanik, daha sert yerleşim) neredeyse bedava ikinci içerik katmanı. Her şirketin "Kara Pazartesi" versiyonu olabilir: aynı seviye, daha dar sarı bölge, daha hızlı polis.
- **Inscryption'ın kulübe bulmacaları** "run'lar arası kalıcı ilerleme" hissi için eklendi. Bizdeki karşılığı ofis duvarındaki mantar panoya her şirketten bir kanıt veya küpür eklenmesi olabilir. Pano kaçan CEO'nun izini sürer ve diegetik bir ilerleme göstergesi olur.

### Gaps
- Superhot'ın 7DFPS prototipinden tam sürüme hangi sırayla eklendiğine dair geliştirici postmortem'i bulunamadı. Bölümdeki sıra Wikipedia'daki özellik listesine dayanıyor, kronoloji kesin değil.
- Keep Talking'in jam sürümü ile tam sürüm arasındaki farklar Wikipedia'da yok.
- Baba Is You röportajının tam metni açılmadı, yalnızca SERP özeti kullanıldı.

## 6. 3 dakikalık bir seviyeye en iyi uyan tırmanma kalıpları

### Takeaway
Kaynaklara göre kısa ve süreli seviyelerde en iyi işleyen kalıplar sırasıyla şunlar:
1. Seviye başına tek yeni kural veya araç (Papers, Please, Not For Broadcast, Keep Talking).
2. Tur ortasında devreye giren bir mekân bozulması (Overcooked).
3. Seviye içi fazlar ve kademeli araç açılımı (Buckshot Roulette).
4. Opsiyonel challenge/mastery listesi (Hitman, Goose).
5. Seçilebilir zorlaştırıcı modifier kartları (PlateUp, Hitman Freelancer).

Kaçınılması gerekenler: yalnızca zorluğu artırmak (Hotline Miami eleştirisi), açıklanmayan sistemler (PlateUp), uzun bölümleri tekrar oynatmak (Not For Broadcast), tek bir optimal seçeneğe yakınsama (Lethal Company) ve kesin olmayan fizikle süre baskısı (Goose).

### Cited Findings
- Kısa süreli seviye referansları: Overcooked seviyeleri genelde 4 dakika, 1-1 seviyesi 2:30. Keep Talking'de "EACH ROUND LASTS 5 MINUTES OR LESS". — [TrueAchievements](https://www.trueachievements.com/game/Overcooked/walkthrough/3); [keeptalkinggame.com](https://keeptalkinggame.com/how-to-play-remotely/)
- Overcooked'ta tur ortası kural değişimi "a defining moment for the game's design". — [Game Developer](https://www.gamedeveloper.com/design/game-design-deep-dive-building-truly-cooperative-play-in-i-overcooked-i-)
- Keep Talking seviyesi = modül sayısı ve türleri, süre limiti ve maksimum hata. Bu parametreler zorluğun ana kaldıraçları. — [Wikipedia: KTANE](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)
- Papers, Please her güne kural ekliyor, ama bazı kurallar "today only" ve bazı günler kuralsız. — [Fextralife: Days](https://papersplease.wiki.fextralife.com/Days)
- Not For Broadcast'te her yayın "at least one new mechanic, one new idea" getiriyor. — [Kinglink Reviews](https://kinglink-reviews.com/2023/05/17/not-for-broadcast-review-a-fun-experience-but-a-bad-re-run/)
- Buckshot Roulette'te eşyalar 2. ve 3. turlarda kademeli veriliyor ve 3. turda ani ölüm kuralı devreye giriyor. — [Wikipedia: Buckshot Roulette](https://en.wikipedia.org/wiki/Buckshot_Roulette)
- Hitman'de harita başına challenge'lar mastery ve başlangıç konumu açıyor. Elusive Target'lar tek şanslı ve süreli. — [Wikipedia: Hitman (2016)](https://en.wikipedia.org/wiki/Hitman_(2016_video_game)); [TheSixthAxis](https://www.thesixthaxis.com/2021/01/21/hitman-3-mastery-unlocks-guide/)
- Hitman Freelancer'da Hardcore modifier daha fazla ödülü zorunlu bir Prestige Objective ile takas ediyor. — [Wccftech](https://wccftech.com/hitman-freelancer-qa-ioi-devs-talk-about-designing-the-game-mode-its-reception-upon-release-and-more/)
- PlateUp'ta her üç günde bir oyunu zorlaştıran kart seçiliyor. Açıklanmayan sistemler eleştiri aldı. — [LadiesGamers](https://ladiesgamers.com/plateup-review/)
- **Olumsuz örnekler:**
  - Hotline Miami: "didn't change or vary, it only escalated". — [Quick Play](https://quickplay.substack.com/p/hotline-miami)
  - Not For Broadcast'te tekrar izleme yorgunluğu. — [Reddit yorumu](https://www.reddit.com/r/patientgamers/comments/1n0mxrl/not_for_broadcast_patient_review/nb0xo51/)
  - Lethal Company'de oyuncuların optimal aylara yakınsaması. — [Steam tartışması](https://steamcommunity.com/app/1966720/discussions/0/4342103279871396041/)
  - Goose'un süreli listelerinde "imprecise" mekanikler. — [Reddit](https://www.reddit.com/r/untitledgoosegame/comments/enwvl4/this_game_is_full_of_charm_but_the_todo_quickly/)
  - Keep Talking'de modüller öğrenildikten sonra gelen "chore-like rhythm". — [Wikipedia: KTANE](https://en.wikipedia.org/wiki/Keep_Talking_and_Nobody_Explodes)

### Inferences
- **Önerilen seviye reçetesi.** Kaynak kalıpların sentezi; kendi tasarım önerimiz, kaynakta doğrudan yok. Her şirket şu bileşenlerden oluşur:
  1. Mekân kimliği: dekor, renk, şirket logosu, TV'deki şirket adı.
  2. Bir kalıcı kural değişikliği (Papers, Please).
  3. Bir tur ortası bozulma, ~90. saniye civarı (Overcooked).
  4. Üç yıldız: sıfıra indirmek, sarı bölgede %X'in üzerinde kalmak, şirkete özel challenge (Good Company ve Hitman).
  5. Giriş ritüeli: CEO'nun telesekreter mesajı (Hotline Miami ve Hitman'ın Shadow Client'ı).
  6. Çıkış ritüeli: gazete manşeti, skor, oyun stili etiketi (Hotline Miami ve Papers, Please).
- **"Kontrollü Çöküş" temasına göre kural türlerinin değerlendirmesi** (bizim yargımız):
  - *Temaya en uygun:* sarı bölgenin şeklini veya hızını değiştiren kurallar. Örnek: "Bu şirkette sarı bölge dar ama polis eşiği 15 sn." veya "Bu şirkette fiyat basamaklı düşer, devre kesici var: çok hızlı düşerse işlem 10 sn durdurulur ve müfettiş gelir." Bunlar doğrudan "kontrol" ile "çöküş" arasındaki gerilimi oynatır.
  - *Uygun:* frenlerin değişmesi. Örnek: "Kırmızı telefon yok, onun yerine faks makinesi geri alım emri basıyor." veya "Geri alım terminali sunucu odasında, blackout'ta erişilemez." Fren ve sabotaj dengesi bölgeye göre yeniden kurulur.
  - *Dikkatli kullanılmalı:* yalnızca süreyi kısaltmak ya da polisi hızlandırmak. Hotline Miami'nin "only escalated" eleştirisine düşer.
  - *Jam için riskli:* tür değiştirmek (Inscryption) ve zaman atlama mekaniği (Crack in the Slab).
- **Jam için örnek 4 şirketlik sıralama** (öneri):
  1. "Anadolu Tekstil", mevcut ofis: öğretici ve vertical slice. Yeni kural yok.
  2. "Boğaziçi Bankası": müfettiş sürekli camın arkasında, kaçak eşya tutmak daha riskli. Yeni araç: faks.
  3. "Kanal 9 Medya": TV ödül haberleri iki kat sık ve fiyatı yukarı itiyor. Sahte haber klavyesi daha etkili ama tekrar kullanım bekleme süresi var.
  4. "Mega Holding" (final): devre kesici kuralı ve 90. saniyede zorunlu blackout. Kaçan CEO'nun son mesajı.

  Her seviyenin bir "Kara Pazartesi" B-side'ı açılabilir (Celeste).
- **Modifier kartları** (PlateUp ve Freelancer) jam'de opsiyonel ikinci katman olarak eklenebilir: seviye başında 2 kart, biri "zorlaştır ama skoru çarp", diğeri "kolaylaştır ama skoru böl". Kartlar kısa ve sayısal yazılmalı.
- **Seviye içi faz kalıbı** (Buckshot Roulette): 0-60 sn "sakin piyasa" (temel sabotaj), 60-120 sn "haber akışı" (kaos olayları açılır), 120-180 sn "kapanış seansı" (polis eşiği sertleşir, ama sarı bölgede kalan her saniye çift puan). 3 dakikalık tek seansın kendi içinde bir yay çizmesini sağlar.
- **Tekrar oynanabilirlik:** 3 dakikalık seviye zaten kısa olduğu için Not For Broadcast tarzı tekrar yorgunluğu düşük. Asıl risk Keep Talking'deki "chore-like rhythm". Bunu kırmak için şirket başına rastgele seçilen 2-3 kaos olayı ve rastgele bir "bugünün kuralı" kullanılabilir (Papers, Please'in prosedürel kalabalığı ve Lethal Company'nin hava modifier'ı).

### Gaps
- 3 dakikalık seviyeler için "ideal tırmanma" üzerine doğrudan bir GDC konuşması veya akademik kaynak bulunamadı. Bu bölümün sonuçları örnek oyunlardan çıkarım.
- WarioWare'in hızlanma ve tırmanma tasarımına dair güvenilir bir birincil kaynak bulunamadı. SERP'te yalnızca forum içerikleri çıktı.
- Overcooked 2 seviye süreleri doğrulanamadı. Yalnızca birinci oyunun fan rehberi verileri var.

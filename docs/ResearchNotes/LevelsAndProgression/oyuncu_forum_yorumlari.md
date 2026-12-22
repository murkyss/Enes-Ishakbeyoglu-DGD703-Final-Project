# Oyuncu Forum Yorumları: Seviye Çeşitliliği, Tekrar ve Tekrar Oynanabilirlik (kısa kaos / iş-simülasyonu / PSX / jam oyunları)

> Yöntem notu: Veriler 24 Ekim 2026'da toplandı. Apify ile `apify/google-search-scraper` (2 koşu, 28 sorgu) ve `trudax/reddit-scraper-lite` (3 koşu, 16 Reddit başlığı, toplam 87 gönderi+yorum) çalıştırıldı. Apify'ın toplam maliyeti yaklaşık **$0.60** oldu (bütçe $0.80). Steam inceleme aktörü `automation-lab/steam-game-reviews-scraper` iki denemede de 0 inceleme döndürdü ($0.003/koşu). Günlükte Steam `appreviews` uç noktası için "Invalid JSON / Rate limited" hataları görülüyor. Aynı uç nokta doğrudan curl ile de ana sayfaya 302 yönlendirmesi veriyor. Bu yüzden Steam görüşleri Google ile bulunan tekil inceleme ve tartışma sayfalarından (WebFetch) ve bir Steam inceleme meta-analizinden alındı. Reddit yorumlarının tarihleri scraper'daki `createdAt` alanından geliyor. "(Google snippet)" etiketi, o alıntının yalnızca arama sonucu özetinden geldiğini ve tam sayfanın açılmadığını gösterir.

---

## 1) Oyuncuyu "bir seviye daha" oynatan ne?

### Takeaway
Oyuncular, oturum kısa kalsa bile, her seferinde aynı çekirdek döngünün **küçük ama yeni bir şeyle** (yeni kural, yeni olay, yeni mekân, yeni "anomali" müşteri) geri gelmesini ve görünür bir **ilerleme duygusunu** istiyor. Kısa oyunlarda en sık "keşke daha uzun olsaydı" şikâyeti olumlu incelemelerden geliyor. Yani daha fazla seviye istenmesi çoğu zaman memnuniyet işareti.

### Cited Findings
- r/gamedesign'da iş-simülasyonu geliştiricisinin "sizi ne oynatıyor?" sorusuna en yüksek oylu cevaplardan biri: *"Consistency, being boring chill jobs and most importantly still having a sense of progression (maybe even a visible to do list)"* (6 oy, 2025-09-15). — [Reddit r/gamedesign](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/neagtio/)
- Aynı başlıkta: *"What keeps me playing, jobs introduce something new now and again. Risk vs. reward. Some anomalies (like meeting clients that you like or despise) and some challenges along the way. The primary gameplay loop must be solid and not demanding - play powerwash simulator and take notes."* — [Reddit r/gamedesign](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/neaxiyh/)
- Tekrar oynanabilirlik başlığında en çok oylanan yorum (32 oy, 2024-02-18): *"Fun polished gameplay mechanics that are satisfying to use over and over again. Lots a variety - this includes different builds, different enemies, different levels, different perks…"* — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1au4ku1/comment/kr1ntlw/)
- Aynı başlıkta (20 oy): *"Multiple choices and different endings is a huge one…"* ve gezinmenin kendisinin eğlenceli olması da önemli bulunuyor. — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1au4ku1/comment/kr1k37u/)
- Küçük ve basit oyunların tekrar değeri üzerine eski bir gamedev başlığından: *"The fact you die so quick you didn't get your fill. So one more try."* (Google snippet). — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/5hwnfu/what_gives_small_simple_games_replay_value/)
- Buckshot Roulette (yaklaşık 30 dk'lık bir oyun). Bir oyuncunun özeti: Ana mod bitince "Double or Nothing" modu açılıyor; *"Normal mode's replayability might not be the best, but Double or Nothi[ng]…"* (2024-04-10). — [Reddit r/BuckshotRouletteFans](https://www.reddit.com/r/BuckshotRouletteFans/comments/1c0gt44/comment/kyw9hed/)
- Bir gamedev başlığında örnek olarak: *"Buckshot Roulette takes 30 minutes to finish and has sold 2 million copies."* (Google snippet, oyuncu iddiası, doğrulanmadı). — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1iaoj24/how_much_playtime_do_you_think_a_game_has_to_have/)
- Papers, Please oyuncusu: *"I value the experience this game provided more than it's replayability… with a great escalation of difficulty over it's 31 days. But I don't find it endlessly enjoyable like FTL, N++, or Factorio."* (2022-08-08). — [Reddit r/papersplease](https://www.reddit.com/r/papersplease/comments/wjmv6o/comment/ijiaixv/)
- Papers, Please: Bir başka oyuncu ritmin kendisini seviyor: *"i like the consistency of doing basically one thing over and over… and getting into a rhythm with it. also endless mode helps lol"*. — [Reddit r/papersplease](https://www.reddit.com/r/papersplease/comments/wjmv6o/comment/ijmhxzy/)
- Steam meta-analizi (47 indie psikolojik korku oyunu, 9.566 inceleme, 2026): En sık şikâyet "The game is very short" (406 inceleme, 47 oyunun 38'inde). Bu şikâyetlerin **%79'u olumlu incelemelerden** geliyor. Fears to Fathom: Scratch Creek (2,3 saat) oyuncusu: *"I wished it was longer"*. "Length and amount of content" dileğinin %98'i olumlu incelemelerden. — [Steam Page Analyzer](https://www.steampageanalyzer.com/blog/indie-horror-game-mistakes-steam-reviews)
- Aynı analiz: Uzunluk/fiyat şikâyeti fiyatla artıyor. Ücretsizde %10,9, $7 altında %15,1, $7-12 arasında %17,4, $12 üstünde %24,2. — [Steam Page Analyzer](https://www.steampageanalyzer.com/blog/indie-horror-game-mistakes-steam-reviews)
- "Neden incelemeler 'kısa' diye takılıyor?" başlığında (2025-11-30): *"Because when people find something they like, they want it to last as long as possible."* (188 oy). *"People often value game prices in price = hours * quality…"* (130 oy). — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1pag0h0/comment/nriy3ap/), [yorum 2](https://www.reddit.com/r/gamedev/comments/1pag0h0/comment/nriyzm1/)
- Untitled Goose Game: Her bölgenin kendi to-do listesi var. Oyun bitince eski bölgelere dönülebiliyor ve daha zor bir "to do (as well)" listesi açılıyor. Eleştirmen/özet kaynaklarına göre şikâyetler kısalık ve az içerik üzerine (oyuncu forumu değil, eleştirmen ve özet kaynak). — [Epilogue Gaming](https://epiloguegaming.com/untitled-goose-game-review), [Vaporlens özet](https://vaporlens.app/app/837470/untitled_goose_game.md)

### Inferences
- Borsacı Paniği için "bir seviye daha" duygusu 180 saniyelik kısa vardiyadan doğal olarak çıkabilir ("çabuk bitti, doymadım"). Bunu kullanmanın yolu, her seviyenin sonunda görünür bir ilerleme göstermek (ör. şirketler "dosyası", sıradaki şirketin teaser'ı) ve bir sonraki seviyede **tek bir yeni şey** vaat etmek.
- Goose Game'in to-do listesi ve iş-simülasyonu oyuncularının istediği "visible to do list", sarı bölgede kalma puanının yanına **seviyeye özel isteğe bağlı görevler** eklemenin (ör. "Polis gelmeden 3 dosya imha et") tekrar oynanabilirliği artıracağını düşündürüyor.
- Buckshot'un "Double or Nothing" modeli, seviyeler bittikten sonra açılan bir endless/"kriz" modu için emsal.
- Oyuncuların "daha uzun olsun" talebi olumlu bir sinyal. Jam sürümü ücretsiz olduğu için fiyat-süre baskısı yok.

### Gaps
- Kısa job-sim veya kaos oyunlarında "one more level" davranışını ölçen nicel bir oyuncu verisi bulunamadı. Yalnızca görüşler var.
- Steam incelemeleri (Not For Broadcast, PowerWash, Lethal Company vb.) toplu olarak çekilemedi (yukarıdaki yöntem notuna bakın). Görüşler tekil sayfalardan alındı.

---

## 2) Seviyeleri "birbirinin aynı" (samey) hissettiren ne?

### Takeaway
Oyuncular "aynılık" hissini en çok **aynı mekân/iç düzen** (yeni düşman eklense bile), **tekrarlanan diyalog ve olay kartları** ve **uzun, birbirinin aynı alanlar** ile ilişkilendiriyor. Yeni içerik, oyuncunun nasıl oynadığını değiştirmiyorsa (navigasyon, öncelikli alet) yeterli sayılmıyor.

### Cited Findings
- Lethal Company v50 başlığında en çok oylanan yorum (140 oy, 2024-04-13): *"I wish they could add more different interiors. More enemies are always welcome, but IMO, I need new stages to explore."* — [Reddit r/Games](https://www.reddit.com/r/Games/comments/1c3bi35/comment/kzg2wmh/)
- Cevap (61 oy): *"a vast majority being that same interior, regardless of monster variety made it feel 'samey'"*. — [Reddit r/Games](https://www.reddit.com/r/Games/comments/1c3bi35/comment/kzg564o/)
- Aynı başlıkta: *"I'd also like for them to make each of the different tile sets feel more different to navigate. Like maybe the manor has much better lighting so you don't need a flashlight but some other gadget becomes much more important to compensate."* — [Reddit r/Games](https://www.reddit.com/r/Games/comments/1c3bi35/comment/kzixzzf/)
- r/lethalcompany'de "I just want some more variety man" (2.278 oy, 2024-08-23). En üst yorum yeni içeriğin dengesiz olabileceğini söylüyor: *"Almost anything mods add that significantly impacts gameplay is always horrendously imbalanced. I'd enjoy playing mods a lot more if they followed the base game's design philosophies more."* (549 oy). Başka bir yorum: *"make it flow with the current game state"* (160 oy). — [Reddit r/lethalcompany](https://www.reddit.com/r/lethalcompany/comments/1ez3i06/comment/ljhtknw/), [yorum](https://www.reddit.com/r/lethalcompany/comments/1ez3i06/comment/lji06hz/)
- Fears to Fathom'un yeni bölüm mekânı sorulunca: *"Somewhere that's not rinse and repeat. I know we've had 3 FTF's take place in houses but Woodbury actually felt fresh…"* (2025-01-01). — [Reddit r/FearsToFathom](https://www.reddit.com/r/FearsToFathom/comments/1hqtrr8/comment/m4snxe0/)
- Aynı başlıkta otel önerisine itiraz: *"But that's like norwood hitchhike too much"*. Yani oyuncular önceki mekânlara benzerliği hemen fark ediyor. — [Reddit r/FearsToFathom](https://www.reddit.com/r/FearsToFathom/comments/1hqtrr8/comment/m4trw06/)
- STONKS-9800 (borsa simülasyonu) Steam incelemesi (3,9 saat, önerilen): *"After maybe 2 hours of game time it feels like everything repeats every single week."* ve *"The 'normal' interactions are starting to repeat very soon…"*. Ayrıca bir karakterin *"events that happen once in a while and are something new and fresh"* olmasını övüyor. — [Steam inceleme (Kristof)](https://steamcommunity.com/id/kristofgit/recommended/1539140)
- STONKS-9800 (53 saat, önerilen): *"The dialogue is pretty repetitive, but it seems like it's still in development."* — [Steam inceleme (Flem Candango)](https://steamcommunity.com/id/FlemCandango/recommended/1539140)
- Reigns Steam tartışması (2016, eski ama mekanik açısından çok ilgili): *"the cards get WAY to repetitive towards the end of the game"*; *"I kept getting the same cards over and over again"*; *"yeah repitive. I am stuck in a loop"*. — [Steam tartışma](https://steamcommunity.com/app/474750/discussions/0/355043117519621881/)
- PowerWash Simulator tartışması (2022): Sorunun harita büyüklüğü değil, uzun ve özdeş alanları tekrar tekrar temizlemek olduğu söyleniyor. *"variety is key here"*; *"It needs more small items in it or some asymmetry to break up the tedium."*; *"I do prefer, and miss, the shorter smaller levels, not just another vehicle."* — [Steam tartışma](https://steamcommunity.com/app/1290000/discussions/0/3191370046642904209/)
- İş-simülasyonları türüne eleştiri: *"they're just quick and easy to make from a common template (Which is why they all have so many conspicuously identical features)"*; *"Art style and environment always need help… stock standard assets placed in a level but feels empty and not lived in."* — [Reddit r/gamedesign](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/nebaaou/), [yorum](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/neaxiyh/)
- İlk kişi iş-sim önerisi başlığında: *"Every quest eventually just felt like a 'go ask this person a question' or 'give me this item' after a while."* (Google snippet). — [Reddit r/gamingsuggestions](https://www.reddit.com/r/gamingsuggestions/comments/1vntkul/pc_looking_for_a_first_person_job_simulator_game/)
- Supermarket Simulator: *"The gameplay loop is repetitive and short. After a while, the game can play itself."* (Google snippet). — [Reddit r/SupermarketSimulator](https://www.reddit.com/r/SupermarketSimulator/comments/1g3i3r5/should_i_get_supermarket_simulator/)
- Hardspace: Shipbreaker: *"It gets repetitive after a while, but I really enjoyed it for the length of time it took me to finish the story."* (Google snippet). — [Reddit r/Shipbreaker](https://www.reddit.com/r/Shipbreaker/comments/1pq4png/have_you_found_any_games_even_remotely_similar/)
- Korku oyunu meta-analizinde tekrar: *"Jumpscares overused and predictable"* 174 incelemede, 23 oyunda geçiyor. Scratch Creek: *"the jump scares are pretty cheap and predictable"*. — [Steam Page Analyzer](https://www.steampageanalyzer.com/blog/indie-horror-game-mistakes-steam-reviews)
- WarioWare yorumu: *"Constant novelty... until you memorize them all. Then it gets old."* (2023-09-11). — [Reddit r/patientgamers](https://www.reddit.com/r/patientgamers/comments/16fow2u/comment/k04ntym/)

### Inferences
- Borsacı Paniği için en büyük risk şu: Yeni şirket ve mekân sadece **görsel deri** olursa (aynı masa, aynı sunucu odası, aynı 3 sabotaj), Lethal Company'deki "aynı interior → samey" tepkisi tekrarlanır. Her mekân en az bir sabotaj ya da frenin **önemini veya erişimini** değiştirmeli. Örnek: Fabrikada sunucu yerine trafo var. Gemi ofisinde telefon sinyali zayıf, bu yüzden kırmızı telefon fren olarak güvenilmez.
- TV ödül haberi ve buzlu camdan bakan müfettiş gibi kaos olayları seviyeden seviyeye aynı metinle tekrar ederse STONKS ve Reigns'teki "aynı kartlar" şikâyeti doğar. Olay havuzu şirkete özel olmalı (ör. her şirketin kendi sahte haber başlıkları).
- Lethal Company oyuncularının uyarısı: Yeni içerik çekirdek tasarımla uyumlu olmalı ("flow with the current game state"). Yeni mekanikler sarı bölge dengesini bozmadan eklenmeli.
- PowerWash oyuncuları büyük seviyelerin arasına küçük seviyeler istiyor. Bu, büyük "set-piece" şirketlerin arasına kısa ve basit vardiyalar koymayı (tempo değişimi) destekliyor.

### Gaps
- PSX/low-poly estetiğinin kendisinin "samey" hissine katkısı (ör. tüm seviyeler aynı palet) üzerine doğrudan oyuncu yorumu bulunamadı.

---

## 3) Oyuncular jam oyunlarında ne istiyor? Jam sonrası ne eklenmeli? Jüri ve oyuncular neyi ödüllendiriyor?

### Takeaway
itch.io jam yorumlarında en sık tekrar eden dilek **"daha fazla seviye"** ve **"daha zor / daha az bariz seviyeler"**. Geliştiriciler de sıklıkla süreyi seviye yerine cilaya (polish) harcadıklarını söylüyor. Oylamada kriterleri ev sahibi belirliyor (tipik olarak Tema, Eğlence/Enjoyment, Yaratıcılık/Innovation, Grafik, Ses). Reddit'te kazananlar için öne çıkan öğütler: kısa ve güçlü bir hook, görsel çekicilik, tarayıcıda oynanabilirlik ve "short and sweet".

### Cited Findings
- GMTK Game Jam 2026, "The House That Eats Letters" yorumları: *"This needs more levels after the jam's done!"*; *"I only wish there were more levels!"*; *"If you make more levels after this game jam period please update the game, I want more!"*; *"I just wish there was more game."* Geliştirici: *"I'm working on more levels!"*. Yaratıcılık en güçlü kriter (3,843), Anlatı en zayıf. — [itch.io GMTK 2026](https://itch.io/jam/gmtk-jam-2026/rate/4828287)
- GMTK 2026, "Rewind" yorumları: *"I really would have liked to see at least 1 or 2 difficult levels"*; *"More levels with less obvious solutions would likely make the experience that much more satisfying."*; *"I wish there have been more levels and for the levels to be more challenging."*; *"This can be something big with more levels and mechanics."* Geliştirici: *"we focused on polish towards then end rather than adding more levels and the ending was a bit rushed too."* ve *"We definitely plan to make some more levels after the jam rating period is over!"* (51 oy, Enjoyment #1285). — [itch.io GMTK 2026](https://itch.io/jam/gmtk-jam-2026/rate/4825048)
- Aynı oyunda tema uyumu övgüsü: *"The mechanics fit the count down theme really well."* — [itch.io GMTK 2026](https://itch.io/jam/gmtk-jam-2026/rate/4825048)
- Başka GMTK 2026 sayfalarında da aynı kalıp görülüyor (Google snippet): *"Definitely would be a good time with more levels after the jam!"*; *"…more levels and maps after the jam to make it even more amazing."*; geliştirici: *"We will probably make more levels after the jam because we didn't have a lot of time."* — [Tilematch](https://itch.io/jam/gmtk-jam-2026/rate/4822101), [To the Last Men](https://itch.io/jam/gmtk-jam-2026/rate/4825468), [GMTK girişi](https://itch.io/jam/gmtk-jam-2026/rate/4820126)
- itch.io'da sıralamalı jamlerde ev sahibi "voting criteria" belirliyor ve bir kriteri "Primary" seçebiliyor. Skor, jamdeki oy sayısının medyanına göre düzeltiliyor. — [itch.io güncelleme](https://itch.io/updates/primary-rating-criteria-for-game-jams.amp), [itch.io docs](https://itch.io/docs/creators/game-jams)
- r/gamejams "How to win game jams!" (2023): *"1.) Have a compelling and short hook. 2.) Be good at art, or hoard all the artists."*; *"Make the game custom tailored to the judging process : If it is physical jam, make party game If online make it web based. Focus all energy to make game short and sweet."* — [Reddit r/gamejams](https://www.reddit.com/r/gamejams/comments/14jc49k/comment/jpl8cwv/), [yorum](https://www.reddit.com/r/gamejams/comments/14jc49k/comment/jpl2yvq/)
- r/gamedev (2024-12): *"If you're trying to win then you want some visual polish (to get people to try it out in the list of a thousand games)… They're popularity contests, not rigorous critical analysis… They'll play the game if it looks good (screenshots, description) and then if they have any fun at all they'll rate it highly."* — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1hcp0iw/comment/m1pqqw7/)
- Jam oyunlarında tema baskısı (Google snippet): *"sticking with the theme as much as possible as to not affect the Creativity ratings"*. — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1f2q3yg/different_types_of_effort_in_game_jams_and_how_to/)
- Jam rehberi (Google snippet): *"A bit of juice catapults your game to another level."* — [Reddit r/SoloDevelopment](https://www.reddit.com/r/SoloDevelopment/comments/1tzkd03/struggling_with_game_jams_here_is_what_works_for/)
- Oyuncu tarafında "jam sonrası daha fazla seviye" dileğinin genel bir kalıp olduğunu gösteren başka itch örnekleri: *"would like to see more levels in the future if there is time after the game jam"* (WebSearch özetinden, tekil sayfa açılmadı). — [itch.io post](https://itch.io/post/15565069), [itch.io post](https://itch.io/post/1223292)

### Inferences
- Jam sürümü için seviye sayısını artırmak mantıklı, ama **cila ve tema uyumunu feda etmeden**. "Rewind" ekibi tam tersini yaptı (cila > seviye) ve yine "daha fazla seviye" istendi. Tek level'lı jam oyununa 2-3 kısa seviye eklemek, "more levels" yorumlarını doğrudan karşılar.
- "Kontrollü Çöküş" teması yaratıcılık/tema kriterinde güçlü bir avantaj. Her yeni seviye temayı farklı bir açıdan yorumlamalı (ör. bir şirkette "çöküş" hisse fiyatı, diğerinde itibar ya da müşteri sayısı olabilir). Böylece tema uyumu seviye çeşitliliğiyle birlikte artar.
- Oylayan oyuncular ekran görüntüsü ve açıklamaya bakıp tıklıyor. Her seviyenin ayırt edici bir görsel kimliği olması, jam sayfası ekran görüntülerinde "birden fazla mekân" göstermeyi sağlar.

### Gaps
- Türk jamlerinde (ör. "Kontrollü Çöküş" teması) jüri ve oyuncu yorum kültürüne dair kaynak bu araştırmada taranmadı.
- Jam oyunlarında seviye sayısı ile puan arasında ilişki kuran bir veri bulunamadı.

---

## 4) Yeni mekân, yeni mekanik ve yeni kural tepkileri nasıl?

### Takeaway
Oyuncular **yeni mekânı** taze his için önemli buluyor ("rinse and repeat" olmasın). Ancak mekân, oynanışı değiştirdiğinde gerçekten "yeni" sayılıyor. **Yeni mekanik** öğrenme hazzı veriyor ve "tanıt → pekiştir → ustalaş" sırasıyla verildiğinde seviliyor. **Yeni kural** (Papers, Please'in günlük kuralları) monotonluğu kıran, zorluğu da artıran düşük maliyetli bir araç. Oyuncular bunu endless modda bile istiyor.

### Cited Findings
- Hitman oyuncusu: *"I have found starting in a new location helps see the same story from a different perspective."* (Google snippet). — [Reddit r/HiTMAN](https://www.reddit.com/r/HiTMAN/comments/l8yord/how_do_you_guys_get_into_the_mindset_of_replaying/)
- Hitman 3 hakkında: *"Do you actually think that there are no new stories, gear, or weapons? The things that literally come with every new location?"* (Google snippet). Yani oyuncular mekânla birlikte yeni hikâye ve ekipman bekliyor. — [Reddit r/HiTMAN](https://www.reddit.com/r/HiTMAN/comments/k96uyt/hitman_3_looks_to_be_an_exact_continuation_of_2/)
- r/truegaming (2018, eski): *"People really like learning new things and having new experiences, and adding new mechanics satisfies that… Gimmicks (mechanics only used once, or a few times) can be very successful as well. Look at the Mario games…"*; başka bir yorum: *"there do need to be new challenges and scenarios to make it feel fresh."*; OP'ye göre Hitman bunu *"with scenarios as well as setting"* ile yapıyor. — [Reddit r/truegaming](https://www.reddit.com/r/truegaming/comments/8wn9m1/comment/e1xuuvv/), [yorum](https://www.reddit.com/r/truegaming/comments/8wn9m1/comment/e1wuc6g/)
- r/patientgamers "sürekli yeni fikirle şaşırtan oyunlar" (546 oy, 2023-09-11): OP *"The element of surprise is key here."* diyor. Başlıktaki bir yorum (Google snippet): *"It would give three levels with a new mechanic: a training level where it's introduced, a second level to let you get familiar with it, and…"*. — [Reddit r/patientgamers](https://www.reddit.com/r/patientgamers/comments/16fow2u/games_that_constantly_surprise_the_player_with/)
- Bir öneri başlığından (Google snippet): *"Being introduced a new mechanic is always enjoyable and a nice surprise."* — [Reddit r/gamingsuggestions](https://www.reddit.com/r/gamingsuggestions/comments/1oaqtjc/any_good_games_that_continually_or_periodically/)
- Roguelike dışı içerik uzatma: Incremental oyunlarda *"a new mechanic will 'recontextualize' an existing one, giving you new ways to use it"* (29 oy, 2024-11-19). — [Reddit r/gamedesign](https://www.reddit.com/r/gamedesign/comments/1gv61eu/comment/lxzcqv1/)
- Papers, Please formülü üzerine (r/gamedev, 2025-03): *"the banality and repetition of the mechanics helped reinforce the narrative in an incredibly effective way"* (28 oy). *"It also was greater than the sum of its parts due to the story and the heavy choices…"* (32 oy). Klonlar aynı formülü alıp hikâye ve seçim katmanını vermediği için zayıf kalıyor. — [Reddit r/gamedev](https://www.reddit.com/r/gamedev/comments/1j62tfa/comment/mgljg9e/), [yorum](https://www.reddit.com/r/gamedev/comments/1j62tfa/comment/mglkov4/)
- Papers, Please oyuncusu (2025-05) endless modda bile **değişen kurallar ve günler** istiyor: *"I wish there was a chill mode like the story, but infinite, where rules can change from time to time… every day it will get harder…"*. Cevap: *"Thats what I thought the 'Endurance' mode was about. Kinda dissapointed"*. Öneri: Contraband Police'in iki endless modu. — [Reddit r/papersplease](https://www.reddit.com/r/papersplease/comments/1kgv952/a_endless_mode_but_with_days_changing_rules/), [yorum](https://www.reddit.com/r/papersplease/comments/1kgv952/comment/mr3bh3o/)
- Lethal Company: Mekân değişince farklı aletin önemli hale gelmesi önerisi (bkz. Bölüm 2). — [Reddit r/Games](https://www.reddit.com/r/Games/comments/1c3bi35/comment/kzixzzf/)
- Fears to Fathom topluluğu her yeni bölümde yeni mekân istiyor (orman, motel, otel, ev istilası). Woodbury'nin farklı mekânı "fresh" bulunmuş. — [Reddit r/FearsToFathom](https://www.reddit.com/r/FearsToFathom/comments/1hqtrr8/where_would_you_want_the_next_fears_to_fathom/)

### Inferences
- Borsacı Paniği için önerilen formül: **Yeni şirket + yeni mekân = bağlam ve hikâye**, **yeni kural = zorluk ve taze karar**, **yeni mekanik = seviye başına en fazla bir tane**, tanıt-pekiştir-ustalaş sırasıyla. Ör. 1. seviye ofis (temel), 2. seviye yeni bir fren ya da sabotaj tanıtılır, 3. seviye bunu yeni bir kuralla birleştirir.
- Papers, Please'in "yeni gün, yeni kural" yapısı bu oyuna doğrudan uyuyor. Örnek kurallar: "Bu şirkette Mali Polis daha hassas, kırmızı bölge daha geniş", "TV bu vardiyada iki kat etkili", "terminal geri alımı yalnızca 2 kez".
- Süreklilik için Papers, Please'in klonlara üstün geldiği nokta (hikâye ve ağır seçimler) önemli. Seviyeler arasında kaçan CEO'nun izini süren bir meta-hikâye ya da aynı müfettişin farklı şirketlerde tekrar görünmesi sürekliliği sağlayabilir.

### Gaps
- Mekân, mekanik ve kural değişikliklerini doğrudan karşılaştıran (A/B benzeri) bir oyuncu tartışması bulunamadı. Bulgular dolaylı.
- Not For Broadcast'te her yayına yeni mekanik eklenmesine dair oyuncu yorumu bulunamadı. Bulunan kaynaklar eleştirmen yorumları: "as the days pass, you are introduced to the more complex elements" ([Bonus Stage](https://www.bonusstage.co.uk/archives/159103)), "one of the most stressful games I have ever played" ([KeenGamer](https://keengamer.com/articles/reviews/pc-reviews/not-for-broadcast-review-stress-tested-pc/)).

---

## 5) Kısa oturumlu oyunlarda zorluk eğrisi

### Takeaway
Oyuncular kısa jam oyunlarında genellikle **çok kolay** seviyelerden şikâyet ediyor ("daha zor 1-2 seviye", "less obvious solutions"). Story-sim türünde ise **kademeli tırmanış** (Papers, Please'in 31 günü) övülüyor. Zaman baskısı, oyuncunun okuma ya da anlama süresini cezalandırdığında sinir bozucu bulunuyor (Reigns zamanlayıcıları).

### Cited Findings
- GMTK 2026 "Rewind": *"I really would have liked to see at least 1 or 2 difficult levels"*; *"this was more of a short narrative experience with really easy puzzles"*. Buna karşılık *"the difficulty is really balanced"* ve *"Fun puzzle game that was both intuitive but challenging"* diyenler de var. — [itch.io GMTK 2026](https://itch.io/jam/gmtk-jam-2026/rate/4825048)
- Papers, Please: *"a great escalation of difficulty over it's 31 days"*. — [Reddit r/papersplease](https://www.reddit.com/r/papersplease/comments/wjmv6o/comment/ijiaixv/)
- Papers, Please endless önerisi: *"every day it will get harder, you have to get an amount of people inside, find among the people a spy…"*. — [Reddit r/papersplease](https://www.reddit.com/r/papersplease/comments/1kgv952/a_endless_mode_but_with_days_changing_rules/)
- Reigns zamanlayıcıları (Steam, 2016): *"The timers are the most annoying"*. Bir oyuncunun kaynağı diyaloğu okurken sıfıra inmiş. Öneri: zamanlayıcı tıklarını günde *"3 or 4"* ile sınırlamak. OP: zamanlayıcılar aceleye zorluyor ve bu *"not enjoying the game"*. — [Steam tartışma](https://steamcommunity.com/app/474750/discussions/0/355043117519621881/)
- PowerWash Simulator (2022): *"The trend towards larger, more complicated maps has made playing this game downright exhausting."*; *"Perhaps having smaller jobs in the middle would be a good idea, so you can take a break…"*. — [Steam tartışma](https://steamcommunity.com/app/1290000/discussions/0/3191370046642904209/)
- Korku meta-analizinde "Difficulty balance" şikâyeti 134 incelemede, 24 oyunda görülüyor. Bunların %53'ü olumlu incelemelerden. — [Steam Page Analyzer](https://www.steampageanalyzer.com/blog/indie-horror-game-mistakes-steam-reviews)
- STONKS-9800: *"Played at Normal level it's pretty easy once you get a bit of capital behind you."* — [Steam inceleme](https://steamcommunity.com/id/FlemCandango/recommended/1539140)
- STONKS-9800: *"it doesn't feel rewarding to think and plan, because the player 50% of the time gets rewarded with bad rng."* — [Steam inceleme](https://steamcommunity.com/id/kristofgit/recommended/1539140)
- Not For Broadcast eleştirmen notu (oyuncu değil): Zorluk 5 ayar ve özel mod ile kişiselleştirilebiliyor. Bunaltıcı jonglörlük çoğunlukla bilinçli tasarım olarak görülüyor. — [UploadVR](https://uploadvr.com/not-for-broadcast-vr-review/)

### Inferences
- 180 saniyelik vardiyada zorluk, süreyi kısaltmak yerine **sarı bölgenin daralması**, **kaos olaylarının sıklığı** ve **yeni kural** ile artırılmalı. Böylece oyuncu her seviyeyi aynı sürede oynar, ama karar yükü artar.
- Reigns dersi: Kaos olayları (müfettiş, TV haberi) oyuncu okurken ya da bir eylemin ortasındayken cezalandırıcı olmamalı. Fiyat etkisi görünür ve okunabilir olmalı. STONKS'taki "plan yapmak ödüllendirilmiyor, RNG" şikâyeti, rastgeleliğin sarı bölge kontrolünü ezmemesi gerektiğini gösteriyor.
- Jam oyuncuları kolaylıktan sıkılıyor. Son seviyeyi belirgin şekilde zor yapmak ve isteğe bağlı bir "zor" ya da "Double or Nothing" modu eklemek, hem kolaylık şikâyetini hem tekrar oynamayı karşılar.
- PowerWash dersi: Uzun ve zor bir seviyenin ardından kısa bir "nefes" seviyesi koymak tempoyu korur.

### Gaps
- 1-3 dakikalık seviye uzunluğuna sahip oyunlarda optimal seviye sayısı ya da zorluk artış hızı üzerine oyuncu verisi bulunamadı.

---

## 6) Borsa / finans / ofis oyunları hakkında oyuncu yorumları

### Takeaway
Borsa oyunlarında oyuncular **estetik ve atmosferi** (STONKS-9800'ün 80'ler havası) seviyor. Şikâyetler ise **sığ mekanikler**, **hızla tekrar eden olay ve diyaloglar** ve **planlamayı boşa çıkaran rastgelelik** üzerine. Ofis ve iş-simülasyonlarında "boş, yaşanmamış ortam" ve "şablon özellikler" eleştiriliyor. İflas ve başarısızlık anları ise eğlenceli olabiliyor.

### Cited Findings
- STONKS-9800 (3,9 saat, önerilen): *"VERY aesthetically pleasing… Unfortunately it feels like there is very little to do"*; *"This is more of a life sim than a stock simulator"*; *"All the game mechanics are shallow... too shallow"*; *"The progression is super slow and of course rng"*. — [Steam inceleme (Kristof)](https://steamcommunity.com/id/kristofgit/recommended/1539140)
- STONKS-9800 (12,6 saat): *"a slow-burn progression that opens up significantly once you can start your own company around the 10-hour mark"*; Easy modda tekrarlanan iflaslar *"more funny than frustrating"*. — [Steam inceleme (snowywarriors)](https://steamcommunity.com/id/snowywarriors/recommended)
- STONKS-9800 (53 saat): *"I've never played anything like this before, but I've enjoyed it."* — [Steam inceleme (Flem Candango)](https://steamcommunity.com/id/FlemCandango/recommended/1539140)
- STONKS-9800'ün 100 bin kopya sattığı ve "dating sim + economics sim" olarak tarif edildiği bir topluluk paylaşımı (Google snippet, oyuncu iddiası). — [Reddit r/UA_Gamers](https://www.reddit.com/r/UA_Gamers/comments/1rtlkay/)
- Insider Trading: Borsa temalı roguelike deckbuilder. "Balatro ve Luck be a Landlord'dan etkilendi" deniyor ve demo için "Insider Trading demo is incredible" başlığı açılmış (Google snippet). Borsa temasının hızlı ve tekrar oynanabilir bir döngüyle birleştiği bir emsal. — [Reddit r/Games](https://www.reddit.com/r/Games/comments/1kpnvia/insider_trading_naiive_roguelike_deckbuilder_on/), [Reddit r/roguelites](https://www.reddit.com/r/roguelites/comments/1lwwlsx/insider_trading_demo_is_incredible/)
- Borsa oyunu arayan oyuncular derin simülasyon olarak Wall Street Raider'ı öneriyor (Google snippet). Bu, derin finans simülasyonu ile arcade kaos oyunu kitlesinin farklı olduğunu düşündürüyor. — [Reddit r/tycoon](https://www.reddit.com/r/tycoon/comments/1bbrusa/recommendation_for_a_good_stock_market_game_i_was/)
- İş-simülasyonları: Gerçekçilik değil eğlence isteniyor. *"Job Simulators only keep the fun bits about the job"*; *"If we wanted realism we would be living life, not playing games. Emotional stimulation is a better design."* — [Reddit r/gamedesign](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/neawyi2/), [yorum](https://www.reddit.com/r/gamedesign/comments/1nhb6ho/comment/nebbzkg/)
- Not For Broadcast (TV yayın masası kaos simülasyonu): *"It is the perfect mixture of chaotic energy with legitimate laugh out loud WTF…"* (Google snippet). — [Reddit r/funhaus](https://www.reddit.com/r/funhaus/comments/nmxeyy/donotupload_gameplaymp4/)
- Not For Broadcast Steam incelemesi: *"the humor is great, even if it can sometimes be a bit repetitive"* (Google snippet). DLC hakkında: *"It's way less repetitive and waaaay longer of the DLC before"* (Google snippet). — [Steam inceleme](https://steamcommunity.com/profiles/76561199763078867/recommended/1147550), [Steam DLC inceleme](https://steamcommunity.com/id/iTirpitz/recommended/2303600)
- Aggregator (Valve verisi değil): Not For Broadcast için yinelenen şikâyetler arasında "repetitive and tedious gameplay mechanics" sayılıyor. İncelemelerin yaklaşık %94'ü olumlu. — [Vaporlens](https://vaporlens.app/app/1147550/not_for_broadcast/stats/details)

### Inferences
- Borsacı Paniği, STONKS-9800'ün zayıf yönünden (sığ ve yavaş, RNG ağırlıklı) kaçıp güçlü yönünü (retro estetik ve atmosfer) alabilir. Yani kısa, okunabilir ve tamamen oyuncu eylemine bağlı bir fiyat eğrisi.
- "İflaslar komik" gözlemi, oyunun "batırma" fantezisinin mizah potansiyelini destekliyor. Her şirkette batışın farklı ve komik bir sonu ya da gazete manşeti olması bir ödül anı olabilir.
- Ofis ortamı "boş ve yaşanmamış" eleştirisine karşı, her şirketin ofisi şirket kimliğiyle dolu olmalı (logo, tabela, masadaki eşyalar, şirkete özel sahte haber metinleri).

### Gaps
- "Hisseyi bilerek düşürme" ya da "şirketi bilerek batırma" temalı bir borsa oyunu hakkında oyuncu yorumu bulunamadı.
- Ofis kaos oyunları (ör. ofisi dağıtma temalı küçük indie'ler) için Steam incelemeleri, Steam erişim sorunu nedeniyle toplanamadı.

---

## 7) "Bilerek kaybetme", "yavaş kaybetme" ve denge gerilimi mekanikleri (Reigns vb.)

### Takeaway
"Ne çok ne az" denge mekaniği (Reigns'in 4 göstergesi) oyunculara gerilimli ve bulmaca gibi geliyor. Şikâyetler ise **zorunlu orta yol** hissi, **tekrar eden kartlar**, **etkilerin belirsizliği** ve **acele ettiren zamanlayıcılar** üzerine. Hedefin kaybetmek olduğu oyunlar küçük bir niş olarak var (jam teması "the goal is to lose"). Ancak "kontrollü çöküşü" doğrudan tartışan oyuncu yorumu bulunamadı.

### Cited Findings
- Reigns Steam tartışması OP (2016): *"you always have to be balanced or one of your resources depletes (or gets too high)"* ve bunu *"very forced"* buluyor. Başka bir oyuncu oyunu *"more a 'puzzle' than a simulation"* olarak görüyor: *"balance the 4 powers regardless of what the choice really means"*. — [Steam tartışma](https://steamcommunity.com/app/474750/discussions/0/355043117519621881/)
- Reigns hakkında r/Games tartışması (Google snippet): *"Meters go up and down. They can't get too low or too high. They provide narration around said meters, and unique events occur."* — [Reddit r/Games](https://www.reddit.com/r/Games/comments/5ndrhs/reigns_2016_game_discussions/)
- Okul gazetesi incelemesi (oyuncu forumu değil): Oyun, kararların göstergeleri olumlu mu olumsuz mu etkileyeceğini söylemiyor. Zor olan *"to strike a balance between all the factors"*. — [North Pointe](https://northpointenow.org/reigns-app-engages-fun-and-logic/)
- Eleştirmen özeti (WebSearch üzerinden OpenCritic): Reigns *"more of a balancing act than a moral dilemma"*, *"as satisfying as it is frustrating"*. Top critic ortalaması 78 (WebSearch özeti, sayfa doğrudan açılmadı). — [OpenCritic](https://opencritic.com/game/3110/reigns)
- Death and Taxes Steam incelemesi (Google snippet): *"If you've played any casual management sim before (like Reigns you'll find these systems familiar: there are four different meters to balance…"*. Başka bir oyunun incelemesi: *"Where Reigns and similar games make it a challenge to balance the needs of the various factions, this game makes it rather trivial to do so."* Yani denge kolaylaşınca gerilim kayboluyor. — [Steam Death and Taxes](https://steamcommunity.com/app/1166290/reviews/?browsefilter=toprated), [Steam inceleme (berlinflight)](https://steamcommunity.com/id/berlinflight/recommended)
- "Kaybetmek hedef" jam temasıyla yapılmış bir itch oyunu: Deja Vu Die. Oyuncu çok canlı bir karakteri olabildiğince hızlı kaybettirmeye çalışıyor (WebSearch özeti). — [itch.io Deja Vu Die](https://envisioncoding.itch.io/dajavudie)
- TVTropes "Misère Game" kavramı: Kaybetme koşulunu sağlayarak kazanma (ör. son hamleyi yapan kaybeder). — [TVTropes](https://TVTropes.org/pmwiki/pmwiki.php/Main/MisereGame)
- STONKS-9800 oyuncusu: Tekrarlanan iflaslar *"more funny than frustrating"*. Başarısızlık mizahla sunulunca cezalandırıcı hissettirmiyor. — [Steam inceleme](https://steamcommunity.com/id/snowywarriors/recommended)

### Inferences
- Borsacı Paniği'nin "sarı bölgede kal" puanlaması, Reigns'in iki uçlu göstergesine benziyor (çok hızlı: polis baskını, çok yavaş: vardiya biter). Reigns'ten alınacak dersler:
  - (a) Eylemlerin fiyata etkisi önceden sezilebilir olmalı (ikon, ses, grafik ipucu).
  - (b) Kaos olayları her seviyede farklı ve şirkete özel olmalı. Aksi halde "same cards" etkisi oluşur.
  - (c) Zaman baskısı okumayı cezalandırmamalı.
- "Very forced / puzzle" eleştirisi, oyuncuya sarı bölgede kalmanın **birden fazla stil** ile mümkün olduğunu göstermenin önemli olduğunu düşündürüyor. Ör. sık küçük sabotaj ile seyrek büyük sabotaj ve fren yaklaşımı. Seviye kuralları farklı stilleri ödüllendirebilir.
- Denge kolaylaşınca gerilim kayboluyor (Death and Taxes karşılaştırması). Bu yüzden ileri seviyelerde sarı bölgenin daralması ya da kayması anlamlı.

### Gaps
- "Kontrollü çöküş" / "yavaş kaybet" hedefli oyunlar (ör. bilerek iflas, "The Producers" tarzı) hakkında son 3 yıldan Reddit veya Steam oyuncu tartışması bulunamadı. Reigns kaynakları 2016 tarihli.
- Reigns'in Steam incelemeleri toplu çekilemedi. Yalnızca 2016 tarihli bir tartışma başlığı ve snippet'ler kullanıldı.

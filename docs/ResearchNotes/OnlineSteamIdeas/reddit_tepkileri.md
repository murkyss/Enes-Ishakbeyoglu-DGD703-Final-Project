# Reddit Tepkileri: 2026'nın Viral İndie / Co-op / Parti Oyunları (Borsacı Paniği'nin online + Steam sürümü için)

> **Yöntem notu (26 Ekim 2026):** Reddit'in herkese açık JSON uç noktası 403 döndürdü. Headless Brave da boş sayfa verdi. Bu yüzden veriler Apify ile toplandı. Kullanılan aktörler:
> - `automation-lab/reddit-scraper`: Alt-forum "top / yıl" listeleri ve arama. Listelerde puan geliyor, aramada ve tekil gönderi çekiminde puan 0 dönüyor.
> - `clearpath/reddit-post-comments-bulk-scraper`: Puanlı arama ve yorumlar ("top" sıralı, gönderi başına ilk 10 yorum).
>
> Toplam 7 koşu yapıldı: 0.0513 + 0.1146 + 0.0111 + 0.1865 + 0.1945 + 0.0743 + 0.0915 = **≈ $0.72** (bütçe $1.20). Ham JSON'lar scratchpad'deki `apify-reddit/raw/` klasöründe.
>
> Puanlar ve yorum sayıları scrape anındaki (26.10.2026) değerler. Yorum alıntılarındaki `[puan]` o yorumun oy sayısı. "Tarih" gönderinin ya da yorumun UTC tarihi.
>
> Sınırlar:
> - Yorumlar her gönderinin en çok oylanan ilk ~10 yorumu (dallar dahil), yani tam döküm değil.
> - Görsel gönderilerin (meme, starter pack) içeriği görülemedi. Sadece başlık ve yorumlar okunabildi.
> - Reddit dışı kaynaklar (basın) yalnızca bağlam için kullanıldı ve öyle işaretlendi.
>
> 24 Ekim'deki "seviye ve süreklilik" araştırmasındaki `oyuncu_forum_yorumlari.md` dosyasında olan konular (kısa oyun = "keşke uzun olsaydı", Papers Please / Buckshot Roulette tekrar oynanabilirliği) burada tekrarlanmadı.

---

## 1) Son ~6 ayda (Mayıs–Ekim 2026) en çok ilgi gören indie gönderileri ve formatları

### Takeaway
İndie alt-forumlarında açık ara kazanan format **kısa oyun içi video klip** + **birinci tekil/çoğul şahıs, tek cümlelik kanca başlık**. Başlık kalıpları: "I made / We made a game where…", "I added X to my game", "Should I keep making…?". Mayıs–Ekim aralığında altı alt-forumdan alınan 53 üst gönderinin 26'sı video, 11'i görsel, 12'si metin, 4'ü link. Metin gönderiler neredeyse yalnızca r/gamedev'de öne çıkıyor ve orada "gelir rakamı / postmortem" formatı kazanıyor. Fragman paylaşımı da işe yarıyor ama en yüksek puanlar fragmana değil, tek bir mekaniği gösteren absürt klibe gidiyor.

### Cited Findings
**Format istatistiği.** r/IndieGaming, r/indiegames, r/IndieDev, r/gamedev, r/playmygame ve r/CoOpGaming'in "top / yıl" listelerinden, 1 Mayıs 2026 sonrası 53 gönderi sayıldı:
- Dağılım: 26 video, 11 görsel, 12 metin, 4 link.
- Başlıkların 21'i "I / We / My" ile başlıyor. 5'i soru cümlesi.
- r/IndieGaming'de 12 gönderinin 11'i video.
- r/gamedev'de 12 gönderinin 8'i metin, 4'ü haber linki.
- Kaynak: Apify ham verisi (`runA_top_indie.json`, `runF_more.json`).

**Pencere içindeki en yüksek puanlı örnekler (puan / yorum, tarih, format):**
- "We're sick of platformers so we made one where you get to be the bad guy" (Hostile Architect). 17.395 / 667, 25.09.2026, video. 2 kişilik ekip. Gönderide: "Yesterday our trailer blew up on Instagram. But this is Reddit and you people are harsher critics." — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1wq043w/were_sick_of_platformers_so_we_made_one_where_you/)
- "Been working on water reflections for my little sailing game". 13.932 / 483, 31.08, video (teknik "juice" klibi). — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1w35mi8/been_working_on_water_reflections_for_my_little/)
- "It appears someone other than us 4 devs has played our game". 11.866 / 135, 08.05, görsel (öz-ironik meme). — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1t6vrtc/it_appears_someone_other_than_us_4_devs_has/)
- "Level Design Is My Passion" (Soda-Powered Penguin). 10.948 / 504, 22.07, video (zor bir bölümün klibi, ironik başlık). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1v3gu1n/level_design_is_my_passion/)
- "I tried to make quitting my game feel like a bad decision". 10.588 / 368, 08.08, video (menü / çıkış ekranı şakası). — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1vishhm/i_tried_to_make_quitting_my_game_feel_like_a_bad/)
- "I revamped this boss's design, what do you guys think?". 10.335 / 377, 18.10, görsel (önce/sonra). — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1x8qus5/i_revamped_this_bosss_design_what_do_you_guys/)
- "Last year, miHoYo copied my solo-dev puzzle game…". 10.019 / 530, 26.05, video (mağdur hikâyesi). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1toc03q/last_year_mihoyo_copied_my_solodev_puzzle_game_in/)
- "Some players said my game's enemies were too cute so they didn't want to fight them. I think I found a solution". 9.948 / 165, 14.05, görsel. — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1tcx78f/some_players_said_my_games_enemies_were_too_cute/)
- "I made a Wario Ware-like game about the current political climate". 9.091 / 276, 08.09, video. Bir haftada, yarışma için yapılmış, itch.io'da ücretsiz. — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1wasaax/i_made_a_wario_warelike_game_about_the_current/)
- "New playtest available for everyone." 8.464 / 327, 09.09, video. — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1wbhjb3/new_playtest_available_for_everyone/)
- "We have a really cool trailer, so excited to finally share it!" 7.408 / 261, 01.05, video (fragman). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1t10kci/we_have_a_really_cool_trailer_so_excited_to/)
- "Should I keep making this Sandman inspired game where you are 500k grains of physically simulated sand?" 6.561 / 526, 15.09, video ("devam edeyim mi?" sorusu, fizik prototipi). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1whacoy/should_i_keep_making_this_sandman_inspired_game/)
- "We made a co-op game where you guys have to cheat to pass impossible exams". 5.987 / 152, 13.05, video (co-op kopya çekme oyunu). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1tcb4zc/we_made_a_coop_game_where_you_guys_have_to_cheat/)
- "I wish I had a tire and a veeery big slope, so I made this prototype". 5.376 / 438, 02.10, video (fizik prototipi). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1wvwfm1/i_wish_i_had_a_tire_and_a_veeery_big_slope_so_i/)
- "I'm making a game where you eliminate others by typing the number on their forehead". 4.485 / 322, 03.10, video (çok oyunculu parti konsepti). — [r/indiegames](https://www.reddit.com/r/indiegames/comments/1wwluai/im_making_a_game_where_you_eliminate_others_by/)
- "I made this boomer shooter where you can blow everything (and everyone) to pieces :D". 4.956 / 457, 18.10, video. — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1x8ozlc/i_made_this_boomer_shooter_where_you_can_blow/)
- "AI art in your game should be an instant ban from this sub". 3.887 / **2.108 yorum**, 13.08, metin. En çok tartışılan gönderi tipi bu. — [r/indiegames](https://www.reddit.com/r/indiegames/comments/1vn7vha/ai_art_in_your_game_should_be_an_instant_ban_from/)

**r/gamedev'de kazanan format: rakamlı postmortem / ekonomi:**
- "How $560,000 in Steam gross revenue turns into just $73,000 for an indie dev". 3.411 / 853, 07.10. — [r/gamedev](https://www.reddit.com/r/gamedev/comments/1wzv6kr/how_560000_in_steam_gross_revenue_turns_into_just/)
- "17 days ago I launched a game where only one person in the world can play at a time…". 2.948 / 299, 22.10. — [r/gamedev](https://www.reddit.com/r/gamedev/comments/1xcqrtm/17_days_ago_i_launched_a_game_where_only_one/)
- "We made $361,657 gross revenue in the first 24 hours after releasing our 4 month game". 2.326 / 417, 29.07. — [r/gamedev](https://www.reddit.com/r/gamedev/comments/1v9z4vi/we_made_361657_gross_revenue_in_the_first_24/)

**Genel oyuncu alt-forumlarında (r/gaming, r/pcgaming, r/Games) indie oyunlar haber ya da rakam olarak yükseliyor:**
- "Meccha Chameleon has sold 10 million copies in 16 days + some math". 6.346 / 756, 26.06. — [r/gaming](https://www.reddit.com/r/gaming/comments/1ug5j0z/meccha_chameleon_has_sold_10_million_copies_in_16/)
- "in five days 'how to fish' has reached an all time player count of 370,000". 3.874 / 184, 25.08. — [r/Steam](https://www.reddit.com/r/Steam/comments/1vy7kfx/in_five_days_how_to_fish_has_reached_an_all_time/)
- r/Games ve r/pcgaming'in yıllık zirvesinde indie oyun gönderisi yok. Zirvede AI, Steam Machine, GTA 6 gibi endüstri haberleri var. Pencere dışı istisna: "After 4 years of work, solo dev breaks down in tears…", 24.069 puan, 18.03.2026. — [r/pcgaming](https://www.reddit.com/r/pcgaming/comments/1rx460t/after_4_years_of_work_solo_dev_breaks_down_in/)

**Meme yayılımı oyuncu topluluklarının dışına taşıyor:**
- "Meccha Chameleon but in real life". 36.002 puan, r/oddlysatisfying, 08.07. — [Reddit](https://www.reddit.com/r/oddlysatisfying/comments/1uqp30m/meccha_chameleon_but_in_real_life/)
- "Are ya winning, devs?" (Meccha meme'i). 11.435 puan, r/SoloDevelopment, 20.06. — [Reddit](https://www.reddit.com/r/SoloDevelopment/comments/1ub971w/are_ya_winning_devs/)

**Oyunun kendi alt-forumu klip akışı:** r/HowToFish'in yıllık en üst gönderileri kısa kaos klipleri. Örnekler: "I had enough of this bird." (87 / 10, 24.08), "when you loose a 200k fish to green" (45), "how to Dynamite fish" (40). — [r/HowToFish](https://www.reddit.com/r/HowToFish/comments/1vx03ho/i_had_enough_of_this_bird/)

### Inferences
- Borsacı Paniği için en olası viral birim, **tek mekaniği 5–15 saniyede gösteren absürt klip**. Örnekler: su bidonunu sunucuya fırlatınca grafik çakılıyor; klavyeyi yumruklayınca "fake news" manşeti çıkıyor ve hisse düşüyor. Başlık "We made a game where you have to crash your company's stock before the shift ends" kalıbında olmalı.
- "Yellow zone" gerilimini (çok hızlı düşerse baskın) tek klipte göstermek, Hostile Architect'teki "kötü adam sensin" ters çevirmesine benziyor. Bu "rol tersine çevirme" başlıkları üst sıralarda.
- r/gamedev'e oyunu değil **rakamları ve dersleri** taşımak gerekiyor (jam'den Steam'e geçiş postmortem'i, wishlist eğrisi).

### Gaps
- r/Games ve r/pcgaming için yalnızca yıllık ilk 12 gönderi çekildi. Bu forumlarda pencere içinde indie bir oyunun zirveye çıktığı bir gönderi bulunamadı.
- r/PEAK, r/REPOgame ve r/LethalCompany alt-forumları bütçe nedeniyle taranmadı.
- Görsel gönderilerin içeriği (meme metinleri) okunamadı.

---

## 2) Viral indie gönderilerine bırakılan tekrar eden yorum kalıpları

### Takeaway
En çok oy alan yorumlar "wishlisted" ya da "take my money" değil. Örneklemdeki 219 üst yorumun sadece 3'ünde "wishlist" geçiyor, "take my money" hiç geçmiyor. Üstte kalan yorumlar dört tip:
1. **Klibe ekleme yapan şaka ve riffler** ("Ultrakill but fishing", "Deathstranding 3 lookin' good").
2. **Somut "juice" eleştirisi** ("vanish with no effect or animation").
3. **"X'i hatırlattı" karşılaştırması.**
4. **Fiyat ve değer üzerine konuşma.**

Geliştirici yorumlarda cevap verip öneriyi aldığını söyleyince yorumları yüzlerce oy alıyor.

### Cited Findings
**Riff ve şaka yorumlar zirvede:**
- Tekerlek prototipi:
  - [374] "Deathstranding 3 lookin' good" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1wvwfm1/comment/pdfkpcy/)
  - [94] "I'm going to need a 37-minute cut scene to fully introduce Tire-Rollman…" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1wvwfm1/comment/pdfrykh/)
  - [91] "Please do a cheese wheel" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1wvwfm1/comment/pdfvcad/)
- How to Fish: [152] "Ultrakill but fishing" — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/comment/p5uy20i/)
- Siyasi WarioWare oyunu: [549] "Okay but the rocket shouldn't successfully launch, it should explode in the middle and money falls out." — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8kqcyn/). Bu, oyuncuların hiciv sahnesine kendi "daha komik son" önerisini yazdığını gösteriyor.

**Tasarım önerisi ve geliştiricinin kabulü:**
- Hostile Architect:
  - [1.223] "please never make the heroes emote, the massive horde of blank😐 faces is so funny". — [yorum](https://www.reddit.com/r/IndieDev/comments/1wq043w/comment/pbzzuvx/)
  - OP'nin cevabı [481]: "We found that having them emote made them too sympathetic." — [yorum](https://www.reddit.com/r/IndieDev/comments/1wq043w/comment/pc0admf/)
- Alın-numarası oyunu:
  - [206] "Cool idea, but it's unsatisfying that they just vanish with no effect or animation." — [yorum](https://www.reddit.com/r/indiegames/comments/1wwluai/comment/pdlu4ou/)
  - OP [143]: "that was noted by many, will add some VFX" — [yorum](https://www.reddit.com/r/indiegames/comments/1wwluai/comment/pdlucnr/)
  - [53] "spontaneous combustion, lightning strike, piano or anvil drop" — [yorum](https://www.reddit.com/r/indiegames/comments/1wwluai/comment/pdlwd41/)
- Tekerlek: [339] "Put in some obstacle, power ups, collectibles, and you've got an endless runner on your hands." — [yorum](https://www.reddit.com/r/IndieGaming/comments/1wvwfm1/comment/pdfhrpu/)

**"X'i hatırlatıyor" ve "X meets Y" kalıbı:**
- Kopya-sınavı co-op oyunu:
  - [181] "it reminds me of narutos chunning exam" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1tcb4zc/comment/olmy13f/)
  - OP [264] ilhamın tam olarak bu olduğunu söylüyor. — [yorum](https://www.reddit.com/r/IndieGaming/comments/1tcb4zc/comment/olmw6ib/)
- Hostile Architect'e çevrimiçi mod önerisi: [77] → cevap [36]: "Something like that already exists, it's called Ultimate Chicken Horse". — [yorum](https://www.reddit.com/r/IndieDev/comments/1wq043w/comment/pc0v1x5/)

**"Wishlist" geçen tek yüksek oylu üst yorum** (kopya-sınavı oyunu, [30]): "You have a good foundation for what to do in the classroom. I feel that the challenge will be what you do outside of class. I'll wish list." Yani wishlist sözü, "içerik derinliği nerede?" şüphesiyle birlikte geliyor. — [yorum](https://www.reddit.com/r/IndieGaming/comments/1tcb4zc/comment/olnaotk/)

**Sanat stili övgüsü sık ve yüksek oylu:**
- Ofis sandalyesi curling: [400] "Wow, amazing visual style! Really nailed it along with the animations and characters to fit the vibe too" (16.04.2026). — [yorum](https://www.reddit.com/r/IndieGaming/comments/1sna08q/comment/ogk7h9b/)
- WarioWare hiciv oyunu: [220] "Damn you nailed the artstyle" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8kotl8/)

**"Bunu Steam'e koy, para veririm":**
- Ücretsiz itch.io hiciv oyunu: [216] "man, we need to get this on the steam charts this is amazing haha" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8kmkta/)
- [17] "Please release it there and I will gladly pay a few bucks" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8nqcev/)

**"Devam edeyim mi?" sorusuna tipik cevap:** [823] "Don't pretend you don't know the answer lol This is amazing, keep up the good work!" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1whacoy/comment/pa0r5xn/)

**Link paylaşma çekincesi:** Ofis sandalyesi curling'in geliştiricisi Steam linkini ayrı yorumda verdi ([133]): "I spent the last 5 minutes thinking of what to say alongside it without coming across as spammy and market-y." — [yorum](https://www.reddit.com/r/IndieGaming/comments/1sna08q/comment/ogk5isz/)

**Moderatör uyarıları viral gönderilerde tekrar ediyor:**
- r/IndieDev'de siyasi oyun için: "Everyone, please stop reporting this for absurd reasons." — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8rj4w1/)
- r/gamedev'de gelir postmortem'i için: "Please stop abusing the report button. This is not a drive-by promotional post…" — [yorum](https://www.reddit.com/r/gamedev/comments/1v9z4vi/comment/p0hji9b/)

**Kategori dışı zevk ama saygı:** Zor platform klibine [952]: "while I absolutely would never want to play it myself… I like watching people play Kaizo Mario style platformers". "İzlemesi eğlenceli" olmak, oynamak istememekten bağımsız bir değer. — [yorum](https://www.reddit.com/r/IndieGaming/comments/1v3gu1n/comment/oz31vhw/)

**Yapay zekâ hassasiyeti çok yüksek:**
- r/Games, "Demands for AI Filter on Steam Grow as Next Fest Is Flooded with AI Slop" (6.474 / 1.498, 20.10): [1.942] "Given how much the indie scene is being plagued by people cloning games 1-1 with AI some kind of action is needed…" — [yorum](https://www.reddit.com/r/Games/comments/1xaq26q/comment/phvjqix/)
- Yalnızca logoda AI kullandığını söyleyenlere [377] tepki — [yorum](https://www.reddit.com/r/Games/comments/1xaq26q/comment/phw1806/)
- "Making a cat for my game from scratch (no AI)" başlığı 4.922 puan aldı (23.04). "No AI" ibaresi başlıkta pazarlama unsuru olarak kullanılıyor. — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1sthkel/making_a_cat_for_my_game_from_scratch_no_ai/)

### Inferences
- Reddit'e klip atınca yorumlarda en çok **"ölüm/düşüş anı daha tatmin edici olsun"** türü juice talebi gelecek. Borsa grafiğinin çakılma anına ekran sarsıntısı, ses ve "kâğıt yağmuru" önceden eklenmeli.
- Geliştiricinin yorumlarda hızlı ve esprili cevap vermesi (OP yorumları 100–480 oy alıyor) gönderinin yükselmesinin parçası. Ekipten biri ilk 2–3 saat yorumlara bakmalı.
- PSX görünüm ve özgün sanat (AI'sız) olumlu sinyal. Kapak ve logo dahil AI izlenimi vermemek kritik.

### Gaps
- "Take my money", "tagging my friends" gibi kalıplar örneklemde hiç ya da neredeyse hiç çıkmadı. Bunun nedeni yalnızca en üst 10 yorumu çekmiş olmamız olabilir. Bu ifadeler alt sıralarda olabilir ama doğrulanamadı.
- Fiyat beklentisini doğrudan soran bir gönderi bulunamadı. Fiyat konuşması bölüm 3 ve 4'te dolaylı olarak var.

---

## 3) BOMBANANA! ve How to Fish: övgüler, şikâyetler, hype'ın süresi

### Takeaway
**BOMBANANA! bir Türk oyunu.** Lefto Studio geliştirdi, İstanbul merkezli TARK Games yayımladı. Reddit'te kendi topluluğu neredeyse yok: r/BOMBANANA'da yıllık en üst gönderi 1 puan. Konuşma büyük ölçüde **yayıncı toplulukları** üzerinden dönüyor (Hololive, Ludwig/Atrioc, RDC). Oyun "iletişim kopukluğunu izlemek"ten doğan komediyle yayılıyor.

**How to Fish**'te r/Steam'deki tepki "ucuz + arkadaşlarla kaotik + beklenmedik silah ve trickshot" üçlüsü. Geliştiricinin erken dönemde TikTok yorumlarından öneri alıp trickshot eklemesi Reddit'te başarının sebebi olarak anılıyor. Kalıcı ve yüksek oylu bir şikâyet zinciri Reddit'te bulunamadı. Basına göre BOMBANANA!'nın ana şikâyeti içerik kısalığı.

### Cited Findings
**BOMBANANA! (Reddit):**
- r/BOMBANANA çok küçük. En üst gönderiler 1'er puan: "This was a blast💣" (23.07) ve Portekizce "Alguem com mic ai?" ("mikrofonu olan var mı?", 13.07). İkincisi, 3 kişilik ve sesli iletişim gerektiren oyunda **takım ve mikrofon arama ihtiyacına** işaret ediyor. — [r/BOMBANANA](https://www.reddit.com/r/BOMBANANA/comments/1uv79t4/alguem_com_mic_ai/)
- r/RDCWorld, "What is the hardest thing you had to watch RDC do?" (424 / 162, 20.09). Gönderi metni: "this Bombanana video came up on my feed… watching them not be able TO READ THE INSTRUCTIONS or LELAND ACTING MUTE WHEN HE IS JUST BLIND was the limit to what I can take." İzleyici, yayıncıların iletişimi beceremeyişini hem acı hem komik buluyor. — [Reddit](https://www.reddit.com/r/RDCWorld/comments/1wl7yis/what_is_the_hardest_thing_you_had_to_watch_rdc_do/)
- r/LudwigAhgren, "Basically the entire Bombanana stream" hayran çizimi (246 / 9, 12.09):
  - [15] "Perfectly captures Atrioc's monkey - seems like he's both deaf and blind 🙈" — [yorum](https://www.reddit.com/r/LudwigAhgren/comments/1wdxwfp/comment/p9ae46u/)
  - [8] "Atrioc himself has requested a full color version" — [yorum](https://www.reddit.com/r/LudwigAhgren/comments/1wdxwfp/comment/p9cxu3d/)
- Hololive'da süren işbirliği yayınları:
  - "Fubuki, Flare and Ina will be playing Bombanana" (288 / 16, 16.09) — [Reddit](https://www.reddit.com/r/Hololive/comments/1whtd8s/fubuki_flare_and_ina_will_be_playing_bombanana/)
  - "Gen 2 Bombanana collab" (199 / 9, 13.10) — [Reddit](https://www.reddit.com/r/Hololive/comments/1x4tqq9/gen_2_bombanana_collab/)
  - "Kiara + IRISÉ Bombanana! Collab" (358 / 4, 14.10) — [Reddit](https://www.reddit.com/r/Hololive/comments/1x5ewfd/kiara_irisé_bombanana_collab/)
  - Çıkıştan (2 Eylül) altı hafta sonra hâlâ büyük yayıncı grupları oynuyor.
- Türkçe alt-forumlarda (r/Turkey, r/KGBTR, r/TurkOyunSektoru, r/GeymingTr) BOMBANANA araması **sonuç döndürmedi** (iki ayrı aktörle denendi). Bkz. Gaps.

**BOMBANANA! (Reddit dışı bağlam, yalnızca çerçeve için):**
- 3 oyuncu: kör, sağır ve dilsiz maymunlar bomba imha ediyor. Her oyuncuda bilginin bir parçası var. Solo mod yok. Herkesin kendi kopyası gerekiyor. Herkese açık lobi listesi ya da özel kod var. — [allthings.how](https://allthings.how/bombanana-multiplayer-how-to-set-up-a-three-player-co-op-lobby/)
- Çıkış 2 Eylül 2026. $7.99, çıkışta %38 indirim ($4.95). 1.300+ incelemede %96 olumlu. Övgü: "works surprisingly well even with strangers". Şikâyet: 30 bölüm 4–5 saatte bitiyor, daha fazla içerik isteniyor. — [Notebookcheck](https://www.notebookcheck.net/Blind-deaf-and-mute-New-Steam-hit-96-positive-has-three-monkeys-defusing-bombs.1391805.0.html)
- İlk iki haftada 1.000.000 oyuncu ve 300.000 yeni wishlist (Steam duyurusuna atıfla). — [Inven Global](https://www.invenglobal.com/articles/26215/bombanana-reaches-1-million-players-in-two-weeks)
- Haziran 2026 Steam Next Fest'in en çok oynanan demosu. Lefto Studio Türk, yayıncı TARK İstanbul'da 2025'te kuruldu. — [Mobidictum](https://mobidictum.com/turkish-made-bombanana-1-million-copies-10-days/), [Webtekno](https://www.webtekno.com/steam-next-fest-en-cok-oynanan-oyun-demosu-bombanana-h219150.html)

**How to Fish (Reddit, r/Steam gönderisi, 3.870 / 184, 25.08):**
- [1.292] "Fun coop game with a low price tag. A nice formula. Sometimes another similar game comes out, but for 15$... Cheaper games encourages more people to try them." — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/comment/p5unjvp/)
- [561] "is it really just a fishing game?" → [1.088] "Sort of. Except some fish are aggressive, one is wearing converse shoes, and one is not a fish but a bird. About half of them want to kill you. You also have guns." — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/comment/p5uo9ai/)
- [343] "If you trick shot the fish they're worth more. So your incentived to do 360 aerial no scopes…" — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/comment/p5urrf7/)
- Puanı alınamayan yorumlar (automation-lab çekimi):
  - "I thought the dev taking suggestions from TikTok comment was hilarious when it was in early development. Shoutout to the guy who asked for trickshots, that was a stroke of genius." — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/in_five_days_how_to_fish_has_reached_an_all_time/p5v2x5j/)
  - Cevap: "I'm not sure the game would have exploded like this if trickshots weren't added." — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/in_five_days_how_to_fish_has_reached_an_all_time/p5zfxbz/)
- Kopya ve klon kaygısı: [130] "ripoff coming to roblox in 3 ... 2 ... 1" — [yorum](https://www.reddit.com/r/Steam/comments/1vy7kfx/comment/p60vcvp/)
- r/HowToFish'in en üst içerikleri kaos klipleri (kuş saldırısı, 200k'lık balığı kaybetmek, dinamitle balık). Topluluk "şikâyet" yerine "an paylaşımı" yapıyor. — [r/HowToFish](https://www.reddit.com/r/HowToFish/comments/1vvqt8r/when_you_loose_a_200k_fish_to_green/)

**How to Fish (Reddit dışı bağlam):**
- Çıkış 20 Ağustos 2026. 1–4 oyunculu, fizik tabanlı. Eylül'de ilk içerik güncellemesi "Islet Update" geldi: PEAK ile paket, yeni silah, mini-boss, adalar. — [GamingOnLinux](https://www.gamingonlinux.com/2026/09/the-truly-hilarious-co-op-game-how-to-fish-gets-a-first-content-update/)
- Basın: Başlangıç fiyatı $7.99 ve çıkış indirimi. GamingOnLinux'un ana eleştirisi kontrolcü arayüzünün okunaksızlığı (arama özeti, tam metin açılmadı). — [GamingOnLinux](https://gamingonlinux.com/2026/08/how-to-fish-is-another-brilliantly-funny-online-co-op-game)

**Hype süresi sinyalleri:**
- How to Fish: 5 günde 370.000 eşzamanlı oyuncu zirvesi (r/Steam başlığı). İlk içerik güncellemesi yaklaşık 4 hafta sonra (GamingOnLinux). r/HowToFish'te Ekim'de de klip gönderileri sürüyor ("how to Dynamite fish" 07.10, "Asserting dominance" 13.10). — [r/HowToFish](https://www.reddit.com/r/HowToFish/comments/1x02w7d/how_to_dynamite_fish/)
- Meccha Chameleon: Çıkıştan üç hafta sonra Roblox klonlarının toplam günlük oyuncusu orijinali geçti. "[OC] Peak daily players: the Steam game Meccha Chameleon vs. its Roblox clones. Three weeks after launch, the clones combined pulled ahead of the original" (5.158 / 321, 05.07). — [r/dataisbeautiful](https://www.reddit.com/r/dataisbeautiful/comments/1uogveo/oc_peak_daily_players_the_steam_game_meccha/)

### Inferences
- BOMBANANA!, Borsacı Paniği'ne en yakın emsal: Türk ekip, düşük fiyat, **asimetrik bilgi + sesli iletişim + kaos**. Reddit'teki izi, oyunun yayılmasının Reddit gönderileriyle değil **yayıncıların başarısızlık anlarıyla** olduğunu gösteriyor. Borsacı Paniği'nde de "biri haberi yazıyor, öbürü kırmızı telefonu açıyor, üçüncüsü müfettişi oyalıyor" türü rol bölüşümü ve buna bağlı iletişim hataları yayın içeriği üretir.
- Basındaki "4–5 saatte bitiyor" şikâyeti, kısa kampanyalı parti oyunlarında yeniden oynanabilirliğin (rastgele olaylar, prosedürel ofis, skor tablosu) erken düşünülmesi gerektiğini gösteriyor.
- How to Fish'in "trickshot = daha fazla puan" kuralı, **beceri gösterisini puanla ödüllendirme** fikrinin klip üretimini doğrudan artırdığını düşündürüyor. Borsacı Paniği'ne uyarlaması: uzaktan fırlatılan bidonla sunucu vurmak, ya da müfettişin gözü önünde yapılan sabotaj daha çok "çöküş puanı" verebilir.
- Roblox klon riski gerçek. Meccha üç haftada klonlara oyuncu kaptırdı. Çıkıştan sonra hızlı içerik güncellemesi planlamak gerekiyor.

### Gaps
- BOMBANANA! ve How to Fish için Reddit'te "bug / hile / matchmaking / 3 arkadaş bulamama" şikâyetlerini içeren yüksek oylu başlık bulunamadı. Arama sonuçları yayıncı alt-forumlarına kaydı. Steam incelemeleri ve Steam tartışma forumları bu iş için daha uygun kaynak olurdu ama bu görevin kapsamı dışında kaldı.
- r/BOMBANANA'daki "mikrofon arayan" gönderisi tek ve zayıf bir sinyal. Eşleşme sorunlarının boyutu ölçülemedi.
- How to Fish'in fiyatı Reddit'te "$15" olarak anıldı ([1.292]'lik yorum benzer oyunlar için "15$" diyor). Basın ise $7.99 diyor. Yorum büyük olasılıkla rakip oyunların fiyatına atıf yapıyor, kesin değil.

---

## 4) "Friendslop" trendi: Yorgunluk mu, talep mi? Oyuncular hangi yenilikleri istiyor?

### Takeaway
"Friendslop" etiketi alaycı ama Reddit'teki yüksek oylu yorumların çoğu **talep tarafında**. Oyuncular "slop olabilir ama arkadaşlarla 5 dolara harika vakit" diyor. Yorgunluk, türün kendisinden değil **birebir klonlardan** (Lethal Company ve Meccha kopyaları) ve **benzersiz bir twist'i olmayan** oyunlardan kaynaklanıyor. Başarılı oyunlar için tekrar eden formül: basit, ucuz, arkadaşlarla, **benzersiz tek bir fikir**, akılda kalan isim.

### Cited Findings
**Talep tarafı (r/gaming, Meccha 10M gönderisi):**
- [2.816] "A genuinely great little game that took a simple gamemode, gave it a genuinely unique twist and sold it for a cheap price. I'd like to see more of these kinds of creative games." — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otx4r6d/)
- [341] "Its like Among Us in that the game is: - Simple. - Cheap. - Great with friends. - And most importantly: unique. Most indi game's fail the latter." — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otxk4i7/)
- [358] "Super battle golf is a similar story. Make a fun, simple game for friends to play with each other + make it affordable enough for everyone to grab it without hesitation = profit." — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/oty0k45/)
- [246] "It is 100% a "friend slop" game. Every one of which I've played has been a blast. My friend group gladly pays five bucks for a game we may only play a couple times. That's the cost of a single beer… "slop" may have the record for losing any tangible meaning as a word." — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otxrdru/)
- [81] "it definitely is "friend slop" but it isnt trash friend slop. It genuinely is just a fun time for a cheap price tag" — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otxp37f/)
- [61] "Friendslop games are a dime a dozen but several have had major breakout success due to small little unique concepts or gameplay loops…" — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otye9jz/)
- Gönderi metni: Meccha Chameleon 10 Haziran'da $4.79 indirimli fiyatla çıktı. İlk haftada 3 milyon satış. Fiyat $5.99'a çıktıktan sonraki 10 günde 7 milyon daha. — [r/gaming](https://www.reddit.com/r/gaming/comments/1ug5j0z/meccha_chameleon_has_sold_10_million_copies_in_16/)

**Starter pack tartışması (r/starterpacks, "Modern co-op game starter pack", 3.317 / 266, 22.08):**
- [1.246] "They have undoubtedly become very popular recently, but aren't most friendslop games like REPO and such pretty good?" — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p57joom/)
- [668] "Lethal Company is still great, I've been loving Big Walk atm too, there's also a free hyena one too… Delivery and Beyond" — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p57kauj/)
- [41] Bir alt türün formülünü tarif eden yorum: "a co-op game with random generated maps, a quota to reach, a high variety of monsters with different gimmicks, and complete progress wipe when you don't reach the quota or everyone dies. Lethal Company, Content Warning, REPO, Gamble With Friends, YAPYAP, Grain Rot…". Aynı yorum Among Us, Peak, Meccha ve Big Walk'u ayrı bir grup sayıyor. — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p588jxg/)
- [57] "this style of proximity chat co-op game was definitely at least popularized by LC, so much so that when REPO came out they were getting slack for it being a "lethal company ripoff"" — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p580u1j/)
- [19] "I'd say phasmophobia is the thing that started the modern friendslop era…" — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p5814p5/)

**Yorgunluk ve klon tepkisi:**
- "Someone made a clone of MECCHA CHAMELEON, and now it's listed in Popular Upcoming" (583 / 111, 07.07):
  - [435] "Just like the million clones of Lethal Company, it's a trend movement." — [yorum](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow23dsu/)
  - [87] "But the clones of leathful company atleast change shit up a little." — [yorum](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow2n6gh/)
  - [227] "Using the Chinese name is pretty scummy… if we agree that game mechanics should not be copyrightable, then we should agree that there's nothing inherently wrong with this, other than the name." — [yorum](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow25v10/)
  - [75] "Did they take a mechanic and make their own game or did they copy the game ? The first one is ok, the second isn't" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow2dkvk/)
- Meccha gönderisinde [278]: "I initially thought it was another one of those friend slop game, but to the devs credit it does look pretty fun." Etiket önyargı yaratıyor ama oyun bunu aşabiliyor. — [yorum](https://www.reddit.com/r/gaming/comments/1ug5j0z/comment/otxhxup/)

**Etiketin kendisi meme oldu:**
- "Coaxed into "friendslop"" (4.276 / 135, 08.05):
  - [1.914] "Coaxed into indie studio that has consistently used shockingly intelligent marketing strategies and produces a constant stream of viral games" — [yorum](https://www.reddit.com/r/coaxedintoasnafu/comments/1t7ofcf/comment/okqgmm7/)
  - Fiyat şakaları: [802] "8 bucks? That's 5 bucks!" — [yorum](https://www.reddit.com/r/coaxedintoasnafu/comments/1t7ofcf/comment/okqk0rx/)
  - [224] "nonononono, $8 is 10 bucks, but $7.99 is 5 bucks" — [yorum](https://www.reddit.com/r/coaxedintoasnafu/comments/1t7ofcf/comment/okqoyhu/)
- "friendslop (affectionate)" (1.828 / 82, 19.08, r/whennews). — [Reddit](https://www.reddit.com/r/whennews/comments/1vss41e/friendslop_affectionate/)
- r/Gamingcirclejerk, "Friendslop getting worse 💀" (3.785 / 98, 15.07). Görsel okunamadı. En üst yorum [2.085]: "Under fire? You mean they baited people into advertising for them for free". Tartışma yaratan içeriğin bedava reklam olarak görüldüğünü gösteriyor. — [yorum](https://www.reddit.com/r/Gamingcirclejerk/comments/1uxgbcx/comment/oxr1kfw/)

**Oyuncuların istediği yenilikler (dolaylı):**
- Üst yorumlardaki ortak vurgu "unique twist". Somut örnek tarifleri:
  - Meccha: "prop hunt with painting" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1upp4ld/comment/ow7vorl/)
  - How to Fish: "fishing… you also have guns" + trickshot
  - BOMBANANA!: rol başına duyu kısıtı
- r/CoOpGaming'de "gizli kalmış co-op" başlığı (102 / 304, 02.05). Gönderide "Steam alone has over 14,000 games tagged as co-op". Yorumda We Were Here serisi övülüyor [19]: "different style of coop in each game and they are incredibly cheap for the content they have". — [yorum](https://www.reddit.com/r/CoOpGaming/comments/1t1oaf4/comment/oji2hg2/). OP'nin eklemesi: "the communication/puzzle design actually requires both people to pay attention instead of one person just carrying". — [yorum](https://www.reddit.com/r/CoOpGaming/comments/1t1oaf4/comment/ojizsnw/)

### Inferences
- "Friendslop" etiketi bir risk değil, **keşif kanalı**. Oyuncular bu kategoride aktif olarak yeni oyun arıyor. Asıl risk "Lethal Company klonu" görünmek (kota + prosedürel harita + yaratık). Borsacı Paniği'nin "ters kota" fikri, yani şirketi batırmak ama çok hızlı batırmamak, bilinen formülü tersine çeviren bir twist. Pazarlamada bu öne çıkarılmalı.
- Fiyat beklentisi net: "5 bucks" / "$7.99 is 5 bucks" şakaları, $5–8 bandının "düşünmeden alınır" eşiği olduğunu gösteriyor.
- "Herkesin dikkatini gerektiren" iletişim tasarımı (We Were Here, BOMBANANA!) "bir kişi taşıyor, öbürü kapı açıyor" sorununa karşı övülüyor. Online Borsacı Paniği'nde her oyuncunun vazgeçilmez bir bilgisi ya da yetkisi olmalı.

### Gaps
- PEAK, R.E.P.O. ve Lethal Company alt-forumlarındaki "oyun neden öldü / neden bıraktık" başlıkları taranamadı.
- "Friendslop getting worse" görselinin hangi oyun ya da olay olduğu belirlenemedi.

---

## 5) Ofis / simülasyon / borsa / hiciv / PSX-retro oyunlarına tepkiler

### Takeaway
Borsa veya finans temalı bir indie oyun gönderisi Mayıs–Ekim aralığında Reddit'te öne çıkmadı. "stock market game" araması alakasız sonuçlar döndürdü. En yakın emsaller şunlar:
- **Ofis temalı fizik şakası** ("office chair curling", 7.153 puan, Nisan): Sanat stili çok övüldü.
- **Güncel siyasete hiciv WarioWare** (9.091 puan, Eylül): Çok sevildi, "Steam'e koy, para veririm" yorumları aldı, ama raporlama ve tartışma da çekti.

Hiciv ve kurumsal çöküş teması çekici. Gerçek kişileri hedef almak ise moderasyon ve kutuplaşma maliyeti getiriyor.

### Cited Findings
- "my office chair curling game is out now". 7.157 / 253, 16.04.2026 (pencereden biraz önce), video:
  - [400] sanat ve animasyon övgüsü — [yorum](https://www.reddit.com/r/IndieGaming/comments/1sna08q/comment/ogk7h9b/)
  - OP [89]: "It was originally a playdate game" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1sna08q/comment/ogk98pr/)
  - Gönderi — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1sna08q/my_office_chair_curling_game_is_out_now/)
- "I made a Wario Ware-like game about the current political climate" (JD Vance temalı, 1 haftada yapılmış, itch.io'da ücretsiz). 9.093 / 276, 08.09. Yorumlar:
  - [549] "rocket… should explode in the middle and money falls out" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8kqcyn/)
  - [85] "Money falls burning to the ground symbolizes it even better" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8m26k6/)
  - Moderatör: "Everyone, please stop reporting this for absurd reasons… we don't have any politics rules" — [yorum](https://www.reddit.com/r/IndieDev/comments/1wasaax/comment/p8rj4w1/)
- Kopya-sınavı co-op oyunu (kurallara karşı kurnazlık teması), 5.986 / 152, 13.05:
  - [551] "This looks like it has a lot of goofs and gafs potential, nice work!" — [yorum](https://www.reddit.com/r/IndieGaming/comments/1tcb4zc/comment/olmulnc/)
- "Sir, We Have an Orc Problem" adı üzerine r/gamedev'de [41]: "It has a catchy title and a solid fantasy that is immediately apparent." — [yorum](https://www.reddit.com/r/gamedev/comments/1v9z4vi/comment/p0k6dgc/)
- RV There Yet? üzerine [862]: "Well they nailed the catchy title part, and that's half the battle with these". İsim tek başına bir pazarlama değişkeni olarak görülüyor. — [yorum](https://www.reddit.com/r/gaming/comments/1uej5y7/comment/otkeu9l/)
- Retro estetik başarı örneği: "We turned the look of old LCD handheld games into a modern action game — this is Future Knight" (5.415 / 314, 17.09). — [r/IndieGaming](https://www.reddit.com/r/IndieGaming/comments/1wiuocg/we_turned_the_look_of_old_lcd_handheld_games_into/)
- "stock market game" araması (puanlı, Mayıs sonrası) yalnızca alakasız gönderiler döndürdü. Örneğin GTA ön sipariş esprisi, r/gaming, 30.139 puan. Finans temalı indie bir oyuna ait viral gönderi bulunamadı. — [r/gaming](https://www.reddit.com/r/gaming/comments/1ufzzut/knew_i_shouldve_preordered_gta_earlier/)

### Inferences
- "Borsayı çökert" teması Reddit'te boş bir niş gibi duruyor. Rakip yok, ama emsal de yok. Tema "yatırım simülasyonu" diye değil, **"ofis kaosu + hiciv"** diye sunulmalı. Ofis sandalyesi curling ve WarioWare hicvi bu tonu taşıyor.
- WarioWare yorumu ("money falls out") oyuncuların **para yağmuru / çöküş görselliği**ne güldüğünü gösteriyor. Hisse sıfıra indiğinde görsel bir final şovu yapılmalı.
- 1999 dot-com hicvi gerçek bir kişiyi hedeflemediği için WarioWare oyunundaki raporlama ve kutuplaşma riskini taşımaz. Kaçan CEO kurgusal kalmalı.

### Gaps
- PSX tarzı ofis/korku dışı komedi oyunlarına özel bir Reddit tepkisi örneği çekilmedi. "PSX" araması bütçe nedeniyle yapılmadı.
- Borsa temalı oyunlara (örn. kripto/borsa simülatörleri) gelen tepki için veri yok.

---

## 6) r/gamedev: Co-op oyunlar neden viral oldu? Küçük ekipler için solo mu, online mı?

### Takeaway
2026 başarı hikâyelerinde ortak unsurlar şunlar: **kısa geliştirme (2–4 ay) + erken sosyal medya klipleri + açık playtest/demo + yayıncıların alması + düşük fiyat + akılda kalan isim**. r/gamedev'de "kısa döngülü oyun daha verimli" görüşü yükseliyor. Karşı görüş: "Başarı kısalıktan değil, fikrin anında anlaşılır çekiciliğinden geldi; fikri doğrulayın."

### Cited Findings
- "We made $361,657 gross revenue in the first 24 hours after releasing our 4 month game" (2.326 / 417, 29.07). 2 kişilik ekip. Gönderide anlatılan süreç:
  - Önceki oyun 3 kişi ve 1,5 yılda yaklaşık $70.000 brüt getirmiş, kişi başı yılda yaklaşık $7k.
  - Erken ve çirkin prototipin TikTok/Shorts klipleri 100k+ izlendi.
  - 9 Nisan'da konsept art ile Steam sayfası açıldı, ilk gün 900 wishlist geldi.
  - 30 Nisan'da açık playtest, ilk gün 200 eşzamanlı oyuncu. Büyük YouTuber'lar alınca günde yaklaşık 1.000 wishlist.
  - 2 Mayıs'ta demo, ikinci gün 1.000 eşzamanlı oyuncu, o gün 5.000+ wishlist.
  - Haziran Next Fest'te 36.000 oyuncu, yaklaşık 18.000 wishlist.
  - Çıkışta 7.684 eşzamanlı oyuncu zirvesi, %88 olumlu.
  - Pazarlamaya harcanan tek para $200 (bir showcase) ve "not worth it".
  - Kaynak: [r/gamedev](https://www.reddit.com/r/gamedev/comments/1v9z4vi/we_made_361657_gross_revenue_in_the_first_24/)
- Aynı başlıkta tartışma:
  - [299] "Releasing small cycle game seems much more efficient for indie devs on today's market." — [yorum](https://www.reddit.com/r/gamedev/comments/1v9z4vi/comment/p0hhq2c/)
  - OP [134]: "Just because a game has a small dev time, doesn't mean it has to be shorter or low quality. What I mostly see with longer dev times is scope creep…" — [yorum](https://www.reddit.com/r/gamedev/comments/1v9z4vi/comment/p0hilf2/)
  - [41]: "The lesson should be "validate your ideas."" — [yorum](https://www.reddit.com/r/gamedev/comments/1v9z4vi/comment/p0k6dgc/)
- RV There Yet? (r/gaming, 2.089 / 99, 24.06, GamesIndustry.biz alıntısı). Oyun bir **game jam projesinden** tam sürüme çevrilmiş. CEO "might sell 20,000 or so units in a year" diye düşünmüş. Oyun 8 günde 2 milyon sattı. Hata bildirim sistemi yükü kaldıramadı. — [r/gaming](https://www.reddit.com/r/gaming/comments/1uej5y7/you_just_look_at_the_number_and_go_what_happened/)
- Meccha Chameleon (r/IndieDev, 5.568 / 428, 16.06). Gönderi: "costs less than $5… Sometimes all it takes is a funny idea, a low price, and a game that's fun to watch on streams." En üst yorum [1.252], devlog'ların günlük milyon kutlamalarıyla dalga geçiyor. — [r/IndieDev](https://www.reddit.com/r/IndieDev/comments/1u7clya/meccha_chameleon_earned_almost_10_million_dollars/), [yorum](https://www.reddit.com/r/IndieDev/comments/1u7clya/comment/orz5nmi/)
  - Ekip büyüklüğü çelişkili. r/IndieDev ve r/pcmasterrace başlıkları "single developer / solo dev in only 2 months" diyor. r/gaming'deki hesap gönderisi ise "for 2 develope[rs]" diyor. — [r/pcmasterrace](https://www.reddit.com/r/pcmasterrace/comments/1ug5zb8/indie_friendslop_game_mecha_chameleon_that_was/), [r/gaming](https://www.reddit.com/r/gaming/comments/1ug5j0z/meccha_chameleon_has_sold_10_million_copies_in_16/)
- Karşılaştırma: [45] "It's been the same with other smash hit indie titles recently… Windrose" → [33] "windrose is quite complex and probably took a lot of work…" — [yorum](https://www.reddit.com/r/IndieDev/comments/1u7clya/comment/os2l3mb/)
- Ekonomi gerçekliği: "How $560,000 in Steam gross revenue turns into just $73,000" (3.409 / 854, 07.10). Northend Games, iki oyun, 5 yıl.
  - Gönderi Çin, Kore ve Japonya yayıncı payını yaklaşık $115.000 olarak veriyor.
  - [985]'lik yorum yayıncı payını sorguluyor — [yorum](https://www.reddit.com/r/gamedev/comments/1wzv6kr/comment/pef1rq4/)
  - OP [325]: "chinese player refund alot" — [yorum](https://www.reddit.com/r/gamedev/comments/1wzv6kr/comment/pef5cvx/)
- Yayıncılar ve yayın içeriği: How to Fish'in TikTok yorumlarından fikir alması (bölüm 3) ve BOMBANANA!'nın yayıncı toplulukları üzerinden yayılması (bölüm 3) aynı örüntüyü gösteriyor. Meccha başlığında "a game that's fun to watch on streams" vurgusu da var.
- Proximity chat (yakınlık tabanlı sesli sohbet): Starter pack tartışmasında bu stilin Lethal Company ile popülerleştiği söyleniyor [57]. — [yorum](https://www.reddit.com/r/starterpacks/comments/1vvb2mv/comment/p580u1j/)

### Inferences
- Borsacı Paniği'nin jam'den gelmesi bir avantaj. RV There Yet? de jam projesiydi. "Jam'den Steam'e" hikâyesi hem r/gamedev'de hem basında anlatılabilir.
- Önerilen sıra (Orc Problem şablonu): erken çirkin prototip klipleri (TikTok/Shorts/Reddit) → erken Steam sayfası → açık playtest → Next Fest demosu. Online co-op için açık playtest, netcode hatalarını çıkıştan önce yakalamanın da yolu.
- Solo ya da online kararına Reddit'te doğrudan tartışma bulunamadı. Ama tüm 2026 hitlerinin (Meccha, How to Fish, BOMBANANA!, RV There Yet?, Super Battle Golf) online co-op ve parti oyunu olması, küçük ekiplerde online'ın getirisinin yüksek olduğunu düşündürüyor. RV There Yet?'in hata bildiriminin çökmesi, altyapının yük altında kırılabileceğini hatırlatıyor.
- BOMBANANA!'nın tam 3 oyuncu zorunluluğu basında "yabancılarla da iyi çalışıyor" diye övülse de r/BOMBANANA'da "mikrofonu olan var mı?" araması görülüyor. Borsacı Paniği'nde **1–4 esnek oyuncu** (How to Fish gibi) ve gerekirse tek başına oynanabilir mod, eşleşme riskini azaltır.

### Gaps
- r/gamedev'de 2026'ya ait "co-op mu tek oyunculu mu?" kararını tartışan yüksek oylu bir başlık bu örneklemde çıkmadı.
- Netcode ve sunucu maliyeti tartışmaları taranmadı.

---

## 7) Türkçe alt-forumlar: Türk yapımı indie oyunlara tepki

### Takeaway
Türk yapımı BOMBANANA! dünya çapında başarılı olmasına rağmen Reddit'in Türkçe alt-forumlarında BOMBANANA araması **sonuç vermedi**. Türk oyun alt-forumlarında görülen eğilimler şunlar:
- "Türk yapımı" etiketine karşı **milliyetçi iyi niyet** var. Zayıf bir oyuna "türk yapımı olduğu için 10/10" verilebiliyor.
- Türk geliştiricilerin gönderileri r/TurkOyunSektoru'nda ilgi görüyor.
- Topluluk Steam incelemelerini **toplu kampanya aracı** olarak kullanabiliyor (HOI4 ve Atatürk olayı).
- Türkiye'deki olası oyun yasası düzenlemesi gündemde.

### Cited Findings
- r/GeymingTr, "ERZURUM'U BİTİRDİM" (222 / 89, 27.05). Metin: "yürüme kısmını saymazsak yarım saatte bitebilecek bir oyun, normalde 2 puan verirdim ama türk yapımı bir oyun olduğu için 10/10 veriyorum<3". Aynı gönderide haritayı tekrar tekrar yürütmeye dair şikâyet var. — [Reddit](https://www.reddit.com/r/GeymingTr/comments/1tp4py5/erzurumu_bitirdim/)
- r/TurkOyunSektoru, Godless Dawn adlı "ilk türk yapımı souls like" oyununun solo geliştiricisinin video gönderisi (323 / 148, 04.08). Gönderide Türkiye'ye özel fiyatlandırma ve wishlist çağrısı var. — [Reddit](https://www.reddit.com/r/TurkOyunSektoru/comments/1vfiais/merhaba_ben_ilk_türk_yapımı_souls_like_oyunu_olan/)
- r/TurkOyunSektoru, "Türk oyun yapımcıları" (görsel, 625 / 161, 03.08). İçerik okunamadı. — [Reddit](https://www.reddit.com/r/TurkOyunSektoru/comments/1verpct/türk_oyun_yapımcıları/)
- Toplu inceleme kampanyası:
  - r/Turkey, "Hearts Of Iron IV resmi Discord sunucusunda Atatürk'ün resmini kullananlar yasaklanıyor" (1.405 / 205, 23.09) — [Reddit](https://www.reddit.com/r/Turkey/comments/1wo3qj0/hearts_of_iron_iv_resmi_discord_sunucusunda/)
  - r/GeymingTr: "steam Hearts Of İron 4'e gelen olumsuz Türk yorumlarını kaldırmış… yorumlarda oyun yerine Atatürkten bahsedilmesi steam algoritması bunu fark ediyor ve spam olarak algılayıp siliyor" (201 / 48, 25.09) — [Reddit](https://www.reddit.com/r/GeymingTr/comments/1wppge8/hearts_of_iron_4_yorumlarını_steam_silerek/)
  - r/vlandiya'da kampanyaya katılanlara teşekkür: "Ellerinize sağlık gençler…" (1.096 / 66, 24.09) — [Reddit](https://www.reddit.com/r/vlandiya/comments/1woxxc9/ellerinize_sağlık_gençler_34_yaşında_bir_adamın/)
- Yasal ortam: r/GeymingTr, "Hükümet oyun yasasına güncelleme getirmeye hazırlanıyor… Yasak gelebilir" (369 / 190, 03.07). Alıntılanan madde: "Oyun platformları, e-devlet ile oyuncuların yaşlarını kontrol etsin…". TOGED'den alıntı: "Niyet yasak olmasa da sonuç yasaklar olabilir." Bu bir Reddit gönderisi. Yasa taslağının içeriği burada doğrulanmadı. — [Reddit](https://www.reddit.com/r/GeymingTr/comments/1umh3dv/hükümet_oyun_yasasına_güncelleme_getirmeye/)
- BOMBANANA!'nın Türk başarısı Türk teknoloji basınında haber oldu: "Küresel çapta Türk başarısı: BOMBANANA! üç günde 500 bin satışa ulaştı" (Reddit dışı). — [CHIP Online](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html)

### Inferences
- Türk oyuncu kitlesi "yerli oyun" etiketine destek veriyor. Borsacı Paniği, Türk alt-forumlarında (r/TurkOyunSektoru, r/GeymingTr) **"BOMBANANA!'dan sonra bir Türk co-op parti oyunu daha"** diye konumlanabilir. Ama İngilizce Reddit'te bu etiket bir avantaj sağlamaz.
- "Türk yapımı olduğu için 10/10" iyi niyeti kısa ömürlü bir destek. Aynı gönderideki "haritayı defalarca yürüttü" şikâyeti, temel tasarım sorunlarının yine de yazıldığını gösteriyor.
- Türk topluluğunun toplu inceleme gücü iki yönlü. Lansmanda Türkçe yerelleştirme ve Türkiye fiyatı olumlu bir dalga başlatabilir. Kültürel bir hassasiyete dokunmak ise ters dalga riski taşır.

### Gaps
- Türkçe alt-forumlarda BOMBANANA! tartışması bulunamadı. Hem `automation-lab` alt-forum içi arama URL'leri hem `clearpath` "Bombanana Türk" / "Bombanana yerli oyun" sorguları boş döndü. Bu, tartışma olmadığı anlamına gelmeyebilir. Reddit arama altyapısının Türkçe ve alt-forum kısıtlı sorgularda zayıf kalması da mümkün. r/KGBTR ve r/TurkeyJerky'de ayrıca başlık bulunamadı.
- Ekşi Sözlük, Technopat, DonanımHaber gibi Türk forumları kapsam dışında kaldı. Türk oyuncu tepkisi için bu kaynaklar muhtemelen daha zengin.

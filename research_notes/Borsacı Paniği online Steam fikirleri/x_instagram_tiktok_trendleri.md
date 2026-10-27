# X, Instagram ve TikTok'ta viral indie oyun paylaşımları (Haz–Eki 2026): co-op / parti / komedi oyunlarında kanca, format ve tepkiler

> **Kısaltmalar:** L = beğeni, RT = repost, R = yanıt, Q = alıntı, V = görüntülenme, B = yer imi; P = oynatma (IG/TikTok), S = paylaşım, C = yorum, K = kaydetme (TikTok "collect"); sn = saniye.
> **Anlık görüntü:** Tüm sayılar **2026-10-26** tarihlidir (Apify çekimi). "vidIQ" ile işaretli sayılar, vidIQ outlier aramasından aynı gün alınmış yalnızca görüntülenme değerleridir. Sayılar zamanla değişir.
> **Yöntem:** X: `kaitoeasyapi/twitter-x-data-tweet-scraper-pay-per-result-cheapest` (Top araması, `min_faves` ve `since` filtreleri, `conversation_id` / `quoted_tweet_id` ile yanıt ve alıntılar). TikTok: `clockworks/free-tiktok-scraper` (video URL + yorum), `clockworks/tiktok-hashtag-scraper`, `clockworks/tiktok-comments-scraper`. Instagram: `apify/instagram-reel-scraper` (reel URL), `apify/instagram-comment-scraper`, `apify/instagram-hashtag-scraper`. Keşif için ayrıca vidIQ outlier araması (6 sorgu) ve vidIQ IG profil reels aracı (2 profil) kullanıldı; bunlar Apify kredisi harcamaz.
> **Apify harcaması (bu araştırma):** X **$0,288** (1.151 tweet), TikTok **$0,627** (73 video + 326 yorum), Instagram **$0,344** (57 reel + 75 yorum). **Toplam ≈ $1,26** (bütçe $2,00). Paylaşılan hesabın ay içi toplam kullanımı son kontrolde $1,89'du (diğer araştırmacılar dahil). Ham JSON: `C:/Users/baymf/AppData/Local/Temp/claude/C--Users-baymf/4da39144-0bc3-4041-8ea2-c278c64823ee/scratchpad/apify-social/`.
> Önceki araştırmayla (24 Eki, `Borsacı Paniği seviye ve süreklilik/sosyal_medya_trendleri.md`) çakışmamak için ofis/PSX/finans mizahı ve fon krizi orada kalan kadarıyla tekrarlanmadı. Bu not **online co-op / parti / komedi** tarafına odaklanıyor.

---

## 1. Kanıta dayalı sıralı viral gönderi listesi (Haz–Eki 2026, co-op / parti / komedi odaklı)

### Takeaway
2026'nın en büyük co-op dalgası **"friendslop"** (ucuz, fiziğe dayalı, arkadaşla oynanan kaos oyunları): *Dear Passengers* duyurusu X'te **47,2M görüntülenmeye** ulaştı. *How to Fish* ve *BOMBANANA!* ise milyonluk TikTok ve Reels'ler üretti. En çok izlenen içerikler üç türden geliyor: **(a) küratör hesapların tek cümlelik "bu oyunda sen ve arkadaşların…" tanıtımı**, **(b) yayıncıların bölünmüş ekran (üstte yüz, altta oyun) başarısızlık klipleri**, **(c) geliştiricinin kendi kısa "şunu ekledim" klipleri**.

### Cited Findings
Görüntülenme/oynatmaya göre sıralı (platformlar karışık; yalnızca indie/co-op/komedi ile ilgili olanlar):

| # | Tarih | Platform / hesap | Oyun | Metrikler (26.10.2026) | Süre | Bağlantı |
|---|---|---|---|---|---|---|
| 1 | 14 Tem | X @nexindie (41K takipçi) | Dear Passengers (duyuru) | **47.183.940 V**, 126.040 L, 6.712 RT, 1.813 R, 3.255 Q, 39.189 B | 109 sn | [X](https://x.com/nexindie/status/2076850974845509791) |
| 2 | 24 Eyl | IG @cr5gaming (102K) | adı yazılmamış co-op oyun ("Biggest Giants") | **20.583.177 P**, 679.426 L, 2.283 C | 73 sn | [IG](https://www.instagram.com/p/DdqAOrrJKIb/) |
| 3 | 3 Eyl | X @80Level | iki kedili co-op macera | **17.343.441 V**, 48.971 L, 27.497 B | 40 sn | [X](https://x.com/80Level/status/2095588211330273630) |
| 4 | 14 Tem | X @IndieGameJoe | Dear Passengers | **12.486.791 V**, 49.311 L, 1.016 R, 846 Q, 13.267 B | 91 sn | [X](https://x.com/IndieGameJoe/status/2076971764257575262) |
| 5 | 9 Eki | IG @rwaf_rblx | Roblox kopyası "rally with a friend" (Left! Left! LEFT! benzeri) | **12.242.553 P**, 942.258 L, 1.584 C | 15 sn | [IG](https://www.instagram.com/p/DeQRFaWREw-/) |
| 6 | 14 Tem | X @Onepeg (alıntı tweet) | Dear Passengers | **10.403.003 V**, 85.939 L ("Have to get the boys to play this oh my gosh") | – | [X](https://x.com/Onepeg/status/2076898262523466082) |
| 7 | 28 Tem | X @gwrldgames | Dear Passengers ("Friendslop Game") | **9.427.015 V**, 4.545 L, 625 Q | 37 sn | [X](https://x.com/gwrldgames/status/2082208782852268290) |
| 8 | 17 May* | TikTok @kickzgaming1 | MECCHA CHAMELEON | **7,5M P**, 530,6K L, 188,7K S, 2.872 C, 139.979 K | 21 sn | [TikTok](https://www.tiktok.com/@kickzgaming1/video/7640818150916771104) |
| 9 | 16 May* | X @IndieGameJoe | MECCHA CHAMELEON | **6.969.131 V**, 53.424 L, 11.827 B | 20 sn | [X](https://x.com/IndieGameJoe/status/2055770564485161220) |
| 10 | 27 Eyl | IG @openlobbygames | "50 free co-op games…" listesi | **6.462.655 P**, 307.875 L, 1.279 C | 56 sn | [IG](https://www.instagram.com/p/DdyF4-cxhW0/) |
| 11 | 28 Ağu | IG @nepfilheimm | Dumpster Gang | **6.080.098 P**, 406.488 L, 2.007 C | 32 sn | [IG](https://www.instagram.com/p/DclooYdCCez/) |
| 12 | 17 Ağu | TikTok @friendslopgaming (76,8K) | How to Fish | **5,5M P**, 312,4K L, **164,7K S**, 4.098 C, 78.265 K (reklam işaretli) | 24 sn | [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829) |
| 13 | 7 Eki | TikTok @leftleftleftgame (resmî, 18K) | Left! Left! LEFT! | **5,0M P**, 452,3K L, 86,9K S, 807 C, 45.112 K | 17 sn | [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438) |
| 14 | 17 Ağu | IG @friendslopgaming | How to Fish | **4.128.656 P**, 137.367 L, 599 C | 25 sn | [IG](https://www.instagram.com/p/DcJw1FCPL3r/) |
| 15 | 12 Ağu | IG @gettoit_official | Low-Budget Repairs (ücretli iş birliği) | **4.018.151 P**, 156.457 L, 388 C | 32 sn | [IG](https://www.instagram.com/p/Db8b1rURc9R/) |
| 16 | 6 Eyl | TikTok @raechef (1,9M) | BOMBANANA! | **3,9M P**, 468,2K L, 91,2K S, 1.791 C, 61.906 K | 61 sn | [TikTok](https://www.tiktok.com/@raechef/video/7682385129913765142) |
| 17 | 20 Ağu | IG @dazedgames (resmî) | How to Fish (çıkış) | **3.602.275 P**, 175.647 L, 1.719 C | 16 sn | [IG](https://www.instagram.com/p/DcQ8eXNNNyj/) |
| 18 | 19 May* | X @IndieGameJoe | How to Fish | **3.186.646 V**, 16.422 L, 4.865 B | 36 sn | [X](https://x.com/IndieGameJoe/status/2056845353979171098) |
| 19 | 2 Eyl | X @denfaminicogame | BOMBANANA! (çıkış haberi) | **3.012.487 V**, 13.949 L | 33 sn | [X](https://x.com/denfaminicogame/status/2095045061541298275) |
| 20 | 4 Haz | X @denfaminicogame | BOMBANANA! (ilk Japon haberi) | **2.583.136 V**, 28.131 L | 34 sn | [X](https://x.com/denfaminicogame/status/2062473336203174108) |
| 21 | 14 Tem | TikTok @rapidreacts (1,3M) | Dear Passengers | **2,3M P**, 134,2K L, 70,3K S | 64 sn | [TikTok](https://www.tiktok.com/@rapidreacts/video/7662490949099998494) |
| 22 | 17 Eyl | IG @nird_stuff (6K) | BOMBANANA! | **2.232.166 P**, 300.477 L, 498 C | 60 sn | [IG](https://www.instagram.com/p/DdZdDqeBGEx/) |
| 23 | 24 Ağu | TikTok @tempofennec | How to Fish | **2,2M P**, 188,2K L, 51,3K S, 948 C | 61 sn | [TikTok](https://www.tiktok.com/@tempofennec/video/7677426201652120862) |
| 24 | 20 Ağu | TikTok @hellmei0 (3,2K) | Rerouted (#ad) | **2,2M P**, 181,7K L, **100,5K S**, 1.231 C | 25 sn | [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358) |
| 25 | 6 Eyl | TikTok @monsterdavidhd | BOMBANANA! | **2,0M P**, 222,8K L, 27,9K S, 349 C | 86 sn | [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501) |
| 26 | 2 Eyl | TikTok @jetpacklouie | BOMBANANA! | **1,6M P**, 126K L, 9.537 S | 24 sn | [TikTok](https://www.tiktok.com/@jetpacklouie/video/7681068497740270861) |
| 27 | 7 Eki | X @IndieGameJoe | Left! Left! LEFT! | **1.492.268 V**, 30.560 L, 7.534 B | 30 sn | [X](https://x.com/IndieGameJoe/status/2107862929051984015) |
| 28 | 7 Eyl | IG @perplexwuth | BOMBANANA! | **1.437.507 P**, 67.627 L | 35 sn | [IG](https://www.instagram.com/p/Dc-PWl8t8d0/) |
| 29 | 21 Ağu | TikTok @missedchris (**507 takipçi**) | How to Fish | **1,3M P**, 114,8K L, 31,1K S, 721 C | 30 sn | [TikTok](https://www.tiktok.com/@missedchris/video/7676545516712316174) |
| 30 | 9 Eki | IG @handlewithcaregame (resmî, ~1,2K) | Handle With Care | **1.225.802 P**, 28.335 L, 123 C | 22 sn | [IG](https://www.instagram.com/p/DeRVHHYImmM/) |
| 31 | 7 Eyl | IG @petitjusgames | Dear Passengers | **1.069.573 P**, 50.216 L, 612 C | 28 sn | [IG](https://www.instagram.com/p/DdARKUHEa-q/) |
| 32 | 8 Eki | IG @va.reaa (Türkçe) | BOMBANANA! ("kırmızıya bas") | **879.879 P**, 33.546 L, 135 C | 21 sn | [IG](https://www.instagram.com/p/DeO3ml4IPjV/) |
| 33 | 25 Eyl | TikTok @thetweek_ (8,2K) | **Broke Street** (Wall Street brokerleri co-op) | **719,8K P**, 63,2K L, 32,9K S, 357 C, 16.964 K | 38 sn | [TikTok](https://www.tiktok.com/@thetweek_/video/7689596530667293975) |
| 34 | 2 Haz | X @IndieGameJoe | BOMBANANA! (ilk büyük paylaşım) | **674.063 V**, 12.154 L, 3.300 B | 38 sn | [X](https://x.com/IndieGameJoe/status/2061908799301038159) |

\* Mayıs tarihli üç gönderi pencerenin hemen öncesinde kalıyor. Oyunların Haziran–Ekim viral döngüsünü başlattıkları için listede tutuldu.

- Dexerto'ya göre Dear Passengers fragmanı "amassed 40 million views and 500,000 Steam wishlists in less than a day". Aynı haber, fragmandaki Jeffrey Epstein göndermesi yüzünden oyunun eleştirildiğini de aktarıyor (21.041 L, 1.845.268 V). — [X/Dexerto](https://x.com/Dexerto/status/2077460713602174999)
- vidIQ'ya göre (yalnızca görüntülenme): @gettoit_official "CRACK" 5M (17 Eyl) — [IG](https://www.instagram.com/reel/DdZqyV-BbkB); @watermelongamestv SOS OPS 3,2M ("THIS GAME IS LESS THAN 50¢") — [IG](https://www.instagram.com/reel/Dd7vL7Kx68k); @itswormii Roblox "pov: Playing with your Best Friend" 4,2M — [IG](https://www.instagram.com/reel/DecihTpTMtA); TikTok @user2514769455341 "How To Fish in 9:54 (WRS)" 5M — [TikTok](https://www.tiktok.com/@user2514769455341/video/7693001267546688799).

### Inferences
- Listenin üst kısmında **oyun fragmanı değil, "arkadaşınla oynarsın" vaadi** var. En çok izlenen 10 içeriğin 7'si ya "you and your friends…" cümlesiyle başlıyor ya da bir arkadaş grubunun başarısızlığını gösteriyor.
- Küçük hesaplar da patlayabiliyor (507 takipçili @missedchris 1,3M; 3,2K takipçili @hellmei0 2,2M; 128 takipçili Worming from Home geliştiricisi, bkz. bölüm 7). Borsacı Paniği'nin küçük ekibi için asıl kaldıraç hesap büyüklüğü değil, klibin kendisi.

### Gaps
- @cr5gaming reelindeki oyunun adı açıklamada yok, oyun tespit edilemedi.
- vidIQ ile Apify sayıları bazı reels'te uyuşmuyor. @indiegamejoe'nun Left! Left! LEFT! reeli vidIQ'da 1,8M, Apify'da 346.941 oynatma görünüyor ([IG](https://www.instagram.com/p/DeMxE_Qil-7/)). Tabloda Apify değerleri kullanıldı.

---

## 2. X/Twitter: Haz–Eki 2026'da en çok etkileşim alan indie paylaşımları ve neden viral oldukları (yanıt ve alıntılarla)

### Takeaway
X'te co-op viralliğinin motoru **küratör hesaplar** (@IndieGameJoe, @nexindie, @80Level) ve **Japon oyun medyası** (@denfaminicogame, @AUTOMATONJapan, @famitsu). Viral olan şey gönderinin kendisinden çok **alıntı tweetler**: insanlar gönderiyi alıntılayıp arkadaşlarını ya da yayıncıları çağırıyor ("Have to get the boys to play this", "RDC gotta play this") veya türle dalga geçiyor ("The single use plastic of game genres").

### Cited Findings
**@IndieGameJoe formülü (tek cümle önerme + 3-5 madde + "Would you play this? It's called X"):**
- BOMBANANA!, 2 Haz: "So I found this indie game where you play as one of three monkeys trying to defuse a bomb - one is blind, one is mute & one is deaf🍌 / - Blind monkey can only touch bomb / - Mute monkey has the manual, can't speak / - Deaf monkey can see everything, can't hear / It's called BOMBANANA!" 12.154 L, 674.063 V, 38 sn. — [X](https://x.com/IndieGameJoe/status/2061908799301038159)
- How to Fish, 19 May: "This indie team is making a co-op fishing game where you can fish with an assault rifle and dynamite / - You crashed your boat drunk & must fish your way home…" 16.422 L, 3.186.646 V. — [X](https://x.com/IndieGameJoe/status/2056845353979171098)
- Dear Passengers, 14 Tem: "A new game has been announced where you and your friends crew the world's worst airline…" 49.311 L, 12,49M V. — [X](https://x.com/IndieGameJoe/status/2076971764257575262)
- Left! Left! LEFT!, 7 Eki: "A co-op rally game where you drive the car and your friend calls the turns / - The map is a physical tablet your friend holds / - Don't drop the tablet…" 30.560 L, 1,49M V. — [X](https://x.com/IndieGameJoe/status/2107862929051984015). Joe'nun ek yanıtı: "It's online co-op for two, made for friends who talk over each other lol… Couldn't find the devs here on X, so if anyone does, let me know and I'll tag 'em!" — [X](https://x.com/IndieGameJoe/status/2107863974343844174)
- Emergency Buddies, 5 Ağu: "you and your friends are the world's least qualified paramedics - One drives, the rest work the patient in the back…" 17.703 L, 1,67M V. — [X](https://x.com/IndieGameJoe/status/2085060621934932295)
- MECCHA CHAMELEON, 16 May: vücudunu boyayıp ortama karışma (saklambaç, 10 oyuncu). 53.424 L, 6,97M V. Hesabın 2026'daki en yüksek gönderisi. — [X](https://x.com/IndieGameJoe/status/2055770564485161220)

**Alıntı tweetlerde "arkadaşı / yayıncıyı çağırma" davranışı (co-op talebinin en net sinyali):**
- Dear Passengers alıntıları: @Onepeg "Have to get the boys to play this oh my gosh" **85.939 L, 10,4M V** — [X](https://x.com/Onepeg/status/2076898262523466082); @DiscussingRDC "Yeah RDC gotta play this" 7.630 L — [X](https://x.com/DiscussingRDC/status/2077004644719710433); @ayellol "esse jogo vai ser muito bom pra jogar em live" 4.576 L — [X](https://x.com/ayellol/status/2077012562508472794); @encorevitoo "Je vois déjà squeezie avec doigby, locklear et gotaga dessus hein" 1.281 L — [X](https://x.com/encorevitoo/status/2077029256886911377); @lukzmom yalnızca dört arkadaşı etiketleyip "EU IMPLORO" yazmış (1.150 L) — [X](https://x.com/lukzmom/status/2077125368096432386).
- Aynı gönderiye gelen olumsuz alıntılar: @ChristinaTasty "The single use plastic of game genres." **67.926 L, 2,76M V** — [X](https://x.com/ChristinaTasty/status/2076951265972543511); @OvOBrezzzy "Type of game you and your boys play for 2 days have the time of your life and never touch again 😭" 24.608 L — [X](https://x.com/OvOBrezzzy/status/2077085697245159614); @BoutsOfTheBlind "This looks like a solid 3 streams." — [X](https://x.com/BoutsOfTheBlind/status/2077239830065369096).
- Dear Passengers yanıtları: @AzasYT "i went to the replies… all i see is 'friendslop' and 'another trash game with the same art style and character design' BRO this game looks SO FUN since when was fun not allowed?" 7.582 L — [X](https://x.com/AzasYT/status/2076902272932438302); @Tiny_Tuna "So tired of these trash ass games with this stupid fucking art style and character design" 1.760 L — [X](https://x.com/Tiny_Tuna/status/2076876719219224863); @Brutaka5 Trump benzeri yolcu ve "Epstein" pilot adına dikkat çekiyor (8.026 L) — [X](https://x.com/Brutaka5/status/2076886732302393368).
- BOMBANANA! alıntıları (küçük ama doğrudan arkadaş etiketleme): "@surgepng @MolliePurrcocet we should play this" — [X](https://x.com/2mewaa/status/2062029399893967320); "@JonnaayUnhinged @WhaleGGs please play this on stream one day" — [X](https://x.com/luckiistarz_/status/2062065303270359469); "Arguably the funniest game I've ever played with @onlythemattman and @Curv_em_all" — [X](https://x.com/NathanDean904/status/2068533880252944579). Yanıtlar: "Keep Talking and Nobody Explodes on crack I dig it." — [X](https://x.com/Metroidman97/status/2062033232871239900); "Hear no bomb, see no bomb, speak no bomb!" — [X](https://x.com/ColorTheBooks/status/2061924150139093473); "We're reaching new levels of friend slop previously unheard of" — [X](https://x.com/TwoSpookyFourU/status/2062017109320749388). Geliştirici aynı gün Joe'nun altına yanıt verip Next Fest'i duyurmuş (119 L, 16.220 V): "We've also joined Steam Next Fest! Don't forget to wishlist BOMBANANA…" — [X](https://x.com/leftostudio/status/2061910583973191887)
- How to Fish alıntıları **Subnautica 2 karşılaştırmasıyla** büyüdü: @Zedait "someone got hella mad at subnautica 2 not having weapons and made this at lightspeed" 16.155 L — [X](https://x.com/Zedait/status/2056917277703032886); @RealJayNator "THE SWING ONTO THE DOCK AND THEN THE STRAIGHT UP UNLOADING THE UZI INTO THE FISH TOOK ME OUT SO BAD" 12.961 L, 1,01M V — [X](https://x.com/RealJayNator/status/2056918045184979066); @TheSuitedBirdYT 11.466 L — [X](https://x.com/TheSuitedBirdYT/status/2056915490279199097). Yanıt: "Oh god, another fishing game, why would I- (Sees a fish get tossed and quickscope skeet shot) This is the best fishing game of all time." — [X](https://x.com/TheRealJoeKewl/status/2056951022463963157); "this will be @SMii7Y and @YumiMain 's next video" — [X](https://x.com/BreezyUwu/status/2056880475247878243)
- Left! Left! LEFT! yanıtları **"Samir, you're breaking the car"** rallisi meme'ine kaydı: "Triple caution. TRIPLE CAUTION. LISTEN TO ME!" 277 L — [X](https://x.com/KingDankTTV/status/2107891801533362356); "Samir, you're breaking the car!" — [X](https://x.com/michal_jares/status/2107899338399838552). Bir alıntı formülün kendisiyle dalga geçiyor: "a co-op shitting game where your friend controls the flusher…" — [X](https://x.com/el_shaft02/status/2107927849122635938). Bir alıntı da "save your time, it's genAI" diyor — [X](https://x.com/KauaimoonVT/status/2107926912014164456).

**"Friendslop" tartışması (2026'nın baskın etiketi):**
- @SkittlezJuice "friendslop..... 💙" 29.182 L — [X](https://x.com/SkittlezJuice/status/2093361689123021217); @Artism_Vpn "this game looks like friendslop but has the exact opposite design philosophy of friendslop" 28.886 L, 1,09M V — [X](https://x.com/Artism_Vpn/status/2064626749292298540); @DaithiDeNogla "friendslop being used as an insult is so fuckin cringe, just say you don't have friends you loser" 15.314 L — [X](https://x.com/DaithiDeNogla/status/2064349765601538445); @LandfallGames (PEAK geliştiricisi) "Apparently, we made ALL of the FRIENDSLOP games ever!!" 23.404 L — [X](https://x.com/LandfallGames/status/2092631645094375797); @pcgamer "Big Walk takes a few steps away from the friendslop genre" — [X](https://x.com/pcgamer/status/2084263125608739191).
- **Proximity chat** tek başına bir kanca: @_pvtchaos "either uninstalled in 5 minutes or you pair this with proximity chat and friends and you've got the funniest 1 month survival realm experience" 43.346 L, 845.623 V — [X](https://x.com/_pvtchaos/status/2082052152118096128); @streamer_posts "The proximity chat makes this so much funnier 🤣" 9.876 L, 13 sn — [X](https://x.com/streamer_posts/status/2100351774226104671).
- Hile yapanlara "uyarı" klibi (tek mekanik şakası): @tenstackstudios (871 takipçi) "A bit of warning to those cheating in our game #friendslop" 9.501 L, 499.218 V, 28 sn — [X](https://x.com/tenstackstudios/status/2055739660060475468)
- Genel #indiedev / #screenshotsaturday zirvesi co-op değil, araç ve mekanik demoları: @puck_psx doku aracı 103.630 L, 6,23M V — [X](https://x.com/puck_psx/status/2069507931419074592); @KhaoMortadios "oyundan çıkana ceza" mekaniği 71.754 L, 4,38M V, 18 sn — [X](https://x.com/KhaoMortadios/status/2084358919518904346); @hen_mesh "Found a bug… tempted to keep it in" 23.163 L, 1,9M V, 5 sn — [X](https://x.com/hen_mesh/status/2056007580472987895).
- #SteamNextFest Ekim: en yüksek gönderi bir derleme ("Red means 'ai content' was used"). 12.532 L, 303.713 V — [X](https://x.com/MurphyObv/status/2112626170952888474). Next Fest etiketi tek başına viral etki yaratmıyor; geliştirici duyuruları 1-3K L bandında kalıyor.

### Inferences
- **X'te asıl metrik alıntı tweet.** Borsacı Paniği bir küratöre (IndieGameJoe/nexindie) düşerse, alıntılarda "@arkadaş we need this" ve "X yayıncısı bunu oynamalı" tepkileri beklenebilir. Gönderiyi yapan küratörün altına geliştirici hemen "wishlist + demo" yanıtı bırakmalı (Lefto örneği). X hesabı bulunabilir olmalı (Joe'nun "couldn't find the devs" notu).
- IndieGameJoe'ya uygun bir tanıtım metni taslağı: *"A co-op game where you and your friends are interns who must crash your company's stock from $100 to $0 before the shift ends — but crash it too fast and the Financial Police raid the office / - One friend watches the ticker / - The others shred files, punch keyboards for fake news, throw water jugs at servers / - Keep it in the yellow zone"*.
- "Friendslop" etiketi hem övgü hem hakaret. Olumsuz alıntıların ortak noktası **"aynı sanat tarzı ve karakter tasarımı"** ile **"2 gün oynayıp bırakılan oyun"** eleştirisi. PSX + 1999 ofis estetiği bu "aynı görünüm" yorgunluğundan ayrışmak için bir avantaj.
- Dear Passengers'taki Epstein/Trump tartışması, gerçek kişilere gönderme yapan şakaların virallikle birlikte ters tepebileceğini gösteriyor. Borsacı Paniği'nde kaçan CEO, guru ve fon yöneticisi isimsiz arketip kalmalı.

### Gaps
- X'in "Top" sıralaması yanıt ve alıntıların tamamını vermiyor (sorgu başına en fazla 40). Alıntılarda "arkadaş etiketleme" oranı ölçülmedi, yalnızca örnekler var.
- BOMBANANA! ve How to Fish'in resmî X hesaplarının gönderi sıklığı tam çıkarılamadı: `from:Dazed_Games` sorgusu sonuç döndürmedi. @leftostudio hesabı yalnızca 580 takipçili ve çoğunlukla retweet yapıyor (bölüm 5).

---

## 3. Instagram: en çok oynatılan reels, metrikler ve yorumlardaki tekrar eden kalıplar

### Takeaway
Instagram'da co-op içerikleri iki kalıpla milyonlara ulaşıyor: **sesli anlatımlı "This NEW Co-Op Game…" tanıtım montajı** (üçüncü taraf küratörler, çoğu ücretli) ve **yayıncı bölünmüş ekran başarısızlık klipleri**. Yorumlarda en sık görülenler: **ünlü yayıncı Smii7y'yi etiketleme**, **"Roblox'a ne zaman kopyalanır" alayı**, **"konsol/mobil ne zaman"** soruları ve **"Game name?"**. Açık bir "Tag the friend…" çağrısı içeren reelde etiketli yorumlar belirgin şekilde artıyor.

### Cited Findings
**Top reels (Apify, 26.10.2026):**
- @openlobbygames "50 free co-op games to play with friends on steam 🎮" 6.462.655 P, 307.875 L, 56 sn. Liste/derleme formatı. — [IG](https://www.instagram.com/p/DdyF4-cxhW0/)
- @nepfilheimm "I Am A Raccoon In This NEW Co-Op Game! 🦝 🎮 Dumpster Gang 🗓 December 2026 👥 Single-Player or Online Co-Op 🖥 PC (Steam)" 6.080.098 P, 406.488 L. — [IG](https://www.instagram.com/p/DclooYdCCez/)
- @friendslopgaming "Fish To Survive In This CRAZY Co-Op Game! 🎣 🎮 How To Fish 🗓 August 20, 2026 👥 Single-Player or Online Co-Op 🖥 PC (Steam)" 4.128.656 P, 137.367 L. vidIQ'ya göre kanca metni: "This Co-Op Fishing Game Is Not Normal... 🎣🎮😂". — [IG](https://www.instagram.com/p/DcJw1FCPL3r/); [vidIQ analizi kaynağı](https://www.instagram.com/reel/DcJw1FCPL3r)
- @gettoit_official "The landlord special is finally a video game 💀 🎮 Low-Budget Repairs" (ücretli iş birliği) 4.018.151 P, 156.457 L. — [IG](https://www.instagram.com/p/Db8b1rURc9R/)
- @dazedgames "GET IT NOW ON STEAM" 3.602.275 P, 175.647 L, 1.719 C, 16 sn. vidIQ'ya göre ilk ekran metni "It's never getting released", hemen ardından balığa ateş ediliyor. — [IG](https://www.instagram.com/p/DcQ8eXNNNyj/)
- @nird_stuff BOMBANANA! "HE CAN SEE THE COLORS RIGHT??" 2.232.166 P, **300.477 L** (oynatmaya göre en yüksek beğeni oranı, yaklaşık %13,5), 60 sn. — [IG](https://www.instagram.com/p/DdZdDqeBGEx/)
- @perplexwuth "Bro forgot he was blind in Bombanana" 1.437.507 P, 67.627 L. — [IG](https://www.instagram.com/p/Dc-PWl8t8d0/)
- @handlewithcaregame "Your next friendship-ending co-op game is almost here. 📦💥 … Tag the friend who's going to ruin every delivery 👇" 1.225.802 P, 28.335 L. Hesabın kendi medyanının yaklaşık 1.208 katı (vidIQ). — [IG](https://www.instagram.com/p/DeRVHHYImmM/)
- @petitjusgames Dear Passengers "This co-op game hit 2 million wishlists in about two weeks" (kanca metni, vidIQ) 1.069.573 P. — [IG](https://www.instagram.com/p/DdARKUHEa-q/)
- @medal.tv "best $5 of my life 🥹 Game: How to Fish" 696.974 P, 52.497 L, 16 sn. — [IG](https://www.instagram.com/p/DcsHAFhNxq_/)
- @yeta.exe "IN THIS ONLINE CO OP GAME" (Friendly Steps, ücretli) 924.047 P. — [IG](https://www.instagram.com/p/Dc03v7mJWKX/)
- @theburntpeanutshorts "This Game EXPOSED Their Communication Skills..." (BOMBANANA!, 175 sn) 821.876 P, 71.611 L. — [IG](https://www.instagram.com/p/DdyXWxEDzat/)
- #bombanana etiketinde dil çeşitliliği: Hint (@son_of_sita 944.935 P — [IG](https://www.instagram.com/p/DcA_s1uiaZY/)), Türkçe (@va.reaa "kırmızıya bas" 879.879 P — [IG](https://www.instagram.com/p/DeO3ml4IPjV/)), Portekizce (@scooby.dooda 287.523 P — [IG](https://www.instagram.com/p/Dau-gWdJQhP/)), Çince (@smilingboris 214.314 P — [IG](https://www.instagram.com/p/Dacx7yuz4ZE/)), Almanca (@motastischtv 105.567 P — [IG](https://www.instagram.com/p/DZ4n7mYIUvz/)).
- #coopgames etiketinin zirvesi bir **Roblox kopyası**: @rwaf_rblx "That was not a small jump 😭 #rallycar #roblox #coopgames" 12.242.553 P, 942.258 L, 15 sn (9 Eki). Left! Left! LEFT!'in IndieGameJoe paylaşımından (7 Eki) iki gün sonra. — [IG](https://www.instagram.com/p/DeQRFaWREw-/)

**Yorum örneklemi (apify/instagram-comment-scraper, reel başına ilk 15 yorum):**
- Handle With Care (açıklamada "Tag the friend…" çağrısı var): 15 yorumun **8'inde @etiket**, 6'sı yalnızca etiketten oluşuyor ("@person_11ll @9wt.11 @maiis1l", "@smii7y", "@lb7_aj"). En çok beğenilen yorum: "Can't wait to play this in roblox 🤑🔥" (89 L). — [IG](https://www.instagram.com/p/DeRVHHYImmM/)
- Low-Budget Repairs: 15 yorumun 3'ü yalnızca etiket ("@smii7y", "@veloxyt", "@opiilz"). Diğerleri: "Someone put this on roblox", "Can't wait for this to be remade on Roblox so I can play it for free", "Another Roblox slop re make incoming", "Is it multiplayer", "Still singeplayer not multiplayer 😮‍💨", "Joe has to play this". — [IG](https://www.instagram.com/p/Db8b1rURc9R/)
- How to Fish (@friendslopgaming): 15 yorumda **0 etiket**. "This game is straight up slop", "Opportunity for Robloxdev😂", "Why does steam always get the good games we need games like this on Xbox", "Banger game finished it in one sitting", "Bring it to console". — [IG](https://www.instagram.com/p/DcJw1FCPL3r/)
- How to Fish (@dazedgames): 1/15 etiket. "I NEED A CONSOLE VERSION PLEEEAAASEE‼️", "Will there be updates because and my twin finished the game in one day", "The game definitely needs more updates… five islands feel a bit too few", "Bro thats the best 7€ in my life", "How long do you think it would take for the whole game to be copied over onto roblox by someone using only ai". — [IG](https://www.instagram.com/p/DcQ8eXNNNyj/)
- BOMBANANA! (@nird_stuff): 0/15 etiket. Yorumlar "POV avı"na dönüşmüş: "I got all the 3/3 povs", "2/3 pov unloced blind one remaining", "Correction you're color blind 😂", "Game name brothers 💁‍♂️". — [IG](https://www.instagram.com/p/DdZdDqeBGEx/)
- Ek "latestComments" örnekleri: Worming from Home reelinde "@smii7y", "Do they hire non worms?", "As somebody who works in finance, I find this interesting" — [IG](https://www.instagram.com/p/Dc2Y9fOt5y7/); BOMBANANA! reelinde Türkçe arkadaş etiketi: "@motive2m @uzielchavo oynuyalimmi pls😢" — [IG](https://www.instagram.com/p/Dc-PWl8t8d0/); IndieGameJoe Left! Left! LEFT! reelinde "@smii7y maybe with blarg?", "when is this out, wanna play" — [IG](https://www.instagram.com/p/DeMxE_Qil-7/); medal.tv How to Fish: "Couldn't buy but my friends bought it for me (I know I'm with the right people 🥲)" — [IG](https://www.instagram.com/p/DcsHAFhNxq_/).

### Inferences
- **Açık "Tag the friend who's going to ruin…" çağrısı etiketlemeyi tetikliyor** (Handle With Care 8/15, çağrı olmayan reellerde 0-3/15). Borsacı Paniği reelleri bir rolü suçlayan çağrıyla bitebilir: "Şirketi 10 saniyede batırıp polisi çağıracak arkadaşını etiketle 👇" / "Tag the friend who would crash the stock too fast 👇".
- "Game name?" yorumlarının sık görülmesi, oyun adının **videonun içinde** (ilk ve son karede) yazılı olması gerektiğini gösteriyor.
- Küratör açıklama şablonu ("🎮 Ad 🗓 Tarih 👥 Single-Player or Online Co-Op 🖥 PC (Steam)") milyonluk reellerde tekrar ediyor. Bu küratörlere (friendslopgaming, gettoit, nepfilheimm gibi) dikey ve sesli anlatıma uygun ham görüntü gönderilmeli. Bunların bir kısmı ücretli iş birliği (`paidPartnership: true` veya "[AD]"), bütçe planlanmalı.
- "Konsol ne zaman?" ve "5 ada az" yorumları, kısa ama viral co-op oyunlarda içerik ömrü ve platform beklentisinin hızla geldiğini gösteriyor. Steam çıkışından sonra küçük güncellemeler (yeni şirket/seviye) iletişim takvimine baştan konmalı.

### Gaps
- Instagram paylaşım sayısı (shares) ücretsiz planda alınamadı (`includeSharesCount` ücretli). IG için "arkadaşa gönderme" doğrudan ölçülemedi.
- Yorum örneklemi küçük (reel başına 15) ve IG'nin varsayılan sırasıyla geldi. Etiket oranları yön gösterici, istatistiksel değil.
- #howtofish etiketi gerçek balıkçılık içerikleriyle karışık (en üstteki iki sonuç 2025 tarihli gerçek balıkçılık videosu).

---

## 4. TikTok: en iyi videolar, metrikler ve kanca kalıpları

### Takeaway
TikTok'ta en yüksek oynatmayı **yayıncı başarısızlık klipleri** (BOMBANANA!: "ARE YOU BLIND?" anı) ve **premise anlatan tanıtım klipleri** (How to Fish, Broke Street, Hospital Hustle) alıyor. **Paylaşım/oynatma oranı** (TikTok'ta "arkadaşa gönder" davranışının vekili) premise klipleri ve "POV: sen ve kankalar" kurgularında **%3-4,6**, yayıncı tepki kliplerinde **%0,3-2,3**. Üst sıradaki yorumlarda @etiket nadir. Arkadaş/yayıncı çağırma çoğunlukla "Smii7y bunu oynayacak" şeklinde yazılıyor.

### Cited Findings
**Videolar (Apify, 26.10.2026; S/P = paylaşım/oynatma):**
- @friendslopgaming How to Fish: 5,5M P, 312,4K L, 164,7K S (**%3,0**), 4.098 C, 78.265 K, 24 sn, `isAd=true`. Kanca: "This Co-Op Fishing Game Is Not Normal..." — [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829)
- @leftleftleftgame (geliştiricinin resmî hesabı): "TRIPLE CAUTION SAMIR 😭⚠️ Playing co-op rally with your best friend be like… 🔗 Wishlist Left! Left! LEFT! on Steam now!" 5,0M P, 452,3K L, 86,9K S (%1,7), 17 sn. — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438)
- @raechef BOMBANANA! "BLIND, DEAF & MUTE 😂🙏" (Roblox etiketleriyle paylaşılmış) 3,9M P, 468,2K L, 91,2K S (%2,3), 61 sn. — [TikTok](https://www.tiktok.com/@raechef/video/7682385129913765142)
- @tempofennec How to Fish "i already 100% the game i'm addicted" 2,2M P, 188,2K L, 51,3K S (%2,3), 61 sn. vidIQ kanca metni: "How to Fish MIGHT be Game of the Year". — [TikTok](https://www.tiktok.com/@tempofennec/video/7677426201652120862)
- @hellmei0 "#ad POV: You And The Bois Are Stranded In The Wilderness 🎮 Rerouted" 2,2M P, 181,7K L, **100,5K S (%4,6)**, 25 sn. Hesap 3.184 takipçili. — [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358)
- @monsterdavidhd BOMBANANA! 2,0M P, 222,8K L, 27,9K S (%1,4), 86 sn. vidIQ kanca metni: "THERE'S ALWAYS THAT ONE FRIEND 🤣". — [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501)
- @jetpacklouie "Bombanana gave me one job: pick the right wire. 😭💣 I have never said 'RED' with more confidence in my life…" 1,6M P, 126K L, 9.537 S (%0,6), 24 sn. — [TikTok](https://www.tiktok.com/@jetpacklouie/video/7681068497740270861)
- @missedchris (507 takipçi) How to Fish "This is how like to fish" 1,3M P, 114,8K L, 31,1K S (%2,4), 30 sn. — [TikTok](https://www.tiktok.com/@missedchris/video/7676545516712316174)
- @itskitdy "KITDY CAN'T SEE THE BOMB 🙈 #bombananapartner" 779,5K P, 57,6K L, 2.107 S (%0,27), `isSponsored=true`. BOMBANANA! ücretli yayıncı iş birliği yaptı. — [TikTok](https://www.tiktok.com/@itskitdy/video/7682511698137320734)
- @thetweek_ **Broke Street** "Play as Traders at Wall Street 😂 🕹️ Broke Street ⌚ Q4, 2026" 719,8K P, 63,2K L, **32,9K S (%4,6)**, 16.964 K, 38 sn (8,2K takipçili hesap). vidIQ kanca metni: "In this funny new coop game". — [TikTok](https://www.tiktok.com/@thetweek_/video/7689596530667293975)
- @iconyc.official Hospital Hustle "A Man Walks In With An Axe In His Head And You Decide If That's Urgent ❗" 514,9K P, 38K L, 19,7K S (%3,8), 26 sn (sponsorlu). — [TikTok](https://www.tiktok.com/@iconyc.official/video/7676071597857344800)
- @furo_tv "The New 5$ FRIENDSLOP Game Ruining Friendships Right Now - HOW TO FISH" 352,5K P, 11,4K L, 11,6K S (%3,3), 64 sn. — [TikTok](https://www.tiktok.com/@furo_tv/video/7677133835418553632)
- @asterworn We Build Cabins "YOU AND YOUR FRIENDS ARE SUPPOSED TO BUILD A CABIN" (vidIQ kanca metni) 551K P, 34,8K L, 11,8K S (%2,1), sponsorlu, 1.258 takipçi. — [TikTok](https://www.tiktok.com/@asterworn/video/7679204419048721697)
- @openlobby.games "50 free co-op games…" 1,8M P, 142,5K L, 61,1K S (%3,4), **79.079 K** (kaydetme oranı yaklaşık %4,4). — [TikTok](https://www.tiktok.com/@openlobby.games/video/7690117901667273997)
- @kickzgaming1 MECCHA CHAMELEON "This Hide & Seek Game Lets You BECOME THE MAP" 7,5M P, 188,7K S (%2,5) (17 May). — [TikTok](https://www.tiktok.com/@kickzgaming1/video/7640818150916771104)
- Karşı örnek (ücretli tanıtım): @doublemoosegames Fish & Ships 1,4M P ama yalnızca 2.379 L ve 131 S (%0,009), `isAd=true`. Ücretli erişim etkileşim üretmemiş. — [TikTok](https://www.tiktok.com/@doublemoosegames/video/7694192223742692630)
- @rapidreacts Dear Passengers "New Friendslop Game Dear Passengers Lets You Fly A Plane With Your Friends, Serve Passengers or Throw Them Out & More" 2,3M P, 70,3K S. — [TikTok](https://www.tiktok.com/@rapidreacts/video/7662490949099998494)

**Üst sıradaki yorumlar (TikTok, video başına en çok beğenilen 18-25 yorum):**
- *Komik repliği alıntılama:* BOMBANANA! @raechef: "Muted watching them fight:" **90.070 L**, "\"are you blind\"" 25.027 L, "Deaf: ARE YOU BLIND? Blind: ARE YOU DEAF?" 597 L — [TikTok](https://www.tiktok.com/@raechef/video/7682385129913765142); @monsterdavidhd: "\"Up! Not down STUPID!!\"" **18.320 L**, "U CAN SLEP HIM? I DIDNT EVEN KNOW THAT WAS POSSIBLE" 11.622 L — [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501); @itskitdy: "\"can you hear me?\" as you can see the outline of ear muffs" 4.760 L — [TikTok](https://www.tiktok.com/@itskitdy/video/7682511698137320734); @jetpacklouie: "He was colorblind the ENTIRE time!" 9.108 L — [TikTok](https://www.tiktok.com/@jetpacklouie/video/7681068497740270861); Left! Left! LEFT!: "\"MEDIUMRIGHTINTOAJUMP\"" 6.057 L — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438).
- *Yayıncı çağırma (co-op talebi + yayıncı keşfi):* "Yea now just gotta wait till smitty finds this" **6.316 L** — [TikTok](https://www.tiktok.com/@missedchris/video/7676545516712316174); "Here comes the Smi77y video" 5.708 L, "I wonder who is going to play this" 7.663 L — [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829); "smii7y will be jumping with joy when he sees this" 3.831 L — [TikTok](https://www.tiktok.com/@tempofennec/video/7677426201652120862); "bro I need smitty to play this" 568 L — [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358).
- *Roblox kopyası beklentisi:* "yo I can't wait for a roblox copy🫩" 5.130 L — [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829); "in Roblox this game name :rally with friend" 4.378 L — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438); "how long until it's copied on roblox" 2.424 L (Broke Street) — [TikTok](https://www.tiktok.com/@thetweek_/video/7689596530667293975); "Wait 4-5 days to find it on roblox" 2.187 L — [TikTok](https://www.tiktok.com/@asterworn/video/7679204419048721697); "Give Roblox 1 day" 1.139 L — [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358).
- *Özellik listesi övgüsü:* "It has fishing, guns and gambling what more does it need 😭✌️" **28.767 L**; "Fishing, gambling, weapons, and friendly fire available?" 20.004 L — [TikTok](https://www.tiktok.com/@tempofennec/video/7677426201652120862).
- *Tasarım önerisi:* "Make the tablet bigger so you can actually call multiple turns ahead" 5.973 L — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438).
- *Erişim soruları ve sabırsızlık:* "Is the official game out?" 2.233 L — [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501); "Its always games like this that arent released" 921 L — [TikTok](https://www.tiktok.com/@iconyc.official/video/7676071597857344800); "ofc it gotta be on steam🫩" 4.160 L, "Why is this kind of games always only on steam and not any console" — [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358).
- *Friendslop alayı:* "Goty oh brother this is friendslop 5 hours max game" 260 L — [TikTok](https://www.tiktok.com/@tempofennec/video/7677426201652120862); "oh look another friendslop to play for 30 minutes once and never touch again" — [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829); "lowkey got so boring after 4 hours" — [TikTok](https://www.tiktok.com/@furo_tv/video/7677133835418553632).
- *Etiket oranı:* 17 videodan 326 yorumluk "en çok beğenilen" örneklemde @etiketli yorum en fazla 3/18 (Fish & Ships ve How to Fish). Pek çok videoda sıfır. — [Apify veri seti; örnek TikTok](https://www.tiktok.com/@doublemoosegames/video/7694192223742692630)

### Inferences
- **TikTok'ta co-op talebinin ölçüsü paylaşım sayısı** (DM ile arkadaşa gönderme), yorumdaki @etiket değil. Borsacı Paniği'nin klip denemelerinde birincil KPI olarak **S/P ≥ %3** hedeflenebilir. Premise klipleri (ör. "sen ve 2 arkadaşın şirketi batırıyorsunuz") bunu üretme ihtimali en yüksek format.
- Yayıncı kliplerinde viral an hep **rol kısıtından doğan yanlış anlaşılma** ("ARE YOU BLIND?", "UP NOT DOWN", "can you hear me?"). Borsacı Paniği'nde de **bilgi asimetrisi** kurulmalı (biri yalnızca grafiği ve sarı bölgeyi görür, diğerleri yalnızca sabotaj yapar). Bağırılabilir kısa komut kelimeleri ("YAVAŞ! YAVAŞ!", "SARI BÖLGE!", "POLİS GELİYOR!") alıntılanabilir replik üretir.
- BOMBANANA!'daki "tokat" (arkadaşına vurma) mekaniği izleyicinin ayrıca dikkatini çekmiş ("U CAN SLEP HIM?" 11,6K L). Zararsız bir "arkadaşa müdahale" (dosya klasörü fırlatma, su bidonuyla ıslatma) suçlama anları ve klip üretir.
- "Roblox kopyası" yorumları bir risk ve aynı zamanda bir sinyal. Left! Left! LEFT!'in Roblox kopyası 12,2M oynatma aldı (bölüm 3). Basit konseptler günler içinde klonlanabiliyor. Bu yüzden viral klip ile Steam sayfası/demo arasındaki süre kısa tutulmalı.

### Gaps
- Kanca analizleri (ilk 3 sn görsel/metin/ses) vidIQ'nun yapay zekâ özetlerinden geliyor. Videolar tek tek izlenmedi (`vidiq_watch_shortform_content` kullanılmadı).
- TikTok yorum sıralaması beğeniye göre. Düşük beğenili etiket yorumları örneklemde az görünüyor, bu yüzden gerçek etiket oranı muhtemelen daha yüksek.
- BOMBANANA! ve How to Fish'in resmî TikTok hesapları bulunamadı veya çekilmedi.

---

## 5. BOMBANANA! ve How to Fish kampanyaları: formatlar, paylaşım sıklığı, ilk neyin viral olduğu

### Takeaway
İki oyun farklı yollardan büyüdü. **BOMBANANA!**'nın kendi sosyal hesapları çok küçük kaldı. Oyunu **küratörler (IndieGameJoe), Japon oyun medyası, VTuber ve yayıncılar ile ücretli #bombananapartner iş birlikleri** taşıdı. **How to Fish**'in geliştiricisi Dazed Games ise kendi Instagram hesabından çıkıştan 4 ay önce başlayarak **haftalık 11-17 sn "şunu ekledim" klipleri** paylaştı. Bu kliplerin birçoğu çıkıştan önce 1M+ oynatmaya ulaştı. Arkada da PEAK geliştiricisi Landfall'un desteği vardı.

### Cited Findings
**BOMBANANA! (Lefto Studio, yayıncı TARK; İstanbul):**
- Zaman çizelgesi: IndieGameJoe 2 Haz (674K V) → @denfaminicogame 4 Haz (28.131 L, **2,58M V**) → @famitsu 5 Haz (197K V) → Next Fest (15-22 Haz) → Japon medyası 18 ve 22 Haz (1,59M ve 1,33M V) → çıkış tarihi duyurusu 11-12 Ağu → çıkış 2 Eyl (denfaminicogame 3,01M V). — [IndieGameJoe](https://x.com/IndieGameJoe/status/2061908799301038159); [denfaminicogame 4 Haz](https://x.com/denfaminicogame/status/2062473336203174108); [famitsu](https://x.com/famitsu/status/2062772060930359524); [denfaminicogame 18 Haz](https://x.com/denfaminicogame/status/2067518091844878719); [denfaminicogame 22 Haz](https://x.com/denfaminicogame/status/2068873106819895635); [AUTOMATON 12 Ağu](https://x.com/AUTOMATONJapan/status/2087353406260461847); [denfaminicogame 2 Eyl](https://x.com/denfaminicogame/status/2095045061541298275)
- Japon kancası **"見ざる・聞かざる・言わざる"** (üç bilge maymun) atasözü. Bir Japon yanıtı bunu açıkça bağlıyor — [X](https://x.com/silkwormch/status/2061998952820637780). Japon VTuber ve yayıncı duyuruları çok yüksek etkileşim aldı: @Hibachi_Mana 19.342 L, 673.579 V — [X](https://x.com/Hibachi_Mana/status/2096921734696022316); hololive @oozorasubaru 5.391 L — [X](https://x.com/oozorasubaru/status/2109959755787817134); @sakuramiko35 4.899 L — [X](https://x.com/sakuramiko35/status/2111430230560915459); İngilizce VTuber @shu_yamino "ty bombanana!!!! we won!!!" 4.310 L — [X](https://x.com/shu_yamino/status/2105167641195520322). Japon basını tam sürüm için "仲間をビンタし放題" (arkadaşa sınırsız tokat) özelliğini öne çıkarmış — [X](https://x.com/denfaminicogame/status/2092658370281140576).
- @leftostudio X hesabı **580 takipçili**. Paylaşımları çoğunlukla Japon medyası ve VTuber kliplerinin retweet'i ile yayıncılara Japonca teşekkür ("葛葉さん、ありがとうございます!!"). — [X](https://x.com/leftostudio/status/2084297819649691722)
- @leftostudio Instagram reelleri yalnızca **1,4K-33,5K oynatma** aldı (12 reel; Haz-Eki). İçerikler: demo duyurusu, çıkış afişi, "Dumb Ways to Build x BOMBANANA!" Steam paketi (33,5K P), "btw we have a colourblind mode" (trend ses), mobil "coming soon", Cadılar Bayramı güncellemesi teaser'ı, sanatçı yorumlu sahne arkası. — [vidIQ profil verisi; örnek IG](https://www.instagram.com/reel/DdHN5TISEnq/); [çıkış reeli](https://www.instagram.com/reel/DcyPJnug1jn/)
- Ücretli yayıncı programı: TikTok @itskitdy videosu `#bombananapartner` etiketli ve `isSponsored=true`. — [TikTok](https://www.tiktok.com/@itskitdy/video/7682511698137320734)
- Rakamlar: Haziran 2026 Next Fest'in en çok oynanan demosu — [80.lv](https://80.lv/articles/the-top-10-most-played-steam-next-fest-demos-display-a-ton-of-variety), [Mobalytics](https://mobalytics.gg/news/guides/steam-next-fest-top-10-most-played-june-2026). Demo oyuncu sayısında kaynaklar çelişiyor: Niche Gamer 675.000+ oyuncu ve 40.000+ eşzamanlı oyuncu diyor — [Niche Gamer](https://nichegamer.com/bombanana-demo-tops-675000-players-during-steam-next-fest/); yayıncı/GamesBeat "more than six million demo players" diyor — [GamesBeat](https://gamesbeat.com/turkiyes-indie-pc-scene-breaks-out-as-bombanana-sells-one-million-copies-in-10-days/). Çıkış öncesi 1M wishlist — [Game Developer basın bülteni](https://www.gamedeveloper.com/press-release/bombanana-celebrate-1-million-wishlists-by-announcing-release-date-set-your-countdown-for-2-september-2026-). İlk 10 günde 1M+ satış — [GamesBeat](https://gamesbeat.com/turkiyes-indie-pc-scene-breaks-out-as-bombanana-sells-one-million-copies-in-10-days/). İlk 3 günde 500 bin satış ve satışların **%99'u Türkiye dışından** — [Chip](https://www.chip.com.tr/haber/kuresel-capta-turk-basarisi-bombanana-uc-gunde-500-bin-satisa-ulasti_183593.html). Geliştirici Ufuk Girit: "Millions of players tried the game, shared it with their friends and gave us feedback." — [GamesBeat](https://gamesbeat.com/turkiyes-indie-pc-scene-breaks-out-as-bombanana-sells-one-million-copies-in-10-days/)
- **Resmî Roblox uyarlaması** (FXFX Studio ile): şirketin verdiği rakamlara göre 16M+ ziyaret, 80K favori. Mobil sürüm 9 Ekim'de çıktı. TARK'ın Ilker Ergen'i: "It is actually working as a game on its own terms." — [GamesBeat](https://gamesbeat.com/?p=336135)

**How to Fish (Dazed Games, İsveç):**
- İlk büyük viral: IndieGameJoe 19 May (3,19M V). Alıntılardaki Subnautica 2 karşılaştırması dalgayı büyüttü (bölüm 2). — [X](https://x.com/IndieGameJoe/status/2056845353979171098)
- **Dazed Games IG paylaşım sıklığı** (vidIQ, 12 reel): 30 Nis "game name 'how to fish' on steam" 247K P (bir yorumu, "Add a shark boss 1v1", ekrana koyarak cevaplıyor); 7 May yeni trailer 108K; 15 May 254K; **21 May "added a sunfish boss to the fishing game" 1,58M P / 120,9K L**; 25 May 82K; **12 Haz "Wheel of Fortune" kumar mekaniği, #ohnepixel etiketiyle 1,07M P**; 23 Haz "added shotgun to the fishing game" 546K; 13 Ağu "available 20th august" (sabitlenmiş) 111K; 17 Ağu "Thank you @landfall_official…" 710K; 19 Ağu "added an unlockable skin" 1,10M; **20 Ağu "RELEASED THE FISHING GAME" 3,60M**; 28 Eyl 1.1.0 güncellemesi 1,46M. Format sabit: 11-17 sn, ekranın üstünde kırmızı bant içinde "added X to the fishing game" yazısı, açıklama "How to fish on Steam 👍". — [vidIQ profil verisi; örnek IG 21 May](https://www.instagram.com/reel/DYmE5ZzNO5n/); [12 Haz](https://www.instagram.com/reel/DZeul9iNd6q/); [30 Nis](https://www.instagram.com/reel/DXwF3KmNCCn/); [20 Ağu](https://www.instagram.com/p/DcQ8eXNNNyj/)
- Landfall'un fonlama/destek duyurusu (çıkış günü): "so we also support other indie games with funding and one of those just came out !🎣 How To Fish by Dazed Games is a 1-4 player physics based fishing simulator…" 2.714 L — [X](https://x.com/LandfallGames/status/2090461277835432311)
- Çıkış sonrası yayıncılar: ohnePixel'in How to Fish'te kumar oynaması (2.214 L, 231K V) — [X](https://x.com/ohnePixelUpdate/status/2093372384480751906); CaseOh'nun örümcek yengeç paniği — [X](https://x.com/CaseOhUpdates0/status/2094629359483023383); Twitch resmî hesabı "bear teaches streamers how to fish" 10.268 L — [X](https://x.com/Twitch/status/2092382672936984640); Jynxzi/StableRonaldo grup yayınları — [X](https://x.com/StableRonaldoHQ/status/2095344373311406394); Japon @raichan_0627 "とんでもない確率" 9.240 L, 710K V (2.868 takipçi) — [X](https://x.com/raichan_0627/status/2094119131520090300).
- Sonuçlar: 20 Ağu çıkış; $7,99 (çıkış indirimiyle $4,95); eşzamanlı oyuncu zirveleri 268.101 (23 Ağu), 341.691 (24 Ağu), 370.901 (25 Ağu); lobi 4'ten 8 kişiye çıkarıldı. Makale: "unscripted moments that work particularly well in streams, clips and group chats", "It removes friction from multiplayer word of mouth." — [Player.One](https://www.player.one/how-fish-steams-newest-viral-hit-why-are-chaotic-co-op-games-taking-over-163910); ayrıca [Niche Gamer](https://nichegamer.com/how-to-fish-attracts-one-million-players-in-two-days/), [PC Gamer](https://www.pcgamer.com/games/sim/the-latest-cooperative-craze-is-a-physics-based-fishing-simulator-where-you-can-launch-your-catch-into-the-air-and-no-scope-it-with-a-sniper-rifle/)

### Inferences
- **Küçük ekip için en uygulanabilir model How to Fish'in "devlog-as-meme" formatı:** her hafta bir yeni sabotaj aracı ya da olay, ekranın üstünde tek satır ("added a fax machine you can throw at your coworker"), 11-17 sn, sabit açıklama ("Borsacı Paniği on Steam 👍"). Yorumdan gelen istekleri videoyla cevaplamak (Dazed'in "shark boss" örneği) etkileşimi döngüye sokar.
- BOMBANANA! dersi: **tek cümlelik kültürel bir imge** (üç maymun) farklı dillerde kendi kendine açıklanabilir oldu ve Japon medyası onu taşıdı. Borsacı Paniği'nin evrensel imgesi **"düşen hisse grafiği + panik"** olabilir. "Stonks" ve "line goes down" mizahı dil gerektirmez. Türkçe "borsacı" kelimesi uluslararası anlaşılmaz, bu yüzden uluslararası kliplerde grafik ve ses ön plana çıkmalı.
- Satışların %99'unun yurt dışından gelmesi ve Türk medyasının oyunu geç fark etmesi (bölüm 6), Borsacı Paniği'nin **ilk hedefinin global (İngilizce) küratör ve yayıncılar** olması gerektiğini düşündürüyor. Türkiye ikincil bir pazar.
- Roblox: BOMBANANA! resmî Roblox uyarlamasıyla "Roblox kopyası" yorumlarını fırsata çevirdi. Küçük bir ekip için bu ileri aşama bir seçenek. Kısa vadede yapılacak şey, viral olunca Steam sayfası, demo ve fiyatın hazır olması.

### Gaps
- BOMBANANA!'nın #bombananapartner programının kapsamı (kaç yayıncı, bütçe) ve resmî TikTok hesabı bulunamadı.
- Dazed Games'in TikTok hesabı ve X paylaşım sıklığı çekilemedi. `from:Dazed_Games` sonuç vermedi, hesap adı farklı olabilir.
- Demo oyuncu sayısı çelişkisi (675K ve 6M) çözülemedi. 6M rakamı yayıncı kaynaklı.

---

## 6. Türkiye: Türk yapımı indie oyunlara tepkiler, "borsacı" mizahının tonu ve indie oyunları öne çıkaran Türk içerik üreticileri

### Takeaway
Türk sosyal medyası BOMBANANA!'yı **geç ve küçük ölçekte** fark etti ("Türk medyasında neden bu oyundan bahseden yok?"). Türkçe oyun içeriği yerli yapım gururu, mobil/ücretsiz soruları ve yerel mizah (dublaj, şehir şakaları) etrafında dönüyor. 2026 sonbaharında **borsa/borsacı tonu öfkeli ve buruk** (fon krizi): mizah, "battık" diye kendiyle dalga geçme ve gösterişçi "borsacı profil" arketipiyle alay etme şeklinde.

### Cited Findings
**Türk yapımı oyunlara tepkiler (X):**
- @bencebicayicek, 25 Haz: "Bir şey dikkatimi çekti, Türk medyasında neden bu oyundan bahseden yok? BOMBANANA! Türkiye'de bir bağımsız stüdyodan çıkan bir iş ve demosu anlık 30k oynanıyor? Burada bir ANOMALİ var…" 272 L, 53.319 V. — [X](https://x.com/bencebicayicek/status/2070148451166224544). Aynı kişi 7 Eyl: "Bombanana 500.000 kopya satmış... attığım tweet sonrası çıkan drama dün gibi aklımda 😅 Valla helal olsun." — [X](https://x.com/bencebicayicek/status/2096951712896458892)
- @Sphannx, 3 Eyl: "Bombanana çıkmış yapmış hiçbir yerde haberini falan görmedim. Milyon whislistli oyunda publisher'ın performansı bu mudur?" — [X](https://x.com/Sphannx/status/2095539307213729828)
- @GeeklikOtesine (76K): "Yerli oyun Bombanana, 10 günde 1 milyon adet satışa ulaştı." 208 L, 25.465 V. — [X](https://x.com/GeeklikOtesine/status/2103085902977458224); @Swipeline_tr: Lefto Studio'yu "25 yaşındaki Ufuk Girit'in kurduğu" stüdyo olarak tanıtıyor — [X](https://x.com/Swipeline_tr/status/2097238463779045717); @tourenscom demo haberi (64 L) — [X](https://x.com/tourenscom/status/2070573449953587219)
- @tolgatr0n: "Herkes BOMBANANA ve Nomad Drive'ı konuşuyor da. 2026 Haziran SNF'de en çok oynanan 13. oyun da Türk." — [X](https://x.com/tolgatr0n/status/2071968905355055106)
- @HasanTarhans (anekdot): "Bana bu bombanana fikrini bi discord sunucusunda anlatmışlardı, beraber yapalım diye yalvarıyordu çocuk, Neden olmayacağını saatlerce anlatmıştım." 20.657 V. — [X](https://x.com/HasanTarhans/status/2071594783563219000)
- Türk yayıncı @turancan0 (75K) BOMBANANA! yayını açtı — [X](https://x.com/turancan0/status/2078193248451870751)

**Türkçe kısa video (IG/TikTok):**
- @va.reaa BOMBANANA! "kırmızıya bas" 879.879 P, 33.546 L, 21 sn. — [IG](https://www.instagram.com/p/DeO3ml4IPjV/)
- @mrwhiteetime (6K): "Cinli Köye Gidiyoruz / Don't Panic Together Steam'de yer alan, mikrofonun gerçekten oyuna etki ettiği co-op bir korku oyunu…" 863,2K P, 21,5K L, 18,1K S (%2,1). Yorumlar: "Abi çıkmamış oyunun reklamını niye yapıyorsun hevesle hevesle anlatıyon…" 601 L; "mobilde oyniyebilcezmi"; "abi ücretsiz mi??"; "mikrofona Felak Nas Ayetel Kürsi okuruz işte"; "Pqueen oynasa ne eğleniriz" (yayıncı çağırma). — [TikTok](https://www.tiktok.com/@mrwhiteetime/video/7645007321956928788)
- @arkadasinaat: "Bütün Ay'ı Diş Fırçasıyla Temizlediğin Co-Op Oyun 🌕 Moon Sweepers…" 150,3K P (269 takipçi). Hesap adı "arkadaşına at", yani paylaşım davranışının kendisi. — [TikTok](https://www.tiktok.com/@arkadasinaat/video/7699894663993445652)
- @croxiquila "Yeni Türk yapımı hayatta kalma oyunu: Yozgat City Survival! 🇹🇷🎮" 454.882 P, 13.452 L. Yorumlar: "Olum Yozgat'ta yozgatlılar bile hayatta kalamıyor biz nasıl kalıcaz mk 😂", "Gururla bekliyorum", "İstek listesine eklendi", "Abi mobil oluyomu". — [IG](https://www.instagram.com/p/DcB3HjouP7_/)
- @keremmdev (1,7K) yerel meme'lere dayalı mobil oyun geliştirme montajı. "Fikirlerinizi yorumlarda belirtmeyi unutmayın👇" çağrısı: 658.403 P, 48.257 L, 1.036 C. Yorumların çoğu oyun fikri ("Adana ve Mersin", "Abi hikayeli olsa"). — [IG](https://www.instagram.com/p/Dchv91WoI26/)
- @deyzdayss "İstanbul'da Bir Yerde" (deprem sonrası hayatta kalma) 82,7K P. En beğenilen yorum: "boyle oyun mu uapılır oglum milletin travması bu" 173 L. Diğerleri: "Ahmet nereye gidiyon Ahmet", "ana karakter seslendirmesini değiştir çok kötü", "Dublajı verin biz yapak bune la". — [TikTok](https://www.tiktok.com/@deyzdayss/video/7667656477074541845)
- Türkçe dublaj mizahı çok güçlü: @konsolum (630K) "Türkçe Dublaj GTA 6" 1,3M (vidIQ) — [IG](https://www.instagram.com/reel/DclFs2zqAxj); @baturalpergin aynı dublaj 749K (vidIQ) — [IG](https://www.instagram.com/reel/DclILDvMR4F). Arkadaşa gönderme çağrısı: @sc.guri okey masası "O arkadaşına gönder sjsjsjjs" 1,1M (vidIQ) — [IG](https://www.instagram.com/reel/DcV4E1jo-2L); @pes_jesse "Ağa'nı etiketle 😃" 576,7K (vidIQ) — [TikTok](https://www.tiktok.com/@pes_jesse/video/7687652858480577813)
- Etiket hacmi düşük: TikTok #indieoyun ve #türkoyun sonuçlarının çoğu 2K oynatmanın altında. Türk geliştirici devlogları (ör. @voxelmineof, @santradragon) yüzler-binler bandında kalıyor. İstisnalar: @emstr6 "2026'DA ÇIKACAK TÜRK YAPIMI 2 TIR OYUNU" 198K — [TikTok](https://www.tiktok.com/@emstr6/video/7694799130614369543); @turkyapimoyunlar "Sarı Taksi: Türk Araba Oyunu" 259K — [TikTok](https://www.tiktok.com/@turkyapimoyunlar/video/7667205865602043154); @dvso_yt "Yine Türk Oyunu Yine Drama" 72K — [TikTok](https://www.tiktok.com/@dvso_yt/video/7669088275264589077)

**"Borsacı" ve borsa mizahının tonu (X, Türkçe, 2026):**
- @jesafarin: "26 yaşında araç 770bin tl fiyat.. borsacı profiller şaşırtmıyor" **9.271 L, 715.523 V**. "Borsacı profil" gösterişçi ve şüpheli bir arketip olarak alay konusu. — [X](https://x.com/jesafarin/status/2076749315805008308)
- @azadtrendanaliz: "Borsacılar kabul edelim mi çok para kaybetmedik, BATTIK BATTIK." 4.021 L — [X](https://x.com/azadtrendanaliz/status/2112926994232930317); @f1borsa: "Spotta batan ilk borsacılar olarak tarihe adımızı altın harflerle yazacaklar 🤦" 3.503 L — [X](https://x.com/f1borsa/status/2111033208447906144); @timurince11: "-Foncular patladı -Borsacılar patladı -Emekli zaten patlamıştı… Tek patlamayan bir alan kaldı. O da faizciler." 3.533 L, 340.761 V — [X](https://x.com/timurince11/status/2108062607051534560); @degerysn: "EYY BORSACI! UNUTMA, UNUTTURMA!" 9.553 L — [X](https://x.com/degerysn/status/2113543093488320919); @BOGA_AYI_: "Sokayım böyle norveç fonuna aldığı kağıtlara bak amk :))" 2.171 L — [X](https://x.com/BOGA_AYI_/status/2113870859064791289)
- En yüksek etkileşimli borsa gönderileri haber ve öfke içerikli (ör. @finansaljoker "16 Eylül fon krizinden bugüne kadar Borsa İstanbul'dan 6.5 trilyon TL silindi" 18.471 L, 1,24M V — *iddia, doğrulanmadı*). — [X](https://x.com/finansaljoker/status/2113266744483615136); bir küçük yatırımcının paylaşımı: "3.500.000 den 450 bin TL para kaldı… Allah belanızı versin" 9.967 L — [X](https://x.com/Muhammetaltndl/status/2101940917955367078)

### Inferences
- **Ton önerisi:** Türkiye'de borsa 2026 sonbaharında gerçek bir yara. Borsacı Paniği'nin Türkçe mizahı **gösterişçi "borsacı profil", guru ve kaçan CEO'ya** yönelmeli, kaybeden küçük yatırımcıya değil. "BATTIK BATTIK" türü kendiyle dalga geçen dil oyunun içinde (stajyerin ağzından) kullanılabilir. "İstanbul'da Bir Yerde"ye gelen "milletin travması bu" tepkisi, güncel bir travmaya fazla yakın içeriğin geri tepebileceğini gösteriyor.
- Türkçe kısa videolar için güçlü kalıplar: **Türkçe dublajlı sahte "TV haber" spotu** (GTA 6 dublaj başarısı), **"O arkadaşına gönder" / "X'ini etiketle"** çağrısı ve **yorumdan fikir toplama** (keremmdev). Türkçe yorumlarda "mobil mi / bedava mı / ne zaman çıkıyor" soruları neredeyse her videoda var. Sabitlenmiş bir yorum veya açıklamada platform/fiyat/tarih yazılmalı.
- Türk içerik üreticisi listesi (oyun öneren / indie öne çıkaran): @mrwhiteetime (TikTok, co-op önerileri), @arkadasinaat (TikTok), @va.reaa (IG/TikTok), @konsolum (IG 630K), @croxiquila, @oldgameraek, @turkyapimoyunlar, @emstr6, @ucretsizoyunrehberi (TikTok 36K), X'te @turancan0. Yorumlarda çağrılan yayıncı: **Pqueen**. "Beyler Apollo" Among Us kadrosu Türk yayıncı grubu co-op içeriğinin yerel karşılığı (sıralama videosu 485K, vidIQ) — [TikTok](https://www.tiktok.com/@osmantus640/video/7669008353456033042).

### Gaps
- BOMBANANA!'yı oynayan Türk YouTuber listesi web aramasında bulunamadı.
- Türk borsa caps/meme sayfalarının Instagram etkileşimleri taranmadı (bütçe). X verisi ağırlıklı olarak öfke/haber içerikli.
- @va.reaa'nın kim olduğu (yayıncı/hesap türü) doğrulanmadı. Yalnızca Türkçe açıklama ve metrikler var.

---

## 7. Ofis / finans / hiciv / PSX oyun klipleri: viral olanlar ve izleyici tepkileri

### Takeaway
2026'da ofis ve finans temalı oyunlar sosyal medyada güçlü: *Worming from Home* (solucan, uzaktan finans işi), *Broke Street* (Wall Street brokerleri co-op), *Low-Budget Repairs*, *Leave Work* gizlilik oyunu. **Broke Street, Borsacı Paniği'nin temasına en yakın online co-op rakip** ve TikTok yorumları onu "gamble with your friends except it's a job" diye özetliyor. PSX tarafında küçük hesapların korku klipleri yüksek görüntülenme alıyor, ama PSX + co-op komedi birleşimine ait viral bir örnek bulunamadı.

### Cited Findings
- **Broke Street** (co-op): Geliştirici @driko_dev, 22 Eyl: "we just revealed the Steam page. Wishlist Broke Street on Steam now… It is a co-op game about brokers inspired by the vibe of The Wolf of Wall…" — [X](https://x.com/driko_dev/status/2102429703667630205). TikTok tanıtımı (@thetweek_): 719,8K P, 63,2K L, 32,9K S, 16.964 K. Yorumlar: "\"Random events\"😶" 3.945 L; "how long until it's copied on roblox" 2.424 L; "Sooo gamble with your friends except its a job?" 730 L; "more friendslop" 431 L; "add cocaine" 31 L. — [TikTok](https://www.tiktok.com/@thetweek_/video/7689596530667293975). *Not:* X'te aynı adı taşıyan ilgisiz bir kripto/memecoin projesi (@BrokeStreet_RH) var — [X](https://x.com/BrokeStreet_RH/status/2105795582702850295).
- **Worming from Home:** 128 takipçili geliştiricinin çıkış tweeti "I made a remote job simulator where you're secretly a worm :) Mash the keyboard, brew coffee, message your coworkers…" 3.682 L, 144.331 V, 60 sn — [X](https://x.com/zach_northrop/status/2095897322097979524); @workhardsociety reeli "This Game Lets You Be a Worm With a Remote Finance Job" (kanca metni, vidIQ) 878.763 P, 24.181 L. Yorumlar: "Do they hire non worms?", "As somebody who works in finance, I find this interesting", "@smii7y". — [IG](https://www.instagram.com/p/Dc2Y9fOt5y7/). (Nisan'daki IndieGameJoe paylaşımı 2,87M V önceki araştırmada.)
- **Ofisten kaçma gizlilik oyunu** (Çince içerik): "💼🥷 THE REAL-LIFE OFFICE STEALTH GAME WE NEVER ASKED FOR / Imagine having one mission: LEAVE WORK ON TIME" 1.427.182 P, 64.611 L. Yorumlar: "I wanna play this game", arkadaş etiketleri ("@aananttyagi007 😂😂"). — [IG](https://www.instagram.com/p/DdbxhL_p8VJ/)
- **Low-Budget Repairs** ("The landlord special is finally a video game 💀"): 4.018.151 P (ücretli). Yorumlar multiplayer olup olmadığını soruyor: "Is it multiplayer", "Still singeplayer not multiplayer 😮‍💨". — [IG](https://www.instagram.com/p/Db8b1rURc9R/)
- **Hospital Hustle** (meslek komedisi + co-op): 514,9K P, %3,8 S/P. En beğenilen yorum "Its always games like this that arent released" 921 L. — [TikTok](https://www.tiktok.com/@iconyc.official/video/7676071597857344800)
- **"Packing a $60,000 Order"** (para paketleme simülasyonu) 133,1K (vidIQ, takipçi medyanının 55,9 katı) — [IG](https://www.instagram.com/reel/DcEvfUdob3p)
- **PSX:** @tiesgroen (387 takipçi) SKINFACE "mr potato head if it was an indie horror game" 15.574 L, 647.451 V — [X](https://x.com/tiesgroen/status/2105077107395076255) ve "stealing people's faces in my game SKINFACE" 15.100 L, 504.187 V — [X](https://x.com/tiesgroen/status/2102877378443964588). Tek cümlelik tanıdık nesne benzetmesi ve #psx #lowpoly.
- **Ofis temalı jam/korku:** @ItsPolyCube "was participating in a gamejam but lost the sauce halfway… fnaf-esq horror game - here's the progress after 3 days" 15.456 L, 452.477 V — [X](https://x.com/ItsPolyCube/status/2057552238189392031)
- X'te "office simulator" ve "stock market game" aramaları oyun dışı içerik döndürdü (finans podcastleri, Wolf of Wall Street klipleri). Finans temalı oyunlar X'te ancak küratör ya da geliştirici paylaşımıyla görünür oluyor. — [X örnek](https://x.com/Uzonna7/status/2098408094543888591)

### Inferences
- **Broke Street doğrudan konumlandırma rakibi** (Q4 2026, co-op broker ofisi, "Wolf of Wall Street" havası). Borsacı Paniği farkını üç noktada açıkça yazmalı: (1) amaç **batırmak** (ters hedef; Broke Street'te amaç kazanmak), (2) **1999 + PSX estetiği** (temiz 3D çizgi film görünümüne karşı), (3) **"sarı bölge" ritmi** (çok hızlı = polis baskını). Yorumlardaki "gamble with friends except it's a job" etiketi, finans co-op'unun kumar oyunu gibi algılanabildiğini gösteriyor. Borsacı Paniği "kumar" değil "sabotaj/soygun" çerçevesinde anlatılmalı.
- "Do they hire non worms?" ve "As somebody who works in finance…" gibi yorumlar, **beyaz yaka izleyicinin kendi işiyle bağ kurduğu** anlarda paylaşımın arttığını düşündürüyor. Borsacı Paniği klipleri "pazartesi sabahı ofis" ve "Excel'i yumrukla" gibi ofis çalışanı özdeşleşmesi kurabilir.
- Single-player ofis/simülasyon kliplerinde ilk soru hep "is it multiplayer?". Online co-op'un kendisi bir pazarlama vaadi ve klibin ilk karesinde yazılmalı ("4-PLAYER ONLINE CO-OP").

### Gaps
- PSX estetikli online co-op komedi oyununa ait viral bir klip bulunamadı. Bu, ya bir boşluk (fırsat) ya da örneklem sınırı.
- Broke Street'in Steam wishlist ve çıkış tarihi kesinleştirilmedi. Yalnızca "Q4, 2026" (TikTok açıklaması) var.

---

## 8. Sentez: ilk 1-3 sn kancası, klip süresi, açıklama stili, komik an türleri ve yorum davranışı

### Takeaway
Kazanan formül: **ilk karede tek cümlelik "you and your friends…" önerme metni + hemen ardından bir başarısızlık veya şiddet sürprizi**, ardından **15-40 sn** (tanıtım) ya da **~60 sn** (yayıncı klibi). Komik anların neredeyse tamamı **iletişim kopukluğu, sakarlık/fizik ve arkadaşı kazayla ya da kasten sabote etme** üzerine kurulu. Co-op talebi yorumlardan çok **paylaşım (S/P)**, **alıntı tweet** ve **yayıncı çağırma** yoluyla görünüyor.

### Cited Findings
**İlk 1-3 sn kancaları (gözlenen kalıplar):**
- *Önerme metni (ekran yazısı):* "IN THIS CO-OP GAME, A MAN WALKS IN WITH AN AXE IN HIS HEAD" — [TikTok](https://www.tiktok.com/@iconyc.official/video/7676071597857344800); "YOU AND YOUR FRIENDS ARE SUPPOSED TO BUILD A CABIN" — [TikTok](https://www.tiktok.com/@asterworn/video/7679204419048721697); "A co-op rally game where you drive the car and your friend calls the turns" — [IG](https://www.instagram.com/reel/DeMxE_Qil-7); "IN THIS ONLINE CO OP GAME" — [IG](https://www.instagram.com/reel/Dc03v7mJWKX); "In This New CO-OP Game, You & Your Friends Have to Look After A Demon Prince" 575K (vidIQ) — [TikTok](https://www.tiktok.com/@i.me.games/video/7691961504333057302) (vidIQ kanca analizleri).
- *Beklenti kırma:* sakin balık tutma → ilk saniyede silahla vurma (Dazed Games "It's never getting released" → ateş; friendslopgaming "Not Normal"; new_game_alert sniper ile balık 459K) — [IG](https://www.instagram.com/p/DcQ8eXNNNyj/), [IG](https://www.instagram.com/reel/DcT4x6My5Mj).
- *Başarısızlık anına doğrudan giriş + bağırış:* "WHICH ONE?", "I FORGOT HE'S BLIND", "ARE YOU SURE?" (bölünmüş ekran yayıncı klipleri) — [IG](https://www.instagram.com/p/DdZdDqeBGEx/), [IG](https://www.instagram.com/p/Dc-PWl8t8d0/), [IG](https://www.instagram.com/reel/DdpVZTkDyne) (vidIQ).
- *İlişkilendirilebilir POV / arkadaş arketipi:* "pov: Playing with your Best Friend" 4,2M (vidIQ) — [IG](https://www.instagram.com/reel/DecihTpTMtA); "THERE'S ALWAYS THAT ONE FRIEND 🤣" — [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501); "Playing co-op rally with your best friend be like…" — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438); "POV: You And The Bois Are Stranded…" — [TikTok](https://www.tiktok.com/@hellmei0/video/7676179846787075358).
- *Fiyat/değer:* "best $5 of my life" — [IG](https://www.instagram.com/p/DcsHAFhNxq_/); "THIS GAME IS LESS THAN 50¢" 3,2M (vidIQ) — [IG](https://www.instagram.com/reel/Dd7vL7Kx68k); "The New 5$ FRIENDSLOP Game Ruining Friendships" — [TikTok](https://www.tiktok.com/@furo_tv/video/7677133835418553632).
- *Rakam/haber:* "A new co-op game where you can fish with an assault rifle and dynamite outperforms the Modern Warfare 4 beta with 341K concurrent players" 1,1M (vidIQ) — [TikTok](https://www.tiktok.com/@gamesdotgg/video/7677715559533841678); "This co-op game hit 2 million wishlists in about two weeks" — [IG](https://www.instagram.com/p/DdARKUHEa-q/).
- *Meme'e bağlanma:* "TRIPLE CAUTION SAMIR" (rally meme'i) 5,0M — [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438); How to Fish ve Subnautica 2 karşılaştırması — [X](https://x.com/Zedait/status/2056917277703032886).

**Klip süresi (listelenen 37 en iyi kısa video ve tweet videosu):** medyan **34 sn** (çeyrekler 25-60 sn); 37'nin 25'i ≤ 40 sn. Tanıtım/küratör/geliştirici kliplerinin medyanı **28 sn**, yayıncı kliplerinin medyanı **~60 sn**. Uç örnekler: Dear Passengers fragmanı 109 sn (X), Burnt Peanut 175 sn (IG). — [Apify veri seti; bölüm 1 tablosu]

**Açıklama stilleri:**
- Küratör şablonu: "<Abartılı önerme cümlesi> 🎮 Ad 🗓 Tarih 👥 Single-Player or Online Co-Op 🖥 PC (Steam)" — [IG](https://www.instagram.com/p/DclooYdCCez/), [TikTok](https://www.tiktok.com/@friendslopgaming/video/7675080323855682829)
- IndieGameJoe: tek cümle + 3-5 madde + "Would you play this? It's called X." — [X](https://x.com/IndieGameJoe/status/2085060621934932295)
- Geliştirici: kısa ve sabit ("How to fish on Steam 👍", "GET IT NOW ON STEAM") ve video içinde tek satırlık bant metni — [IG](https://www.instagram.com/reel/DYmE5ZzNO5n/)
- Yayıncı: duygusal tek satır ("Bro forgot he was blind in Bombanana", "I have never said 'RED' with more confidence in my life…") ve yayıncı etiketleri — [IG](https://www.instagram.com/p/Dc-PWl8t8d0/), [TikTok](https://www.tiktok.com/@jetpacklouie/video/7681068497740270861)
- Etiketleme çağrısı: "Tag the friend who's going to ruin every delivery 👇" — [IG](https://www.instagram.com/p/DeRVHHYImmM/); Türkçe: "O arkadaşına gönder", "Ağa'nı etiketle" — [IG](https://www.instagram.com/reel/DcV4E1jo-2L), [TikTok](https://www.tiktok.com/@pes_jesse/video/7687652858480577813)

**Komik an türleri (gözlenen sıklık sırasıyla):**
1. *İletişim kopukluğu / rol kısıtı:* "ARE YOU BLIND?" (gerçekten kör), "UP NOT DOWN", renk körü maymun, "MEDIUMRIGHTINTOAJUMP" — [TikTok](https://www.tiktok.com/@raechef/video/7682385129913765142), [TikTok](https://www.tiktok.com/@monsterdavidhd/video/7682321341646687501), [TikTok](https://www.tiktok.com/@leftleftleftgame/video/7693940930629340438)
2. *Kendi takım arkadaşını sabote etme / dost ateşi:* tokat, "Bro's shooting his friends 🤣", Fish & Ships'te arkadaşı ateşe atma ("How to refuel your ship") — [TikTok](https://www.tiktok.com/@furo_tv/video/7677133835418553632), [TikTok](https://www.tiktok.com/@doublemoosegames/video/7694192223742692630)
3. *Absürt araç ve aşırılık:* balığa Uzi/dinamit, "Slimecicle Accidentally Commits Arson" 965K (vidIQ) — [IG](https://www.instagram.com/reel/DdJlK5eDefc)
4. *Fizik/ragdoll sakarlığı:* ip ile bağlı karakterlerin düşmesi (Friendly Steps), uçak kanadında durma (Dear Passengers "THEY'RE STANDING ON THE WING WHILE NOBODY IS FLYING LOL") — [IG](https://www.instagram.com/p/Dc03v7mJWKX/), [X](https://x.com/QQueenCrimson/status/2077030159031676957)
5. *Kumar/şans anı:* How to Fish çarkı ve ohnePixel, "とんでもない確率" — [IG](https://www.instagram.com/reel/DZeul9iNd6q/), [X](https://x.com/raichan_0627/status/2094119131520090300)
6. *Proximity chat / ses:* "The proximity chat makes this so much funnier" — [X](https://x.com/streamer_posts/status/2100351774226104671)

**Yorum davranışı (co-op talebi sinyalleri):**
- X: alıntı tweetle "the boys", arkadaş ve yayıncı çağırma (Onepeg 85,9K L; RDC; Squeezie). — bölüm 2 kaynakları
- IG: etiket ancak çağrı varsa yoğun (Handle With Care 8/15), yoksa 0-3/15; @smii7y etiketi tekrar ediyor. — bölüm 3 kaynakları
- TikTok: etiket yerine **paylaşım** (premise kliplerinde S/P %3-4,6) ve "Smii7y bunu oynayacak" yorumları. — bölüm 4 kaynakları
- Tüm platformlarda tekrar eden itiraz ve sorular: "friendslop / 2 gün oynanır", "aynı sanat tarzı", "Roblox'ta kopyası çıkar", "konsol/mobil?", "çıktı mı?", "oyunun adı ne?".

### Inferences
**Borsacı Paniği (online co-op Steam sürümü) için uygulanabilir sonuçlar:**
- **Klip şablonu (≤ 30 sn):** 0. sn ekran yazısı "4-PLAYER CO-OP: CRASH YOUR COMPANY'S STOCK — BUT NOT TOO FAST" ve ilk kare olarak bir arkadaşın klavyeye yumruk atması, grafiğin sert düşüşü. 3-15. sn sabotaj montajı. 15-25. sn kırmızıya geçiş ve "FINANCIAL POLICE" baskını, kapı kırılır. Son 2 sn "Borsacı Paniği on Steam 👍" ve "Tag the friend who'd crash it too fast 👇".
- **Oyun tasarımında klip üreten mekanikler (kolay inşa edilebilir):** (1) **bilgi asimetrisi**: grafiği ve sarı bölgeyi yalnızca bir oyuncu görür, diğerleri sabotaj yapar (BOMBANANA!/Left! Left! LEFT! dersi); (2) **zararsız dost ateşi**: arkadaşa dosya fırlatma, su bidonuyla ıslatma, kahve dökme; (3) **proximity chat / müfettiş yakındayken konuşmanın duyulması**; (4) **kaotik ama okunabilir sonuç ekranı** (ör. "Hisse 3 saniyede $0, Finans Polisi 12 saniyede kapıda").
- **Kanal stratejisi:** (1) haftalık 11-17 sn "added X to the office" geliştirici reelleri (Dazed modeli); (2) çıkıştan 4-8 hafta önce küratörlere ham dikey görüntü (IndieGameJoe, nexindie, friendslopgaming, gettoit); (3) demo ile Next Fest ve aynı hafta yayıncılar (global: Smii7y tipi friendslop yayıncıları; Japonya: Japon oyun medyası/VTuber; Türkiye: ikincil, Pqueen tipi yayıncılar ile mrwhiteetime ve arkadasinaat gibi öneri hesapları); (4) **$5 bandında fiyat** ("best $5 of my life" retoriği); (5) viral olunca Roblox klonu riskine karşı Steam sayfası ve demonun hazır olması.
- **Kaçınılacaklar:** gerçek kişi veya kurum göndermeleri (Dear Passengers Epstein tartışması; Türkiye'de fon krizi hassasiyeti), "AI kullanılmış" algısı (Next Fest'te "Red means 'ai content'" listesi ve "it's genAI" alıntıları), jenerik friendslop görünümü.

### Gaps
- Kanca analizleri büyük ölçüde vidIQ'nun yapay zekâ özetlerine dayanıyor. Videolar bu araştırmada tek tek izlenmedi.
- Klip süresi istatistiği seçilmiş en iyi içeriklerden hesaplandı. Başarısız (düşük izlenen) kliplerle karşılaştırmalı bir süre analizi yapılmadı.
- IG paylaşım sayısı alınamadığı için platformlar arası "arkadaşa gönderme" oranı karşılaştırılamadı.

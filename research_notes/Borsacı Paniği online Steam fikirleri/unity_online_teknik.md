# Borsacı Paniği → Online Co-op + Steam: Teknik Fizibilite, Efor ve Maliyet (Unity 6, 2026-10-26)

> Kapsam: Netcode + Steam + ses yığını seçimi, para/geliştirici-haftası maliyeti, bu kod tabanının refactor'ü, Steam yayın takvimi.
> Kod okundu (değiştirilmedi): `Assets/BorsaciPanigi/Scripts/` (Oyun.cs, Oyun.Etkilesim.cs, Oyun.Mekan.cs, Oyun.Oturma.cs, Esya.cs, Kayit.cs, Konusma.cs + grep sayımları), `README.md`, `Packages/manifest.json`.
> Fiyatlar 2026 itibarıyla resmi sayfalardan okundu; eski/doğrulanamayan veri her yerde işaretlendi.

---

## 1. Unity 6 için netcode seçenekleri (2026): 2–4 oyunculu host-client co-op

### Takeaway
Tek geliştiricili, Steam'e özel PC co-op için en ucuz ve en çok kanıtlanmış Unity-yerli yol **Netcode for GameObjects (NGO) 2.13.x + Facepunch.Steamworks + Facepunch Transport (Steam P2P/SDR)**. Bu, Lethal Company'nin yığını; ağ maliyeti oyuncu sayısından bağımsız olarak $0. **Photon Fusion 2 (Host Mode)** daha "hazır" ama CCU başına ücretli. R.E.P.O./PEAK/Content Warning'in kullandığı PUN 2 ise artık yalnızca bakım (LTS) modunda. FishNet, Mirror ve PurrNet ücretsiz ve çalışan seçenekler, yalnız Steam transport'ları daha seyrek güncelleniyor (FishNet/Mirror) ya da kütüphane genç (PurrNet).

### Cited Findings

**NGO (Netcode for GameObjects) + Unity Multiplayer Services**
- NGO etkin geliştiriliyor: v2.13.3 2026-09-21'de, **NGOv3.0.0 2026-09-21'de**, NGOv3.1.0 2026-10-05'te yayımlandı. 2.x hattı paralel olarak yama almaya devam ediyor (2.11.2 Mayıs, 2.12.0 Haziran, 2.13.0 Haziran, 2.13.1 Temmuz, 2.13.2 Ağustos 2026) — [GitHub releases](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/releases)
- **NGO 3.0.0 kırıcı değişiklik:** "Netcode for Entities (com.unity.netcode 7.0.0) is now a hard dependency, so installing Netcode for GameObjects also brings it, and its own dependencies (Entities, Burst, Collections), into the project." Editor assembly adları değişti, timing tipleri `Unity.Netcode.GameObjects.Timing` namespace'ine taşındı, bazı [Obsolete] API'ler artık derleme hatası veriyor — [NGO v3.0.0 release notes](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/releases/tag/NGOv3.0.0)
- v2.13.3 NetworkTransform düzeltmeleri: interpolasyonun yerel saat yerine sunucu saatine bakması, half-float konum hassasiyetinin ~1 mm'ye sabitlenmesi, duran nesnelerde titreme düzeltmesi — [GitHub releases](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/releases)
- 2026 tarihli bir DEV yazısı NGO 2.13.2 / Unity 6000.3'ü taban alıyor ve Multiplayer Services SDK Sessions'ın Unity 6.0 LTS ve üstünü gerektirdiğini yazıyor (ikincil kaynak) — [DEV Community](https://dev.to/gamedevtoollab/choosing-the-right-real-time-networking-stack-for-unity-in-2026-29f4)
- **Host migration:** Unity Sessions'ın hazır "data migration" desteği yalnızca Netcode for Entities için var: "The session system includes a default data migration implementation only for Netcode for Entities. If you use Netcode for GameObjects, use Distributed Authority to handle migration-related operations." Host seçimi ağla senkronize veriyi taşımıyor ("Host election doesn't migrate any network-synchronized data") — [Unity Docs: Migrate session host](https://docs.unity.com/en-us/mps-sdk/session-host-migration)
- Unity forumunda (yaklaşık 1 yıl önce) host migration'ın yalnızca Distributed Authority topolojisi ve canlı DA oturumuyla çalıştığı; adımların belirsiz olduğu yazılmış — [Unity Discussions](https://discussions.unity.com/t/doing-session-lobby-host-migration-using-netcode-for-gameobjects/1682358)
- Unity Gaming Services fiyatları (resmi sayfa, © 2026, efektif tarih yok):
  - **Relay:** ilk 50 *ortalama aylık* CCU ücretsiz; sonrası $0.16 / ek ortalama CCU. CCU başına 3 GiB bant ücretsiz (ayda en çok 150 GiB); aşım $0.09/GiB (US+EU), $0.16/GiB (Asya+Avustralya).
  - **Lobby:** bölge grubu başına ayda 10 GiB ücretsiz; sonrası aynı GiB tarifesi.
  - **Distributed Authority:** ayda 6.000 bağlantı-saati ve 100 GiB egress ücretsiz; sonrası $0.001/bağlantı-saati ve $0.09–0.16/GiB.
  - Sessions için ayrı fiyat kalemi yok.
  — [Unity Gaming Services Pricing](https://unity.com/products/gaming-services/pricing). Relay CCU'nun gün içi anlık görüntülerin ortalamasıyla hesaplandığı ve 50 CCU'nun yaklaşık 2.160.000 bağlantı-dakikası olduğu destek makalesinde yazıyor (makale "As of August 2023") — [Unity Support: How is the Relay Service Priced](https://support.unity.com/hc/en-us/articles/4410136449812-How-is-the-Relay-Service-Priced)

**Steam P2P transport'ları (NGO için)**
- Unity'nin topluluk deposunda `com.community.netcode.transport.facepunch` (v2.0.0) ve Heathen'in `com.community.netcode.transport.steamnetworkingsockets` (v1.0.1, Steamworks.NET tabanlı, P2P + client-server) paketleri var. Son commit 2026-09-08 ("Make all transports work with UTP's built-in support" — yalnız asmdef uyumluluk düzenlemesi) — [multiplayer-community-contributions/Transports](https://github.com/Unity-Technologies/multiplayer-community-contributions/tree/main/Transports)
- Facepunch Transport README'si "Uses Facepunch.Steamworks version 2.3.2" diyor. Facepunch.Steamworks'ün güncel sürümü 2.5.2 (2026-04-23), yani transport eski bir sürümü paketliyor — [Facepunch transport README](https://github.com/Unity-Technologies/multiplayer-community-contributions/tree/main/Transports/com.community.netcode.transport.facepunch); [Facepunch.Steamworks releases](https://github.com/Facepunch/Facepunch.Steamworks/releases)

**Photon Fusion 2 / PUN 2**
- Fusion üç topolojiyi ("Modes") aynı API ile destekliyor: Shared, Client Host, Dedicated Server; "Fusion is free for development." Navigasyonda Host Migration örneği ve Physics Addon 2.0/2.1 sayfaları listeleniyor — [Photon Fusion introduction](https://doc.photonengine.com/fusion/current/getting-started/fusion-introduction)
- Photon, Fusion'ı lansmanında istemci tarafı ve tam fizik tahmini, host migration ve lag compensation özellikleriyle tanıttı (pazarlama metni) — [Game Developer / Gamasutra](https://gamasutra.com/programming/photon-fusion-launches-a-new-era-of-high-end-multiplayer-game-development)
- **PUN 2 bakım modunda:** "PUN 2 is in maintenance / LTS mode. Aside from some fixes no further feature updates are planned." Yeni projelerde Fusion öneriliyor ("Fusion is recommended for all recent and new projects!") — [Photon PUN 2 docs](https://doc.photonengine.com/pun/v2/getting-started/initial-setup); LTS'ye geçiş Temmuz 2021 — [Unity Discussions PUN 2 thread](https://discussions.unity.com/t/photon-unity-networking-pun-2/453757)
- **Photon Realtime/Fusion Public Cloud fiyatları** (resmi sayfa, tarih yok):
  - 20 CCU ücretsiz (yalnız geliştirme, 60 GB/ay)
  - 100 CCU tek seferlik $95 / 12 ay (0,3 TB/ay, burst yok)
  - 500 CCU $95/ay (1,5 TB)
  - 1000 CCU $185/ay (3 TB)
  - 2000 CCU $370/ay (6 TB)
  - Aşım $0.05/GB (Avrupa/ABD), $0.10/GB (Türkiye dahil Asya vb.)
  - **Premium Cloud:** $0.29/CCU, aylık en az $580 (2.000 CCU dahil), 50.000 CCU'ya kadar otomatik ölçekleme
  - Enterprise için satışla görüşülüyor.
  — [Photon Pricing](https://www.photonengine.com/pricing)
- Çelişki: Aynı sayfanın arama motorundaki başka bir kopyasında daha düşük rakamlar görünüyor (100 CCU $45, 2000 CCU $170, Premium $0.14/CCU, $280 minimum). Photon dokümanı, ticari Fusion/Quantum için 100 CCU'nun ücretsiz olduğunu söylüyor; üçüncü taraf bir blog da "1 launch app up to 100 CCU $0" yazıyor. Canlı sayfada okunan rakamlar yukarıdakiler — [Photon docs pricing](https://doc.photonengine.com/photon/v1/pricing); [Supercraft blog (3. taraf)](https://crux.supercraft.host/blog/photon-fusion-pricing-2026/)
- Fusion Plus paketi (Asset Store): ücretli 100 CCU + ücretsiz 100 CCU = 200 CCU, 1 yıl $95 — [Photon blog](https://blog.photonengine.com/?p=5965)

**FishNet, Mirror, PurrNet**
- **FishNet:** aktif (4.7.4, 2026-10-16). Kişisel ve ticari kullanımda ücret yok; Steam/EOS/Unity Relay gibi transport'lar ücretsiz eklenti. Pro'ya özel özellikler: lag compensation, otomatik code stripping, network LOD, Yak transport — [FishNet GitHub](https://github.com/FirstGearGames/FishNet); [FishNet Pro docs](https://fish-networking.gitbook.io/docs/overview/readme/pro-projects-and-support)
- **FishySteamworks** ("FizzySteamworks reformed"; Windows/macOS/Linux): son sürüm 4.1.1, 2024-08-26 — [FishySteamworks GitHub](https://github.com/FirstGearGames/FishySteamworks); [FishNet docs](https://fish-networking.gitbook.io/docs/fishnet-building-blocks/transports/fishysteamworks)
- **Mirror:** aktif, MIT lisanslı (v96.11.3, 2026-09-17) — [Mirror GitHub](https://github.com/MirrorNetworking/Mirror). **FizzySteamworks:** son sürüm 6.0.1, 2024-12-23 — [FizzySteamworks GitHub](https://github.com/Chykary/FizzySteamworks)
- Bir karşılaştırma yazısı Mirror'ı 2–16 oyunculu ve geliştirme hızının bant optimizasyonundan önemli olduğu oyunlar için uygun buluyor. Aynı yazıya göre Mirror'ın prediction desteği basit, FishNet'inki olgun — [Oceanview Games](https://oceanviewgames.co.uk/blog/posts/cross-platform-multiplayer-networking-unity)
- **PurrNet:** MIT, ücretli/pro katmanı yok. Transport'lar: UDP, WebSockets, Steam (Steamworks.NET), Local ve Composite. Repo çok aktif (v1.25.0-beta.13, 2026-10-24), ama ~700 yıldızla ekosistemi küçük — [PurrNet site](https://purrnet.dev/); [Transports](https://purrnet.dev/docs/systems-and-modules/transports); [GitHub](https://github.com/PurrNet/PurrNet)
- Unity forumundaki "NGO vs Mirror vs FishNet hangisi hızlı co-op için" başlığının sonucu: hepsi çalışır; tek geliştirici için destek ve erişilebilirlik belirleyici — [Unity Discussions](https://discussions.unity.com/t/so-what-is-the-difference-between-netcode-for-gameobjects-mirror-and-fishnet-which-one-is-better-for-fast-co-op/1678432)

### Inferences

**Karar tablosu (2–4 oyuncu, host-client, Steam-only PC)**

| Yığın | Lisans/araç | Ağ maliyeti 1k / 10k / 100k CCU (aylık) | Öğrenme | Host migration | 2026 olgunluk |
|---|---|---|---|---|---|
| **NGO 2.13 + Facepunch Transport + Steam SDR** (önerilen) | Ücretsiz | **$0 / $0 / $0** (Steam relay; Valve sayfasında ücret yok) | Orta; Unity resmi dokümanı + Multiplayer Play Mode | Yok (host çıkınca oturum biter) | Yüksek (Lethal Company); transport topluluk bakımlı |
| NGO + Unity Relay/Sessions | Ücretsiz | Hesap (ort. CCU): ≈$152 / ≈$1.592 / ≈$15.992 + bant aşımı | Orta | NGO için yalnız Distributed Authority ile | Yüksek |
| NGO + Distributed Authority | Ücretsiz | Hesap (CCU×730 saat): ≈$724 / ≈$7.294 / ≈$72.994 + egress | Orta-yüksek (sahiplik modeli farklı) | Var | Orta |
| Photon Fusion 2 Host Mode | Ücretsiz SDK | $185 / ≈$2.900 (Premium $0.29) / ≈$29.000 ya da Enterprise. Photon Voice ayrı app olduğu için ses de Photon'daysa yaklaşık 2 katı | Düşük-orta; çok örnek | Var (örnek mevcut) | Yüksek |
| Photon PUN 2 | Ücretsiz SDK | Fusion ile aynı plan tablosu | Düşük | Master client devri | **LTS/bakım, yeni projede önerilmiyor** |
| FishNet + FishySteamworks | Ücretsiz (Pro opsiyonel) | $0 / $0 / $0 | Orta | Yok (yerleşik değil) | FishNet yüksek, transport 2024'te durmuş |
| Mirror + FizzySteamworks | MIT | $0 / $0 / $0 | Düşük-orta; çok eğitim içeriği var | Yok | Mirror yüksek, transport 2024 sonu |
| PurrNet + Steam transport | MIT | $0 / $0 / $0 | Düşük-orta | Belirtilmemiş | Genç, beta sürümler |

- Yukarıdaki Unity Relay ve Distributed Authority rakamları resmi birim fiyatlardan **benim hesaplarım**: Relay için (CCU−50)×$0.16, DA için CCU×730 saat×$0.001. Bant tahmini dahil değil. Bir CCU sürekli 5 KB/s kullanırsa ayda ≈13 GB eder; 1k ortalama CCU'da bu ≈13 TB, yani 150 GiB'tan sonrası $0.09/GiB'tan ≈$1.150/ay ek bant ücreti (varsayım). Photon rakamları *peak* CCU, Unity Relay *ortalama* CCU üzerinden; ikisi doğrudan karşılaştırılamaz.
- Bölümler 180 sn sürüyor (`Ayarlar.sure = 180f`, Oyun.cs). Oturum bu kadar kısa olunca host migration gereksiz: host düşerse herkes menüye döner. Bu, Steam P2P + NGO'yu (host migration yok) kabul edilebilir kılıyor.
- **NGO 3.x mi 2.13.x mi?** 3.0 Entities/Burst/Collections bağımlılığı getiriyor. Code-built, küçük bir projede gereksiz yük ve yeni sürüm riski demek. Öneri: **NGO 2.13.x** ile başla (Unity 6000.6 ile uyumu Package Manager'da doğrulanmalı); gerekirse sonra 3.x'e geç.
- Photon'un tek gerçek avantajı hazır bulut odaları ve dokümanlı fizik/host migration. Ama R.E.P.O. bile fizik senkronunu "a lot of work and customization" ile çözmüş (bkz. Soru 3). Bu oyunun fiziği basit (fırlat-düş), o yüzden Photon'a ödenen para bu proje için zor kendini amorti eder.
- Steam P2P ve Steam lobileri yalnız Steam kullanıcıları arasında çalışır. itch.io'daki ücretsiz sürüm online olmayacaksa sorun yok; itch'te de online istenirse Unity Relay/Sessions (ücretsiz 50 ort. CCU) ikinci bir transport olarak eklenebilir. NGO transport değiştirmeye izin veriyor.

### Gaps
- Photon fiyat sayfasının iki farklı sürümü görüldü. Hangisinin bölgesel ya da güncel olduğu doğrulanamadı; ticari Fusion için "100 CCU ücretsiz" iddiası da çelişkili.
- Steam Datagram Relay'in ücretsiz olduğu Valve sayfasında açıkça yazmıyor (ücretten hiç bahsedilmiyor). Yaygın kabul bu yönde ama birincil kaynakta "free" ibaresi bulunamadı.
- NGO 3.x'in minimum Unity sürümü ve 2.x hattının ne kadar süre yama alacağı resmi olarak bulunamadı.
- PurrNet ve FishNet için Steam'de yayınlanmış büyük bir 2025–2026 co-op hit örneği (Schedule I dışında) doğrulanamadı.

---

## 2. Steam entegrasyonu: Steamworks.NET vs Facepunch.Steamworks, lobiler, SDR, Playtest, demo, Remote Play Together

### Takeaway
Steam tarafı neredeyse ücretsiz ve hazır: lobiler, davet ve arkadaş listesinden "Join Game", SDR üzerinden IP gizleyen P2P, Playtest ve demo app'leri ek ücret istemiyor. NGO + Facepunch Transport kullanılacaksa **Facepunch.Steamworks**, PurrNet ya da Heathen transport kullanılacaksa **Steamworks.NET** doğal seçim. **Remote Play Together bu oyunu bedavaya online yapmaz:** yerel çok oyunculu (split-screen/aynı ekran) bir oyun gerektirir, bu oyun ise tek kameralı ve tek girişli.

### Cited Findings
- **Steamworks.NET**, C++ API'nin birebir sarmalayıcısı olmayı hedefliyor; **Facepunch.Steamworks** ise API'nin C# tarzında yeniden yorumu — [Facepunch.Steamworks wiki](https://wiki.facepunch.com/steamworks/~diff:522319)
- İkisi de 2026'da bakımda. Steamworks.NET son sürüm 2025.164.1 (2026-08-02), Facepunch.Steamworks son sürüm 2.5.2 (2026-04-23, repo 2026-10-13'te güncellenmiş); ikisi de MIT — [Steamworks.NET GitHub](https://github.com/rlabrecque/Steamworks.NET); [Facepunch.Steamworks GitHub](https://github.com/Facepunch/Facepunch.Steamworks)
- **Steam lobileri:** Steam sunucularında yaşayan, sohbet odası benzeri varlıklar; "A single lobby can have up to 250 users". Lobi verisini yalnız sahibi yazar. `ActivateGameOverlayInviteDialog` overlay'de davet penceresi açar. Davete tıklanınca oyun `+connect_lobby <id>` ile başlar; oyun açıksa `GameLobbyJoinRequested_t` callback'i gelir. Arkadaşların bulunduğu lobiler friends API'siyle görülebiliyor — [Steamworks: Matchmaking & Lobbies](https://partner.steamgames.com/doc/features/multiplayer/matchmaking)
- **Steam Datagram Relay (SDR):** "Relaying the traffic protects your servers and players from DoS attack, because IP addresses are never revealed." Steam'de P2P için ek iş gerekmiyor: `CreateListenSocketP2P` / `ConnectP2P` çağrılarından sonra "Steam will take care of everything else." API'ler `ISteamNetworkingSockets` ve `ISteamNetworkingMessages`. Açık kaynak GameNetworkingSockets relay ağına erişemiyor — [Steamworks: Steam Datagram Relay](https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay)
- **Steam Playtest:** ana oyuna bağlı ücretsiz, ayrı bir App ID; kendi mağaza sayfası yok, kayıt ana oyunun sayfasında yapılıyor. Erişim sınırlı (rastgele seçilen gruplar) ya da açık verilebiliyor. Playtest'e katılan oyuncu ana oyuna inceleme yazamıyor; wishlist'e etkisi yok. Ücret almak ve key satmak yasak — [Steamworks: Playtest](https://partner.steamgames.com/doc/features/playtest)
- **Demo:** "Demos are a separate App ID that is associated with your full game's App ID." Ayrı mağaza sayfası isteğe bağlı; ayrı sayfa açılırsa fragman ve en az 5 demoya özel ekran görüntüsü gerekiyor. Demo için ücretten bahsedilmiyor. **"Steam currently doesn't support multiplayer matchmaking between the full game and the demo."** Demo wishlist bildirimi, ilk yayından sonraki 14 gün içinde yalnız bir kez gönderilebiliyor — [Steamworks: Demos](https://partner.steamgames.com/doc/store/application/demos)
- **Remote Play Together:** "Only the host needs to own and install the game, while additional players connect through Steam Remote Play streaming technology." Local Multiplayer, Local Co-op ya da Shared/Split Screen olarak işaretli oyunlarda otomatik açılıyor; `ISteamRemotePlay::BSendRemotePlayTogetherInvite` ile oyun içi davet eklenebiliyor — [Steamworks: Remote Play](https://partner.steamgames.com/doc/features/remoteplay). Oyuncu sayısı: "up to four players — or even more with fast connections" — [Steam Remote Play](https://store.steampowered.com/remoteplay)
- RPT'de misafirin klavye+faresi ana makineye "takılmış" gibi davranıyor; iki kişinin aynı anda klavye-fare ile oynaması mümkün değil, misafirlerin genelde gamepad kullanması gerekiyor. Bu bilgi resmi değil, Steam forumlarındaki anekdotlardan (2019–2021) — [Steam Remote Play grup tartışması](https://steamcommunity.com/groups/homestream/discussions/0/1660069015239040107)

### Inferences
- **Remote Play Together = sıfır netcode ama bu oyunda bedava değil.** Önce split-screen yerel co-op gerekiyor: 2–4 kamera ve düşük çözünürlüklü RT (Oyun.Cizim.cs tek `anaKamera` + `tutKamera` kurgusunda), cihaz başına giriş (kod `Input.GetAxisRaw` / `KeyCode` ile eski Input Manager'ı kullanıyor; Input System + PlayerInput'a geçmek şart), oyuncu başına HUD. Ayrıca FPS'te gamepad nişanı ve PSX düşük çözünürlüklü ekranın bölünmesi okunabilirliği düşürür. Tahminim: 3–5 hafta, yani netcode dikey kesitine yakın bir efor; üstelik akış kalitesi host'un upload'una bağlı. **Ana yol olarak önerilmez.** Online co-op bittikten sonra "bonus" bile değil, çünkü split-screen ayrı bir iş.
- Lobi akışı (öneri): Host `CreateLobbyAsync(4)` çağırır, lobi verisine host SteamID'yi ve bölüm no'yu yazar; arkadaş Steam overlay'den davet edilir ya da "Join Game" ile katılır; istemci lobiye girince Facepunch Transport host SteamID'ye bağlanır ve NGO `StartClient` çalışır. Ayrıca rich presence ile arkadaş listesinde "Borsacı Paniği – İflas Holding, 2/4" gösterilir.
- Demo ile tam oyun arasında eşleşme yok. Bu yüzden Next Fest demosu kendi içinde co-op olmalı (demo sahipleri birbirini davet eder).
- Playtest, wishlist ve incelemelere dokunmadan Next Fest öncesinde online kodu stres-test etmek için ideal ve bedava.

### Gaps
- Steam lobi tipleri (private/friends-only/public/invisible) ve rich presence "connect" anahtarı bu sayfada bulunamadı; ayrı Steamworks sayfalarında olmalı.
- Remote Play Together'da misafir girişine dair resmi Valve açıklaması bulunamadı (yalnız forum anekdotları).

---

## 3. Son hitler hangi yığını kullandı?

### Takeaway
Doğrulanabilen örüntü şöyle: **Lethal Company → NGO + Facepunch Transport (Steam)**; **R.E.P.O., PEAK, Content Warning → Photon PUN (2) + Photon Voice**; **Schedule I → FishNet**; **Supermarket Together → Mirror + Steamworks**. 2026 hitleri BOMBANANA! ve How to Fish'in netcode'u kamuya açık kaynakta bulunamadı. Hepsi küçük ekipler; düşük fiyat ($7.99 bandı), arkadaşla oynanan "friendslop" co-op.

### Cited Findings
- **Lethal Company:** Oyunun Managed klasöründe `Unity.Netcode.Runtime` ve `Unity.Netcode.Components` DLL'leri ile NGO için bir Facepunch transport kütüphanesi listeleniyor (kurulum dosyası listesi, dosya seviyesinde kanıt) — [Advanced Uninstaller listing](https://www.advanceduninstaller.com/Lethal-Company-dc631c712e06f0c9f0f2575d05def46d-application.htm). Modlama wikisi modların NGO ile RPC/NetworkVariable kullandığını, olay tipi veri için RPC'yi önerdiğini anlatıyor — [lethal.wiki Networking](https://lethal.wiki/dev/advanced/networking). Unity forumunda NGO kullanan en bilinen ticari oyun olarak anılıyor — [Unity Discussions](https://discussions.unity.com/t/are-there-any-released-e-g-published-on-steam-games-that-use-netcode-for-gameobjects/937832); [unbaked.games](https://unbaked.games/games/lethal-company/)
- **R.E.P.O. (semiwork):** Photon'un vaka yazısına göre (2025-04-15) PUN, Landfall'un tavsiyesiyle seçilmiş; "Another important part for the game is Photon Voice". Ekibin daha önce hiç multiplayer deneyimi yokmuş ("this was a breeze to get set up"). Fizik zor olmuş: PUN "is not providing much for dealing with multiplayer physics out-of-the-box", "Making all the physics feel smooth for clients was something we struggled with for a long time". Ekibin tavsiyesi: "Next time, we would recommend using Fusion though." Oyun Mart'ta ~8,7 milyon kopya sattı (vendor iddiası) — [Photon blog: R.E.P.O.](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/). Tek oyunculu bir prototip olarak başlamış — [Wikipedia R.E.P.O.](https://en.wikipedia.org/wiki/R.E.P.O.)
- R.E.P.O. geliştiricileri 6 oyuncu sınırını aşan modların sunucu trafiğini azaltmasını istedi; Content Warning'in de lobi büyüten modları kapatmak zorunda kaldığı aktarılıyor — [Yahoo/Tech](https://tech.yahoo.com/gaming/articles/repo-devs-gently-ask-modders-155324423.html)
- **PEAK (Aggro Crab + Landfall):** topluluk projesi PeakRelay "PEAK uses Photon PUN2" diyor ve yalnız PUN2'nin altındaki transport'u değiştiriyor — [PeakRelay GitHub](https://github.com/PingHugger/PeakRelay). Steam sayfasına göre arkadaşla, davetle ve en çok 4 kişi oynanıyor — [PEAK Steam](https://store.steampowered.com/app/3527290/PEAK/)
- **Content Warning (Landfall):** "Self Sufficient" modunun sayfası, Photon'un Landfall'un "Pun/Voice server instances" maçlarını 4 kişiyle sınırladığını yazıyor; mod oyuncunun kendi Photon AppID'sini kullanmasını sağlıyor — [Thunderstore: Self Sufficient](https://thunderstore.io/c/content-warning/p/Computery/Self_Sufficient/); geliştiricinin "relayed P2P" açıklaması tartışmada aktarılıyor — [Steam tartışması](https://steamcommunity.com/app/2881650/discussions/0/4361247820935439912)
- **Schedule I:** açık kaynak mod depoları oyunun FishNet `NetworkObject`'lerini kullanıyor; S1Atlas oyunun assembly'leriyle birlikte `FishNet.Runtime`'ı indeksliyor — [S1API PR #338](https://github.com/ifBars/S1API/pull/338); [S1Atlas PR #104](https://github.com/madjagstudios/S1Atlas/pull/104); [ScheduleOne-Polyfill PR #164](https://github.com/DooDesch-Mods/ScheduleOne-Polyfill/pull/164). Bir dedicated server modu FishNet'in Tugboat transport'unu kullanıyor — [Nexus Mods](https://www.nexusmods.com/schedule1/mods/1753)
- **Supermarket Together:** BepInEx mod README'si: "The plugin references the game's managed assemblies (`Assembly-CSharp`, `Mirror`, `UnityEngine.*`, `PlayMaker`, Steamworks)" — [supermarket-together-cheat-menu](https://github.com/beekamai/supermarket-together-cheat-menu)
- **BOMBANANA! (Lefto Studio):** 3 oyunculu online co-op bomba imha oyunu (kör/sağır/dilsiz maymun), Windows + macOS, 2 Eylül 2026'da çıktı, basın bültenine göre $7.99 — [Steam](https://store.steampowered.com/app/4656000/BOMBANANA/); [PressEngine](https://app.pressengine.net/newsdesk/markallen/stories/chaotic-co-op-bomb-defusal-game-bombanana-blasts-onto-steam)
- **How to Fish (Dazed Games, 2 kişilik İsveç stüdyosu):** 20 Ağustos 2026, $7.99, 1–4 oyuncu (1.0.4 yamasıyla 8). 12.000+ inceleme, "Very Positive"; Evil Landfall yatırımı var — [Steam](https://store.steampowered.com/app/4001890/How_to_Fish/); [GamingOnLinux](https://www.gamingonlinux.com/2026/08/how-to-fish-is-another-brilliantly-funny-online-co-op-game/)

### Inferences
- Photon'u seçenlerin ortak noktası hızlı kurulum ve Landfall çevresinin tavsiyesi. NGO+Steam'i seçen Lethal Company ise tek geliştiricili bir hit. İkisi de bu ölçekte bir ekip için kanıtlanmış yollar.
- Fiyat bandı: 2026'nın viral co-op'ları $7.99'da. Borsacı Paniği'nin içerik miktarı (4 bölüm) da bu bandı işaret ediyor.
- How to Fish'in Evil Landfall bağlantısı Photon kullandığını düşündürüyor ama bu yalnızca tahmin.

### Gaps
- **Lethal Company'nin ses sistemi** (Dissonance olduğu modlama topluluğunda yaygın biliniyor) bu araştırmada birincil ya da dosya düzeyinde bir kaynakla doğrulanamadı.
- BOMBANANA! ve How to Fish'in netcode, ses ve Steam kütüphaneleri hiçbir kaynakta bulunamadı.
- R.E.P.O.'nun hangi PUN sürümünü kullandığı ve fizik çözümünün detayı açıklanmamış.

---

## 4. Proximity (yakınlık) ses sohbeti seçenekleri

### Takeaway
Dört seçenek var. **(1) Ses yok, Discord'a bırak** (dikey kesit için doğru başlangıç). **(2) Dissonance** (~$100–110 tek seferlik, mevcut netcode/Steam P2P üzerinden, CCU ücreti yok). **(3) Vivox** (5.000 PCU'ya kadar ücretsiz; aşınca 5.000'lik blok başına $2.000/ay; viral olursa pahalı). **(4) Steam Voice API** (ücretsiz ama yalnız yakalama + sıkıştırma; iletim ve 3D çalma oyunun işi). Bu proje için önerim: önce Discord, sonra **Dissonance** ya da maliyetsiz isteniyorsa Steam Voice + NGO ile kendi proximity katmanı.

### Cited Findings
- **Vivox fiyatı** (UGS resmi sayfa): 5.000 PCU'ya kadar ücretsiz. 5.000 PCU'luk blok başına aşım: 5.001–50.000 PCU için $2.000, 50.001–100.000 için $1.500, 100.001–200.000 için $1.250, 200.001 üstü $1.000. Safe Text 5.000 MAU'ya kadar ücretsiz, sonra $0.05/kullanıcı — [Unity Gaming Services Pricing](https://unity.com/products/gaming-services/pricing). Faturalama ay içindeki en yüksek eşzamanlı oturum sayısına göre; Unity "subject to change" diyor (Kasım 2024 tarihli) — [Unity Support](https://support.unity.com/hc/en-us/articles/31045802890260)
- Bir forum kullanıcısına göre ücretsiz 5.000 PCU tüm Vivox uygulamalarının toplamı — [Unity Discussions](https://discussions.unity.com/t/vivox-safe-chat-pricing-seems-excessive-for-f2p-games/1537045). Temmuz 2026 tarihli bir 3. taraf karşılaştırma, kullanımı sınırlayacak yerleşik bir tavan olmadığını yazıyor — [fiveminutes.io](https://fiveminutes.io/articles/fiveminute-chat-vs-vivox)
- Vivox v16+ API'si: `VivoxService.Instance`; sıra UGS Core → Authentication → Vivox init → login. Konumsal kanal için `JoinPositionalChannelAsync(name, ChatCapability, Channel3DProperties)`; kanal başına en çok 200 katılımcı — yerel `unity:setup-vivox-voice-chat` skill'i (SKILL.md)
- **Dissonance Voice Chat** (Placeholder Software): Asset Store'da koltuk başına $100 ya da $110 görünüyor (iki önbellek). Sürüm 9.0.8 (Ekim 2025). Ağ entegrasyonları ücretsiz ek paketler — [Asset Store: Dissonance](https://assetstore.unity.com/packages/tools/audio/dissonance-voice-chat-70078). Steamworks.NET P2P, Mirror, Photon Fusion ve PUN için hızlı başlangıç rehberleri var — [Dissonance docs: Steamworks.NET P2P](https://dissonance.readthedocs.io/en/latest/Basics/Quick-Start-Steamworks.Net-P2P.html)
- **Photon Voice 2:** Asset Store'da ücretsiz, Photon Cloud'da 20 CCU'ya kadar barındırma dahil — [Asset Store: Photon Voice 2](https://assetstore.unity.com/packages/tools/audio/photon-voice-2-130518). Photon personeli (tarihsiz forum yanıtı): Voice, Realtime ve PUN aynı plan ve fiyatlara sahip; her AppID kendi planını ister; tek AppID paylaşılırsa CCU iki kez sayılır — [Photon forum](https://forum.photonengine.com/discussion/comment/44723/); [Photon forum](https://forum.photonengine.com/discussion/comment/34671/)
- **Steam Voice API:** `StartVoiceRecording`/`GetVoice` ile sıkıştırılmış ses verisi alınır, karşı tarafta `DecompressVoice` ile açılır. "The Steam Voice API does not provide the means of doing so directly": iletimi oyun yapar. 4'ten fazla oyuncuda always-on önerilmiyor. Ücret ve konumsal ses hakkında bilgi yok — [Steamworks: Steam Voice](https://partner.steamgames.com/doc/features/voice)
- R.E.P.O. ses için Photon Voice kullanıyor — [Photon blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/); Content Warning'de PUN/Voice instance'ları — [Thunderstore](https://thunderstore.io/c/content-warning/p/Computery/Self_Sufficient/)

### Inferences
- **Vivox maliyet hesabı** (resmi blok fiyatlarından benim hesabım): 1k PCU $0; 10k PCU ≈$2.000/ay; 100k PCU ≈ 9×$2.000 + 10×$1.500 = **≈$33.000/ay**. Viral bir başarıda (R.E.P.O. yüz binlerce CCU'ya çıktı) bu kalem tehlikeli. Tavan olmadığı için fatura öngörülemez. Ayrıca Vivox, Steam'e ek olarak UGS kimlik doğrulaması ister.
- **Dissonance** tek seferlik ücret ve kendi Steam P2P bandı demek; ölçek maliyeti $0. Ses paketleri host üzerinden gidiyorsa host'un upload'u 3 kişinin sesini taşır. 4 oyunculu bir oyunda bu kabul edilebilir (varsayım; Dissonance bant rakamı bulunamadı).
- **Steam Voice + kendi katmanı:** her oyuncunun avatarında bir 3D `AudioSource`, NGO custom message ile ses paketleri ve mesafe zayıflaması Unity'nin 3D ses eğrisiyle. Ücretsiz, ama 1–2 hafta ek iş ve jitter-buffer gibi kenar durumlar demek. Dissonance bunları hazır çözüyor.
- Oyun için proximity sesin değeri yüksek: müfettiş yaklaşırken fısıldamak, "buzlu cam" gerilimi, hain modunda yalan söylemek. Yine de dikey kesitte ertelenebilir.

### Gaps
- Vivox'un 2026'da değişen bir fiyat ya da şartı olup olmadığı (destek sayfası Kasım 2024 tarihli). Ayrıca blok fiyatının ilk ücretsiz 5.000'i içerip içermediği sayfada net değil.
- Dissonance'ın güncel kesin fiyatı ($100 mü $110 mu) ve gecikme/bant rakamları.
- Steam Voice'un kullandığı codec ve bant gereksinimi belgelenmemiş.

---

## 5. Fizik nesneleri, ortak ekonomi, host'ta AI, late join, reconnect, tuzaklar ve test

### Takeaway
Doğru model **host-authoritative**: borsa, olaylar, müfettiş ve eşya fiziği yalnız host'ta çalışır. İstemciler girdi ve etkileşim isteği gönderir, sonuçları alır. Fırlatılan eşyalar için NGO'nun `NetworkRigidbody`'si yeterli (otorite dışındaki kopyalar kinematik). "Elde tutma" için fiziği kapatıp eşyayı tutanın avatarına bağlamak, NGO dokümanındaki `AttachableBehaviour` örneğine göre en basit yol. Test: Unity 6.3+ **Multiplayer Play Mode 3.0** (4 editor oyuncusu + 4 yerel build) ve iki ayrı Steam hesabı.

### Cited Findings
- NGO fiziği: "uses the kinematic feature of Unity's Rigidbody... to dictate who has physics authority"; "Non-authority instances are kinematic and synchronize the motion of the authority's non-kinematic body"; varsayılan server-authoritative ("the physics simulation only runs on the server") — [NGO 2.7 Physics](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.7/manual/advanced-topics/physics.html)
- Elde tutma ve parenting: "Since PhysX has no concept of local space, it can be difficult to synchronize two Rigidbodies." İki yol var: Joint ("the more complicated option") ve AttachableBehaviour ("generally produces faster and more consistent results"). Örnek pickup akışı hızları sıfırlıyor, bağlıyken yerçekimini kapatıyor ve fırlatmada impulse uyguluyor. Tuzaklar: gelen mesajlar `EarlyUpdate`'te işlenir (FixedUpdate'ten önce); bırakınca yeniden alma tetiklenebilir (`SameOwnerDelay`); bırakılan eşyada hız kalıntısı; kütlenin oyuncuya eklenmesi. Gecikme için özel interpolatörlü NetworkTransform ve Network Simulator ile yapay gecikmede test öneriliyor — [NGO 2.7 Physics](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.7/manual/advanced-topics/physics.html)
- Eski NGO dokümanı: istemcilerde ağlı Rigidbody'ler arası çarpışma olayları tetiklenmiyor (trigger'lar tetikleniyor); çarpışma önemliyse sunucudan RPC ile oyun olayı gönderilmesi öneriliyor — [NGO 2.0 physics (mp-docs)](https://mp-docs.dl.it.unity3d.com/netcode/2.0.0/advanced-topics/physics)
- Unity forumunda "players picking up objects is much harder than it should be" başlığı parenting kısıtlarını anlatıyor; başka bir yanıt etkileşen istemciye hızlı sahiplik geçişi için NetworkObject'i "Transferable" yapmayı öneriyor (Distributed Authority bağlamında) — [Unity forum](https://forum.unity.com/threads/players-picking-up-objects-is-much-harder-than-it-should-be.1343492/)
- R.E.P.O. ekibi istemcilerde fiziği pürüzsüz hissettirmekle "for a long time" uğraştı — [Photon blog](https://blog.photonengine.com/r-e-p-o-multiplayer-success-powered-by-photon/)
- **Multiplayer Play Mode 3.0:** Unity 6.3 LTS ve üstü, Windows/Mac. En çok 4 editor oyuncusu (ana + 3 sanal) ve ek olarak 4'e kadar yerel build. Sanal oyuncular hafif: GameObject oluşturamaz, Package Manager'a erişemez — [MPPM 3.0 docs](https://docs.unity3d.com/Packages/com.unity.multiplayer.playmode@3.0/manual/index.html)
- **ParrelSync:** son sürüm 1.5.3 (2024-06-16), repo en son 2026-06'da güncellenmiş — [ParrelSync GitHub](https://github.com/VeriorPies/ParrelSync)
- Steam bağlantısını test etmek için iki Steam hesabı gerekiyor (PurrNet Steam rehberi) — [PurrNet: connect with Steam](https://purrnet.dev/docs/guides/steam-setup/connect-with-steam)
- Unity Sessions `ReconnectAsync`, host migration kancaları ve relay/direct seçenekleri sunuyor — yerel `unity:setup-multiplayer-services` skill'i (implementation-fit.md)

### Inferences (bu oyun için somut tasarım)
- **Paylaşılan ekonomi (fiyat):** `OyunDurumu`'nun ağa açık kısmı (fiyat, m, odul, gecen, alarm, alarmSayac, durdurma, devreHak, gFiyat, gHiz, supheler, elektrik, sikisik, telefonCaliyor, modemKopuk, kesintiKalan, pc[], raflar[], mufettis.faz/konum…) host'ta bir `INetworkSerializable` snapshot'a doldurulur, 10–20 Hz'te gönderilir (ya da NetworkVariable'lar). İstemci bunu **yerel `oyun` nesnesine yazar**. Böylece `Hud.Guncelle(oyun, …)`, `Ekranlar.Guncelle(oyun, …)` ve siren/zil/uğultu gibi duruma bağlı sesler büyük ölçüde değişmeden çalışır ("durum aynası" yaklaşımı). Fiyat yavaş değişen bir skaler, bant derdi yok.
- **Anlık olaylar** (altyazı, bildirim, tek seferlik ses, parçacık, TV jingle, müfettiş repliği) host'tan tek bir `OlayClientRpc(OlayTur, int param, Vector3 konum)` ile yayınlanır. Rastgele seçilen metinler (`Sec(Bolum.pcMansetleri)`) host'ta seçilip **indeks** olarak gönderilir.
- **Etkileşimler:** `Sabit` nesneleri `SahneyiBagla`'da deterministik sırayla kuruluyor. İstemci `EtkilesimServerRpc(sabitIndeks, tur:E/Tık)` gönderir, host mevcut `sabit.e()` / `sabit.tik()` closure'ını çalıştırır. Kişiye özel geri bildirim ("Elektrik yok. Önce şartel.") yalnız o istemciye hedefli RPC ile gider.
- **Fırlatılan damacana/dosya:** host-authoritative `NetworkRigidbody` kullanılır. Fırlatma `FirlatServerRpc(bakışYönü)` ile istenir, host `Serbest()` + hız uygular. Fırlatan, RTT kadar gecikme görür. Co-op'ta 50–100 ms kabul edilebilir; rahatsız ederse yalnız fırlatanda kozmetik "hayalet" eşya gösterilebilir (tahmin). `Esya.OnTriggerStay/OnTriggerEnter/OnCollisionEnter` içindeki `OgutucuyeAt` ve `DamacanaPatlat` çağrıları **yalnız `IsServer`'da** çalışmalı; istemcide çarpışma olayı gelmeyebilir.
- **Elde tutma:** host eşyayı kinematik yapar ve `tutan = clientId` NetworkVariable'ını yazar. Tutan istemci eşyayı kendi `tutKamera` katmanında (mevcut kod), diğerleri tutanın avatarının elinde görür. Bu, fiziği bağlamaktan çok daha basit.
- **AI müfettiş (host'ta):** `DevriyeGuncelle` zaten durum makinesi + BFS. Ağ için yapılacaklar: `mf.konum`/dönüş için NetworkTransform (ya da snapshot), görüş kontrolü `kamGoz` yerine **tüm oyuncuların göz noktaları** üzerinden döngü, "takip" modunda en yakın oyuncu, `oturuyor` ve `karanliktaYakalandi` oyuncu başına. Yürüme animasyonu (`MufettisYuruyus`) her istemcide konum değişiminden yerel olarak türetilebilir.
- **Late join:** Dikey kesitte yalnız lobide (bölüm başlamadan) katılım. 180 sn'lik bölüm ortasında katılım gereksiz; bölüm sonunda "sonraki bölüm" ekranında katılım açılır. NGO, katılan istemciye spawn'lı nesneleri ve NetworkVariable'ları otomatik senkronize eder; snapshot yaklaşımında ilk snapshot yeterli.
- **Reconnect:** Steam P2P + NGO'da host düşerse oturum biter; istemci düşerse lobiye geri katılır, bir sonraki bölümde oyuna girer. Kısa bölümler bunu kabul edilebilir kılıyor.
- **İlk kez multiplayer yapanların tipik tuzakları** (genel deneyim, kısmen kaynaklı):
  - `Time.timeScale` ile duraklatma; online'da dünya durdurulamaz.
  - İstemcide `Random` ile simülasyon yürütmek (sonuçlar ayrışır).
  - Statik/singleton durumun her makinede ayrı yaşaması.
  - Sahne nesnelerine ID verilmemesi.
  - Çarpışma ve trigger'ların istemcide de oyun mantığını tetiklemesi (çift sabotaj).
  - RPC'de string/closure taşımaya çalışmak.
  - Yalnız localhost'ta test edip gerçek gecikmede test etmemek (NGO dokümanı Network Simulator öneriyor).
  - Host'un hem sunucu hem oyuncu olduğunu unutup "yerel oyuncu" kodunu host'a özel yazmak.
- **Test düzeni:** Editörde Unity Transport (UDP) ile MPPM 4 oyunculu test; Steam build'lerinde Facepunch Transport (NGO transport değiştirmeye izin veriyor). Steam testi için ekipteki 3 kişinin 3 hesabı yeterli. Steam Playtest ile dış test yapılır. Proje Unity 6000.6 olduğu için MPPM 3.0'ın "6.3 LTS+" şartı karşılanıyor.

### Gaps
- NGO 2.13 / 3.x dokümanında istemci tarafı çarpışma olaylarına dair güncel cümle bulunamadı (bilgi 2.0 dokümanından).
- Bu oyunun gerçek bant kullanımı ölçülmedi; snapshot boyutu ve frekansı tahmin.

---

## 6. Bu kod tabanı için efor tahmini (refactor + hafta planı)

### Takeaway
Kod tek oyunculu bir singleton (`Oyun.O`) ve tek bir `OyunDurumu` üzerine kurulu. İyi haber: **simülasyon zaten tek yerde**, yani "host'ta çalışan Oyun + istemcide durum aynası" modeline çevrilebilir; HUD/ekran/ses kodunun çoğu `oyun` nesnesini okuduğu için değişmeden kalır. Kötü haber: oyuncu, kamera, elde tutulan eşya, oturma ve fener **tekil**; duraklatma `Time.timeScale` ile yapılıyor; sunum yan etkileri (altyazı/ses/parçacık) mantığın içine gömülü. Tahmin (ilk kez multiplayer yapan tek geliştirici için): **(a) 1. bölüm 2–4 kişilik dikey kesit: 5–7 hafta; (b) 4 bölüm tam online: +7–10 hafta (toplam ~12–17); (c) hain/sosyal çıkarım modu: (b)'nin üstüne +4–8 hafta.**

### Cited Findings (kod okuması — kaynak: yerel dosyalar)
- Singleton: `public static Oyun O;` ve `Awake`'te ikinci kopya yok ediliyor; sahnede tek `BorsaciPanigi` nesnesi var, her şey koddan kuruluyor — `Scripts/Oyun.cs` (satır 166, 221–227); `README.md` "Kod yapısı"
- Durum: `OyunDurumu` düz sınıf (~60 alan). Tekil oyuncu alanları: `public Esya elde;`, `oturuyor`, `fener`, `hedef`, `karanliktaYakalandi`. Durum string ile tutuluyor (`durum = "menu"/"oyun"/"duraklat"/"son"`) — `Scripts/Oyun.cs` (satır 114–162)
- Tekil oyuncu ve kamera: `public CharacterController oyuncu; public Camera anaKamera; tutKamera` ve `Vector3 kamGoz, kamIleri` (müfettiş görüşü de `kamGoz`'u kullanıyor) — `Scripts/Oyun.cs` satır 180–183; `Scripts/Oyun.Cizim.cs` satır 14, 76–79; `Scripts/Oyun.Mekan.cs` (DevriyeGuncelle, görüş bloğu)
- Duraklatma/bitiş `Time.timeScale = 0` (Duraklat, OyunBitti, Start…); Etkilesim/Mekan/Oyun dosyalarında **8** kullanım — `Scripts/Oyun.cs`
- Mantık içine gömülü yan etkiler (Oyun*.cs + Esya.cs + MufettisYuruyus.cs grep sayımı): `Hud.Altyazi` 40, `Hud.Bildir` 7, `Ses.*` 65, `Konusma.Konus` 7, `Parcacik(` 7, `Zamanla(` 11 (WaitForSecondsRealtime coroutine), `Random.` 55, `oyun.elde` 39, `kamGoz` 17, `oyuncu.` 21 — grep çıktısı
- Eşya: `Esya` MonoBehaviour (Rigidbody + BoxCollider). Trigger/collision içinde doğrudan `Oyun.O.OgutucuyeAt(this)` ve `Oyun.O.DamacanaPatlat(...)` çağrılıyor. Eşyalar `EsyaUret` (Instantiate) ile üretiliyor; sahnedekiler `esyaSablonlari` ile her oyunda yeniden kuruluyor — `Scripts/Esya.cs`; `Scripts/Oyun.Bagla.cs` satır 63–118
- Al/Bırak/Fırlat: `Al()` eşyayı kinematik yapıp katman 8'e (eldeki eşya kamerası) alıyor; `Firlat()` `kamIleri * A.firlatma` hız veriyor ve `Random.Range` ile açısal hız ekliyor — `Scripts/Oyun.Etkilesim.cs` satır 88–131
- Bölüm kuralları (modem, kesinti, devriye) `OyunDurumu` alanlarında ve `KuralGuncelle`'de; müfettiş yol ağı BFS (`Yol()`), `MufettisDurum` durum makinesi — `Scripts/Oyun.Mekan.cs`
- Oturma: tek oyuncu `oyuncu.enabled = false`, `oturmaOnceki`, göz yüksekliği geçişi — `Scripts/Oyun.Oturma.cs`
- Sahne değişimi: `UnityEngine.SceneManagement.SceneManager.LoadScene(sahne)` + `static int bekleyenBolum` — `Scripts/Oyun.cs` satır 414–421
- Kayıt: `PlayerPrefs` (bölüm battı mı, yıldız, en iyi sarı oranı); "domino" kilit açma `Kayit.Acik` — `Scripts/Kayit.cs`
- Türkçe replikler çalışma anında macOS `say` (Yelda) ile okunuyor; başka platformda yalnız altyazı kalıyor — `Scripts/Konusma.cs`
- Test ve trailer altyapısı tek oyunculu akışa bağlı: `Oyun.Test.cs` 719 satır, `Oyun.Trailer.cs` 606 satır; çekirdek mantık ≈ Oyun.cs 861 + Etkilesim 267 + Mekan 447 + Oturma 82 + Bagla 269 + Cizim 237 + Egitim 125 ≈ **2.290 satır**; HUD ≈ 1.850 satır (Hud*.cs) — `wc -l`
- Paketler: yalnız uGUI + IDE + `com.coplaydev.unity-mcp`; netcode/Input System/Steam paketi yok — `Packages/manifest.json`
- macOS lisans metinlerinde (Snow Leopard, Lion, Sierra) System Voices yalnız "personal, non-commercial use" için lisanslı: "No other use... in a profit, non-profit, public sharing or commercial context" — [Apple SLA Snow Leopard](https://www.apple.com/legal/sla/docs/macosx_snowleopard.pdf); [Apple SLA macOS 10.12](https://www.apple.com/legal/sla/docs/macOS1012TouchID.pdf)

### Inferences

**Ağa taşınacak / yerel kalacak sistemler**

| Sistem | Durum | Not |
|---|---|---|
| Borsa (`BorsaGuncelle`, Hiz, devre kesici, alarm) | **Host'ta**, snapshot ile istemcilere | Değişiklik az; yalnız host çalıştırır |
| Olaylar (ödül haberi, dosya/damacana üretimi, öğütücü sıkışma) | **Host'ta** | `Random` host'ta; sonuçlar olay RPC'si |
| Bölüm kuralları (modem, kesinti, devriye) | **Host'ta** | `ModemFisi` etkileşimi ServerRpc |
| Müfettiş AI | **Host'ta** + konum senkronu | Görüş/takip çok oyunculu yapılmalı |
| Eşyalar (`Esya`) | **NetworkObject + NetworkRigidbody** | Prefab'lar NetworkManager'a kayıtlı; sahne eşyaları host'ta spawn |
| Al/bırak/fırlat, sabit etkileşimler | **ServerRpc** | `Sabit` indeksleri |
| Oyuncu hareketi | **Owner-authoritative NetworkTransform** | CharacterController yerel; host doğrulamaz (co-op) |
| Oyuncu avatarı | **Yeni** | Şu an oyuncu modeli yok; müfettiş insan modeli + `MufettisYuruyus` prosedürel yürüyüşü uyarlanabilir |
| Elde tutma, oturma, fener, `hedef` | **Oyuncu başına** `OyuncuDurumu` | `oyun.elde` 39 yerde; en çok dokunulacak alan |
| HUD, faks, gazete, holding şeması, Ekranlar | **Yerel** (durum aynasından okur) | Kişiye özel ipuçları yerel raycast'ten |
| Sentezlenen sesler (`Ses`), müzik, ortam sesi | **Yerel** | Tek seferlikler olay RPC'siyle, döngüler durumdan |
| PSX düşük çözünürlük render, kameralar | **Yerel** | Değişmez |
| Parçacıklar | **Yerel** (olay RPC'si tetikler) | Fiziksiz kozmetik |
| Kayıt (PlayerPrefs) | **Host'un ilerlemesi** belirler; her oyuncu kendi kaydına "battı" yazar | Steam Cloud/achievements sonradan |
| Konuşma (`say`) | **Önceden kaydedilmiş klipler** | Windows'ta zaten sessiz; Apple lisansı ticari kullanıma izin vermiyor gibi |
| Duraklatma | **timeScale'siz** menü overlay | Host "duraklat" seçerse oyun durmaz (ya da host-only pause) |

**(a) 1. bölüm, 2–4 oyuncu dikey kesit: 5–7 hafta (1 geliştirici, ilk multiplayer)**
1. Hafta: NGO 2.13 + Unity Transport kurulumu, MPPM, NetworkManager. Facepunch.Steamworks + Facepunch Transport; Steam test App ID ile lobi oluştur/davet/katıl. Basit avatar ve NetworkTransform hareketi.
2. Hafta: `Oyun`'u "Simülasyon (host)" ve "Sunum (herkes)" diye ayır; snapshot/durum aynası; `timeScale`'i kaldır; `OyuncuDurumu` (elde, fener, hedef, göz).
3. Hafta: Eşya NetworkObject'leri, al/bırak/fırlat RPC'leri, elde tutma görselleri, öğütücü ve damacana host-only tetikleri.
4. Hafta: `Sabit` etkileşimleri (öğütücü, klavye yumruğu, telefon, terminal, şartel), olay RPC'si (altyazı/ses/parçacık), müfettiş: kapı camı + elektrik kesilince içeri girme (1. bölümde de olabiliyor), çok oyunculu görüş.
5. Hafta: Bölüm sonu/tekrar akışı, kopma mesajları, lobide katılım, 4 kişilik gerçek Steam testi, gecikme simülasyonu.
6–7. Hafta: Hata ayıklama, 2–4 oyuncu dengesi (sabotaj etkileri oyuncu sayısıyla ölçeklenmezse kırmızı bölgeye çok hızlı girilir), Playtest build'i.

**(b) 4 bölüm tam online: +7–10 hafta**
- Atlas sahnesi için NetworkSceneManager'a geçiş, `bekleyenBolum` yerine ağ durumu (1 hafta)
- Modem, kesinti ve devriye kuralları (çoğu host'ta, az iş) + oturma mekaniği oyuncu başına; müfettişin "oturan/ayakta" mantığı çoklu oyuncuya göre (1,5–2 hafta)
- Kampanya akışı: faks, gazete, holding şeması, host ilerlemesi, istemcilerin kaydı (1 hafta)
- Proximity ses: Dissonance ya da Steam Voice (1–2 hafta)
- Önceden kaydedilmiş Türkçe/İngilizce replikler, Steamworks: achievements, rich presence, cloud (1 hafta)
- Yerelleştirme altyapısı: Hud ve BolumVerisi'ndeki gömülü Türkçe metinlerin çıkarılması (1–2 hafta)
- QA, denge, performans, Steam build pipeline (2 hafta)

**(c) Sosyal çıkarım (gizli hain) modu: +4–8 hafta**
- Rol ataması host'ta. Rol yalnız sahibine hedefli RPC ile gönderilir, herkese açık NetworkVariable'a **konmaz**.
- Hainin hedefi örneğin "fiyatı sarıda tutma/geciktirme" ya da "müfettişe ihbar". Ayrıca hain görevleri, şüphe/oylama ekranı, kazanma koşulları, oyun sonu açıklaması.
- Kod 2–3 hafta; **asıl risk tasarım ve oyun testi** (denge için çok sayıda 4 kişilik seans gerekir). Proximity ses bu modda neredeyse zorunlu.

**Riskler**
1. **Singleton + tekil oyuncu varsayımı:** `oyun.elde` (39 yer), `kamGoz` (17), `oyuncu.` (21) gibi tekil referanslar bulunup oyuncu başına yapıya çevrilmeli. En büyük mekanik iş bu.
2. **Mantığa gömülü sunum:** 40 altyazı + 65 ses + 7 konuşma çağrısı. Hangisinin herkese, hangisinin yalnız eyleme gidecek olduğuna tek tek karar vermek gerekiyor.
3. **Code-built sahneler:** "Sahneyi Kur" editor araçları NetworkObject bileşenlerini ve prefab kayıtlarını da eklemeli. Aksi halde her yeniden kurulumda ağ kimlikleri bozulur. In-scene NetworkObject'lerin GlobalObjectIdHash'leri yeniden kurulumda değişebilir (tahmin; doğrulanmalı).
4. **`Time.timeScale` ve `WaitForSecondsRealtime`:** duraklatma mantığı yeniden yazılmalı; zamanlayıcılar host'ta çalışmalı.
5. **PlayerPrefs:** kooperatif ilerlemesi ("kim neyi açtı") tasarım kararı gerektiriyor.
6. **Otomatik test ve trailer kodu** (≈1.300 satır) tek oyunculu akışa bağlı. Offline mod (NGO host'u bağlantısız başlatmak) korunursa bu kod büyük ölçüde çalışmaya devam eder.
7. **Denge:** Etkiler (etkiDosya 0.6, etkiDamacana 2.4 …) tek oyuncu için ayarlı; 4 oyuncu paralel sabotaj yapınca bölge eşikleri anlamsızlaşır. Oyuncu sayısına göre ölçekleme gerekir.
8. **Ses lisansı:** macOS `say` çıktısını Steam'de satmak Apple lisansına aykırı görünüyor. Seslendirme ya da ticari lisanslı TTS bütçesi gerekir.

### Gaps
- Gerçek efor, geliştiricinin C#/Unity deneyimine bağlı. Tahminler benim mühendislik yargım, ölçülmüş veri değil.
- `Oyun.Sahne.cs` README'de geçiyor ama Scripts klasöründe yok (muhtemelen `Oyun.Bagla.cs`'e dönüşmüş); Editor/SahneInsaci*.cs dosyaları ayrıntılı okunmadı.
- `Ekranlar.cs` ve `Hud*.cs`'in `oyun` dışındaki statik durum bağımlılıkları satır satır incelenmedi.

---

## 7. Steam yayın lojistiği (2026–2027)

### Takeaway
Ücret uygulama başına $100 (brüt $1.000 sonrası geri alınıyor). İlk oyunlarda ücret ödendikten sonra **30 gün bekleme** var. Yayından önce Coming Soon sayfası **en az 2 hafta** yayında olmalı; mağaza incelemesi 3–5 iş günü (7 gün önceden gönder). **Next Fest Şubat 2027: 22 Şubat–1 Mart** (kayıt son günü 10 Ocak 2027, demo ve sayfa basın önizlemesi için 18 Ocak'a kadar, her şey 1 Şubat'a kadar). **Haziran 2027: 14–21 Haziran** (kayıt 25 Nisan 2027). Bir oyun Next Fest'e **yalnız bir kez** katılabilir. Gerçekçi takvim: Şubat 2027 riskli; **Haziran 2027 Next Fest + 2027 Q3 çıkış** daha sağlıklı.

### Cited Findings
- **Steam Direct ücreti:** "pay a $100 USD (or equivalent) fee for each new app"; iade edilmez, ürün en az $1.000 Adjusted Gross Revenue yaptıktan sonra geri ödenir — [Steamworks: Steam Direct Fee](https://partner.steamgames.com/doc/gettingstarted/appfee)
- İlk birkaç oyunda ücret ödemesiyle yayın arasında 30 günlük bekleme var (kimlik ve iş incelemesi için); mağaza sayfası ve build incelemesi 1–5 gün — [Steam Direct](https://partner.steamgames.com/steamdirect). (Bir 2026 3. taraf rehberi 21 gün yazıyor; resmi sayfa 30 gün diyor.)
- **Coming Soon:** "For new products, you must have a Coming Soon page up for at least two weeks before releasing." İnceleme için en az 7 iş günü önceden gönderilmeli; yayında wishlist'e ekleyenlere otomatik e-posta gidiyor; erken wishlist yapanlar da çıkışa yakın ekleyenler kadar satın alıyor — [Steamworks: Coming Soon](https://partner.steamgames.com/doc/store/coming_soon)
- **Yayın süreci:** mağaza incelemesi "typically takes 3-5 business days"; build incelemesine gönderebilmek için önce mağaza sayfası incelemeye gönderilmeli; onaylı oyun kendiliğinden yayına girmez, release düğmesine basılır — [Steamworks: Releasing](https://partner.steamgames.com/doc/store/releasing)
- **Mağaza görselleri (zorunlu):**
  - Header Capsule 920×430
  - Small Capsule 462×174
  - Main Capsule 1232×706
  - Vertical Capsule 748×896
  - En az 5 ekran görüntüsü (en az 1920×1080, 16:9)
  - İsteğe bağlı: Page Background 1438×810
  — [Steamworks: Store Graphical Assets](https://partner.steamgames.com/doc/store/assets/standard)
- **Kütüphane görselleri (zorunlu):** Library Capsule 600×900, Library Header 920×430, Library Hero 3840×1240, Library Logo 1280 genişlik ve/veya 720 yükseklik (şeffaf PNG) — [Steamworks: Library Assets](https://partner.steamgames.com/doc/store/assets/libraryassets)
- **Fragman:** yayından önce zorunlu.
  - Biçim: .mov/.wmv/.mp4 (H.264 + AAC tercih), 1920×1080'e kadar, 30 ya da 60 fps, 5.000+ Kbps.
  - İlk fragmanın ağırlıklı olarak oynanış olması öneriliyor; Discovery Queue'da "you may have less than 10 seconds to make an impression".
  - Sessiz izlenebilecek şekilde hazırlanmalı; Steam ilk videodan 6 sn'lik microtrailer üretiyor.
  — [Steamworks: Trailers](https://partner.steamgames.com/doc/store/trailer)
- **Next Fest Şubat 2027:** 8 Aralık 2026 canlı Q&A; kayıt son günü 10 Ocak 2027; 18 Ocak fragman seçimi ve basın önizlemesi için demo + sayfa incelemeye; 1 Şubat tüm zorunlu öğeler; 11 Şubat Press Preview; 22 Şubat–1 Mart festival. Şartlar: yayında herkese açık mağaza sayfası, festival başında oynanabilir demo, demo mevcut içeriğin prologu/1. bölümü olamaz; "A game may only appear once in Steam Next Fest." Çıkış tarihi şartında belgede çelişki var (festivalden sonra çıkmalı vs. "regardless of release date") — [Steamworks: Next Fest Feb 2027](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/feb_2027)
- **Next Fest Haziran 2027:** 14–21 Haziran 2027, kayıt son günü 25 Nisan 2027; Summer Sale 24 Haziran–8 Temmuz — [Steamworks: Next Fest June 2027](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/june_2027). Ekim 2027 baskısı yalnız ikincil kaynakta geçiyor — [Gaming Amigos](https://www.gamingamigos.com/post/steam-fest-dates-2027-h1)
- **Türkiye fiyatlandırması:** Steam, 20 Kasım 2023'ten itibaren Türkiye ve Arjantin'de yerel para yerine USD'ye geçti. Türkiye yeni **MENA-USD** bölgesinde; Valve bu bölgeler için düşürülmüş USD fiyat öneriyor ve fiyat aracındaki önerileri güncelledi; fiyatı geliştirici belirliyor — [Steam Support](https://help.steampowered.com/faqs/view/2720-4EC7-B95A-1D2A); [Game World Observer](https://gameworldobserver.com/2023/10/25/steam-turkey-argentina-usd-convert-regional-pricing-abandoned)
- **Yaş derecelendirmesi:** 15 Kasım 2024'ten beri geçerli yaş derecelendirmesi olmayan oyunlar Almanya'da gösterilmiyor. Derecelendirme USK'dan ya da Valve'ın içerik anketi ve inceleme ekibine dayanan kendi sürecinden gelebiliyor; içerik anketi doldurulmadan Valve derecelendirmesi verilmiyor — [Steamworks: Germany content survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey/germany); [GamingOnLinux](https://www.gamingonlinux.com/2024/10/from-november-15-all-steam-games-sold-in-germany-will-need-an-age-rating/)
- **Türkiye'de şirket ve vergi** (genel bilgi, 07.10.2025 tarihli muhasebeci yazısı):
  - Steam geliri için şirket kurmak gerekiyor; birden fazla geliştiricide genelde adi ortaklık tercih ediliyor (limited/anonim de olur).
  - Adi ortaklıkta gelir vergisi ortaklar tarafından ayrı ayrı veriliyor.
  - Bireyler W-8BEN'i doğru doldurursa ABD stopajı "%30'dan %10'a" düşüyor.
  - Steam'e kesilen faturada KDV olmayabilir; %80 yurt dışı yazılım kazanç istisnasının şartlı uygulanabileceğine dair görüşler var.
  - Yazı genel bilgidir; mali müşavire danışılması öneriliyor.
  — [MuhasebeTR (Evren Özmen)](https://www.muhasebetr.com/yazarlarimiz/evrenozmen/0365/)
- Genç girişimci istisnasında adi ortaklık/şahıs şirketinde tüm ortakların şartları taşıması gerekiyor ve istisna stopajı kapsamıyor — [Alomaliye](https://www.alomaliye.com/2020/11/13/genc-girisimci-kazanc-istisnasi-mukellefin-ayni-zamanda-yurt-disinda-mukim-firmalara-verilen-yazilim/). Steam, ödeme için banka bilgisi ve vergi anketi istiyor; stopaj oranı anketle belirleniyor; anlaşma avantajı için W-8BEN ve TIN gerekiyor — [Steamworks Tax FAQ](https://partner.steamgames.com/doc/finance/taxfaq)
- Benzer co-op'lar: BOMBANANA! $7.99 ve How to Fish $7.99 — [BOMBANANA! basın bülteni](https://app.pressengine.net/newsdesk/markallen/stories/chaotic-co-op-bomb-defusal-game-bombanana-blasts-onto-steam); [GamingOnLinux How to Fish](https://www.gamingonlinux.com/2026/08/how-to-fish-is-another-brilliantly-funny-online-co-op-game/)

### Inferences

**Yayın kontrol listesi**
1. Şirket ya da adi ortaklık + vergi numarası + banka hesabı (mali müşavir ile).
2. Steamworks hesabı, $100 ödemesi; **30 gün sayacı bu andan başlar**.
3. Vergi anketi (W-8BEN ya da W-8BEN-E).
4. Test App ID ile Steam entegrasyonu.
5. Mağaza sayfası: 4 kapsül, 5+ ekran görüntüsü, açıklama (EN + TR), etiketler (Online Co-op, Friendslop, Comedy, PSX), içerik anketi.
6. **Coming Soon sayfasını mümkün olan en erken zamanda aç** (wishlist biriksin; en az 2 hafta şartı var ama hedef aylar olmalı).
7. Fragman (oynanışla açılan, sessiz okunabilen).
8. Playtest app (dış online testi).
9. Demo app (1. bölüm co-op; tam oyunla eşleşmiyor).
10. Next Fest kaydı.
11. Kütüphane görselleri.
12. Build incelemesi.
13. Fiyat ($6.99–9.99 bandı; MENA-USD için Valve önerisi).
14. Yayın düğmesi.

**Takvim önerisi (bugün 26 Ekim 2026)**
- Kasım 2026: şirket ve Steamworks hesabı, $100 ödemesi, Coming Soon için görseller. Teknik tarafta dikey kesite başlanır (Soru 6a).
- Aralık 2026: Coming Soon sayfası yayında (ilk fragman tek oyunculu oynanıştan ya da erken co-op görüntülerinden kesilebilir); 8 Aralık Next Fest Q&A.
- Şubat 2027 Next Fest **yalnız** dikey kesit Ocak ortasına kadar stabil olursa mümkün. Demo ve sayfa 18 Ocak'a kadar incelemeye gitmeli; geliştirmeye kalan süre ≈11 hafta (5–7 haftalık tahmin + Steam/demo hazırlığı + tatil). Online demoda kopma hataları kalıcı kötü izlenim bırakır ve Next Fest hakkı bir kez kullanılabilir. **Öneri: Şubat'ı Playtest ile değerlendir, Haziran 2027 Next Fest'e (kayıt 25 Nisan) cilalı demo ile gir.**
- Çıkış: Haziran Next Fest'ten sonra, 2027 Temmuz–Eylül (wishlist'i Summer Sale sonrasına taşıyarak). Hain modu çıkış sonrası güncelleme olabilir.
- **Yerelleştirme:** En az İngilizce + Türkçe. Oyun metin ağırlıklı (faks, gazete manşeti, TV haberleri, altyazılar), o yüzden her ek dil çeviri maliyeti demek. Kod tarafında gömülü Türkçe stringlerin çıkarılması 1–2 hafta (yerel `unity:localization` skill'i var).
- **Anti-cheat gerekmez:** arkadaşlar arası co-op, host-authoritative. Hain modunda rolün yalnız sahibine gönderilmesi "bilgi sızıntısı"nı önlemeye yeter.

### Gaps
- Valve'ın MENA-USD için önerdiği kesin oran ya da fiyat bulunamadı (fiyat aracı Steamworks içinde).
- IARC'ın Steam için zorunlu olup olmadığına dair kaynak bulunamadı. Bulunan bilgi Almanya'daki derecelendirme şartı ve içerik anketi.
- Steam gelir payı oranları (genelde %30) bu araştırmada birincil kaynaktan doğrulanmadı.
- ABD–Türkiye vergi anlaşmasındaki telif (royalty) stopaj oranı resmi IRS/Valve kaynağından doğrulanamadı (%10 bilgisi muhasebeci blogundan). %80 yazılım kazanç istisnasının Steam satışına uygulanabilirliği tartışmalı; mali müşavire sorulmalı.
- Hangi ek dillerin (Çince, Rusça, İspanyolca, Portekizce, Almanca…) Steam kitlesi açısından öncelikli olduğu araştırılmadı.

---

## 8. Ortamdaki yerel skill'ler (sonradan yardımcı olabilecekler)

### Takeaway
`unity:setup-multiplayer-services` ve `unity:setup-vivox-voice-chat` skill'leri yalnız okundu, projeye uygulanmadı. İkisi de Unity'nin kendi servislerine (Sessions/Relay/Lobby, Vivox) yönelik. Steam P2P yolu seçilirse multiplayer skill'i doğrudan uygulanmaz; yalnız itch.io gibi Steam dışı online ya da Vivox seçilirse işe yarar.

### Cited Findings
- `unity:setup-multiplayer-services`: birincil yol `Unity.Services.Multiplayer` / `MultiplayerService.Instance` + `ISession` ("Sessions-first"). Lobby/Relay/Matchmaker istemcilerine yalnız gerektiğinde iniliyor. Bağlantı modeli ve dayanıklılık için relay vs direct, `ReconnectAsync`, host migration kancaları ele alınıyor — yerel skill dosyaları (SKILL.md, references/implementation-fit.md, workflows-prerequisites.md)
- `unity:setup-vivox-voice-chat`: Vivox v16+ (`VivoxService.Instance`), sıra UGS Core → Authentication → Vivox init → login; konumsal kanal `JoinPositionalChannelAsync`; kanal başına en çok 200 katılımcı; olaylara çağrıdan önce abone olunmalı, `OnDestroy`'da abonelik bırakılmalı — yerel skill SKILL.md
- Ortamda ayrıca `unity:localization`, `unity:unity-package-management`, `unity:physics-3d-collision`, `unity:optimize-audio` skill'leri listeleniyor (oturum skill listesi).

### Inferences
- Önerilen yığında (NGO + Steam) bu skill'ler doğrudan gerekmez. Plan B (Unity Relay/Sessions ile Steam dışı online) ya da Vivox seçilirse kurulumu hızlandırır.
- `unity:localization` Soru 7'deki string çıkarma işinde, `unity:unity-package-management` NGO/Facepunch paket kurulumunda yardımcı olabilir.

### Gaps
- Skill'lerin Steam ya da Facepunch entegrasyonuna dair bir rehberi yok.

---

### Özet karar (rapor yazarı için)
1. **Netcode:** NGO 2.13.x (host-authoritative), Facepunch.Steamworks + Facepunch Transport, Steam lobileri + SDR. Ağ maliyeti $0.
2. **Ses:** Dikey kesitte yok (Discord). Sonra Dissonance (~$100–110 tek seferlik) ya da Steam Voice + kendi 3D katmanı. Vivox'tan viral risk nedeniyle kaçın; Photon Voice yalnız Photon'a geçilirse.
3. **Plan B:** Photon Fusion 2 Host Mode + Photon Voice. En hızlı kurulum ama CCU başına ücret (1k peak ≈$185/ay/app, 10k ≈$2.900/ay/app). PUN 2 kullanma.
4. **Efor:** (a) 5–7 hafta, (b) toplam ~12–17 hafta, (c) +4–8 hafta.
5. **Steam:** $100 + 30 gün bekleme + en az 2 hafta Coming Soon. Next Fest Haziran 2027 (kayıt 25 Nisan) öneriliyor; Şubat 2027 (kayıt 10 Ocak, demo 18 Ocak/1 Şubat) yalnız çok iyi giderse. Fiyat $7.99 bandı; Türkiye MENA-USD.
6. **Çıkış öncesi zorunlu:** macOS `say` repliklerinin lisanslı kayıtla değiştirilmesi.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>
    /// Denge sayıları. Her bölümün kendi kopyası var (LevelData.ayar); oynarken Oyun nesnesinin
    /// Inspector'ında oynanan bölümünki görünür ve değiştirilebilir.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        [Header("Süre ve fiyat")]
        public float sure = 180f;
        public float baslangicFiyat = 100f;
        [Tooltip("Hiçbir şey yapmazsan botların yükseltme hızı ($/sn)")] public float botYukselis = 0.22f;
        [Tooltip("Sabotaj etkisinin yarıya inme süresi (sn)")] public float yarilanma = 8f;

        [Header("Bölgeler")]
        [Tooltip("Çöküş hızı bunun altındaysa YEŞİL (çok yavaş)")] public float sariAlt = 0.35f;
        [Tooltip("Çöküş hızı bunun üstündeyse KIRMIZI (alarm)")] public float kirmiziAlt = 1.5f;
        [Tooltip("Mali Polis alarmı başladıktan sonra polisin gelişine kalan süre (sn)")] public float alarmSure = 4f;
        [Tooltip("Kırmızıya girince Mali Polis alarmından önceki kısa uyarı (sn): bu sürede sarıya dönen hiçbir şey kaybetmez")] public float sinirUyari = 2.5f;

        [Header("Sabotaj etkileri (çöküş hızına eklenir)")]
        public float etkiDosya = 0.6f;
        public float etkiHaber = 1.0f;
        public float etkiDamacana = 2.4f;
        public float etkiTekme = 0.25f;

        [Header("Frenler")]
        [Tooltip("Telefon açılınca çöküş hızı bu oranla çarpılır")] public float telefonCarpan = 0.3f;
        [Tooltip("Kırmızı telefon açıldıktan sonra yatırımcıların yeniden arayabilmesi için geçen süre (sn)")] public float telefonBekleme = 45f;
        public float geriAlim = 1.0f;
        public float geriAlimBekleme = 15f;

        [Header("Bilgisayar ve öğütücü")]
        public float haberBekleme = 30f;
        public int yumrukGereken = 6;
        public float sikismaPencere = 6f;
        public int sikismaAdet = 3;
        public int tamirVurus = 3;

        [Header("Sunucu ve dosyalar")]
        public float kesintiOlasilik = 0.75f;
        public float damacanaGelis = 18f;
        public float dosyaAralik = 5f;
        public int dosyaMax = 4;

        [Header("Olaylar")]
        public float odulEtki = 1.5f;
        public Vector2 odulIlk = new Vector2(40, 55);
        public Vector2 odulAralik = new Vector2(35, 50);
        public Vector2 mufettisIlk = new Vector2(22, 32);
        public Vector2 mufettisAralik = new Vector2(28, 42);
        [Tooltip("Bu kadar şüphede SPK işlem yasağı (oyun biter); öncekilerin her biri bir tedbir getirir")] public int supheMax = 3;

        [Header("Devre kesici ve SPK tedbirleri")]
        [Tooltip("Kırmızı bölgeye girişte işlemler bu kadar saniye durur (0 = kapalı)")] public float devreKesiciSure = 5f;
        [Tooltip("Bölüm başına devre kesici hakkı; bitince kırmızı bölge doğrudan alarm")] public int devreKesiciHak = 1;
        [Tooltip("1. tedbir (brüt takas): geri alım bekleme süresi çarpanı")] public float brutTakasCarpan = 2f;
        [Tooltip("2. tedbir (tek fiyat): fiyat ekranlarının güncellenme aralığı (sn)")] public float tekFiyatAralik = 10f;

        [Header("Yıldızlar")]
        [Tooltip("İkinci yıldız için sarı bölgede geçen süre oranı (%)")] public int yildizSari = 65;

        [Header("Bölüm kuralı: modem kopması")]
        [Tooltip("Bağlantının kendiliğinden koptuğu aralık (sn)")] public Vector2 modemAralik = new Vector2(24, 34);
        [Tooltip("Kopukluk süresi: botlar ve terminal susar")] public float modemSure = 5f;
        [Tooltip("Fişi elle çektikten sonra bekleme (sn)")] public float modemBekleme = 15f;
        [Tooltip("Bağlantı yokken hissenin kendiliğinden kayma hızı ($/sn)")] public float modemPanik = 0.35f;

        [Header("Bölüm kuralı: planlı kesinti")]
        [Tooltip("Mesainin bu saniyelerinde elektrik kesilir")] public float[] kesintiZamanlari = { 55f, 115f };
        public float kesintiSure = 10f;
        [Tooltip("Karanlıkta hissenin kendiliğinden kayma hızı ($/sn)")] public float kesintiPanik = 0.5f;

        [Header("Bölüm kuralı: devriye")]
        [Tooltip("Müfettişin yürüme hızı (m/sn)")] public float devriyeHiz = 1.6f;
        public float devriyeGorus = 7f;
        [Tooltip("Görüş konisinin yarı açısı (derece)")] public float devriyeAci = 50f;

        [Header("Görüntü ve kontrol")]
        [Tooltip("İç çözünürlük yüksekliği (PSX hissi)")] public int renderY = 300;
        public float firlatma = 7.5f;
        public float fareHassasiyet = 1f;
    }

    /// <summary>mesgul: biri bu bilgisayarda sahte haber minigame'i oynuyor (Game.Manipulation.cs).</summary>
    public class PcState { public float bekle, zipla; public int yumruk; public string manset = "CEO KAÇTI!!!"; public bool mesgul; }
    public class ShelfState { public float bekle, kivilcim; }
    /// <summary>
    /// faz: yok → adim → bakiyor (kapı camı) → gidiyor, ya da yok → adim → iceride (içeri girer).
    /// İçeride mod: "rota" (rastgele dolaşır), "takip" (oyuncuya yürür), "cikis" (kapıya döner).
    /// </summary>
    public class InspectorState
    {
        public string faz = "yok", mod = "";
        public float t, sonraki, plan, kalan;
        public bool yakaladi, goruyor, fener;
        /// <summary>Oyuncu oturuyordu (ya da sonradan oturdu): kısa tur atıp çıkar. soru: sıradaki sorguya kalan süre.</summary>
        public bool hizli; public float soru;
        public int dugum, onceki = -1, adim;
        public Vector3 konum;
        public List<int> rota = new List<int>();
        /// <summary>Takip ettiği ya da hesap sorduğu oyuncu (online; tek oyunculuda 0, yani oyuncunun kendisi).</summary>
        public ulong hedef;
        /// <summary>Şu an görüş alanındaki oyuncular (goruyor: bu bilgisayardaki oyuncu görülüyor mu).</summary>
        public List<ulong> gorulenler = new List<ulong>();
    }
    public class Stats { public int dosya, haber, damacana, alarm, telefon, devre; public float sari; }
    /// <summary>Etkileşim noktası. tur ve no: online istemcinin eylem isteği kurucuya bunlarla gider (Network/Game.NetworkActions.cs).</summary>
    public class Interactable { public string ad; public Func<string> ipucu; public Action e, tik; public InteractableType tur; public int no; }
    public class AimTarget { public Item esya; public Interactable sabit; public Collider kutu; }

    /// <summary>HTML'deki "oyun" nesnesi.</summary>
    public class GameState
    {
        public string durum = "menu";
        public float fiyat, m, odul, gecen;
        public bool alarm; public float alarmSayac;
        /// <summary>Alarmdan önce kırmızıda geçen süre ("SINIR AŞILDI" uyarısı); kırmızıdan çıkınca sıfırlanır.</summary>
        public float sinirT;
        /// <summary>Devre kesici: işlemlerin duracağı kalan süre ve kalan hak.</summary>
        public float durdurma; public int devreHak;
        /// <summary>Ekranlarda görünen fiyat ve hız (tek fiyat tedbirinde gecikir).</summary>
        public float gFiyat, gHiz, tekFiyatT;
        /// <summary>Bölüm kuralının borsaya etkisi: botların çalışma oranı ve kendiliğinden kayma ($/sn).</summary>
        public float botlar = 1, surukleme;
        /// <summary>Modem kopması: kalan kopukluk, sıradaki kopma zamanı, elle çekme beklemesi.</summary>
        public float modemKopuk, modemSonraki, modemBekle;
        /// <summary>Planlı kesinti: sıradaki kesintinin sırası ve kalan süre.</summary>
        public int kesintiSira; public float kesintiKalan; public bool kesintiKesti;
        /// <summary>Bu kesintide müfettiş fenerle girdi mi (elektrik gelince sıfırlanır).</summary>
        public bool karanlikGeldi;
        /// <summary>Son sabotajın zamanı (devriye müfettişi suçüstü yakalasın diye).</summary>
        public float sonSabotaj = -99;
        /// <summary>Pager'ın sağ altındaki uyarı (kural sayaçları).</summary>
        public string uyari = "";
        public bool elektrik = true, fener;
        public Item elde;
        public bool sikisik; public List<float> atimlar = new List<float>(); public int tamir;
        public bool telefonCaliyor;
        /// <summary>Kırmızı telefonun yeniden çalabilmesine kalan süre; bu alarmda açıldı mı.</summary>
        public float telefonBekle; public bool alarmdaAcildi;
        /// <summary>Kırmızı hat açık: yatırımcıyla konuşuluyor, cevaba kalan süre (Mali Polis sayacı bu sürede durur).</summary>
        public float hatKalan;
        /// <summary>Oyuncu bir masada oturuyor (Game.Seating.cs).</summary>
        public bool oturuyor;
        public float terminalBekle;
        public PcState[] pc; public ShelfState[] raflar;
        public InspectorState mufettis = new InspectorState();
        public float odulSonraki, tvAcik;
        public int supheler;
        public float dosyaSayac, damacanaSayac;
        public List<float> gecmis = new List<float>(); public float gecmisT;
        /// <summary>Bugüne kadar geçmişe eklenen nokta sayısı (online istemci eksik noktaları buradan anlar).</summary>
        public int gecmisToplam;
        public float sallanti, flas, isikTitreme, anahtarSalla;
        public Stats ist = new Stats();
        public AimTarget hedef;

        /// <summary>Pozitif = düşüyor ($/sn).</summary>
        public float Hiz(GameSettings A) => m + surukleme - (A.botYukselis * botlar + odul);
        public string Bolge(GameSettings A, float s) => s < A.sariAlt ? "yesil" : s < A.kirmiziAlt ? "sari" : "kirmizi";

        /// <summary>Müfettiş şüphesi arttıkça sırayla gelen SPK tedbirleri; sonuncusu (supheMax) işlem yasağı.</summary>
        public static readonly string[] TEDBIRLER = { "BRÜT TAKAS", "TEK FİYAT", "AÇIĞA SATIŞ YASAĞI" };
        public bool Tedbirli(int adim) => supheler > adim;
        public string Tedbir => supheler <= 0 ? "" : TEDBIRLER[Mathf.Min(supheler, TEDBIRLER.Length) - 1];
    }

    public partial class Game : MonoBehaviour
    {
        public static Game O;
        [Tooltip("Oynanan bölümün ayarı; bölüm varlığı yoksa ilk bölüm bunu kullanır")] public GameSettings ayar = new GameSettings();
        GameSettings A => ayar;
        [NonSerialized] public GameState oyun = new GameState();
        /// <summary>Kampanya: Resources/Levels'deki bölümler (yoksa Campaign.cs varsayılanları), "no" sırasıyla.</summary>
        [NonSerialized] public LevelData[] bolumler;
        [NonSerialized] public int bolumSira;
        public LevelData Bolum => bolumler[bolumSira];
        readonly List<Item> esyalar = new List<Item>();
        int oturum;
        [NonSerialized] public bool testModu;
        /// <summary>Kampanya kaydına yazılmaz (online ağ testi oyuncunun ilerlemesini bozmasın).</summary>
        public static bool kayitYok;

        // ---- Sahne bağlantıları ("Borsacı Paniği → Sahneyi Kur" doldurur, istersen elle değiştir) ----
        [Header("Oyuncu ve kameralar")]
        public CharacterController oyuncu;
        public Transform baslangicNoktasi;
        public Camera anaKamera;
        [Tooltip("Eldeki eşyayı ayrı çizen kamera (duvara gömülmesin diye)")] public Camera tutKamera;

        [Header("Eşyalar")]
        [Tooltip("Oyun başında buradaki eşyalar bulundukları yere yeniden konur")] public Transform esyaKoku;
        public Item kutuPrefab;
        public Item damacanaPrefab;
        [Tooltip("Yeni gizli dosyaların belirdiği noktalar")] public Transform[] dosyaNoktalari;
        [Tooltip("Damacananın geldiği yer (sebilin üstü)")] public Transform sebilUstu;

        [Header("Etkileşim nesneleri")]
        public Transform ogutucu;
        [Tooltip("Sunucu kabinleri, sırayla")] public Transform[] raflar;

        [Header("Işıklar")]
        public PsxEnvironment ortam;
        public PsxLight[] tavanIsiklari;
        public PsxLight alarmIsigi, flasIsigi, tvIsigi;

        [Header("Hareketli parçalar")]
        public Renderer[] tavanLambalari;
        public Renderer alarmLambasi;
        public Transform[] klavyeler;
        public Transform ahize;
        public Renderer ogutucuLedi;
        [Tooltip("Kabin başına 16 LED, sırayla")] public Renderer[] sunucuLedleri;
        public Renderer sartelKolu;

        [Header("Ekranlar ve arayüz")]
        public ScreenEntry[] ekranlar;
        public ScreenBindings ekranBaglanti;
        public HudBindings hudBaglanti;

        [Header("Görüntü ve ses")]
        public Material psxMateryal;
        public Mesh kupMesh;
        [Tooltip("Ses adları dosya adlarıyla eşleşir (ör. ogut, siren). Kendi kaydınla değiştirebilirsin.")]
        public AudioClip[] sesKlipleri;

        void Awake()
        {
            if (O != null && O != this) { Destroy(gameObject); return; }
            O = this;
            QualitySettings.vSyncCount = 1;
            testModu = Environment.GetCommandLineArgs().Contains("-otomatikTest") || trailerModu;
            if (testModu) SteamNet.kapali = true;   // otomatik test ve trailer oyuncunun Steam hesabına dokunmaz
        }

        void Start()
        {
            if (oyuncu == null || anaKamera == null || ekranBaglanti == null || ortam == null)
            {
                Debug.LogError("[Borsacı Paniği] Sahne bağlantıları eksik. Üst menüden: Borsacı Paniği → Sahneyi Kur");
                enabled = false;
                return;
            }
            BolumleriYukle();
            SahneyiBagla();
            GameAudio.Kur(transform, sesKlipleri);
            ScreenDisplays.Bagla(ekranBaglanti);
            // Arayüz: Resources/GameUI.prefab (Borsacı Paniği → Arayüzü Kur). Sahnedeki eski arayüz kapatılır.
            var arayuz = UIBindings.Olustur();
            if (arayuz == null)
            {
                Debug.LogError("[Borsacı Paniği] Resources/GameUI.prefab yok. Üst menüden: Borsacı Paniği → Arayüzü Kur");
                enabled = false;
                return;
            }
            if (hudBaglanti != null) hudBaglanti.gameObject.SetActive(false);
            Hud.Bagla(arayuz);
            Hud.baslaTik = () => FaksGoster(bolumSira);
            Hud.bolumTik = FaksGoster;
            Hud.faksBaslaTik = OyunuBaslat;
            // Online vardiyada menü seçenekleri lobiye götürür ya da kurucunun kararına bağlıdır (Network/Game.Network.cs)
            Hud.semaTik = () => { if (agVardiya) AgMenudenLobiye(); else SemayaDon(); };
            Hud.devamTik = Devam;
            Hud.anaMenuTik = () => { if (agVardiya) AgMenudenLobiye(); else AnaMenuyeDon(); };
            Hud.tekrarTik = () => { if (agVardiya) AgTekrar(); else OyunuBaslat(); };
            Hud.sonrakiTik = () =>
            {
                if (agVardiya) { AgSonraki(); return; }
                // Sonraki şirketten önce Bahamalar Kataloğu: kazanılan komisyonla malzeme ısmarlanır
                if (bolumSira + 1 < bolumler.Length) Hud.MarketAc(() => FaksGoster(bolumSira + 1));
                else Hud.Hikaye(Story.Final, () => Hud.Jenerik(() => { SemayaDon(); Hud.Goster("ana"); }));   // son şirket: final, sonra emeği geçenler
            };
            // Başka sahneden bir bölüm seçilip gelindiyse doğrudan o bölümün faksı açılır
            bool gelindi = bekleyenBolum >= 0;
            int ilk = gelindi ? bekleyenBolum : testModu ? Math.Max(0, Array.FindIndex(bolumler, b => b.sahne == SahneAdi)) : SaveData.Siradaki(bolumler);
            bekleyenBolum = -1;
            BolumSec(ilk);
            OyunuSifirla();
            Hud.Sema(bolumler, bolumSira);
            yaw = -0.35f * Mathf.Rad2Deg; pitch = 0.02f * Mathf.Rad2Deg;
            Time.timeScale = 0;
            if (testModu)
            {
                Speech.etkin = false;
                AudioListener.volume = 0;
                if (trailerModu) StartCoroutine(SahneAdi == Campaign.AnaSahne ? TrailerAna() : TrailerAtlas());
                else StartCoroutine(SahneAdi == Campaign.AnaSahne ? OtomatikTest() : AtlasTesti());
            }
            else if (gelindi && bekleyenOnline)
            {
                // Online vardiya için bu sahneye gelindi: faks yok, doğrudan oyun
                bekleyenOnline = false;
                agVardiya = NetSession.Acik;
                if (agVardiya) OyunuBaslat(); else AgLobiyeDon("Bağlantı koptu.");
            }
            else if (gelindi) FaksGoster(ilk);
        }

        static string SahneAdi => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        /// <summary>Sahne değişirken seçilen bölüm (yeni sahnenin Start'ı okur).</summary>
        static int bekleyenBolum = -1;

        void OnDestroy() { Speech.Sustur(); if (O == this) Time.timeScale = 1; }

        void Update()
        {
            float dt = Mathf.Min(0.05f, GameTime.dt);
            float t = GameTime.t;
            Girdi();
            ManipulasyonKare(dt);
            if (oyun.durum == "oyun")
            {
                // Online istemci: simülasyon kurucuda, burada yalnızca kendi hareketin ve kurucudan gelen ayna (Network/Game.NetworkMirror.cs)
                if (AgIstemci) IstemciGuncelle(dt, t);
                else Guncelle(dt, t);
                OturmaGuncelle();
                if (oyun.durum == "oyun") { Hud.Guncelle(oyun, A, Mesgul ? "" : HedefIpucu(), oyun.hedef != null && !Mesgul, dt, t); Hud.Manipulasyon(this, oyun, t); }
            }
            else OyuncuGuncelle(0, t);
            GameAudio.Ortam(oyun.durum == "oyun" && Hud.Ekran == "oyun" && Time.timeScale > 0, oyun.elektrik, Bolum.mekan);
            MuzikGuncelle();
            GameAudio.Guncelle(dt);
            Hud.Cerceve(dt, t);
            ScreenDisplays.Guncelle(oyun, A, dt, t);
            Ciz(t);
            AgGuncelle();
        }

        // ---------- Girdi ----------
        bool kilitliydi;
        void Girdi()
        {
            if (oyun.durum != "oyun" || yerelMenu) { kilitliydi = false; return; }
            bool kilitli = Cursor.lockState == CursorLockMode.Locked;
            // Esc ya da imleç kilidinin kaybolması = duraklat (HTML'deki pointerlockchange)
            // Telefondayken imleç serbest: kart fareyle (ya da 1-2-3) seçilir, etrafa bakılmaz; Esc mola açar
            if (CagriAcik && !testModu)
            {
                kilitliydi = false;
                if (Input.GetKeyDown(KeyCode.Escape)) Duraklat();
                return;
            }
            // Bilgisayarda yazarken Esc kalkar (mola açmaz)
            if (MiniAcik && kilitli && Input.GetKeyDown(KeyCode.Escape)) { MiniBirak(); kilitliydi = kilitli; return; }
            if (Input.GetKeyDown(KeyCode.Escape) || (kilitliydi && !kilitli && !testModu)) { Duraklat(); return; }
            kilitliydi = kilitli;
            if (!kilitli && !testModu)
            {
                if (Input.GetMouseButtonDown(0)) Kilitle();
                return;
            }
            if (Mesgul) return;   // bilgisayarda ya da telefonda: tuşlar minigame'e / arama kartına gider (Game.Manipulation.cs)
            float h = 1.26f * A.fareHassasiyet * UserSettings.FareCarpan; // HTML: 0.0022 rad/piksel
            yaw += Input.GetAxisRaw("Mouse X") * h;
            pitch = Mathf.Clamp(pitch + Input.GetAxisRaw("Mouse Y") * h * (UserSettings.ters ? -1 : 1), -83f, 83f);
            // Online kurucu: kendi eylemlerine verilen cevap altyazılarını yalnız kendisi görür (AgOlay)
            if (Input.GetMouseButtonDown(0)) NetEvents.Eylem(NetSession.BenimId, EtkilesimTik);
            if (Input.GetKeyDown(KeyCode.E)) NetEvents.Eylem(NetSession.BenimId, EtkilesimE);
            if (Input.GetKeyDown(KeyCode.Q)) NetEvents.Eylem(NetSession.BenimId, Birak);
            if (Input.GetKeyDown(KeyCode.F)) { oyun.fener = !oyun.fener; NetEvents.Yerelde(() => GameAudio.Bip(1400)); }
            if (Input.GetKeyDown(KeyCode.M)) GameAudio.AcKapa();
            if (Input.GetKeyDown(KeyCode.Tab)) EgitimBitir(true);
        }

        void Kilitle()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Birak_Kilit()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void OnApplicationFocus(bool odak)
        {
            if (!odak && oyun.durum == "oyun" && !testModu && !yerelMenu) Duraklat();
        }

        void Duraklat()
        {
            if (agVardiya)
            {
                // Online: oyun durmaz, yalnızca kendi menün açılır
                yerelMenu = true;
                Birak_Kilit();
                Hud.Goster("duraklat");
                return;
            }
            oyun.durum = "duraklat";
            Time.timeScale = 0;
            Birak_Kilit();
            Hud.Goster("duraklat");
            GameAudio.Siren(false); GameAudio.Zil(false);
        }

        void Devam()
        {
            Hud.Goster("oyun");
            if (agVardiya)
            {
                yerelMenu = false;
                kilitliydi = false;
                Kilitle();
                return;
            }
            oyun.durum = "oyun";
            Time.timeScale = 1;
            if (oyun.alarm && oyun.hatKalan <= 0) GameAudio.Siren(true);
            kilitliydi = false;
            Kilitle();
        }

        /// <summary>Duraklatma ekranından ana menüye: mesai iptal, oyun sıfırlanır.</summary>
        void AnaMenuyeDon()
        {
            GameAudio.Siren(false); GameAudio.Zil(false);
            // Bölüm sahnesindeysek ana menü sahnesine dönülür (yoksa menü bu sahnede açılır)
            if (SahneAdi != Campaign.MenuSahnesi && Application.CanStreamedLevelBeLoaded(Campaign.MenuSahnesi))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(Campaign.MenuSahnesi);
                return;
            }
            SemayaDon();
            Hud.Goster("ana");
        }

        // ---------- Kampanya: bölümler, holding şeması, faks ----------
        void BolumleriYukle()
        {
            bolumler = Resources.LoadAll<LevelData>("Levels").OrderBy(b => b.no).ToArray();
            if (bolumler.Length > 0) return;
            // Varlıklar henüz üretilmemiş ("Sahneyi Kur" çalışmadı): koddaki varsayılanlar; ilk bölüm sahnedeki ayarı kullanır
            bolumler = Campaign.Varsayilanlar();
            bolumler[0].ayar = ayar;
        }

        void BolumSec(int sira)
        {
            bolumSira = Mathf.Clamp(sira, 0, bolumler.Length - 1);
            ayar = Bolum.ayar;
            ScreenDisplays.SirketYaz(Bolum);
            MekanUygula(Bolum.mekan);
            RtKontrol();
        }

        void SemayaDon()
        {
            BolumSec(SaveData.Siradaki(bolumler));
            OyunuSifirla();
            Hud.Sema(bolumler, bolumSira);
            Hud.Goster("sema");
        }

        /// <summary>Bölüm başı: kaçan CEO'dan faks + bugünün kuralları. Kilitli bölüm açılmaz.</summary>
        void FaksGoster(int sira)
        {
            if (sira < 0 || sira >= bolumler.Length || !SaveData.Acik(bolumler, sira)) return;
            // Bölümün hikayesi henüz görülmediyse önce o oynar (Esc ile geçilir)
            var hik = Story.Once(bolumler[sira]);
            if (hik != null && !Story.Goruldu(hik) && !testModu && !Hud.HikayeOynuyor)
            {
                Hud.Hikaye(hik, () => FaksGoster(sira));
                return;
            }
            string sahne = bolumler[sira].sahne;
            if (!string.IsNullOrEmpty(sahne) && sahne != SahneAdi)
            {
                if (Application.CanStreamedLevelBeLoaded(sahne))
                {
                    bekleyenBolum = sira;
                    UnityEngine.SceneManagement.SceneManager.LoadScene(sahne);
                    return;
                }
                Debug.LogWarning($"[Borsacı Paniği] '{sahne}' sahnesi derleme listesinde yok; bölüm bu sahnede oynanıyor. Borsacı Paniği → Sahneyi Sıfırdan Kur");
            }
            BolumSec(sira);
            OyunuSifirla();
            Hud.Faks(Bolum, bolumSira, bolumler.Length);
            GameAudio.Faks();
        }

        // ---------- Akış ----------
        public void OyunuBaslat()
        {
            oturum++;
            yerelMenu = false;
            // Online: bölüm ayarının oyuncu sayısına göre ölçeklenmiş kopyası (Network/Game.NetworkScaling.cs); tek oyunculuda bölümün kendisi
            if (agVardiya) ayar = OlcekliAyar(Bolum.ayar, NetSession.vardiyaKisi);
            OyunuSifirla();
            oyun.durum = "oyun";
            Time.timeScale = 1;
            GameAudio.Ugultu(true); GameAudio.Siren(false);
            Hud.Goster("oyun");
            NetEvents.Yerelde(() => Hud.Altyazi($"Hedef: {Bolum.kod} $0. Ama yavaş yavaş... Sarı bölgede kal.", "", 4));   // herkes kendisi görür
            EgitimBaslat();
            kilitliydi = false;
            if (!testModu) Kilitle();
        }

        void OyunuSifirla()
        {
            if (oyun != null) Kalk();
            mini = null; miniPc = -1; CagriKapatYerel();
            aynaGeldi = false;   // online istemci: yeni vardiyanın ilk aynası beklenir
            foreach (var e in esyalar) if (e != null) Destroy(e.gameObject);
            esyalar.Clear();
            parcaciklar.Clear();
            oyun = new GameState
            {
                fiyat = A.baslangicFiyat,
                gFiyat = A.baslangicFiyat,
                alarmSayac = A.alarmSure,
                devreHak = A.devreKesiciHak + Shop.EkDevreKesici,   // yedek sigorta
                pc = Enumerable.Range(0, 3).Select(_ => new PcState { manset = Bolum.IlkManset }).ToArray(),
                raflar = raflar.Select(_ => new ShelfState()).ToArray(),
                odulSonraki = Rnd(A.odulIlk),
                dosyaSayac = 1,
            };
            oyun.mufettis.sonraki = Rnd(A.mufettisIlk);
            KuralSifirla();

            // Sahnede yerleştirilmiş eşyalar her oyunda yerine konur (online istemci eşyaları kurucunun listesinden kurar)
            esyaSayac = 0;
            if (!AgIstemci) foreach (var s in esyaSablonlari) EsyaUret(s.esya, s.konum, s.donus);

            var b = baslangicNoktasi;
            OyuncuyuYerlestir(b.position + AgDogmaKaymasi(b));   // online: herkes ayrı yerde doğar
            yaw = b.eulerAngles.y; pitch = 0.05f * Mathf.Rad2Deg;
            oyuncuHiz = Vector3.zero; bob = 0;
        }

        static float Rnd(Vector2 aralik) => Random.Range(aralik.x, aralik.y);

        void Guncelle(float dt, float t)
        {
            if (!EgitimSaatDurdu)
            {
                float onceDk = ScreenDisplays.MesaiDakika(oyun.gecen, A.sure);
                oyun.gecen += dt;
                SaatCaldi(onceDk, ScreenDisplays.MesaiDakika(oyun.gecen, A.sure));
            }
            EgitimGuncelle(dt);
            // Sarsıntı: anlık sarsıntılar hızla (kare hızından bağımsız) söner; kırmızı bölgede kaldıkça
            // kırmızının derinliğine göre şiddetli bir taban seviyesi korunur, sarıya inince hemen kaybolur
            float hiz = oyun.Hiz(A);
            float taban = hiz >= A.kirmiziAlt && oyun.durdurma <= 0 ? 0.5f + 0.4f * Mathf.Clamp01((hiz - A.kirmiziAlt) / A.kirmiziAlt) : 0;
            oyun.sallanti = Mathf.Max(taban, oyun.sallanti * Mathf.Exp(-dt * 7f));
            if (oyun.sallanti < 0.01f) oyun.sallanti = 0;
            oyun.flas = Mathf.Max(0, oyun.flas - dt * 2.5f);
            oyun.isikTitreme = Mathf.Max(0, oyun.isikTitreme - dt);
            oyun.anahtarSalla = Mathf.Max(0, oyun.anahtarSalla - dt * 4);
            OyuncuGuncelle(dt, t);
            ParcaciklariGuncelle(dt);
            oyun.hedef = HedefBul();
            KuralGuncelle(dt);
            OlaylarGuncelle(dt);
            ManipulasyonGuncelle(dt);
            BorsaGuncelle(dt);
            if (oyun.durum == "oyun" && oyun.gecen >= A.sure) OyunBitti(false, "mesai");
        }

        /// <summary>Oyun zamanlayıcısı: yeni oyun başlayınca eskiler iptal olur.</summary>
        public void Zamanla(Action fn, float saniye) => StartCoroutine(Zamanlayici(fn, saniye, oturum));
        IEnumerator Zamanlayici(Action fn, float saniye, int o)
        {
            // Trailer çekiminde kareler gerçek zamandan yavaş akar: bekleme oyun saatiyle sayılır
            if (trailerModu) for (float g = 0; g < saniye; g += GameTime.dt) yield return null;
            else yield return new WaitForSecondsRealtime(saniye);
            if (o == oturum) fn();
        }

        // ---------- 6. Borsa: fiyat, çöküş hızı, bölgeler, alarm ----------
        void Sabotaj(float miktar, string yazi)
        {
            oyun.m += miktar;
            SabotajKaydet();
            oyun.sallanti = Mathf.Max(oyun.sallanti, 0.12f + miktar * 0.08f);
            Hud.Bildir("▼ " + yazi);
        }

        /// <summary>Saat başları küçük fiş ve bip; mesai bitişine bir saat kala (bölüme göre 16:00, 15:30...) kırmızı uyarı.</summary>
        void SaatCaldi(float onceDk, float simdiDk)
        {
            float bitis = ScreenDisplays.BitisDakika(A.sure);
            string bit = ScreenDisplays.BitisSaati(A.sure);
            if (onceDk < bitis - 60 && simdiDk >= bitis - 60) { GameAudio.Bip(990); Hud.Bildir($"SON BİR SAAT · mesai bitişi {bit}", true); }
            else if (Mathf.FloorToInt(onceDk / 60) != Mathf.FloorToInt(simdiDk / 60) && simdiDk < bitis - 1)
            {
                GameAudio.Bip(990);
                Hud.Bildir($"SAAT {Mathf.FloorToInt(simdiDk / 60)}:00 · mesai bitişi {bit}");
            }
        }

        void BorsaGuncelle(float dt)
        {
            // Kırmızı hatta yatırımcıyla konuşulurken borsa donar: fiyat, çöküş hızı ve alarm cevap verilene
            // (ya da hat kopana) kadar bekler; seçenekler arkada değişen fiyat yüzünden anlamsızlaşmasın
            if (oyun.hatKalan > 0) return;
            float k = Mathf.Log(2) / A.yarilanma;
            oyun.m *= Mathf.Exp(-k * dt);
            oyun.odul *= Mathf.Exp(-dt * Mathf.Log(2) / 7f);
            float s = oyun.Hiz(A);
            string b = oyun.Bolge(A, s);

            // Devre kesici: kırmızıya girince (hak varsa) işlemler durur; fiyat donar, mesai akmaya devam eder
            if (oyun.durdurma <= 0 && b == "kirmizi" && !oyun.alarm && oyun.devreHak > 0 && A.devreKesiciSure > 0)
            {
                oyun.devreHak--; oyun.durdurma = A.devreKesiciSure; oyun.ist.devre++; oyun.sinirT = 0;
                oyun.sallanti = Mathf.Max(oyun.sallanti, 0.3f);
                GameAudio.Duduk(); Zamanla(GameAudio.Duduk, 0.35f);
                Hud.Altyazi($"DEVRE KESİCİ! Hisse çok hızlı düştü, işlemler {Mathf.RoundToInt(A.devreKesiciSure)} sn durduruldu. Bir dahakine affı yok!", "BORSA", 4);
                Hud.Bildir("▌▌ İŞLEMLER DURDURULDU", true);
            }
            if (oyun.durdurma > 0)
            {
                oyun.durdurma -= dt;
                if (oyun.durdurma <= 0) { GameAudio.Bip(990); Hud.Altyazi("İşlemler yeniden başladı. Bu sefer yavaş!", "BORSA", 2.5f); }
            }
            else
            {
                oyun.fiyat = Mathf.Clamp(oyun.fiyat - s * dt, 0, 250);
                if (b == "sari" && !EgitimSaatDurdu) oyun.ist.sari += dt;
            }

            // Ekranlarda görünen değerler: tek fiyat tedbirinde yalnızca aralıklarla güncellenir
            if (oyun.Tedbirli(1))
            {
                oyun.tekFiyatT -= dt;
                if (oyun.tekFiyatT <= 0) { oyun.tekFiyatT = A.tekFiyatAralik; oyun.gFiyat = oyun.fiyat; oyun.gHiz = s; }
            }
            else { oyun.gFiyat = oyun.fiyat; oyun.gHiz = s; }

            oyun.gecmisT += dt;
            if (oyun.gecmisT > 0.5f)
            {
                oyun.gecmisT = 0;
                oyun.gecmis.Add(oyun.gFiyat);
                oyun.gecmisToplam++;
                if (oyun.gecmis.Count > 130) oyun.gecmis.RemoveAt(0);
            }
            if (oyun.durdurma > 0) return; // işlemler dururken alarm da işlemez

            // Alarm: kırmızı bölgede alarm süresi kadar kalınırsa polis baskını
            if (b == "kirmizi")
            {
                // Önce kısa uyarı: sınır aşıldı (polis yok, ceza yok); sarıya dönmezsen Mali Polis alarmı başlar
                if (!oyun.alarm && oyun.sinirT < A.sinirUyari)
                {
                    if (oyun.sinirT <= 0) GameAudio.Bip(660);
                    oyun.sinirT += dt;
                    if (oyun.sinirT < A.sinirUyari) { if (oyun.fiyat <= 0) OyunBitti(true, ""); return; }
                }
                if (!oyun.alarm)
                {
                    oyun.alarm = true; oyun.alarmSayac = A.alarmSure; oyun.ist.alarm++;
                    oyun.alarmdaAcildi = false;
                    // Telefon yalnızca bekleme bittiyse çalar: aynı yalan 45 sn'de bir
                    oyun.telefonCaliyor = oyun.telefonBekle <= 0;
                    Hud.Altyazi(oyun.telefonCaliyor ? "BORSA MANİPÜLASYONU TESPİT EDİLDİ! Kırmızı telefonu aç ya da çöküşü yavaşlat!"
                        : $"BORSA MANİPÜLASYONU! Yatırımcılar {Mathf.CeilToInt(oyun.telefonBekle)} sn önce arandı, telefon susuyor: çöküşü yavaşlat!", "SİSTEM", 4);
                    GameAudio.Siren(true);
                }
                else if (!oyun.telefonCaliyor && !oyun.alarmdaAcildi && oyun.telefonBekle <= 0) oyun.telefonCaliyor = true;   // bekleme alarmda bitti
                // Kırmızı hat açıkken Mali Polis bekler: sayaç durur, siren susar (kırmızı ışıklar sürer)
                GameAudio.Siren(oyun.hatKalan <= 0);
                if (oyun.hatKalan <= 0) oyun.alarmSayac -= dt;
                if (oyun.alarmSayac <= 0) { OyunBitti(false, "polis"); return; }
            }
            else
            {
                oyun.sinirT = 0;
                if (oyun.alarm)
                {
                    oyun.alarm = false; oyun.telefonCaliyor = false;
                    GameAudio.Siren(false);
                    Hud.Altyazi("Alarm sustu. Derin nefes...", "", 2);
                }
            }
            if (oyun.fiyat <= 0) OyunBitti(true, "");
        }

        // ---------- 7. Kaos olayları ----------
        void OlaylarGuncelle(float dt)
        {
            MufettisGuncelle(dt);
            OdulVeSayaclar(dt);
        }

        /// <summary>Müfettiş buzlu camın ardından bakar: ayak sesleri → bakış → gidiş.</summary>
        void MufettisKapida(float dt)
        {
            var mf = oyun.mufettis;
            mf.t += dt;
            if (mf.faz == "yok" && oyun.gecen > mf.sonraki)
            {
                mf.faz = "adim"; mf.t = 0; mf.yakaladi = false;
                GameAudio.Adimlar();
                Hud.Altyazi("(Koridorda ayak sesleri... elindekini bırak!)", "", 3);
            }
            else if (mf.faz == "adim" && mf.t > 3)
            {
                mf.faz = "bakiyor"; mf.t = 0;
                Hud.Altyazi("Müfettiş buzlu camdan bakıyor. Uslu dur.", "", 3.5f);
            }
            else if (mf.faz == "bakiyor")
            {
                // Camdan bütün ofis görünür: elinde kaçak eşya olan ilk oyuncu yakalanır
                if (!mf.yakaladi)
                    foreach (var a in Ajanlar())
                        if (a.kacak && MufettisGoruyor(a.id)) { MufettisYakaladi(Seslen("O elindeki ne öyle?!", a.id), 1, a.id); break; }
                if (mf.t > 4) { mf.faz = "gidiyor"; mf.t = 0; }
            }
            else if (mf.faz == "gidiyor" && mf.t > 2)
            {
                mf.faz = "yok"; mf.sonraki = oyun.gecen + Rnd(A.mufettisAralik);
            }
        }

        void OdulVeSayaclar(float dt)
        {
            // "Şirket ödül aldı!" haberi
            if (oyun.gecen > oyun.odulSonraki && oyun.hatKalan <= 0)   // telefonda borsa donuk: haber kapanınca gelir
            {
                oyun.odulSonraki = oyun.gecen + Rnd(A.odulAralik);
                oyun.odul += A.odulEtki;
                oyun.tvAcik = 7;
                GameAudio.Jingle();
                string metin = Sec(Bolum.odulHaberleri);
                Hud.Altyazi(metin, "TV", 4);
                Speech.Konus(metin, 1.05f);
                Hud.Bildir("▲ HİSSELER FIRLIYOR!", true);
            }
            oyun.tvAcik = Mathf.Max(0, oyun.tvAcik - dt);

            // Bekleme süreleri
            oyun.terminalBekle = Mathf.Max(0, oyun.terminalBekle - dt);
            oyun.telefonBekle = Mathf.Max(0, oyun.telefonBekle - dt);
            foreach (var p in oyun.pc) { p.bekle = Mathf.Max(0, p.bekle - dt); p.zipla = Mathf.Max(0, p.zipla - dt * 6); }
            foreach (var r in oyun.raflar) { r.bekle = Mathf.Max(0, r.bekle - dt); r.kivilcim = Mathf.Max(0, r.kivilcim - dt); }
            oyun.atimlar.RemoveAll(x => oyun.gecen - x >= A.sikismaPencere);

            // Yeni dosya kutuları ve damacana
            oyun.dosyaSayac -= dt;
            if (oyun.dosyaSayac <= 0)
            {
                oyun.dosyaSayac = A.dosyaAralik;
                if (esyalar.Count(e => e.tip == "kutu") < A.dosyaMax)
                {
                    // Boş noktalardan biri; dolu çıkarsa (sonradan konan bir eşya, oyuncu) yakınında boş bir yer aranır
                    var yari = kutuPrefab.GetComponent<BoxCollider>().size / 2;
                    foreach (var n in dosyaNoktalari.Where(n => !esyalar.Any(e => Duz(e.transform.position - n.position) < 0.7f)).OrderBy(_ => Random.value))
                        if (DosyaYeriBul(n.position, yari, out var p))
                        {
                            EsyaUret(kutuPrefab, p + Vector3.up * 0.6f, Quaternion.Euler(0, Random.Range(0f, 360f), 0));
                            break;
                        }
                }
            }
            if (oyun.damacanaSayac > 0)
            {
                oyun.damacanaSayac -= dt;
                if (oyun.damacanaSayac <= 0 && !esyalar.Any(e => e.tip == "damacana"))
                {
                    EsyaUret(damacanaPrefab, sebilUstu.position + Vector3.up * 0.4f, sebilUstu.rotation);
                    Hud.Altyazi("Sebile yeni damacana geldi.", "", 2);
                }
            }

            GameAudio.Zil(oyun.telefonCaliyor);
            SurekliEfektler(dt);
        }

        /// <summary>Durumdan doğan efektler (her kare): sıkışık öğütücünün dumanı, ıslak rafların kıvılcımı. İstemci de çizer.</summary>
        void SurekliEfektler(float dt)
        {
            // Sıkışmış öğütücü duman çıkarır
            if (oyun.sikisik && Random.value < dt * 14)
                Parcacik(OgutucuNokta(Random.Range(-0.15f, 0.15f), 1.0f, 0),
                    new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0.4f, 0.9f), Random.Range(-0.2f, 0.2f)),
                    new Color(0.35f, 0.35f, 0.36f), 2.5f, 0.08f, -0.2f);
            // Islak raflar kıvılcım saçar
            for (int i = 0; i < oyun.raflar.Length; i++)
            {
                if (oyun.raflar[i].kivilcim > 0 && Random.value < dt * 20)
                {
                    Parcacik(RafOnu(i, Random.Range(0.4f, 1.9f), Random.Range(-0.3f, 0.3f)),
                        new Vector3(Random.Range(-2f, -0.5f), Random.Range(0f, 2f), Random.Range(-1f, 1f)),
                        new Color(1, 0.85f, 0.3f), 0.4f, 0.025f, 9.8f, 1);
                    if (Random.value < 0.3f) oyun.flas = Mathf.Max(oyun.flas, 0.5f);
                }
            }
        }

        /// <param name="kat">Kaç şüphe yazılır (içeride sabotajı suçüstü görürse 2)</param>
        /// <param name="kim">Yakalanan oyuncu (online): kırmızı flaş yalnız onun ekranında; şüphe takımın</param>
        void MufettisYakaladi(string soz, int kat = 1, ulong? kim = null)
        {
            oyun.mufettis.yakaladi = true;
            int once = oyun.supheler;
            oyun.supheler = Mathf.Min(A.supheMax, oyun.supheler + kat);
            // Müfettişin sözü herkese (bir oyuncunun eylemi işlenirken bile), flaş yalnız yakalanana
            NetEvents.Eylem(NetEvents.HERKES, () =>
            {
                GameAudio.Duduk();
                Hud.Altyazi(soz, "MÜFETTİŞ", 3);
                Speech.Konus(soz, 0.95f);
            });
            NetEvents.Eylem(kim ?? NetSession.BenimId, Hud.Goruldu);
            if (oyun.supheler >= A.supheMax) { Zamanla(() => OyunBitti(false, "mufettis"), 1.2f); return; }
            // Her şüphe sıradaki SPK tedbirini getirir (müfettişin sözü okunduktan sonra)
            var yeni = Enumerable.Range(once, oyun.supheler - once).ToArray();
            string ad = string.Join(" + ", yeni.Select(i => GameState.TEDBIRLER[Mathf.Min(i, GameState.TEDBIRLER.Length - 1)]));
            string aciklama = string.Join(" ", yeni.Select(TedbirAciklama));
            Zamanla(() =>
            {
                Hud.Altyazi($"SPK TEDBİRİ: {ad}! {aciklama}", "SPK", 4);
                Hud.Bildir("■ SPK TEDBİRİ: " + ad, true);
                Hud.SpkTedbiri(ad, aciklama, oyun.supheler, A.supheMax);
                GameAudio.Bip(330);
            }, 3f);
        }

        string TedbirAciklama(int adim) => adim switch
        {
            0 => $"Geri alım bekleme süresi artık {A.brutTakasCarpan:0.#} kat.",
            1 => $"Fiyat ekranları yalnızca {Mathf.RoundToInt(A.tekFiyatAralik)} sn'de bir güncellenecek.",
            _ => "Sahte haber kanalları kapatıldı.",
        };

        void ElektrikKes() => ElektrikKes(true);

        /// <summary>sartel: şartel attı (oyuncu kaldırmalı); false ise planlı kesinti, kendiliğinden gelir.</summary>
        void ElektrikKes(bool sartel)
        {
            if (!oyun.elektrik) return;
            oyun.elektrik = false;
            GameAudio.Sartel(false);
            GameAudio.Ugultu(false);
            if (sartel) Hud.Altyazi("Şartel attı! Sunucu odasının kuzey duvarındaki sigorta kutusuna git. [F] el feneri", "", 5);
        }

        void ElektrikVer()
        {
            oyun.elektrik = true;
            oyun.isikTitreme = 0.8f;
            GameAudio.Sartel(true);
            GameAudio.Ugultu(true);
            Hud.Altyazi("Elektrik geldi.", "", 2);
            UyandirHepsini();
        }

        void UyandirHepsini() { foreach (var e in esyalar) if (e != null && !e.rb.isKinematic) e.rb.WakeUp(); }

        void OyunBitti(bool kazandi, string neden)
        {
            if (oyun.durum != "oyun") return;
            // Online kurucu: herkes son durumla aynı gazeteyi açar; buradaki sesler ve ekran yalnız yerelde
            if (NetSession.Kurucu && agVardiya) AgBittiYolla(kazandi, neden);
            NetEvents.Yerelde(() => OyunBittiYerel(kazandi, neden));
        }

        void OyunBittiYerel(bool kazandi, string neden)
        {
            oyun.durum = "son";
            egitimAdim = -1; Hud.EgitimGizle();
            oturum++;
            Time.timeScale = 0;
            GameAudio.Siren(false); GameAudio.Zil(false);
            if (kazandi) GameAudio.Kazandi(); else GameAudio.Kaybetti();
            Birak_Kilit();
            var b = Bolum;
            int sariOran = Mathf.RoundToInt(100 * oyun.ist.sari / Mathf.Max(1, oyun.gecen));
            string unvan = sariOran >= 65 ? "KONTROLLÜ ÇÖKÜŞ USTASI" : sariOran >= 40 ? "TELAŞLI AMA ETKİLİ" : "ŞANS ESERİ İFLAS";
            // Yıldızlar: batırmak + sarıda kalmak + şirketin görevi (yalnızca batırınca sayılır)
            bool sariTamam = sariOran >= A.yildizSari, gorevTamam = b.GorevTamam(oyun);
            int yildiz = kazandi ? 1 + (sariTamam ? 1 : 0) + (gorevTamam ? 1 : 0) : 0;
            bool yeniRekor = yildiz > SaveData.Yildiz(b);
            // Online vardiya yalnız kurucunun kampanya kaydına işlenir; Bahamalar hesabına işlenmez (katalog ileride takım teçhizatı)
            if (!testModu && !kayitYok && (!agVardiya || NetSession.Kurucu)) SaveData.Yaz(b, kazandi, yildiz, sariOran);
            // Bahamalar hesabı: bu mesaide ilk kez kazanılan yıldızların komisyonu (Shop.cs)
            int komisyon = kazandi && !agVardiya ? Shop.YildizOde(b, new[] { true, sariTamam, gorevTamam }) : 0;
            string baslik, alt, metin, manset;
            if (kazandi)
            {
                baslik = "RESMİ İFLAS İLAN EDİLDİ";
                alt = unvan;
                metin = b.kazanmaMetni;
                manset = sariOran >= 80 ? b.mansetUsta : b.mansetBatti;
            }
            else if (neden == "polis")
            {
                baslik = "POLİS BASKINI"; alt = "Çöküş fazla hızlıydı.";
                metin = "Mali Polis grafiğe baktı, “manipülasyon” dedi ve buzlu camlı kapıyı omuzla kırdı. Faks makinesinin arkasına saklanmak işe yaramadı.";
                manset = b.mansetPolis;
            }
            else if (neden == "mesai")
            {
                baslik = "MESAİ BİTTİ"; alt = "Çöküş fazla yavaştı.";
                metin = $"Hisseler hâlâ ${ScreenDisplays.F2(oyun.fiyat)}. Müfettişler içeri girdiğinde sen hâlâ öğütücüyle boğuşuyordun.";
                manset = b.mansetMesai;
            }
            else
            {
                baslik = "İŞLEM YASAĞI"; alt = $"Müfettiş {A.supheMax} kez gördü, SPK fişi çekti.";
                metin = "Buzlu camın ardındaki gölge sonunda kapıyı açtı: “O kutularda ne var bakalım?”";
                manset = b.mansetYasak;
            }
            string tarz = Tarz(kazandi, sariOran);
            string[] tp = tarz.Split(new[] { " · " }, StringSplitOptions.None);
            string soz = tp[0] switch
            {
                "CERRAH" => "\"Milimetrik bir çöküş. Grafiğe bakan hiçbir şey göremedi.\"",
                "ISLAK İMZA" => "\"Bu stajyer sunucuları sevmiyor. Damacanalar boşa gitmedi.\"",
                "KÂĞIT CANAVARI" => "\"Öğütücünün dumanı Levent'ten görüldü.\"",
                "TROL ÇİFTLİĞİ" => "\"Forumlar hâlâ çalkalanıyor. Kimse kaynağı bulamadı.\"",
                "TATLI DİL" => "\"Telefonda herkesi ikna etti. Yatırımcılar hâlâ sakin.\"",
                "SESSİZ SEDASIZ" => "\"Tek bir alarm bile çalmadı. Ustaca.\"",
                _ => kazandi ? "\"Hevesli ama acemi. Yine de batırdı.\"" : "\"Hevesli ama sabırsız.\"",
            };
            string gorevEtiket = b.gorev switch
            {
                MissionType.DosyaOgut => "DOSYA", MissionType.SahteHaber => "HABER", MissionType.SunucuIslat => "SUNUCU",
                MissionType.AlarmsizBitir => "ALARMSIZ", _ => "GÖRÜNMEZ",
            };
            bool sonrakiVar = kazandi && bolumSira + 1 < bolumler.Length;
            Hud.SonEkrani(new GameOverInfo
            {
                kazandi = kazandi, neden = neden, bolum = b, sonrakiVar = sonrakiVar, final = kazandi && bolumSira + 1 >= bolumler.Length,
                manset = manset,
                spot = kazandi ? $"{b.kod} mesai bitmeden $0,00'da işlem gördü. Mali Polis grafikte \"hiçbir anormallik\" bulamadı."
                    : neden == "polis" ? $"Hisse fazla hızlı eridi; borsa \"manipülasyon\" alarmı verdi, polis {Mathf.RoundToInt(A.alarmSure)} saniyede kapıdaydı."
                    : neden == "mesai" ? $"Saat {ScreenDisplays.BitisSaati(A.sure)}, mesai bitti; {b.kod} hâlâ ${ScreenDisplays.F2(oyun.fiyat)}'da işlem görüyor."
                    : $"Müfettiş {A.supheMax} kez gördü; SPK {b.kod} hisselerinde işlemleri durdurdu.",
                metin = metin + (sonrakiVar ? $"\n\nHoldingde sıradaki iştirak: {bolumler[bolumSira + 1].sirket}." : "")
                    + (agVardiya ? $"\n\nVardiyadakiler: {string.Join(", ", NetSession.oyuncular.Select(o => o.ad))}." : ""),
                tablo = new[]
                {
                    ("Saat", ScreenDisplays.MesaiSaati(oyun.gecen, A.sure) + " / " + ScreenDisplays.BitisSaati(A.sure)),
                    ("Son fiyat", "▼ $" + ScreenDisplays.F2(oyun.fiyat)),
                    ("Sarı bölgede", "%" + sariOran),
                    ("İmha edilen dosya", oyun.ist.dosya.ToString()),
                    ("Sahte haber", oyun.ist.haber.ToString()),
                    ("Islatılan sunucu", oyun.ist.damacana.ToString()),
                    ("Alarm / telefon", oyun.ist.alarm + " / " + oyun.ist.telefon),
                },
                analistBaslik = tp[0],
                analistSoz = soz,
                yildizlar = new[] { kazandi, kazandi && sariTamam, kazandi && gorevTamam },
                yildizEtiket = new[] { "BATTI", $"SARIDA\n%{sariOran}", $"{gorevEtiket}\n{b.GorevIlerleme(oyun)}" },
                not = agVardiya && !NetSession.Kurucu ? "Kurucunun kararını bekle.\nEsc: lobiye dön."
                    : kazandi ? (komisyon > 0 ? $"Bahamalar hesabına +${komisyon}.\nKatalog seni bekliyor." : yeniRekor ? "Yeni rekor!\nHolding şemasına işlendi." : "Holding şemasına işlendi.")
                    : neden == "polis" ? "Çöküş fazla hızlıydı.\nYavaş batır: sarı bölgede kal."
                    : neden == "mesai" ? "Çöküş fazla yavaştı.\nDaha çok sabotaj: dosya, haber, damacana."
                    : "Müfettiş fazla gördü.\nKaçak eşyayla camın önünden geçme.",
            });
        }

        /// <summary>İstatistiklerden oyun tarzı etiketi (Hotline Miami'deki gibi).</summary>
        string Tarz(bool kazandi, int sariOran)
        {
            var s = oyun.ist;
            if (kazandi && sariOran >= 80) return "CERRAH · milimetrik çöküş";
            if (s.damacana >= 3) return "ISLAK İMZA · sunucu düşmanı";
            if (s.dosya >= 10) return "KÂĞIT CANAVARI";
            if (s.haber >= 4) return "TROL ÇİFTLİĞİ";
            if (s.telefon >= 3) return "TATLI DİL · telefon ustası";
            if (kazandi && s.alarm == 0) return "SESSİZ SEDASIZ";
            return "STAJYER";
        }
    }
}

using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Üçüncü yıldızı veren, şirkete özel görev.</summary>
    public enum MissionType { DosyaOgut, SahteHaber, SunucuIslat, AlarmsizBitir, SupheyeDusmeden }

    /// <summary>Odanın giydirmesi: "Sahneyi Kur" her biri için sahnede bir dekor grubu kurar.</summary>
    public enum LocationType { Ofis, Garaj, KontrolOdasi, Havalimani }

    /// <summary>Bölümün kalıcı kuralı: her yeni şirket bir yeni mekanik getirir.</summary>
    public enum LevelRule { Yok, ModemKopmasi, PlanliKesinti, Devriye }

    /// <summary>
    /// Bir bölüm = batırılacak bir şirket: denge sayıları, şirkete özel metinler, görev ve faks.
    /// Kampanya Resources/Levels altındaki varlıklardan "no" sırasıyla kurulur; "Sahneyi Kur" eksik
    /// varlıkları Campaign.cs'teki varsayılanlardan üretir. Yeni bölüm: Create → Borsacı Paniği → Bölüm.
    /// </summary>
    [CreateAssetMenu(menuName = "Borsacı Paniği/Bölüm", fileName = "Bolum")]
    public class LevelData : ScriptableObject
    {
        [Header("Şirket")]
        [Tooltip("Kampanyadaki sıra; holding şemasında bu sırayla dizilir")] public int no = 1;
        public string sirket = "İflas Holding";
        [Tooltip("Borsa ekranındaki resmi unvan")] public string unvan = "İFLAS HOLDİNG A.Ş.";
        public string kod = "İFLS";
        public string yil = "1999";
        [Tooltip("Kapı camındaki şirket adı")] public string kapi = "İFLAS HOLDİNG";
        [Tooltip("Kapı camında şirket adının altındaki yazı")] public string kapiAlt = "ALIM-SATIM";
        [Tooltip("Ofis bilgisayarlarının ağ adı")] public string ag = "İFLAS-NET 98";
        [Tooltip("Öğütülen belgelerin rengi")] public Color belgeRengi = new Color(0.93f, 0.92f, 0.86f);

        [Header("Mekan ve kural")]
        [Tooltip("Bölümün geçtiği sahne: Game (eski ofis) ya da GameFriday (yeni plan)")] public string sahne = Campaign.AnaSahne;
        public LocationType mekan = LocationType.Ofis;
        [Tooltip("Ayarları Denge altındaki 'Bölüm kuralı' başlıklarında")] public LevelRule kural = LevelRule.Yok;

        [Header("Denge (oynarken Oyun nesnesinin Inspector'ında da görünür)")]
        public GameSettings ayar = new GameSettings();

        [Header("Üçüncü yıldız")]
        public MissionType gorev = MissionType.DosyaOgut;
        [Tooltip("Sayılı görevlerde hedef (ör. öğütülecek dosya sayısı)")] public int gorevHedef = 6;

        [Header("Bölüm başındaki faks")]
        public string faksGonderen = "+1 242 ••• •• · NASSAU, BAHAMALAR";
        [TextArea(3, 8)] public string faksMetni =
            "Sevgili stajyer,\nBen biraz tatildeyim. Uzun bir tatil. Benim yerime İFLS'yi $0'a indir; kasada zaten para yok.\n" +
            "Dosyaları öğütücüye at, bilgisayarlardan sahte haber bas, damacanayı sunuculara fırlat. Ama yavaş! " +
            "Alarm çalarsa kırmızı telefonu aç, terminalden geri alım yap.\nŞirket batınca sıradaki iştirakte görüşürüz.";
        public string faksImza = "— C.E.O. (eski)";

        [Header("Ekran ve olay metinleri")]
        public string tvKayan = "YILIN ŞİRKETİ: İFLAS HOLDİNG";
        public string[] odulHaberleri =
        {
            "Son dakika! İflas Holding 'Yılın Şirketi' ödülünü aldı!",
            "Son dakika! İflas Holding'e 'En Güvenilir Marka' ödülü!",
            "Son dakika! Analistler İflas Holding için 'güçlü al' diyor!",
        };
        [Tooltip("İlki bilgisayarlardaki taslak gönderidir")] public string[] pcMansetleri = { "CEO KAÇTI!!!", "KASADA PARA YOK", "İFLAS KAPIDA", "BİLANÇO SAHTE" };
        public string[] haberSatirlari =
        {
            "#CEOKaçtı gündemin bir numarasında!",
            "Forumlar çalkalanıyor: 'İflas Holding'in kasası boş!'",
            "'CEO havalimanında görüldü' haberi yayıldı.",
            "Teletekst sayfa 404: 'İflas Holding batıyor mu?'",
        };
        public string[] telefonYalanlari =
        {
            "Alo?! Hisseler mi eriyor? Yok canım, piyasa düzeltme yapıyor!",
            "Her şey kontrol altında, büyüyoruz!",
            "Kriz mi? Hayır hayır, bu bir strateji. Çok gizli bir strateji.",
            "CEO mu? Toplantıda. Uzun bir toplantı. Bahamalar'da.",
        };

        [Header("Oyun sonu: metin ve gazete manşetleri")]
        [TextArea(2, 4)] public string kazanmaMetni = "İFLS $0.00'da. Müfettişler içeri girdiğinde bulacakları tek şey boş bir ofis, ıslak sunucular ve soğumuş bir kahve olacak.";
        [Tooltip("Sarı bölgede %80 ve üstü")] public string mansetUsta = "USTACA BİR İFLAS: İFLS SESSİZCE SIFIRA İNDİ";
        public string mansetBatti = "İFLAS HOLDİNG BATTI, YATIRIMCILAR ŞOKTA";
        public string mansetPolis = "MALİ POLİS İFLAS HOLDİNG'E BASKIN YAPTI";
        public string mansetMesai = "İFLS DİRENÇLİ ÇIKTI: HİSSE HÂLÂ AYAKTA";
        public string mansetYasak = "SPK'DAN İFLAS HOLDİNG'E İŞLEM YASAĞI";

        public string IlkManset => pcMansetleri != null && pcMansetleri.Length > 0 ? pcMansetleri[0] : "CEO KAÇTI!!!";

        public string GorevYazi => gorev switch
        {
            MissionType.DosyaOgut => $"{gorevHedef} gizli dosyayı öğüt",
            MissionType.SahteHaber => $"{gorevHedef} sahte haber yay",
            MissionType.SunucuIslat => $"Sunucuları {gorevHedef} kez ıslat",
            MissionType.AlarmsizBitir => "Polis alarmı hiç çalmasın",
            _ => "Müfettiş seni hiç görmesin",
        };

        bool SayiliGorev => gorev == MissionType.DosyaOgut || gorev == MissionType.SahteHaber || gorev == MissionType.SunucuIslat;

        int GorevSayisi(GameState o) => gorev switch
        {
            MissionType.DosyaOgut => o.ist.dosya,
            MissionType.SahteHaber => o.ist.haber,
            MissionType.SunucuIslat => o.ist.damacana,
            MissionType.AlarmsizBitir => o.ist.alarm,
            _ => o.supheler,
        };

        public bool GorevTamam(GameState o) => SayiliGorev ? GorevSayisi(o) >= gorevHedef : GorevSayisi(o) == 0;
        public string GorevIlerleme(GameState o) => SayiliGorev ? $"{Mathf.Min(GorevSayisi(o), gorevHedef)}/{gorevHedef}" : GorevTamam(o) ? "tamam" : "olmadı";
    }
}

namespace BorsaciPanigi
{
    /// <summary>Hikayeyi anlatan belge türleri: hepsi masaya düşen birer eşya.</summary>
    public enum DocumentType { Teletekst, Gazete, Faks, Polaroid, Rapor, Pager }

    /// <summary>
    /// Hikayenin bir adımı: masaya bir belge gelir. Alanların anlamı türe göre:
    /// Teletekst: ust = saat, baslik = mavi şerit, metin = satırlar, alt = kayan bant ·
    /// Gazete: ust = tarih, baslik = manşet, metin = spot, gorsel = baskı fotoğrafı ·
    /// Faks: ust = başlık satırı, metin, alt = imza · Polaroid: gorsel, metin = el yazısı ·
    /// Rapor (Mali Polis iç yazışması): baslik = konu, metin, gorsel = fotokopi · Pager: ust = saat, metin = mesaj satırları.
    /// </summary>
    public class StoryFrame
    {
        public DocumentType tur;
        public string gorsel, ust, baslik, metin, alt;
    }

    public class StoryScene
    {
        public string anahtar, kartUst, kartAd;
        public StoryFrame[] kareler;
    }

    /// <summary>
    /// Bölümler arası hikaye: belgeler masaya sırayla düşer, okunur, kenardaki yığına itilir.
    /// Her sahne bir kez kendiliğinden oynar (PlayerPrefs), her an Esc ile geçilir.
    /// Fotoğraflar docs/Design/kaynak/hikaye: _ht gazete baskısı, _fk fotokopi, ötekiler polaroid.
    /// </summary>
    public static class Story
    {
        const string KAYAN = "İFLS 100,00 ■   PTKY 41,20 ▲   KSNT 77,05 ■   FRAR 63,40 ▼   DOLAR 438.120 TL ▲";

        public static readonly StoryScene Giris = new StoryScene
        {
            anahtar = "giris", kartUst = "Giriş · Ekim 1999", kartAd = "İflas Holding",
            kareler = new[]
            {
                new StoryFrame { tur = DocumentType.Teletekst, ust = "23.10.99 02:40", baslik = "SON DAKİKA: İFLAS HOLDİNG CEO'SU KAYIP",
                    metin = "CEO gece yarısı özel jetle ülkeden ayrıldı.\nŞirket kasasının boş olduğu iddia ediliyor.\nHolding henüz açıklama yapmadı.", alt = KAYAN },
                new StoryFrame { tur = DocumentType.Gazete, gorsel = "h1_jet_ht", ust = "24 Ekim 1999 Pazar\nFiyatı: 150.000 TL", baslik = "CEO kaçtı, kasa boş",
                    metin = "İflas Holding'in CEO'su cumartesi gecesi iki çantayla özel jete binerken görüntülendi. Yönetim katında yalnızca bir stajyer kaldı." },
                new StoryFrame { tur = DocumentType.Polaroid, gorsel = "h1_masa", metin = "makam odası, pazartesi. kasa tertemiz." },
                new StoryFrame { tur = DocumentType.Faks, ust = "25-10-99 17:52 · +1 242 ••• •• NASSAU · S.01/01",
                    metin = "Stajyer,\nKasada para yok, hissede değer var. Holdingin dört iştirakini sırayla batır. Ama yavaş. Kimse anlamasın.", alt = "C.E.O." },
            },
        };

        public static readonly StoryScene PatikoyOncesi = new StoryScene
        {
            anahtar = "ara1", kartUst = "Ara sahne · Şirket 2", kartAd = "Patiköy.com",
            kareler = new[]
            {
                new StoryFrame { tur = DocumentType.Gazete, gorsel = "h1_masa_ht", ust = "26 Ekim 1999 Salı\nFiyatı: 150.000 TL", baslik = "İflas Holding sessizce battı",
                    metin = "Uzmanlar düşüşü 'ders kitabı gibi' buldu. Mali Polis inceleme başlatmadı. Şirketin stajyerine ulaşılamadı." },
                new StoryFrame { tur = DocumentType.Polaroid, gorsel = "h2_concorde", metin = "Londra, Concorde salonu. sırada: dot-com" },
                new StoryFrame { tur = DocumentType.Teletekst, ust = "14.03.00 09:30", baslik = "DOT-COM ÇILGINLIĞI: PATİKÖY.COM UÇUŞTA",
                    metin = "Çorap Köpek maskotlu mama sitesi halka açıldı.\nŞirket her pakette zarar ediyor.\nAnalistler: 'Önemli olan büyüme.'",
                    alt = "PTKY 41,20 ▲ +%38   İFLS 0,00 ■ BATTI   NASDAQ 5.048 ▲   DOLAR 642.300 TL ▲" },
                new StoryFrame { tur = DocumentType.Pager, ust = "17:51", metin = "PTKY'YE GEÇ.\nMODEMLERİ KOPUK,\nDİKKAT. -CEO" },
            },
        };

        public static readonly StoryScene KesintronOncesi = new StoryScene
        {
            anahtar = "ara2", kartUst = "Ara sahne · Şirket 3", kartAd = "Kesintron Enerji",
            kareler = new[]
            {
                new StoryFrame { tur = DocumentType.Polaroid, gorsel = "h3_corap", metin = "Patiköy kapandı. Çorap Köpek, sahipsiz." },
                new StoryFrame { tur = DocumentType.Rapor, gorsel = "h3_dedektif_fk", baslik = "İFLS ve PTKY çöküşleri",
                    metin = "İki grafik de 'fazla düzgün' düşmüş. İkisinde de mesai bitimine dakikalar kala sıfır. Ortak nokta: aynı stajyer olabilir. Takibe alındı." },
                new StoryFrame { tur = DocumentType.Teletekst, ust = "19.02.01 18:15", baslik = "KESİNTRON: PLANLI KESİNTİLER BAŞLIYOR",
                    metin = "Şehrin bazı bölgelerinde akşam saatlerinde\nelektrik kesilecek.\nKesintron: 'Şebekeyi dinlendiriyoruz.'",
                    alt = "KSNT 77,05 ■   PTKY 0,00 ■ BATTI   İFLS 0,00 ■ BATTI   DOLAR 685.000 TL ▲" },
            },
        };

        public static readonly StoryScene FirarOncesi = new StoryScene
        {
            anahtar = "ara3", kartUst = "Ara sahne · Şirket 4", kartAd = "Firar Havayolları",
            kareler = new[]
            {
                new StoryFrame { tur = DocumentType.Gazete, gorsel = "h3_karartma_ht", ust = "23 Şubat 2001 Cuma\nFiyatı: 250.000 TL", baslik = "Kesintron'da kontrollü karartma",
                    metin = "Enerji devi bir gecede sıfırlandı. Ofiste yalnızca öğütülmüş bilançolar ve titreyen bir floresan kaldı." },
                new StoryFrame { tur = DocumentType.Rapor, gorsel = "h4_fener_fk", baslik = "Müfettişlere yeni talimat",
                    metin = "Buzlu camdan bakmak yetmiyor. Bundan sonra müfettişler içeri girecek, gerekirse fenerle. Şüpheli stajyer gözden kaçırılmasın." },
                new StoryFrame { tur = DocumentType.Polaroid, gorsel = "h4_pist", metin = "kapı 7. uçak bekliyor." },
                new StoryFrame { tur = DocumentType.Pager, ust = "17:49", metin = "SON İŞTİRAK.\nUÇAĞIM DA ONLARIN.\nACELE ET :) -CEO" },
            },
        };

        public static readonly StoryScene Final = new StoryScene
        {
            anahtar = "final", kartUst = "Final · Haziran 2001", kartAd = "Holding tarihe karıştı",
            kareler = new[]
            {
                new StoryFrame { tur = DocumentType.Gazete, gorsel = "h5_pano_ht", ust = "10 Haziran 2001 Pazar\nFiyatı: 250.000 TL", baslik = "Holding tarihe karıştı",
                    metin = "Dört iştirak, dört kusursuz çöküş. Borsa yetkilileri 'kimse bir şey fark etmedi' dedi." },
                new StoryFrame { tur = DocumentType.Rapor, gorsel = "h5_kapi_fk", baslik = "Dosya kapatıldı",
                    metin = "Ofise girildiğinde kimse yoktu. Masada yalnızca titreyen bir pager bulundu. Şüpheli: bulunamadı." },
                new StoryFrame { tur = DocumentType.Pager, ust = "18:01", metin = "TEŞEKKÜRLER STAJYER\nUÇAK DOLUYDU\n-C.E.O. BAHAMALAR" },
            },
        };

        /// <summary>Bölümden önce oynayan sahne (bölüm no 1-4), yoksa null.</summary>
        public static StoryScene Once(LevelData b) => b == null ? null : b.no switch
        {
            1 => Giris,
            2 => PatikoyOncesi,
            3 => KesintronOncesi,
            4 => FirarOncesi,
            _ => null,
        };

        public static readonly string[] GORSELLER =
        {
            "h1_jet_ht", "h1_masa", "h1_masa_ht", "h2_concorde", "h3_corap", "h3_dedektif_fk", "h3_karartma_ht",
            "h4_fener_fk", "h4_pist", "h5_pano_ht", "h5_kapi_fk",
        };

        const string K = "BorsaciPanigi.hikaye.";
        public static bool Goruldu(StoryScene s) => UnityEngine.PlayerPrefs.GetInt(K + s.anahtar, 0) == 1;
        public static void Isaretle(StoryScene s) { UnityEngine.PlayerPrefs.SetInt(K + s.anahtar, 1); UnityEngine.PlayerPrefs.Save(); }
    }
}

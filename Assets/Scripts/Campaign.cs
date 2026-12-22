using System;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Holdingin batırılacak şirketleri (varsayılanlar). "Sahneyi Kur" bunları Resources/Levels altına
    /// varlık olarak yazar; varlık zaten varsa dokunmaz, yani Inspector'daki değişikliklerin korunur.
    /// Varlıklar yoksa oyun doğrudan bu listeyi kullanır.
    /// Her şirketin kendi mekanı (SceneBuilder.Locations.cs) ve tek bir yeni kuralı (Game.Location.cs) var.
    /// </summary>
    public static class Campaign
    {
        /// <summary>Ana menü sahnesi (Splash sonrası açılır; şirket seçilince bölüm sahnesi yüklenir).</summary>
        public const string MenuSahnesi = "MainMenu";
        public const string AnaSahne = "Game";
        /// <summary>Ekibin "Cuma 17:57" planı (3. bölümden sonrası).</summary>
        public const string AtlasSahnesi = "GameFriday";

        public static LevelData[] Varsayilanlar() => new[]
        {
            Yeni("IflasHolding", b => { }), // alanların varsayılanları bu bölüm
            Yeni("Patikoy", b =>
            {
                b.no = 2; b.sirket = "Patiköy.com"; b.unvan = "PATİKÖY.COM A.Ş."; b.kod = "PTKY"; b.yil = "2000";
                b.kapi = "PATİKÖY.COM"; b.kapiAlt = "GİRİŞİM OFİSİ"; b.ag = "PATİ-NET 2000";
                b.belgeRengi = new Color(0.98f, 0.84f, 0.88f);
                b.ayar.sure = 162f;   // mesai 16:30'da biter (ScreenDisplays.SAAT_SANIYE)
                b.ayar.botYukselis = 0.28f; b.ayar.odulEtki = 2f; b.ayar.odulIlk = new Vector2(30, 42); b.ayar.odulAralik = new Vector2(28, 40);
                b.mekan = LocationType.Garaj; b.kural = LevelRule.ModemKopmasi;
                b.gorev = MissionType.SahteHaber; b.gorevHedef = 4;
                b.faksGonderen = "+44 20 ••• · LONDRA, CONCORDE SALONU";
                b.faksMetni = "Stajyer,\nPatiköy.com'dasın: garajdan bozma bir dot-com. Bütün şirket tek bir çevirmeli modemle bağlı ve hat sık sık kopuyor. " +
                    "Hat kopunca alım botları susar, hisse kendi kendine kayar; terminalden geri alım da yapamazsın.\n" +
                    "Modemin fişini sen de çekebilirsin. Ama çektiğin anda frenin de gider.";
                b.faksImza = "— C.E.O. (Concorde'da, 2A)";
                b.tvKayan = "PATİKÖY.COM: ÇORAP KÖPEK HER EVDE!";
                b.odulHaberleri = new[]
                {
                    "Son dakika! Patiköy.com'un maskotu Çorap Köpek reklam ödülü aldı!",
                    "Son dakika! Patiköy.com'a 'internetin geleceği' unvanı!",
                    "Son dakika! Analistler: 'Mama internetten satılır, Patiköy uçar!'",
                };
                b.pcMansetleri = new[] { "MAMA ZARARINA SATILIYOR", "SİTE ÇÖKTÜ", "MASKOT İSTİFA ETTİ", "KARGO BEDAVA KASA BOŞ" };
                b.haberSatirlari = new[]
                {
                    "#ÇorapKöpekAğlıyor gündemin bir numarasında!",
                    "Forumlar: 'Patiköy her mama paketinde para kaybediyor!'",
                    "'Patiköy'ün deposu bomboş' fotoğrafı yayıldı.",
                    "Teletekst: 'Dot-com balonu patlıyor mu?'",
                };
                b.telefonYalanlari = new[]
                {
                    "Zarar mı? Hayır, bu bir büyüme yatırımı!",
                    "Kullanıcı sayımız katlanıyor! Para mı? O sonra gelir.",
                    "Çorap Köpek mi? Kendisi motivasyon koçumuz.",
                    "Kâr etmek geçen yüzyılda kaldı, biz vizyon satıyoruz!",
                };
                b.kazanmaMetni = "PTKY $0.00'da. Geriye bir depo dolusu çorap kukla ve 'İnternet Çağı' yazan bir pankart kaldı.";
                b.mansetUsta = "DOT-COM BALONU KUSURSUZ SÖNDÜ";
                b.mansetBatti = "PATİKÖY.COM KAPANDI, ÇORAP KÖPEK SAHİPSİZ";
                b.mansetPolis = "MALİ POLİS PATİKÖY'ÜN GARAJINA BASKIN YAPTI";
                b.mansetMesai = "PATİKÖY HİSSESİ HÂLÂ HAVLIYOR";
                b.mansetYasak = "SPK'DAN PATİKÖY.COM'A İŞLEM YASAĞI";
            }),
            Yeni("Kesintron", b =>
            {
                b.no = 3; b.sirket = "Kesintron Enerji"; b.unvan = "KESİNTRON ENERJİ A.Ş."; b.kod = "KSNT"; b.yil = "2001";
                b.kapi = "KESİNTRON ENERJİ"; b.kapiAlt = "KONTROL ODASI"; b.ag = "KESİNTRON-NET";
                b.belgeRengi = new Color(0.8f, 0.88f, 0.96f);
                b.ayar.etkiDamacana = 3f; b.ayar.kesintiOlasilik = 0.9f; b.ayar.damacanaGelis = 14f;
                b.ayar.kirmiziAlt = 1.3f;
                b.ayar.sure = 198f;   // zor bölüm, fazladan zaman: mesai 17:30'da biter
                b.sahne = Campaign.AtlasSahnesi; b.mekan = LocationType.KontrolOdasi; b.kural = LevelRule.PlanliKesinti;
                b.gorev = MissionType.SunucuIslat; b.gorevHedef = 3;
                b.faksGonderen = "+41 44 ••• · ZÜRİH, BİR KASA DAİRESİ";
                b.faksMetni = "Stajyer,\nKesintron Enerji'desin. Şebekede planlı kesinti var: belli saatlerde bütün bina kararıyor. " +
                    "Karanlıkta hisse kendiliğinden kayar, terminal çalışmaz. Müfettiş buzlu camdan göremez ama elinde fenerle içeri girer; yalnızca fenerinin baktığı yeri görür.\n" +
                    "Kesintiden önce frene bas, fenerin ışığından uzak dur. Haritadaki ışıklar sararınca kesinti yakındır. " +
                    "Mali Polis burada sabırsız: kırmızı bölge daha erken başlıyor.";
                b.faksImza = "— C.E.O. (karanlıkta)";
                b.tvKayan = "KESİNTRON: GELECEĞİN ENERJİSİ";
                b.odulHaberleri = new[]
                {
                    "Son dakika! Kesintron 'En Yenilikçi Enerji Şirketi' seçildi!",
                    "Son dakika! Kesintron hisseleri yeni rekorda!",
                    "Son dakika! Kesintron: 'Kesintilerle hiçbir ilgimiz yok!'",
                };
                b.pcMansetleri = new[] { "BİLANÇO HAYALİ", "KÂR KÂĞIT ÜSTÜNDE", "DENETÇİ KAÇTI", "ZARAR GİZLENDİ" };
                b.haberSatirlari = new[]
                {
                    "#KesintronKarartma gündemin bir numarasında!",
                    "Forumlar: 'Kesintron'un kârı sadece kâğıt üstünde!'",
                    "'Denetçiler belge imha ediyor' iddiası yayıldı.",
                    "Teletekst: 'Kesintron bilançosu tutmuyor.'",
                };
                b.telefonYalanlari = new[]
                {
                    "Kesinti mi? Hayır, şebekeyi dinlendiriyoruz.",
                    "Bilançomuz çok karmaşık, siz anlamazsınız.",
                    "Karartma bir pazarlama stratejisi!",
                    "Gelecek biziz. Gelecek biraz karanlık olabilir.",
                };
                b.kazanmaMetni = "KSNT $0.00'da. Ofiste yalnızca öğütülmüş bilançolar ve hâlâ titreyen bir floresan kaldı.";
                b.mansetUsta = "KESİNTRON'DA KONTROLLÜ KARARTMA";
                b.mansetBatti = "KESİNTRON ENERJİ İFLAS ETTİ, IŞIKLAR SÖNDÜ";
                b.mansetPolis = "MALİ POLİS KESİNTRON'A FENERLE GİRDİ";
                b.mansetMesai = "KESİNTRON HÂLÂ ŞEBEKEDE";
                b.mansetYasak = "SPK KESİNTRON'UN FİŞİNİ ÇEKTİ";
            }),
            Yeni("FirarHavayollari", b =>
            {
                b.no = 4; b.sirket = "Firar Havayolları"; b.unvan = "FİRAR HAVAYOLLARI A.Ş."; b.kod = "FRAR"; b.yil = "2001";
                b.kapi = "FİRAR HAVAYOLLARI"; b.kapiAlt = "YÖNETİM KATI"; b.ag = "FİRAR-NET";
                b.belgeRengi = new Color(0.96f, 0.9f, 0.7f);
                b.ayar.sure = 216f; b.ayar.botYukselis = 0.25f;   // en zor bölüm, en uzun mesai: 18:00'de biter (uçak kalkıyor)
                b.ayar.mufettisIlk = new Vector2(14, 20); b.ayar.mufettisAralik = new Vector2(24, 34);
                b.sahne = Campaign.AtlasSahnesi; b.mekan = LocationType.Havalimani; b.kural = LevelRule.Devriye;
                b.gorev = MissionType.AlarmsizBitir; b.gorevHedef = 0;
                b.faksGonderen = "+1 242 ••• •• · KALKIŞ SALONU, KAPI 7";
                b.faksMetni = "Stajyer,\nSon iştirak: Firar Havayolları. Benim uçağım da bu şirketin; kalkış panosundaki sayaç bitince kalkıyor.\n" +
                    "Burada müfettiş camdan bakmıyor, içeri girip dolaşıyor: bazen rastgele bir rota, bazen seni takip eder. Seni sabotaj yaparken görürse iki şüphe yazar ve rapor için çıkışa koşar. " +
                    "Cam bölmelerin ardını göremez. Devre kesiciyi boşa harcama: ikinci hatanın affı yok.";
                b.faksImza = "— C.E.O. (14F, cam kenarı)";
                b.tvKayan = "FİRAR HAVAYOLLARI: ZAMANINDA KALKIŞ ŞAMPİYONU";
                b.odulHaberleri = new[]
                {
                    "Son dakika! Firar Havayolları 'Yılın En Dakik Havayolu' seçildi!",
                    "Son dakika! Firar Havayolları'ndan yeni uçak siparişi!",
                    "Son dakika! Analistler: 'Firar uçuşa geçiyor!'",
                };
                b.pcMansetleri = new[] { "PİLOTLAR MAAŞ ALAMIYOR", "UÇAKLAR KİRALIK ÇIKTI", "CEO UÇAKTA GÖRÜLDÜ", "BİLETLER KARŞILIKSIZ" };
                b.haberSatirlari = new[]
                {
                    "#FirarNereye gündemin bir numarasında!",
                    "Forumlar: 'Firar'ın uçuşları hep tek yön!'",
                    "'Şirket jeti gece yarısı kalktı' haberi yayıldı.",
                    "Teletekst: 'Firar Havayolları rötarda.'",
                };
                b.telefonYalanlari = new[]
                {
                    "Rötar mı? Hayır, stratejik bekleme!",
                    "Uçaklarımız güvende, sadece biraz uzaktalar.",
                    "CEO mu? İş seyahatinde. Tek yön.",
                    "Kemerlerinizi bağlayın, ufak bir türbülans!",
                };
                b.kazanmaMetni = "FRAR $0.00'da. Kalkış panosunda tek uçuş kaldı: BAHAMALAR · KALKTI. İflas Holding resmen tarihe karıştı.";
                b.mansetUsta = "HOLDİNGİN SON İŞTİRAKİ KUSURSUZ İNİŞ YAPTI";
                b.mansetBatti = "FİRAR HAVAYOLLARI BATTI, HOLDİNG TARİHE KARIŞTI";
                b.mansetPolis = "MALİ POLİS FİRAR'IN UÇAĞINI PİSTTE DURDURDU";
                b.mansetMesai = "FİRAR HİSSESİ PİSTTE BEKLİYOR";
                b.mansetYasak = "SPK'DAN FİRAR'A UÇUŞ VE İŞLEM YASAĞI";
            }),
        };

        static LevelData Yeni(string ad, Action<LevelData> doldur)
        {
            var b = ScriptableObject.CreateInstance<LevelData>();
            b.name = ad;
            doldur(b);
            return b;
        }
    }
}

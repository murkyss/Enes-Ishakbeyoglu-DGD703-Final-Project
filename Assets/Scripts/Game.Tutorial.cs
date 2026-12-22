using System;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// İlk bölümün eğitimi ("Stajyer El Kitabı"): adım adım ne yapılacağını söyler, yapılınca mühürler.
    /// İkinci bölümün başında da kısa bir eğitim var: müfettiş gelirken masaya oturma (oturma 2. bölümde gelir).
    /// Eğitim sürerken mesai saati durur (müfettiş ve TV olayları da bekler). Tab ile kapanır.
    /// Bir kez bitince (ya da geçilince) bir daha gösterilmez (PlayerPrefs).
    /// </summary>
    public partial class Game
    {
        class TutorialStep { public string baslik, metin, ok; public Func<bool> tamam; public bool sandalye; }

        const string EGITIM_KAYIT = "BorsaciPanigi.egitim", OTURMA_KAYIT = "BorsaciPanigi.egitimOturma";
        string egitimKayit = EGITIM_KAYIT;
        /// <summary>2. bölüm eğitiminin oturma adımları: müfettiş beklemeden sandalyeye oturulup kalkılabilir.</summary>
        bool egitimSandalye;
        TutorialStep[] egitimAdimlari;
        int egitimAdim = -1;
        float egitimT, egitimTamamT = -1, egitimSari;
        Vector3 egitimBasKonum;

        /// <summary>Eğitim sürüyor: mesai saati durur.</summary>
        bool EgitimSaatDurdu => egitimAdim >= 0;

        static string Tu(string t) => $"<color=#1b2f8f><b>[{t}]</b></color>";

        TutorialStep[] EgitimAdimlariKur() => new[]
        {
            new TutorialStep { baslik = "Etrafına bak", ok = null, metin = $"Fareyle bak, {Tu("W")}{Tu("A")}{Tu("S")}{Tu("D")} ile yürü. {Tu("Shift")} koşturur.",
                tamam = () => Vector3.Distance(oyuncu.transform.position, egitimBasKonum) > 2.5f },
            new TutorialStep { baslik = "Hisseyi izle", ok = "pager", metin = "Fiyat sol alttaki pager'da ve duvardaki büyük ekranda. Grafik yükseliyor: botlar hisseyi alıyor.",
                tamam = () => egitimT > 7 },
            new TutorialStep { baslik = "Gizli dosyayı al", ok = null, metin = $"Kahverengi dosya kutularından birine bak ve {Tu("E")} ile al.",
                tamam = () => (oyun.elde != null && oyun.elde.tip == "kutu") || oyun.ist.dosya > 0 },
            new TutorialStep { baslik = "Öğütücüye at", ok = null, metin = $"Kâğıt öğütücüye götür, {Tu("E")} ile at. Her dosya hisseyi biraz düşürür.",
                tamam = () => oyun.ist.dosya > 0 },
            new TutorialStep { baslik = "Sahte haber bas", ok = null, metin = $"Bir bilgisayara bak, {Tu("E")} ile geç ve ekrandaki işi bitir: ne kadar iyi yaparsan haber o kadar yayılır. {Tu("Esc")} kalkar.",
                tamam = () => oyun.ist.haber > 0 },
            new TutorialStep { baslik = "Sarı bölgede kal", ok = "pager", metin = "İbre SARI bölgedeyken hisse kontrollü düşer. Yeşil fazla yavaş, kırmızı fazla hızlı.",
                tamam = () => egitimSari > 2 || egitimT > 14 },
            new TutorialStep { baslik = "Frene bas", ok = null, metin = $"Kırmızıda alarm çalar. Çalan kırmızı telefonu {Tu("E")} ile aç, arayana {Tu("1")}{Tu("2")}{Tu("3")} ile doğru cevabı ver. Ya da terminalden geri alım yap.",
                tamam = () => egitimT > 9 || oyun.ist.telefon > 0 || oyun.terminalBekle > 0 },
            new TutorialStep { baslik = "Müfettişe dikkat", ok = "suphe", metin = $"Müfettiş camdan bakar. Elinde dosya ya da damacana görürse şüphe yazar; {A.supheMax}. şüphede oyun biter.",
                tamam = () => egitimT > 9 },
            new TutorialStep { baslik = "Yıldızları topla", ok = "gorev", metin = "Sol üstteki not üç yıldızı gösterir: batır, sarıda kal, şirketin görevi. Mesai başlıyor!",
                tamam = () => egitimT > 7 },
        };

        /// <summary>2. bölüm: müfettiş gelirken masaya oturma.</summary>
        TutorialStep[] OturmaEgitimiKur() => new[]
        {
            new TutorialStep { baslik = "Yeni: masaya otur", ok = null,
                metin = "Müfettiş ayakta yakaladığının peşine düşer. Masasında oturana kısa bakıp çıkar.",
                tamam = () => egitimT > 8 },
            new TutorialStep { baslik = "Boş sandalyeye otur", ok = null, sandalye = true,
                metin = $"Boş bir sandalyeye bak, {Tu("E")} ile otur. Şimdilik deneme: oyunda yalnızca müfettiş gelirken oturulur.",
                tamam = () => oyun.oturuyor || egitimT > 40 },
            new TutorialStep { baslik = "Kalkmak için yürü", ok = null, sandalye = true,
                metin = $"Müfettiş içerideyken kalkamazsın; gidince kendiliğinden kalkarsın. Şimdi {Tu("W")} ile yürü.",
                tamam = () => !oyun.oturuyor || egitimT > 25 },
            new TutorialStep { baslik = "Ayak seslerini dinle", ok = null,
                metin = "Sağda AYAK SESLERİ yazınca boş sandalyeye koş. Ayakta yakalanırsan (karanlıkta da) şüphe yazar.",
                tamam = () => egitimT > 9 },
        };

        /// <summary>
        /// Eğitim daha önce bitmediyse başlar: 1. bölümde el kitabı, 2. bölümde masaya oturma (zorla: test için).
        /// </summary>
        void EgitimBaslat(bool zorla = false)
        {
            egitimAdim = -1; egitimSandalye = false;
            bool ilk = Bolum.no == 1, ikinci = Bolum.no == 2;
            egitimKayit = ikinci ? OTURMA_KAYIT : EGITIM_KAYIT;
            // Online vardiyada eğitim yok: saati durdurur ve herkeste farklı kayıtlı (online eğitimi rollerle gelecek)
            bool goster = (ilk || ikinci) && !agVardiya && (zorla || (!testModu && PlayerPrefs.GetInt(egitimKayit, 0) == 0));
            if (!goster) { Hud.EgitimGizle(); return; }
            egitimAdimlari = ikinci ? OturmaEgitimiKur() : EgitimAdimlariKur();
            egitimBasKonum = oyuncu.transform.position;
            EgitimAdimaGec(0);
        }

        void EgitimAdimaGec(int i)
        {
            egitimAdim = i; egitimT = 0; egitimTamamT = -1; egitimSari = 0;
            var a = egitimAdimlari[i];
            egitimSandalye = a.sandalye;
            Hud.Egitim(i, egitimAdimlari.Length, a.baslik, a.metin, a.ok, true);
        }

        void EgitimGuncelle(float dt)
        {
            if (egitimAdim < 0) return;
            egitimT += dt;
            if (oyun.Bolge(A, oyun.Hiz(A)) == "sari") egitimSari += dt;
            if (egitimTamamT >= 0)
            {
                egitimTamamT += dt;
                if (egitimTamamT > 1.0f)
                {
                    if (egitimAdim + 1 < egitimAdimlari.Length) EgitimAdimaGec(egitimAdim + 1);
                    else EgitimBitir(false);
                }
                return;
            }
            if (egitimAdimlari[egitimAdim].tamam())
            {
                egitimTamamT = 0;
                Hud.EgitimTamam(egitimAdim);
                if (!testModu) { GameAudio.Tok(9); GameAudio.Bip(990); }
            }
        }

        /// <summary>Eğitim biter (atla: Tab ile geçildi). Mesai saati kaldığı yerden işler.</summary>
        void EgitimBitir(bool atla)
        {
            if (egitimAdim < 0) return;
            egitimAdim = -1; egitimSandalye = false;
            if (!testModu) { PlayerPrefs.SetInt(egitimKayit, 1); PlayerPrefs.Save(); }
            Hud.EgitimKapat();
            if (!atla) Hud.Altyazi(egitimKayit == OTURMA_KAYIT ? "Mesai işliyor. Ayak seslerine kulak ver!" : "El kitabı bitti. Mesai işliyor: sarı bölgede kal!", "", 3);
        }
    }
}

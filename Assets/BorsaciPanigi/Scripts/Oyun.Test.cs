using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Otomatik test: oyun "-otomatikTest &lt;klasör&gt;" argümanıyla açılırsa senaryoları oynatır,
    /// ekran görüntüsü alır, sonuçları rapor.txt'ye yazar ve kapanır. Normal oyunda çalışmaz.
    /// </summary>
    public partial class Oyun
    {
        readonly List<string> testRapor = new List<string>();
        string testKlasor;

        void TestKonum(float x, float z, float htmlYaw, float htmlPitch)
        {
            OyuncuyuYerlestir(x, z);
            yaw = -htmlYaw * Mathf.Rad2Deg;   // HTML'de yaw sola pozitif, Unity'de sağa
            pitch = htmlPitch * Mathf.Rad2Deg;
            oyuncuHiz = Vector3.zero;
            OyuncuGuncelle(0, Time.unscaledTime); // kamera hemen yeni konuma geçsin
        }

        void Not(string s) { testRapor.Add(s); Debug.Log("[Test] " + s); }

        IEnumerator Bekle(float s) { yield return new WaitForSecondsRealtime(s); }

        IEnumerator Foto(string ad)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(testKlasor, ad + ".png"));
            yield return null; yield return null; yield return null;
        }

        Esya Bul(string tip) => esyalar.Find(e => e.tip == tip && !e.sil);

        IEnumerator OtomatikTest()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-otomatikTest");
            testKlasor = i >= 0 && i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : Path.Combine(Application.persistentDataPath, "test");
            Directory.CreateDirectory(testKlasor);
            int hata = 0;
            Application.logMessageReceived += (m, st, tip) =>
            {
                if (tip == LogType.Error || tip == LogType.Exception || tip == LogType.Assert) { hata++; testRapor.Add("HATA: " + m + " | " + st); }
            };

            yield return Bekle(1.5f);
            Not($"bolumler={bolumler.Length} ({string.Join(", ", System.Linq.Enumerable.Select(bolumler, b => b.kod))}) secili={Bolum.kod}");
            yield return Foto("01_menu");

            // Faks: bölüm başı brifingi ve kural kartı
            FaksGoster(0);
            yield return Bekle(1.2f);
            yield return Foto("01b_faks");

            // Başlangıç: borsa ekranına bakış
            OyunuBaslat(); TestKonum(0.5f, 2.6f, 0, 0.05f);
            yield return Bekle(2f);
            Not($"baslangic fiyat={Ekranlar.F2(oyun.fiyat)} hiz={Ekranlar.F2(oyun.Hiz(A))} bolge={oyun.Bolge(A, oyun.Hiz(A))}");
            yield return Foto("02_baslangic");

            // Devre kesici: ilk kırmızıda fiyat donar, alarm çalmaz
            oyun.m = 3.2f;
            yield return Bekle(1f);
            float donmus = oyun.fiyat;
            yield return Bekle(1f);
            Not($"devre kesici: durdurma={Ekranlar.F2(oyun.durdurma)} hak={oyun.devreHak} alarm={oyun.alarm} fiyat sabit={Mathf.Approximately(donmus, oyun.fiyat)}");
            yield return Foto("02b_devre_kesici");

            // Alarm (devre kesici hakkı bitmiş)
            OyunuBaslat(); oyun.devreHak = 0; TestKonum(-1.2f, 3.5f, 0.2f, -0.1f);
            oyun.m = 3.2f;
            yield return Bekle(1f);
            Not($"alarm={oyun.alarm} telefon={oyun.telefonCaliyor} sayac={Ekranlar.F2(oyun.alarmSayac)}");
            yield return Foto("03_alarm");
            TelefonAc();
            yield return Bekle(0.3f);
            Not($"telefon acildi: m={Ekranlar.F2(oyun.m)} alarm={oyun.alarm}");

            // Damacana + elektrik kesintisi + el feneri
            OyunuBaslat(); TestKonum(8.3f, -0.3f, -1.2f, 0);
            var d = Bul("damacana"); Al(d); DamacanaPatlat(d, 2);
            yield return Bekle(1.5f);
            oyun.fener = true;
            if (oyun.elektrik) ElektrikKes();
            yield return Bekle(0.4f);
            Not($"damacana sonrasi: elektrik={oyun.elektrik} m={Ekranlar.F2(oyun.m)}");
            yield return Foto("04_kesinti");
            ElektrikVer();
            Not($"sartel kaldirildi: elektrik={oyun.elektrik}");

            // Müfettiş
            OyunuBaslat(); TestKonum(-4.0f, 3.3f, Mathf.PI, 0.05f);
            oyun.mufettis.faz = "bakiyor"; oyun.mufettis.t = 0; oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            Al(Bul("kutu"));
            yield return Bekle(0.6f);
            Not($"mufettis supheler={oyun.supheler} tedbir={oyun.Tedbir}");
            yield return Foto("05_mufettis");
            yield return Bekle(3f);
            Not($"tedbir sonrasi: brut takas={oyun.Tedbirli(0)} tek fiyat={oyun.Tedbirli(1)}");
            yield return Foto("05b_tedbir");

            // Öğütücü: 3 dosya hızlıca → sıkışma, sonra anahtarla tamir
            OyunuBaslat(); TestKonum(5.0f, -3.0f, -Mathf.Atan2(1.3f, 1.4f), -0.45f);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            for (int k = 0; k < 3; k++) { var kt = Bul("kutu"); if (kt != null) { Al(kt); OgutucuyeAt(kt); } }
            yield return Bekle(1.5f);
            Not($"ogutucu: sikisik={oyun.sikisik} dosya={oyun.ist.dosya} m={Ekranlar.F2(oyun.m)}");
            yield return Foto("06_sikisma");
            Al(Bul("anahtar"));
            for (int k = 0; k < 3; k++) { yield return Bekle(0.3f); Not($"hedef={(oyun.hedef?.sabit?.ad ?? oyun.hedef?.esya?.tip ?? "yok")}"); AnahtarVur(); }
            Not($"tamir sonrasi: sikisik={oyun.sikisik} tamir={oyun.tamir}");
            yield return Foto("07_tamir");

            // Fırlatma fiziği: kutu fırlat, kupaya çarpma
            OyunuBaslat(); TestKonum(-1.2f, 0.4f, 0, -0.35f);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            var fk = Bul("kutu"); Al(fk);
            yield return Bekle(0.3f); // birkaç kare elde tut
            Firlat();
            for (int k = 0; k < 8; k++)
            {
                yield return Bekle(0.25f);
                Not(fk != null ? $"  t={k * 0.25f + 0.25f}: html={Yerlesim.H(fk.transform.position)} y={Ekranlar.F2(fk.transform.position.y)} v={fk.rb.linearVelocity.magnitude:0.0} sil={fk.sil}" : $"  t={k * 0.25f + 0.25f}: kutu yok oldu (dosya={oyun.ist.dosya})");
            }
            Not(fk != null ? $"firlatilan kutu konumu (html)={Yerlesim.H(fk.transform.position)} y={Ekranlar.F2(fk.transform.position.y)}" : "kutu yok");

            // Öğütücüye fırlatma: kutu ağza düşüp öğütülmeli
            OyunuBaslat(); TestKonum(5.7f, -3.2f, -Mathf.Atan2(0.6f, 1.2f), -0.75f);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            var ok2 = Bul("kutu"); Al(ok2);
            yield return Bekle(0.2f);
            Not($"ogutucuye firlatma oncesi: hedef={(oyun.hedef?.sabit?.ad ?? "yok")}");
            EtkilesimTik();
            yield return Bekle(2f);
            Not($"ogutucuye firlatma sonrasi: dosya={oyun.ist.dosya} kutu={(ok2 != null ? Yerlesim.H(ok2.transform.position).ToString() : "ogutuldu")}");
            // Elde kutuyla öğütücüye bakıp E: doğrudan öğütülmeli
            var ok3 = Bul("kutu"); Al(ok3);
            yield return Bekle(0.2f);
            EtkilesimE();
            yield return Bekle(0.3f);
            Not($"E ile ogutme: dosya={oyun.ist.dosya}");

            // TV ödül haberi
            OyunuBaslat(); TestKonum(-4.6f, -2.0f, Mathf.PI / 2, 0.15f);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 0;
            yield return Bekle(1f);
            Not($"odul: odul={Ekranlar.F2(oyun.odul)} hiz={Ekranlar.F2(oyun.Hiz(A))} tv={Ekranlar.F2(oyun.tvAcik)}");
            yield return Foto("08_tv");

            // Sunucu odası normal hali
            OyunuBaslat(); TestKonum(8.2f, 1.6f, -0.46f, 0);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            yield return Bekle(1f);
            yield return Foto("09_sunucu");

            // ---- Şirket mekanları ve kuralları ----
            // Patiköy.com: garaj + modem kopması
            BolumSec(1); OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            TestKonum(2.5f, 3.0f, 1.0f, 0.05f);
            yield return Bekle(1f);
            Not($"[{Bolum.kod}] mekan={Bolum.mekan} kural={Bolum.kural} hiz={Ekranlar.F2(oyun.Hiz(A))}");
            yield return Foto("12_garaj");
            FaksGoster(1);
            yield return Bekle(1.2f);
            yield return Foto("12b_garaj_faks");
            OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999; TestKonum(1.5f, -2.5f, -0.55f, -0.3f);
            ModemKopar("test");
            yield return Bekle(0.5f);
            float once = oyun.terminalBekle; GeriAlim();
            Not($"modem: kopuk={Ekranlar.F2(oyun.modemKopuk)} botlar={oyun.botlar} surukleme={Ekranlar.F2(oyun.surukleme)} hiz={Ekranlar.F2(oyun.Hiz(A))} geriAlimEngellendi={oyun.terminalBekle == once}");
            yield return Foto("13_modem_kopuk");
            yield return Bekle(5f);
            Not($"modem sonra: kopuk={Ekranlar.F2(oyun.modemKopuk)} botlar={oyun.botlar}");

            // Kesintron: kontrol odası + planlı kesinti
            BolumSec(2); OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            TestKonum(-2.7f, 1.7f, Mathf.PI / 2, 0.15f);
            yield return Bekle(1f);
            Not($"[{Bolum.kod}] mekan={Bolum.mekan} kural={Bolum.kural}");
            yield return Foto("14_kontrol_odasi");
            TestKonum(3.2f, 1.5f, Mathf.PI + 0.4f, -0.1f);
            yield return Bekle(0.5f);
            yield return Foto("14b_konsollar");
            TestKonum(-2.7f, 1.7f, Mathf.PI / 2, 0.15f);
            oyun.gecen = A.kesintiZamanlari[0] - 0.5f;
            yield return Bekle(1.5f);
            oyun.mufettis.faz = "bakiyor"; oyun.mufettis.t = 0; Al(Bul("kutu"));
            yield return Bekle(0.5f);
            Not($"kesinti: elektrik={oyun.elektrik} kalan={Ekranlar.F2(oyun.kesintiKalan)} surukleme={Ekranlar.F2(oyun.surukleme)} karanlikta supheler={oyun.supheler}");
            yield return Foto("15_kesinti");
            Birak();
            yield return Bekle(A.kesintiSure);
            Not($"kesinti sonrasi: elektrik={oyun.elektrik}");

            // Firar Havayolları: havalimanı + devriye
            BolumSec(3); OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            TestKonum(-2.0f, 1.6f, Mathf.PI / 2, 0.1f);
            yield return Bekle(1f);
            Not($"[{Bolum.kod}] mekan={Bolum.mekan} kural={Bolum.kural}");
            yield return Foto("16_havalimani_pano");
            TestKonum(1.0f, -1.5f, Mathf.PI + 0.34f, 0.0f);
            yield return Bekle(0.5f);
            yield return Foto("16b_havalimani_salon");
            // Müfettiş borsa ekranının önünden bu yana yürürken elinde dosya
            float yol3 = 0;
            for (int k = 1; k <= 3; k++) yol3 += Vector3.Distance(devriyeYolu[k - 1].position, devriyeYolu[k].position);
            oyun.mufettis.faz = "iceride"; oyun.mufettis.t = 0; oyun.mufettis.yol = yol3 + 0.5f; oyun.mufettis.yakaladi = false;
            TestKonum(2.0f, 1.5f, 0, 0.05f);
            Al(Bul("kutu"));
            yield return Bekle(0.6f);
            Not($"devriye: faz={oyun.mufettis.faz} goruyor={oyun.mufettis.goruyor} supheler={oyun.supheler} gorunur={devriyeMufettis.gameObject.activeSelf}");
            yield return Foto("17_devriye");
            BolumSec(0);

            // Kazanma ekranı
            OyunuBaslat(); oyun.odulSonraki = 999; oyun.mufettis.sonraki = 999;
            oyun.ist.dosya = 9; oyun.ist.haber = 4; oyun.ist.sari = 95; oyun.gecen = 128; oyun.fiyat = 0.05f; oyun.m = 1.2f;
            yield return Bekle(1f);
            Not($"kazanma durum={oyun.durum}");
            yield return Foto("10_kazandi");

            // Polis baskını (devre kesici hakkı bitmiş)
            OyunuBaslat(); oyun.devreHak = 0; oyun.m = 4;
            yield return Bekle(0.5f);
            oyun.alarmSayac = 0.05f;
            yield return Bekle(1f);
            Not($"polis durum={oyun.durum}");
            yield return Foto("11_polis");

            // Yeniden başlatma
            OyunuBaslat();
            yield return Bekle(0.3f);
            Not($"yeniden: durum={oyun.durum} fiyat={Ekranlar.F2(oyun.fiyat)} esya={esyalar.Count}");

            Not($"TOPLAM HATA: {hata}");
            File.WriteAllLines(Path.Combine(testKlasor, "rapor.txt"), testRapor);
            yield return Bekle(0.5f);
            Application.Quit();
        }
    }
}

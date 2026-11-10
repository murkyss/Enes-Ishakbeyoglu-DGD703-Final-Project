using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Ağ testi: derlenmiş oyun iki kez açılır, biri kurucu biri katılımcı olur.
    ///   BorsaciPanigi.exe -agTest kurucu -agBekle 2 -agRapor kurucu.txt
    ///   BorsaciPanigi.exe -agTest katil -agIp 127.0.0.1 -agRapor katil.txt
    /// -agFoto yol.png: kurucu, herkes gelince lobinin ekran görüntüsünü alır (pencereli çalıştır).
    /// Sonuç rapor dosyasına yazılır ("SONUC: GECTI/KALDI"), çıkış kodu 0 = geçti. Normal oyunda çalışmaz.
    /// </summary>
    public class AgTest : MonoBehaviour
    {
        string mod, ip, rapor, foto;
        int bekle, bolum;
        readonly List<string> satirlar = new List<string>();
        int hata;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Kur()
        {
            var a = Environment.GetCommandLineArgs();
            string Arg(string ad, string vars) { int i = Array.IndexOf(a, ad); return i >= 0 && i + 1 < a.Length ? a[i + 1] : vars; }
            string mod = Arg("-agTest", null);
            if (mod == null) return;
            var go = new GameObject("AgTest");
            DontDestroyOnLoad(go);
            var t = go.AddComponent<AgTest>();
            t.mod = mod;
            t.ip = Arg("-agIp", "127.0.0.1");
            t.rapor = Arg("-agRapor", "agtest.txt");
            t.foto = Arg("-agFoto", null);
            t.bolum = int.TryParse(Arg("-agBolum", "0"), out int b) ? b : 0;
            t.bekle = int.TryParse(Arg("-agBekle", "2"), out int n) ? n : 2;
            Ag.Dinle(MSJ_TEST, TestDurumGeldi);
            // Test oyuncunun kayıtlarına (ad, IP, kampanya) yazmaz
            Ag.kaydetme = true;
            Oyun.kayitYok = true;
            AgSteam.kapali = mod != "steam";   // IP testleri oyuncunun Steam hesabına dokunmaz
        }

        // ---- 3. adım: kurucu kendi değerlerini güvenilir test mesajıyla yollar, istemci aynasıyla karşılaştırır ----
        const string MSJ_TEST = "bp.test";
        static int karsilastirma, uyusmaz, olcekFark;
        static float enFiyatFark, enSaatFark;
        static bool karanlikGoruldu, karsilastirAcik, oncekiFark;

        /// <summary>Katılımcı bir eşyayı tutarak kurucunun önüne gelince ekran görüntüsü.</summary>
        /// <summary>
        /// Başka bir oyuncu (kim) bir eşya tutarak ekranın önüne gelince, her eşya türü için bir kez ekran görüntüsü:
        /// eşyanın onun elinde göründüğü denetlenir (dosya_tutma_kutu.png gibi).
        /// </summary>
        IEnumerator TutmaFotosu(ulong kim, string etiket)
        {
            var cekilen = new HashSet<string>();
            float bitis = Time.realtimeSinceStartup + 90;
            while (Time.realtimeSinceStartup < bitis && Oyun.O != null && Oyun.O.agVardiya)
            {
                string tip = Oyun.O.TestTutulanTip(kim);
                if (tip != null && !cekilen.Contains(tip) && Oyun.O.TestAvatarOnde(kim) && Oyun.O.TestDurum == "oyun")
                {
                    if (Oyun.O.TestYerelMenu) Oyun.O.TestDevam();
                    yield return new WaitForSecondsRealtime(0.7f);   // avatar ve eşya yerine otursun
                    if (Oyun.O.TestTutulanTip(kim) == tip)
                    {
                        cekilen.Add(tip);
                        yield return new WaitForEndOfFrame();
                        string f = foto.Replace(".png", $"_tutma_{etiket}_{tip}.png");
                        ScreenCapture.CaptureScreenshot(f);
                        Not($"ekran görüntüsü ({Ag.AdBul(kim)} elinde {tip}): {f}");
                    }
                }
                yield return null;
            }
        }

        IEnumerator TestDurumYolla(float sure)
        {
            float bitis = Time.realtimeSinceStartup + sure;
            karsilastirAcik = true;
            while (karsilastirAcik && Time.realtimeSinceStartup < bitis && Oyun.O != null && Oyun.O.TestDurum == "oyun")
            {
                var o = Oyun.O.TestOyun;
                using (var w = new Unity.Netcode.FastBufferWriter(64, Unity.Collections.Allocator.Temp))
                {
                    w.WriteValueSafe(o.gecen); w.WriteValueSafe(o.fiyat); w.WriteValueSafe(o.elektrik); w.WriteValueSafe(o.supheler); w.WriteValueSafe(Oyun.O.TestAyar.botYukselis);
                    Ag.HerkeseYolla(MSJ_TEST, w);
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }

        static void TestDurumGeldi(ulong g, Unity.Netcode.FastBufferReader r)
        {
            if (Ag.Kurucu || Oyun.O == null || Oyun.O.TestDurum != "oyun") return;
            r.ReadValueSafe(out float gecen); r.ReadValueSafe(out float fiyat); r.ReadValueSafe(out bool elektrik); r.ReadValueSafe(out int suphe); r.ReadValueSafe(out float bot);
            if (Mathf.Abs(Oyun.O.TestAyar.botYukselis - bot) > 1e-4f) olcekFark++;   // 7. adım: herkes aynı ölçeği kullanmalı
            var o = Oyun.O.TestOyun;
            karsilastirma++;
            enFiyatFark = Mathf.Max(enFiyatFark, Mathf.Abs(o.fiyat - fiyat));
            enSaatFark = Mathf.Max(enSaatFark, Mathf.Abs(o.gecen - gecen));
            // Şüphe anlık değişebilir (ayna 15 Hz): fark iki karşılaştırma üst üste sürerse uyuşmazlık
            bool fark = o.supheler != suphe;
            if (fark && oncekiFark) uyusmaz++;
            oncekiFark = fark;
            if (!elektrik && !o.elektrik) karanlikGoruldu = true;
        }

        void Not(string s)
        {
            string satir = $"[{Time.realtimeSinceStartup,6:F1}] {s}";
            satirlar.Add(satir);
            Debug.Log("[AğTest] " + s);
            try { File.WriteAllLines(rapor, satirlar); } catch { }
        }

        void Kontrol(bool kosul, string ne)
        {
            Not((kosul ? "TAMAM " : "HATA  ") + ne);
            if (!kosul) hata++;
        }

        static IEnumerator Bekle(Func<bool> kosul, float azami)
        {
            float bitis = Time.realtimeSinceStartup + azami;
            while (!kosul() && Time.realtimeSinceStartup < bitis) yield return null;
        }

        IEnumerator Start()
        {
            Not($"mod={mod} ip={ip} bekle={bekle} surum={Application.version}");
            yield return Bekle(() => Oyun.O != null && Hud.Ekran == "ana", 30);
            Kontrol(Hud.Ekran == "ana", "ana menü açıldı");
            Hud.AnaMenuSec(1);
            yield return null;
            Kontrol(Hud.Ekran == "online", "Online mod lobiyi açtı (ekran=" + Hud.Ekran + ")");
            Ag.Ad = mod == "kurucu" ? "Kurucu Kemal" : mod == "izle" ? "İzleyici Irmak" : "Stajyer " + UnityEngine.Random.Range(10, 100);

            if (mod == "kurucu") yield return Kurucu();
            else if (mod == "izle") yield return Izleyici();
            else if (mod == "steam") yield return SteamDene();
            else yield return Katilimci();

            Not("SONUC: " + (hata == 0 ? "GECTI" : $"KALDI ({hata} hata)"));
            yield return new WaitForSecondsRealtime(0.5f);
            Application.Quit(hata == 0 ? 0 : 1);
        }

        IEnumerator Kurucu()
        {
            Kontrol(Ag.KurucuOl(), "ofis kuruldu");
            Kontrol(Ag.Kurucu && Ag.oyuncular.Count == 1, $"kurucu listede ({Ag.oyuncular.Count})");
            Not("yerel adresler: " + string.Join(", ", Ag.YerelAdresler()));
            yield return Bekle(() => Ag.oyuncular.Count >= bekle, 60);
            Kontrol(Ag.oyuncular.Count >= bekle, $"{bekle} oyuncu bekleniyordu, ofiste {Ag.oyuncular.Count}: {Adlar()}");
            Kontrol(Ag.OturumAdi == "Kurucu Kemal", "oturum adı kayıttan bağımsız (" + Ag.OturumAdi + ")");
            if (foto != null)
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(foto);
                Not("ekran görüntüsü: " + foto);
                yield return new WaitForSecondsRealtime(0.5f);
            }
            // ---- 2. adım: birlikte vardiya ----
            Oyun.AgVardiyaBaslat(bolum);
            yield return Bekle(() => Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun", 30);
            Kontrol(Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun",
                $"kurucu vardiyaya girdi (bölüm {bolum + 1}, sahne {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name})");
            Kontrol(Time.timeScale == 1, "oyun saati işliyor");
            Oyun.O.TestMufettisErtele();   // kendiliğinden gelen ziyaretler testi bozmasın (6. adımda test çağırır)
            // Eylemleri yapan katılımcı (izleyici değil)
            ulong kid = Ag.oyuncular.First(o => !o.Kurucu && !o.ad.StartsWith("İzleyici")).id;
            // ---- 7. adım: oyuncu sayısıyla ölçek ----
            int kisi = Ag.oyuncular.Count;
            float beklenenBot = Oyun.O.Bolum.ayar.botYukselis + 0.2f * (kisi - 1);
            Kontrol(Ag.vardiyaKisi == kisi && Mathf.Abs(Oyun.O.TestAyar.botYukselis - beklenenBot) < 1e-4f,
                $"{kisi} kişilik ölçek: botlar {Oyun.O.TestAyar.botYukselis:F2} dolar/sn (bölüm {Oyun.O.Bolum.ayar.botYukselis:F2}), dosya en çok {Oyun.O.TestAyar.dosyaMax}, damacana {Oyun.O.TestAyar.damacanaGelis:F1} sn");
            Vector3 ap = default;
            AgKonum kk = null;
            // Katılımcı başlangıcın önüne gelince avatarı orada (bildirdiği konumda) görünmeli
            yield return Bekle(() => Oyun.O.TestAvatar(kid, out ap) && Ag.konumlar.TryGetValue(kid, out kk)
                && Vector3.Distance(kk.p, Oyun.O.TestKonumum) > 1.5f && Vector3.Distance(kk.p, Oyun.O.TestKonumum) < 4f
                && Vector3.Distance(ap, new Vector3(kk.p.x, ap.y, kk.p.z)) < 0.3f, 30);
            Kontrol(Oyun.O.TestAvatar(kid, out ap), "katılımcının avatarı görünüyor");
            if (kk != null) Not($"avatar {ap} · bildirilen {kk.p} · ben {Oyun.O.TestKonumum}");
            Kontrol(kk != null && Vector3.Distance(ap, new Vector3(kk.p.x, ap.y, kk.p.z)) < 0.3f && Vector3.Distance(kk.p, Oyun.O.TestKonumum) > 1.5f
                && Vector3.Distance(kk.p, Oyun.O.TestKonumum) < 4f,
                "avatar katılımcının bildirdiği yerde, kurucunun önünde");
            if (foto != null)
            {
                if (Oyun.O.TestYerelMenu) Oyun.O.TestDevam();   // pencere odağı gidince mola açılmış olabilir
                yield return new WaitForSecondsRealtime(1f);
                yield return new WaitForEndOfFrame();
                string f2 = foto.Replace(".png", "_oyun.png");
                ScreenCapture.CaptureScreenshot(f2);
                Not("ekran görüntüsü: " + f2);
            }
            // ---- 3. adım: durum aynası (katılımcının mola testi de bu arada) ----
            yield return new WaitForSecondsRealtime(1f);
            Oyun.O.TestSabotaj(1.0f, "TEST SABOTAJ");
            StartCoroutine(TestDurumYolla(40f));
            yield return new WaitForSecondsRealtime(3f);
            Oyun.O.TestElektrikKes();
            Oyun.O.TestSikistir();
            Oyun.O.TestOyun.telefonCaliyor = true;   // katılımcı açacak
            Kontrol(!Oyun.O.TestOyun.elektrik && Oyun.O.TestOyun.sikisik, "kurucuda elektrik kesildi, öğütücü sıkıştı");
            // ---- 4. adım: katılımcının makine eylemleri kurucunun simülasyonunda uygulanmalı ----
            var od = Oyun.O.TestOyun;
            yield return Bekle(() => od.elektrik && !od.sikisik && od.ist.haber >= 1 && od.terminalBekle > 0 && od.raflar.Any(r => r.bekle > 0), 40);
            Kontrol(od.elektrik, "katılımcı şarteli kaldırdı (kurucuda elektrik geldi)");
            Kontrol(!od.sikisik, $"katılımcı anahtarla öğütücüyü tamir etti (tamir {od.tamir})");
            Kontrol(od.ist.haber >= 1, $"katılımcı bilgisayarda minigame oynayıp sahte haber bastı (haber {od.ist.haber})");
            Kontrol(od.terminalBekle > 0, "katılımcı terminalden geri alım yaptı");
            Kontrol(od.raflar.Any(r => r.bekle > 0), "katılımcı sunucu kabinini tekmeledi");
            yield return Bekle(() => od.ist.telefon >= 1, 5);
            Kontrol(od.ist.telefon >= 1 && !od.telefonCaliyor, "katılımcı kırmızı telefonu açtı");
            // ---- 5. adım: katılımcının eşya eylemleri ----
            if (foto != null) StartCoroutine(TutmaFotosu(kid, "katilimci"));
            bool tuttu = false;
            yield return Bekle(() => { tuttu |= Oyun.O.TestTutuyor(kid); return tuttu && od.ist.dosya >= 1 && od.ist.damacana >= 1; }, 45);
            Kontrol(tuttu, "katılımcı eşya tuttu (kurucuda elinde göründü)");
            Kontrol(od.ist.dosya >= 1, $"katılımcının dosyası kurucunun öğütücüsünde öğütüldü (dosya {od.ist.dosya})");
            Kontrol(od.ist.damacana >= 1, $"katılımcının damacanası kurucuda sunucuya boşaltıldı (damacana {od.ist.damacana})");

            // Kurucu da bir dosya tutup katılımcının karşısına geçer: katılımcı kurucunun elindekini görmeli
            if (Oyun.O.Bolum.kural != BolumKurali.Devriye)
            {
                // Damacana şarteli attırdıysa önce ışıklar (görüntü karanlıkta kalmasın)
                yield return new WaitForSecondsRealtime(1.5f);
                if (!od.elektrik) Oyun.O.TestEylem(SabitTur.Sartel);
                Oyun.O.TestEsyayaGit("kutu");
                yield return null;
                Kontrol(Oyun.O.TestAl("kutu"), "kurucu dosya aldı");
                Oyun.O.TestKarsisinaGec(kid, 2.2f);
                yield return new WaitForSecondsRealtime(3f);
                Oyun.O.TestBirak();
            }

            // ---- 6. adım: müfettiş her oyuncuya ayrı bakar ----
            Kontrol(Oyun.O.TestSonSabotaj(kid) > 0, $"katılımcının sabotajları ona yazıldı (son {Oyun.O.TestSonSabotaj(kid):F1} sn, kurucu {Oyun.O.TestSonSabotaj(Ag.BenimId):F1} sn)");
            if (Oyun.O.Bolum.kural == BolumKurali.Devriye)
            {
                Oyun.O.TestSupheSifirla();
                int flas0 = AgOlay.yerelGoruldu;
                // Katılımcı elinde kaçak eşyayla ayakta bekler; kurucu oturur ve müfettişi çağırır.
                // Önce ışıklar yanmalı (damacana şarteli attırmış olabilir; karanlıkta ayakta yakalanan ceza alır)
                // ve önceki ziyaret (karanlıkta fenerle gelen müfettiş) bitmeli.
                yield return new WaitForSecondsRealtime(1.5f);   // damacananın şartel gecikmesi (0,7 sn) geçsin
                yield return Bekle(() => Oyun.O.TestTutuyor(kid) && od.elektrik && od.mufettis.faz == "yok", 30);
                Kontrol(od.elektrik && od.mufettis.faz == "yok", "ışıklar açık, müfettiş dışarıda");
                Oyun.O.TestSupheSifirla();
                Oyun.O.TestMufettisGetir();
                yield return null;
                Kontrol(Oyun.O.TestOtur(), "kurucu masaya oturdu (müfettiş gelirken)");
                yield return Bekle(() => Oyun.O.TestMufettisFaz == "iceride", 12);
                Kontrol(Oyun.O.TestMufettisFaz == "iceride" && Oyun.O.TestMufettisHedef == kid,
                    $"müfettiş içeri girip ayaktaki katılımcıyı seçti (hedef {Oyun.O.TestMufettisHedef})");
                yield return Bekle(() => od.supheler >= 2, 12);
                Kontrol(od.supheler >= 1, $"ayaktaki katılımcı için şüphe yazıldı ({od.supheler})");
                Kontrol(AgOlay.yerelGoruldu == flas0, "kırmızı flaş kurucuda çıkmadı (yakalanan o değil)");
                // Katılımcı da oturunca herkes masasında: müfettiş kısa yoldan çıkar
                yield return Bekle(() => od.mufettis.hizli || od.mufettis.faz != "iceride", 20);
                Kontrol(od.mufettis.hizli || od.mufettis.faz != "iceride", "katılımcı oturunca müfettiş vazgeçti");
                Oyun.O.TestSupheSifirla();
            }
            Kontrol(Oyun.O.TestGecen > 4, $"kurucuda mesai saati akıyor ({Oyun.O.TestGecen:F1} sn)");
            karsilastirAcik = false;   // fiyat bir anda sıfırlanınca karşılaştırma anlamsız
            yield return new WaitForSecondsRealtime(0.2f);
            Oyun.O.TestSabotaj(1.2f, "TEST SON");   // geri alım ve telefon hızı eksiye çevirmiş olabilir: hisse düşsün
            Oyun.O.TestFiyat(0.2f);
            yield return Bekle(() => Oyun.O.TestDurum == "son", 15);   // devre kesici fiyatı 8 sn dondurabilir
            Kontrol(Oyun.O.TestDurum == "son", "kurucuda oyun bitti (hisse $0)");
            yield return new WaitForSecondsRealtime(3f);   // katılımcı oyun sonunu denetlesin
            Oyun.AgVardiyaBitir();
            yield return Bekle(() => Hud.Ekran == "online", 5);
            Kontrol(Hud.Ekran == "online" && !Oyun.O.agVardiya && !Ag.vardiyaSuruyor, "kurucu vardiyayı bitirip lobiye döndü");

            // Katılımcı(lar) ayrılınca liste küçülmeli
            yield return Bekle(() => Ag.oyuncular.Count == 1, 40);
            Kontrol(Ag.oyuncular.Count == 1, $"katılımcılar ayrılınca liste küçüldü ({Ag.oyuncular.Count})");
            Ag.Ayril();
            yield return Bekle(() => !Ag.Acik, 5);
            Kontrol(!Ag.Acik, "ofis kapandı");
        }

        IEnumerator Katilimci()
        {
            // Kurucu açılana kadar birkaç kez dene
            for (int deneme = 0; deneme < 10 && !(Ag.Istemci && !Ag.Baglaniyor); deneme++)
            {
                if (!Ag.Acik) Ag.Katil(ip);
                yield return Bekle(() => !Ag.Acik || (Ag.Istemci && !Ag.Baglaniyor), 6);
                if (!Ag.Acik) { Not("deneme " + (deneme + 1) + ": " + Ag.durum); yield return new WaitForSecondsRealtime(1.5f); }
            }
            Kontrol(Ag.Istemci && !Ag.Baglaniyor, "kurucuya bağlandı (" + Ag.durum + ")");
            yield return Bekle(() => Ag.oyuncular.Count >= bekle, 15);
            Kontrol(Ag.oyuncular.Count >= bekle, $"oyuncu listesi geldi ({Ag.oyuncular.Count}): {Adlar()}");
            Kontrol(Ag.oyuncular.Any(o => o.Kurucu), "listede kurucu var");
            Kontrol(Ag.oyuncular.Any(o => o.id == Ag.BenimId), "listede kendim varım");

            // ---- 2. adım: kurucu vardiyayı başlatınca oyuna gir ----
            yield return Bekle(() => Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun", 40);
            Kontrol(Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun",
                $"katılımcı vardiyaya girdi (sahne {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}, bölüm {Ag.vardiyaBolum + 1})");
            // Doğarken kurucunun üstünde değil (kurucu başlangıç noktasında doğar)
            var dogum = Oyun.O.TestKonumum; var bas = Oyun.O.TestBaslangic;
            Kontrol(Vector3.Distance(new Vector3(dogum.x, 0, dogum.z), new Vector3(bas.x, 0, bas.z)) > 0.5f, $"ayrı yerde doğdum ({dogum}, başlangıç {bas})");
            Oyun.O.TestBaslangicOnuneGec(2.2f);
            Vector3 hp = default;
            yield return Bekle(() => Oyun.O.TestAvatar(NetworkManagerSunucu, out hp), 10);
            Kontrol(Oyun.O.TestAvatar(NetworkManagerSunucu, out hp), $"kurucunun avatarını görüyorum ({hp})");
            // Online mola: menü açılır ama mesai durmaz
            yield return new WaitForSecondsRealtime(1f);
            Oyun.O.TestDuraklat();
            float g0 = Oyun.O.TestGecen;
            yield return new WaitForSecondsRealtime(1.5f);
            Kontrol(Hud.Ekran == "duraklat" && Oyun.O.TestYerelMenu && Time.timeScale == 1 && Oyun.O.TestGecen > g0 + 1,
                $"mola menüsü açık, oyun sürüyor (ekran={Hud.Ekran}, saat {g0:F1} → {Oyun.O.TestGecen:F1}, timeScale={Time.timeScale})");
            Oyun.O.TestDevam();
            Kontrol(Hud.Ekran == "oyun" && !Oyun.O.TestYerelMenu, "moladan döndüm");
            // 3. adım: kurucunun olayları ve aynası
            yield return Bekle(() => AgOlay.sonBildir.Contains("TEST SABOTAJ"), 15);
            Kontrol(AgOlay.sonBildir.Contains("TEST SABOTAJ"), $"kurucunun sabotaj bildirimi geldi ({AgOlay.alinan} olay alındı)");
            if (foto != null)
            {
                // Kurucu elektriği kesince istemcinin ekranı da kararmalı
                yield return Bekle(() => !Oyun.O.TestOyun.elektrik, 10);
                if (Oyun.O.TestYerelMenu) Oyun.O.TestDevam();
                yield return new WaitForSecondsRealtime(0.8f);
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(foto);
                Not("ekran görüntüsü: " + foto);
            }

            // ---- 4. adım: makineleri kullan (istek kurucuya gider, sonuç aynayla döner) ----
            var o = Oyun.O.TestOyun;
            yield return Bekle(() => !o.elektrik, 10);
            yield return new WaitForSecondsRealtime(1f);
            Kontrol(Oyun.O.TestEylem(SabitTur.Sartel), "şartel isteği yollandı");
            yield return Bekle(() => o.elektrik, 5);
            Kontrol(o.elektrik, "şarteli kaldırdım, elektrik aynada geri geldi");
            yield return Bekle(() => o.sikisik, 3);
            for (int i = 0; i < 3; i++) { Oyun.O.TestTamir(); yield return new WaitForSecondsRealtime(0.3f); }
            yield return Bekle(() => !o.sikisik, 5);
            Kontrol(!o.sikisik, "anahtarla öğütücüyü tamir ettim");
            int haber = o.ist.haber;
            // Bilgisayar: istek kurucuya gider, kurucu bilgisayarı bana verir, minigame bende açılır; sonucu kurucuya döner
            Oyun.O.TestPcAc(0);
            yield return Bekle(() => Oyun.O.MiniAcik, 5);
            Kontrol(Oyun.O.MiniAcik && o.pc[0].mesgul, $"bilgisayara geçtim: minigame bende açıldı ({Oyun.O.mini?.tur}), aynada bilgisayar meşgul");
            Oyun.O.TestMiniBitir(0.9f, "TEST MANŞETİ");
            yield return Bekle(() => o.ist.haber > haber, 5);
            Kontrol(o.ist.haber > haber && o.pc[0].manset == "TEST MANŞETİ" && !o.pc[0].mesgul,
                $"minigame'i bitirdim: sahte haber yayıldı, manşet aynada (son bildirim: {AgOlay.sonBildir})");
            Oyun.O.TestEylem(SabitTur.Terminal);
            yield return Bekle(() => o.terminalBekle > 0, 5);
            Kontrol(o.terminalBekle > 0, "terminalden geri alım yaptım (bekleme aynada)");
            Oyun.O.TestEylem(SabitTur.Sunucu, 0);
            yield return Bekle(() => AgOlay.sonBildir.Contains("TEKMELENDİ"), 5);
            Kontrol(AgOlay.sonBildir.Contains("TEKMELENDİ"), "sunucuyu tekmeledim (bildirim geldi)");
            Oyun.O.TestEylem(SabitTur.Telefon);
            yield return Bekle(() => o.ist.telefon >= 1 && Oyun.O.CagriAcik, 5);
            Kontrol(o.ist.telefon >= 1 && !o.telefonCaliyor && Oyun.O.CagriAcik && o.hatKalan > 0,
                "kırmızı telefonu açtım: arama kartı bende, hat aynada açık (polis sayacı durdu)");
            Oyun.O.TestCevap(iyi: true);
            yield return Bekle(() => o.hatKalan <= 0, 5);
            Kontrol(o.hatKalan <= 0 && !Oyun.O.CagriAcik, $"yatırımcıya cevap verdim: hat kapandı (son bildirim: {AgOlay.sonBildir})");

            // ---- 5. adım: eşyalar kurucuda; al, öğüt, fırlat, damacanayı boşalt ----
            yield return Bekle(() => Oyun.O.TestEsyaSayisi("kutu") > 0 && Oyun.O.TestEsyaSayisi("damacana") > 0, 15);
            Kontrol(Oyun.O.TestEsyaSayisi("kutu") > 0, $"kurucunun eşyaları göründü (kutu {Oyun.O.TestEsyaSayisi("kutu")}, damacana {Oyun.O.TestEsyaSayisi("damacana")}, " +
                $"anahtar {Oyun.O.TestEsyaSayisi("anahtar")}, kupa {Oyun.O.TestEsyaSayisi("kupa")})");
            // Dosya: al → kurucu onaylar → öğüt
            Oyun.O.TestEsyayaGit("kutu");
            yield return new WaitForSecondsRealtime(0.5f);   // konumum kurucuya ulaşsın
            Kontrol(Oyun.O.TestAl("kutu"), "dosya kutusuna uzandım");
            var kutu = Oyun.O.TestElde;
            yield return Bekle(() => kutu != null && kutu.agTutan == Ag.BenimId, 3);
            Kontrol(kutu != null && kutu.agTutan == Ag.BenimId && Oyun.O.TestElde == kutu, "kurucu dosyayı elime verdi");
            int dosya = o.ist.dosya;
            if (foto != null) StartCoroutine(TutmaFotosu(NetworkManagerSunucu, "kurucu"));
            Oyun.O.TestBaslangicOnuneGec(2.2f);   // kurucu elimdeki dosyayı görsün
            yield return new WaitForSecondsRealtime(2f);
            Oyun.O.TestOgut();
            yield return Bekle(() => o.ist.dosya > dosya && Oyun.O.TestElde == null && (kutu == null || kutu.sil), 5);
            Kontrol(o.ist.dosya > dosya && Oyun.O.TestElde == null, "dosyayı öğüttüm: kurucuda sayıldı, kutu elimden ve ofisten gitti");
            // Fırlatma: kurucunun fiziğiyle uçar
            string atilan = Oyun.O.TestEsyaSayisi("kupa") > 0 ? "kupa" : "anahtar";
            Oyun.O.TestEsyayaGit(atilan);
            yield return new WaitForSecondsRealtime(0.5f);
            Oyun.O.TestAl(atilan);
            var at = Oyun.O.TestElde;
            yield return Bekle(() => at != null && at.agTutan == Ag.BenimId, 3);
            Kontrol(at != null && at.agTutan == Ag.BenimId, $"{atilan} elimde (kurucu onayladı)");
            // Kurucunun önüne gel: kurucu elimdeki eşyayı avatarımın önünde görsün (ekran görüntüsü)
            Oyun.O.TestBaslangicOnuneGec(2.2f);
            yield return new WaitForSecondsRealtime(2f);
            if (at != null)
            {
                int id = at.agId;
                Oyun.O.TestFirlat();
                var cikis = Oyun.O.TestEsyaKonumu(id);
                yield return new WaitForSecondsRealtime(2.5f);
                float yol = Vector3.Distance(Oyun.O.TestEsyaKonumu(id), cikis);
                Kontrol(Oyun.O.TestElde == null && yol > 0.8f && at.agTutan == AgOlay.HERKES, $"{atilan} fırlattım: kurucunun fiziğiyle {yol:F1} m uçtu");
            }
            // Damacana: sunucuya boşalt
            Oyun.O.TestEsyayaGit("damacana");
            yield return new WaitForSecondsRealtime(0.5f);
            Oyun.O.TestAl("damacana");
            var dam = Oyun.O.TestElde;
            yield return Bekle(() => dam != null && dam.agTutan == Ag.BenimId, 3);
            Kontrol(dam != null && dam.agTutan == Ag.BenimId, "damacana elimde (kurucu onayladı)");
            int damSay = o.ist.damacana;
            Oyun.O.TestBaslangicOnuneGec(2.2f);   // kurucu elimdeki damacanayı görsün
            yield return new WaitForSecondsRealtime(2f);
            Oyun.O.TestDamacana(0);
            yield return Bekle(() => o.ist.damacana > damSay && Oyun.O.TestElde == null, 5);
            Kontrol(o.ist.damacana > damSay && Oyun.O.TestElde == null, "damacanayı sunucuya boşalttım (kurucuda sayıldı)");

            // ---- 6. adım: müfettiş beni görür, takip eder, oturunca vazgeçer ----
            if (Oyun.O.Bolum.kural == BolumKurali.Devriye)
            {
                // Damacana şarteli 0,7 sn sonra attırabilir: bekle, attıysa ışıkları aç (karanlıkta ayakta yakalanmak ceza yazar)
                yield return new WaitForSecondsRealtime(1.5f);
                if (!o.elektrik) { Oyun.O.TestEylem(SabitTur.Sartel); yield return Bekle(() => o.elektrik, 5); }
                Kontrol(o.elektrik, "ışıklar açık");
                Oyun.O.TestEsyayaGit("kutu");
                yield return new WaitForSecondsRealtime(0.5f);
                Oyun.O.TestAl("kutu");
                var kacak = Oyun.O.TestElde;
                yield return Bekle(() => kacak != null && kacak.agTutan == Ag.BenimId, 3);
                Kontrol(kacak != null && kacak.agTutan == Ag.BenimId, "elimde kaçak dosya, ayakta bekliyorum");
                int flas0 = AgOlay.yerelGoruldu;
                yield return Bekle(() => o.mufettis.faz == "iceride", 25);
                yield return Bekle(() => o.mufettis.hedef == Ag.BenimId, 5);
                Kontrol(o.mufettis.faz == "iceride" && o.mufettis.hedef == Ag.BenimId, "müfettiş içeri girdi ve beni seçti (aynada)");
                yield return Bekle(() => AgOlay.yerelGoruldu > flas0, 10);
                Kontrol(AgOlay.yerelGoruldu > flas0, $"kırmızı flaş bende çıktı ({AgOlay.yerelGoruldu - flas0} kez), şüphe {o.supheler}");
                yield return new WaitForSecondsRealtime(1.5f);
                Kontrol(Oyun.O.TestOtur(), "masaya oturdum");
                yield return Bekle(() => o.mufettis.hizli || o.mufettis.faz != "iceride", 15);
                Kontrol(o.mufettis.hizli || o.mufettis.faz != "iceride", "oturunca müfettiş vazgeçti (aynada)");
            }
            if (Oyun.O.Bolum.kural == BolumKurali.ModemKopmasi)
            {
                // Patiköy: modemin fişini çek (doğal kopma da olabilir; elle çekince bekleme sayacı da kurulur)
                yield return Bekle(() => o.modemKopuk <= 0 && o.modemBekle <= 0, 15);
                Kontrol(Oyun.O.TestEylem(SabitTur.Modem), "modem isteği yollandı");
                yield return Bekle(() => o.modemKopuk > 0 && o.modemBekle > 0, 5);
                Kontrol(o.modemKopuk > 0 && o.modemBekle > 0, $"modemin fişini çektim (kopuk {o.modemKopuk:F1} sn, bekleme {o.modemBekle:F1} sn)");
            }

            yield return Bekle(() => Oyun.O.TestDurum == "son", 40);
            Kontrol(Oyun.O.TestDurum == "son", $"kurucuyla birlikte oyun bitti (ekran {Hud.Ekran}, fiyat {Oyun.O.TestOyun.fiyat:F2})");
            AynaKontrol();
            Kontrol(karanlikGoruldu, "elektrik kesintisi aynaya geldi");
            // Kurucu bitirince lobiye
            yield return Bekle(() => Hud.Ekran == "online", 40);
            Kontrol(Hud.Ekran == "online" && !Oyun.O.agVardiya, $"kurucu bitirince lobiye döndüm ({Ag.durum})");

            yield return new WaitForSecondsRealtime(1f);
            Ag.Ayril();
            yield return Bekle(() => !Ag.Acik, 5);
            Kontrol(!Ag.Acik && Ag.oyuncular.Count == 0, "ayrıldım");
            Kontrol(Ag.durum == "Ofisten ayrıldın.", "durum yazısı doğru (" + Ag.durum + ")");
            AgLobi.Geri();
            Kontrol(Hud.Ekran == "ana", "lobiden ana menüye döndüm");
        }

        void AynaKontrol() =>
            Kontrol(karsilastirma >= 5 && enFiyatFark < 0.6f && enSaatFark < 0.6f && uyusmaz == 0 && olcekFark == 0,
                $"ayna kurucuyla uyuşuyor: {karsilastirma} karşılaştırma, en büyük fiyat farkı {enFiyatFark:F3}, saat farkı {enSaatFark:F3}, " +
                $"şüphe uyuşmazlığı {uyusmaz}, ölçek farkı {olcekFark} (botlar {Oyun.O.TestAyar.botYukselis:F2}, {Ag.vardiyaKisi} kişi)");

        IEnumerator Baglan()
        {
            // Kurucu açılana kadar birkaç kez dene
            for (int deneme = 0; deneme < 10 && !(Ag.Istemci && !Ag.Baglaniyor); deneme++)
            {
                if (!Ag.Acik) Ag.Katil(ip);
                yield return Bekle(() => !Ag.Acik || (Ag.Istemci && !Ag.Baglaniyor), 6);
                if (!Ag.Acik) { Not("deneme " + (deneme + 1) + ": " + Ag.durum); yield return new WaitForSecondsRealtime(1.5f); }
            }
            Kontrol(Ag.Istemci && !Ag.Baglaniyor, "kurucuya bağlandı (" + Ag.durum + ")");
            yield return Bekle(() => Ag.oyuncular.Count >= bekle, 20);
            Kontrol(Ag.oyuncular.Count >= bekle, $"oyuncu listesi geldi ({Ag.oyuncular.Count}): {Adlar()}");
        }

        /// <summary>
        /// Üçüncü oyuncu (7. adım): hiçbir şey yapmaz, yalnız izler. Vardiyaya girer, herkesi görür, aynası kurucuyla ve
        /// ölçekle uyuşur, müfettiş gelirken oturur (eylem yapan katılımcının testini bozmasın), oyun sonunu ve lobiyi bekler.
        /// </summary>
        IEnumerator Izleyici()
        {
            yield return Baglan();
            yield return Bekle(() => Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun", 40);
            Kontrol(Oyun.O != null && Oyun.O.agVardiya && Hud.Ekran == "oyun",
                $"izleyici vardiyaya girdi ({Ag.vardiyaKisi} kişilik, sahne {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name})");
            yield return Bekle(() => Oyun.O.TestAvatarSayisi >= Ag.oyuncular.Count - 1, 15);
            Kontrol(Oyun.O.TestAvatarSayisi >= Ag.oyuncular.Count - 1, $"diğer {Oyun.O.TestAvatarSayisi} oyuncunun avatarını görüyorum");
            float bitis = Time.realtimeSinceStartup + 90;
            while (Oyun.O.TestDurum != "son" && Time.realtimeSinceStartup < bitis)
            {
                var mf = Oyun.O.TestOyun.mufettis;
                if (!Oyun.O.TestOturuyor && (mf.faz == "adim" || mf.faz == "iceride")) Oyun.O.TestOtur();
                yield return null;
            }
            Kontrol(Oyun.O.TestDurum == "son", $"kurucuyla birlikte oyun bitti (fiyat {Oyun.O.TestOyun.fiyat:F2})");
            AynaKontrol();
            yield return Bekle(() => Hud.Ekran == "online", 40);
            Kontrol(Hud.Ekran == "online", "kurucu bitirince lobiye döndüm");
            yield return new WaitForSecondsRealtime(1f);
            Ag.Ayril();
            yield return Bekle(() => !Ag.Acik, 5);
            Kontrol(!Ag.Acik, "ayrıldım");
        }

        /// <summary>
        /// Steam (8. adım, yalnız "-agTest steam" ile; oyuncunun Steam hesabını kullanır): Steam açılır, arkadaşlara açık lobi
        /// kurulur, ofis Steam taşıyıcısıyla açılır, sonra kapatılır. Aynı hesapla iki kopya birbirine bağlanamaz;
        /// asıl bağlantı denemesi iki ayrı Steam hesabıyla elle yapılır.
        /// </summary>
        IEnumerator SteamDene()
        {
            Kontrol(AgSteam.Ac(), $"Steam açıldı ({AgSteam.durum})");
            if (!AgSteam.Hazir) yield break;
            // Steam arayüzü (Shift+Tab, davet penceresi) bu süreçte etkin mi?
            yield return new WaitForSecondsRealtime(3f);
            Not($"Steam arayüzü etkin: {AgSteam.ArayuzVar} (exe doğrudan açılınca false beklenir), çevrimiçi arkadaş: {AgSteam.CevrimiciArkadaslar().Count}");
            if (foto != null) yield return Foto(foto.Replace(".png", "_once.png"));
            AgSteam.OfisKur();
            yield return Bekle(() => Ag.Kurucu && AgSteam.lobi.HasValue, 20);
            Kontrol(Ag.Kurucu && Ag.SteamIle && AgSteam.lobi.HasValue, $"Steam lobisi kuruldu, ofis Steam üzerinden açıldı ({Ag.durum})");
            if (AgSteam.lobi.HasValue)
            {
                var l = AgSteam.lobi.Value;
                Kontrol(l.GetData("oyun") == "borsacipanigi" && l.MemberCount == 1 && l.Owner.Id == Steamworks.SteamClient.SteamId,
                    $"lobi bilgileri doğru (üye {l.MemberCount}, sahibi ben, oyun={l.GetData("oyun")}, protokol={l.GetData("protokol")})");
            }
            Kontrol(Ag.oyuncular.Count == 1 && Ag.oyuncular[0].Kurucu, "kurucu ofiste");
            if (foto != null) yield return Foto(foto.Replace(".png", "_kurulu.png"));
            yield return new WaitForSecondsRealtime(2f);
            Ag.Ayril();
            yield return Bekle(() => !Ag.Acik, 5);
            Kontrol(!Ag.Acik && !AgSteam.lobi.HasValue, "ofis kapandı, Steam lobisinden çıkıldı");
            AgSteam.Kapat();
        }

        IEnumerator Foto(string yol)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(yol);
            Not("ekran görüntüsü: " + yol);
            yield return new WaitForSecondsRealtime(0.3f);
        }

        const ulong NetworkManagerSunucu = Unity.Netcode.NetworkManager.ServerClientId;

        static string Adlar() => string.Join(", ", Ag.oyuncular.Select(o => o.ad + "#" + o.id));
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Otomatik test: oyun "-otomatikTest &lt;klasör&gt;" argümanıyla açılırsa senaryoları oynatır,
    /// ekran görüntüsü alır, sonuçları rapor.txt'ye yazar ve kapanır. Normal oyunda çalışmaz.
    /// </summary>
    public partial class Game
    {
        // Sahne değişince de sürsün diye statik (ana sahne testi bitince Atlas sahnesi yüklenir)
        static readonly List<string> testRapor = new List<string>();
        static string testKlasor;
        static int testHata;
        static bool testDinliyor;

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
            TasmaDenetle(ad);
            yield return null; yield return null; yield return null;
        }

        /// <summary>
        /// Görünen yazılar zemininden (Hud.Zemin: altındaki kart, levha, kutu) taşıyor mu ya da sol alttaki pager'ın altına giriyor mu.
        /// Yazının çizilen harflerinin sınırı ölçülür; 3 pikselden fazla taşma rapora "TASMA" diye yazılır ve hata sayılır.
        /// </summary>
        void TasmaDenetle(string ekran)
        {
            var pager = GameObject.Find("hud.pager");
            Rect pagerR = pager != null ? EkranDortgeni((RectTransform)pager.transform) : default;
            foreach (var t in FindObjectsByType<UnityEngine.UI.Text>(FindObjectsSortMode.None))
            {
                if (!t.isActiveAndEnabled || string.IsNullOrWhiteSpace(t.text) || t.color.a < 0.05f) continue;
                if (t.GetComponentsInParent<CanvasGroup>().Any(g => g.alpha < 0.05f)) continue;
                var verts = t.cachedTextGenerator.verts;
                if (verts.Count == 0) continue;
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                foreach (var v in verts)
                {
                    var p = RectTransformUtility.WorldToScreenPoint(null, t.rectTransform.TransformPoint(v.position / t.pixelsPerUnit));
                    x0 = Mathf.Min(x0, p.x); y0 = Mathf.Min(y0, p.y); x1 = Mathf.Max(x1, p.x); y1 = Mathf.Max(y1, p.y);
                }
                var yazi = Rect.MinMaxRect(x0, y0, x1, y1);
                string ad = t.name.Length > 1 ? t.name : t.transform.parent.name + "/" + t.name;
                string ozet = t.text.Replace("\n", " ");
                if (ozet.Length > 40) ozet = ozet.Substring(0, 40) + "…";
                // Çerçeve: yazının üstünde durduğu zemin (kart, levha, kutu)
                var zemin = Hud.Zemin(t);
                if (zemin != null)
                {
                    // Zeminin kendi ekseninde (eğik kartlar da doğru ölçülsün), sonra ekran pikseline
                    var zr = zemin.rect;
                    float lx0 = float.MaxValue, ly0 = float.MaxValue, lx1 = float.MinValue, ly1 = float.MinValue;
                    foreach (var v in verts)
                    {
                        var l = zemin.InverseTransformPoint(t.rectTransform.TransformPoint(v.position / t.pixelsPerUnit));
                        lx0 = Mathf.Min(lx0, l.x); ly0 = Mathf.Min(ly0, l.y); lx1 = Mathf.Max(lx1, l.x); ly1 = Mathf.Max(ly1, l.y);
                    }
                    float tas = Mathf.Max(zr.xMin - lx0, lx1 - zr.xMax, zr.yMin - ly0, ly1 - zr.yMax) * zemin.TransformVector(Vector3.right).magnitude;
                    if (tas > 3) { Not($"TASMA [{ekran}] {ad} \"{ozet}\" çerçeve {zemin.name} dışına {tas:F0} px"); testHata++; }
                }
                if (pager != null && pager.activeInHierarchy && !t.transform.IsChildOf(pager.transform) && yazi.Overlaps(pagerR) && t.name.StartsWith("hud.altyazi"))
                { Not($"TASMA [{ekran}] {ad} \"{ozet}\" pager'ın altına giriyor"); testHata++; }
            }
        }

        /// <summary>Gizli dosya noktaları: hiçbiri bir modelin ya da çarpışma kutusunun içinde olmamalı (sahnedeki dosyalar hariç).</summary>
        void DosyaNoktalariniDenetle()
        {
            var yari = kutuPrefab.GetComponent<BoxCollider>().size / 2;
            var dolu = dosyaNoktalari.Where(n => !DosyaYeriBos(n.position, yari, true)).Select(n => n.name).ToList();
            Not($"dosya noktalari [{SahneAdi}]: {dosyaNoktalari.Length} nokta, dolu={dolu.Count} {string.Join(",", dolu)}");
            foreach (var n in dosyaNoktalari.Where(n => dolu.Contains(n.name)))
            {
                float r = Mathf.Max(yari.x, yari.z) + 0.04f;
                var m = new Vector3(n.position.x, 0.4f, n.position.z); var boy = new Vector3(r, 0.37f, r);
                var cs = Physics.OverlapBox(m, boy, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore).Where(c => c.GetComponentInParent<Item>() == null).Select(c => c.name + "@" + c.gameObject.layer);
                var b = new Bounds(m, boy * 2);
                var rs = FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(mr => mr.enabled && mr.bounds.size.y <= 2.2f && mr.bounds.max.y >= 0.05f && mr.bounds.Intersects(b) && mr.GetComponentInParent<Item>() == null).Select(mr => mr.name);
                Not($"   {n.name} p={n.position} carpisma=[{string.Join(",", cs)}] model=[{string.Join(",", rs)}]");
            }
            if (dolu.Count > 0) testHata++;
        }

        static Rect EkranDortgeni(RectTransform r)
        {
            var k = new Vector3[4]; r.GetWorldCorners(k);
            var a = RectTransformUtility.WorldToScreenPoint(null, k[0]); var b = RectTransformUtility.WorldToScreenPoint(null, k[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        /// <summary>Oyun içi ekranın dokusunu (RenderTexture) PNG olarak kaydeder.</summary>
        void EkranDokusu(string ekranAdi, string dosya)
        {
            foreach (var ek in ekranlar)
            {
                if (ek.ad != ekranAdi || ek.renderer == null) continue;
                var rt = ek.renderer.material.mainTexture as RenderTexture;
                if (rt == null) { Not($"{ekranAdi}: doku yok"); return; }
                var once = RenderTexture.active; RenderTexture.active = rt;
                var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply();
                RenderTexture.active = once;
                File.WriteAllBytes(Path.Combine(testKlasor, dosya + ".png"), t.EncodeToPNG());
                Destroy(t);
                return;
            }
            Not($"{ekranAdi}: ekran kaydı yok");
        }

        Item Bul(string tip) => esyalar.Find(e => e.tip == tip && !e.sil);

        IEnumerator OtomatikTest()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-otomatikTest");
            testKlasor = i >= 0 && i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : Path.Combine(Application.persistentDataPath, "test");
            Directory.CreateDirectory(testKlasor);
            if (!testDinliyor)
            {
                testDinliyor = true;
                Application.logMessageReceived += (m, st, tip) =>
                {
                    if (tip == LogType.Error || tip == LogType.Exception || tip == LogType.Assert) { testHata++; testRapor.Add("HATA: " + m + " | " + st); }
                };
            }

            Shop.TestBasla(0);   // Bahamalar hesabı: oyuncunun kaydına dokunmadan boş hesap
            yield return Bekle(1.5f);
            Not($"bolumler={bolumler.Length} ({string.Join(", ", System.Linq.Enumerable.Select(bolumler, b => b.kod))}) secili={Bolum.kod}");
            Not($"ana menu: ekran={Hud.Ekran}");
            yield return Foto("01_menu");
            // Ana menü: "Online mod" lobiyi açar (Esc/geri ana menüye döner), "Mesaiye devam" holding şemasına götürür
            Hud.AnaMenuSec(1);
            string onlineSonra = Hud.Ekran;
            yield return Bekle(0.3f);
            yield return Foto("01b_online_lobi");
            NetLobby.Geri();
            Hud.AnaMenuSec(0);
            yield return Bekle(0.3f);
            Not($"ana menu: online mod sonrasi ekran={onlineSonra}, mesaiye devam sonrasi ekran={Hud.Ekran}");
            if (onlineSonra != "online" || Hud.Ekran != "sema") testHata++;
            // Menü müziği: ana menüde çalar; Ayarlar → Müzik ve uğultu 0'da susar.
            // Oyuncunun kayıtlı müzik ayarından bağımsız: test süresince açılır, sonunda (kaydetmeden) geri alınır.
            int kayitliMuzik = UserSettings.muzik;
            UserSettings.muzik = 100; UserSettings.Uygula();
            Hud.Goster("ana");
            yield return Bekle(1f);
            bool menudeMuzik = GameAudio.MuzikCaliyor;
            int eskiMuzik = UserSettings.muzik;
            UserSettings.muzik = 0; UserSettings.Uygula();
            yield return Bekle(2f);
            bool muzikKapali = !GameAudio.MuzikCaliyor;
            UserSettings.muzik = eskiMuzik; UserSettings.Uygula();
            yield return Bekle(1f);
            Not($"menu muzigi: menude caliyor={menudeMuzik} ayar 0'da sustu={muzikKapali} geri geldi={GameAudio.MuzikCaliyor}");
            if (!menudeMuzik || !muzikKapali || !GameAudio.MuzikCaliyor) testHata++;
            UserSettings.muzik = kayitliMuzik; UserSettings.Uygula();
            // Yeni arayüz: holding şeması, ayarlar, ikinci şirketin dosyası
            Hud.Goster("sema");
            yield return Bekle(0.45f);
            yield return Foto("01a_sema_gecis");
            yield return Bekle(1.4f);
            yield return Foto("01a_sema");
            Hud.AyarAc("ana"); Hud.AyarSatiri(5);
            yield return Bekle(1.3f);
            yield return Foto("01c_ayarlar");
            Hud.Goster("ana");

            // Bahamalar Kataloğu: $1.000 ile grafik ($300) ve sigorta ($600) alınır, ayna ($500) için para yetmez
            Shop.TestBasla(1000);
            bool marketKapandi = false;
            Hud.MarketAc(() => { marketKapandi = true; Hud.Goster("sema"); });
            yield return Bekle(1.4f);
            Not($"market: ekran={Hud.Ekran} bakiye={Shop.Bakiye}");
            yield return Foto("01j_market");
            Hud.MarketSec(0); Hud.MarketSec(3); Hud.MarketSec(1);
            yield return Bekle(0.5f);
            Not($"market alisveris: grafik={Shop.Sahip(Shop.Product.Grafik)} sigorta={Shop.Sahip(Shop.Product.Sigorta)} ayna={Shop.Sahip(Shop.Product.Ayna)} bakiye={Shop.Bakiye} mesaj={Hud.MarketMesaji}");
            if (Hud.Ekran != "market" || !Shop.Sahip(Shop.Product.Grafik) || !Shop.Sahip(Shop.Product.Sigorta) || Shop.Sahip(Shop.Product.Ayna) || Shop.Bakiye != 100
                || Shop.EkDevreKesici != 1 || Shop.AynaEk != 0) testHata++;
            yield return Foto("01k_market_alindi");
            Hud.MarketKapat();
            yield return Bekle(0.3f);
            Not($"market kapandi={marketKapandi} ekran={Hud.Ekran}");
            if (!marketKapandi || Hud.Ekran != "sema") testHata++;
            Shop.TestBasla(300); Shop.Al(Shop.Product.Grafik);   // oyunun geri kalanında pager grafiği görünsün
            Hud.Goster("ana");

            // Hikaye: belgeler masaya düşer (polaroid, Mali Polis yazısı, teletekst, gazete, faks, pager)
            Hud.Hikaye(Story.KesintronOncesi, () => { });
            yield return Bekle(1.7f); yield return Foto("01d_hikaye_polaroid");
            Hud.HikayeKareye(1); yield return Bekle(1.8f); yield return Foto("01e_hikaye_rapor");
            Hud.HikayeKareye(2); yield return Bekle(1.9f); yield return Foto("01f_hikaye_teletekst");
            Hud.Hikaye(Story.Giris, () => { });
            Hud.HikayeKareye(1); yield return Bekle(1.4f); yield return Foto("01g_hikaye_gazete");
            Hud.HikayeKareye(3); yield return Bekle(2.2f); yield return Foto("01h_hikaye_faks");
            bool bitti = false;
            Hud.Hikaye(Story.Final, () => bitti = true);
            Hud.HikayeKareye(2); yield return Bekle(2.0f); yield return Foto("01i_hikaye_pager");
            Hud.HikayeKareye(3);
            Not($"hikaye: bitti={bitti} ekran={Hud.Ekran}");
            if (!bitti) testHata++;
            // Emeği geçenler: menüden açılır, satırlar basılır, Enter ile ana menüye döner
            Hud.Goster("ana");
            yield return Bekle(0.6f);
            Hud.Jenerik(() => Hud.Goster("ana"));
            yield return Bekle(0.9f);
            yield return Foto("01j_jenerik_gelis");
            yield return Bekle(3.2f);
            yield return Foto("01j_jenerik");
            Not($"jenerik: ekran={Hud.Ekran}");
            if (Hud.Ekran != "jenerik") testHata++;
            Hud.Goster("ana");

            // Faks: bölüm başı brifingi ve kural kartı
            FaksGoster(0);
            yield return Bekle(0.8f);
            yield return Foto("01b_faks_iniyor");
            yield return Bekle(1.8f);
            Not($"faks: ekran={Hud.Ekran}");
            yield return Foto("01b_faks");

            // Başlangıç: borsa ekranına bakış
            OyunuBaslat(); TestKonum(0.5f, 2.6f, 0, 0.05f);
            // İlk bölüm eğitimi: not, adım geçişi, ok; saat durur
            EgitimBaslat(true);
            yield return Bekle(0.9f);
            yield return Foto("02a_egitim");
            float saat = oyun.gecen;
            TestKonum(-3.2f, 2.6f, 0, 0.05f);
            yield return Bekle(1.6f);
            Not($"egitim: adim={egitimAdim} saat durdu={oyun.gecen == saat}");
            if (egitimAdim != 1 || oyun.gecen != saat) testHata++;
            yield return Foto("02a_egitim_ok");
            EgitimBitir(true);
            yield return Bekle(0.6f);
            TestKonum(0.5f, 2.6f, 0, 0.05f);
            yield return Bekle(2f);
            Not($"baslangic fiyat={ScreenDisplays.F2(oyun.fiyat)} hiz={ScreenDisplays.F2(oyun.Hiz(A))} bolge={oyun.Bolge(A, oyun.Hiz(A))}");
            yield return Foto("02_baslangic");
            // 1. bölüm: oturma hiç yok (müfettiş gelse de sandalye hedef olmaz)
            var ilkSandalye = FindObjectsByType<InteractableTarget>(FindObjectsSortMode.None).FirstOrDefault(h => h.tur == InteractableType.Sandalye);
            if (ilkSandalye != null) { ilkSandalye.sabit.e(); oyun.mufettis.faz = "adim"; oyun.mufettis.fener = true; ilkSandalye.sabit.e(); oyun.mufettis.faz = "yok"; }
            Not($"1. bolumde oturma yok: gorunur={SandalyeGorunur} oturdu={oyun.oturuyor}");
            if (SandalyeGorunur || oyun.oturuyor) testHata++;
            DosyaNoktalariniDenetle();
            Not($"oyunda menu muzigi sustu={!GameAudio.MuzikCaliyor}");
            if (GameAudio.MuzikCaliyor) testHata++;
            // Oyun müziği: bölümün parçası arka planda üretilir; yeşilde yalnızca sakin katman
            int muzikOnce = UserSettings.muzik;
            UserSettings.muzik = 100; UserSettings.Uygula();
            for (float bk = 0; bk < 25 && !GameMusic.Caliyor; bk += 0.25f) yield return Bekle(0.25f);
            yield return Bekle(2.5f);
            string ilkBolge = oyun.Bolge(A, oyun.gHiz);
            Not($"oyun muzigi: caliyor={GameMusic.Caliyor} bolge={ilkBolge} katmanlar={GameMusic.KatmanYazi}");
            // Mesai saati: 12:00'de başlar, 17:00'de biter; bölümün süresi bu beş saate yayılır
            Not($"mesai saati: simdi={ScreenDisplays.MesaiSaati(oyun.gecen, A.sure)} bas={ScreenDisplays.MesaiSaati(0, A.sure)} yarim={ScreenDisplays.MesaiSaati(A.sure / 2, A.sure)} bit={ScreenDisplays.MesaiSaati(A.sure, A.sure)} pano={Hud.SaatAcik}");
            if (ScreenDisplays.MesaiSaati(0, A.sure) != "12:00" || ScreenDisplays.MesaiSaati(A.sure / 2, A.sure) != "14:30" || ScreenDisplays.MesaiSaati(A.sure, A.sure) != "17:00" || !Hud.SaatAcik) testHata++;
            // Bölüme göre mesai bitişi: zor son iki bölümde fazladan zaman (17:00, 16:30, 17:30, 18:00)
            string bitisler = string.Join(" ", bolumler.Select(bv => ScreenDisplays.BitisSaati(bv.ayar.sure)));
            Not($"bolum bitisleri: {bitisler}");
            if (bitisler != "17:00 16:30 17:30 18:00") testHata++;
            float gercekGecen = oyun.gecen;
            oyun.gecen = A.sure * 0.95f;   // 16:45: son çeyrek, saat kırmızı yanar
            yield return Bekle(0.2f);
            yield return Foto("02j_saat_son_ceyrek");
            oyun.gecen = gercekGecen;
            if (!GameMusic.Caliyor || GameMusic.Katman(0) < 0.5f || GameMusic.Katman(2) > 0.05f || (ilkBolge == "yesil" && GameMusic.Katman(1) > 0.1f)) testHata++;
            // Ofis sesleri: oyunda hafif mırıltı; Ayarlar → Ofis sesleri 0'da susar
            float miriltiAcik = GameAudio.MiriltiSes;
            int eskiOfis = UserSettings.ofis;
            UserSettings.ofis = 0; UserSettings.Uygula();
            yield return Bekle(4.5f);   // yavaşça söner
            float miriltiKapali = GameAudio.MiriltiSes;
            UserSettings.ofis = eskiOfis; UserSettings.Uygula();
            Not($"ofis sesleri: mirilti={ScreenDisplays.F2(miriltiAcik)} ayar 0'da={miriltiKapali:F4}");
            if (miriltiAcik < 0.05f || miriltiKapali > 0.005f) testHata++;   // kaynak sesi (dosya zaten kısık)
            EkranDokusu("borsa", "ekran_borsa_ana");
            TestKonum(-4.2f, -0.1f, 0, -0.25f); yield return Bekle(0.4f); yield return Foto("02c_yakin_pc");
            TestKonum(-4.0f, 3.7f, Mathf.PI, 0.0f); yield return Bekle(0.4f); yield return Foto("02d_yakin_kapi");
            // Masa ve koltuk yönü (yandan), öğütücü ledi, sebil ve eldeki damacana
            TestKonum(-2.5f, -0.4f, Mathf.PI / 2, -0.3f); yield return Bekle(0.4f); yield return Foto("02e_masa_yan");
            TestKonum(6.3f, -3.3f, 0, -0.45f); yield return Bekle(0.4f); yield return Foto("02f_ogutucu_led");
            TestKonum(7.65f, 3.2f, Mathf.PI, -0.25f); yield return Bekle(0.4f); yield return Foto("02g_sebil");
            Not($"sebildeki damacana: {Bul("damacana")?.transform.position}");
            Al(Bul("damacana")); yield return Bekle(0.4f); yield return Foto("02h_damacana_elde");
            Not($"elde damacana: ust={ScreenDisplays.F2(oyun.elde != null ? oyun.elde.transform.up.y : 0)}");
            Birak(); OyunuBaslat();
            // Uzun altyazı: sol alttaki pager'ın altına girmemeli (alt satıra iner)
            Hud.Altyazi("Bu kadar uzun bir cümleyi tek satıra sığdırmaya çalışırsan altyazı pager'ın altına girer, o yüzden alt satıra iner ve okunur kalır.", "MÜFETTİŞ", 3);
            yield return Bekle(0.2f);
            yield return Foto("02i_uzun_altyazi");
            TestKonum(0.5f, 2.6f, 0, 0.05f);

            // Devre kesici: ilk kırmızıda fiyat donar, alarm çalmaz
            oyun.m = 3.2f;
            yield return Bekle(1f);
            float donmus = oyun.fiyat;
            yield return Bekle(1f);
            Not($"devre kesici: durdurma={ScreenDisplays.F2(oyun.durdurma)} hak={oyun.devreHak} alarm={oyun.alarm} fiyat sabit={Mathf.Approximately(donmus, oyun.fiyat)}");
            yield return Foto("02b_devre_kesici");

            // Alarm (devre kesici hakkı bitmiş)
            OyunuBaslat(); oyun.devreHak = 0; TestKonum(-1.2f, 3.5f, 0.2f, -0.1f);
            oyun.m = 3.2f;
            // Önce kısa "sınır aşıldı" uyarısı (polis yok); sarıya dönülmezse doğrudan klasik Mali Polis bandı ve geri sayım
            yield return Bekle(1f);
            Not($"sinir uyarisi: alarm={oyun.alarm} sinirT={ScreenDisplays.F2(oyun.sinirT)} serit={Hud.SinirSeridiAcik} bant={Hud.PolisBandiAcik} muzik={GameMusic.KatmanYazi}");
            if (oyun.alarm || oyun.sinirT <= 0 || !Hud.SinirSeridiAcik || Hud.PolisBandiAcik) testHata++;
            yield return Foto("03a_sinir_uyarisi");
            yield return Bekle(A.sinirUyari);
            Not($"alarm={oyun.alarm} telefon={oyun.telefonCaliyor} sayac={ScreenDisplays.F2(oyun.alarmSayac)} serit={Hud.SinirSeridiAcik} bant={Hud.PolisBandiAcik} muzik={GameMusic.KatmanYazi} siren={ScreenDisplays.F2(GameAudio.SirenSes)}");
            if (!oyun.alarm || Hud.SinirSeridiAcik || !Hud.PolisBandiAcik) testHata++;
            // Müzik açıkken alarmı gerilim katmanı duyurur, siren susar
            if (!GameMusic.Caliyor || GameMusic.Katman(2) < 0.5f || GameAudio.SirenSes > 0.005f) testHata++;
            yield return Foto("03_alarm");
            // Müzik kapalıysa alarmı yine siren duyurur
            UserSettings.muzik = 0; UserSettings.Uygula();
            yield return Bekle(0.6f);
            Not($"muzik kapali: siren={ScreenDisplays.F2(GameAudio.SirenSes)}");
            if (GameAudio.SirenSes < 0.02f) testHata++;
            UserSettings.muzik = muzikOnce; UserSettings.Uygula();
            TelefonAc();
            TestCevap(iyi: true);   // arama kartı: Game.Manipulation.cs (ayrıntılı testi ManipulasyonTesti'nde)
            yield return Bekle(0.3f);
            Not($"telefon acildi: m={ScreenDisplays.F2(oyun.m)} alarm={oyun.alarm} bekleme={ScreenDisplays.F1(oyun.telefonBekle)}");
            // Telefon beklemesi: 45 sn dolmadan yeni alarmda çalmaz, bekleme alarm sürerken biterse çalar
            oyun.m = 3.2f; oyun.sinirT = A.sinirUyari;   // uyarıyı atla: doğrudan alarm
            yield return Bekle(0.6f);
            bool sustu = oyun.alarm && !oyun.telefonCaliyor;
            oyun.telefonBekle = 0.01f;
            yield return Bekle(0.3f);
            Not($"telefon beklemesi: yeni alarmda sustu={sustu} bekleme bitince caldi={oyun.telefonCaliyor} polis suresi={ScreenDisplays.F1(A.alarmSure)}");
            if (!sustu || !oyun.telefonCaliyor || A.alarmSure != 4) testHata++;
            oyun.m = 0.5f;
            yield return Bekle(0.3f);

            // Sahte haber minigame'leri ve kırmızı hattaki yatırımcı aramaları
            yield return ManipulasyonTesti();

            // Damacana + elektrik kesintisi + el feneri
            OyunuBaslat(); TestKonum(8.3f, -0.3f, -1.2f, 0);
            var d = Bul("damacana"); Al(d); DamacanaPatlat(d, 2);
            yield return Bekle(1.5f);
            oyun.fener = true;
            if (oyun.elektrik) ElektrikKes();
            yield return Bekle(0.4f);
            Not($"damacana sonrasi: elektrik={oyun.elektrik} m={ScreenDisplays.F2(oyun.m)}");
            yield return Foto("04_kesinti");
            // Fenersiz oyuncu karanlıkta uzaktan bakar: eşyalar parlamamalı
            oyun.fener = false; TestKonum(6.2f, 3.6f, Mathf.PI / 2 - 0.35f, 0.0f);
            yield return Bekle(0.4f);
            yield return Foto("04b_karanlik_fenersiz");
            yield return Bekle(2.6f);
            Not($"1. bolumde karanlikta mufettis girmez: faz={oyun.mufettis.faz} fener={oyun.mufettis.fener} gorunur={devriyeMufettis != null && devriyeMufettis.gameObject.activeSelf}");
            if (oyun.mufettis.faz == "iceride" || oyun.mufettis.fener) testHata++;
            ElektrikVer();
            yield return Bekle(0.3f);
            Not($"elektrik gelince: mod={oyun.mufettis.mod}");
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
            Not($"ogutucu: sikisik={oyun.sikisik} dosya={oyun.ist.dosya} m={ScreenDisplays.F2(oyun.m)}");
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
                Not(fk != null ? $"  t={k * 0.25f + 0.25f}: html={UILayout.H(fk.transform.position)} y={ScreenDisplays.F2(fk.transform.position.y)} v={fk.rb.linearVelocity.magnitude:0.0} sil={fk.sil}" : $"  t={k * 0.25f + 0.25f}: kutu yok oldu (dosya={oyun.ist.dosya})");
            }
            Not(fk != null ? $"firlatilan kutu konumu (html)={UILayout.H(fk.transform.position)} y={ScreenDisplays.F2(fk.transform.position.y)}" : "kutu yok");

            // Öğütücüye fırlatma: kutu ağza düşüp öğütülmeli
            OyunuBaslat(); TestKonum(5.7f, -3.2f, -Mathf.Atan2(0.6f, 1.2f), -0.75f);
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            var ok2 = Bul("kutu"); Al(ok2);
            yield return Bekle(0.2f);
            Not($"ogutucuye firlatma oncesi: hedef={(oyun.hedef?.sabit?.ad ?? "yok")}");
            EtkilesimTik();
            yield return Bekle(2f);
            Not($"ogutucuye firlatma sonrasi: dosya={oyun.ist.dosya} kutu={(ok2 != null ? UILayout.H(ok2.transform.position).ToString() : "ogutuldu")}");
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
            Not($"odul: odul={ScreenDisplays.F2(oyun.odul)} hiz={ScreenDisplays.F2(oyun.Hiz(A))} tv={ScreenDisplays.F2(oyun.tvAcik)}");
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
            Not($"[{Bolum.kod}] mekan={Bolum.mekan} kural={Bolum.kural} hiz={ScreenDisplays.F2(oyun.Hiz(A))}");
            yield return Foto("12_garaj");
            // 2. bölümün başında oturma eğitimi (yalnızca bu bölümde)
            EgitimBaslat(true);
            yield return Bekle(1.2f);
            Not($"oturma egitimi: adim={egitimAdim} toplam={egitimAdimlari?.Length} baslik={egitimAdimlari?[0].baslik}");
            if (egitimAdim != 0 || egitimAdimlari.Length != 4) testHata++;
            yield return Foto("12c_oturma_egitimi");
            // Deneme oturuşu: müfettiş beklemeden otur, yürüyünce kalk
            var egSandalye = FindObjectsByType<InteractableTarget>(FindObjectsSortMode.None).FirstOrDefault(h => h.tur == InteractableType.Sandalye);
            if (egSandalye != null)
            {
                EgitimAdimaGec(1);
                var ep = egSandalye.transform.position - egSandalye.transform.forward * 0.8f;
                TestKonum(ep.x, -ep.z, 0, 0);
                yield return Bekle(0.3f);
                egSandalye.sabit.e();
                yield return Bekle(1.6f);
                bool egOturdu = oyun.oturuyor; int egAdim = egitimAdim;
                yield return Foto("12d_egitim_oturdu");
                KalkmayaCalis();
                yield return Bekle(1.6f);
                Not($"egitimde deneme oturusu: oturdu={egOturdu} sonraki adim={egAdim} yuruyunce kalkti={!oyun.oturuyor} adim={egitimAdim}");
                if (!egOturdu || egAdim != 2 || oyun.oturuyor || egitimAdim != 3) testHata++;
            }
            else { Not("HATA: eski ofiste sandalye yok"); testHata++; }
            EgitimBitir(true);
            FaksGoster(1);
            yield return Bekle(1.2f);
            yield return Foto("12b_garaj_faks");
            OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999; TestKonum(1.5f, -2.5f, -0.55f, -0.3f);
            ModemKopar("test");
            yield return Bekle(0.5f);
            float once = oyun.terminalBekle; GeriAlim();
            Not($"modem: kopuk={ScreenDisplays.F2(oyun.modemKopuk)} botlar={oyun.botlar} surukleme={ScreenDisplays.F2(oyun.surukleme)} hiz={ScreenDisplays.F2(oyun.Hiz(A))} geriAlimEngellendi={oyun.terminalBekle == once}");
            yield return Foto("13_modem_kopuk");
            yield return Bekle(5f);
            Not($"modem sonra: kopuk={ScreenDisplays.F2(oyun.modemKopuk)} botlar={oyun.botlar}");

            BolumSec(0);

            // Kazanma ekranı
            OyunuBaslat(); oyun.odulSonraki = 999; oyun.mufettis.sonraki = 999;
            oyun.ist.dosya = 9; oyun.ist.haber = 4; oyun.ist.sari = 95; oyun.gecen = 128; oyun.fiyat = 0.05f; oyun.m = 1.2f;
            yield return Bekle(0.7f);
            Not($"kazanma durum={oyun.durum} ekran={Hud.Ekran}");
            yield return Foto("10_kazandi_gecis");
            yield return Bekle(1.85f);
            yield return Foto("10_kazandi_donen");
            yield return Bekle(1.6f);
            Not($"kazanma gazete ekran={Hud.Ekran}");
            yield return Foto("10_kazandi");
            Not($"komisyon: kazanc={Shop.SonKazanc} ({Shop.SonKazancYazi}) bakiye={Shop.Bakiye}");
            if (Shop.SonKazanc < Shop.YILDIZ_ODUL[0]) testHata++;

            // Polis baskını (devre kesici hakkı bitmiş)
            OyunuBaslat(); oyun.devreHak = 0; oyun.m = 4; oyun.sinirT = A.sinirUyari;
            yield return Bekle(0.5f);
            oyun.alarmSayac = 0.05f;
            yield return Bekle(0.6f);
            Not($"polis durum={oyun.durum}");
            yield return Foto("11_polis_gecis");
            Hud.GecisiBitir();
            yield return Bekle(2.4f);
            yield return Foto("11_polis");

            // Yeniden başlatma
            OyunuBaslat();
            yield return Bekle(0.3f);
            Not($"yeniden: durum={oyun.durum} fiyat={ScreenDisplays.F2(oyun.fiyat)} esya={esyalar.Count}");

            // Kesintron ve Firar ekibin planında: o sahneye geç, test orada sürer
            yield return BolumEkranlari();
            if (Application.CanStreamedLevelBeLoaded(Campaign.AtlasSahnesi))
            {
                Not("--- Atlas sahnesine geçiliyor ---");
                UnityEngine.SceneManagement.SceneManager.LoadScene(Campaign.AtlasSahnesi);
                yield break;
            }
            yield return BolumEkranlari();
            yield return TestiBitir();
        }

        /// <summary>
        /// Bu sahnedeki her bölüm için: büyük borsa ekranına başlangıç noktasından ve yakından bakar, ekran listesini
        /// ve dokusunu kaydeder (hisse grafiği ve çöküş hızı göstergesi her bölümde görünmeli).
        /// </summary>
        IEnumerator BolumEkranlari()
        {
            foreach (var ek in ekranlar)
                Not($"ekran {ek.ad}: {(ek.renderer == null ? "YOK" : $"{ek.renderer.name} aktif={ek.renderer.gameObject.activeInHierarchy} konum={ek.renderer.bounds.center} boy={ek.renderer.bounds.size}")}");
            var sk = ekranBaglanti.borsaSekil;
            if (sk != null)
            {
                var cr = sk.canvasRenderer; var cv = sk.canvas;
                Not($"UIShape tanı: etkin={sk.isActiveAndEnabled} köşe={sk.KoseSayisi} üretilen={sk.sonUretim} cull={cr.cull} mat={cr.materialCount} " +
                    $"malzeme={(sk.materialForRendering != null ? sk.materialForRendering.shader.name : "yok")} rect={sk.rectTransform.rect} renk={sk.color} " +
                    $"kanvas={(cv != null ? cv.renderMode + " kam=" + (cv.worldCamera != null ? cv.worldCamera.name : "yok") : "yok")} derinlik={cr.absoluteDepth}");
            }
            var borsa = System.Array.Find(ekranlar, e => e.ad == "borsa");
            for (int i = 0; i < bolumler.Length; i++)
            {
                if (bolumler[i].sahne != SahneAdi) continue;
                BolumSec(i); OyunuBaslat();
                oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
                oyun.gecmis.Clear();
                for (int g = 0; g < 70; g++) oyun.gecmis.Add(100 - g * 0.5f - Mathf.Sin(g * 0.35f) * 2.5f);
                oyun.fiyat = oyun.gFiyat = oyun.gecmis[oyun.gecmis.Count - 1]; oyun.m = 0.9f;
                string kod = bolumler[i].kod;
                if (borsa.renderer == null) { Not($"{kod}: borsa ekranı YOK"); testHata++; continue; }
                var hedef = borsa.renderer.bounds.center;
                foreach (var (ad, uzak) in new[] { ("uzak", -1f), ("yakin", 3.2f) })
                {
                    Vector3 bas = uzak < 0 ? baslangicNoktasi.position : hedef + borsa.renderer.transform.forward * uzak;
                    // ekranın hangi yüzü görünür: oyuncuya bakan
                    if (uzak > 0 && Vector3.Dot(baslangicNoktasi.position - hedef, borsa.renderer.transform.forward) < 0) bas = hedef - borsa.renderer.transform.forward * uzak;
                    bas.y = 0;
                    OyuncuyuYerlestir(bas);
                    var yon = hedef - new Vector3(bas.x, 1.6f, bas.z);
                    yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
                    pitch = Mathf.Atan2(yon.y, new Vector2(yon.x, yon.z).magnitude) * Mathf.Rad2Deg;
                    oyuncuHiz = Vector3.zero; OyuncuGuncelle(0, Time.unscaledTime);
                    yield return Bekle(0.6f);
                    yield return Foto($"40_{kod}_ekran_{ad}");
                }
                EkranDokusu("borsa", $"40_{kod}_doku");
            }
        }

        IEnumerator TestiBitir()
        {
            Not($"oyun boyunca calinan ofis sesi={GameAudio.ortamSayac}");
            if (GameAudio.ortamSayac == 0) testHata++;
            Not($"TOPLAM HATA: {testHata}");
            File.WriteAllLines(Path.Combine(testKlasor, "rapor.txt"), testRapor);
            yield return Bekle(0.5f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(testHata == 0 ? 0 : 1);
#endif
            Application.Quit();
        }

        /// <summary>Cuma 17:57 planının büyütme çarpanı (Editor/SceneBuilder.Enlarge.cs PlanOlcek ile aynı).</summary>
        const float AtlasOlcek = 1.4f;

        /// <summary>Plan koordinatıyla konum (Atlas sahnesi: z kuzey, büyütmeden önceki 13×9 m plan). yaw 0 = kuzey, π/2 = batı.</summary>
        void TestKonumP(float x, float z, float yaw, float egim) => TestKonum(x * AtlasOlcek, -z * AtlasOlcek, yaw, egim);

        /// <summary>Ekibin planı: odalar, Kesintron (planlı kesinti) ve Firar (devriye).</summary>
        IEnumerator AtlasTesti()
        {
            yield return Bekle(1.5f);
            int kes = Array.FindIndex(bolumler, b => b.kural == LevelRule.PlanliKesinti);
            int fir = Array.FindIndex(bolumler, b => b.kural == LevelRule.Devriye);

            // Kesintron: plan turu ve planlı kesinti
            BolumSec(kes); OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            Not($"[{Bolum.kod}] sahne={SahneAdi} mekan={Bolum.mekan} kural={Bolum.kural} pc={klavyeler.Length} raf={raflar.Length} isik={tavanIsiklari.Length}");
            foreach (var (ad, x, z, yw, eg) in new[]
            {
                ("20_atlas_ofis", 6.5f, 3.2f, 0f, 0.05f), ("20b_atlas_pc", 5.0f, 6.5f, 0f, -0.25f), ("20c_atlas_kapi", 6.5f, 1.4f, Mathf.PI, 0f),
                ("21_atlas_bati", 8.6f, 3.0f, Mathf.PI / 2, 0.05f),
                ("22_atlas_arsiv", 10.4f, 1.3f, 0.1f, -0.25f), ("23_atlas_sunucu", 10.0f, 6.0f, -Mathf.PI / 2, 0.0f),
                ("24_atlas_ceo", 2.6f, 5.0f, 0.5f, 0.0f), ("25_atlas_cay", 2.9f, 1.0f, 0.9f, -0.05f),
            })
            {
                TestKonumP(x, z, yw, eg);
                yield return Bekle(0.6f);
                yield return Foto(ad);
                if (ad == "20_atlas_ofis")
                {
                    EkranDokusu("borsa", "ekran_borsa_atlas");
                    oyun.gecmis.Clear(); for (int g = 0; g < 60; g++) oyun.gecmis.Add(100 - g * 0.6f - Mathf.Sin(g * 0.4f) * 2);
                    oyun.fiyat = oyun.gFiyat = oyun.gecmis[59]; oyun.m = 0.8f;
                    yield return Bekle(0.3f);
                    yield return Foto("20f_atlas_ekran_uzak");
                }
            }
            // Masadaki meslektaşlar: kolları masanın içinden geçmemeli (yazma klibi + IK oynarken)
            int giren = 0;
            foreach (var kk in FindObjectsByType<KeyboardArms>(FindObjectsSortMode.None))
            {
                var an = kk.GetComponent<Animator>();
                foreach (var (a, b) in new[] { (HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm), (HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand), (HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm), (HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand) })
                    for (int j = 1; j <= 6; j++)
                        if (kk.masaYerel.Contains(kk.transform.InverseTransformPoint(Vector3.Lerp(an.GetBoneTransform(a).position, an.GetBoneTransform(b).position, j / 6f)))) giren++;
            }
            Not($"calisan kollari: masaya giren nokta={giren}");
            if (giren > 0) testHata++;
            var kaan = GameObject.Find("Karakter_m_intern01");
            if (kaan != null)
            {
                var k = kaan.transform.position;
                TestKonum(k.x + 1.5f, -(k.z - 0.35f), Mathf.PI / 2, -0.3f);   // doğudan, yandan
                yield return Bekle(0.4f);
                yield return Foto("20d_atlas_calisan_yan");
                TestKonum(k.x + 0.5f, -(k.z + 1.2f), Mathf.PI, -0.45f);       // arkasından
                yield return Bekle(0.4f);
                yield return Foto("20e_atlas_calisan_arka");
            }

            var og = ogutucu.position;   // öğütücünün 1.1 m güneyinden ona bak
            TestKonum(og.x, -(og.z - 1.1f), 0f, -0.5f);
            yield return Bekle(0.3f);
            Not($"arsiv hedef={(oyun.hedef?.sabit?.ad ?? "yok")}");
            TestKonumP(8.6f, 3.0f, Mathf.PI / 2, 0.05f);
            oyun.gecen = A.kesintiZamanlari[0] - 0.5f;
            yield return Bekle(1.5f);
            oyun.mufettis.faz = "bakiyor"; oyun.mufettis.t = 0; Al(Bul("kutu"));
            yield return Bekle(0.5f);
            Not($"kesinti: elektrik={oyun.elektrik} kalan={ScreenDisplays.F2(oyun.kesintiKalan)} surukleme={ScreenDisplays.F2(oyun.surukleme)} karanlikta camdan supheler={oyun.supheler}");
            Birak();
            oyun.mufettis.faz = "yok"; oyun.karanlikGeldi = false; // fenerle girsin
            TestKonumP(6.5f, 3.2f, Mathf.PI, 0.0f);
            yield return Bekle(5.8f);   // 2-4. bölümde ayak sesleriyle giriş arası 5 sn (oturmaya yetişsin)
            Not($"kesintide fener: faz={oyun.mufettis.faz} fener={oyun.mufettis.fener} mod={oyun.mufettis.mod}");
            yield return Foto("26_fenerli_mufettis");
            var yur = devriyeMufettis.GetComponentInChildren<InspectorWalk>();
            if (yur != null && mufettisFeneri != null)
            {
                var el = yur.kemik[System.Array.IndexOf(InspectorWalk.Sira, HumanBodyBones.RightHand)];
                float elFener = Vector3.Distance(el.position, mufettisFeneri.transform.position);
                Not($"fener elde: el-fener={ScreenDisplays.F2(elFener)} m");
                if (elFener > 0.2f) testHata++;
            }
            else { Not("HATA: müfettişin yürüyüşü yok"); testHata++; }
            // Yandan: yürürken adım ve elindeki fener
            var mk = oyun.mufettis.konum;
            TestKonum(mk.x + devriyeMufettis.right.x * 2.6f, -(mk.z + devriyeMufettis.right.z * 2.6f), -Mathf.Atan2(-devriyeMufettis.right.x, -devriyeMufettis.right.z), -0.1f);
            yield return Bekle(0.15f);
            yield return Foto("26b_mufettis_yuruyor");
            yield return Bekle(A.kesintiSure);
            Not($"kesinti sonrasi: elektrik={oyun.elektrik}");
            // Karanlıkta fenerle giren müfettiş oyuncuyu ayakta gördü: mesai bitmez, bir şüphe (ceza) yazılır
            Not($"karanlikta ayakta yakalandi: durum={oyun.durum} supheler={oyun.supheler}");
            if (oyun.durum != "oyun" || oyun.supheler < 1) testHata++;

            // Firar: havalimanı ve devriye (müfettiş kapıdan girip kuzeye yürürken elinde dosya)
            BolumSec(fir); OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            Not($"[{Bolum.kod}] mekan={Bolum.mekan} kural={Bolum.kural}");
            TestKonumP(6.5f, 5.6f, Mathf.PI, 0.05f);
            yield return Bekle(0.8f);
            yield return Foto("27_havalimani");
            // Pist camı: manzara ve kalkan uçak (yerde hızlanırken ve burnu kalkmışken)
            var pist = FindAnyObjectByType<RunwayView>();
            if (pist == null) { Not("HATA: pist manzarası yok"); testHata++; }
            else
            {
                var pc = pist.transform.position;
                TestKonum(pc.x, -(pc.z + 2.2f), Mathf.PI, -0.02f);
                pist.TestKalkis(4.8f);
                yield return Bekle(0.1f);
                yield return Foto("27b_pist_cami_yerde");
                pist.TestKalkis(1.3f);
                yield return Bekle(0.1f);
                yield return Foto("27c_pist_cami_kalkis");
                Not($"pist cami: kalkiyor={pist.Kalkiyor}");
            }
            // Kapıdan girer, karşısındaki oyuncu sabotaj yapar: 2 şüphe ve çıkışa yönelir
            TestKonumP(6.5f, 2.0f, Mathf.PI, 0.0f);
            oyun.mufettis.sonraki = oyun.gecen;
            yield return Bekle(6.4f);
            yield return Foto("28_devriye_giris");
            int s0 = oyun.supheler;
            Sabotaj(0.05f, "TEST");
            yield return Bekle(0.3f);
            Not($"sucustu: faz={oyun.mufettis.faz} goruyor={oyun.mufettis.goruyor} suphe {s0}->{oyun.supheler} mod={oyun.mufettis.mod}");
            yield return Foto("28b_sucustu");
            yield return Bekle(4f);
            Not($"cikis sonrasi: faz={oyun.mufettis.faz}");
            // Takip: oyuncu batı koridorunda, müfettiş yaklaşmalı
            OyunuBaslat(); oyun.odulSonraki = 999;
            TestKonumP(3.95f, 7.6f, Mathf.PI, 0.0f);
            oyun.mufettis.sonraki = oyun.gecen;
            yield return Bekle(6.2f);
            oyun.mufettis.mod = "takip"; oyun.mufettis.plan = 0; oyun.mufettis.kalan = 99;
            float ilk = Vector3.Distance(oyun.mufettis.konum, oyuncu.transform.position);
            yield return Bekle(5f);
            float son = Vector3.Distance(oyun.mufettis.konum, oyuncu.transform.position);
            Not($"takip: mesafe {ScreenDisplays.F1(ilk)} -> {ScreenDisplays.F1(son)} dugum={oyun.mufettis.dugum}");
            yield return Foto("28c_takip");

            // Oturma: yalnızca müfettiş gelirken (ayak sesleri) ve içerideyken; oturana kısa tur atar, gidene kadar kalkılmaz
            OyunuBaslat(); oyun.odulSonraki = 999; oyun.mufettis.sonraki = 999;
            DosyaNoktalariniDenetle();
            var sandalyeler = FindObjectsByType<InteractableTarget>(FindObjectsSortMode.None).Where(h => h.tur == InteractableType.Sandalye).ToList();
            var sandalye = sandalyeler.FirstOrDefault(h => h.transform.parent.parent.name == "Masa_Senin") ?? sandalyeler.FirstOrDefault();
            Not($"oturulabilir sandalye={sandalyeler.Count} ({string.Join(", ", sandalyeler.Select(h => h.transform.parent.parent.name))})");
            if (sandalye == null) { Not("HATA: sandalye yok"); testHata++; }
            else
            {
                var sp = sandalye.transform.position - sandalye.transform.forward * 0.8f;
                TestKonum(sp.x, -sp.z, 0, 0);
                sandalye.sabit.e();
                yield return Bekle(0.3f);
                Not($"mufettis yokken oturamaz: oturdu={oyun.oturuyor}");
                if (oyun.oturuyor) testHata++;
                oyun.mufettis.sonraki = oyun.gecen;
                yield return Bekle(0.4f);
                var mf = oyun.mufettis;
                sandalye.sabit.e();
                yield return Bekle(0.8f);
                KalkmayaCalis();
                yield return Bekle(0.2f);
                Not($"ayak seslerinde oturdu={oyun.oturuyor} faz={mf.faz} kalkamadi={oyun.oturuyor} goz={ScreenDisplays.F2(kamGoz.y)}");
                if (!oyun.oturuyor || kamGoz.y > 1.3f) testHata++;
                yield return Foto("28d_oturan_oyuncu");
                yield return Bekle(5.5f);
                Not($"oturana: faz={mf.faz} mod={mf.mod} hizli={mf.hizli} kalan={ScreenDisplays.F1(mf.kalan)}");
                if (mf.faz != "iceride" || !mf.hizli || mf.kalan > 10) testHata++;
                float bekle = 0;
                while (mf.faz != "yok" && bekle < 25) { yield return Bekle(0.5f); bekle += 0.5f; }
                yield return Bekle(0.3f);
                Not($"mufettis gitti: faz={mf.faz} {ScreenDisplays.F1(bekle)} sn sonra, kendiliginden kalkti={!oyun.oturuyor}");
                if (mf.faz != "yok" || oyun.oturuyor) testHata++;

                OyunuBaslat(); oyun.odulSonraki = 999;
                TestKonum(sp.x, -sp.z, 0, 0);
                oyun.mufettis.sonraki = oyun.gecen;
                yield return Bekle(6.8f);
                mf = oyun.mufettis;
                Not($"ayaktakine: faz={mf.faz} mod={mf.mod} hizli={mf.hizli} kalan={ScreenDisplays.F1(mf.kalan)} suphe={oyun.supheler} durum={oyun.durum}");
                if (mf.faz != "iceride" || mf.mod != "takip" || mf.hizli || mf.kalan < 20 || oyun.supheler != 1 || oyun.durum != "oyun") testHata++;
                yield return Bekle(2f);
                yield return Foto("28e_ayaktakini_sorguluyor");
                sandalye.sabit.e();
                yield return Bekle(0.5f);
                Not($"takipteyken oturdu: hizli={mf.hizli} mod={mf.mod} kalan={ScreenDisplays.F1(mf.kalan - mf.t)}");
                if (!mf.hizli || mf.mod == "takip") testHata++;
            }

            // Damacana: çay ocağından sunucuya
            OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            TestKonumP(10.6f, 6.6f, -Mathf.PI / 2, 0f);
            var d = Bul("damacana"); Al(d); DamacanaPatlat(d, 1);
            yield return Bekle(1.2f);
            Not($"atlas damacana: islatilan={oyun.ist.damacana} m={ScreenDisplays.F2(oyun.m)}");

            // Karanlıkta fenersiz uzaktan bakış (Atlas)
            OyunuBaslat(); oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999;
            ElektrikKes(); oyun.fener = false;
            TestKonumP(6.5f, 1.2f, 0f, 0.0f);
            yield return Bekle(0.5f);
            yield return Foto("29_atlas_karanlik_fenersiz");
            // Karanlıkta floresan titremesi çizgileri görünmemeli
            yield return Bekle(0.3f);
            if (GameObject.Find("olay.titre0") != null || GameObject.Find("olay.titre1") != null) { Not("HATA: karanlıkta titreme çizgisi açık"); testHata++; }
            TestKonumP(2.9f, 1.0f, 0.9f, -0.05f);   // mutfak (çay ocağı) karanlıkta: dolaplar, evye, kahve makinesi parlamamalı
            yield return Bekle(0.4f);
            yield return Foto("25b_atlas_cay_karanlik");
            ElektrikVer();
            var sb = sebilUstu.position;   // sebil ve damacana (ağzı aşağı)
            TestKonum(sb.x - 1.2f, -sb.z, -Mathf.PI / 2, -0.15f);
            yield return Bekle(0.4f);
            yield return Foto("29b_atlas_sebil");

            // Duraklat → ana menü
            Duraklat();
            yield return Bekle(0.25f);
            yield return Foto("30_duraklat_acilis");
            yield return Bekle(0.9f);
            yield return Foto("30_duraklat");
            Not($"duraklat: ekran={Hud.Ekran}");
            Hud.DuraklatSec(4);
            yield return Bekle(0.3f);
            Not($"ana menu: durum={oyun.durum} zaman={Time.timeScale}");
            yield return Foto("31_ana_menu");
            BolumSec(0);
            yield return BolumEkranlari();
            yield return TestiBitir();
        }
    }
}

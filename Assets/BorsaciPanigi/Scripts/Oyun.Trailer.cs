using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>
    /// Oyunun ölçeksiz saati. Normal oyunda Time.unscaled*; trailer çekiminde her kare tam 1/60 sn
    /// (kareler kaydedilirken gerçek zamandan bağımsız, akıcı ve tekrarlanabilir olsun diye).
    /// </summary>
    public static class Zaman
    {
        static bool sabit; static float t0; static int kare0;
        public static float dt => sabit ? 1f / 60 : Time.unscaledDeltaTime;
        public static float t => sabit ? t0 + (Time.frameCount - kare0) / 60f : Time.unscaledTime;
        public static void Sabitle() { if (sabit) return; t0 = Time.unscaledTime; kare0 = Time.frameCount; sabit = true; }
    }

    public static partial class Hud
    {
        /// <summary>Trailer: oyun arayüzünü gizler ya da gösterir (oyun görüntüsü, tarama ve köşe karartması kalır).</summary>
        public static void OyunArayuzu(bool acik) { if (B != null) Ac("oyun", acik); }

        /// <summary>Trailer: önceki çekimden kalan altyazı, SPK mektubu ve olay bantlarını temizler.</summary>
        public static void TrailerTemizle()
        {
            altyaziZaman = 0; mektupT = 99; flasT = 0;
            if (B != null && Ekran == "oyun") OlaylariSifirla();
        }
    }

    /// <summary>
    /// Trailer çekimi: oyun "-trailer &lt;klasör&gt;" ile açılırsa önemli anları sahneler, kamerayı yönetir ve
    /// her kareyi sabit zamanla (60 kare/sn) klasör/kareler/&lt;çekim&gt;/ altına JPG yazar, bitince kapanır.
    /// Kareler sonra ffmpeg ile videoya çevrilir. "-onizleme": her çekimden yalnızca baş, orta ve son kare.
    /// "-cekim 10_,22_": yalnızca adı bunlarla başlayan çekimler. Normal oyunda çalışmaz.
    /// </summary>
    public partial class Oyun
    {
        public static readonly bool trailerModu = Array.IndexOf(Environment.GetCommandLineArgs(), "-trailer") >= 0;
        const int FPS = 60;
        static string trKlasor;
        static bool trOnizleme;
        static string[] trSecim;
        static readonly List<string> trRapor = new List<string>();
        static int trBekleyen, trSira;
        static string trYazmaHatasi;
        static bool trDur;
        const int ISINMA = 42;   // kaydetmeden önce 0,7 sn
        /// <summary>true: bu çekimde çöküş hızı serbest (alarm, devre kesici, polis); yoksa sarı bölgede tutulur.</summary>
        bool trSerbest;

        void SaridaTut()
        {
            float sinir = A.kirmiziAlt * 0.9f, s = oyun.Hiz(A);
            if (s > sinir) oyun.m -= s - sinir;
        }   // çekim süresi dolmadan bitsin (hikaye sona erdi)

        // Kamera: çekim süresince bu işlev her kare kameranın yerini ve yönünü verir (t: çekimin saniyesi)
        Func<float, Pose> sinemaKam;
        int sinemaKare;
        bool sinemaPov;
        float sinemaSalla = 1;

        /// <summary>OyuncuGuncelle'den çağrılır: çekimdeyse kamerayı sinema kamerasına bağlar.</summary>
        void SinemaUygula(ref Quaternion rot, float salX, float salY)
        {
            if (sinemaKam == null) return;
            float t = Mathf.Max(0, (Time.frameCount - sinemaKare) / (float)FPS);
            var p = sinemaKam(t);
            rot = p.rotation;
            kamGoz = p.position + rot * new Vector3(salX, salY, 0) * sinemaSalla;
            kamIleri = rot * Vector3.forward;
            kamSag = rot * Vector3.right;
            var e = rot.eulerAngles;
            yaw = e.y; pitch = -(e.x > 180 ? e.x - 360 : e.x);
            if (sinemaPov)
            {
                oyuncu.enabled = false;
                oyuncu.transform.position = new Vector3(p.position.x, 0.02f, p.position.z);
                oyuncu.enabled = true;
            }
        }

        void TrNot(string s) { trRapor.Add(s); Debug.Log("[Trailer] " + s); }

        bool Secili(string ad)
        {
            if (trSecim == null || trSecim.Length == 0) return true;
            foreach (var s in trSecim) if (s.Length > 0 && ad.StartsWith(s, StringComparison.Ordinal)) return true;
            return false;
        }

        // ---------- Kamera yardımcıları ----------
        static Pose Bak(Vector3 goz, Vector3 hedef) => new Pose(goz, Quaternion.LookRotation(hedef - goz));

        /// <summary>Yumuşak kalkış ve duruş, ortası neredeyse sabit hız (dolly).</summary>
        static float Yumusak(float u) { u = Mathf.Clamp01(u); return Mathf.Lerp(u, u * u * (3 - 2 * u), 0.65f); }

        /// <summary>Elde kamera hissi: çok hafif, yavaş sallantı (derece).</summary>
        static Pose El(Pose p, float t, float derece)
        {
            if (derece <= 0) return p;
            float x = (Mathf.PerlinNoise(t * 0.45f, 3.1f) - 0.5f) * 2 * derece;
            float y = (Mathf.PerlinNoise(7.7f, t * 0.4f) - 0.5f) * 2 * derece;
            float z = (Mathf.PerlinNoise(t * 0.3f, 11.3f) - 0.5f) * derece * 0.6f;
            return new Pose(p.position, p.rotation * Quaternion.Euler(x, y, z));
        }

        static Func<float, Pose> Dolly(float sure, Vector3 a, Vector3 b, Vector3 ha, Vector3 hb, float el = 0.25f) =>
            t => { float u = Yumusak(t / sure); return El(Bak(Vector3.Lerp(a, b, u), Vector3.Lerp(ha, hb, u)), t, el); };

        static Func<float, Pose> Sabit(Vector3 goz, Vector3 hedef, float el = 0.25f) => t => El(Bak(goz, hedef), t, el);

        static Vector3 CR(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float u) =>
            0.5f * (2 * p1 + (p2 - p0) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u * u + (3 * p1 - p0 - 3 * p2 + p3) * u * u * u);

        /// <summary>Oyuncu gözünden yol: anahtar karelerden geçen yumuşak eğri, yürürken baş sallanır.</summary>
        static Func<float, Pose> Yol(float el, params (float t, Vector3 goz, Vector3 hedef)[] k)
        {
            Vector3 Nokta(float t, bool hedef)
            {
                if (t <= k[0].t) return hedef ? k[0].hedef : k[0].goz;
                for (int i = 0; i < k.Length - 1; i++)
                {
                    if (t > k[i + 1].t) continue;
                    float u = (t - k[i].t) / Mathf.Max(0.001f, k[i + 1].t - k[i].t);
                    u = Yumusak(u);
                    Vector3 G(int j) { j = Mathf.Clamp(j, 0, k.Length - 1); return hedef ? k[j].hedef : k[j].goz; }
                    return CR(G(i - 1), G(i), G(i + 1), G(i + 2), u);
                }
                return hedef ? k[k.Length - 1].hedef : k[k.Length - 1].goz;
            }
            return t =>
            {
                var g = Nokta(t, false);
                float hiz = (Nokta(t + 0.05f, false) - g).magnitude / 0.05f;
                float b = Mathf.Clamp01(hiz / 2.5f);
                g += new Vector3(0, Mathf.Sin(t * 2 * Mathf.PI * 1.8f) * 0.03f * b, 0);
                return El(Bak(g, Nokta(t, true)), t, el);
            };
        }

        static Vector3 Duzle(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }

        /// <summary>Ekranın oyuncuya (başlangıç noktasına) bakan yüzünün yönü.</summary>
        Vector3 Yuz(Renderer r)
        {
            var n = Duzle(r.transform.forward);
            return Vector3.Dot(baslangicNoktasi.position - r.bounds.center, n) < 0 ? -n : n;
        }

        Renderer Ekran(string ad) { foreach (var e in ekranlar) if (e.ad == ad && e.renderer != null) return e.renderer; return null; }

        bool AlTip(string tip) { var e = Bul(tip); if (e == null) { TrNot($"  {tip} yok"); return false; } Al(e); return true; }

        void Kamera(float fov) { anaKamera.fieldOfView = fov; tutKamera.fieldOfView = fov; }

        /// <summary>Çekim başı: bölüm, yeni mesai, rastgele olaylar kapalı, borsa grafiği dolu.</summary>
        void Hazirla(int bolum = -1, float m = 0.9f, float bas = 100, float egim = 0.45f)
        {
            if (bolum >= 0 && bolum != bolumSira) BolumSec(bolum);
            OyunuBaslat();
            Hud.TrailerTemizle();
            oyun.mufettis.sonraki = 999; oyun.odulSonraki = 999; oyun.modemSonraki = 999;
            oyun.kesintiSira = A.kesintiZamanlari?.Length ?? 0;
            oyun.gecmis.Clear();
            for (int g = 0; g < 90; g++) oyun.gecmis.Add(Mathf.Max(0.5f, bas - g * egim - Mathf.Sin(g * 0.35f) * 2.2f - (Mathf.PerlinNoise(g * 0.25f, 4) - 0.5f) * 3));
            oyun.fiyat = oyun.gFiyat = oyun.gecmis[oyun.gecmis.Count - 1];
            oyun.m = m;
        }

        // ---------- Kayıt ----------
        void KareKaydet(string yol)
        {
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            byte[] veri = tex.GetRawTextureData();
            var bicim = tex.graphicsFormat; uint w = (uint)tex.width, h = (uint)tex.height;
            Destroy(tex);
            Interlocked.Increment(ref trBekleyen);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try { File.WriteAllBytes(yol, ImageConversion.EncodeArrayToJPG(veri, bicim, w, h, 0, 95)); }
                catch (Exception ex) { trYazmaHatasi = ex.Message; }
                finally { Interlocked.Decrement(ref trBekleyen); }
            });
            while (Volatile.Read(ref trBekleyen) > 12) Thread.Sleep(1);
        }

        /// <summary>
        /// Bir çekim: kam her kare kamerayı verir (null: kamera oyundaki gibi kalır, arayüz çekimleri),
        /// hud: oyun arayüzü görünsün mü, her: her kare çağrılır, olaylar: belirli saniyede bir kez.
        /// </summary>
        IEnumerator Cek(string ad, float sure, Func<float, Pose> kam, bool hud, Action<float> her, params (float t, Action a)[] olaylar)
        {
            trSira++;
            if (!Secili(ad)) yield break;
            Random.InitState(1999 + trSira);
            string klasor = Path.Combine(trKlasor, trOnizleme ? "onizleme" : "kareler", trOnizleme ? "" : ad);
            if (!trOnizleme) { if (Directory.Exists(klasor)) Directory.Delete(klasor, true); }
            Directory.CreateDirectory(klasor);
            Array.Sort(olaylar, (x, y) => x.t.CompareTo(y.t));
            int n = Mathf.RoundToInt(sure * FPS), ai = 0;
            // t = 0 olayları hemen; sonra kaydetmeden ısınma (önceki ekranın geçişi biter, grafik ve ekranlar yenilenir)
            while (ai < olaylar.Length && olaylar[ai].t <= 0) { olaylar[ai].a(); ai++; }
            sinemaKam = kam; sinemaKare = Time.frameCount + 1 + ISINMA;
            for (int k = 0; k <= ISINMA; k++)
            {
                if (Hud.Ekran == "oyun") Hud.OyunArayuzu(hud);
                if (!trSerbest && oyun.durum == "oyun") SaridaTut();
                yield return null;
            }
            int kaydedilen = 0;
            trDur = false;
            for (int f = 0; f < n && !trDur; f++)
            {
                float t = f / (float)FPS;
                while (ai < olaylar.Length && olaylar[ai].t <= t)
                {
                    try { olaylar[ai].a(); } catch (Exception ex) { TrNot($"  HATA {ad} olay {olaylar[ai].t}: {ex.Message}"); }
                    ai++;
                }
                her?.Invoke(t);
                if (!trSerbest && oyun.durum == "oyun") SaridaTut();
                if (!hud && Hud.Ekran == "oyun") Hud.OyunArayuzu(false);
                kaydedilen++;
                yield return new WaitForEndOfFrame();
                if (!trOnizleme) KareKaydet(Path.Combine(klasor, $"{f:00000}.jpg"));
                else if (f == 0 || f == n / 2 || f == n - 1) KareKaydet(Path.Combine(klasor, $"{ad}_{(f == 0 ? "a" : f == n - 1 ? "c" : "b")}.jpg"));
                yield return null;
            }
            sinemaKam = null; sinemaPov = false; sinemaSalla = 1; trSerbest = false;
            Kamera(72);
            Hud.OyunArayuzu(true);
            TrNot($"{ad}: {kaydedilen} kare ({kaydedilen / (float)FPS:0.0} sn) ekran={Hud.Ekran} durum={oyun.durum}");
        }

        IEnumerator Cek(string ad, float sure, Func<float, Pose> kam, bool hud, params (float t, Action a)[] olaylar) =>
            Cek(ad, sure, kam, hud, null, olaylar);

        IEnumerator TrailerBasla()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-trailer");
            trKlasor = i >= 0 && i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : Path.Combine(Application.persistentDataPath, "trailer");
            trOnizleme = Array.IndexOf(args, "-onizleme") >= 0;
            int c = Array.IndexOf(args, "-cekim");
            trSecim = c >= 0 && c + 1 < args.Length ? args[c + 1].Split(',') : null;
            Directory.CreateDirectory(trKlasor);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Time.captureFramerate = FPS;
            Zaman.Sabitle();
            Application.logMessageReceived += (m, st, tip) =>
            {
                if (tip == LogType.Error || tip == LogType.Exception) trRapor.Add("HATA: " + m + " | " + st);
            };
            yield return null;
            yield return null;
            TrNot($"ekran={Screen.width}x{Screen.height} dt={Zaman.dt:0.0000} sabit dt={Time.deltaTime:0.0000} fov={anaKamera.fieldOfView}");
        }

        /// <summary>Hikaye sahnesini baştan sona oynatır (kendi akışıyla), PlayerPrefs'teki "görüldü" bilgisi korunur.</summary>
        IEnumerator HikayeCek(string ad, HikayeSahnesi s, float azami)
        {
            string anahtar = "BorsaciPanigi.hikaye." + s.anahtar;
            int once = PlayerPrefs.GetInt(anahtar, 0);
            bool bitti = false; float bittiT = -1;
            yield return Cek(ad, azami, null, false, t =>
            {
                if (bitti && bittiT < 0) bittiT = t;
                if (bittiT >= 0 && t > bittiT + 0.8f) trDur = true;
            }, (0.2f, () => Hud.Hikaye(s, () => bitti = true)));
            PlayerPrefs.SetInt(anahtar, once); PlayerPrefs.Save();
            TrNot($"  {ad}: hikaye bitti={bitti}");
            Hud.Goster("ana");
        }

        // =====================================================================
        // Ana sahne: menü, hikaye, İflas Holding plazası, Patiköy garajı, sonlar
        // =====================================================================
        IEnumerator TrailerAna()
        {
            yield return TrailerBasla();
            int ifls = Math.Max(0, Array.FindIndex(bolumler, b => b.sahne == SahneAdi));
            int ptky = Array.FindIndex(bolumler, b => b.kural == BolumKurali.ModemKopmasi);

            // ---- Arayüz ----
            BolumSec(ifls); OyunuSifirla(); Hud.Sema(bolumler, bolumSira);
            Hud.Goster("ana");
            yield return Cek("01_ana_menu", 6, null, false);
            yield return Cek("02_holding_semasi", 7, null, false, (0.3f, () => Hud.Goster("sema")));
            Hud.Goster("ana");
            yield return Cek("03_faks_brifing", 7, null, false, (0.3f, () => FaksGoster(ifls)));
            Hud.Goster("ana");

            // ---- Hikaye (her sahne baştan sona; kurguda istenen yer kesilir) ----
            yield return HikayeCek("h1_hikaye_giris", Hikaye.Giris, 50);
            yield return HikayeCek("h2_hikaye_patikoy", Hikaye.PatikoyOncesi, 50);
            yield return HikayeCek("h3_hikaye_kesintron", Hikaye.KesintronOncesi, 45);
            yield return HikayeCek("h4_hikaye_firar", Hikaye.FirarOncesi, 50);
            yield return HikayeCek("h5_hikaye_final", Hikaye.Final, 45);

            // ---- Plaza ofisi: atmosfer (arayüzsüz) ----
            var borsa = Ekran("borsa");
            Vector3 B = borsa.bounds.center, n = Yuz(borsa), yan = Vector3.Cross(Vector3.up, n);

            Hazirla(ifls, 0.9f); Kamera(55);
            yield return Cek("10_ofis_genel", 7, Dolly(7,
                B + n * 8.6f + yan * 2.6f + Vector3.up * 0.55f, B + n * 5.6f + yan * 0.9f + Vector3.up * 0.2f,
                B + Vector3.down * 0.35f + yan * 0.6f, B + Vector3.down * 0.1f), false);

            Hazirla(ifls, 1.15f); Kamera(50);
            yield return Cek("11_borsa_ekrani", 6, Dolly(6,
                B + n * 4.4f - yan * 1.6f + Vector3.down * 0.25f, B + n * 2.7f - yan * 0.5f + Vector3.down * 0.1f,
                B - yan * 0.9f, B - yan * 0.2f + Vector3.up * 0.05f), false);

            var pc0 = Ekran("pc0"); var pc1 = Ekran("pc1");
            if (pc0 != null && pc1 != null)
            {
                Vector3 b = pc0.bounds.center, pn = Yuz(pc0), py = Vector3.Cross(Vector3.up, pn);
                Hazirla(ifls, 0.9f); Kamera(50);
                yield return Cek("12_masa_monitor", 6, Dolly(6,
                    b + pn * 1.7f + py * 0.9f + Vector3.up * 0.02f, b + pn * 0.8f + py * 0.28f + Vector3.up * 0.08f,
                    b + py * 0.25f + Vector3.down * 0.06f, b + Vector3.down * 0.02f), false);
            }

            if (raflar.Length > 0)
            {
                Vector3 r0 = raflar[0].position, r1 = raflar[raflar.Length - 1].position;
                Vector3 on = Vector3.left;   // kabinlerin ön yüzü batıya bakar
                Hazirla(ifls, 0.9f); Kamera(50);
                yield return Cek("13_sunucu_odasi", 6, Dolly(6,
                    r0 + on * 1.7f + Vector3.up * 1.05f + (r0 - r1).normalized * 0.4f, r1 + on * 1.5f + Vector3.up * 1.2f,
                    r0 + on * 0.5f + Vector3.up * 1.2f, r1 + on * 0.5f + Vector3.up * 1.0f - (r1 - r0).normalized * 0.3f), false);
            }

            // Uyanış: stajyerin başı masada (yan yatmış), alarmla doğrulup borsa ekranına bakar
            if (pc1 != null)
            {
                Vector3 M = pc1.bounds.center, pn = Yuz(pc1), py = Vector3.Cross(Vector3.up, pn);
                Vector3 bas0 = M + pn * 0.62f + py * 0.15f, bas0y = new Vector3(bas0.x, 0.93f, bas0.z);
                Vector3 bas1 = M + pn * 0.85f + py * 0.05f; bas1.y = 1.5f;
                Vector3 h0 = M + py * 0.6f + Vector3.down * 0.25f, h1 = B + Vector3.down * 0.25f;
                Hazirla(ifls, 0.9f); Kamera(60);
                yield return Cek("16_uyanis", 8, t =>
                {
                    float u = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.2f, 5.6f, t));
                    float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.0f, 3.4f, t));   // baş önce kalkar
                    var goz = Vector3.Lerp(bas0y, bas1, u) + Vector3.up * Mathf.Sin(t * 1.3f) * 0.006f * (1 - u);
                    var hedef = Vector3.Lerp(h0, h1, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.6f, 6.2f, t)));
                    float roll = Mathf.Lerp(72f, 0f, k) + Mathf.Sin(t * 0.7f) * 1.5f * (1 - k);
                    var p0 = Bak(goz, hedef);
                    return El(new Pose(goz, p0.rotation * Quaternion.Euler(0, 0, roll)), t, 0.3f);
                }, false);
            }

            var kapi = Ekran("kapi");
            Vector3 K = kapi.bounds.center, kn = Yuz(kapi), kyan = Vector3.Cross(Vector3.up, kn);
            Hazirla(ifls, 0.9f); Kamera(50);
            yield return Cek("14_kapi_golge", 6.5f, Dolly(6.5f,
                K + kn * 3.4f + kyan * 0.9f + Vector3.down * 0.15f, K + kn * 2.0f + kyan * 0.25f,
                K + kyan * 0.2f, K), false,
                (1.2f, () => { oyun.mufettis.faz = "bakiyor"; oyun.mufettis.t = 0; }));

            var tv = Ekran("tv");
            if (tv != null)
            {
                Vector3 T = tv.bounds.center, tn = Yuz(tv);
                Hazirla(ifls, 0.9f); Kamera(55);
                yield return Cek("15_tv_odul_haberi", 6, Dolly(6,
                    T + tn * 2.8f + Vector3.down * 0.5f + Vector3.Cross(Vector3.up, tn) * 0.7f, T + tn * 1.15f + Vector3.down * 0.25f,
                    T + Vector3.down * 0.1f, T), true,
                    (0.4f, () => oyun.odulSonraki = oyun.gecen));
            }

            // ---- Oynanış (oyuncu gözünden, arayüzlü) ----
            var og = ogutucu.position;
            Vector3 od = Duzle(V(5.0f, 0, -3.0f) - og);   // testteki duruş noktasından öğütücüye
            Vector3 ogAgiz = og + Vector3.up * 0.85f;
            Hazirla(ifls, 0.8f); sinemaPov = true; Kamera(70);
            yield return Cek("20_dosya_ogut", 8, Yol(0.35f,
                (0f, og + od * 3.6f + Vector3.up * 1.6f + Vector3.Cross(Vector3.up, od) * 0.6f, og + od * 1.2f + Vector3.up * 0.8f),
                (3.0f, og + od * 1.4f + Vector3.up * 1.6f, ogAgiz),
                (5.0f, og + od * 1.3f + Vector3.up * 1.6f, ogAgiz + Vector3.up * 0.2f),
                (8.0f, og + od * 1.45f + Vector3.up * 1.62f, ogAgiz + Vector3.up * 0.45f)), true,
                (0f, () => AlTip("kutu")),
                (3.4f, () => { if (oyun.elde != null) OgutucuyeAt(oyun.elde); }));

            if (pc1 != null && klavyeler.Length > 1)
            {
                Vector3 M = pc1.bounds.center, pn = Yuz(pc1), kl = klavyeler[1].position;
                Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(70);
                var olay = new List<(float, Action)>();
                for (int k = 0; k < A.yumrukGereken; k++) olay.Add((0.9f + k * 0.42f, () => Yumrukla(1)));
                yield return Cek("21_klavye_yumruk", 6.5f, Yol(0.3f,
                    (0f, M + pn * 1.25f + Vector3.up * 0.65f, Vector3.Lerp(M, kl, 0.5f)),
                    (6.5f, M + pn * 0.95f + Vector3.up * 0.6f, Vector3.Lerp(M, kl, 0.4f))), true, olay.ToArray());
            }

            if (raflar.Length > 0)
            {
                int ri = Mathf.Min(1, raflar.Length - 1);
                Vector3 F = raflar[ri].position + Vector3.left * 0.52f; F.y = 1.15f;
                Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(70);
                yield return Cek("22_damacana_sunucu", 8, Yol(0.35f,
                    (0f, F + new Vector3(-2.8f, 0.45f, 0.7f), F + new Vector3(0, 0.1f, 0.3f)),
                    (2.8f, F + new Vector3(-1.1f, 0.45f, 0.1f), F),
                    (8f, F + new Vector3(-1.25f, 0.45f, 0.15f), F + new Vector3(0, 0.15f, -0.1f))), true,
                    (0f, () => AlTip("damacana")),
                    (3.0f, () => { var d = oyun.elde; if (d != null && d.tip == "damacana") DamacanaPatlat(d, ri); }),
                    (4.4f, () => ElektrikKes()),
                    (5.6f, () => { oyun.fener = true; }));
            }

            // Karanlık: elektrik gider, müfettiş fenerle içeri girer
            Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(68);
            {
                Vector3 goz = V(6.2f, 1.6f, 3.6f);
                Vector3 bakis = B + Vector3.down * 0.6f, izle = bakis;
                yield return Cek("23_karanlik_fener", 10, t =>
                {
                    var mf = oyun.mufettis;
                    Vector3 hedef = mf.faz == "iceride" && devriyeMufettis != null && devriyeMufettis.gameObject.activeSelf ? mf.konum + Vector3.up * 1.35f : bakis;
                    izle = Vector3.Lerp(izle, hedef, 1 - Mathf.Exp(-1.6f / FPS));
                    return El(Bak(goz + Duzle(izle - goz) * Mathf.Min(0.6f, t * 0.06f), izle), t, 0.4f);
                }, true,
                    (0.9f, () => ElektrikKes()),
                    (1.6f, () => oyun.fener = true));
            }

            Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(70);
            yield return Cek("24_mufettis_yakaladi", 8, Yol(0.3f,
                (0f, K + kn * 2.1f + kyan * 0.4f + Vector3.up * 0.1f, K + Vector3.down * 0.1f),
                (8f, K + kn * 1.75f + kyan * 0.15f + Vector3.up * 0.1f, K)), true,
                (0f, () => AlTip("kutu")),
                (0.2f, () => { oyun.mufettis.faz = "adim"; oyun.mufettis.t = 0; }));

            // Alarm: kırmızı bölge, siren, çalan telefon
            {
                Vector3 H = ahize.position, hn = Duzle(baslangicNoktasi.position - H);
                Hazirla(ifls, 0.9f); oyun.devreHak = 0; sinemaPov = true; Kamera(70); trSerbest = true;
                yield return Cek("25_alarm_telefon", 8, Yol(0.4f,
                    (0f, H + hn * 1.9f + Vector3.up * 0.75f, H + Vector3.up * 0.25f),
                    (8f, H + hn * 1.25f + Vector3.up * 0.7f, H)), true,
                    t => { if (oyun.alarm) oyun.alarmSayac = Mathf.Max(oyun.alarmSayac, 4); },
                    (0.4f, () => { oyun.m = 3.4f; oyun.sinirT = A.sinirUyari; }),
                    (4.6f, () => TelefonAc()),
                    (6.4f, () => TestCevap(iyi: true)));   // arama kartı görünsün, sonra doğru cevap
            }

            Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(70);
            {
                var olay = new List<(float, Action)>
                {
                    (0.3f, () => { for (int k = 0; k < A.sikismaAdet; k++) { var kt = Bul("kutu"); if (kt != null) OgutucuyeAt(kt); } }),
                    (2.0f, () => AlTip("anahtar")),
                };
                for (int k = 0; k < A.tamirVurus; k++) olay.Add((3.0f + k * 0.6f, AnahtarVur));
                yield return Cek("26_ogutucu_sikisma_tamir", 7.5f, Yol(0.3f,
                    (0f, og + od * 1.9f + Vector3.up * 1.6f, ogAgiz + Vector3.up * 0.1f),
                    (7.5f, og + od * 1.55f + Vector3.up * 1.6f, ogAgiz)), true, olay.ToArray());
            }

            Hazirla(ifls, 0.9f); sinemaPov = true; Kamera(70); trSerbest = true;
            yield return Cek("27_devre_kesici", 6, Yol(0.3f,
                (0f, B + n * 6.2f + yan * 0.5f + Vector3.down * 0.15f, B + Vector3.down * 0.2f),
                (6f, B + n * 5.3f + yan * 0.3f + Vector3.down * 0.15f, B + Vector3.down * 0.15f)), true,
                (0.7f, () => oyun.m = 3.4f));

            // ---- Patiköy.com garajı ----
            if (ptky >= 0)
            {
                Hazirla(ptky, 0.9f); Kamera(55);
                yield return Cek("30_patikoy_garaj", 7, Dolly(7,
                    B + n * 8.0f - yan * 2.8f + Vector3.up * 0.4f, B + n * 5.4f - yan * 1.0f + Vector3.up * 0.15f,
                    B + Vector3.down * 0.4f - yan * 0.8f, B + Vector3.down * 0.15f), false);
                var term = Ekran("terminal");
                if (term != null)
                {
                    Vector3 T = term.bounds.center, tn = Yuz(term);
                    Hazirla(ptky, 0.9f); sinemaPov = true; Kamera(70);
                    yield return Cek("31_patikoy_modem_koptu", 6, Yol(0.3f,
                        (0f, T + tn * 1.8f + Vector3.up * 0.4f, T + Vector3.up * 0.25f),
                        (6f, T + tn * 1.3f + Vector3.up * 0.38f, T + Vector3.up * 0.15f)), true,
                        (0.8f, () => ModemKopar("Modem bağlantısı koptu! Botlar ve terminal çevrimdışı, hisse kendi kendine kayıyor.")));
                }
            }

            // ---- Sonlar ----
            Hazirla(ifls, 1.0f, 40, 0.42f); sinemaPov = true; Kamera(70); trSerbest = true;
            oyun.fiyat = oyun.gFiyat = 3.2f; oyun.gecmis[oyun.gecmis.Count - 1] = 3.2f;
            oyun.ist.dosya = 9; oyun.ist.haber = 4; oyun.ist.telefon = 1; oyun.gecen = 128; oyun.ist.sari = 120;
            yield return Cek("40_cokus_iflas_gazete", 12, Yol(0.3f,
                (0f, B + n * 5.8f + Vector3.down * 0.15f, B + Vector3.down * 0.2f),
                (12f, B + n * 4.9f + Vector3.down * 0.15f, B + Vector3.down * 0.15f)), true,
                t => { if (oyun.durum == "oyun" && oyun.fiyat > 0.4f) oyun.m = Mathf.Max(oyun.m, 1.0f); });
            Hud.Goster("ana");

            Hazirla(ifls, 0.9f); oyun.devreHak = 0; sinemaPov = true; Kamera(70); trSerbest = true;
            {
                bool kuruldu = false;
                yield return Cek("41_polis_baskini", 10, Yol(0.45f,
                    (0f, K + kn * 3.0f + Vector3.up * 0.1f, K + Vector3.down * 0.05f),
                    (10f, K + kn * 2.4f + Vector3.up * 0.1f, K)), true,
                    t => { if (oyun.alarm && !kuruldu) { kuruldu = true; oyun.alarmSayac = 2.6f; } },
                    (0.3f, () => { oyun.m = 4f; oyun.sinirT = A.sinirUyari; }));
            }
            Hud.Goster("ana");

            Hazirla(ifls, 0.9f); Kamera(60);
            yield return Cek("42_duraklat_kahve", 5, Sabit(B + n * 5.5f + yan * 0.6f, B + Vector3.down * 0.3f, 0.2f), false,
                (0.6f, Duraklat));
            Hud.Goster("ana");

            if (Application.CanStreamedLevelBeLoaded(Kampanya.AtlasSahnesi))
            {
                TrNot("--- Atlas sahnesine geçiliyor ---");
                UnityEngine.SceneManagement.SceneManager.LoadScene(Kampanya.AtlasSahnesi);
                yield break;
            }
            yield return TrailerBitir();
        }

        // =====================================================================
        // Atlas sahnesi: Kesintron kontrol odası, Firar havalimanı
        // =====================================================================
        IEnumerator TrailerAtlas()
        {
            yield return null; yield return null;
            Time.captureFramerate = FPS;
            int kes = Array.FindIndex(bolumler, b => b.kural == BolumKurali.PlanliKesinti);
            int fir = Array.FindIndex(bolumler, b => b.kural == BolumKurali.Devriye);
            var borsa = Ekran("borsa");
            Vector3 B = borsa.bounds.center, n = Yuz(borsa), yan = Vector3.Cross(Vector3.up, n);
            Vector3 P(float x, float y, float z) => new Vector3(x * AtlasOlcek, y, z * AtlasOlcek);
            if (devriyeDugum != null) for (int d = 0; d < devriyeDugum.Length; d++) TrNot($"  dugum {d}: plan=({devriyeDugum[d].position.x / AtlasOlcek:0.0}, {devriyeDugum[d].position.z / AtlasOlcek:0.0})");
            TrNot($"  borsa plan=({B.x / AtlasOlcek:0.0},{B.z / AtlasOlcek:0.0}) n={n} kapi plan=({Ekran("kapi").bounds.center.x / AtlasOlcek:0.0},{Ekran("kapi").bounds.center.z / AtlasOlcek:0.0})");

            if (kes >= 0)
            {
                Hazirla(kes, 0.9f); Kamera(55);
                yield return Cek("32_kesintron_kontrol_odasi", 7, Dolly(7,
                    B + n * 7.5f + yan * 2.2f + Vector3.up * 0.5f, B + n * 4.8f + yan * 0.6f + Vector3.up * 0.15f,
                    B + Vector3.down * 0.4f + yan * 0.5f, B + Vector3.down * 0.1f), false);

                // Planlı kesinti: ışıklar gider, müfettiş fenerle girer; kamera onu izler
                Hazirla(kes, 0.9f); Kamera(58);
                {
                    Vector3 goz = P(8.4f, 1.85f, 1.0f);   // kapının doğusu: müfettiş yanından girip devriyeye çıkar
                    Vector3 bakis = B + Vector3.down * 0.5f, izle = bakis;
                    yield return Cek("33_kesintron_kesinti_fener", 11, t =>
                    {
                        var mf = oyun.mufettis;
                        Vector3 hedef = mf.faz == "iceride" && devriyeMufettis.gameObject.activeSelf ? mf.konum + Vector3.up * 1.3f : bakis;
                        izle = Vector3.Lerp(izle, hedef, 1 - Mathf.Exp(-1.4f / FPS));
                        return El(Bak(goz + Vector3.up * Mathf.Sin(t * 0.3f) * 0.05f, izle), t, 0.35f);
                    }, false,
                        (0.8f, () => { oyun.kesintiSira = 0; oyun.gecen = A.kesintiZamanlari[0] - 0.02f; }));
                }
            }

            if (fir >= 0)
            {
                Hazirla(fir, 0.9f); Kamera(55);
                yield return Cek("34_firar_havalimani", 7, Dolly(7,
                    B + n * 7.5f - yan * 2.4f + Vector3.up * 0.45f, B + n * 4.8f - yan * 0.7f + Vector3.up * 0.1f,
                    B + Vector3.down * 0.4f - yan * 0.6f, B + Vector3.down * 0.1f), false);

                // Devriye: müfettiş kapıdan girer, sabotajı görür, rapora koşar
                Hazirla(fir, 0.9f); sinemaPov = true; Kamera(70);
                Vector3 g0 = P(5.3f, 1.6f, 4.1f), g1 = P(5.4f, 1.6f, 3.75f), kapiYon = P(6.5f, 1.5f, 0.2f);
                Vector3 izle = kapiYon; bool yapti = false;
                yield return Cek("35_firar_devriye_sucustu", 10, t =>
                {
                    var mf = oyun.mufettis;
                    Vector3 hedef = mf.faz == "iceride" && devriyeMufettis.gameObject.activeSelf ? mf.konum + Vector3.up * 1.45f : kapiYon;
                    izle = Vector3.Lerp(izle, hedef, 1 - Mathf.Exp(-2.2f / FPS));
                    return El(Bak(Vector3.Lerp(g0, g1, Yumusak(t / 10)), izle), t, 0.35f);
                }, true, t =>
                {
                    var mf = oyun.mufettis;
                    if (!yapti && mf.faz == "iceride" && mf.t > 1.3f) { yapti = true; Sabotaj(0.05f, "SAHTE HABER YAYILDI"); }
                },
                    (0.3f, () => oyun.mufettis.sonraki = oyun.gecen));
            }
            yield return TrailerBitir();
        }

        IEnumerator TrailerBitir()
        {
            while (Volatile.Read(ref trBekleyen) > 0) yield return null;
            if (trYazmaHatasi != null) TrNot("YAZMA HATASI: " + trYazmaHatasi);
            TrNot("BİTTİ");
            File.WriteAllLines(Path.Combine(trKlasor, "rapor.txt"), trRapor);
            Time.captureFramerate = 0;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#endif
            Application.Quit();
        }
    }
}

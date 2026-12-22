using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Havalimanı bölümünde pist camının ardındaki manzara: gökyüzü ve kayan bulutlar, ufukta terminal, kule ve hangar, pist.
    /// Uçak dokunun üstüne çizilir (PSX shader saydamlık kullanmıyor; böylece pencereden taşmaz): pistte hızlanır, burnunu
    /// kaldırır, tekerleklerini toplar ve sağ üstten çıkar; bir süre sonra yenisi gelir. Doku düşük çözünürlüklü, saniyede 15 kez çizilir.
    /// Editörde görünsün diye bir karesi Art/Textures/RunwayView.png olarak kaydedilir (SceneBuilder.Fixes.cs, PistManzarasiKur).
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class RunwayView : MonoBehaviour
    {
        public const int W = 168, H = 104;
        const int UFUK = 36, PIST_ALT = 10, PIST_UST = 26, TEKER_Y = 15;
        const int UW = 96, UH = 44;                      // uçak resminin boyu (piksel)
        static readonly float[] EGIM = { 0, 3, 6, 9, 12 };

        [Tooltip("Pist boş kalma süresi (sn, en az / en çok)")] public Vector2 bekleme = new Vector2(7, 15);

        Texture2D doku;
        Color32[] gok, on, kare;
        Color32[][] ucak;   // [eğim * 2 + (teker ? 0 : 1)]
        float bulutKayma, cizimSayaci, bekle = 3, x, y, egim, hiz;
        bool kalkiyor, teker;

        void Awake()
        {
            Hazirla(out gok, out on, out ucak);
            kare = new Color32[W * H];
            doku = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "PistManzarasi" };
            var m = GetComponent<Renderer>().material;
            m.SetTexture("_MainTex", doku);
            m.SetFloat("_UseTex", 1);
            Ciz();
        }

        void OnDestroy() { if (doku != null) Destroy(doku); }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            Ilerle(dt);
            cizimSayaci -= dt;
            if (cizimSayaci <= 0) { cizimSayaci = 1 / 15f; Ciz(); }
        }

        /// <summary>Test için: kalkışı hemen başlatır ve sure kadar ileri sarar.</summary>
        public void TestKalkis(float sure)
        {
            bekle = 0;
            for (float t = 0; t < sure; t += 1 / 30f) Ilerle(1 / 30f);
            Ciz();
        }

        public bool Kalkiyor => kalkiyor;

        void Ilerle(float dt)
        {
            bulutKayma += dt * 1.6f;
            if (!kalkiyor)
            {
                bekle -= dt;
                if (bekle <= 0) { kalkiyor = true; teker = true; x = -UW / 2f; y = TEKER_Y; egim = 0; hiz = 10; GameAudio.Jet(); }
            }
            else
            {
                // Kalkış koşusu: hızlanır, pistin ortasını geçince burnu kalkar, sonra tırmanır ve tekerlekler toplanır
                hiz += dt * 6;
                x += hiz * dt;
                if (x > W * 0.45f) egim = Mathf.MoveTowards(egim, 12, dt * 7);
                if (egim > 5) y += hiz * Mathf.Tan((egim + 2) * Mathf.Deg2Rad) * dt;
                if (y > TEKER_Y + 6) teker = false;
                if (x - UW / 2f > W || y - UH / 2f > H) { kalkiyor = false; bekle = Random.Range(bekleme.x, bekleme.y); }
            }
        }

        void Ciz()
        {
            Kare(kare, gok, on, bulutKayma);
            if (kalkiyor)
            {
                int e = Mathf.Clamp(Mathf.RoundToInt(egim / 3), 0, EGIM.Length - 1);
                Yapistir(kare, ucak[e * 2 + (teker ? 0 : 1)], UW, UH, Mathf.RoundToInt(x - UW / 2f), Mathf.RoundToInt(y - UH / 2f + UcakTabani));
            }
            doku.SetPixels32(kare);
            doku.Apply(false);
        }

        // ======================= Çizim (editörde önizleme için de kullanılır) =======================

        /// <summary>Uçak resminin merkezi ile tekerleklerin altı arasındaki fark (piksel): tekerlekler pistin üstüne bassın.</summary>
        static float UcakTabani => 0.112f * UcakBoy;
        const float UcakBoy = 80;

        /// <summary>Bir kare: uçak pistin ortasında, tekerlekler yerde (editördeki görünüm).</summary>
        public static Texture2D Onizleme()
        {
            Hazirla(out var g, out var o, out var u);
            var k = new Color32[W * H];
            Kare(k, g, o, 20);
            Yapistir(k, u[0], UW, UH, W / 2 - UW / 2, Mathf.RoundToInt(TEKER_Y - UH / 2f + UcakTabani));
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            t.SetPixels32(k); t.Apply();
            return t;
        }

        static Color32 R(float r, float g, float b) => new Color32((byte)(Mathf.Clamp01(r) * 255), (byte)(Mathf.Clamp01(g) * 255), (byte)(Mathf.Clamp01(b) * 255), 255);
        static Color32 R(Color c) => R(c.r, c.g, c.b);

        static void Hazirla(out Color32[] gok, out Color32[] on, out Color32[][] ucak)
        {
            var rnd = new System.Random(4);
            float Gurultu() => (float)rnd.NextDouble() * 2 - 1;
            Color ufukRenk = new Color(0.80f, 0.85f, 0.90f), tepe = new Color(0.33f, 0.52f, 0.80f);

            // Gökyüzü: ufka doğru açılan mavi
            gok = new Color32[W * H];
            for (int yy = 0; yy < H; yy++)
            {
                float t = Mathf.Clamp01((yy - UFUK) / (float)(H - UFUK));
                var c = Color.Lerp(ufukRenk, tepe, Mathf.Pow(t, 0.75f));
                for (int xx = 0; xx < W; xx++) gok[yy * W + xx] = R(c);
            }

            // Ön katman (saydam yerlerde gökyüzü görünür): ufuk binaları, çimen, pist
            on = new Color32[W * H];
            var o = on;
            void P(int px, int py, Color c) { if (px >= 0 && px < W && py >= 0 && py < H) o[py * W + px] = R(c); }
            void Dortgen(int x0, int y0, int x1, int y1, Color c, float pus = 0)
            {
                for (int yy = y0; yy < y1; yy++) for (int xx = x0; xx < x1; xx++) P(xx, yy, Color.Lerp(c, ufukRenk, pus));
            }
            const float PUS = 0.35f;   // uzaklık sisi
            // Uzak ağaç sırası
            for (int xx = 0; xx < W; xx++)
            {
                int h = 2 + (int)(1.5f + Mathf.Sin(xx * 0.45f) * 1.2f + Mathf.Sin(xx * 0.17f + 1) * 1.3f);
                Dortgen(xx, UFUK, xx + 1, UFUK + h, new Color(0.22f, 0.32f, 0.24f), 0.45f);
            }
            // Terminal: alçak uzun bina, cam şerit, çatı
            Dortgen(6, UFUK, 88, UFUK + 10, new Color(0.62f, 0.64f, 0.68f), PUS);
            Dortgen(6, UFUK + 3, 88, UFUK + 7, new Color(0.26f, 0.36f, 0.46f), PUS);
            for (int xx = 8; xx < 88; xx += 6) Dortgen(xx, UFUK + 3, xx + 1, UFUK + 7, new Color(0.5f, 0.52f, 0.55f), PUS);
            Dortgen(4, UFUK + 10, 90, UFUK + 11, new Color(0.45f, 0.46f, 0.5f), PUS);
            // Körükler
            foreach (int kx in new[] { 24, 52, 74 }) Dortgen(kx, UFUK + 1, kx + 8, UFUK + 4, new Color(0.55f, 0.56f, 0.58f), PUS);
            // Kontrol kulesi: gövde, cam kabin, çatı ve anten
            Dortgen(98, UFUK, 102, UFUK + 22, new Color(0.70f, 0.70f, 0.72f), PUS);
            Dortgen(95, UFUK + 22, 105, UFUK + 27, new Color(0.22f, 0.33f, 0.38f), PUS);
            Dortgen(94, UFUK + 27, 106, UFUK + 29, new Color(0.55f, 0.55f, 0.58f), PUS);
            Dortgen(99, UFUK + 29, 100, UFUK + 33, new Color(0.4f, 0.4f, 0.42f), PUS);
            P(99, UFUK + 33, new Color(0.9f, 0.15f, 0.1f));
            // Hangar: kemerli çatı, büyük kapı
            for (int xx = 114; xx < 156; xx++)
            {
                float u = (xx - 135f) / 21f;
                int h = 9 + Mathf.RoundToInt(5 * Mathf.Sqrt(Mathf.Max(0, 1 - u * u)));
                Dortgen(xx, UFUK, xx + 1, UFUK + h, new Color(0.66f, 0.66f, 0.63f), PUS);
            }
            Dortgen(120, UFUK, 150, UFUK + 8, new Color(0.38f, 0.38f, 0.40f), PUS);
            for (int xx = 121; xx < 150; xx += 5) Dortgen(xx, UFUK, xx + 1, UFUK + 8, new Color(0.46f, 0.46f, 0.48f), PUS);
            // Çimen (uzak), taksi yolu ışıkları
            for (int yy = PIST_UST; yy < UFUK; yy++)
                for (int xx = 0; xx < W; xx++) P(xx, yy, Color.Lerp(new Color(0.40f, 0.48f, 0.28f), new Color(0.50f, 0.56f, 0.40f), (yy - PIST_UST) / 10f) * (1 + Gurultu() * 0.04f));
            for (int xx = 4; xx < W; xx += 11) P(xx, PIST_UST + 1, new Color(0.35f, 0.5f, 0.95f));
            // Pist: asfalt, kenar çizgileri, kesik orta çizgi, tekerlek izleri
            for (int yy = PIST_ALT; yy < PIST_UST; yy++)
                for (int xx = 0; xx < W; xx++)
                {
                    float iz = (yy == 13 || yy == 14 || yy == 21) ? -0.05f : 0;
                    float v = 0.34f + Gurultu() * 0.025f + iz;
                    P(xx, yy, new Color(v, v + 0.01f, v + 0.03f));
                }
            Dortgen(0, PIST_ALT + 1, W, PIST_ALT + 2, new Color(0.86f, 0.86f, 0.84f));
            Dortgen(0, PIST_UST - 2, W, PIST_UST - 1, new Color(0.86f, 0.86f, 0.84f));
            for (int xx = 2; xx < W; xx += 14) Dortgen(xx, 18, xx + 8, 19, new Color(0.9f, 0.9f, 0.88f));
            for (int xx = 0; xx < W; xx += 9) P(xx, PIST_UST - 1, new Color(0.95f, 0.9f, 0.6f));
            // Ön çimen
            for (int yy = 0; yy < PIST_ALT; yy++)
                for (int xx = 0; xx < W; xx++) P(xx, yy, new Color(0.30f, 0.38f, 0.22f) * (1 + Gurultu() * 0.06f));

            // Uçaklar: kalkan uçak (eğim × teker), terminalde park etmiş küçük bir uçak
            ucak = new Color32[EGIM.Length * 2][];
            for (int e = 0; e < EGIM.Length; e++)
                for (int t = 0; t < 2; t++) ucak[e * 2 + t] = UcakCiz(UW, UH, UcakBoy, EGIM[e], t == 0);
            var park = UcakCiz(40, 18, 30, 0, true, true);
            Yapistir(on, park, 40, 18, 30, UFUK - 9 + 4, PUS + 0.15f);
        }

        /// <summary>Kare: gökyüzü, kayan bulutlar, ön katman.</summary>
        static void Kare(Color32[] k, Color32[] gok, Color32[] on, float bulutKayma)
        {
            System.Array.Copy(gok, k, k.Length);
            // Bulutlar: birkaç elips kümesi, üstü beyaz, altı gölgeli; sağa doğru kayar
            var bulutlar = new (float x, float y, float s)[] { (10, 88, 1.2f), (62, 76, 0.8f), (110, 92, 1f), (150, 70, 0.7f) };
            foreach (var b in bulutlar)
            {
                float bx = Mathf.Repeat(b.x + bulutKayma * (0.6f + b.s * 0.4f), W + 60) - 30;
                for (int p = 0; p < 4; p++)
                {
                    float cx = bx + (p - 1.5f) * 7 * b.s, cy = b.y + (p == 1 || p == 2 ? 3 : 0) * b.s;
                    float rx = (p == 1 || p == 2 ? 8 : 6) * b.s, ry = (p == 1 || p == 2 ? 5 : 3.5f) * b.s;
                    for (int yy = Mathf.Max(UFUK, (int)(cy - ry)); yy <= Mathf.Min(H - 1, (int)(cy + ry)); yy++)
                        for (int xx = Mathf.Max(0, (int)(cx - rx)); xx <= Mathf.Min(W - 1, (int)(cx + rx)); xx++)
                        {
                            float dx = (xx - cx) / rx, dy = (yy - cy) / ry;
                            if (dx * dx + dy * dy > 1) continue;
                            float golge = Mathf.Clamp01((cy - yy) / ry * 0.8f + 0.2f);
                            k[yy * W + xx] = R(Color.Lerp(new Color(0.97f, 0.97f, 0.98f), new Color(0.76f, 0.80f, 0.87f), golge));
                        }
                }
            }
            for (int i = 0; i < k.Length; i++) if (on[i].a > 0) k[i] = on[i];
        }

        /// <summary>Resmi (saydam yerleri atlayarak) kareye yapıştırır; pus verilirse ufuk rengine karıştırır.</summary>
        static void Yapistir(Color32[] k, Color32[] resim, int rw, int rh, int x0, int y0, float pus = 0)
        {
            var ufuk = new Color(0.80f, 0.85f, 0.90f);
            for (int yy = 0; yy < rh; yy++)
            {
                int ky = y0 + yy;
                if (ky < 0 || ky >= H) continue;
                for (int xx = 0; xx < rw; xx++)
                {
                    int kx = x0 + xx;
                    if (kx < 0 || kx >= W) continue;
                    var c = resim[yy * rw + xx];
                    if (c.a < 128) continue;
                    k[ky * W + kx] = pus > 0 ? R(Color.Lerp(c, ufuk, pus)) : c;
                }
            }
        }

        /// <summary>
        /// Yandan yolcu uçağı (burnu sağda): beyaz gövde, kırmızı-lacivert şerit, pencere sırası, kokpit, lacivert kuyruk,
        /// kanat altında motor, istenirse iniş takımı. boy: uçağın piksel uzunluğu; egim: burun yukarı derece.
        /// 2×2 örnekleme ile kenarlar düzgün, saydamlık ikili (PSX). Eğik çizimlerde pencere sırası ve lacivert şerit yok.
        /// </summary>
        static Color32[] UcakCiz(int rw, int rh, float boy, float egim, bool teker, bool sade = false)
        {
            var px = new Color32[rw * rh];
            float a = egim * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
            Color beyaz = new Color(0.96f, 0.96f, 0.97f), alt = new Color(0.78f, 0.80f, 0.83f), lacivert = new Color(0.10f, 0.16f, 0.40f),
                kirmizi = new Color(0.78f, 0.12f, 0.12f), cam = new Color(0.12f, 0.17f, 0.25f), gri = new Color(0.62f, 0.64f, 0.67f), koyu = new Color(0.12f, 0.12f, 0.13f);

            bool Renk(float u, float v, out Color c)
            {
                c = default;
                // İniş takımı (gövdenin altında, önce çizilir ki gövde üstüne binsin)
                if (teker)
                {
                    if ((Mathf.Abs(u - 0.84f) < 0.006f && v < -0.05f && v > -0.1f) || (Mathf.Abs(u - 0.5f) < 0.008f && v < -0.05f && v > -0.1f)) { c = gri; return true; }
                    foreach (var tu in new[] { 0.84f, 0.48f, 0.52f })
                        if (Sq((u - tu) / 0.016f) + Sq((v + 0.1f) / 0.012f) < 1) { c = koyu; return true; }
                }
                // Yakın kanattaki motor gövdenin önünde
                if (Sq((u - 0.53f) / 0.07f) + Sq((v + 0.068f) / 0.027f) < 1)
                {
                    c = u > 0.585f ? koyu : (v > -0.06f ? new Color(0.82f, 0.83f, 0.85f) : gri); return true;
                }
                // Gövde: burun yuvarlak, kuyruk konisi yukarı kalkar
                if (u > 0.04f && u < 0.985f)
                {
                    float r = 0.055f, mv = 0;
                    if (u > 0.88f) r *= Mathf.Sqrt(Mathf.Max(0, 1 - Sq((u - 0.88f) / 0.105f)));
                    if (u < 0.26f) { float k = (0.26f - u) / 0.22f; mv = k * 0.035f; r *= 1 - k * 0.65f; }
                    float dv = v - mv;
                    if (Mathf.Abs(dv) < r)
                    {
                        if (!sade && egim < 1)   // eğikken bir piksellik ayrıntılar merdivenleşip gövdeyi çizgili gösteriyor
                        {
                            if (u > 0.905f && u < 0.95f && dv > r * 0.05f && dv < r * 0.55f - (u - 0.905f) * 0.4f) { c = cam; return true; }   // kokpit
                            if (u > 0.3f && u < 0.86f && Mathf.Abs(dv - 0.016f) < 0.007f && Mathf.Repeat(u * 36, 1) < 0.45f && Mathf.Abs(u - 0.58f) > 0.025f) { c = cam; return true; }   // pencereler
                        }
                        if (dv > -0.008f && dv < 0.003f && u > 0.1f && u < 0.95f) { c = kirmizi; return true; }   // şerit
                        if (egim < 1 && dv > -0.016f && dv <= -0.008f && u > 0.1f && u < 0.95f) { c = lacivert; return true; }
                        c = dv < -r * 0.45f ? alt : beyaz; return true;
                    }
                }
                // Dikey kuyruk: arkaya yatık yamuk, lacivert, kırmızı şeritli
                float kTaban = 0.045f, kTepe = 0.22f;
                if (v > kTaban && v < kTepe)
                {
                    float t = (v - kTaban) / (kTepe - kTaban);
                    float on = Mathf.Lerp(0.22f, 0.12f, t), arka = Mathf.Lerp(0.07f, 0.035f, t);
                    if (u > arka && u < on) { c = (t > 0.45f && t < 0.6f) ? kirmizi : lacivert; return true; }
                }
                // Yatay kuyruk
                if (u > 0.015f && u < 0.15f && Mathf.Abs(v - 0.045f) < 0.008f) { c = gri; return true; }
                // Kanat (yandan ince)
                if (u > 0.36f && u < 0.64f && Mathf.Abs(v + 0.032f + (u - 0.5f) * 0.03f) < 0.007f) { c = gri; return true; }
                return false;
            }

            for (int yy = 0; yy < rh; yy++)
                for (int xx = 0; xx < rw; xx++)
                {
                    Color top = Color.clear; int say = 0;
                    for (int s = 0; s < 4; s++)
                    {
                        float sx = xx + 0.25f + (s % 2) * 0.5f - rw / 2f, sy = yy + 0.25f + (s / 2) * 0.5f - rh / 2f;
                        // Ekrandan uçağın kendi eksenine: eğimi geri döndür, boya böl
                        float u = (sx * cs + sy * sn) / boy + 0.5f, v = (-sx * sn + sy * cs) / boy;
                        if (Renk(u, v, out var c)) { top += c; say++; }
                    }
                    if (say >= 2) { var c = top / say; px[yy * rw + xx] = R(c); }
                }
            return px;
        }

        static float Sq(float f) => f * f;
    }
}

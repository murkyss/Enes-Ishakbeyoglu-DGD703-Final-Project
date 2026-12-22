using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bir "ekran dokusu": kendi kamerası olan küçük bir kanvas, bir RenderTexture'a çizilir.
    /// Sadece "Sahneyi Kur" aracı oluşturur; sahnede EkranTuvalleri altında durur.
    /// </summary>
    public class ScreenCanvas
    {
        public readonly RectTransform icerik, ust;
        public readonly CanvasGroup grup;
        public readonly UIShape sekil, ustSekil;

        public ScreenCanvas(Transform kok, string ad, int w, int h, int no, Color arka, RenderTexture rt, Texture2D tarama)
        {
            var go = new GameObject("Canvas_" + ad) { layer = 5 };
            go.transform.SetParent(kok, false);
            go.transform.position = new Vector3(10000 + no * 300, 10000, 0);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 1;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = arka;
            cam.cullingMask = 1 << 5; cam.nearClipPlane = 0.1f; cam.farClipPlane = 20;
            cam.depth = -10; cam.targetTexture = rt;
            cam.allowHDR = false; cam.allowMSAA = false; cam.useOcclusionCulling = false;

            var cgo = new GameObject("Canvas", typeof(RectTransform)) { layer = 5 };
            cgo.transform.SetParent(go.transform, false);
            var canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5;
            // Kanvas boyutu RenderTexture'ınkiyle aynı (piksel koordinatı)
            ((RectTransform)cgo.transform).sizeDelta = new Vector2(w, h);

            icerik = UI.Kutu(cgo.transform, "Icerik"); UI.Gerdir(icerik);
            grup = icerik.gameObject.AddComponent<CanvasGroup>();
            sekil = UI.Sekil(icerik, h);
            ust = UI.Kutu(cgo.transform, "Ust"); UI.Gerdir(ust);
            ustSekil = UI.Sekil(ust, h);
            if (tarama != null)
            {
                var tr = UI.Resim(cgo.transform, tarama, Color.white);
                tr.name = "Scanlines";
                UI.Gerdir(tr.rectTransform);
                tr.uvRect = new Rect(0, 0, 1, h / 3f);
            }
        }
    }

    /// <summary>Oyundaki tüm ekranlar (HTML'deki borsaCiz, pcCiz, terminalCiz, tvCiz, kapiCiz, posterCiz).</summary>
    public static class ScreenDisplays
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static ScreenBindings B;
        static Texture2D siluetDoku;
        /// <summary>Müfettiş modelinden çıkarılmış gölge (Resources/InspectorSilhouette.png); yoksa çizilmiş gölge kullanılır.</summary>
        static float[] siluetKaynak;
        static float siluetBlur = -1, zaman;

        public static readonly Dictionary<string, string> BOLGE_RENK = new Dictionary<string, string>
        { ["yesil"] = "#47ff7a", ["sari"] = "#ffd23a", ["kirmizi"] = "#ff4433" };
        public static readonly Dictionary<string, string> BOLGE_AD = new Dictionary<string, string>
        { ["yesil"] = "ÇOK YAVAŞ", ["sari"] = "KONTROLLÜ ÇÖKÜŞ", ["kirmizi"] = "MANİPÜLASYON!" };

        public static string F2(float v) => v.ToString("0.00", Inv);
        public static string F1(float v) => v.ToString("0.0", Inv);
        // ---- Mesai saati: her bölüm 12:00'de başlar; saat her bölümde aynı hızda akar (bir saat = SAAT_SANIYE sn),
        //      bitiş saatini bölümün süresi belirler (180 sn → 17:00, 216 sn → 18:00) ----
        public const int MESAI_BAS = 12;
        /// <summary>Oyunda bir saat kaç gerçek saniye sürer (bütün bölümlerde aynı).</summary>
        public const float SAAT_SANIYE = 36f;
        /// <summary>Geçen süreye göre mesai saati, günün dakikası olarak (12:00 = 720).</summary>
        public static float MesaiDakika(float gecen, float sure) => MESAI_BAS * 60 + Mathf.Clamp(gecen, 0, sure) / SAAT_SANIYE * 60;
        /// <summary>Bölümün mesai bitişi, günün dakikası olarak (tam dakikaya yuvarlanır).</summary>
        public static float BitisDakika(float sure) => Mathf.Round(MESAI_BAS * 60 + sure / SAAT_SANIYE * 60);
        public static string BitisSaati(float sure) => SaatYaz(BitisDakika(sure));
        public static int MesaiSaat(float gecen, float sure) => Mathf.FloorToInt(MesaiDakika(gecen, sure) / 60 + 1e-4f);
        public static string SaatYaz(float dakika) { int d = Mathf.FloorToInt(dakika + 1e-3f); return (d / 60).ToString("00", Inv) + ":" + (d % 60).ToString("00", Inv); }
        public static string MesaiSaati(float gecen, float sure) => SaatYaz(MesaiDakika(gecen, sure));
        public static string MesaiAraligi(float sure) => $"{MESAI_BAS}:00–{BitisSaati(sure)}";

        public static string ZamanYaz(float s)
        {
            int k = Mathf.Max(0, Mathf.CeilToInt(s));
            return (k / 60) + ":" + (k % 60).ToString("00", Inv);
        }

        static Color H(string h, float a = 1) => UI.Hex(h, a);

        // ===================== Kurulum (sadece editör aracı çağırır) =====================

        /// <summary>
        /// Ekran kanvaslarını kok altına kurar. doku: üretilen dokuyu varlık olarak kaydeder;
        /// rt: ada ve boyuta göre RenderTexture varlığı döndürür.
        /// </summary>
        public static ScreenBindings Insa(Transform kok, Func<Texture2D, string, Texture2D> doku, Func<string, int, int, RenderTexture> rt)
        {
            var b = kok.gameObject.AddComponent<ScreenBindings>();
            var t22 = doku(UI.TaramaDokusu(0.22f), "Tarama_22");
            var t18 = doku(UI.TaramaDokusu(0.18f), "Tarama_18");
            var t15 = doku(UI.TaramaDokusu(0.15f), "Tarama_15");

            // --- Borsa ekranı 512x256 ---
            var borsa = new ScreenCanvas(kok, "borsa", 512, 256, 0, H("#010603"), rt("borsa", 512, 256), t22);
            b.borsaSekil = borsa.sekil; b.borsaUst = borsa.ustSekil; b.borsaGrup = borsa.grup;
            var bi = borsa.icerik;
            b.bSirket = UI.YaziNokta(bi, 10, 14, "İFLS · İFLAS HOLDİNG A.Ş.", 16, H("#8dffb0"), TextAnchor.MiddleLeft, true);
            b.bSaat = UI.YaziNokta(bi, 502, 14, "SAAT 12:00", 16, H("#8dffb0"), TextAnchor.MiddleRight, true);
            b.bFiyat = UI.YaziNokta(bi, 12, 66, "$100.00", 58, H("#47ff7a"), TextAnchor.MiddleLeft, true);
            b.bOk = UI.YaziNokta(bi, 270, 66, "▲", 30, H("#47ff7a"), TextAnchor.MiddleLeft, true);
            b.bDegisim = UI.YaziNokta(bi, 14, 104, "", 14, H("#6fdc8c"), TextAnchor.MiddleLeft);
            b.bUstEt = UI.YaziNokta(bi, 14, 126, "$120", 11, H("#3d8a55"), TextAnchor.MiddleLeft);
            b.bSifirEt = UI.YaziNokta(bi, 14, 237, "$0", 11, H("#3d8a55"), TextAnchor.MiddleLeft);
            UI.YaziNokta(bi, 425, 96, "ÇÖKÜŞ HIZI", 12, H("#8dffb0"), TextAnchor.MiddleCenter, true);
            b.bBolge = UI.YaziNokta(bi, 425, 222, "ÇOK YAVAŞ", 15, H("#47ff7a"), TextAnchor.MiddleCenter, true);
            b.bHiz = UI.YaziNokta(bi, 425, 240, "", 12, H("#6fdc8c"), TextAnchor.MiddleCenter);
            b.bAlarm = UI.YaziNokta(borsa.ust, 256, 15, "", 17, Color.white, TextAnchor.MiddleCenter, true);
            b.bUps = UI.YaziNokta(borsa.ust, 502, 104, "UPS MODU", 13, H("#ffcf4a"), TextAnchor.MiddleRight, true);
            b.bUps.enabled = false;

            // --- Bilgisayar monitörleri 128x128 ---
            for (int i = 0; i < 3; i++)
            {
                var t = new ScreenCanvas(kok, "pc" + i, 128, 128, 1 + i, H("#0b0d0c"), rt("pc" + i, 128, 128), t18);
                b.pcSekil[i] = t.sekil;
                var hb = UI.Kutu(t.icerik, "Haber"); UI.Gerdir(hb); b.pcHaber[i] = hb.gameObject;
                UI.YaziNokta(hb, 6, 6, "SON DAKİKA", 11, Color.white, TextAnchor.UpperLeft, true);
                b.pcManset[i] = UI.YaziNokta(hb, 6, 30, "CEO\nKAÇTI!!!", 16, H("#cc0000"), TextAnchor.UpperLeft, true);
                b.pcManset[i].lineSpacing = 0.97f;
                b.pcPaylasim[i] = UI.YaziNokta(hb, 6, 104, "", 10, H("#333333"), TextAnchor.UpperLeft);
                hb.gameObject.SetActive(false);
                var nr = UI.Kutu(t.icerik, "Normal"); UI.Gerdir(nr); b.pcNormal[i] = nr.gameObject;
                b.pcAg[i] = UI.YaziNokta(nr, 4, 3, "İFLAS-NET 98", 10, Color.black, TextAnchor.UpperLeft, true);
                UI.YaziNokta(nr, 6, 24, "Yeni gönderi:", 11, Color.white, TextAnchor.UpperLeft);
                b.pcTaslak[i] = UI.YaziNokta(nr, 6, 42, "CEO KAÇTI!!!", 12, H("#ffef7a"), TextAnchor.UpperLeft, true);
                UI.YaziNokta(nr, 6, 66, "[GÖNDER] için", 10, Color.white, TextAnchor.UpperLeft);
                UI.YaziNokta(nr, 6, 78, "bilgisayara geç", 10, Color.white, TextAnchor.UpperLeft);
            }

            // --- Terminal 128x128 ---
            var terminal = new ScreenCanvas(kok, "terminal", 128, 128, 4, H("#021006"), rt("terminal", 128, 128), t22);
            b.terminalSekil = terminal.sekil;
            var tg = UI.Kutu(terminal.icerik, "Grup"); UI.Gerdir(tg); b.terminalGrup = tg.gameObject;
            UI.YaziNokta(tg, 64, 22, "HİSSE", 12, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(tg, 64, 38, "GERİ ALIM", 12, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            b.terminalDurum = UI.YaziNokta(tg, 64, 72, "[HAZIR]", 18, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(tg, 64, 104, "BOT: AKTİF", 10, H("#3d8a55"), TextAnchor.MiddleCenter);

            // --- Televizyon 128x128 ---
            var tv = new ScreenCanvas(kok, "tv", 128, 128, 5, H("#101112"), rt("tv", 128, 128), t15);
            b.tvSekil = tv.sekil;
            var vg = UI.Kutu(tv.icerik, "Haber"); UI.Gerdir(vg); b.tvGrup = vg.gameObject;
            UI.YaziNokta(vg, 4, 95, "SON DAKİKA", 11, Color.white, TextAnchor.MiddleLeft, true);
            b.tvKayan = UI.YaziNokta(vg, 128, 116, "YILIN ŞİRKETİ: İFLAS HOLDİNG", 10, H("#ffef7a"), TextAnchor.MiddleLeft, true);
            vg.gameObject.SetActive(false);

            // --- Kapı camı 128x256: buzlu cam + ters yazı + müfettiş gölgesi ---
            var kapi = new ScreenCanvas(kok, "kapi", 128, 256, 6, H("#b8c3c6"), rt("kapi", 128, 256), null);
            b.kapiBuzlu = UI.Resim(kapi.icerik, doku(BuzluDoku(), "BuzluCam"), Color.white);
            b.kapiBuzlu.name = "FrostedGlass";
            UI.Gerdir(b.kapiBuzlu.rectTransform);
            var golge = new Color(40 / 255f, 50 / 255f, 60 / 255f, 0.55f);
            b.kapiSirket = UI.YaziNokta(kapi.icerik, 64, 30, "İFLAS HOLDİNG", 13, golge, TextAnchor.MiddleCenter, true);
            b.kapiAlt = UI.YaziNokta(kapi.icerik, 64, 47, "ALIM-SATIM", 10, golge, TextAnchor.MiddleCenter);
            b.kapiSirket.rectTransform.localScale = new Vector3(-1, 1, 1); // dışarıdan okunuyor: ayna
            b.kapiAlt.rectTransform.localScale = new Vector3(-1, 1, 1);
            b.kapiSiluet = UI.Resim(kapi.icerik, null, new Color(20 / 255f, 24 / 255f, 30 / 255f, 0));
            b.kapiSiluet.name = "InspectorShadow";
            UI.SolUst(b.kapiSiluet.rectTransform, 0, 0, 128, 256);

            // --- Motivasyon posteri 128x256 ---
            var poster = new ScreenCanvas(kok, "poster", 128, 256, 7, H("#f1e6c8"), rt("poster", 128, 256), null);
            b.posterSekil = poster.sekil;
            UI.YaziNokta(poster.icerik, 64, 36, "BÜYÜME!", 22, Color.white, TextAnchor.MiddleCenter, true);
            UI.YaziNokta(poster.icerik, 64, 222, "HEDEF 2000", 12, H("#333333"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(poster.icerik, 64, 238, "%300", 12, H("#333333"), TextAnchor.MiddleCenter, true);

            // --- Kalkış panosu 256x128 (havalimanı mekanında) ---
            var pano = new ScreenCanvas(kok, "pano", 256, 128, 8, H("#050505"), rt("pano", 256, 128), t18);
            b.panoSekil = pano.sekil;
            UI.YaziNokta(pano.icerik, 8, 12, "KALKIŞ · DEPARTURES", 15, H("#ffcf4a"), TextAnchor.MiddleLeft, true);
            for (int i = 0; i < 4; i++)
                b.panoSatir[i] = UI.YaziNokta(pano.icerik, 8, 40 + i * 24, "", 15, H("#ffb43a"), TextAnchor.MiddleLeft, true);
            return b;
        }

        static Texture2D BuzluDoku()
        {
            var t = new Texture2D(64, 128, TextureFormat.RGBA32, false);
            var taban = UI.Hex("#b8c3c6");
            var px = new Color[64 * 128];
            var r = new System.Random(5);
            for (int i = 0; i < px.Length; i++)
            {
                float a = r.NextDouble() < 0.25 ? (float)r.NextDouble() * 0.12f : 0;
                px[i] = Color.Lerp(taban, Color.white, a);
            }
            t.SetPixels(px); t.Apply();
            return t;
        }

        // ===================== Oyun sırasında =====================

        public static void Bagla(ScreenBindings b)
        {
            B = b;
            foreach (var t in b.GetComponentsInChildren<Text>(true)) t.font = UI.Font;
            siluetDoku = new Texture2D(128, 256, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var kaynak = Resources.Load<Texture2D>("InspectorSilhouette");
            siluetKaynak = null;
            if (kaynak != null && kaynak.isReadable && kaynak.width == 128 && kaynak.height == 256)
                siluetKaynak = System.Array.ConvertAll(kaynak.GetPixels32(), c => c.a / 255f);
            b.kapiSiluet.texture = siluetDoku;
            siluetBlur = -1; zaman = 0;
            PosterCiz();
            // Bilgisayar ekranındaki ipucu yazıları (sahnede ayrı alanı yok, yazısından bulunur): biri yazarken "YAZILIYOR..."
            for (int i = 0; i < pcIpucu.Length && i < b.pcNormal.Length; i++)
            {
                pcIpucu[i] = null;
                if (b.pcNormal[i] == null) continue;
                foreach (var t in b.pcNormal[i].GetComponentsInChildren<Text>(true))
                {
                    if (t.text == "[GÖNDER] için") pcIpucu[i] = t;
                    else if (t.text == "klavyeye vur") t.text = "bilgisayara geç";
                }
            }
        }

        static readonly Text[] pcIpucu = new Text[3];

        /// <summary>Şirkete özel yazılar: bölüm seçilince çağrılır. Eski sahnede eksik olanlar atlanır.</summary>
        public static void SirketYaz(LevelData b)
        {
            if (B == null) return;
            Yaz(B.bSirket, $"{b.kod} · {b.unvan}");
            foreach (var t in B.pcAg) Yaz(t, b.ag);
            foreach (var t in B.pcTaslak) Yaz(t, b.IlkManset);
            Yaz(B.kapiSirket, b.kapi);
            Yaz(B.kapiAlt, b.kapiAlt);
            Yaz(B.tvKayan, b.tvKayan);
        }

        static void Yaz(Text t, string s) { if (t != null) t.text = s; }

        static void PosterCiz()
        {
            var ps = B.posterSekil;
            ps.Temizle();
            ps.Dortgen(0, 0, 128, 70, H("#1a3f8a"));
            var ok = new List<Vector2> { new Vector2(16, 200), new Vector2(50, 160), new Vector2(72, 176), new Vector2(112, 96) };
            ps.CokluCizgi(ok, 7, H("#1f8a3a"));
            ps.Cokgen(new[] { new Vector2(112, 86), new Vector2(98, 108), new Vector2(120, 110) }, H("#1f8a3a"));
        }

        /// <summary>
        /// Müfettiş silueti (takım elbiseli paket karakterine benzer): köşeli kafa, üstte saç, kulaklar, boyun, geniş omuzlu ceket,
        /// gövdeden ayrık kollar; içte gömlek yakasının açık V'si ve koyu kravat. Kenar yumuşaklığı "blur" kadar (kanvas pikseli).
        /// </summary>
        static void SiluetUret(float blur)
        {
            if (siluetKaynak != null) { SiluetBulanik(blur); return; }
            float b = Mathf.Max(0.8f, blur / 2f);
            float Kapsa(float d) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-b, b, d));
            var px = new Color[128 * 256];
            for (int py = 0; py < 256; py++)
                for (int x = 0; x < 128; x++)
                {
                    float X = x + 0.5f, Y = 255 - py + 0.5f; // kanvas koordinatı (y aşağı)
                    float kafa = Kutu(X, Y, 64, 93, 16, 21, 10);
                    float sac = Kutu(X, Y, 65.5f, 75, 17.5f, 9, 9);
                    float kulak = Mathf.Min(Kutu(X, Y, 47, 95, 3, 6, 2), Kutu(X, Y, 81, 95, 3, 6, 2));
                    float boyun = Kutu(X, Y, 64, 119, 8, 9, 2);
                    // Ceket: omuzlardan aşağı hafif daralır
                    float daral = Mathf.Clamp01((Y - 140) / 120f) * 4;
                    float govde = Kutu(X, Y, 64, 205, 36 - daral, 76, 18);
                    float omuz = Kutu(X, Y, 64, 143, 47, 13, 13);   // kolları gövdeye bağlar
                    float kol = Mathf.Min(Kutu(X, Y, 19, 212, 9, 70, 8), Kutu(X, Y, 109, 212, 9, 70, 8));
                    float d = Mathf.Min(Mathf.Min(Mathf.Min(kafa, sac), Mathf.Min(kulak, boyun)), Mathf.Min(Mathf.Min(govde, kol), omuz));
                    float a = Kapsa(d);
                    // Gömlek yakası (açık) ve kravat (koyu): camın ardında bile takım elbise okunsun
                    float v = Mathf.Max(Mathf.Abs(X - 64) - (166 - Y) * 0.32f, Mathf.Max(130 - Y, Y - 166));
                    float kravat = Mathf.Max(Kutu(X, Y, 64, 152, 3.5f, 16, 1), -Kutu(X, Y, 64, 132, 9, 4, 0));
                    a *= Mathf.Lerp(1, 0.45f, Kapsa(v) * (1 - Kapsa(kravat)));
                    px[py * 128 + x] = new Color(1, 1, 1, a);
                }
            siluetDoku.SetPixels(px);
            siluetDoku.Apply();
        }

        /// <summary>Modelden çıkarılmış gölgeyi camın bulanıklığı kadar yumuşatır (iki geçişli kutu bulanıklığı).</summary>
        static void SiluetBulanik(float blur)
        {
            const int W = 128, H = 256;
            int r = Mathf.Max(0, Mathf.RoundToInt(blur * 0.3f));
            var a = (float[])siluetKaynak.Clone();
            var gecici = new float[a.Length];
            for (int gec = 0; gec < 2 && r > 0; gec++)
            {
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float top = 0; int say = 0;
                        for (int dx = -r; dx <= r; dx++) { int xx = x + dx; if (xx < 0 || xx >= W) continue; top += a[y * W + xx]; say++; }
                        gecici[y * W + x] = top / say;
                    }
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float top = 0; int say = 0;
                        for (int dy = -r; dy <= r; dy++) { int yy = y + dy; if (yy < 0 || yy >= H) continue; top += gecici[yy * W + x]; say++; }
                        a[y * W + x] = top / say;
                    }
            }
            var px = new Color[W * H];
            for (int i = 0; i < px.Length; i++) px[i] = new Color(1, 1, 1, a[i]);
            siluetDoku.SetPixels(px);
            siluetDoku.Apply();
        }

        /// <summary>Köşeleri yuvarlatılmış dikdörtgene işaretli uzaklık (içeride eksi).</summary>
        static float Kutu(float x, float y, float cx, float cy, float yx, float yy, float r)
        {
            float qx = Mathf.Abs(x - cx) - yx + r, qy = Mathf.Abs(y - cy) - yy + r;
            return new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0) - r;
        }
        static float Sq(float v) => v * v;

        public static void Guncelle(GameState o, GameSettings A, float dt, float t)
        {
            if (B == null) return;
            zaman -= dt;
            if (zaman > 0) return;
            zaman = 0.1f;
            BorsaCiz(o, A, t);
            for (int i = 0; i < 3; i++) PcCiz(o, A, i);
            TerminalCiz(o);
            TvCiz(o, t);
            KapiCiz(o);
            if (B.panoSekil != null) PanoCiz(o, A, t);
        }

        /// <summary>Kalkış panosu: CEO'nun uçağı mesai bitince kalkar, yani sayaç mesainin kalanı.</summary>
        static void PanoCiz(GameState o, GameSettings A, float t)
        {
            var g = B.panoSekil;
            g.Temizle();
            g.Dortgen(0, 0, 256, 24, H("#1a1406"));
            for (int i = 0; i < 4; i++) g.Dortgen(4, 30 + i * 24, 248, 20, H("#101010"));
            float kalan = A.sure - o.gecen;
            bool yan = Mathf.FloorToInt(t * 2) % 2 == 0;
            // Bahamalar uçağı mesai bitince kalkar: son saatte "son çağrı"
            string durum = !o.elektrik ? "-----" : kalan > SAAT_SANIYE ? "ZAMANINDA" : yan ? "SON ÇAĞRI" : "";
            Yaz(B.panoSatir[0], $"BAHAMALAR K7 {BitisSaati(A.sure)} {durum}");
            Yaz(B.panoSatir[1], "ZÜRİH     K3 İPTAL");
            Yaz(B.panoSatir[2], "CAYMAN    K5 RÖTAR");
            Yaz(B.panoSatir[3], "MONAKO    K2 BİNİŞ");
        }

        static void BorsaCiz(GameState o, GameSettings A, float t)
        {
            float s = o.gHiz; // tek fiyat tedbirinde ekran gecikir
            string bolge = o.Bolge(A, s);
            bool durdu = o.durdurma > 0;
            var renk = durdu ? H("#ffcf4a") : H(BOLGE_RENK[bolge]);
            bool ups = !o.elektrik;
            B.borsaGrup.alpha = ups ? 0.5f + 0.1f * Mathf.Sin(t * 20) : 1;

            var g = B.borsaSekil;
            g.Temizle();
            g.Dortgen(0, 0, 512, 28, H("#0c2a14"));
            B.bSaat.text = "SAAT " + MesaiSaati(o.gecen, A.sure);
            B.bFiyat.text = "$" + F2(o.gFiyat); B.bFiyat.color = renk;
            B.bOk.text = durdu ? "■" : s > 0.05f ? "▼" : s < -0.05f ? "▲" : "■"; B.bOk.color = renk;
            float fark = o.gFiyat - A.baslangicFiyat;
            string isaret = fark >= 0 ? "+" : "";
            B.bDegisim.text = $"{isaret}{F2(fark)}  ({isaret}{F1(fark)}%)" + (o.Tedbirli(1) ? "  · TEK FİYAT" : "");

            // Hisse grafiği: son fiyatlar yakınlaştırılmış ölçekte, kalın çizgi ve altı dolgulu (PSX çözünürlüğünde uzaktan da okunsun)
            float gx = 12, gy = 112, gw = 318, gh = 132;
            for (int i = 0; i <= 4; i++) g.Cizgi(gx, gy + gh * i / 4, gx + gw, gy + gh * i / 4, 1, H("#0f3a1e"));
            for (int i = 1; i < 6; i++) g.Cizgi(gx + gw * i / 6, gy, gx + gw * i / 6, gy + gh, 1, H("#0b2c17"));
            int n = o.gecmis.Count + 1;
            float alt = o.gFiyat, ust = o.gFiyat;
            foreach (var v in o.gecmis) { alt = Mathf.Min(alt, v); ust = Mathf.Max(ust, v); }
            float pay = Mathf.Max(2.5f, (ust - alt) * 0.18f);
            alt = Mathf.Max(0, alt - pay); ust += pay;
            float Y(float v) => gy + gh - (v - alt) / (ust - alt) * gh;
            var noktalar = new List<Vector2>(n);
            for (int i = 0; i < n; i++)
            {
                float v = i < o.gecmis.Count ? o.gecmis[i] : o.gFiyat;
                noktalar.Add(new Vector2(gx + gw * (n == 1 ? 1 : i / (float)(n - 1)), Y(v)));
            }
            // açılış fiyatı çizgisi (kesik)
            float acilis = A.baslangicFiyat;
            if (acilis > alt && acilis < ust) for (float x = gx; x < gx + gw; x += 10) g.Cizgi(x, Y(acilis), x + 5, Y(acilis), 1.5f, H("#3d8a55"));
            var dolgu = new Color(renk.r, renk.g, renk.b, 0.32f);
            for (int i = 1; i < noktalar.Count; i++)
            {
                Vector2 p0 = noktalar[i - 1], p1 = noktalar[i];
                g.Cokgen(new[] { p0, p1, new Vector2(p1.x, gy + gh), new Vector2(p0.x, gy + gh) }, dolgu);
            }
            if (noktalar.Count >= 2) g.CokluCizgi(noktalar, 7, renk);
            var son = noktalar[noktalar.Count - 1];
            g.Elips(son.x, son.y, 12, 12, new Color(renk.r, renk.g, renk.b, 0.35f));
            g.Elips(son.x, son.y, 7, 7, renk);
            B.bUstEt.text = "$" + Mathf.RoundToInt(ust);
            if (B.bSifirEt != null) B.bSifirEt.text = "$" + Mathf.RoundToInt(alt);

            // çöküş hızı ibresi
            float cx = 425, cy = 190, r = 72;
            float Aci(float v) => Mathf.PI + (Mathf.Clamp(v, -1, 3) + 1) / 4 * Mathf.PI;
            // Uzaktan da okunsun: kalın dilimler, içinde bulunulan dilim parlak, diğerleri sönük
            Color Dilim(string z) { var c = H(BOLGE_RENK[z]); return z == bolge && !durdu ? c : new Color(c.r * 0.4f, c.g * 0.4f, c.b * 0.4f, 1); }
            g.Yay(cx, cy, r, Aci(-1), Aci(A.sariAlt), 28, Dilim("yesil"));
            g.Yay(cx, cy, r, Aci(A.sariAlt), Aci(A.kirmiziAlt), 28, Dilim("sari"));
            g.Yay(cx, cy, r, Aci(A.kirmiziAlt), Aci(3), 28, Dilim("kirmizi"));
            float ib = Aci(s);
            g.Cizgi(cx, cy, cx + Mathf.Cos(ib) * (r + 8), cy + Mathf.Sin(ib) * (r + 8), 8, H("#ffffff"));
            g.Elips(cx, cy, 7, 7, H("#ffffff"));
            // Bölge adı kendi renginde bandın üstünde
            g.Dortgen(345, 211, 160, 22, renk);
            B.bBolge.text = durdu ? "DURDURULDU" : BOLGE_AD[bolge]; B.bBolge.color = H("#04120a");
            B.bHiz.text = durdu ? $"{Mathf.CeilToInt(o.durdurma)} sn" : $"{(s >= 0 ? "-" : "+")}${F2(Mathf.Abs(s))}/sn";

            // alarm / devre kesici şeridi ve UPS etiketi (saydamlıktan etkilenmez)
            var u = B.borsaUst;
            u.Temizle();
            bool yan = (o.alarm || durdu) && Mathf.FloorToInt(t * 4) % 2 == 0;
            if (yan) u.Dortgen(0, 0, 512, 30, durdu ? H("#b07a00") : H("#e01b10"));
            B.bAlarm.enabled = yan;
            B.bAlarm.text = durdu ? $"▌▌ DEVRE KESİCİ · İŞLEMLER DURDU: {Mathf.CeilToInt(o.durdurma)} ▌▌"
                : $"⚠ MANİPÜLASYON ALARMI · POLİS: {Mathf.CeilToInt(o.alarmSayac)} ⚠";
            B.bUps.enabled = ups;
        }

        static void PcCiz(GameState o, GameSettings A, int i)
        {
            var p = o.pc[i];
            var g = B.pcSekil[i];
            g.Temizle();
            bool haber = o.elektrik && p.bekle > 0, normal = o.elektrik && p.bekle <= 0;
            B.pcHaber[i].SetActive(haber);
            B.pcNormal[i].SetActive(normal);
            if (!o.elektrik)
            {
                g.Dortgen(0, 0, 128, 128, H("#0b0d0c"));
                g.Dortgen(14, 10, 40, 60, new Color(1, 1, 1, 0.05f));
            }
            else if (haber)
            {
                g.Dortgen(0, 0, 128, 128, Color.white);
                g.Dortgen(0, 0, 128, 22, H("#cc0000"));
                B.pcManset[i].text = string.Join("\n", (p.manset ?? "CEO KAÇTI!!!").Split(' '));
                B.pcPaylasim[i].text = $"paylaşım: {F1(12.4f + (30 - p.bekle) * 3.1f)}B";
            }
            else
            {
                g.Dortgen(0, 0, 128, 128, H("#0b2a8a"));
                g.Dortgen(0, 0, 128, 16, H("#c0c0c0"));
                g.Dortgen(6, 96, 116, 14, H("#333333"));
                // Biri yazıyorsa çubuk dolup boşalır (yazma göstergesi)
                if (p.mesgul) g.Dortgen(8, 98, 112f * Mathf.PingPong(Time.unscaledTime * 0.8f, 1), 10, H("#4cff7a"));
                if (pcIpucu[i] != null) pcIpucu[i].text = p.mesgul ? "YAZILIYOR..." : "[GÖNDER] için";
            }
        }

        static void TerminalCiz(GameState o)
        {
            var g = B.terminalSekil;
            g.Temizle();
            g.Dortgen(0, 0, 128, 128, o.elektrik ? H("#021006") : H("#080a09"));
            B.terminalGrup.SetActive(o.elektrik);
            bool hazir = o.terminalBekle <= 0, kopuk = o.modemKopuk > 0;
            B.terminalDurum.text = kopuk ? "BAĞLANTI\nYOK" : hazir ? "[HAZIR]" : Mathf.CeilToInt(o.terminalBekle) + " sn";
            B.terminalDurum.color = kopuk ? H("#ff6a5a") : hazir ? H("#6dff8a") : H("#ffcf4a");
        }

        static void TvCiz(GameState o, float t)
        {
            var g = B.tvSekil;
            g.Temizle();
            bool acik = o.tvAcik > 0 && o.elektrik;
            B.tvGrup.SetActive(acik);
            if (acik)
            {
                g.Dortgen(0, 0, 128, 128, H("#14306e"));
                var altin = H("#d4af37");
                g.Dortgen(50, 34, 28, 22, altin); g.Dortgen(60, 56, 8, 12, altin); g.Dortgen(52, 68, 24, 6, altin);
                g.Dortgen(0, 86, 128, 18, H("#cc0000"));
                g.Dortgen(0, 104, 128, 24, Color.black);
                UI.Konumla(B.tvKayan, 128 - (t * 40 % 300), 116);
            }
            else g.DortgenGecis(0, 0, 128, 128, H("#1c1e20"), H("#08090a"));
        }

        static void KapiCiz(GameState o)
        {
            var mf = o.mufettis;
            B.kapiBuzlu.uvRect = new Rect(Random.value, Random.value, 1, 1); // buzlu cam kıpırtısı
            float a = 0, blur = 18, ox = 0;
            if (mf.faz == "adim") { a = mf.t / 3 * 0.5f; blur = 26 - mf.t * 4; ox = 30 - mf.t * 10; }
            else if (mf.faz == "bakiyor") { a = 0.88f; blur = 4; }   // camın ardında durup bakarken seçilsin
            else if (mf.faz == "gidiyor") { a = 0.6f * (1 - mf.t / 2); blur = 14 + mf.t * 6; }
            if (a > 0 && Mathf.Abs(blur - siluetBlur) > 1.5f) { SiluetUret(blur); siluetBlur = blur; }
            var c = B.kapiSiluet.color; c.a = Mathf.Clamp01(a); B.kapiSiluet.color = c;
            B.kapiSiluet.rectTransform.anchoredPosition = new Vector2(ox, 0);
        }
    }
}

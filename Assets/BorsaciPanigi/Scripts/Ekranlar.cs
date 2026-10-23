using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bir "ekran dokusu": görünmez bir kamera, kendi kanvasını küçük bir RenderTexture'a çizer.
    /// HTML'de document.createElement("canvas") + texImage2D ile yapılanın karşılığı.
    /// </summary>
    public class Tuval
    {
        public readonly int W, H;
        public readonly RenderTexture rt;
        public readonly Camera cam;
        public readonly RectTransform icerik, ust;
        public readonly CanvasGroup grup;
        public readonly UISekil sekil, ustSekil;

        public Tuval(string ad, int w, int h, int no, Color arka, float tarama)
        {
            W = w; H = h;
            rt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32)
            { name = "RT_" + ad, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = 1 };
            rt.Create();

            var go = new GameObject("Tuval_" + ad) { layer = 5 };
            go.transform.position = new Vector3(10000 + no * 300, 10000, 0);
            cam = go.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 1;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = arka;
            cam.cullingMask = 1 << 5; cam.nearClipPlane = 0.1f; cam.farClipPlane = 20;
            cam.depth = -10; cam.targetTexture = rt;
            cam.allowHDR = false; cam.allowMSAA = false; cam.useOcclusionCulling = false;

            var cgo = new GameObject("Kanvas", typeof(RectTransform)) { layer = 5 };
            cgo.transform.SetParent(go.transform, false);
            var canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5;

            icerik = UI.Kutu(cgo.transform, "Icerik"); UI.Gerdir(icerik);
            grup = icerik.gameObject.AddComponent<CanvasGroup>();
            sekil = UI.Sekil(icerik, h);
            ust = UI.Kutu(cgo.transform, "Ust"); UI.Gerdir(ust);
            ustSekil = UI.Sekil(ust, h);
            if (tarama > 0)
            {
                var tr = UI.Resim(cgo.transform, UI.TaramaDokusu(tarama), Color.white);
                UI.Gerdir(tr.rectTransform);
                tr.uvRect = new Rect(0, 0, 1, h / 3f);
            }
        }
    }

    /// <summary>Oyundaki tüm ekranlar (HTML'deki borsaCiz, pcCiz, terminalCiz, tvCiz, kapiCiz, posterCiz).</summary>
    public static class Ekranlar
    {
        public static readonly Dictionary<string, RenderTexture> dokular = new Dictionary<string, RenderTexture>();
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static Tuval borsa, terminal, tv, kapi, poster;
        static readonly Tuval[] pc = new Tuval[3];
        static Text bSaat, bFiyat, bOk, bDegisim, bUstEt, bSifirEt, bBolge, bHiz, bAlarm, bUps;
        static readonly GameObject[] pcHaber = new GameObject[3], pcNormal = new GameObject[3];
        static readonly Text[] pcManset = new Text[3], pcPaylasim = new Text[3];
        static GameObject tGrup; static Text tDurum;
        static GameObject tvGrup; static Text tvKayan;
        static RawImage kapiBuzlu, kapiSiluet;
        static Texture2D siluetDoku; static float siluetBlur = -1;
        static float zaman;

        public static readonly Dictionary<string, string> BOLGE_RENK = new Dictionary<string, string>
        { ["yesil"] = "#47ff7a", ["sari"] = "#ffd23a", ["kirmizi"] = "#ff4433" };
        public static readonly Dictionary<string, string> BOLGE_AD = new Dictionary<string, string>
        { ["yesil"] = "ÇOK YAVAŞ", ["sari"] = "KONTROLLÜ ÇÖKÜŞ", ["kirmizi"] = "MANİPÜLASYON!" };

        public static string F2(float v) => v.ToString("0.00", Inv);
        public static string F1(float v) => v.ToString("0.0", Inv);
        public static string ZamanYaz(float s)
        {
            int k = Mathf.Max(0, Mathf.CeilToInt(s));
            return (k / 60) + ":" + (k % 60).ToString("00", Inv);
        }

        static Color H(string h, float a = 1) => UI.Hex(h, a);

        public static void Kur(string[] pcAdlari)
        {
            // --- Borsa ekranı 512x256 ---
            borsa = new Tuval("borsa", 512, 256, 0, H("#010603"), 0.22f);
            var bi = borsa.icerik;
            UI.YaziNokta(bi, 10, 14, "İFLS · İFLAS HOLDİNG A.Ş.", 16, H("#8dffb0"), TextAnchor.MiddleLeft, true);
            bSaat = UI.YaziNokta(bi, 502, 14, "", 16, H("#8dffb0"), TextAnchor.MiddleRight, true);
            bFiyat = UI.YaziNokta(bi, 12, 66, "", 58, Color.white, TextAnchor.MiddleLeft, true);
            bOk = UI.YaziNokta(bi, 270, 66, "", 30, Color.white, TextAnchor.MiddleLeft, true);
            bDegisim = UI.YaziNokta(bi, 14, 104, "", 14, H("#6fdc8c"), TextAnchor.MiddleLeft);
            bUstEt = UI.YaziNokta(bi, 14, 126, "", 11, H("#3d8a55"), TextAnchor.MiddleLeft);
            bSifirEt = UI.YaziNokta(bi, 14, 237, "$0", 11, H("#3d8a55"), TextAnchor.MiddleLeft);
            UI.YaziNokta(bi, 425, 92, "ÇÖKÜŞ HIZI", 12, H("#8dffb0"), TextAnchor.MiddleCenter, true);
            bBolge = UI.YaziNokta(bi, 425, 222, "", 15, Color.white, TextAnchor.MiddleCenter, true);
            bHiz = UI.YaziNokta(bi, 425, 240, "", 12, H("#6fdc8c"), TextAnchor.MiddleCenter);
            bAlarm = UI.YaziNokta(borsa.ust, 256, 15, "", 17, Color.white, TextAnchor.MiddleCenter, true);
            bUps = UI.YaziNokta(borsa.ust, 502, 104, "UPS MODU", 13, H("#ffcf4a"), TextAnchor.MiddleRight, true);
            dokular["borsa"] = borsa.rt;

            // --- Bilgisayar monitörleri 128x128 ---
            for (int i = 0; i < 3; i++)
            {
                var t = pc[i] = new Tuval("pc" + i, 128, 128, 1 + i, H("#0b0d0c"), 0.18f);
                var hb = UI.Kutu(t.icerik, "Haber"); UI.Gerdir(hb); pcHaber[i] = hb.gameObject;
                UI.YaziNokta(hb, 6, 6, "SON DAKİKA", 11, Color.white, TextAnchor.UpperLeft, true);
                pcManset[i] = UI.YaziNokta(hb, 6, 30, "", 16, H("#cc0000"), TextAnchor.UpperLeft, true);
                pcManset[i].lineSpacing = 0.97f;
                pcPaylasim[i] = UI.YaziNokta(hb, 6, 104, "", 10, H("#333333"), TextAnchor.UpperLeft);
                var nr = UI.Kutu(t.icerik, "Normal"); UI.Gerdir(nr); pcNormal[i] = nr.gameObject;
                UI.YaziNokta(nr, 4, 3, "İFLAS-NET 98", 10, Color.black, TextAnchor.UpperLeft, true);
                UI.YaziNokta(nr, 6, 24, "Yeni gönderi:", 11, Color.white, TextAnchor.UpperLeft);
                UI.YaziNokta(nr, 6, 42, "CEO KAÇTI!!!", 12, H("#ffef7a"), TextAnchor.UpperLeft, true);
                UI.YaziNokta(nr, 6, 66, "[GÖNDER] için", 10, Color.white, TextAnchor.UpperLeft);
                UI.YaziNokta(nr, 6, 78, "klavyeye vur", 10, Color.white, TextAnchor.UpperLeft);
                dokular[pcAdlari[i]] = t.rt;
            }

            // --- Terminal 128x128 ---
            terminal = new Tuval("terminal", 128, 128, 4, H("#021006"), 0.22f);
            var tg = UI.Kutu(terminal.icerik, "Grup"); UI.Gerdir(tg); tGrup = tg.gameObject;
            UI.YaziNokta(tg, 64, 22, "HİSSE", 12, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(tg, 64, 38, "GERİ ALIM", 12, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            tDurum = UI.YaziNokta(tg, 64, 72, "", 18, H("#6dff8a"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(tg, 64, 104, "BOT: AKTİF", 10, H("#3d8a55"), TextAnchor.MiddleCenter);
            dokular["terminal"] = terminal.rt;

            // --- Televizyon 128x128 ---
            tv = new Tuval("tv", 128, 128, 5, H("#101112"), 0.15f);
            var vg = UI.Kutu(tv.icerik, "Haber"); UI.Gerdir(vg); tvGrup = vg.gameObject;
            UI.YaziNokta(vg, 4, 95, "SON DAKİKA", 11, Color.white, TextAnchor.MiddleLeft, true);
            tvKayan = UI.YaziNokta(vg, 128, 116, "YILIN ŞİRKETİ: İFLAS HOLDİNG", 10, H("#ffef7a"), TextAnchor.MiddleLeft, true);
            dokular["tv"] = tv.rt;

            // --- Kapı camı 128x256 (buzlu cam + ters yazı + müfettiş gölgesi) ---
            kapi = new Tuval("kapi", 128, 256, 6, H("#b8c3c6"), 0);
            kapiBuzlu = UI.Resim(kapi.icerik, BuzluDoku(), Color.white);
            UI.Gerdir(kapiBuzlu.rectTransform);
            var yazi1 = UI.YaziNokta(kapi.icerik, 64, 30, "İFLAS HOLDİNG", 13, new Color(40 / 255f, 50 / 255f, 60 / 255f, 0.55f), TextAnchor.MiddleCenter, true);
            var yazi2 = UI.YaziNokta(kapi.icerik, 64, 47, "ALIM-SATIM", 10, new Color(40 / 255f, 50 / 255f, 60 / 255f, 0.55f), TextAnchor.MiddleCenter);
            yazi1.rectTransform.localScale = new Vector3(-1, 1, 1); // dışarıdan okunuyor: ayna
            yazi2.rectTransform.localScale = new Vector3(-1, 1, 1);
            siluetDoku = new Texture2D(64, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            kapiSiluet = UI.Resim(kapi.icerik, siluetDoku, new Color(20 / 255f, 24 / 255f, 30 / 255f, 0));
            UI.SolUst(kapiSiluet.rectTransform, 0, 0, 128, 256);
            dokular["kapi"] = kapi.rt;

            // --- Motivasyon posteri 128x256 (bir kez çizilir) ---
            poster = new Tuval("poster", 128, 256, 7, H("#f1e6c8"), 0);
            var ps = poster.sekil;
            ps.Dortgen(0, 0, 128, 70, H("#1a3f8a"));
            UI.YaziNokta(poster.icerik, 64, 36, "BÜYÜME!", 22, Color.white, TextAnchor.MiddleCenter, true);
            var ok = new List<Vector2> { new Vector2(16, 200), new Vector2(50, 160), new Vector2(72, 176), new Vector2(112, 96) };
            ps.CokluCizgi(ok, 7, H("#1f8a3a"));
            ps.Cokgen(new[] { new Vector2(112, 86), new Vector2(98, 108), new Vector2(120, 110) }, H("#1f8a3a"));
            UI.YaziNokta(poster.icerik, 64, 222, "HEDEF 2000", 12, H("#333333"), TextAnchor.MiddleCenter, true);
            UI.YaziNokta(poster.icerik, 64, 238, "%300", 12, H("#333333"), TextAnchor.MiddleCenter, true);
            dokular["poster"] = poster.rt;
        }

        static Texture2D BuzluDoku()
        {
            var t = new Texture2D(64, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var taban = UI.Hex("#b8c3c6");
            var px = new Color[64 * 128];
            for (int i = 0; i < px.Length; i++)
            {
                float a = Random.value < 0.25f ? Random.value * 0.12f : 0;
                px[i] = Color.Lerp(taban, Color.white, a);
            }
            t.SetPixels(px); t.Apply();
            return t;
        }

        /// <summary>Müfettiş silueti: baş + şapka kenarı + omuzlar; kenar yumuşaklığı "blur" kadar.</summary>
        static void SiluetUret(float blur)
        {
            float b = Mathf.Max(1f, blur / 2f);
            var px = new Color[64 * 128];
            for (int py = 0; py < 128; py++)
                for (int x = 0; x < 64; x++)
                {
                    float X = (x + 0.5f) * 2, Y = (127 - py + 0.5f) * 2; // kanvas koordinatı (y aşağı)
                    float bas = (Mathf.Sqrt(Sq((X - 64) / 22f) + Sq((Y - 92) / 27f)) - 1) * 24;
                    float omuz = (Mathf.Sqrt(Sq((X - 64) / 50f) + Sq((Y - 258) / 134f)) - 1) * 50;
                    float sapka = Mathf.Max(Mathf.Abs(X - 64) - 12, Mathf.Abs(Y - 73) - 3);
                    float d = Mathf.Min(bas, Mathf.Min(omuz, sapka));
                    float a = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-b, b, d));
                    px[py * 64 + x] = new Color(1, 1, 1, a);
                }
            siluetDoku.SetPixels(px);
            siluetDoku.Apply();
        }
        static float Sq(float v) => v * v;

        public static void Guncelle(OyunDurumu o, Ayarlar A, float dt, float t)
        {
            zaman -= dt;
            if (zaman > 0) return;
            zaman = 0.1f;
            BorsaCiz(o, A, t);
            for (int i = 0; i < 3; i++) PcCiz(o, A, i);
            TerminalCiz(o);
            TvCiz(o, t);
            KapiCiz(o);
        }

        static void BorsaCiz(OyunDurumu o, Ayarlar A, float t)
        {
            float s = o.Hiz(A);
            string b = o.Bolge(A, s);
            var renk = H(BOLGE_RENK[b]);
            bool ups = !o.elektrik;
            borsa.grup.alpha = ups ? 0.5f + 0.1f * Mathf.Sin(t * 20) : 1;

            var g = borsa.sekil;
            g.Temizle();
            g.Dortgen(0, 0, 512, 28, H("#0c2a14"));
            bSaat.text = "MESAİ " + ZamanYaz(A.sure - o.gecen);
            bFiyat.text = "$" + F2(o.fiyat); bFiyat.color = renk;
            bOk.text = s > 0.05f ? "▼" : s < -0.05f ? "▲" : "■"; bOk.color = renk;
            float fark = o.fiyat - A.baslangicFiyat;
            string isaret = fark >= 0 ? "+" : "";
            bDegisim.text = $"{isaret}{F2(fark)}  ({isaret}{F1(fark)}%)";

            // grafik
            float gx = 12, gy = 118, gw = 318, gh = 126;
            for (int i = 0; i <= 4; i++) g.Cizgi(gx, gy + gh * i / 4, gx + gw, gy + gh * i / 4, 1, H("#0f3a1e"));
            float ustDeger = Mathf.Max(120, o.fiyat);
            foreach (var v in o.gecmis) ustDeger = Mathf.Max(ustDeger, v);
            var noktalar = new List<Vector2>(o.gecmis.Count + 1);
            int n = o.gecmis.Count + 1;
            for (int i = 0; i < n; i++)
            {
                float v = i < o.gecmis.Count ? o.gecmis[i] : o.fiyat;
                noktalar.Add(new Vector2(gx + gw - (n - 1 - i) * (gw / 130f), gy + gh - v / ustDeger * gh));
            }
            g.CokluCizgi(noktalar, 2, renk);
            bUstEt.text = "$" + Mathf.RoundToInt(ustDeger);

            // çöküş hızı ibresi
            float cx = 425, cy = 190, r = 70;
            float Aci(float v) => Mathf.PI + (Mathf.Clamp(v, -1, 3) + 1) / 4 * Mathf.PI;
            g.Yay(cx, cy, r, Aci(-1), Aci(A.sariAlt), 14, H("#2f8c45"));
            g.Yay(cx, cy, r, Aci(A.sariAlt), Aci(A.kirmiziAlt), 14, H("#c9a22a"));
            g.Yay(cx, cy, r, Aci(A.kirmiziAlt), Aci(3), 14, H("#c03224"));
            float ib = Aci(s);
            g.Cizgi(cx, cy, cx + Mathf.Cos(ib) * (r - 4), cy + Mathf.Sin(ib) * (r - 4), 3, H("#e9ffe9"));
            g.Elips(cx, cy, 5, 5, H("#e9ffe9"));
            bBolge.text = BOLGE_AD[b]; bBolge.color = renk;
            bHiz.text = $"{(s >= 0 ? "-" : "+")}${F2(Mathf.Abs(s))}/sn";

            // alarm şeridi ve UPS etiketi (saydamlıktan etkilenmez)
            var u = borsa.ustSekil;
            u.Temizle();
            bool yan = o.alarm && Mathf.FloorToInt(t * 4) % 2 == 0;
            if (yan) u.Dortgen(0, 0, 512, 30, H("#e01b10"));
            bAlarm.enabled = yan;
            bAlarm.text = $"⚠ MANİPÜLASYON ALARMI · POLİS: {Mathf.CeilToInt(o.alarmSayac)} ⚠";
            bUps.enabled = ups;
        }

        static void PcCiz(OyunDurumu o, Ayarlar A, int i)
        {
            var p = o.pc[i];
            var g = pc[i].sekil;
            g.Temizle();
            bool haber = o.elektrik && p.bekle > 0, normal = o.elektrik && p.bekle <= 0;
            pcHaber[i].SetActive(haber);
            pcNormal[i].SetActive(normal);
            if (!o.elektrik)
            {
                g.Dortgen(0, 0, 128, 128, H("#0b0d0c"));
                g.Dortgen(14, 10, 40, 60, new Color(1, 1, 1, 0.05f));
            }
            else if (haber)
            {
                g.Dortgen(0, 0, 128, 128, Color.white);
                g.Dortgen(0, 0, 128, 22, H("#cc0000"));
                pcManset[i].text = string.Join("\n", (p.manset ?? "CEO KAÇTI!!!").Split(' '));
                pcPaylasim[i].text = $"paylaşım: {F1(12.4f + (30 - p.bekle) * 3.1f)}B";
            }
            else
            {
                g.Dortgen(0, 0, 128, 128, H("#0b2a8a"));
                g.Dortgen(0, 0, 128, 16, H("#c0c0c0"));
                g.Dortgen(6, 96, 116, 14, H("#333333"));
                g.Dortgen(8, 98, 112f * p.yumruk / A.yumrukGereken, 10, H("#4cff7a"));
            }
        }

        static void TerminalCiz(OyunDurumu o)
        {
            var g = terminal.sekil;
            g.Temizle();
            g.Dortgen(0, 0, 128, 128, o.elektrik ? H("#021006") : H("#080a09"));
            tGrup.SetActive(o.elektrik);
            bool hazir = o.terminalBekle <= 0;
            tDurum.text = hazir ? "[HAZIR]" : Mathf.CeilToInt(o.terminalBekle) + " sn";
            tDurum.color = hazir ? H("#6dff8a") : H("#ffcf4a");
        }

        static void TvCiz(OyunDurumu o, float t)
        {
            var g = tv.sekil;
            g.Temizle();
            bool acik = o.tvAcik > 0 && o.elektrik;
            tvGrup.SetActive(acik);
            if (acik)
            {
                g.Dortgen(0, 0, 128, 128, H("#14306e"));
                var altin = H("#d4af37");
                g.Dortgen(50, 34, 28, 22, altin); g.Dortgen(60, 56, 8, 12, altin); g.Dortgen(52, 68, 24, 6, altin);
                g.Dortgen(0, 86, 128, 18, H("#cc0000"));
                g.Dortgen(0, 104, 128, 24, Color.black);
                UI.Konumla(tvKayan, 128 - (t * 40 % 300), 116);
            }
            else g.DortgenGecis(0, 0, 128, 128, H("#1c1e20"), H("#08090a"));
        }

        static void KapiCiz(OyunDurumu o)
        {
            var mf = o.mufettis;
            kapiBuzlu.uvRect = new Rect(Random.value, Random.value, 1, 1); // buzlu cam kıpırtısı
            float a = 0, blur = 18, ox = 0;
            if (mf.faz == "adim") { a = mf.t / 3 * 0.5f; blur = 26 - mf.t * 4; ox = 30 - mf.t * 10; }
            else if (mf.faz == "bakiyor") { a = 0.82f; blur = 8; }
            else if (mf.faz == "gidiyor") { a = 0.6f * (1 - mf.t / 2); blur = 14 + mf.t * 6; }
            if (a > 0 && Mathf.Abs(blur - siluetBlur) > 1.5f) { SiluetUret(blur); siluetBlur = blur; }
            var c = kapiSiluet.color; c.a = Mathf.Clamp01(a); kapiSiluet.color = c;
            kapiSiluet.rectTransform.anchoredPosition = new Vector2(ox, 0);
        }
    }
}

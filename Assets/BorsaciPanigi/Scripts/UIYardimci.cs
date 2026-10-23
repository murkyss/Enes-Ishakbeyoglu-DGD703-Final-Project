using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>uGUI nesnelerini koddan kurmak için kısa yardımcılar. Koordinatlar sol-üst köşeden piksel.</summary>
    public static class UI
    {
        static Font font;
        public static Font Font
        {
            get
            {
                if (font == null)
                    font = Font.CreateDynamicFontFromOSFont(new[] { "Menlo", "Monaco", "Courier New", "Apple Symbols", "Arial Unicode MS" }, 16);
                return font;
            }
        }

        public static Color Hex(string h, float a = 1)
        {
            ColorUtility.TryParseHtmlString(h, out var c);
            c.a = a;
            return c;
        }

        public static RectTransform Kutu(Transform ebeveyn, string ad)
        {
            var go = new GameObject(ad, typeof(RectTransform));
            go.layer = ebeveyn.gameObject.layer;
            go.transform.SetParent(ebeveyn, false);
            return (RectTransform)go.transform;
        }

        public static void Gerdir(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.pivot = Vector2.zero;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }

        /// <summary>Sol-üst köşeye göre (x, y, w, h).</summary>
        public static void SolUst(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
        }

        public static Text Yazi(Transform ebeveyn, string metin, int boyut, Color renk, TextAnchor hiza, bool kalin = false)
        {
            var r = Kutu(ebeveyn, "Yazi");
            var t = r.gameObject.AddComponent<Text>();
            t.font = Font; t.fontSize = boyut; t.color = renk; t.alignment = hiza;
            t.fontStyle = kalin ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true; t.raycastTarget = false;
            t.text = metin;
            return t;
        }

        /// <summary>HTML canvas'taki fillText(x, y) gibi: metni (x, y) noktasına hizasına göre oturtur.</summary>
        public static Text YaziNokta(Transform ebeveyn, float x, float y, string metin, int boyut, Color renk, TextAnchor hiza, bool kalin = false)
        {
            var t = Yazi(ebeveyn, metin, boyut, renk, hiza, kalin);
            Konumla(t, x, y);
            return t;
        }

        public static void Konumla(Text t, float x, float y)
        {
            var r = t.rectTransform;
            float px = 0, py = 0.5f;
            switch (t.alignment)
            {
                case TextAnchor.UpperLeft: px = 0; py = 1; break;
                case TextAnchor.UpperCenter: px = 0.5f; py = 1; break;
                case TextAnchor.UpperRight: px = 1; py = 1; break;
                case TextAnchor.MiddleLeft: px = 0; py = 0.5f; break;
                case TextAnchor.MiddleCenter: px = 0.5f; py = 0.5f; break;
                case TextAnchor.MiddleRight: px = 1; py = 0.5f; break;
                case TextAnchor.LowerLeft: px = 0; py = 0; break;
                case TextAnchor.LowerCenter: px = 0.5f; py = 0; break;
                case TextAnchor.LowerRight: px = 1; py = 0; break;
            }
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.pivot = new Vector2(px, py);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(2, t.fontSize * 1.3f);
        }

        public static RawImage Resim(Transform ebeveyn, Texture tex, Color renk)
        {
            var r = Kutu(ebeveyn, "Resim");
            var ri = r.gameObject.AddComponent<RawImage>();
            ri.texture = tex; ri.color = renk; ri.raycastTarget = false;
            return ri;
        }

        public static Image Panel(Transform ebeveyn, Color renk, string ad = "Panel")
        {
            var r = Kutu(ebeveyn, ad);
            var im = r.gameObject.AddComponent<Image>();
            im.color = renk; im.raycastTarget = false;
            return im;
        }

        public static UISekil Sekil(Transform ebeveyn, float yukseklik)
        {
            var r = Kutu(ebeveyn, "Sekil");
            Gerdir(r);
            var s = r.gameObject.AddComponent<UISekil>();
            s.H = yukseklik; s.raycastTarget = false;
            return s;
        }

        /// <summary>3 pikselde bir koyu çizgi (CRT tarama çizgisi) dokusu.</summary>
        public static Texture2D TaramaDokusu(float alfa)
        {
            var t = new Texture2D(1, 3, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            t.SetPixels(new[] { new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), new Color(0, 0, 0, alfa) });
            t.Apply();
            return t;
        }

        /// <summary>Kenarları koyulaşan çerçeve (CSS inset box-shadow karşılığı).</summary>
        public static Texture2D KoseKarartma(Color renk, float ic, float azamiAlfa)
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / n * 2 - 1), v = Mathf.Abs((y + 0.5f) / n * 2 - 1);
                    float d = Mathf.Max(u, v) * 0.6f + Mathf.Sqrt(u * u + v * v) / 1.414f * 0.4f;
                    float a = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(ic, 1f, d)) * azamiAlfa;
                    px[y * n + x] = new Color(renk.r, renk.g, renk.b, a);
                }
            t.SetPixels(px); t.Apply();
            return t;
        }

        public static Texture2D DaireDokusu(int n, Color ic, Color kenar, bool icBos)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color[n * n];
            float r = n / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    Color c = new Color(0, 0, 0, 0);
                    if (d < r - 1.5f) c = icBos ? new Color(0, 0, 0, 0) : ic;
                    else if (d < r) c = kenar;
                    px[y * n + x] = c;
                }
            t.SetPixels(px); t.Apply();
            return t;
        }

        public static Texture2D CerceveDokusu(int n, int kalinlik, Color renk)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    bool kenar = x < kalinlik || y < kalinlik || x >= n - kalinlik || y >= n - kalinlik;
                    px[y * n + x] = kenar ? renk : new Color(0, 0, 0, 0);
                }
            t.SetPixels(px); t.Apply();
            return t;
        }
    }

    /// <summary>
    /// Canvas'a dörtgen, çizgi, yay ve elips çizen basit grafik (HTML canvas 2D çizimlerinin karşılığı).
    /// Koordinatlar sol-üst köşeden piksel.
    /// </summary>
    public class UISekil : MaskableGraphic
    {
        public float H;
        readonly List<UIVertex> vs = new List<UIVertex>();
        readonly List<int> ts = new List<int>();

        public void Temizle() { vs.Clear(); ts.Clear(); SetVerticesDirty(); }

        int N(float x, float y, Color c)
        {
            var v = UIVertex.simpleVert;
            v.position = new Vector3(x, H - y, 0);
            v.color = c;
            vs.Add(v);
            return vs.Count - 1;
        }

        void Dortlu(int a, int b, int c, int d) { ts.Add(a); ts.Add(b); ts.Add(c); ts.Add(a); ts.Add(c); ts.Add(d); }

        public void Dortgen(float x, float y, float w, float h, Color c)
        {
            Dortlu(N(x, y, c), N(x + w, y, c), N(x + w, y + h, c), N(x, y + h, c));
            SetVerticesDirty();
        }

        /// <summary>Sol-üst ve sağ-alt renkleri farklı dörtgen (çapraz gradyan).</summary>
        public void DortgenGecis(float x, float y, float w, float h, Color solUst, Color sagAlt)
        {
            var orta = Color.Lerp(solUst, sagAlt, 0.5f);
            Dortlu(N(x, y, solUst), N(x + w, y, orta), N(x + w, y + h, sagAlt), N(x, y + h, orta));
            SetVerticesDirty();
        }

        public void Cizgi(float x1, float y1, float x2, float y2, float k, Color c)
        {
            var d = new Vector2(x2 - x1, y2 - y1);
            if (d.sqrMagnitude < 1e-6f) return;
            var n = new Vector2(-d.y, d.x).normalized * (k / 2);
            Dortlu(N(x1 + n.x, y1 + n.y, c), N(x2 + n.x, y2 + n.y, c), N(x2 - n.x, y2 - n.y, c), N(x1 - n.x, y1 - n.y, c));
            SetVerticesDirty();
        }

        public void CokluCizgi(List<Vector2> p, float k, Color c)
        {
            for (int i = 1; i < p.Count; i++)
            {
                Cizgi(p[i - 1].x, p[i - 1].y, p[i].x, p[i].y, k, c);
                Dortgen(p[i].x - k / 2, p[i].y - k / 2, k, k, c); // eklem
            }
        }

        /// <summary>Canvas arc gibi: açılar radyan, saat yönünde (y aşağı).</summary>
        public void Yay(float cx, float cy, float r, float a1, float a2, float k, Color c, int parca = 24)
        {
            float ri = r - k / 2, ro = r + k / 2;
            for (int i = 0; i < parca; i++)
            {
                float u = Mathf.Lerp(a1, a2, (float)i / parca), w = Mathf.Lerp(a1, a2, (float)(i + 1) / parca);
                Dortlu(N(cx + Mathf.Cos(u) * ro, cy + Mathf.Sin(u) * ro, c), N(cx + Mathf.Cos(w) * ro, cy + Mathf.Sin(w) * ro, c),
                       N(cx + Mathf.Cos(w) * ri, cy + Mathf.Sin(w) * ri, c), N(cx + Mathf.Cos(u) * ri, cy + Mathf.Sin(u) * ri, c));
            }
            SetVerticesDirty();
        }

        public void Elips(float cx, float cy, float rx, float ry, Color c, int parca = 24)
        {
            int m = N(cx, cy, c);
            for (int i = 0; i < parca; i++)
            {
                float u = Mathf.PI * 2 * i / parca, w = Mathf.PI * 2 * (i + 1) / parca;
                ts.Add(m); ts.Add(N(cx + Mathf.Cos(u) * rx, cy + Mathf.Sin(u) * ry, c)); ts.Add(N(cx + Mathf.Cos(w) * rx, cy + Mathf.Sin(w) * ry, c));
            }
            SetVerticesDirty();
        }

        /// <summary>Dışbükey çokgen (üçgen yelpazesi).</summary>
        public void Cokgen(IList<Vector2> p, Color c)
        {
            int ilk = N(p[0].x, p[0].y, c);
            for (int i = 1; i < p.Count - 1; i++) { ts.Add(ilk); ts.Add(N(p[i].x, p[i].y, c)); ts.Add(N(p[i + 1].x, p[i + 1].y, c)); }
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            for (int i = 0; i < vs.Count; i++) vh.AddVert(vs[i]);
            for (int i = 0; i + 2 < ts.Count; i += 3) vh.AddTriangle(ts[i], ts[i + 1], ts[i + 2]);
        }
    }
}

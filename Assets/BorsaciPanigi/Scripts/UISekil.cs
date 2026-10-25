using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Canvas'a dörtgen, çizgi, yay ve elips çizen basit grafik (HTML canvas 2D çizimlerinin karşılığı).
    /// Koordinatlar sol-üst köşeden piksel.
    /// </summary>
    // Not: bu uGUI sürümünde Graphic CanvasRenderer'ı zorunlu tutmuyor; editörde kendiliğinden eklenmediği için şekil çizilmiyordu.
    [RequireComponent(typeof(CanvasRenderer))]
    public class UISekil : MaskableGraphic
    {
        public float H;
        readonly List<UIVertex> vs = new List<UIVertex>();
        readonly List<int> ts = new List<int>();

        // Sahneye CanvasRenderer'sız kaydedilmiş eski şekiller için: bileşen eksikse burada eklenir
        // (editörde Graphic'in kendi eklemesi çalışmıyor, şekil görünmez kalıyordu).
        protected override void Awake()
        {
            if (!TryGetComponent<CanvasRenderer>(out _)) gameObject.AddComponent<CanvasRenderer>();
            base.Awake();
        }

        public void Temizle() { vs.Clear(); ts.Clear(); SetVerticesDirty(); }
        public int KoseSayisi => vs.Count;
        [System.NonSerialized] public int sonUretim = -1;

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
            sonUretim = vs.Count;
            // koordinatlar kutunun sol altından: pivot ortada olsa da çizim kutunun içine düşer
            var r = rectTransform.rect;
            var kay = new Vector3(r.xMin, r.yMin, 0);
            for (int i = 0; i < vs.Count; i++) { var v = vs[i]; v.position += kay; vh.AddVert(v); }
            for (int i = 0; i + 2 < ts.Count; i += 3) vh.AddTriangle(ts[i], ts[i + 1], ts[i + 2]);
        }
    }
}

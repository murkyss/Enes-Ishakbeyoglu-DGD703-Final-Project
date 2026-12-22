using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BorsaciPanigi
{
    /// <summary>
    /// Köşe renkli kutulardan tek bir mesh biriktirir (HTML'deki kutuGeo / yuzEkle karşılığı).
    /// Işıma (emissive) değeri ikinci UV kanalında taşınır.
    /// </summary>
    public class Geo
    {
        readonly List<Vector3> pos = new List<Vector3>();
        readonly List<Vector3> nor = new List<Vector3>();
        readonly List<Color> col = new List<Color>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<Vector2> emi = new List<Vector2>();
        readonly List<int> idx = new List<int>();

        static readonly Vector2[] UV4 = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
        static readonly System.Random rnd = new System.Random(7);

        public void Yuz(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Color renk, float e)
        {
            int k = pos.Count;
            pos.Add(a); pos.Add(b); pos.Add(c); pos.Add(d);
            for (int i = 0; i < 4; i++)
            {
                nor.Add(n); col.Add(renk); uv.Add(UV4[i]); emi.Add(new Vector2(e, 0));
            }
            idx.Add(k); idx.Add(k + 1); idx.Add(k + 2);
            idx.Add(k); idx.Add(k + 2); idx.Add(k + 3);
        }

        /// <summary>Merkezi m, boyutu s olan kutu. ton: yüzey başına küçük renk sapması (retro his).</summary>
        public void Kutu(Vector3 m, Vector3 s, Color renk, float e = 0, float ton = 0.05f)
        {
            float x = s.x / 2, y = s.y / 2, z = s.z / 2;
            Vector3 P(float a, float b, float c) => new Vector3(m.x + a, m.y + b, m.z + c);
            Color T() { float t = 1 + ((float)rnd.NextDouble() - 0.5f) * ton * 2; return new Color(renk.r * t, renk.g * t, renk.b * t, 1); }

            Yuz(P(x, -y, -z), P(x, -y, z), P(x, y, z), P(x, y, -z), Vector3.right, T(), e);
            Yuz(P(-x, -y, z), P(-x, -y, -z), P(-x, y, -z), P(-x, y, z), Vector3.left, T(), e);
            Yuz(P(-x, y, -z), P(x, y, -z), P(x, y, z), P(-x, y, z), Vector3.up, T(), e);
            Yuz(P(-x, -y, z), P(x, -y, z), P(x, -y, -z), P(-x, -y, -z), Vector3.down, T(), e);
            Yuz(P(x, -y, z), P(-x, -y, z), P(-x, y, z), P(x, y, z), Vector3.forward, T(), e);
            Yuz(P(-x, -y, -z), P(x, -y, -z), P(x, y, -z), P(-x, y, -z), Vector3.back, T(), e);
        }

        public Mesh MeshYap(string ad)
        {
            var me = new Mesh { name = ad };
            if (pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
            me.SetVertices(pos);
            me.SetNormals(nor);
            me.SetColors(col);
            me.SetUVs(0, uv);
            me.SetUVs(1, emi);
            me.SetTriangles(idx, 0);
            me.RecalculateBounds();
            return me;
        }

        static Mesh kup, dortgen;

        /// <summary>Birim küp (beyaz, renk MaterialPropertyBlock ile verilir).</summary>
        public static Mesh Kup()
        {
            if (kup != null) return kup;
            var g = new Geo();
            g.Kutu(Vector3.zero, Vector3.one, Color.white, 0, 0);
            return kup = g.MeshYap("Kup");
        }

        /// <summary>XY düzleminde birim dörtgen; ön yüzü -Z'ye bakar (Unity Quad gibi), UV sol alt (0,0).</summary>
        public static Mesh Dortgen()
        {
            if (dortgen != null) return dortgen;
            var g = new Geo();
            g.Yuz(new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0),
                Vector3.back, Color.white, 0);
            return dortgen = g.MeshYap("Dortgen");
        }
    }
}

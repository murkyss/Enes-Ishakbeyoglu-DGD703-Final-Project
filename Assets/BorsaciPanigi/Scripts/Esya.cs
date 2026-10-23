using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    public class Parca
    {
        public Vector3 o, s;
        public Color c;
        public Parca(float ox, float oy, float oz, float sx, float sy, float sz, float r, float g, float b)
        {
            o = new Vector3(ox, oy, oz); s = new Vector3(sx, sy, sz); c = new Color(r, g, b, 1);
        }
    }

    public class EsyaTip
    {
        public string ad;
        public Vector3 yari;      // yarı boyut (çarpışma kutusu)
        public bool kacak;        // müfettiş görürse şüphe
        public float kutle;
        public Parca[] parcalar;
    }

    /// <summary>Taşınabilir eşyaların tanımları (HTML'deki ESYA_TIP ile aynı ölçüler ve renkler).</summary>
    public static class EsyaTipleri
    {
        public static readonly Dictionary<string, EsyaTip> T = new Dictionary<string, EsyaTip>
        {
            ["kutu"] = new EsyaTip
            {
                ad = "Gizli İhale Dosyası", yari = new Vector3(0.22f, 0.15f, 0.17f), kacak = true, kutle = 2f,
                parcalar = new[]
                {
                    new Parca(0, 0, 0, 0.44f, 0.3f, 0.34f, 0.62f, 0.46f, 0.28f),
                    new Parca(0, 0.151f, 0, 0.46f, 0.012f, 0.07f, 0.78f, 0.12f, 0.1f),
                    new Parca(0, 0.02f, 0.171f, 0.22f, 0.11f, 0.01f, 0.92f, 0.92f, 0.86f),
                    new Parca(0, 0.02f, 0.172f, 0.16f, 0.025f, 0.01f, 0.75f, 0.1f, 0.08f),
                },
            },
            ["damacana"] = new EsyaTip
            {
                ad = "Damacana", yari = new Vector3(0.15f, 0.26f, 0.15f), kacak = true, kutle = 6f,
                parcalar = new[]
                {
                    new Parca(0, -0.04f, 0, 0.3f, 0.42f, 0.3f, 0.55f, 0.76f, 0.96f),
                    new Parca(0, -0.04f, 0, 0.315f, 0.05f, 0.315f, 0.45f, 0.66f, 0.92f),
                    new Parca(0, 0.2f, 0, 0.12f, 0.08f, 0.12f, 0.62f, 0.8f, 0.97f),
                    new Parca(0, 0.25f, 0, 0.13f, 0.03f, 0.13f, 0.12f, 0.32f, 0.85f),
                },
            },
            ["anahtar"] = new EsyaTip
            {
                ad = "İngiliz Anahtarı", yari = new Vector3(0.2f, 0.03f, 0.06f), kacak = false, kutle = 1f,
                parcalar = new[]
                {
                    new Parca(0.02f, 0, 0, 0.3f, 0.03f, 0.05f, 0.6f, 0.62f, 0.66f),
                    new Parca(0.18f, 0, 0, 0.07f, 0.035f, 0.12f, 0.55f, 0.57f, 0.6f),
                    new Parca(0.215f, 0, 0.04f, 0.05f, 0.035f, 0.03f, 0.55f, 0.57f, 0.6f),
                    new Parca(-0.1f, 0, 0, 0.14f, 0.045f, 0.065f, 0.75f, 0.14f, 0.1f),
                },
            },
            ["kupa"] = new EsyaTip
            {
                ad = "Kahve Kupası", yari = new Vector3(0.045f, 0.055f, 0.045f), kacak = false, kutle = 0.3f,
                parcalar = new[]
                {
                    new Parca(0, 0, 0, 0.09f, 0.11f, 0.09f, 0.92f, 0.9f, 0.86f),
                    new Parca(0.055f, 0, 0, 0.025f, 0.06f, 0.02f, 0.92f, 0.9f, 0.86f),
                    new Parca(0, 0.056f, 0, 0.07f, 0.003f, 0.07f, 0.25f, 0.14f, 0.07f),
                },
            },
        };

        static readonly Dictionary<string, Mesh> onbellek = new Dictionary<string, Mesh>();

        /// <summary>Parçaları tek mesh'te birleştirir. Kupada ilk iki parça verilen renge boyanır.</summary>
        public static Mesh MeshAl(string tip, Color? renk)
        {
            string anahtar = tip + (renk.HasValue ? renk.Value.ToString() : "");
            if (onbellek.TryGetValue(anahtar, out var m)) return m;
            var g = new Geo();
            var t = T[tip];
            for (int i = 0; i < t.parcalar.Length; i++)
            {
                var p = t.parcalar[i];
                var c = tip == "kupa" && i < 2 && renk.HasValue ? renk.Value : p.c;
                g.Kutu(new Vector3(p.o.x, p.o.y, -p.o.z), p.s, c, 0, 0.03f);
            }
            return onbellek[anahtar] = g.MeshYap("Esya_" + tip);
        }
    }

    /// <summary>Sahnedeki taşınabilir eşya. Fizik Unity'nin; tetikleyiciler HTML'deki kurallarla aynı.</summary>
    public class Esya : MonoBehaviour
    {
        public string tip;
        public EsyaTip t;
        public Rigidbody rb;
        public BoxCollider kutu;
        public bool sil;

        bool Aktif => !sil && Oyun.O != null && Oyun.O.oyun.durum == "oyun" && Oyun.O.oyun.elde != this;

        void OnTriggerStay(Collider o)
        {
            if (!Aktif) return;
            // Kutu öğütücünün ağzına düşerse öğütülür (kapalı/sıkışıksa üstünde bekler)
            if (tip == "kutu" && o.GetComponent<OgutucuAgzi>() != null && rb.linearVelocity.y <= 0.5f)
                Oyun.O.OgutucuyeAt(this);
        }

        void OnTriggerEnter(Collider o)
        {
            if (!Aktif || tip != "damacana" || rb.linearVelocity.magnitude <= 1.2f) return;
            var s = o.GetComponent<SabitHedef>();
            if (s != null && s.rafNo >= 0) Oyun.O.DamacanaPatlat(this, s.rafNo);
        }

        void OnCollisionEnter(Collision c)
        {
            if (!Aktif) return;
            float h = c.relativeVelocity.magnitude;
            if (h > 3.5f) Ses.Tok(h);
            if (tip == "kupa" && h > 1.5f) Ses.Klink();
            if (tip == "damacana" && h > 1.2f)
            {
                var raf = c.collider.GetComponent<RafIsaret>();
                if (raf != null) Oyun.O.DamacanaPatlat(this, raf.no);
            }
        }
    }

    /// <summary>Öğütücünün ağız tetikleyicisi.</summary>
    public class OgutucuAgzi : MonoBehaviour { }

    /// <summary>Sunucu kabininin katı çarpışma kutusu.</summary>
    public class RafIsaret : MonoBehaviour { public int no; }

    /// <summary>Bakılınca ipucu veren, E/tık ile kullanılan sabit nesne (bilgisayar, telefon, şartel...).</summary>
    public class SabitHedef : MonoBehaviour
    {
        public Sabit sabit;
        public int rafNo = -1;
    }
}

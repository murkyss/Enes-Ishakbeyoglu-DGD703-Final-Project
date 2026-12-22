using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    public class Part
    {
        public Vector3 o, s;
        public Color c;
        public Part(float ox, float oy, float oz, float sx, float sy, float sz, float r, float g, float b)
        {
            o = new Vector3(ox, oy, oz); s = new Vector3(sx, sy, sz); c = new Color(r, g, b, 1);
        }
    }

    public class ItemType
    {
        public string ad;
        public Vector3 yari;      // yarı boyut (çarpışma kutusu)
        public bool kacak;        // müfettiş görürse şüphe
        public float kutle;
        public Part[] parcalar;
    }

    /// <summary>Taşınabilir eşyaların tanımları (HTML'deki ESYA_TIP ile aynı ölçüler ve renkler).</summary>
    public static class ItemTypes
    {
        public static readonly Dictionary<string, ItemType> T = new Dictionary<string, ItemType>
        {
            ["kutu"] = new ItemType
            {
                ad = "Gizli İhale Dosyası", yari = new Vector3(0.22f, 0.15f, 0.17f), kacak = true, kutle = 2f,
                parcalar = new[]
                {
                    new Part(0, 0, 0, 0.44f, 0.3f, 0.34f, 0.62f, 0.46f, 0.28f),
                    new Part(0, 0.151f, 0, 0.46f, 0.012f, 0.07f, 0.78f, 0.12f, 0.1f),
                    new Part(0, 0.02f, 0.171f, 0.22f, 0.11f, 0.01f, 0.92f, 0.92f, 0.86f),
                    new Part(0, 0.02f, 0.172f, 0.16f, 0.025f, 0.01f, 0.75f, 0.1f, 0.08f),
                },
            },
            ["damacana"] = new ItemType
            {
                ad = "Damacana", yari = new Vector3(0.15f, 0.26f, 0.15f), kacak = true, kutle = 6f,
                parcalar = new[]
                {
                    new Part(0, -0.04f, 0, 0.3f, 0.42f, 0.3f, 0.55f, 0.76f, 0.96f),
                    new Part(0, -0.04f, 0, 0.315f, 0.05f, 0.315f, 0.45f, 0.66f, 0.92f),
                    new Part(0, 0.2f, 0, 0.12f, 0.08f, 0.12f, 0.62f, 0.8f, 0.97f),
                    new Part(0, 0.25f, 0, 0.13f, 0.03f, 0.13f, 0.12f, 0.32f, 0.85f),
                },
            },
            ["anahtar"] = new ItemType
            {
                ad = "İngiliz Anahtarı", yari = new Vector3(0.2f, 0.03f, 0.06f), kacak = false, kutle = 1f,
                parcalar = new[]
                {
                    new Part(0.02f, 0, 0, 0.3f, 0.03f, 0.05f, 0.6f, 0.62f, 0.66f),
                    new Part(0.18f, 0, 0, 0.07f, 0.035f, 0.12f, 0.55f, 0.57f, 0.6f),
                    new Part(0.215f, 0, 0.04f, 0.05f, 0.035f, 0.03f, 0.55f, 0.57f, 0.6f),
                    new Part(-0.1f, 0, 0, 0.14f, 0.045f, 0.065f, 0.75f, 0.14f, 0.1f),
                },
            },
            ["kupa"] = new ItemType
            {
                ad = "Kahve Kupası", yari = new Vector3(0.045f, 0.055f, 0.045f), kacak = false, kutle = 0.3f,
                parcalar = new[]
                {
                    new Part(0, 0, 0, 0.09f, 0.11f, 0.09f, 0.92f, 0.9f, 0.86f),
                    new Part(0.055f, 0, 0, 0.025f, 0.06f, 0.02f, 0.92f, 0.9f, 0.86f),
                    new Part(0, 0.056f, 0, 0.07f, 0.003f, 0.07f, 0.25f, 0.14f, 0.07f),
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

    /// <summary>
    /// Taşınabilir eşya (Prefablar klasöründe). Fizik Unity'nin; tetikleyiciler HTML'deki kurallarla aynı.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public class Item : MonoBehaviour
    {
        [Tooltip("kutu, damacana, anahtar veya kupa")]
        public string tip = "kutu";
        [System.NonSerialized] public ItemType t;
        [System.NonSerialized] public Rigidbody rb;
        [System.NonSerialized] public BoxCollider kutu;
        [System.NonSerialized] public bool sil;

        // ---- Online (Network/Game.NetworkItems.cs) ----
        /// <summary>Kurucunun verdiği eşya numarası (istemcide aynı numarayla görüntüsü durur).</summary>
        [System.NonSerialized] public int agId;
        /// <summary>Hangi kaynaktan doğdu: -1 dosya kutusu, -2 damacana, 0.. sahnedeki eşya şablonu.</summary>
        [System.NonSerialized] public int agKaynak;
        /// <summary>Elinde tutan uzak oyuncu (kurucunun kendi eli oyun.elde'dir). Kimse tutmuyorsa NetEvents.HERKES.</summary>
        [System.NonSerialized] public ulong agTutan = NetEvents.HERKES;
        /// <summary>Son bırakan ya da fırlatan oyuncu: kendiliğinden öğütücüye düşerse ya da sunucuya çarparsa sabotaj ona yazılır.</summary>
        [System.NonSerialized] public ulong agAtan = NetEvents.HERKES;
        /// <summary>İstemci: kurucudan gelen son konum (görüntü buraya kayar).</summary>
        [System.NonSerialized] public Vector3 agHedefP;
        [System.NonSerialized] public Quaternion agHedefR = Quaternion.identity;

        void Awake()
        {
            t = ItemTypes.T[tip];
            rb = GetComponent<Rigidbody>();
            kutu = GetComponent<BoxCollider>();
        }

        bool Aktif => !sil && Game.O != null && Game.O.oyun.durum == "oyun" && Game.O.oyun.elde != this && agTutan == NetEvents.HERKES;

        void OnTriggerStay(Collider o)
        {
            if (!Aktif) return;
            // Kutu öğütücünün ağzına düşerse öğütülür (kapalı/sıkışıksa üstünde bekler)
            if (tip == "kutu" && o.GetComponent<ShredderMouth>() != null && rb.linearVelocity.y <= 0.5f)
                Game.O.OgutucuyeAt(this);
        }

        void OnTriggerEnter(Collider o)
        {
            if (!Aktif || tip != "damacana" || rb.linearVelocity.magnitude <= 1.2f) return;
            var s = o.GetComponent<InteractableTarget>();
            if (s != null && s.tur == InteractableType.Sunucu) Game.O.DamacanaPatlat(this, s.no);
        }

        void OnCollisionEnter(Collision c)
        {
            if (!Aktif) return;
            float h = c.relativeVelocity.magnitude;
            if (h > 3.5f) GameAudio.Tok(h);
            if (tip == "kupa" && h > 1.5f) GameAudio.Klink();
            if (tip == "damacana" && h > 1.2f)
            {
                var raf = c.collider.GetComponentInParent<ShelfMarker>();
                if (raf != null) Game.O.DamacanaPatlat(this, raf.no);
            }
        }
    }
}

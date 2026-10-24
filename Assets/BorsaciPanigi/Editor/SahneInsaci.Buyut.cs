using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// "Cuma 17:57" planını büyütür. Plan 13×9 m olarak kurulur, sonra bu adım:
    ///   - Bina (zemin, tavan, duvar, cam bölme) plan çarpanıyla uzar; duvar kalınlığı, kapı yüksekliği aynı kalır.
    ///   - Mobilyalar ve eşyalar kendi boyunda kalır, yeni yerine kayar:
    ///     duvara 60 cm'den yakın olan duvarla birlikte kayar (duvara yaslı kalır), ortadakiler orantılı açılır,
    ///     bir şeyin üstünde duran (masadaki kupa, sebildeki damacana) altındakiyle birlikte kayar.
    ///   - Işıkların menzili büyür.
    /// Oyun kodu konumları sahneden okuduğu için başka hiçbir şeyin değişmesi gerekmez.
    /// </summary>
    public static partial class SahneInsaci
    {
        /// <summary>Cuma 17:57 planının büyütme çarpanı (1 = ekibin blockout ölçüsü, 13×9 m).</summary>
        public const float PlanOlcek = 1.4f;

        /// <summary>Plandaki duvar çizgileri: eksen 0 = x sabit (z boyunca), 1 = z sabit (x boyunca); a..b diğer eksendeki aralık.</summary>
        static readonly (int eksen, float d, float a, float b)[] duvarCizgileri =
        {
            (0, 0f, 0f, 9f), (0, 3.5f, 0f, 9f), (0, 9.5f, 0f, 9f), (0, 13f, 0f, 9f),
            (1, 0f, 0f, 13f), (1, 9f, 0f, 13f), (1, 4.5f, 0f, 3.5f), (1, 4.5f, 9.5f, 13f),
        };
        /// <summary>Plandaki kapılar: boyunca eksen (0 = x boyunca, z sabit duvar / 1 = z boyunca, x sabit duvar), duvar çizgisi, merkez, genişlik.
        /// Büyütmede kapılar aynı genişlikte kalır, sadece yerleri kayar (kanat ile duvar arasında boşluk olmasın).</summary>
        static readonly (int eksen, float duvar, float c, float w)[] kapilar =
        {
            (0, 0f, 6.5f, 1.2f),                         // müfettiş kapısı (güney dış duvar)
            (1, 3.5f, 2.25f, 1.1f), (1, 9.5f, 2.25f, 1.1f), // çay ocağı, arşiv
            (1, 3.5f, 6.5f, 1.1f), (1, 9.5f, 6.5f, 1.1f),   // CEO odası, sunucu odası (cam bölme)
        };
        const float YapisMesafe = 0.6f;   // mobilya bu kadar yakınsa duvarla birlikte kayar
        const float UcYapis = 0.3f;       // duvar ucu bu kadar yakınsa dik duvarla birlikte kayar
        const float UzunEsik = 1.5f;      // bundan uzun tek parça mobilya plan çarpanıyla uzar

        /// <summary>Plan noktasının büyütülmüş karşılığı (duvar çizgisi yakınındaysa çizgiyle, değilse orantılı).</summary>
        public static Vector3 PlanNokta(Vector3 p, float s = PlanOlcek) => new Vector3(p.x * s, p.y, p.z * s);

        static bool Sinir(Transform t, out Bounds b)
        {
            bool var = false; b = default;
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                if (r.bounds.size == Vector3.zero) continue;
                if (!var) { b = r.bounds; var = true; } else b.Encapsulate(r.bounds);
            }
            foreach (var c in t.GetComponentsInChildren<Collider>(true))
            {
                if (c.isTrigger || c.bounds.size == Vector3.zero) continue;
                if (!var) { b = c.bounds; var = true; } else b.Encapsulate(c.bounds);
            }
            return var;
        }

        /// <summary>Bir eksende kayma: kutunun bir yüzü duvar çizgisine yakınsa çizgiyle, değilse merkezi orantılı.</summary>
        static float EksenKayma(int eksen, float min, float max, float diger, float s)
        {
            float merkez = (min + max) / 2;
            if (max - min > 2.5f) return merkez * (s - 1);
            float enIyi = YapisMesafe; float? cizgi = null;
            foreach (var c in duvarCizgileri)
            {
                if (c.eksen != eksen || diger < c.a - 0.3f || diger > c.b + 0.3f) continue;
                float uz = Mathf.Min(Mathf.Abs(min - c.d), Mathf.Abs(max - c.d));
                if (uz < enIyi) { enIyi = uz; cizgi = c.d; }
            }
            return (cizgi ?? merkez) * (s - 1);
        }

        /// <summary>Duvar ucu: dik bir duvar çizgisine yakınsa onunla, değilse orantılı.</summary>
        static float UcNokta(int eksen, float v, float diger, float s)
        {
            foreach (var k in kapilar)
                if (k.eksen == eksen && Mathf.Abs(diger - k.duvar) < 0.35f && v >= k.c - k.w / 2 - 0.07f && v <= k.c + k.w / 2 + 0.07f)
                    return v + k.c * (s - 1);   // kapı kenarı/lentosu kapıyla birlikte kayar
            foreach (var c in duvarCizgileri)
                if (c.eksen == eksen && diger >= c.a - 0.3f && diger <= c.b + 0.3f && Mathf.Abs(v - c.d) < UcYapis)
                    return v + c.d * (s - 1);
            return v * s;
        }

        static Vector3 Kayma(Bounds b, float s) => new Vector3(
            EksenKayma(0, b.min.x, b.max.x, b.center.z, s), 0,
            EksenKayma(1, b.min.z, b.max.z, b.center.x, s));

        /// <summary>Nesneyi bir dünya ekseninde (0 = x, 2 = z) f katı uzatır.</summary>
        static void Uzat(Transform t, int eksen, float f)
        {
            if (Mathf.Approximately(f, 1)) return;
            bool donuk = Quaternion.Angle(t.rotation, Quaternion.identity) > 1f;
            if (t.GetComponent<Renderer>() == null && t.GetComponent<BoxCollider>() is BoxCollider bc && !donuk)
            {
                var sz = bc.size; sz[eksen] *= f; bc.size = sz;
                return;
            }
            var ls = t.localScale;
            if (donuk) ls.x *= f;   // cam: yerel x dünya z'sine bakar
            else ls[eksen] *= f;
            t.localScale = ls;
        }

        static void BinayiBuyut(Transform bina, float s)
        {
            foreach (var t in bina.GetComponentsInChildren<Transform>(true))
            {
                if (t == bina) continue;
                if (t.name.StartsWith("Zemin_") || t.name == "TavanIzgarasi")
                {
                    // Mesh dünya koordinatında, nesne orijinde: ölçek her şeyi orantılı büyütür
                    t.localScale = new Vector3(t.localScale.x * s, t.localScale.y, t.localScale.z * s);
                    continue;
                }
                if (t.GetComponent<Renderer>() == null && t.GetComponent<Collider>() == null) continue;
                if (!Sinir(t, out var b)) continue;
                var p = t.position;
                bool uzunX = b.size.x >= b.size.z, buyukIkisi = b.size.x > 2f && b.size.z > 2f, kucuk = Mathf.Max(b.size.x, b.size.z) < 0.5f;
                if (kucuk)
                {
                    // Dikme gibi küçük parçalar: kapı kenarındaysa kapıyla, duvar çizgisindeyse çizgiyle, değilse orantılı
                    t.position = new Vector3(p.x + UcNokta(0, b.center.x, b.center.z, s) - b.center.x, p.y, p.z + UcNokta(1, b.center.z, b.center.x, s) - b.center.z);
                    continue;
                }
                if (buyukIkisi || uzunX)
                {
                    float a = UcNokta(0, b.min.x, b.center.z, s), c = UcNokta(0, b.max.x, b.center.z, s);
                    p.x += (a + c) / 2 - b.center.x;
                    Uzat(t, 0, (c - a) / Mathf.Max(0.001f, b.size.x));
                }
                else p.x += EksenKayma(0, b.min.x, b.max.x, b.center.z, s);
                if (buyukIkisi || !uzunX)
                {
                    float a = UcNokta(1, b.min.z, b.center.x, s), c = UcNokta(1, b.max.z, b.center.x, s);
                    p.z += (a + c) / 2 - b.center.z;
                    Uzat(t, 2, (c - a) / Mathf.Max(0.001f, b.size.z));
                }
                else p.z += EksenKayma(1, b.min.z, b.max.z, b.center.x, s);
                t.position = p;
            }
        }

        static void Birimler(Transform t, List<Transform> liste)
        {
            foreach (Transform c in t)
            {
                if (Sinir(c, out _) || c.childCount == 0) liste.Add(c);
                else Birimler(c, liste);
            }
        }

        /// <summary>Kurulmuş planı s katı büyütür. Bina "Bina" altında, mobilya ve eşyalar K'nın diğer çocuklarında.</summary>
        public static void PlaniBuyut(Transform K, float s = PlanOlcek)
        {
            if (Mathf.Approximately(s, 1)) return;
            // Kapalı nesneler (mekan giydirmeleri, müfettiş modeli) de ölçülsün diye geçici olarak açılır
            var kapali = new List<GameObject>();
            foreach (var t in K.GetComponentsInChildren<Transform>(true))
                if (!t.gameObject.activeSelf) { kapali.Add(t.gameObject); t.gameObject.SetActive(true); }
            Physics.SyncTransforms();

            // Mobilya birimleri bina büyümeden önce ölçülür (duvar çizgileri eski plana göre)
            var birimler = new List<Transform>();
            foreach (Transform c in K) if (c.name != "Bina") Birimler(c, birimler);
            int n = birimler.Count;
            var sinir = new Bounds[n]; var varMi = new bool[n]; var kayma = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                varMi[i] = Sinir(birimler[i], out sinir[i]);
                if (!varMi[i]) sinir[i] = new Bounds(birimler[i].position, Vector3.zero);
                kayma[i] = Kayma(sinir[i], s);
            }
            // Üstünde durduğu şeyle birlikte kayar (masadaki kupa, konsol; sebildeki damacana; dolaptaki anahtar)
            var son = (Vector3[])kayma.Clone();
            for (int i = 0; i < n; i++)
            {
                if (!varMi[i]) continue;
                var u = sinir[i]; float alan = u.size.x * u.size.z; float enUst = -1; int destek = -1;
                for (int j = 0; j < n; j++)
                {
                    if (j == i || !varMi[j]) continue;
                    var d = sinir[j];
                    if (d.size.x * d.size.z <= alan) continue;
                    if (u.center.x < d.min.x || u.center.x > d.max.x || u.center.z < d.min.z || u.center.z > d.max.z) continue;
                    float bosluk = u.min.y - d.max.y;   // üstüne oturuyor mu (tavan lambası masanın "üstünde" sayılmasın)
                    if (bosluk < -0.1f || bosluk > 0.4f) continue;
                    if (d.max.y > enUst) { enUst = d.max.y; destek = j; }
                }
                if (destek >= 0) son[i] = kayma[destek];
            }
            // Uzun tek parça mobilyaya yapışık duranlar (raftaki klasörler, tezgahtaki semaver) onunla birlikte, üstünde aynı oranda dağılır
            var uzun = new bool[n];
            for (int i = 0; i < n; i++)
                uzun[i] = varMi[i] && birimler[i].childCount == 0 && birimler[i].GetComponent<Renderer>() != null
                          && (sinir[i].size.x > UzunEsik || sinir[i].size.z > UzunEsik);
            var bagli = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (!varMi[i] || uzun[i]) continue;
                for (int j = 0; j < n; j++)
                {
                    if (!uzun[j]) continue;
                    var L = sinir[j]; float alan = L.size.x * L.size.z;
                    var gen = L; gen.Expand(0.12f);
                    if (alan <= bagli[i] || !gen.Intersects(sinir[i]) || sinir[i].size.x * sinir[i].size.z >= alan) continue;
                    bagli[i] = alan;
                    var k = son[j];
                    if (L.size.x > UzunEsik) k.x += (sinir[i].center.x - L.center.x) * (s - 1);
                    if (L.size.z > UzunEsik) k.z += (sinir[i].center.z - L.center.z) * (s - 1);
                    son[i] = k;
                }
            }
            for (int i = 0; i < n; i++)
            {
                var t = birimler[i];
                t.position += son[i];
                // Uzun tek parça mobilya (tezgah, duvar rafı, kablo kanalı) odayla birlikte uzar; üstündekiler orantılı açıldığı için taşmaz
                if (!varMi[i] || t.childCount > 0 || t.GetComponent<Renderer>() == null || Quaternion.Angle(t.rotation, Quaternion.identity) > 1f) continue;
                var ls = t.localScale;
                bool serit = t.name == "UyariSeridi";   // cam bölmedeki uyarı şeritleri aralıksız kalsın
                if (sinir[i].size.x > UzunEsik || serit && sinir[i].size.x > sinir[i].size.z) ls.x *= s;
                if (sinir[i].size.z > UzunEsik || serit && sinir[i].size.z > sinir[i].size.x) ls.z *= s;
                t.localScale = ls;
            }

            BinayiBuyut(K.Find("Bina"), s);

            // Işıklar daha büyük alanı aydınlatsın
            foreach (var l in K.GetComponentsInChildren<PsxIsik>(true)) l.menzil *= s;

            foreach (var g in kapali) g.SetActive(false);
            Physics.SyncTransforms();
        }
    }
}

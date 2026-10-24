using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// Yeni modellerle geri gelen görüntü sorunlarının düzeltmeleri: ekran yüzeyi CRT camıyla aynı düzlemde,
    /// büyütmeden sonra üst üste binen uyarı şeritleri, müfettişin mobilyanın içinden geçen rotası,
    /// başka masaya kopyalanmış ama hâlâ klavyenin altında duran eşyalar.
    /// Eşyaların yerine ve biçimine dokunmaz; tekrar çalıştırmak bir şey değiştirmez.
    /// Cuma 17:57 haritası elle düzenlendiği için orada SahneKurulum.AtlasDuzelt ile sahnenin üstünde çalışır.
    /// </summary>
    public static partial class SahneInsaci
    {
        /// <summary>
        /// CRT modelinin camına oturan ekran: cam ile çerçevenin ön yüzü arasındaki boşluğun 3/4'üne alınır
        /// ve çerçevenin içinde kalacak kadar küçülür.
        /// Cam ile ekran aynı düzlemde olunca, ekranın kenarı çerçevenin altına taşınca PSX titremesinde kırılıyordu.
        /// </summary>
        static void EkraniYerlestir(Transform ekran, Transform monitor)
        {
            var gecici = new List<MeshCollider>();
            foreach (var mf in monitor.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null) continue;
                var go = new GameObject("__EkranOlcu");
                go.transform.SetParent(mf.transform, false);
                var mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                gecici.Add(mc);
            }
            Physics.SyncTransforms();
            var yon = -ekran.forward;   // ekranın baktığı yön
            var sag = ekran.right;
            var yukari = ekran.up;
            var p0 = ekran.position;
            // Ekran düzleminden bakan tarafa doğru, modelin en öndeki yüzeyi (yoksa NaN)
            float Derinlik(Vector3 p)
            {
                float en = float.NaN;
                foreach (var c in gecici)
                    if (c.Raycast(new Ray(p + yon * 0.5f, -yon), out var h, 1f))
                    {
                        float d = Vector3.Dot(h.point - p0, yon);
                        if (float.IsNaN(en) || d > en) en = d;
                    }
                return en;
            }
            float cam = Derinlik(p0);
            if (!float.IsNaN(cam))
            {
                // Camın kenarı: merkezden dışa doğru, yüzey 3 mm'den fazla öne çıkınca (çerçeve) ya da model bitince
                float cerceve = cam;
                float Kenar(Vector3 eksen)
                {
                    for (float d = 0.005f; d < 0.4f; d += 0.005f)
                    {
                        float z = Derinlik(p0 + eksen * d);
                        if (!float.IsNaN(z) && z > cam + 0.003f) cerceve = Mathf.Max(cerceve, z);
                        if (float.IsNaN(z) || z > cam + 0.003f) return d - 0.005f;
                    }
                    return 0.4f;
                }
                float r = Kenar(sag), l = Kenar(-sag), u = Kenar(yukari), a = Kenar(-yukari);
                var ps = ekran.parent != null ? ekran.parent.lossyScale : Vector3.one;
                float w = Mathf.Min(ekran.lossyScale.x, r + l - 0.01f), h = Mathf.Min(ekran.lossyScale.y, u + a - 0.01f);
                if (w > 0.05f && h > 0.05f)
                {
                    float pay = Mathf.Clamp((cerceve - cam) * 0.75f, 0.005f, 0.015f);
                    ekran.position = p0 + sag * (r - l) / 2 + yukari * (u - a) / 2 + yon * (cam + pay);
                    ekran.localScale = new Vector3(w / ps.x, h / ps.y, ekran.localScale.z);
                }
            }
            foreach (var c in gecici) Object.DestroyImmediate(c.gameObject);
        }

        /// <summary>Monitörü CRT modeli olan bütün ekranlar (masa bilgisayarları, geri alım terminali).</summary>
        static void EkranlariYerlestir(Oyun oyun)
        {
            if (oyun.ekranlar == null) return;
            foreach (var e in oyun.ekranlar)
            {
                var t = e.renderer != null ? e.renderer.transform : null;
                var mon = t != null && t.parent != null ? t.parent.Cast<Transform>().FirstOrDefault(c => c.name.StartsWith("Psx_computer_monitor")) : null;
                if (mon != null) EkraniYerlestir(t, mon);
            }
        }

        /// <summary>Masadaki telefonun kablosu masaya yapışık duruyor: ekranlar gibi derinlikte bir tık öne alınır (yeri değişmez).</summary>
        static void TelefonOfseti(Oyun oyun)
        {
            if (oyun.ahize == null) return;
            foreach (var r in oyun.ahize.GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.sharedMaterials)
                    if (m != null && m.name.StartsWith("PsxOfis_") && m.HasProperty("_OfsF"))
                    {
                        m.SetFloat("_OfsF", -1); m.SetFloat("_OfsU", -4);
                        EditorUtility.SetDirty(m);
                    }
        }

        /// <summary>
        /// Başka masaya kopyalanıp hâlâ eski klavyenin (ya da sandalyenin) altında duran eşyalar bulundukları masaya bağlanır:
        /// yoksa o klavye yumruklanınca öbür odadaki kopya da zıplar. Dünyadaki yeri değişmez.
        /// </summary>
        static void KopyalariBagla(Transform K, Oyun oyun)
        {
            var masalar = K.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Masa_") && t.Find("MasaCarpisma") != null).ToList();
            Transform MasaBul(Vector3 p) => masalar.FirstOrDefault(m =>
            {
                var b = m.Find("MasaCarpisma").GetComponent<Collider>().bounds;
                return p.x >= b.min.x - 0.05f && p.x <= b.max.x + 0.05f && p.z >= b.min.z - 0.05f && p.z <= b.max.z + 0.05f;
            });
            float Uzak(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
            foreach (var klavye in oyun.klavyeler ?? new Transform[0])
                foreach (var c in klavye.Cast<Transform>().ToList())
                {
                    var r = c.GetComponentInChildren<Renderer>();
                    if (r == null || Uzak(r.bounds.center, klavye.position) < 0.5f) continue;
                    var masa = MasaBul(r.bounds.center) ?? klavye.parent?.parent;
                    c.SetParent(masa, true);
                    Debug.Log($"[SahneInsaci] {c.name} klavyeden ayrıldı, {masa?.name} masasına bağlandı");
                }
            var sandalyeler = K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Sandalye").ToList();
            foreach (var s in sandalyeler)
                foreach (var c in s.Cast<Transform>().ToList())
                {
                    var r = c.GetComponentInChildren<Renderer>();
                    if (r == null || Uzak(r.bounds.center, s.position) < 0.6f) continue;
                    var yakin = sandalyeler.OrderBy(o => Uzak(r.bounds.center, o.position)).First();
                    if (yakin == s || Uzak(r.bounds.center, yakin.position) > 0.6f) continue;
                    c.SetParent(yakin, true);
                    Debug.Log($"[SahneInsaci] {c.name} kendi sandalyesine bağlandı: {yakin.parent?.name}");
                }
        }

        /// <summary>Kontrol odasının cam bölmesindeki uyarı şeritleri: büyütmeden sonra üst üste binen şerit kısaltılır (aynı düzlemde titreşmesin).</summary>
        static void SeritleriAyir(Transform K)
        {
            var g = K.Find("Mekan_KontrolOdasi");
            if (g == null) return;
            var seritler = g.Cast<Transform>().Where(t => t.name == "UyariSeridi" && t.GetComponent<Renderer>() != null).OrderBy(t => t.position.z).ToList();
            for (int i = 1; i < seritler.Count; i++)
            {
                var onceki = seritler[i - 1].GetComponent<Renderer>().bounds;
                var t = seritler[i];
                var b = t.GetComponent<Renderer>().bounds;
                if (Mathf.Abs(b.center.x - onceki.center.x) > 0.05f || b.min.z >= onceki.max.z) continue;
                float bas = onceki.max.z + 0.01f, son = b.max.z;
                if (son - bas < 0.1f) continue;
                var ls = t.localScale; ls.z *= (son - bas) / b.size.z; t.localScale = ls;
                t.position = new Vector3(t.position.x, t.position.y, (bas + son) / 2);
            }
        }

        /// <summary>
        /// Büyütülmüş Cuma 17:57 planında (PlanOlcek = 1.4) müfettiş rotası: borsa ekranı önündeki koridor yazıcının köşesinden,
        /// çay ocağı ve arşiv kapıları pervazdan geçiyordu. Koridor masalarla yazıcının ortasına, kapılar düz geçişe alınır.
        /// </summary>
        static readonly (int no, float x, float z)[] atlasRotasi =
        {
            (4, 5.35f, 11.15f), (5, 9.1f, 11.15f), (6, 12.9f, 11.15f),   // borsa ekranı önü
            (10, 5.45f, 3.15f), (11, 3.9f, 3.15f),                        // çay ocağı kapısı
            (14, 12.75f, 3.15f), (15, 14.7f, 3.15f),                      // arşiv kapısı
        };

        static void RotayiDuzelt(Oyun oyun)
        {
            if (oyun.devriyeDugum == null || oyun.devriyeDugum.Length != 18 || !Mathf.Approximately(PlanOlcek, 1.4f)) return;
            foreach (var (no, x, z) in atlasRotasi)
                if (oyun.devriyeDugum[no] != null) oyun.devriyeDugum[no].position = new Vector3(x, 0, z);
        }

        /// <summary>Cuma 17:57 planının bütün düzeltmeleri (kurulumun sonunda ya da elle düzenlenen sahnenin üstünde).</summary>
        public static void AtlasDuzelt(Transform K, Oyun oyun)
        {
            // Kapalı nesneler (mekan giydirmeleri) de ölçülsün diye geçici olarak açılır
            var kapali = K.GetComponentsInChildren<Transform>(true).Where(t => !t.gameObject.activeSelf).Select(t => t.gameObject).ToList();
            foreach (var g in kapali) g.SetActive(true);
            EkranlariYerlestir(oyun);
            TelefonOfseti(oyun);
            KopyalariBagla(K, oyun);
            SeritleriAyir(K);
            RotayiDuzelt(oyun);
            foreach (var g in kapali) g.SetActive(false);
        }
    }
}

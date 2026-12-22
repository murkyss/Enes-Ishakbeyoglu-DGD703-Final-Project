using System;
using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Bir hareketin tarifi. Konum tasarım pikseli (y aşağı), açı derece (saat yönü), ölçek çarpan, saydam 0-1.</summary>
    public class H
    {
        public Vector2? konum;
        public float? aci;
        public Vector2? olcek;
        public float? saydam;
        public float gecikme;
        public SpringSettings? yay;
        public float sure = 0.4f;
        public Func<float, float> egri;
        /// <summary>Saydamlık yay yerine bu sürede eğriyle gelsin.</summary>
        public float? saydamSure;
        public string kanal = "";
        public float dongu;

        public static Vector2 O(float s) => new Vector2(s, s);
    }

    /// <summary>
    /// Arayüz animasyonları (Remotion tarzı yay ve eğri). Öğelerin asıl yerine dokunmaz: her karenin başında
    /// (Update, en önce) geçen karede eklediği farkı geri alır, Hud yerleri ayarlar, LateUpdate'te farkı yeniden ekler.
    /// Böylece Hud'un koyduğu yerlerin üstüne kayma, dönme, ölçek ve saydamlık bindirilir.
    /// Ölçeksiz zaman kullanır (menülerde Time.timeScale = 0).
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class UIAnimator : MonoBehaviour
    {
        enum AnimProperty { Konum, Aci, Olcek, Saydam }

        class Track
        {
            public RectTransform r;
            public AnimProperty oz;
            public string kanal;
            public Vector2 a, b;
            public float bas, sure, dongu;
            public SpringSettings? yay;
            public Func<float, float> egri;
            public bool kalici;
            public float titresimHz, titresimGenlik;
        }

        class Applied { public Vector2 konum; public float aci; public bool olcekli; public Vector3 tabanOlcek; }
        class Scheduled { public float t; public Action f; }
        class Continuous { public float bas, sure; public Action<float> f; }

        readonly List<Track> izler = new List<Track>();
        readonly Dictionary<RectTransform, Applied> uygulanan = new Dictionary<RectTransform, Applied>();
        readonly Dictionary<RectTransform, CanvasGroup> gruplar = new Dictionary<RectTransform, CanvasGroup>();
        readonly List<Scheduled> zamanli = new List<Scheduled>();
        readonly List<Continuous> boyunca = new List<Continuous>();

        static float Saat => GameTime.t;

        // ---------------- Kurma ----------------

        void IzEkle(RectTransform r, AnimProperty oz, Vector2 a, Vector2 b, H h, bool kalici, float? sureOzel = null, Func<float, float> egriOzel = null, bool yaySiz = false)
        {
            if (r == null) return;
            izler.RemoveAll(z => z.r == r && z.oz == oz && z.kanal == h.kanal);
            izler.Add(new Track
            {
                r = r, oz = oz, kanal = h.kanal, a = a, b = b, bas = Saat + h.gecikme,
                yay = yaySiz ? null : h.yay, sure = sureOzel ?? h.sure, egri = egriOzel ?? h.egri ?? Easing.CIKIS,
                kalici = kalici, dongu = h.dongu,
            });
        }

        /// <summary>Giriş: öğe verilen hâlden doğal hâline gelir.</summary>
        public void Gir(RectTransform r, H h)
        {
            if (r == null) return;
            if (h.konum.HasValue) IzEkle(r, AnimProperty.Konum, h.konum.Value, Vector2.zero, h, false);
            if (h.aci.HasValue) IzEkle(r, AnimProperty.Aci, new Vector2(h.aci.Value, 0), Vector2.zero, h, false);
            if (h.olcek.HasValue) IzEkle(r, AnimProperty.Olcek, h.olcek.Value, Vector2.one, h, false);
            if (h.saydam.HasValue)
            {
                if (h.saydamSure.HasValue) IzEkle(r, AnimProperty.Saydam, new Vector2(h.saydam.Value, 0), Vector2.right, h, false, h.saydamSure, Easing.CIKIS, true);
                else IzEkle(r, AnimProperty.Saydam, new Vector2(h.saydam.Value, 0), Vector2.right, h, false);
            }
        }

        /// <summary>Çıkış: öğe doğal hâlinden verilen hâle gider ve orada kalır (Sifirla'ya kadar).</summary>
        public void Cik(RectTransform r, H h)
        {
            if (r == null) return;
            if (h.konum.HasValue) IzEkle(r, AnimProperty.Konum, Vector2.zero, h.konum.Value, h, true);
            if (h.aci.HasValue) IzEkle(r, AnimProperty.Aci, Vector2.zero, new Vector2(h.aci.Value, 0), h, true);
            if (h.olcek.HasValue) IzEkle(r, AnimProperty.Olcek, Vector2.one, h.olcek.Value, h, true);
            if (h.saydam.HasValue) IzEkle(r, AnimProperty.Saydam, Vector2.right, new Vector2(h.saydam.Value, 0), h, true);
        }

        /// <summary>Bir özelliği a'dan b'ye taşır (döngü verilirse ikisi arasında gidip gelir).</summary>
        public void Konum(RectTransform r, Vector2 a, Vector2 b, H h) => IzEkle(r, AnimProperty.Konum, a, b, h, h.dongu > 0);

        /// <summary>Soldan silme (fosforlu kalem): genişlik soldan sağa açılır, sol kenar sabit.</summary>
        public void Sil(RectTransform r, float sure = 0.22f, float gecikme = 0)
        {
            if (r == null) return;
            float w = r.rect.width;
            var h = new H { sure = sure, egri = Easing.CIKIS, gecikme = gecikme };
            IzEkle(r, AnimProperty.Olcek, new Vector2(0, 1), Vector2.one, h, false);
            IzEkle(r, AnimProperty.Konum, new Vector2(-w / 2, 0), Vector2.zero, h, false);
        }

        /// <summary>Sallama: ayrı kanalda, süren harekete eklenir.</summary>
        public void Salla(RectTransform r, float sure = 0.38f, float hz = 9, float genlik = 8, bool aci = false, float gecikme = 0)
        {
            if (r == null) return;
            var oz = aci ? AnimProperty.Aci : AnimProperty.Konum;
            izler.RemoveAll(z => z.r == r && z.oz == oz && z.kanal == "salla");
            izler.Add(new Track { r = r, oz = oz, kanal = "salla", bas = Saat + gecikme, sure = sure, titresimHz = hz, titresimGenlik = genlik, egri = Easing.LINEER });
        }

        public void Sonra(float sn, Action f) => zamanli.Add(new Scheduled { t = Saat + sn, f = f });
        public void Her(float sure, Action<float> f, float gecikme = 0) => boyunca.Add(new Continuous { bas = Saat + gecikme, sure = sure, f = f });

        /// <summary>Kökün altındaki bütün hareketleri bırakır, öğeleri doğal hâline döndürür.</summary>
        public void Sifirla(Transform kok)
        {
            if (kok == null) return;
            izler.RemoveAll(z => z.r == null || z.r.IsChildOf(kok));
            foreach (var kv in gruplar) if (kv.Key != null && kv.Key.IsChildOf(kok)) { kv.Value.alpha = 1; kv.Value.blocksRaycasts = true; }
        }

        /// <summary>Çıkan ekran tıklamaları yakalamasın.</summary>
        public void Tiklanmaz(RectTransform r) { var g = Grup(r); if (g != null) g.blocksRaycasts = false; }

        CanvasGroup Grup(RectTransform r)
        {
            if (r == null) return null;
            if (gruplar.TryGetValue(r, out var g) && g != null) return g;
            g = r.GetComponent<CanvasGroup>();
            if (g == null) g = r.gameObject.AddComponent<CanvasGroup>();
            return gruplar[r] = g;
        }

        // ---------------- Her kare ----------------

        void Update()
        {
            // Geçen karede eklenen farkları geri al (Hud ve oyun öğelerin asıl yerlerini görsün)
            foreach (var kv in uygulanan)
            {
                var r = kv.Key; var u = kv.Value;
                if (r == null) continue;
                r.anchoredPosition -= u.konum;
                if (u.aci != 0) r.localRotation *= Quaternion.Euler(0, 0, u.aci);
                if (u.olcekli) r.localScale = u.tabanOlcek;
            }
            uygulanan.Clear();
        }

        static Vector2 Deger(Track z, float simdi)
        {
            float t = simdi - z.bas;
            if (z.titresimHz > 0)
            {
                float p = Mathf.Clamp01(t / z.sure);
                float g = t < 0 ? 0 : Mathf.Sin(t * Mathf.PI * 2 * z.titresimHz) * z.titresimGenlik * (1 - p);
                return new Vector2(g, 0);
            }
            if (z.dongu > 0) { float p = 0.5f - 0.5f * Mathf.Cos(Mathf.Max(0, t) * Mathf.PI * 2 / z.dongu); return Vector2.LerpUnclamped(z.a, z.b, p); }
            if (t <= 0) return z.a;
            float q = z.yay.HasValue ? Spring.Deger(t, z.yay.Value) : z.egri(Mathf.Clamp01(t / z.sure));
            return Vector2.LerpUnclamped(z.a, z.b, q);
        }

        static bool Bitti(Track z, float simdi)
        {
            if (z.dongu > 0) return false;
            float t = simdi - z.bas;
            return z.yay.HasValue ? t >= Spring.Sure(z.yay.Value) : t >= z.sure;
        }

        class Accumulated { public Vector2 konum; public float aci; public Vector2 olcek = Vector2.one; public float saydam = 1; public bool saydamVar; }
        readonly Dictionary<RectTransform, Accumulated> toplam = new Dictionary<RectTransform, Accumulated>();

        void LateUpdate()
        {
            float simdi = Saat;
            for (int i = zamanli.Count - 1; i >= 0; i--)
                if (simdi >= zamanli[i].t) { var f = zamanli[i].f; zamanli.RemoveAt(i); try { f(); } catch (Exception e) { Debug.LogException(e); } }
            for (int i = boyunca.Count - 1; i >= 0; i--)
            {
                var b = boyunca[i];
                float p = (simdi - b.bas) / b.sure;
                if (p < 0) continue;
                try { b.f(Mathf.Min(1, p)); } catch (Exception e) { Debug.LogException(e); }
                if (p >= 1) boyunca.RemoveAt(i);
            }

            toplam.Clear();
            for (int i = izler.Count - 1; i >= 0; i--)
            {
                var z = izler[i];
                if (z.r == null) { izler.RemoveAt(i); continue; }
                Vector2 v = Deger(z, simdi);
                if (Bitti(z, simdi))
                {
                    if (z.kalici) v = z.b;
                    else { izler.RemoveAt(i); continue; }
                }
                if (!toplam.TryGetValue(z.r, out var d)) toplam[z.r] = d = new Accumulated();
                switch (z.oz)
                {
                    case AnimProperty.Konum: d.konum += v; break;
                    case AnimProperty.Aci: d.aci += v.x; break;
                    case AnimProperty.Olcek: d.olcek = Vector2.Scale(d.olcek, v); break;
                    case AnimProperty.Saydam: d.saydam *= Mathf.Clamp01(v.x); d.saydamVar = true; break;
                }
            }

            foreach (var kv in toplam)
            {
                var r = kv.Key; var d = kv.Value;
                var u = new Applied { konum = new Vector2(d.konum.x, -d.konum.y), aci = d.aci };
                r.anchoredPosition += u.konum;
                if (d.aci != 0) r.localRotation *= Quaternion.Euler(0, 0, -d.aci);
                if (d.olcek != Vector2.one)
                {
                    u.olcekli = true; u.tabanOlcek = r.localScale;
                    r.localScale = new Vector3(r.localScale.x * d.olcek.x, r.localScale.y * d.olcek.y, r.localScale.z);
                }
                uygulanan[r] = u;
                if (d.saydamVar) Grup(r).alpha = d.saydam;
            }
            // Saydamlık izi biten öğeler tam görünür olsun
            foreach (var kv in gruplar)
                if (kv.Key != null && kv.Value.alpha < 1 && (!toplam.TryGetValue(kv.Key, out var d) || !d.saydamVar)) kv.Value.alpha = 1;
        }
    }
}

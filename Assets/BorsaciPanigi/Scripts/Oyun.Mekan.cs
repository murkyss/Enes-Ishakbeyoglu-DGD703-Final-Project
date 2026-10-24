using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bir mekanın dekor grubu ve renkleri. "Sahneyi Kur" doldurur; renkler sahnede değiştirilebilir.
    /// zemin ve tavan çarpan olarak uygulanır (köşe renkleriyle çarpılır), duvar doğrudan renktir.
    /// </summary>
    [Serializable]
    public struct MekanKaydi
    {
        public MekanTur tur;
        public GameObject kok;
        [Tooltip("Bu mekanda gizlenen ortak nesneler (poster, bitki...)")] public GameObject[] gizle;
        public Color duvar, zemin, tavan, isik, ortam, sis;
    }

    /// <summary>Bölümün mekanı (giydirme) ve kalıcı kuralı: modem kopması, planlı kesinti, devriye.</summary>
    public partial class Oyun
    {
        [Header("Mekanlar (her şirketin dekoru)")]
        public MekanKaydi[] mekanlar = new MekanKaydi[0];
        [Tooltip("Mekana göre boyanan duvarlar, zeminler, tavan")] public Renderer[] boyaDuvar, boyaZemin, boyaTavan;
        public Renderer[] modemLedleri = new Renderer[0];
        [Tooltip("Kontrol odasındaki şebeke haritasının düğümleri")] public Renderer[] sebekeLedleri = new Renderer[0];
        [Tooltip("Devriye gezen müfettiş (havalimanı)")] public Transform devriyeMufettis;
        [Tooltip("Devriye yolu, kapıdan girip kapıdan çıkar")] public Transform[] devriyeYolu = new Transform[0];

        MaterialPropertyBlock boyaMpb;
        Color[] isikTaban;
        Color ortamTaban, sisTaban;
        bool tabanAlindi;

        void MekanUygula(MekanTur tur)
        {
            if (!tabanAlindi)
            {
                isikTaban = tavanIsiklari.Select(l => l.renk).ToArray();
                ortamTaban = ortam.ortamIsigi; sisTaban = ortam.sis;
                boyaMpb = new MaterialPropertyBlock();
                tabanAlindi = true;
            }
            foreach (var m in mekanlar)
            {
                if (m.kok != null) m.kok.SetActive(m.tur == tur);
                if (m.gizle != null) foreach (var g in m.gizle) if (g != null) g.SetActive(true);
            }
            int i = Array.FindIndex(mekanlar, m => m.tur == tur);
            if (i < 0)
            {
                // Ofis (ya da eski sahne): sahnedeki asıl renkler
                foreach (var r in Boyanacaklar()) r.SetPropertyBlock(null);
                for (int k = 0; k < tavanIsiklari.Length; k++) tavanIsiklari[k].renk = isikTaban[k];
                ortam.ortamIsigi = ortamTaban; ortam.sis = sisTaban;
                return;
            }
            var mk = mekanlar[i];
            if (mk.gizle != null) foreach (var g in mk.gizle) if (g != null) g.SetActive(false);
            Boya(boyaDuvar, mk.duvar); Boya(boyaZemin, mk.zemin); Boya(boyaTavan, mk.tavan);
            // Sunucu odasının ışığı (sonuncu) mavimsi kalır
            for (int k = 0; k < tavanIsiklari.Length - 1; k++) tavanIsiklari[k].renk = mk.isik;
            ortam.ortamIsigi = mk.ortam; ortam.sis = mk.sis;
        }

        System.Collections.Generic.IEnumerable<Renderer> Boyanacaklar() =>
            (boyaDuvar ?? new Renderer[0]).Concat(boyaZemin ?? new Renderer[0]).Concat(boyaTavan ?? new Renderer[0]).Where(r => r != null);

        void Boya(Renderer[] liste, Color c)
        {
            if (liste == null) return;
            boyaMpb.SetColor(ID_Color, c);
            foreach (var r in liste) if (r != null) r.SetPropertyBlock(boyaMpb);
        }

        // ---------- Kurallar (her kare) ----------
        void KuralSifirla()
        {
            oyun.modemSonraki = Rnd(A.modemAralik);
            if (devriyeMufettis != null) devriyeMufettis.gameObject.SetActive(false);
        }

        void KuralGuncelle(float dt)
        {
            oyun.botlar = 1; oyun.surukleme = 0; oyun.uyari = "";
            switch (Bolum.kural)
            {
                case BolumKurali.ModemKopmasi: ModemGuncelle(dt); break;
                case BolumKurali.PlanliKesinti: KesintiGuncelle(dt); break;
            }
        }

        // Modem: bağlantı koptuğunda botlar alım yapamaz, terminal çalışmaz, panik satış hisseyi kaydırır
        void ModemGuncelle(float dt)
        {
            oyun.modemBekle = Mathf.Max(0, oyun.modemBekle - dt);
            if (oyun.modemKopuk > 0)
            {
                oyun.modemKopuk -= dt;
                oyun.botlar = 0; oyun.surukleme = A.modemPanik;
                oyun.uyari = $"MODEM YOK {Mathf.CeilToInt(oyun.modemKopuk)}";
                if (oyun.modemKopuk <= 0)
                {
                    oyun.modemSonraki = oyun.gecen + Rnd(A.modemAralik);
                    Ses.Bip(990); Zamanla(() => Ses.Bip(1400), 0.1f);
                    Hud.Altyazi("Modem yeniden bağlandı. Botlar alıma döndü!", "MODEM", 2.5f);
                }
            }
            else if (oyun.gecen > oyun.modemSonraki) ModemKopar("Modem bağlantısı koptu! Botlar ve terminal çevrimdışı, hisse kendi kendine kayıyor.");
        }

        void ModemKopar(string yazi)
        {
            oyun.modemKopuk = A.modemSure;
            Ses.Faks();
            Hud.Altyazi(yazi, "MODEM", 3.5f);
            Hud.Bildir("▼ BAĞLANTI KOPTU");
        }

        void ModemFisi()
        {
            if (oyun.modemKopuk > 0) { Hud.Altyazi("Zaten bağlantı yok. Modem yeniden arıyor...", "", 1.5f); return; }
            if (oyun.modemBekle > 0) { Hud.Altyazi($"Fiş yerine oturuyor · {Mathf.CeilToInt(oyun.modemBekle)} sn", "", 1.5f); return; }
            oyun.modemBekle = A.modemBekleme;
            oyun.sonSabotaj = oyun.gecen;
            ModemKopar("Fişi çektin! Botlar çevrimdışı. Ama terminal de...");
        }

        // Planlı kesinti: belirli saniyelerde elektrik gider, şarteli kaldırmak gerekmez; karanlıkta hisse kayar
        void KesintiGuncelle(float dt)
        {
            var z = A.kesintiZamanlari;
            if (oyun.kesintiKalan > 0)
            {
                oyun.kesintiKalan -= dt;
                oyun.botlar = 0; oyun.surukleme = A.kesintiPanik;
                oyun.uyari = $"KESİNTİ {Mathf.CeilToInt(oyun.kesintiKalan)}";
                if (oyun.kesintiKalan <= 0 && oyun.kesintiKesti && !oyun.elektrik) ElektrikVer();
                return;
            }
            if (z == null || oyun.kesintiSira >= z.Length) return;
            float kalan = z[oyun.kesintiSira] - oyun.gecen;
            if (kalan < 15) oyun.uyari = $"KESİNTİYE {Mathf.CeilToInt(kalan)}";
            if (kalan > 0) return;
            oyun.kesintiSira++;
            oyun.kesintiKalan = A.kesintiSure;
            oyun.kesintiKesti = oyun.elektrik; // şartel zaten attıysa elektriği kesinti geri vermez
            if (oyun.elektrik)
            {
                ElektrikKes(false);
                Hud.Altyazi("Planlı kesinti! Karanlıkta hisse kayıyor ama müfettiş de seni göremez.", "KESİNTRON", 4);
            }
        }

        /// <summary>Müfettiş şu an seni görebilir mi (kapı camından ya da salonda devriyede)?</summary>
        bool MufettisGoruyor()
        {
            var mf = oyun.mufettis;
            if (Bolum.kural == BolumKurali.Devriye) return mf.faz == "iceride" && mf.goruyor;
            if (mf.faz != "bakiyor") return false;
            return !(Bolum.kural == BolumKurali.PlanliKesinti && !oyun.elektrik); // karanlıkta göremez
        }

        // ---------- Devriye: müfettiş salona girer, yolu yürür, görüş konisinde yakalar ----------
        float YolUzunlugu()
        {
            float u = 0;
            for (int i = 1; i < devriyeYolu.Length; i++) u += Vector3.Distance(devriyeYolu[i - 1].position, devriyeYolu[i].position);
            return u;
        }

        Vector3 YolNoktasi(float d, out Vector3 yon)
        {
            yon = Vector3.forward;
            for (int i = 1; i < devriyeYolu.Length; i++)
            {
                Vector3 a = devriyeYolu[i - 1].position, b = devriyeYolu[i].position;
                float u = Vector3.Distance(a, b);
                yon = (b - a).normalized;
                if (d <= u) return Vector3.Lerp(a, b, u > 0 ? d / u : 0);
                d -= u;
            }
            return devriyeYolu[devriyeYolu.Length - 1].position;
        }

        void DevriyeGuncelle(float dt)
        {
            var mf = oyun.mufettis;
            mf.t += dt;
            mf.goruyor = false;
            if (devriyeMufettis == null || devriyeYolu.Length < 2) return;
            if (mf.faz == "yok" && oyun.gecen > mf.sonraki)
            {
                mf.faz = "adim"; mf.t = 0; mf.yakaladi = false;
                Ses.Adimlar();
                Hud.Altyazi("(Koridorda ayak sesleri... müfettiş salona giriyor!)", "", 3);
            }
            else if (mf.faz == "adim" && mf.t > 3)
            {
                mf.faz = "iceride"; mf.t = 0; mf.yol = 0;
                Ses.Klink();
                string soz = Sec(new[] { "Rutin denetim. Herkes yerinde kalsın.", "Kimse kıpırdamasın, kayıtlara bakıyorum.", "Bu salonda bir tuhaflık var..." });
                Hud.Altyazi(soz, "MÜFETTİŞ", 3);
                Konusma.Konus(soz, 0.95f);
            }
            else if (mf.faz == "iceride")
            {
                mf.yol += dt * A.devriyeHiz;
                if (mf.yol >= YolUzunlugu()) { mf.faz = "yok"; mf.sonraki = oyun.gecen + Rnd(A.mufettisAralik); devriyeMufettis.gameObject.SetActive(false); return; }
                var p = YolNoktasi(mf.yol, out var yon);
                devriyeMufettis.SetPositionAndRotation(new Vector3(p.x, 0, p.z), Quaternion.LookRotation(new Vector3(yon.x, 0, yon.z)));
                // Görüş: koni içinde, menzilde ve arada duvar/bölme yoksa
                var goz = devriyeMufettis.position + Vector3.up * 1.6f;
                var fark = kamGoz - goz;
                float mesafe = fark.magnitude;
                if (mesafe < A.devriyeGorus && Vector3.Angle(devriyeMufettis.forward, new Vector3(fark.x, 0, fark.z)) < A.devriyeAci)
                    mf.goruyor = !Physics.Raycast(goz, fark / mesafe, mesafe - 0.3f, ISIN_MASKESI, QueryTriggerInteraction.Ignore);
                if (mf.goruyor && !mf.yakaladi)
                {
                    if (oyun.elde != null && oyun.elde.t.kacak) MufettisYakaladi("O elindeki ne öyle?!");
                    else if (oyun.gecen - oyun.sonSabotaj < 1.5f) MufettisYakaladi("Gördüm seni! Ne yapıyorsun orada?!");
                }
            }
            devriyeMufettis.gameObject.SetActive(mf.faz == "iceride");
        }

        // ---------- Kurala özel görüntü ----------
        void KuralCiz(float t)
        {
            bool guc = oyun.elektrik;
            // Modem ışıkları: bağlıyken yanıp söner, kopukken kırmızı
            for (int i = 0; i < modemLedleri.Length; i++)
            {
                if (modemLedleri[i] == null) continue;
                bool kopuk = oyun.modemKopuk > 0;
                bool yan = kopuk ? Mathf.FloorToInt(t * 3) % 2 == 0 : Mathf.Sin(t * (7 + i * 3) + i) > -0.2f;
                Boya(modemLedleri[i], !guc ? new Color(0.08f, 0.08f, 0.08f) : kopuk ? (yan ? new Color(1, 0.15f, 0.1f) : new Color(0.25f, 0.05f, 0.05f))
                    : yan ? new Color(0.3f, 1, 0.35f) : new Color(0.05f, 0.2f, 0.08f), 1);
            }
            // Şebeke haritası: normalde yeşil titrer, kesinti yaklaşınca kehribar, karanlıkta söner
            float kalan = oyun.kesintiSira < (A.kesintiZamanlari?.Length ?? 0) ? A.kesintiZamanlari[oyun.kesintiSira] - oyun.gecen : 99;
            for (int i = 0; i < sebekeLedleri.Length; i++)
            {
                if (sebekeLedleri[i] == null) continue;
                Color c;
                if (!guc) c = i % 5 == 0 && Mathf.FloorToInt(t * 2) % 2 == 0 ? new Color(0.8f, 0.1f, 0.05f) : new Color(0.06f, 0.06f, 0.07f);
                else if (kalan < 15) c = Mathf.FloorToInt(t * 4 + i) % 2 == 0 ? new Color(1, 0.65f, 0.1f) : new Color(0.3f, 0.18f, 0.02f);
                else c = Mathf.Sin(t * 2 + i * 1.7f) > -0.6f ? new Color(0.25f, 0.95f, 0.45f) : new Color(0.08f, 0.3f, 0.12f);
                Boya(sebekeLedleri[i], c, 1);
            }
        }
    }
}

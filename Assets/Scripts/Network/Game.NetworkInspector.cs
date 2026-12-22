using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Müfettiş çok oyunculu (yol haritası 6. adım). Müfettiş kurucuda yürür; görüşü, kaçak eşya ve suçüstü denetimi,
    /// takibi ve oturma kuralı artık her oyuncu ("ajan") için ayrı hesaplanır: kurucunun kendisi ve vardiyadaki her istemci
    /// (konumu, oturup oturmadığı, elinde kaçak eşya olup olmadığı, son sabotaj zamanı). Tek oyunculuda tek ajan vardır,
    /// davranış eskisiyle aynıdır. Sabotajı yapan "aktör"dür: eylemi isteyen oyuncu (NetEvents.eylemSahibi), yoksa kurucunun
    /// kendisi; kendiliğinden öğütücüye düşen dosya ya da sunucuya çarpan damacana onu son bırakan/fırlatana yazılır.
    /// </summary>
    public partial class Game
    {
        /// <summary>Müfettişin gözünde bir oyuncu.</summary>
        struct Agent
        {
            public ulong id;
            public Vector3 ayak, goz;
            public bool otur, kacak;
            public float sabotaj;
        }

        /// <summary>Oyuncu başına son sabotaj zamanı (mesai saniyesi).</summary>
        readonly Dictionary<ulong, float> sabotajZamani = new Dictionary<ulong, float>();

        /// <summary>Şu anki eylemi yapan oyuncu (eylem isteği yoksa kurucunun kendisi).</summary>
        ulong Aktor => NetEvents.eylemSahibi != NetEvents.HERKES ? NetEvents.eylemSahibi : NetSession.BenimId;

        /// <summary>Sabotaj yapıldı: devriyedeki müfettiş bunu 1,5 sn suçüstü sayar (yapan oyuncuya).</summary>
        void SabotajKaydet()
        {
            oyun.sonSabotaj = oyun.gecen;
            sabotajZamani[Aktor] = oyun.gecen;
        }

        float SonSabotaj(ulong id) => sabotajZamani.TryGetValue(id, out var t) ? t : -99;

        /// <summary>Müfettişin değerlendirdiği oyuncular: kurucu ve vardiyadaki istemciler (son 2 sn'de konumu gelenler).</summary>
        List<Agent> Ajanlar()
        {
            var liste = new List<Agent>
            {
                new Agent
                {
                    id = NetSession.BenimId, ayak = oyuncu.transform.position, goz = kamGoz, otur = oyun.oturuyor,
                    kacak = oyun.elde != null && oyun.elde.t.kacak, sabotaj = SonSabotaj(NetSession.BenimId),
                },
            };
            if (!(NetSession.Kurucu && agVardiya)) return liste;
            float simdi = Time.realtimeSinceStartup;
            foreach (var kv in NetSession.konumlar)
            {
                var k = kv.Value;
                if (kv.Key == NetSession.BenimId || k.vardiya != NetSession.vardiyaNo || simdi - k.zaman > 2f) continue;
                liste.Add(new Agent
                {
                    id = kv.Key, ayak = k.p, goz = k.p + Vector3.up * (k.otur ? OTURMA_GOZ : AYAKTA_GOZ), otur = k.otur,
                    kacak = esyalar.Any(e => e != null && !e.sil && e.agTutan == kv.Key && e.t.kacak), sabotaj = SonSabotaj(kv.Key),
                });
            }
            return liste;
        }

        bool AjanBul(ulong id, out Agent a)
        {
            foreach (var x in Ajanlar()) if (x.id == id) { a = x; return true; }
            a = default;
            return false;
        }

        /// <summary>Ayakta olanlardan kapıya (müfettişin girdiği yere) en yakını; yoksa HERKES.</summary>
        ulong AyaktakiHedef(IEnumerable<Agent> ajanlar, Vector3 nereden)
        {
            var ayakta = ajanlar.Where(a => !a.otur).OrderBy(a => (a.ayak - nereden).sqrMagnitude).ToList();
            return ayakta.Count > 0 ? ayakta[0].id : NetEvents.HERKES;
        }

        /// <summary>Müfettiş kime söylediğini adıyla belli eder (online ve birden çok oyuncu varken).</summary>
        string Seslen(string soz, ulong id) => agVardiya && NetSession.oyuncular.Count > 1 ? $"{NetSession.AdBul(id)}! {soz}" : soz;

        // ===================== Test yardımcıları =====================

        public ulong TestMufettisHedef => oyun.mufettis.hedef;
        public float TestSonSabotaj(ulong id) => SonSabotaj(id);
        public void TestSupheSifirla() => oyun.supheler = 0;
        /// <summary>Kendiliğinden gelen müfettiş ziyaretlerini ertele (test kendisi çağırır).</summary>
        public void TestMufettisErtele() => oyun.mufettis.sonraki = 9999;
        public string TestMufettisFaz => oyun.mufettis.faz;
        public bool TestOturuyor => oyun.oturuyor;
        /// <summary>Müfettişi hemen (ayak sesleriyle) içeri yolla.</summary>
        public void TestMufettisGetir() { if (MufettisVar) MufettisGeliyor(false); }
        /// <summary>En yakın sandalyeye otur (müfettiş gelirken).</summary>
        public bool TestOtur()
        {
            var s = FindObjectsByType<InteractableTarget>(FindObjectsSortMode.None).Where(h => h.tur == InteractableType.Sandalye)
                .OrderBy(h => (h.transform.position - oyuncu.transform.position).sqrMagnitude).FirstOrDefault();
            if (s == null) return false;
            Otur(s.transform);
            return oyun.oturuyor;
        }
    }
}

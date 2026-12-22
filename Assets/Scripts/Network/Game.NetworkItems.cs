using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Eşyalar (yol haritası 5. adım): dosya kutuları, damacana, İngiliz anahtarı ve kupaların asıl kopyası ve fiziği kurucuda.
    /// Kurucu saniyede 15 kez her eşyanın numarasını, kaynağını, konumunu, dönüşünü ve kimin elinde olduğunu yollar; istemci
    /// aynı kaynaktan bir görüntü kurar ve ona doğru kaydırır, listede olmayanı (öğütüldü, patladı) siler.
    /// Al / bırak / fırlat / öğütücüye at / damacanayı sunucuya boşalt istemciden istek olarak gider. Almak beklemeden elde
    /// görünür; kurucu kabul etmezse (başkası kaptı, çok uzak) kısa süre sonra elden düşer. Başkasının elindeki eşya onun
    /// avatarının önünde durur. Oyuncu ofisten düşerse ya da vardiyadan çıkarsa elindeki eşya kurucuda yere bırakılır.
    /// </summary>
    public partial class Game
    {
        const string MSJ_ESYALAR = "bp.esyalar", MSJ_ESYA_EYLEM = "bp.esyaEylem";
        const byte ESYA_AL = 1, ESYA_BIRAK = 2, ESYA_FIRLAT = 3, ESYA_OGUT = 4, ESYA_DAMACANA = 5;
        /// <summary>Kurucu, istemcinin uzanabileceği en uzak eşyayı bu kadar sayar (m, yatayda).</summary>
        const float ALMA_MENZILI = 3.5f;

        /// <summary>İstemci: son alma isteğinin zamanı (kurucunun onayı bu kadar beklenir).</summary>
        float alIstekT = -99;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AgEsyaMesajlari()
        {
            NetSession.Dinle(MSJ_ESYALAR, (g, r) => { if (O != null && O.AgIstemci) O.EsyalarGeldi(r); });
            NetSession.Dinle(MSJ_ESYA_EYLEM, (g, r) =>
            {
                if (!NetSession.Kurucu || O == null || !O.agVardiya || O.oyun.durum != "oyun") return;
                r.ReadValueSafe(out byte tur); r.ReadValueSafe(out int id); r.ReadValueSafe(out int raf);
                r.ReadValueSafe(out Vector3 p); r.ReadValueSafe(out Quaternion d); r.ReadValueSafe(out Vector3 v); r.ReadValueSafe(out Vector3 w);
                O.AgEsyaUygula(g, tur, id, raf, p, d, v, w);
            });
        }

        // ===================== İstemci: istekler =====================

        void AgEsyaIste(byte tur, Item e, Vector3 p = default, Quaternion d = default, Vector3 v = default, Vector3 w = default, int raf = -1)
        {
            using var yaz = new FastBufferWriter(96, Allocator.Temp);
            yaz.WriteValueSafe(tur); yaz.WriteValueSafe(e.agId); yaz.WriteValueSafe(raf);
            yaz.WriteValueSafe(p); yaz.WriteValueSafe(d); yaz.WriteValueSafe(v); yaz.WriteValueSafe(w);
            NetSession.KurucuyaYolla(MSJ_ESYA_EYLEM, yaz, NetworkDelivery.ReliableSequenced);
        }

        // ===================== Kurucu: istekleri uygula =====================

        void AgEsyaUygula(ulong sahip, byte tur, int id, int raf, Vector3 p, Quaternion d, Vector3 v, Vector3 w)
        {
            var e = esyalar.FirstOrDefault(x => x != null && !x.sil && x.agId == id);
            if (e == null) return;
            NetEvents.Eylem(sahip, () =>
            {
                switch (tur)
                {
                    case ESYA_AL:
                        // Kimse tutmuyor ve oyuncunun yanında olmalı
                        if (e == oyun.elde || e.agTutan != NetEvents.HERKES) return;
                        if (!NetSession.konumlar.TryGetValue(sahip, out var k) || Duz(k.p - e.transform.position) > ALMA_MENZILI) return;
                        e.agTutan = sahip;
                        e.rb.isKinematic = true;
                        e.rb.interpolation = RigidbodyInterpolation.None;
                        e.kutu.enabled = false;
                        GameAudio.Hisirti();
                        break;
                    case ESYA_BIRAK:
                    case ESYA_FIRLAT:
                        if (e.agTutan != sahip) return;
                        e.agTutan = NetEvents.HERKES;
                        e.agAtan = sahip;
                        Serbest(e, p, d);
                        if (tur == ESYA_FIRLAT)
                        {
                            e.rb.linearVelocity = v;
                            e.rb.angularVelocity = w;
                            if (e.t.kacak) SabotajKaydet();   // fırlatmak da suçüstü sayılır (eylem sahibine)
                        }
                        break;
                    case ESYA_OGUT:
                        if (e.agTutan == sahip && e.tip == "kutu") OgutucuyeAt(e);
                        break;
                    case ESYA_DAMACANA:
                        if (e.agTutan == sahip && e.tip == "damacana" && raf >= 0 && raf < raflar.Length) DamacanaPatlat(e, raf);
                        break;
                }
            });
        }

        /// <summary>Kurucu: elinde eşya olan oyuncu ofisten düştüyse ya da vardiyadan çıktıysa eşya olduğu yere bırakılır.</summary>
        void SahipsizleriBirak()
        {
            float simdi = Time.realtimeSinceStartup;
            foreach (var e in esyalar)
            {
                if (e == null || e.sil || e.agTutan == NetEvents.HERKES) continue;
                bool sahibiVar = NetSession.oyuncular.Any(o => o.id == e.agTutan) && NetSession.konumlar.TryGetValue(e.agTutan, out var k) && simdi - k.zaman < 3f;
                if (sahibiVar) continue;
                e.agTutan = NetEvents.HERKES;
                Serbest(e, e.transform.position, e.transform.rotation);
            }
        }

        // ===================== Kurucu: eşya aynası =====================

        void EsyalariYolla()
        {
            if (oyun.durum != "oyun") return;
            var liste = esyalar.Where(e => e != null && !e.sil).ToList();
            using var w = new FastBufferWriter(1024, Allocator.Temp, 32768);
            w.WriteValueSafe(NetSession.vardiyaNo);
            w.WriteValueSafe(liste.Count);
            foreach (var e in liste)
            {
                w.WriteValueSafe(e.agId); w.WriteValueSafe(e.agKaynak);
                w.WriteValueSafe(e.transform.position); w.WriteValueSafe(e.transform.rotation);
                w.WriteValueSafe(e == oyun.elde ? NetSession.BenimId : e.agTutan);
            }
            // Bir paket ~1,4 KB: eşya çok olursa güvenilir ve bölünebilir kanaldan
            NetSession.HerkeseYolla(MSJ_ESYALAR, w, liste.Count <= 24 ? NetworkDelivery.UnreliableSequenced : NetworkDelivery.ReliableFragmentedSequenced);
        }

        // ===================== İstemci: eşya aynası =====================

        void EsyalarGeldi(FastBufferReader r)
        {
            r.ReadValueSafe(out int no);
            if (no != NetSession.vardiyaNo || oyun.durum != "oyun") return;
            r.ReadValueSafe(out int n);
            var harita = new Dictionary<int, Item>();
            foreach (var x in esyalar) if (x != null && !x.sil) harita[x.agId] = x;
            var gorulen = new HashSet<int>();
            float simdi = Time.realtimeSinceStartup;
            ulong ben = NetSession.BenimId;
            for (int i = 0; i < n; i++)
            {
                r.ReadValueSafe(out int id); r.ReadValueSafe(out int kaynak);
                r.ReadValueSafe(out Vector3 p); r.ReadValueSafe(out Quaternion d); r.ReadValueSafe(out ulong tutan);
                gorulen.Add(id);
                if (!harita.TryGetValue(id, out var e))
                {
                    var kay = KaynakBul(kaynak);
                    if (kay == null) continue;
                    e = EsyaUret(kay, p, d);
                    e.agId = id; e.agKaynak = kaynak;
                    e.rb.isKinematic = true;
                    e.rb.interpolation = RigidbodyInterpolation.None;
                }
                e.agTutan = tutan; e.agHedefP = p; e.agHedefR = d;
                if (e == oyun.elde)
                {
                    // Kurucu onaylamadı (başkası kaptı ya da uzaktı): bir süre bekledikten sonra elden düşer
                    if (tutan != ben && simdi - alIstekT > 0.8f)
                    {
                        oyun.elde = null;
                        Serbest(e, p, d);
                        e.agTutan = tutan;
                        if (tutan != NetEvents.HERKES) Hud.Altyazi($"{NetSession.AdBul(tutan)} senden önce kaptı!", "", 2);
                    }
                    continue;
                }
                bool serbest = tutan == NetEvents.HERKES;
                if (e.kutu.enabled != serbest) e.kutu.enabled = serbest;   // başkasının elindekine bakılmaz
                if (e.gameObject.layer == TUT_KATMANI && tutan != ben) KatmanAta(e.gameObject, 0);
            }
            // Listede olmayanlar kurucuda yok oldu (öğütüldü, sunucuya boşaltıldı)
            foreach (var kv in harita)
                if (!gorulen.Contains(kv.Key)) EsyaSil(kv.Value);
        }

        /// <summary>İstemci: serbest eşyalar kurucunun bildirdiği yere kayar (eldeki ve başkasının elindekiler hariç).</summary>
        void EsyaGoruntuleriniKaydir(float dt)
        {
            float y = 1 - Mathf.Exp(-dt * 15);
            foreach (var e in esyalar)
            {
                if (e == null || e.sil || e == oyun.elde || e.agTutan != NetEvents.HERKES) continue;
                var t = e.transform;
                if ((t.position - e.agHedefP).sqrMagnitude > 25) t.SetPositionAndRotation(e.agHedefP, e.agHedefR);
                else t.SetPositionAndRotation(Vector3.Lerp(t.position, e.agHedefP, y), Quaternion.Slerp(t.rotation, e.agHedefR, y));
            }
        }

        /// <summary>
        /// Başka oyuncuların elindeki eşyalar onların avatarının önünde durur (kurucuda ve istemcide); avatarın kolları
        /// eşyaya uzanır (InspectorWalk.TutmaUygula): dosya kutusu ve damacana iki elle göğüs önünde, kupa ve anahtar sağ elde.
        /// </summary>
        void TutulanlariYerlestir()
        {
            ulong ben = NetSession.BenimId;
            foreach (var a in avatarlar.Values) if (a.yuruyus != null) a.yuruyus.tutulan = null;
            foreach (var e in esyalar)
            {
                if (e == null || e.sil || e == oyun.elde || e.agTutan == NetEvents.HERKES || e.agTutan == ben) continue;
                if (!avatarlar.TryGetValue(e.agTutan, out var a) || !a.gorunur) continue;
                var don = Quaternion.Euler(0, a.yaw, 0);
                Vector3 ileri = don * Vector3.forward, sag = don * Vector3.right;
                bool buyuk = e.tip == "kutu" || e.tip == "damacana";
                bool oturuyor = a.oturan != null && a.oturan.activeSelf;
                // İki elle göğüs önünde (kolların yetişeceği kadar yakın); tek elde sağda, bel hizasında
                var p = buyuk ? a.p + Vector3.up * (oturuyor ? 0.75f : 1.0f) + ileri * 0.36f
                              : a.p + Vector3.up * (oturuyor ? 0.7f : 0.92f) + ileri * 0.3f + sag * 0.2f;
                e.transform.SetPositionAndRotation(p, don);
                if (a.yuruyus != null && !oturuyor)
                {
                    a.yuruyus.tutulan = e.transform;
                    a.yuruyus.tutulanYari = e.t.yari;
                    a.yuruyus.ikiEl = buyuk;
                }
            }
        }

        // ===================== Test yardımcıları (AgTest) =====================

        Item TestBul(string tip) => esyalar.Where(e => e != null && !e.sil && e.tip == tip && e.agTutan == NetEvents.HERKES && e != oyun.elde)
            .OrderBy(e => Duz(e.transform.position - oyuncu.transform.position)).FirstOrDefault();

        /// <summary>Bu türden en yakın eşyanın yanına git (1 m).</summary>
        public bool TestEsyayaGit(string tip)
        {
            var e = TestBul(tip);
            if (e == null) return false;
            var yon = baslangicNoktasi.position - e.transform.position; yon.y = 0;
            OyuncuyuYerlestir(e.transform.position + (yon.sqrMagnitude > 0.01f ? yon.normalized : Vector3.forward) * 1.0f);
            return true;
        }

        public bool TestAl(string tip)
        {
            var e = TestBul(tip);
            if (e == null) return false;
            Al(e);
            return true;
        }

        public Item TestElde => oyun.elde;

        /// <summary>Bu oyuncunun (başka biri) elindeki eşyanın türü; yoksa null.</summary>
        public string TestTutulanTip(ulong id) => esyalar.FirstOrDefault(e => e != null && !e.sil && e.agTutan == id && e != oyun.elde)?.tip;

        /// <summary>Oyuncunun baktığı yönde, ona dönük olarak karşısına geç.</summary>
        public void TestKarsisinaGec(ulong id, float uzaklik)
        {
            if (!NetSession.konumlar.TryGetValue(id, out var k)) return;
            var ileri = Quaternion.Euler(0, k.yaw, 0) * Vector3.forward;
            OyuncuyuYerlestir(k.p + ileri * uzaklik);
            yaw = k.yaw + 180; pitch = 0;
            OyuncuGuncelle(0, Time.unscaledTime);
        }

        public void TestBirak() => Birak();
        public int TestEsyaSayisi(string tip) => esyalar.Count(e => e != null && !e.sil && e.tip == tip);
        public bool TestTutuyor(ulong oyuncu) => esyalar.Any(e => e != null && !e.sil && e.agTutan == oyuncu);
        public void TestFirlat() => Firlat();
        public void TestOgut() { if (oyun.elde != null) EsyaKullan(oyun.elde, new Interactable { ad = "Öğütücü" }); }
        public void TestDamacana(int raf) { if (oyun.elde != null) EsyaKullan(oyun.elde, new Interactable { ad = "Sunucu", no = raf }); }
        public Vector3 TestEsyaKonumu(int id) { var e = esyalar.FirstOrDefault(x => x != null && x.agId == id); return e != null ? e.transform.position : Vector3.zero; }
    }
}

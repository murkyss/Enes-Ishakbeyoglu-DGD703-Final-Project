using System;
using System.Collections.Generic;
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
        [Header("İçeri giren müfettiş")]
        [Tooltip("Devriye bölümünde ve elektrik kesilince içeri giren müfettiş")] public Transform devriyeMufettis;
        public GameObject mufettisFeneri;
        [Tooltip("Gezinme ağının noktaları; 0 numara kapı (giriş ve çıkış)")] public Transform[] devriyeDugum = new Transform[0];
        [Tooltip("Ağın kenarları (nokta sıraları)")] public Vector2Int[] devriyeKenar = new Vector2Int[0];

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

        IEnumerable<Renderer> Boyanacaklar() =>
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
            sabotajZamani.Clear();
            if (devriyeMufettis != null) devriyeMufettis.gameObject.SetActive(false);
            if (mufettisFeneri != null) mufettisFeneri.SetActive(false);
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
            SabotajKaydet();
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

        /// <summary>Müfettiş şu an bu oyuncuyu görebilir mi (içeride görüş konisinde ya da kapı camından bütün ofis)?</summary>
        bool MufettisGoruyor(ulong kim)
        {
            var mf = oyun.mufettis;
            if (mf.faz == "iceride") return mf.gorulenler.Contains(kim);
            if (mf.faz != "bakiyor") return false;
            return !(Bolum.kural == BolumKurali.PlanliKesinti && !oyun.elektrik); // karanlıkta camdan göremez
        }

        /// <summary>Sabotaj (yumruk, öğütme, fırlatma) görüldü: içerideyse çift şüphe ve rapor için çıkışa koşar.</summary>
        void SabotajGoruldu(string soz, ulong kim)
        {
            soz = Seslen(soz, kim);
            if (oyun.mufettis.faz == "iceride") { MufettisYakaladi(soz, 2, kim); MufettisCikisa(); }
            else MufettisYakaladi(soz, 1, kim);
        }

        bool MufettisVar => devriyeMufettis != null && devriyeDugum != null && devriyeDugum.Length > 1;

        /// <summary>Müfettiş içeri girmek üzere (ayak sesleri: devriye ya da fenerle) ya da içeride; kapı camından bakması sayılmaz.</summary>
        bool MufettisIceriGiriyor
        {
            get
            {
                var mf = oyun.mufettis;
                return MufettisVar && (mf.faz == "iceride" || (mf.faz == "adim" && (Bolum.kural == BolumKurali.Devriye || mf.fener)));
            }
        }

        /// <summary>
        /// Her kare: elektrik kesilince fenerle girer (2. bölümden itibaren); devriye bölümünde aralıklarla girer; yoksa kapı camından bakar.
        /// </summary>
        void MufettisGuncelle(float dt)
        {
            var mf = oyun.mufettis;
            bool devriye = MufettisVar && Bolum.kural == BolumKurali.Devriye;
            if (oyun.elektrik) oyun.karanlikGeldi = false;
            else if (MufettisVar && Bolum.no >= 2 && !oyun.karanlikGeldi && mf.faz != "iceride")   // 1. bölümde içeri girmez
            {
                oyun.karanlikGeldi = true; // her kesintide bir kez
                MufettisGeliyor(true);
            }
            if (MufettisVar && (mf.faz == "iceride" || (mf.faz == "adim" && (devriye || mf.fener)))) { DevriyeGuncelle(dt); return; }
            if (devriye)
            {
                mf.t += dt;
                if (mf.faz == "yok" && oyun.gecen > mf.sonraki) MufettisGeliyor(false);
                return;
            }
            MufettisKapida(dt);
        }

        void MufettisGeliyor(bool fener)
        {
            var mf = oyun.mufettis;
            mf.faz = "adim"; mf.t = 0; mf.fener = fener; mf.yakaladi = false;
            Ses.Adimlar();
            Hud.Altyazi((fener ? "(Karanlıkta ayak sesleri... müfettiş elinde fenerle geliyor!)" : "(Koridorda ayak sesleri... müfettiş içeri giriyor!)")
                + (OturmaBolumu ? " Hemen bir masaya otur!" : ""), "", 3);
        }

        // ---------- Gezinme ağı ----------
        Vector3 Dugum(int i) { var p = devriyeDugum[i].position; return new Vector3(p.x, 0, p.z); }

        IEnumerable<int> Komsular(int i)
        {
            foreach (var k in devriyeKenar)
            {
                if (k.x == i) yield return k.y;
                else if (k.y == i) yield return k.x;
            }
        }

        /// <summary>En kısa yol (genişlik öncelikli arama); başlangıç düğümü dahil değil.</summary>
        List<int> Yol(int bas, int hedef)
        {
            var once = new Dictionary<int, int> { [bas] = -1 };
            var kuyruk = new Queue<int>();
            kuyruk.Enqueue(bas);
            while (kuyruk.Count > 0)
            {
                int d = kuyruk.Dequeue();
                if (d == hedef) break;
                foreach (int k in Komsular(d)) if (!once.ContainsKey(k)) { once[k] = d; kuyruk.Enqueue(k); }
            }
            var yol = new List<int>();
            if (!once.ContainsKey(hedef)) return yol;
            for (int d = hedef; d != bas; d = once[d]) yol.Insert(0, d);
            return yol;
        }

        int EnYakinDugum(Vector3 p)
        {
            int en = 0; float ed = float.MaxValue;
            for (int i = 0; i < devriyeDugum.Length; i++)
            {
                var f = Dugum(i) - new Vector3(p.x, 0, p.z);
                if (f.sqrMagnitude < ed) { ed = f.sqrMagnitude; en = i; }
            }
            return en;
        }

        /// <summary>Hedefe giden yol; müfettiş düğümün üstünde değilse önce o düğüme döner (masaların içinden geçmesin).</summary>
        void RotaKur(int hedef)
        {
            var mf = oyun.mufettis;
            if (mf.rota.Count > 0)
            {
                // Bir kenarın ortasında: gittiği düğümden devam eder (geri dönüp yerinde saymasın)
                int ileri = mf.rota[0];
                mf.rota = Yol(ileri, hedef);
                mf.rota.Insert(0, ileri);
                return;
            }
            mf.rota = Yol(mf.dugum, hedef);
            if ((mf.konum - Dugum(mf.dugum)).sqrMagnitude > 0.01f) mf.rota.Insert(0, mf.dugum);
        }

        void MufettisCikisa()
        {
            var mf = oyun.mufettis;
            mf.mod = "cikis";
            RotaKur(0);
        }

        void DevriyeGuncelle(float dt)
        {
            var mf = oyun.mufettis;
            mf.t += dt;
            mf.goruyor = false;
            mf.gorulenler.Clear();
            // Online: kurucu ve vardiyadaki her oyuncu ayrı değerlendirilir (Ag/Oyun.AgMufettis.cs); tek oyunculuda yalnız sen
            var ajanlar = Ajanlar();
            if (mf.faz == "adim")
            {
                // Oturulabilen bölümlerde boş bir sandalyeye yetişecek kadar zaman tanır
                if (mf.t < (OturmaBolumu ? (mf.fener ? 5f : 6f) + Market.AynaEk : (mf.fener ? 2f : 3f))) return;   // koridor aynası: +2 sn
                // İçeri girer: rastgele bir rota ya da bir oyuncuyu takip
                mf.faz = "iceride"; mf.t = 0; mf.plan = 0;
                mf.dugum = 0; mf.onceki = -1; mf.konum = Dugum(0); mf.rota.Clear();
                mf.hizli = false; mf.soru = 5;
                string soz;
                if (OturmaBolumu)
                {
                    // 2-4. bölüm: herkes masasındaysa kısa bir tur atar; ayakta biri varsa (kapıya en yakını) peşine düşüp hesap sorar
                    ulong ayakta = AyaktakiHedef(ajanlar, Dugum(0));
                    mf.hizli = ayakta == AgOlay.HERKES;
                    mf.hedef = mf.hizli ? Ag.BenimId : ayakta;
                    mf.mod = mf.hizli ? "rota" : "takip";
                    mf.adim = mf.hizli ? Random.Range(2, 4) : 99;
                    mf.kalan = mf.hizli ? Random.Range(6f, 9f) : Random.Range(24f, 32f);
                    soz = mf.hizli ? Sec(new[] { "Herkes masasında. Güzel, güzel.", "Çalışıyorsun, aferin. Ben şöyle bir bakıp çıkacağım.", "Sessiz bir ofis. Hoşuma gitti." })
                        : Sec(new[] { "Sen! Neden masanda değilsin?", "Bu saatte ayakta ne geziyorsun? Gel bakalım buraya.", "Masanı boş bırakmışsın. Hesap vereceksin." });
                }
                else
                {
                    mf.mod = Random.value < 0.4f ? "takip" : "rota";
                    mf.hedef = ajanlar.OrderBy(a => (a.ayak - Dugum(0)).sqrMagnitude).First().id;   // takipte kapıya en yakın
                    mf.adim = Random.Range(5, 10);
                    mf.kalan = Random.Range(12f, 18f);
                    soz = mf.fener ? Sec(new[] { "Karanlıkta kim var orada?", "Elektrikler kesilmiş... ne saklıyorsunuz?" })
                        : Sec(new[] { "Rutin denetim. Herkes yerinde kalsın.", "Kimse kıpırdamasın, kayıtlara bakıyorum.", "Bu ofiste bir tuhaflık var..." });
                }
                Ses.Klink();
                if (OturmaBolumu && !mf.hizli && !oyun.elektrik)
                {
                    // Karanlıkta masasında olmayan stajyer: mesai orada biter (online: ayakta kalan biri bile yeter)
                    soz = Seslen("Karanlıkta ayakta ne arıyorsun sen?! Bu mesai burada biter!", mf.hedef);
                    Hud.Altyazi(soz, "MÜFETTİŞ", 3); Konusma.Konus(soz, 0.95f);
                    oyun.karanliktaYakalandi = true;
                    Zamanla(() => { if (oyun.durum == "oyun") OyunBitti(false, "mesai"); }, 1.5f);
                }
                else if (OturmaBolumu && !mf.hizli)
                {
                    // Işıklar açık: kötü niyet sayılmaz ama masasında değil, bir şüphe
                    MufettisYakaladi(Seslen(soz, mf.hedef), 1, mf.hedef);
                    mf.yakaladi = false;   // ziyaretin geri kalanında sabotajı yine görsün
                }
                else
                {
                    Hud.Altyazi(soz, "MÜFETTİŞ", 3);
                    Konusma.Konus(soz, 0.95f);
                }
            }
            if (mf.faz != "iceride") return;

            int hi = ajanlar.FindIndex(a => a.id == mf.hedef);
            // Takip ettiği oyuncu gitti (ofisten çıktı): oturmasız bölümde en yakındakine döner
            if (hi < 0 && mf.mod == "takip" && !OturmaBolumu && ajanlar.Count > 0)
            {
                mf.hedef = ajanlar.OrderBy(a => (a.ayak - mf.konum).sqrMagnitude).First().id;
                hi = ajanlar.FindIndex(a => a.id == mf.hedef);
            }
            bool hedefVar = hi >= 0;
            var hedef = hedefVar ? ajanlar[hi] : default;
            if (OturmaBolumu && mf.mod != "cikis" && !mf.hizli)
            {
                if (!hedefVar || hedef.otur)
                {
                    ulong baska = AyaktakiHedef(ajanlar, mf.konum);
                    if (baska != AgOlay.HERKES)
                    {
                        // Peşindeki oturdu ama ayakta başkası var: sıra onda
                        mf.hedef = baska; mf.soru = 2; mf.plan = 0;
                        hi = ajanlar.FindIndex(a => a.id == baska); hedefVar = true; hedef = ajanlar[hi];
                        string s = Seslen(Sec(new[] { "Sen de mi ayaktasın?", "Sıra sende. Neden masanda değilsin?", "Bir bu eksikti. Gel bakalım." }), baska);
                        Hud.Altyazi(s, "MÜFETTİŞ", 3); Konusma.Konus(s, 0.95f);
                    }
                    else
                    {
                        // Peşindeyken masaya oturdun (herkes oturdu): biraz söylenip kısa yoldan çıkar
                        mf.hizli = true; mf.mod = "rota"; mf.adim = 1; mf.kalan = mf.t + 4; mf.rota.Clear();
                        string s = Sec(new[] { "Hıh. Otur bakalım, çalış.", "İşte böyle. Masandan kalkma.", "Neyse... gözüm üstünde." });
                        Hud.Altyazi(s, "MÜFETTİŞ", 3); Konusma.Konus(s, 0.95f);
                    }
                }
                else if ((mf.soru -= dt) <= 0 && (hedef.ayak - mf.konum).sqrMagnitude < 36)
                {
                    // Hesap sorar
                    mf.soru = Random.Range(6f, 9f);
                    string s = Seslen(Sec(new[] { "Ne yapıyorsun bakalım? Anlat.", "Hisse neden bu kadar oynak, fikrin var mı?", "Kartını göster. Hangi departman?",
                        "Rapora 'masasında değildi' yazayım mı?", "Bir de şu dosyaları açıkla bana.", "Peşindeyim, haberin olsun." }), mf.hedef);
                    Hud.Altyazi(s, "MÜFETTİŞ", 3); Konusma.Konus(s, 0.95f);
                }
            }
            // Ne zaman çıkar: fenerliyse elektrik gelince (oturana kısa bakıp karanlıkta da çıkar), değilse süresi dolunca
            if (mf.mod != "cikis" && (mf.fener && !mf.hizli ? oyun.elektrik : mf.t > mf.kalan)) MufettisCikisa();
            if (mf.mod == "takip")
            {
                mf.plan -= dt;
                if (mf.plan <= 0 && hedefVar) { mf.plan = 1.5f; RotaKur(EnYakinDugum(hedef.ayak)); }
            }
            else if (mf.mod == "rota" && mf.rota.Count == 0)
            {
                if (mf.adim-- <= 0) MufettisCikisa();
                else
                {
                    // Geldiği yöne dönmeden rastgele bir komşu (çıkmaz sokaksa geri döner)
                    var k = Komsular(mf.dugum).Where(n => n != mf.onceki).ToList();
                    if (k.Count == 0) k = Komsular(mf.dugum).ToList();
                    if (k.Count > 0) mf.rota.Add(k[Random.Range(0, k.Count)]);
                }
            }

            // Yürüyüş: rapor için çıkarken koşar
            float hiz = A.devriyeHiz * (mf.mod == "cikis" && mf.yakaladi ? 1.7f : 1f);
            var yon = devriyeMufettis.forward;
            if (mf.rota.Count > 0)
            {
                var fark = Dugum(mf.rota[0]) - mf.konum;
                float d = fark.magnitude;
                if (d > 0.01f) yon = fark / d;
                if (d <= hiz * dt) { mf.konum = Dugum(mf.rota[0]); mf.onceki = mf.dugum; mf.dugum = mf.rota[0]; mf.rota.RemoveAt(0); }
                else mf.konum += yon * hiz * dt;
            }
            else if (mf.mod == "cikis" && mf.dugum == 0)
            {
                mf.faz = "yok"; mf.mod = ""; mf.fener = false;
                mf.sonraki = oyun.gecen + Rnd(A.mufettisAralik);
                devriyeMufettis.gameObject.SetActive(false);
                return;
            }
            else if (mf.mod == "takip" && hedefVar)
            {
                // Hedefin yanındaki düğümde: arada engel yoksa yaklaşır, 1,4 m'de durup bakar
                var fark = hedef.ayak - mf.konum; fark.y = 0;
                float d = fark.magnitude;
                if (d > 0.01f) yon = fark / d;
                if (d > 1.4f && d < 4f && !Physics.Raycast(mf.konum + Vector3.up * 0.5f, yon, d - 0.3f, ISIN_MASKESI, QueryTriggerInteraction.Ignore))
                    mf.konum += yon * hiz * 0.8f * dt;
            }
            devriyeMufettis.gameObject.SetActive(true);
            devriyeMufettis.SetPositionAndRotation(mf.konum, Quaternion.Slerp(devriyeMufettis.rotation, Quaternion.LookRotation(yon), 1 - Mathf.Exp(-dt * 10)));
            if (mufettisFeneri != null) mufettisFeneri.SetActive(mf.fener);

            // Görüş (her oyuncu için): koni içinde, menzilde ve arada duvar/cam yoksa. Fenerle dar ve kısa.
            var goz = mf.konum + Vector3.up * 1.6f;
            float menzil = mf.fener ? 6f : A.devriyeGorus, aci = mf.fener ? 28f : A.devriyeAci;
            foreach (var a in ajanlar)
            {
                var bak = a.goz - goz;
                float mesafe = bak.magnitude;
                if (mesafe < 0.01f || mesafe >= menzil || Vector3.Angle(devriyeMufettis.forward, new Vector3(bak.x, 0, bak.z)) >= aci) continue;
                if (!Physics.Raycast(goz, bak / mesafe, mesafe - 0.3f, ISIN_MASKESI, QueryTriggerInteraction.Ignore)) mf.gorulenler.Add(a.id);
            }
            mf.goruyor = mf.gorulenler.Contains(Ag.BenimId);
            if (!mf.yakaladi && mf.mod != "cikis")
                foreach (var a in ajanlar)
                {
                    if (!mf.gorulenler.Contains(a.id)) continue;
                    if (oyun.gecen - a.sabotaj < 1.5f) { SabotajGoruldu("Gördüm seni! Bunu rapora yazıyorum!", a.id); break; }
                    if (a.kacak) { MufettisYakaladi(Seslen("O elindeki ne öyle?!", a.id), 1, a.id); break; }
                }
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

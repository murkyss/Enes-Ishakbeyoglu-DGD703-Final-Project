using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Durum aynası (yol haritası 3. adım): borsa simülasyonu yalnız kurucuda döner; kurucu saniyede 15 kez oyun durumunu
    /// (fiyat, hız, alarm, sayaçlar, elektrik, kurallar, müfettiş, bilgisayarlar, raflar, istatistikler, grafik geçmişi)
    /// istemcilere yollar. İstemci kendi simülasyonunu çalıştırmaz; iki ayna arasında fiyatı ve sayaçları kendisi ilerletir
    /// ki ekran akıcı kalsın, ayna gelince kurucunun değerine oturur. Oyuncuya özel olanlar (konum, elde tutulan, fener,
    /// oturma) aynada yok. Oyun sonu ayrı ve güvenilir bir mesajla, son durumla birlikte gelir: herkes aynı gazeteyi açar.
    /// </summary>
    public partial class Game
    {
        const string MSJ_AYNA = "bp.ayna", MSJ_BITTI = "bp.bitti";
        const int GECMIS_PAKET = 10;   // aynada geçmişin son kaç noktası (kayıp paketleri karşılar)

        /// <summary>Online istemci: simülasyon kurucuda, burada yalnızca ayna.</summary>
        bool AgIstemci => agVardiya && !NetSession.Kurucu;
        float mufYaw;
        bool aynaGeldi;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AgAynaMesajlari()
        {
            NetSession.Dinle(MSJ_AYNA, (g, r) => { if (O != null && O.AgIstemci) O.AynaOku(r); });
            NetSession.Dinle(MSJ_BITTI, (g, r) =>
            {
                if (O == null || !O.AgIstemci) return;
                r.ReadValueSafe(out bool kazandi);
                r.ReadValueSafe(out string neden);
                if (O.AynaOku(r) && O.oyun.durum == "oyun") O.OyunBitti(kazandi, neden);
            });
        }

        // ===================== Yazma / okuma (tek fonksiyon, iki yön) =====================

        /// <summary>Aynı alan sırasıyla ya yazar ya okur: yazma ve okumanın sırası hiç kaymasın.</summary>
        struct SyncStream
        {
            public bool yaz;
            public FastBufferWriter w;
            public FastBufferReader r;
            public void F(ref float v) { if (yaz) w.WriteValueSafe(v); else r.ReadValueSafe(out v); }
            public void I(ref int v) { if (yaz) w.WriteValueSafe(v); else r.ReadValueSafe(out v); }
            public void B(ref bool v) { if (yaz) w.WriteValueSafe(v); else r.ReadValueSafe(out v); }
            public void S(ref string v) { if (yaz) w.WriteValueSafe(v ?? ""); else r.ReadValueSafe(out v); }
            public void V(ref Vector3 v) { if (yaz) w.WriteValueSafe(v); else r.ReadValueSafe(out v); }
            public void U(ref ulong v) { if (yaz) w.WriteValueSafe(v); else r.ReadValueSafe(out v); }
        }

        void Ayna(ref SyncStream a)
        {
            var o = oyun;
            a.F(ref o.gecen); a.F(ref o.fiyat); a.F(ref o.m); a.F(ref o.odul); a.F(ref o.surukleme); a.F(ref o.botlar);
            a.F(ref o.gFiyat); a.F(ref o.gHiz); a.F(ref o.tekFiyatT); a.F(ref o.durdurma); a.I(ref o.devreHak);
            a.B(ref o.alarm); a.F(ref o.alarmSayac); a.F(ref o.sinirT); a.B(ref o.telefonCaliyor); a.F(ref o.telefonBekle); a.B(ref o.alarmdaAcildi); a.F(ref o.hatKalan);
            a.F(ref o.terminalBekle); a.B(ref o.elektrik);
            a.I(ref o.kesintiSira); a.F(ref o.kesintiKalan); a.B(ref o.kesintiKesti);
            a.F(ref o.modemKopuk); a.F(ref o.modemBekle); a.F(ref o.modemSonraki); a.S(ref o.uyari);
            a.B(ref o.sikisik); a.I(ref o.tamir); a.I(ref o.supheler); a.F(ref o.tvAcik); a.F(ref o.damacanaSayac); a.F(ref o.odulSonraki);
            a.F(ref o.sallanti); a.F(ref o.flas); a.F(ref o.isikTitreme); a.F(ref o.sonSabotaj);
            a.B(ref o.karanlikGeldi);
            var s = o.ist;
            a.I(ref s.dosya); a.I(ref s.haber); a.I(ref s.damacana); a.I(ref s.alarm); a.I(ref s.telefon); a.I(ref s.devre); a.F(ref s.sari);

            int n = o.pc.Length; a.I(ref n);
            for (int i = 0; i < n; i++)
            {
                var p = i < o.pc.Length ? o.pc[i] : new PcState();
                a.F(ref p.bekle); a.F(ref p.zipla); a.I(ref p.yumruk); a.S(ref p.manset); a.B(ref p.mesgul);
            }
            n = o.raflar.Length; a.I(ref n);
            for (int i = 0; i < n; i++)
            {
                var r = i < o.raflar.Length ? o.raflar[i] : new ShelfState();
                a.F(ref r.bekle); a.F(ref r.kivilcim);
            }

            var mf = o.mufettis;
            if (a.yaz) mufYaw = devriyeMufettis != null ? devriyeMufettis.eulerAngles.y : 0;
            a.S(ref mf.faz); a.S(ref mf.mod); a.F(ref mf.t); a.V(ref mf.konum); a.F(ref mufYaw);
            a.B(ref mf.fener); a.B(ref mf.goruyor); a.B(ref mf.yakaladi); a.B(ref mf.hizli);
            // Kimi takip ediyor, kimleri görüyor (6. adım): istemci "SENİ GÖRÜYOR"u kendine göre çıkarır
            a.U(ref mf.hedef);
            int gn = mf.gorulenler.Count; a.I(ref gn);
            if (a.yaz) foreach (var g in mf.gorulenler) { ulong x = g; a.U(ref x); }
            else
            {
                mf.gorulenler.Clear();
                for (int i = 0; i < gn; i++) { ulong x = 0; a.U(ref x); mf.gorulenler.Add(x); }
                mf.goruyor = mf.gorulenler.Contains(NetSession.BenimId);
            }

            // Grafik geçmişi: yalnızca son noktalar; istemci eksik kalanları ekler
            int toplam = o.gecmisToplam; a.I(ref toplam);
            int k = Mathf.Min(GECMIS_PAKET, o.gecmis.Count); a.I(ref k);
            if (a.yaz) for (int i = o.gecmis.Count - k; i < o.gecmis.Count; i++) { float v = o.gecmis[i]; a.F(ref v); }
            else
            {
                var son = new float[k];
                for (int i = 0; i < k; i++) a.F(ref son[i]);
                GecmisBirlestir(toplam, son);
            }
        }

        void GecmisBirlestir(int toplam, float[] son)
        {
            var o = oyun;
            int eksik = toplam - o.gecmisToplam;
            if (eksik <= 0 || son.Length == 0) return;
            // Kayıp paket yüzünden aradaki noktalar gelmediyse ilk bilinen değerle doldur
            for (int i = 0; i < eksik - son.Length; i++) o.gecmis.Add(son[0]);
            for (int i = Mathf.Max(0, son.Length - eksik); i < son.Length; i++) o.gecmis.Add(son[i]);
            while (o.gecmis.Count > 130) o.gecmis.RemoveAt(0);
            o.gecmisToplam = toplam;
        }

        // ===================== Kurucu =====================

        void AynaYolla()
        {
            if (oyun.durum != "oyun") return;
            using var w = new FastBufferWriter(1024, Allocator.Temp, 16384);
            w.WriteValueSafe(NetSession.vardiyaNo);
            var a = new SyncStream { yaz = true, w = w };
            Ayna(ref a);
            NetSession.HerkeseYolla(MSJ_AYNA, w, NetworkDelivery.UnreliableSequenced);
        }

        void AgBittiYolla(bool kazandi, string neden)
        {
            using var w = new FastBufferWriter(1024, Allocator.Temp, 16384);
            w.WriteValueSafe(kazandi);
            w.WriteValueSafe(neden ?? "");
            w.WriteValueSafe(NetSession.vardiyaNo);
            var a = new SyncStream { yaz = true, w = w };
            Ayna(ref a);
            NetSession.HerkeseYolla(MSJ_BITTI, w, NetworkDelivery.ReliableFragmentedSequenced);
        }

        // ===================== İstemci =====================

        /// <summary>Kurucudan gelen aynayı uygular; vardiya numarası tutmazsa (eski vardiyadan kalma) atlar.</summary>
        bool AynaOku(FastBufferReader r)
        {
            r.ReadValueSafe(out int no);
            if (no != NetSession.vardiyaNo || oyun.durum != "oyun") return false;
            var a = new SyncStream { yaz = false, r = r };
            Ayna(ref a);
            aynaGeldi = true;
            return true;
        }

        /// <summary>İstemcinin her karesi: kendi hareketi, bakılan şey, ve iki ayna arası tahmin.</summary>
        void IstemciGuncelle(float dt, float t)
        {
            OyuncuGuncelle(dt, t);
            ParcaciklariGuncelle(dt);
            oyun.hedef = HedefBul();
            if (!aynaGeldi) return;
            var o = oyun;
            o.gecen += dt;
            // Telefonda borsa donuk (kurucuda da): fiyat, çöküş hızı ve devre kesici bekler
            if (o.hatKalan <= 0)
            {
                o.m *= Mathf.Exp(-Mathf.Log(2) / A.yarilanma * dt);
                o.odul *= Mathf.Exp(-dt * Mathf.Log(2) / 7f);
                if (o.durdurma > 0) o.durdurma -= dt;
                else
                {
                    o.fiyat = Mathf.Clamp(o.fiyat - o.Hiz(A) * dt, 0, 250);
                    if (!o.Tedbirli(1)) { o.gFiyat = o.fiyat; o.gHiz = o.Hiz(A); }
                }
            }
            if (o.alarm && o.durdurma <= 0 && o.hatKalan <= 0) o.alarmSayac = Mathf.Max(0, o.alarmSayac - dt);
            o.hatKalan = Mathf.Max(0, o.hatKalan - dt);
            o.terminalBekle = Mathf.Max(0, o.terminalBekle - dt);
            o.telefonBekle = Mathf.Max(0, o.telefonBekle - dt);
            o.tvAcik = Mathf.Max(0, o.tvAcik - dt);
            o.kesintiKalan = Mathf.Max(0, o.kesintiKalan - dt);
            o.modemKopuk = Mathf.Max(0, o.modemKopuk - dt);
            o.flas = Mathf.Max(0, o.flas - dt * 2.5f);
            foreach (var p in o.pc) { p.bekle = Mathf.Max(0, p.bekle - dt); p.zipla = Mathf.Max(0, p.zipla - dt * 6); }
            foreach (var rf in o.raflar) { rf.bekle = Mathf.Max(0, rf.bekle - dt); rf.kivilcim = Mathf.Max(0, rf.kivilcim - dt); }
            o.mufettis.t += dt;

            // Döngü sesleri durumdan
            GameAudio.Siren(o.alarm && o.durdurma <= 0 && o.hatKalan <= 0);
            GameAudio.Zil(o.telefonCaliyor);
            GameAudio.Ugultu(o.elektrik);
            SurekliEfektler(dt);
            MufettisAynasi(dt);
        }

        /// <summary>İçerideki müfettiş: kurucunun bildirdiği yere yumuşakça yürür (yürüyüş animasyonu hareketten).</summary>
        void MufettisAynasi(float dt)
        {
            if (devriyeMufettis == null) return;
            var mf = oyun.mufettis;
            bool icerde = mf.faz == "iceride";
            if (devriyeMufettis.gameObject.activeSelf != icerde)
            {
                devriyeMufettis.gameObject.SetActive(icerde);
                if (icerde) devriyeMufettis.SetPositionAndRotation(mf.konum, Quaternion.Euler(0, mufYaw, 0));
            }
            if (mufettisFeneri != null && mufettisFeneri.activeSelf != (icerde && mf.fener)) mufettisFeneri.SetActive(icerde && mf.fener);
            if (!icerde) return;
            float y = 1 - Mathf.Exp(-dt * 12);
            var p = (mf.konum - devriyeMufettis.position).sqrMagnitude > 9 ? mf.konum : Vector3.Lerp(devriyeMufettis.position, mf.konum, y);
            devriyeMufettis.SetPositionAndRotation(p, Quaternion.Slerp(devriyeMufettis.rotation, Quaternion.Euler(0, mufYaw, 0), y));
        }
    }
}

using System;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bilgisayarda sahte haber minigame'i ve kırmızı hattaki yatırımcı aramaları (MiniGame.cs).
    ///
    /// Bilgisayar: E ile açılır, üç minigame'den biri rastgele gelir (daktilo, zamanlama, moderatör), bölüm ilerledikçe zorlaşır.
    /// Oynarken yürünmez, kamera monitöre döner; Esc bırakır. Sonucun kalitesi haberin etkisini belirler.
    /// Telefon: alarmda çalar, açınca bir yatırımcı arar; 1-2-3 ile cevap verilir. Doğru cevap arayana göre değişir.
    /// Hat açıkken Mali Polis sayacı durur, siren susar (kırmızı ışıklar sürer); 8 sn içinde cevap yoksa "Alo? Alo?".
    ///
    /// Online: kurucu karar verir (bilgisayar kimde, hat kimde, etkiler); minigame ve arama kartı yalnız oynayan oyuncunun
    /// bilgisayarında açılır, sonucu kurucuya döner. Tek oyunculuda aynı yol mesajsız işler.
    /// </summary>
    public partial class Game
    {
        const string MSJ_MINI = "bp.mini";
        // Kurucu → oyuncu
        const byte MINI_BASLA = 1, MINI_IPTAL = 2, CAGRI_BASLA = 3, CAGRI_KAPAT = 4;
        // Oyuncu → kurucu
        const byte MINI_SONUC = 11, MINI_BIRAK = 12, CAGRI_CEVAP = 13;
        const byte CEVAPSIZ = 255;
        /// <summary>Bilgisayar bu kadar sn'den uzun kimde kalırsa (bağlantısı koptu, oyun kapandı) serbest kalır.</summary>
        const float MINI_AZAMI = 40f;

        // ---- Kurucuda: bilgisayarı kim kullanıyor, hat kimde ----
        readonly ulong[] pcKullanan = new ulong[8];
        readonly float[] pcSure = new float[8];
        readonly bool[] pcGoruldu = new bool[8];
        ulong hatSahibi;
        int hatArayan, hatCesit;

        // ---- Yerelde: bu bilgisayardaki oyuncunun açık minigame'i ve araması ----
        [NonSerialized] public MiniGame mini;
        [NonSerialized] public int miniPc = -1;
        float miniGiris;
        [NonSerialized] public int cagriArayan = -1;
        [NonSerialized] public Answer[] cagriSira;
        [NonSerialized] public int cagriCesit;
        [NonSerialized] public float cagriKalan;

        public bool MiniAcik => mini != null;
        public bool CagriAcik => cagriArayan >= 0;
        /// <summary>Oyuncu bilgisayarda yazıyor ya da telefonda: yürünmez, etrafa bakılmaz, başka şey kullanılmaz.</summary>
        public bool Mesgul => MiniAcik || CagriAcik;

        /// <summary>Minigame zorluğu: 1. bölümde 0, 4. bölümde 1.</summary>
        float MiniZorluk => Mathf.Clamp01((Bolum.no - 1) / 3f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ManipulasyonMesajlari()
        {
            NetSession.Dinle(MSJ_MINI, (g, r) =>
            {
                if (O == null || !O.agVardiya || O.oyun.durum != "oyun") return;
                r.ReadValueSafe(out byte tur);
                if (NetSession.Kurucu) O.KurucuMiniMesaji(g, tur, r);
                else O.OyuncuMiniMesaji(tur, r);
            });
        }

        // ===================== Mesaj yardımcıları =====================

        /// <summary>Kurucudan bir oyuncuya: kurucunun kendisiyse (ya da tek oyunculuysa) doğrudan çalışır.</summary>
        void OyuncuyaYolla(ulong kim, byte tur, Action<FastBufferWriter> yaz, Action yerel)
        {
            if (!agVardiya || kim == NetSession.BenimId) { NetEvents.Yerelde(yerel); return; }
            using var w = new FastBufferWriter(256, Allocator.Temp, 4096);
            w.WriteValueSafe(tur);
            yaz(w);
            NetSession.Yolla(kim, MSJ_MINI, w, NetworkDelivery.ReliableSequenced);
        }

        /// <summary>Oyuncudan kurucuya: kurucu ya da tek oyunculuysa doğrudan çalışır.</summary>
        void KurucuyaMini(byte tur, Action<FastBufferWriter> yaz, Action yerel)
        {
            if (!AgIstemci) { yerel(); return; }
            using var w = new FastBufferWriter(256, Allocator.Temp, 4096);
            w.WriteValueSafe(tur);
            yaz(w);
            NetSession.KurucuyaYolla(MSJ_MINI, w, NetworkDelivery.ReliableSequenced);
        }

        void KurucuMiniMesaji(ulong kim, byte tur, FastBufferReader r)
        {
            switch (tur)
            {
                case MINI_SONUC:
                    r.ReadValueSafe(out int k); r.ReadValueSafe(out float kalite); r.ReadValueSafe(out string manset);
                    PcSonuc(kim, k, kalite, manset);
                    break;
                case MINI_BIRAK:
                    r.ReadValueSafe(out int b);
                    PcBirak(kim, b);
                    break;
                case CAGRI_CEVAP:
                    r.ReadValueSafe(out byte c);
                    CevapUygula(kim, c == CEVAPSIZ ? (Answer?)null : (Answer)c);
                    break;
            }
        }

        void OyuncuMiniMesaji(byte tur, FastBufferReader r)
        {
            switch (tur)
            {
                case MINI_BASLA:
                    r.ReadValueSafe(out int k); r.ReadValueSafe(out byte mt); r.ReadValueSafe(out float z);
                    r.ReadValueSafe(out string manset); r.ReadValueSafe(out int tohum);
                    MiniAc(k, (MiniGameType)mt, z, manset, tohum);
                    break;
                case MINI_IPTAL:
                    r.ReadValueSafe(out int i); r.ReadValueSafe(out string neden);
                    MiniIptal(i, neden);
                    break;
                case CAGRI_BASLA:
                    r.ReadValueSafe(out int a); r.ReadValueSafe(out int cesit);
                    var sira = new Answer[3];
                    for (int j = 0; j < 3; j++) { r.ReadValueSafe(out byte s); sira[j] = (Answer)s; }
                    CagriAc(a, sira, cesit);
                    break;
                case CAGRI_KAPAT:
                    CagriKapatYerel();
                    break;
            }
        }

        // ===================== Bilgisayar (kurucu) =====================

        /// <summary>Bilgisayara oturma isteği (E / tık): kurucu uygunsa bilgisayarı oyuncuya verir, minigame onda açılır.</summary>
        void PcBasla(int k)
        {
            if (k < 0 || k >= oyun.pc.Length) return;
            var p = oyun.pc[k];
            ulong kim = Aktor;
            if (!oyun.elektrik) { Hud.Altyazi("Elektrik yok. Önce şartel.", "", 1.5f); return; }
            if (oyun.Tedbirli(2)) { Hud.Altyazi("SPK tedbiri: sahte haber kanalları kapalı.", "SPK", 1.5f); return; }
            if (p.bekle > 0) { Hud.Altyazi($"Haber zaten yayında. {Mathf.CeilToInt(p.bekle)} sn sonra yenisi.", "", 1.5f); return; }
            if (p.mesgul) { if (pcKullanan[k] != kim) Hud.Altyazi("Bu bilgisayarda başkası yazıyor!", "", 1.5f); return; }
            p.mesgul = true; pcKullanan[k] = kim; pcSure[k] = 0; pcGoruldu[k] = false;
            p.zipla = 1;
            SabotajKaydet();
            var tur = (MiniGameType)Random.Range(0, 3);
            float z = MiniZorluk;
            string manset = Sec(Bolum.pcMansetleri) ?? Bolum.IlkManset;
            int tohum = Random.Range(1, int.MaxValue);
            OyuncuyaYolla(kim, MINI_BASLA, w =>
            {
                w.WriteValueSafe(k); w.WriteValueSafe((byte)tur); w.WriteValueSafe(z); w.WriteValueSafe(manset); w.WriteValueSafe(tohum);
            }, () => MiniAc(k, tur, z, manset, tohum));
        }

        void PcSerbest(int k)
        {
            oyun.pc[k].mesgul = false;
            pcKullanan[k] = NetEvents.HERKES;
        }

        /// <summary>Oyuncu bilgisayarı bıraktı (Esc ya da telefon açtı): haber yok, bekleme yok.</summary>
        void PcBirak(ulong kim, int k)
        {
            if (k < 0 || k >= oyun.pc.Length || !oyun.pc[k].mesgul || pcKullanan[k] != kim) return;
            PcSerbest(k);
        }

        /// <summary>Minigame bitti: kalite haberin etkisini belirler; çok düşükse haber tutmaz.</summary>
        void PcSonuc(ulong kim, int k, float kalite, string manset)
        {
            if (k < 0 || k >= oyun.pc.Length || !oyun.pc[k].mesgul || pcKullanan[k] != kim) return;
            PcSerbest(k);
            NetEvents.Eylem(kim, () => HaberYayinla(k, Mathf.Clamp01(kalite), manset));
        }

        void HaberYayinla(int k, float kalite, string manset)
        {
            var p = oyun.pc[k];
            p.zipla = 1;
            SabotajKaydet();
            if (kalite < 0.15f)
            {
                GameAudio.Bip(330);
                Hud.Altyazi("Haber tutmadı: kimse inanmadı. Bir daha dene.", "", 2.5f);
                return;
            }
            p.yumruk = 0;
            p.bekle = A.haberBekleme;
            p.manset = string.IsNullOrEmpty(manset) ? Sec(Bolum.pcMansetleri) : manset.Length > 40 ? manset.Substring(0, 40) : manset;
            oyun.ist.haber++;
            Sabotaj(A.etkiHaber * Mathf.Lerp(0.5f, 1.3f, kalite), kalite >= 0.85f ? "SAHTE HABER VİRAL OLDU" : "SAHTE HABER YAYILDI");
            GameAudio.Bip(660); Zamanla(() => GameAudio.Bip(990), 0.12f);
            Hud.Altyazi(Sec(Bolum.haberSatirlari), "", 3);
        }

        /// <summary>Her kare (kurucu / tek oyunculu): bilgisayardakiler müfettişe görünür mü, elektrik gitti mi; hat süresi.</summary>
        void ManipulasyonGuncelle(float dt)
        {
            for (int k = 0; k < oyun.pc.Length; k++)
            {
                var p = oyun.pc[k];
                if (!p.mesgul) continue;
                ulong kim = pcKullanan[k];
                pcSure[k] += dt;
                string neden = !oyun.elektrik ? "Elektrik gitti, bilgisayar kapandı!" : oyun.Tedbirli(2) ? "SPK tedbiri: sahte haber kanalları kapandı." : pcSure[k] > MINI_AZAMI ? "" : null;
                if (neden != null)
                {
                    PcSerbest(k);
                    int kk = k;
                    OyuncuyaYolla(kim, MINI_IPTAL, w => { w.WriteValueSafe(kk); w.WriteValueSafe(neden); }, () => MiniIptal(kk, neden));
                    continue;
                }
                NetEvents.Eylem(kim, SabotajKaydet);   // yazan oyuncu devriyedeki müfettişe suçüstü sayılır
                if (!pcGoruldu[k] && MufettisGoruyor(kim) && !oyun.mufettis.yakaladi)
                {
                    pcGoruldu[k] = true;
                    NetEvents.Eylem(kim, () => SabotajGoruldu("Bilgisayarda ne yazıyorsun sen?!", kim));
                }
            }
            if (oyun.hatKalan > 0)
            {
                oyun.hatKalan -= dt;
                if (oyun.hatKalan <= 0) { oyun.hatKalan = 0.001f; CevapUygula(hatSahibi, null); }
            }
        }

        // ===================== Kırmızı hat (kurucu) =====================

        void TelefonAc()
        {
            if (!oyun.telefonCaliyor)
            {
                if (oyun.hatKalan > 0) return;   // başkası konuşuyor
                Hud.Altyazi(oyun.telefonBekle > 0 ? $"Hat sessiz. Yatırımcılar {Mathf.CeilToInt(oyun.telefonBekle)} sn sonra yine arayabilir." : "Telefon çalmıyor. Yatırımcılar alarm anında arar.", "", 2);
                return;
            }
            oyun.telefonCaliyor = false;
            oyun.alarmdaAcildi = true;
            oyun.telefonBekle = A.telefonBekleme * Shop.TelefonCarpan;   // kırmızı hat: 30 sn
            oyun.ist.telefon++;
            oyun.hatKalan = InvestorHotline.SURE;
            hatSahibi = Aktor;
            hatArayan = Random.Range(0, InvestorHotline.ARAYANLAR.Length);
            hatCesit = Random.Range(0, 1000);
            var sira = new[] { Answer.Sakinlestir, Answer.Pompala, Answer.Dolandir }.OrderBy(_ => Random.value).ToArray();
            GameAudio.Ahize();
            GameAudio.Siren(false);
            int a = hatArayan, c = hatCesit;
            OyuncuyaYolla(hatSahibi, CAGRI_BASLA, w =>
            {
                w.WriteValueSafe(a); w.WriteValueSafe(c);
                foreach (var s in sira) w.WriteValueSafe((byte)s);
            }, () => CagriAc(a, sira, c));
        }

        /// <summary>Cevap (null: süre doldu) çöküşü ne kadar yavaşlatır: iyi cevap çok, orta bugünkü kadar, kötü tersine.</summary>
        void CevapUygula(ulong kim, Answer? c)
        {
            if (oyun.hatKalan <= 0 || kim != hatSahibi) return;
            oyun.hatKalan = 0;
            int derece = InvestorHotline.Derece(hatArayan, c);
            NetEvents.Eylem(kim, () =>
            {
                string soz = c == null ? "Alo? Alo?.. Hat koptu." : InvestorHotline.CevapMetni(c.Value, hatCesit);
                Hud.Altyazi(soz, "SEN", 3);
                if (c != null) Speech.Konus(soz, 1.3f);
                switch (derece)
                {
                    case 2: if (oyun.m > 0) oyun.m *= 0.15f; Hud.Bildir("✔ YATIRIMCI İKNA OLDU"); break;
                    case 1: if (oyun.m > 0) oyun.m *= A.telefonCarpan; Hud.Bildir("✔ YATIRIMCI SAKİNLEŞTİ"); break;
                    case 0: oyun.m += 0.35f; Hud.Bildir("✖ YATIRIMCI PANİKLEDİ: SATIYOR!", true); GameAudio.Bip(330); break;
                    default: if (oyun.m > 0) oyun.m *= 0.6f; Hud.Bildir("… HAT KESİLDİ"); break;
                }
            });
            OyuncuyaYolla(kim, CAGRI_KAPAT, w => { }, CagriKapatYerel);
        }

        // ===================== Yerel (bu bilgisayardaki oyuncu) =====================

        void MiniAc(int k, MiniGameType tur, float zorluk, string manset, int tohum)
        {
            if (oyun.durum != "oyun" || CagriAcik) { KurucuyaMini(MINI_BIRAK, w => w.WriteValueSafe(k), () => PcBirak(NetSession.BenimId, k)); return; }
            mini = MiniGame.Yeni(tur, zorluk, manset, tohum);
            miniPc = k;
            miniGiris = 0.25f;   // E'ye basılan karenin harfi daktiloya düşmesin
            oyuncuHiz = Vector3.zero;
        }

        void MiniIptal(int k, string neden)
        {
            if (mini == null || miniPc != k) return;
            mini = null; miniPc = -1;
            if (!string.IsNullOrEmpty(neden)) NetEvents.Yerelde(() => Hud.Altyazi(neden, "", 2.5f));
        }

        /// <summary>Esc: bilgisayardan kalk (haber yok).</summary>
        void MiniBirak()
        {
            if (mini == null) return;
            int k = miniPc;
            mini = null; miniPc = -1;
            KurucuyaMini(MINI_BIRAK, w => w.WriteValueSafe(k), () => PcBirak(NetSession.BenimId, k));
        }

        void MiniBitti(int k, MiniGame m)
        {
            if (m.sonuc != "" && m.kalite < 0.15f) NetEvents.Yerelde(() => Hud.Altyazi(char.ToUpper(m.sonuc[0]) + m.sonuc.Substring(1) + ".", "", 2));
            float kalite = m.kalite;
            string manset = m.manset ?? "";
            KurucuyaMini(MINI_SONUC, w => { w.WriteValueSafe(k); w.WriteValueSafe(kalite); w.WriteValueSafe(manset); },
                () => PcSonuc(NetSession.BenimId, k, kalite, manset));
        }

        void CagriAc(int arayan, Answer[] sira, int cesit)
        {
            if (MiniAcik) MiniBirak();
            cagriArayan = Mathf.Clamp(arayan, 0, InvestorHotline.ARAYANLAR.Length - 1);
            cagriSira = sira;
            cagriCesit = cesit;
            cagriKalan = InvestorHotline.SURE;
            oyuncuHiz = Vector3.zero;
        }

        void CagriKapatYerel()
        {
            bool acikti = cagriArayan >= 0;
            cagriArayan = -1;
            // Kart kapanınca imleç yeniden kilitlenir (etrafa bakmaya dönülür)
            if (acikti && !testModu && oyun.durum == "oyun" && !yerelMenu && Hud.Ekran == "oyun") { Kilitle(); kilitliydi = false; }
        }

        /// <summary>Kartta i. (0-2) cevap seçildi.</summary>
        void CevapVer(int i)
        {
            if (!CagriAcik || i < 0 || i >= cagriSira.Length) return;
            var c = cagriSira[i];
            CagriKapatYerel();
            KurucuyaMini(CAGRI_CEVAP, w => w.WriteValueSafe((byte)c), () => CevapUygula(NetSession.BenimId, c));
        }

        static int Rakam()
        {
            for (int i = 1; i <= 5; i++)
                if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i)) return i;
            return -1;
        }

        /// <summary>Her kare (herkes): açık minigame'i ve arama kartını yürütür. Girdi yalnız oyun ekranındayken okunur.</summary>
        void ManipulasyonKare(float dt)
        {
            if (oyun.durum == "duraklat") return;   // molada beklerler, dönünce kaldığı yerden
            if (oyun.durum != "oyun") { if (mini != null || CagriAcik) { mini = null; miniPc = -1; CagriKapatYerel(); } return; }
            bool girdi = !testModu && !yerelMenu && Hud.Ekran == "oyun" && dt > 0;
            if (mini != null)
            {
                miniGiris -= dt;
                var g = new MiniGameInput { harfler = "", rakam = -1 };
                if (girdi && miniGiris <= 0)
                {
                    g.harfler = Input.inputString;
                    g.bas = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0);
                    g.rakam = Rakam();
                }
                MiniAdim(dt, g);
                if (mini != null) MonitoreBak(dt);
            }
            if (CagriAcik)
            {
                cagriKalan -= dt;
                int r = girdi ? Rakam() : -1;
                // Fare: kart açıkken imleç serbest kalır, cevabın üstüne tıklanır
                if (girdi && Cursor.lockState != CursorLockMode.None) Birak_Kilit();
                if (girdi && r < 0 && Input.GetMouseButtonDown(0)) r = Hud.CagriSecenegi(Input.mousePosition) + 1;
                if (r >= 1 && r <= 3) CevapVer(r - 1);
                else if (cagriKalan < -2f) CagriKapatYerel();   // kurucudan kapanış gelmediyse
            }
        }

        /// <summary>Minigame'i bir adım yürütür; tuş sesleri ve klavyenin zıplaması yalnız burada.</summary>
        void MiniAdim(float dt, MiniGameInput g)
        {
            var m = mini;
            int sira = m is Typewriter d0 ? d0.sira : 0, hata = m is Typewriter d1 ? d1.hata : 0;
            float puanSay = m is Timing z0 ? z0.puan.Count(x => x >= 0) : 0;
            float oran = m is Moderator md0 ? md0.Oran : 0;
            m.Guncelle(dt, g);
            NetEvents.Yerelde(() =>
            {
                if (m is Typewriter d && d.sira > sira)
                {
                    GameAudio.Yumruk();
                    if (miniPc >= 0 && miniPc < oyun.pc.Length) oyun.pc[miniPc].zipla = 1;
                    if (d.hata > hata) GameAudio.Bip(330);
                }
                if (m is Timing z && z.puan.Count(x => x >= 0) > puanSay) GameAudio.Bip(z.puan[z.tur_] > 0 ? 990 : 330);
                if (m is Moderator md && md.Oran > oran) GameAudio.Bip(660);
            });
            if (m.bitti)
            {
                int k = miniPc;
                mini = null; miniPc = -1;
                MiniBitti(k, m);
            }
        }

        /// <summary>Bilgisayardayken kamera yavaşça monitöre döner.</summary>
        void MonitoreBak(float dt)
        {
            var ek = ekranlar.FirstOrDefault(e => e.ad == "pc" + miniPc).renderer;
            if (ek == null) return;
            var d = ek.bounds.center - kamGoz;
            if (d.sqrMagnitude > 9 || d.sqrMagnitude < 0.01f) return;
            float hy = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            float hp = Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
            float y = 1 - Mathf.Exp(-dt * 8);
            yaw = Mathf.LerpAngle(yaw, hy, y);
            pitch = Mathf.Lerp(pitch, hp, y);
        }

        // ===================== Otomatik test (Game.Test.cs çağırır) =====================

        /// <summary>Üç minigame (bilgisayarlarda, ekran görüntüsüyle), daktilo kuralları ve kırmızı hat.</summary>
        System.Collections.IEnumerator ManipulasyonTesti()
        {
            // ---- Saf kurallar: Türkçe harf, yazım hatası, hata sınırı ----
            var d = (Typewriter)MiniGame.Yeni(MiniGameType.Daktilo, 0, "CEO KAÇTI!!!", 1);
            foreach (char c in "CEOKACTI") d.Guncelle(0.05f, new MiniGameInput { harfler = c.ToString(), rakam = -1 });
            Not($"daktilo: 'C' ile 'Ç' kabul bitti={d.bitti} hata={d.hata} kalite={ScreenDisplays.F2(d.kalite)} manset={d.manset}");
            if (!d.bitti || d.hata != 0 || d.kalite < 0.8f) testHata++;
            d = (Typewriter)MiniGame.Yeni(MiniGameType.Daktilo, 0, "CEO KAÇTI!!!", 1);
            foreach (char c in "CEOKACTU") d.Guncelle(0.05f, new MiniGameInput { harfler = c.ToString(), rakam = -1 });
            Not($"daktilo yazım hatası: manset={d.manset} kalite={ScreenDisplays.F2(d.kalite)}");
            if (!d.bitti || d.manset != "CEO KAÇTU!!!" || d.kalite > 0.8f || d.kalite < 0.5f) testHata++;
            d = (Typewriter)MiniGame.Yeni(MiniGameType.Daktilo, 1, "BİLANÇO SAHTE", 1);
            foreach (char c in "XXXX") d.Guncelle(0.05f, new MiniGameInput { harfler = c.ToString(), rakam = -1 });
            Not($"daktilo hata sınırı (zor: {d.hataSiniri}): bitti={d.bitti} kalite={ScreenDisplays.F2(d.kalite)} sonuc={d.sonuc}");
            if (!d.bitti || d.kalite > 0) testHata++;
            var bos = MiniGame.Yeni(MiniGameType.Moderator, 0, "CEO KAÇTI!!!", 5);
            for (int i = 0; i < 400 && !bos.bitti; i++) bos.Guncelle(0.05f, new MiniGameInput { harfler = "", rakam = -1 });
            Not($"moderatör hiç yapıştırmazsan: kalite={ScreenDisplays.F2(bos.kalite)}");
            if (bos.kalite > 0.15f) testHata++;

            // ---- Bilgisayarlarda: her biri bir minigame, iyi oynanınca haber yayılır ----
            OyunuBaslat();
            float m0 = oyun.m;
            var turler = new[] { MiniGameType.Daktilo, MiniGameType.Zamanlama, MiniGameType.Moderator };
            for (int k = 0; k < turler.Length && k < oyun.pc.Length; k++)
            {
                int haber = oyun.ist.haber;
                PcBasla(k);
                bool acildi = mini != null && oyun.pc[k].mesgul;
                // Rastgele gelen türü test için sabitle (aynı bilgisayar, aynı akış)
                mini = MiniGame.Yeni(turler[k], MiniZorluk, Bolum.IlkManset, 7 + k);
                yield return Bekle(0.3f);
                var m = mini;
                if (m is Typewriter dk)
                {
                    for (int i = 0; i < dk.harfler.Count / 2; i++) TestMiniGirdi(0.05f, dk.metin[dk.harfler[i]].ToString());
                    TestMiniGirdi(0.05f, "Q");   // bir yazım hatası
                    yield return Bekle(0.2f);
                    yield return Foto("05a_mini_daktilo");
                    while (mini == m && dk.Siradaki >= 0) TestMiniGirdi(0.05f, dk.metin[dk.Siradaki].ToString());
                }
                else if (m is Timing z)
                {
                    yield return Foto("05b_mini_zamanlama");
                    for (int i = 0; i < 2000 && mini == m; i++)
                        TestMiniGirdi(0.01f, bas: z.bekle <= 0 && Mathf.Abs(z.imlec - z.bolge) < z.genislik * 0.15f);
                }
                else if (m is Moderator md)
                {
                    for (int i = 0; i < 30; i++) TestMiniGirdi(0.05f);
                    yield return Bekle(0.1f);
                    yield return Foto("05c_mini_moderator");
                    for (int i = 0; i < 2000 && mini == m; i++)
                    {
                        int sil = System.Array.IndexOf(md.canli, false);
                        TestMiniGirdi(0.05f, rakam: sil >= 0 && i % 3 == 0 ? sil + 1 : -1);
                    }
                }
                yield return Bekle(0.2f);
                Not($"bilgisayar {k} ({turler[k]}): açıldı={acildi} kalite={ScreenDisplays.F2(m.kalite)} haber {haber}->{oyun.ist.haber} manset={oyun.pc[k].manset} serbest={!oyun.pc[k].mesgul} bekleme={ScreenDisplays.F1(oyun.pc[k].bekle)}");
                if (!acildi || oyun.ist.haber != haber + 1 || oyun.pc[k].mesgul || oyun.pc[k].bekle <= 0 || m.kalite < 0.5f) testHata++;
                if (k == 0) yield return Foto("05d_haber_yayildi");
            }
            Not($"üç haberden sonra çöküş hızı: m {ScreenDisplays.F2(m0)} -> {ScreenDisplays.F2(oyun.m)}");

            // Esc ile kalkmak: bilgisayar serbest, haber yok, bekleme yok
            OyunuBaslat();
            PcBasla(0);
            bool acik = mini != null;
            MiniBirak();
            Not($"esc ile kalk: açıktı={acik} serbest={!oyun.pc[0].mesgul} bekleme={ScreenDisplays.F1(oyun.pc[0].bekle)} haber={oyun.ist.haber}");
            if (!acik || oyun.pc[0].mesgul || oyun.pc[0].bekle > 0 || oyun.ist.haber != 0) testHata++;
            // Elektrik gidince minigame kapanır
            PcBasla(1);
            ElektrikKes();
            yield return Bekle(0.3f);
            Not($"elektrik gidince: minigame kapandı={mini == null} serbest={!oyun.pc[1].mesgul}");
            if (mini != null || oyun.pc[1].mesgul) testHata++;

            // ---- Kırmızı hat ----
            OyunuBaslat(); oyun.devreHak = 0;
            oyun.m = 3.2f; oyun.sinirT = A.sinirUyari;   // uyarıyı atla: doğrudan alarm
            yield return Bekle(1f);
            TelefonAc();
            float sayac = oyun.alarmSayac, fiyatOnce = oyun.fiyat, mOnceHat = oyun.m;
            yield return Bekle(1.2f);
            // Telefondayken borsa donar: fiyat ve çöküş hızı değişmez
            Not($"telefonda borsa dondu: fiyat {ScreenDisplays.F2(fiyatOnce)} -> {ScreenDisplays.F2(oyun.fiyat)} m {ScreenDisplays.F2(mOnceHat)} -> {ScreenDisplays.F2(oyun.m)}");
            if (!Mathf.Approximately(fiyatOnce, oyun.fiyat) || !Mathf.Approximately(mOnceHat, oyun.m)) testHata++;
            Not($"telefon: kart açık={CagriAcik} arayan={(CagriAcik ? InvestorHotline.ARAYANLAR[cagriArayan].kim : "-")} hat={ScreenDisplays.F1(oyun.hatKalan)} polis sayacı durdu={Mathf.Approximately(sayac, oyun.alarmSayac)} alarm={oyun.alarm}");
            if (!CagriAcik || !Mathf.Approximately(sayac, oyun.alarmSayac) || oyun.hatKalan <= 0) testHata++;
            // Fareyle seçim: her cevabın ortası o cevabı, kartın dışı hiçbirini vermez
            Canvas.ForceUpdateCanvases();
            bool fare = true;
            for (int i = 0; i < 3; i++) fare &= Hud.CagriSecenegi(Hud.CagriSecenekNoktasi(i)) == i;
            fare &= Hud.CagriSecenegi(new Vector2(5, 5)) == -1;
            Not($"telefon kartı fareyle: üç cevap doğru bulundu, kart dışı boş={fare}");
            if (!fare) testHata++;
            Hud.TestFare = Hud.CagriSecenekNoktasi(1);
            yield return null;   // vurgu bir sonraki karede çizilir
            yield return Foto("06a_telefon_karti");
            Hud.TestFare = null;
            float mOnce = oyun.m;
            TestCevap(iyi: true);
            yield return Bekle(0.1f);
            Not($"iyi cevap: m {ScreenDisplays.F2(mOnce)} -> {ScreenDisplays.F2(oyun.m)} kart kapandı={!CagriAcik} hat={ScreenDisplays.F1(oyun.hatKalan)} telefon sayısı={oyun.ist.telefon}");
            if (CagriAcik || oyun.hatKalan > 0 || oyun.m > mOnce * 0.2f || oyun.ist.telefon != 1) testHata++;
            yield return Bekle(0.3f);
            Not($"cevaptan sonra polis sayacı yeniden işliyor: {ScreenDisplays.F2(sayac)} -> {ScreenDisplays.F2(oyun.alarmSayac)}");
            if (oyun.alarm && oyun.alarmSayac >= sayac) testHata++;

            // Kötü cevap çöküşü hızlandırır; cevapsız kalırsa hat kopar
            OyunuBaslat(); oyun.devreHak = 0; oyun.m = 3.2f; oyun.sinirT = A.sinirUyari;
            yield return Bekle(1f);
            TelefonAc();
            mOnce = oyun.m;
            int kotu = System.Array.IndexOf(cagriSira, InvestorHotline.ARAYANLAR[cagriArayan].kotu);
            TestCevap(kotu);
            Not($"kötü cevap: m {ScreenDisplays.F2(mOnce)} -> {ScreenDisplays.F2(oyun.m)}");
            if (oyun.m <= mOnce) testHata++;
            OyunuBaslat(); oyun.devreHak = 0; oyun.m = 3.2f; oyun.sinirT = A.sinirUyari;
            yield return Bekle(1f);
            TelefonAc();
            oyun.hatKalan = 0.05f;
            mOnce = oyun.m;
            yield return Bekle(0.3f);
            Not($"cevapsız: kart kapandı={!CagriAcik} m {ScreenDisplays.F2(mOnce)} -> {ScreenDisplays.F2(oyun.m)}");
            if (CagriAcik || oyun.m > mOnce * 0.75f) testHata++;
            oyun.m = 0.5f;
            yield return Bekle(0.3f);
        }

        // ===================== Test yardımcıları =====================

        /// <summary>Test: bilgisayarı aç (istemcide istek kurucuya gider).</summary>
        public bool TestPcAc(int no = 0) => TestEylem(InteractableType.Bilgisayar, no);
        /// <summary>Test: açık minigame'i bu kaliteyle bitir.</summary>
        public bool TestMiniBitir(float kalite, string manset = null)
        {
            if (mini == null) return false;
            var m = mini; int k = miniPc;
            mini = null; miniPc = -1;
            m.kalite = kalite; m.manset = manset ?? m.manset;
            MiniBitti(k, m);
            return true;
        }
        /// <summary>Test: açık minigame'e bir karelik girdi ver.</summary>
        public void TestMiniGirdi(float dt, string harfler = "", bool bas = false, int rakam = -1)
        {
            if (mini != null) MiniAdim(dt, new MiniGameInput { harfler = harfler, bas = bas, rakam = rakam });
        }
        /// <summary>Test: telefondaki aramaya i. cevabı (0-2) ver; iyi: arayanın beklediği cevabı ver.</summary>
        public bool TestCevap(int i = -1, bool iyi = false)
        {
            if (!CagriAcik) return false;
            if (iyi) i = Array.IndexOf(cagriSira, InvestorHotline.ARAYANLAR[cagriArayan].iyi);
            CevapVer(i);
            return true;
        }
    }
}

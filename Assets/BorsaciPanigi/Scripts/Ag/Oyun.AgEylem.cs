using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Eylem istekleri (yol haritası 4. adım): online istemci bir makineyi kullanınca (bilgisayar minigame'i, kırmızı telefon,
    /// terminalden geri alım, sunucu tekmesi, şartel, modem fişi, anahtarla öğütücü tamiri) kurucuya istek yollar; kurucu
    /// kendi simülasyonunda uygular, sonucu durum aynası ve olaylarla herkese döner. Cevap altyazıları ("Elektrik yok...")
    /// yalnız isteyen oyuncuya gider (AgOlay.Eylem). Oturma yerel kalır. Dosya ve damacana eşyalarla birlikte 5. adımda.
    /// </summary>
    public partial class Oyun
    {
        const string MSJ_EYLEM = "bp.eylem";
        const byte EYLEM_SABIT = 1, EYLEM_TAMIR = 2;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AgEylemMesajlari()
        {
            Ag.Dinle(MSJ_EYLEM, (g, r) =>
            {
                if (!Ag.Kurucu || O == null || !O.agVardiya || O.oyun.durum != "oyun") return;
                r.ReadValueSafe(out byte tur);
                r.ReadValueSafe(out int sabitTur);
                r.ReadValueSafe(out int no);
                O.AgEylemUygula(g, tur, (SabitTur)sabitTur, no);
            });
        }

        // ===================== İstemci =====================

        void AgSabitIste(Sabit s) => AgIste(EYLEM_SABIT, s.tur, s.no);
        void AgTamirIste() => AgIste(EYLEM_TAMIR, SabitTur.Ogutucu, 0);

        void AgIste(byte tur, SabitTur sabit, int no)
        {
            using var w = new FastBufferWriter(16, Allocator.Temp);
            w.WriteValueSafe(tur);
            w.WriteValueSafe((int)sabit);
            w.WriteValueSafe(no);
            Ag.KurucuyaYolla(MSJ_EYLEM, w, NetworkDelivery.ReliableSequenced);
        }

        // ===================== Kurucu =====================

        /// <summary>Bir oyuncunun isteğini kurucunun simülasyonunda uygular (kurucunun elindeki eşyaya hiç bakmaz).</summary>
        void AgEylemUygula(ulong sahip, byte tur, SabitTur sabit, int no)
        {
            AgOlay.Eylem(sahip, () =>
            {
                if (tur == EYLEM_TAMIR) { TamirVurusu(); return; }
                if (tur != EYLEM_SABIT) return;
                switch (sabit)
                {
                    case SabitTur.Bilgisayar: if (no >= 0 && no < oyun.pc.Length) PcBasla(no); break;
                    case SabitTur.Telefon: TelefonAc(); break;
                    case SabitTur.Terminal: GeriAlim(); break;
                    case SabitTur.Sartel: SartelKaldir(); break;
                    case SabitTur.Modem: if (Bolum.kural == BolumKurali.ModemKopmasi) ModemFisi(); break;
                    case SabitTur.Sunucu: SunucuTekme(no); break;
                    // Öğütücü (elde eşya yoksa yalnız bakılır), sebil, sandalye: kurucuda yapılacak bir şey yok
                }
            });
        }

        // ===================== Test yardımcıları (AgTest) =====================

        /// <summary>Bu türdeki (ve sıradaki) makineyi istemci gibi kullan.</summary>
        public bool TestEylem(SabitTur tur, int no = -1, bool tik = false)
        {
            var h = FindObjectsByType<SabitHedef>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .FirstOrDefault(x => x.tur == tur && (no < 0 || x.no == no) && x.sabit != null);
            if (h == null) return false;
            SabitKullan(h.sabit, tik);
            return true;
        }

        public void TestTamir() { if (AgIstemci) AgTamirIste(); else TamirVurusu(); }
        public void TestSikistir() { oyun.sikisik = true; oyun.tamir = 0; }
    }
}

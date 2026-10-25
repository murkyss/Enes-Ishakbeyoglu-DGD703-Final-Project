using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Masaya oturma (2-4. bölümler): boş bir sandalyeye bakıp E ile oturulur, yürüme tuşlarıyla kalkılır.
    /// Müfettiş içeri girdiğinde oturuyorsan kısa bir tur atıp çıkar; ayaktaysan uzun süre peşine düşüp hesap sorar
    /// (Oyun.Mekan.cs, DevriyeGuncelle). Sandalyelerin etkileşim kutuları SahneInsaci.Duzelt.cs'te (OturmaYerleriKur) kurulur.
    /// </summary>
    public partial class Oyun
    {
        const float OTURMA_GOZ = 1.12f, AYAKTA_GOZ = 1.6f;

        /// <summary>İlk bölüm (eğitim) dışında oturulabilir.</summary>
        bool OturmaVar => Bolum != null && Bolum.no >= 2;

        Vector3 oturmaOnceki, kamYer;
        float oturmaGecis, gozY = AYAKTA_GOZ;

        void Otur(Transform yer)
        {
            if (!OturmaVar || oyun.oturuyor) return;
            oturmaOnceki = oyuncu.transform.position;
            oyuncu.enabled = false;   // sandalyenin çarpışma kutusunun içinde durur
            var p = yer.position;
            oyuncu.transform.position = new Vector3(p.x, oturmaOnceki.y, p.z);
            var ileri = yer.forward;
            yaw = Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg;   // masaya döner
            pitch = -10;
            oyuncuHiz = Vector3.zero;
            oyun.oturuyor = true;
            oturmaGecis = 0.4f;
            Ses.Tok(4);
            Hud.Altyazi("Masaya oturdun: müfettiş gelirse işinin başında görünürsün. Kalkmak için yürü.", "", 3);
        }

        void Kalk()
        {
            if (!oyun.oturuyor) return;
            oyun.oturuyor = false;
            oturmaGecis = 0.4f;
            oyuncu.transform.position = oturmaOnceki;
            oyuncu.enabled = true;
        }

        /// <summary>Gözün yeri: oturup kalkarken yumuşak geçer, oturunca alçalır.</summary>
        Vector3 GozYeri(Vector3 op, float dt)
        {
            if (dt <= 0) { kamYer = op; gozY = oyun.oturuyor ? OTURMA_GOZ : AYAKTA_GOZ; return kamYer; }
            gozY = Mathf.MoveTowards(gozY, oyun.oturuyor ? OTURMA_GOZ : AYAKTA_GOZ, dt * 2.2f);
            if (oturmaGecis > 0) { oturmaGecis -= dt; kamYer = Vector3.Lerp(kamYer, op, 1 - Mathf.Exp(-dt * 14)); }
            else kamYer = op;
            return kamYer;
        }
    }
}

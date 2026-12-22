using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Masaya oturma (2-4. bölümler), yalnızca müfettiş içeri girerken: sağda "AYAK SESLERİ" yazınca boş bir sandalyeye bakıp
    /// E ile oturulur; müfettiş gidene kadar kalkılmaz, gidince kendiliğinden kalkılır. Müfettiş girdiğinde oturuyorsan kısa bir tur
    /// atıp çıkar; ayaktaysan uzun süre peşine düşüp hesap sorar (Game.Location.cs, DevriyeGuncelle). Normal oyunda sandalyeler
    /// hedef olmaz. Sandalyelerin etkileşim kutuları SceneBuilder.Fixes.cs'te (OturmaYerleriKur) kurulur.
    /// </summary>
    public partial class Game
    {
        const float OTURMA_GOZ = 1.12f, AYAKTA_GOZ = 1.6f;

        /// <summary>Oturma bu bölümde var mı (ilk bölümde hiç yok).</summary>
        bool OturmaBolumu => Bolum != null && Bolum.no >= 2;

        /// <summary>Şu an oturulabilir: müfettiş içeri girmek üzere ya da içeride.</summary>
        bool OturmaAcik => OturmaBolumu && MufettisIceriGiriyor;

        /// <summary>Sandalyeler hedef olur ve oturulur: oturma açıkken ya da 2. bölüm eğitiminin deneme adımlarında.</summary>
        bool SandalyeGorunur => OturmaAcik || (OturmaBolumu && egitimSandalye);

        Vector3 oturmaOnceki, kamYer;
        float oturmaGecis, gozY = AYAKTA_GOZ, kilitUyari;
        /// <summary>Müfettiş gelirken oturuldu (gidince "müfettiş gitti" denir; eğitimdeki deneme oturuşunda denmez).</summary>
        bool mufettisleOturdu;

        void Otur(Transform yer)
        {
            if (!SandalyeGorunur || oyun.oturuyor) return;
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
            mufettisleOturdu = OturmaAcik;
            GameAudio.Tok(4);
            Hud.Altyazi(OturmaAcik ? "Masaya oturdun. Müfettiş gidene kadar kalkma, işinin başında görün."
                : "Deneme oturuşu: oyunda yalnızca müfettiş gelirken oturulur. Kalkmak için yürü.", "", 3);
        }

        void Kalk()
        {
            if (!oyun.oturuyor) return;
            oyun.oturuyor = false;
            oturmaGecis = 0.4f;
            oyuncu.transform.position = oturmaOnceki;
            oyuncu.enabled = true;
        }

        /// <summary>Otururken yürümeye kalkınca: müfettiş varken kalkılmaz (uyarır), yoksa kalkar.</summary>
        void KalkmayaCalis()
        {
            if (!OturmaAcik) { Kalk(); return; }
            if (Time.unscaledTime < kilitUyari) return;
            kilitUyari = Time.unscaledTime + 3;
            Hud.Altyazi("Müfettiş gidene kadar kalkma!", "", 2);
        }

        /// <summary>Her kare: müfettiş gidince (ya da eğitimin deneme adımı bitince) kendiliğinden kalkar.</summary>
        void OturmaGuncelle()
        {
            if (oyun.oturuyor && !SandalyeGorunur)
            {
                Kalk();
                if (mufettisleOturdu) Hud.Altyazi("Müfettiş gitti. Kalkabilirsin.", "", 2);
            }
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

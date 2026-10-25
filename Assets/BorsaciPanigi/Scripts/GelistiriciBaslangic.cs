#if UNITY_EDITOR
using System.Reflection;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Editördeki "Borsacı Paniği/Geliştirici/N. Bölümden Başla" menüsü için: oyun açılırken seçilen bölümü
    /// Oyun'a "bu bölüme gelindi" diye bildirir (Oyun.bekleyenBolum). Derlenmiş oyuna girmez.
    /// </summary>
    static class GelistiriciBaslangic
    {
        const string Anahtar = "BorsaciPanigi.DevBolum";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Kur()
        {
            int sira = UnityEditor.SessionState.GetInt(Anahtar, -1);
            if (sira < 0) return;
            UnityEditor.SessionState.EraseInt(Anahtar);
            var alan = typeof(Oyun).GetField("bekleyenBolum", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (alan != null) alan.SetValue(null, sira);
        }
    }
}
#endif

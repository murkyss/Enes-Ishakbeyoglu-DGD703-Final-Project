using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Panik replikleri: HTML'de tarayıcının Türkçe sesi kullanılıyordu. Burada macOS'un `say`
    /// komutu aynı sistem sesiyle (Yelda) okur. Başka platformda sadece altyazı kalır.
    /// </summary>
    public static class Speech
    {
        public static bool etkin = true;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        static System.Diagnostics.Process surec;
#endif

        public static void Konus(string metin, float hiz = 1.2f)
        {
            if (!NetEvents.Konus(metin, hiz)) return;   // online: kurucunun replikleri herkeste okunur
            if (!etkin || !GameAudio.acik) return;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            try
            {
                Sustur();
                int dakikada = Mathf.RoundToInt(175 * hiz);
                var bilgi = new System.Diagnostics.ProcessStartInfo("/usr/bin/say",
                    $"-v Yelda -r {dakikada} \"{metin.Replace("\"", "")}\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                surec = System.Diagnostics.Process.Start(bilgi);
            }
            catch (System.Exception) { /* ses yoksa sessiz geç, altyazı zaten var */ }
#endif
        }

        public static void Sustur()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            try { if (surec != null && !surec.HasExited) surec.Kill(); } catch (System.Exception) { }
            surec = null;
#endif
        }
    }
}

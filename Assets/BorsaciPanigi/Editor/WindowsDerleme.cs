using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// Windows derlemesi (online testleri için iki kopya açılır). Sahneyi yeniden kurmaz, olduğu gibi derler.
    /// Komut satırından: -executeMethod BorsaciPanigi.EditorAraclari.WindowsDerleme.DerleVeCik
    /// </summary>
    public static class WindowsDerleme
    {
        const string Yol = "Builds/Windows/BorsaciPanigi.exe";
        static readonly string[] Sahneler =
        {
            "Assets/BorsaciPanigi/Sahne/BorsaciPanigi.unity",
            "Assets/BorsaciPanigi/Sahne/BorsaciPanigi_Atlas.unity",
        };

        [MenuItem("Borsacı Paniği/Windows için Derle")]
        public static bool Derle()
        {
            // Online oyuncu avatarları henüz kurulmadıysa (Resources/AgOyuncu) önce onlar
            if (!System.IO.File.Exists("Assets/BorsaciPanigi/Resources/AgOyuncu/AgOyuncu_0.prefab")) SahneInsaci.AgOyuncuModelleriKur();
            var rapor = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Sahneler,
                locationPathName = Yol,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            });
            bool ok = rapor.summary.result == BuildResult.Succeeded;
            Debug.Log($"[WindowsDerleme] {rapor.summary.result}, {rapor.summary.totalErrors} hata, {Yol}");
            return ok;
        }

        public static void DerleVeCik() => EditorApplication.Exit(Derle() ? 0 : 1);
    }
}

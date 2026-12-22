using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Windows derlemesi (online testleri için iki kopya açılır). Sahneyi yeniden kurmaz, olduğu gibi derler.
    /// Komut satırından: -executeMethod BorsaciPanigi.EditorTools.WindowsBuild.DerleVeCik
    /// </summary>
    public static class WindowsBuild
    {
        const string Yol = "Builds/Windows/BorsaciPanigi.exe";
        static readonly string[] Sahneler =
        {
            "Assets/Scenes/Splash.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Game.unity",
            "Assets/Scenes/GameFriday.unity",
        };

        [MenuItem("Borsacı Paniği/Windows için Derle")]
        public static bool Derle()
        {
            // Online oyuncu avatarları henüz kurulmadıysa (Resources/NetPlayers) önce onlar
            if (!System.IO.File.Exists("Assets/Resources/NetPlayers/NetPlayer_0.prefab")) SceneBuilder.AgOyuncuModelleriKur();
            var rapor = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Sahneler,
                locationPathName = Yol,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            });
            bool ok = rapor.summary.result == BuildResult.Succeeded;
            Debug.Log($"[WindowsBuild] {rapor.summary.result}, {rapor.summary.totalErrors} hata, {Yol}");
            return ok;
        }

        public static void DerleVeCik() => EditorApplication.Exit(Derle() ? 0 : 1);
    }
}

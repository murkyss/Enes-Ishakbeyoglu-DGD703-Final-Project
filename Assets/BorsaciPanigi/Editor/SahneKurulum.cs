using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// "Borsacı Paniği" menüsü: sahneyi kurar ve Mac için derler.
    /// Komut satırından: -executeMethod BorsaciPanigi.EditorAraclari.SahneKurulum.KurVeCik / MacDerleVeCik
    /// </summary>
    [InitializeOnLoad]
    public static class SahneKurulum
    {
        // Proje açıldığında boş/isimsiz bir sahnedeysen oyun sahnesini aç
        static SahneKurulum()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
                var aktif = EditorSceneManager.GetActiveScene();
                if (string.IsNullOrEmpty(aktif.path) && !aktif.isDirty && File.Exists(SahneYolu))
                    EditorSceneManager.OpenScene(SahneYolu);
            };
        }

        const string SahneYolu = "Assets/BorsaciPanigi/Sahne/BorsaciPanigi.unity";
        /// <summary>Ekibin planı (3. bölümden sonrası).</summary>
        const string AtlasYolu = "Assets/BorsaciPanigi/Sahne/BorsaciPanigi_Atlas.unity";
        const string DerlemeYolu = "Builds/BorsaciPanigi.app";

        [MenuItem("Borsacı Paniği/Sahneyi Sıfırdan Kur")]
        public static void KurMenu()
        {
            if (File.Exists(SahneYolu) && !EditorUtility.DisplayDialog("Sahneyi sıfırdan kur",
                    "Oyun sahnesi baştan oluşturulacak; sahnede elle yaptığın değişiklikler gider.\n" +
                    "Materyaller, sesler ve prefablar korunur (silersen yeniden üretilir).", "Kur", "Vazgeç"))
                return;
            Kur();
        }

        /// <summary>Kampanya.cs'teki bölümleri Resources/Bolumler altına yazar; var olan varlığa dokunmaz.</summary>
        [MenuItem("Borsacı Paniği/Bölüm Varlıklarını Üret")]
        public static void BolumleriKaydet()
        {
            string klasor = $"{Varlik.KOK}/Resources/Bolumler";
            Varlik.Klasor(klasor);
            foreach (var b in Kampanya.Varsayilanlar())
                Varlik.VarsaYoksaKaydet($"{klasor}/{b.no:00}_{b.name}.asset", () => b);
            AssetDatabase.SaveAssets();
        }

        public static void Kur()
        {
            SahneInsaci.Kur(SahneYolu);
            SahneInsaci.KurAtlas(AtlasYolu);
            BolumleriKaydet();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SahneYolu, true), new EditorBuildSettingsScene(AtlasYolu, true) };

            PlayerSettings.productName = "Borsacı Paniği";
            PlayerSettings.companyName = "GameJam";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            AssetDatabase.SaveAssets();
            Debug.Log("[SahneKurulum] Sahne hazır: " + SahneYolu);
            if (!Application.isBatchMode) EditorSceneManager.OpenScene(SahneYolu);
        }

        [MenuItem("Borsacı Paniği/Mac için Derle")]
        public static bool MacDerle()
        {
            var rapor = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { SahneYolu, AtlasYolu },
                locationPathName = DerlemeYolu,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None,
            });
            bool ok = rapor.summary.result == BuildResult.Succeeded;
            Debug.Log($"[SahneKurulum] Derleme: {rapor.summary.result}, {rapor.summary.totalErrors} hata, {DerlemeYolu}");
            return ok;
        }

        public static void KurVeCik()
        {
            Kur();
            EditorApplication.Exit(0);
        }

        public static void MacDerleVeCik()
        {
            Kur();
            EditorApplication.Exit(MacDerle() ? 0 : 1);
        }
    }
}

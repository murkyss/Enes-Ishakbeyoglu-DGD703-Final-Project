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
        /// <summary>Kurulum kodunun Atlas için ürettiği taslak (asıl harita elle düzenlenir).</summary>
        const string AtlasTaslakYolu = "Assets/BorsaciPanigi/Sahne/BorsaciPanigi_Atlas_Taslak.unity";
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

        /// <summary>
        /// Cuma 17:57 haritası (Atlas) artık ELLE düzenlenen sahnedir: kurulum kodu onun üstüne yazmaz.
        /// Bu menü haritayı koddan ayrı bir taslak sahneye kurar (karşılaştırmak, parça kopyalamak için).
        /// Asıl haritanın üstüne kurmak ancak ikinci, açık bir onayla olur; önce asıl haritanın yedeği alınır.
        /// </summary>
        [MenuItem("Borsacı Paniği/Cuma 17:57 Haritasının Taslağını Kur")]
        public static void AtlasKurMenu()
        {
            int secim = EditorUtility.DisplayDialogComplex("Cuma 17:57 haritası",
                "Asıl harita (BorsaciPanigi_Atlas) elle düzenleniyor; kurulum ona dokunmaz.\n\n" +
                "Taslak: haritayı koddan BorsaciPanigi_Atlas_Taslak sahnesine kurar, asıl harita aynen kalır.",
                "Taslağı kur", "Vazgeç", "Asıl haritanın üstüne kur");
            if (secim == 1) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string hedef = AtlasTaslakYolu;
            if (secim == 2)
            {
                if (!EditorUtility.DisplayDialog("Emin misin?",
                        "Asıl haritada elle yaptığın bütün düzeltmeler silinecek.\n" +
                        "Önce Sahne/Yedek klasörüne tarihli bir yedeği alınır.", "Evet, üstüne kur", "Vazgeç"))
                    return;
                AtlasYedekle();
                hedef = AtlasYolu;
            }
            SahneInsaci.KurAtlas(hedef);
            AssetDatabase.SaveAssets();
            Debug.Log("[SahneKurulum] Cuma 17:57 haritası kuruldu: " + hedef);
        }

        /// <summary>
        /// Elle düzenlenen Cuma 17:57 haritasına hedefli düzeltmeler (SahneInsaci.Duzelt.cs): ekranlar CRT camının önüne,
        /// üst üste binen şeritler, müfettiş rotası, başka masaya kopyalanmış klavyeler. Eşyaların yeri ve biçimi değişmez.
        /// </summary>
        [MenuItem("Borsacı Paniği/Cuma 17:57 Haritasını Düzelt")]
        public static void AtlasDuzeltMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AtlasDuzelt();
        }

        public static void AtlasDuzelt()
        {
            if (!File.Exists(AtlasYolu)) return;
            var sahne = EditorSceneManager.OpenScene(AtlasYolu, OpenSceneMode.Single);
            var oyun = Object.FindFirstObjectByType<Oyun>(FindObjectsInactive.Include);
            if (oyun == null) return;
            SahneInsaci.AtlasDuzelt(oyun.transform, oyun);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            AssetDatabase.SaveAssets();
            Debug.Log("[SahneKurulum] Cuma 17:57 haritası düzeltildi: " + AtlasYolu);
        }

        public static void AtlasDuzeltVeCik()
        {
            AtlasDuzelt();
            EditorApplication.Exit(0);
        }

        /// <summary>Asıl Cuma 17:57 haritasının tarihli kopyasını Sahne/Yedek altına alır.</summary>
        public static void AtlasYedekle()
        {
            if (!File.Exists(AtlasYolu)) return;
            string klasor = "Assets/BorsaciPanigi/Sahne/Yedek";
            if (!AssetDatabase.IsValidFolder(klasor)) AssetDatabase.CreateFolder("Assets/BorsaciPanigi/Sahne", "Yedek");
            string yedek = $"{klasor}/BorsaciPanigi_Atlas_{System.DateTime.Now:yyyyMMdd_HHmmss}.unity";
            AssetDatabase.CopyAsset(AtlasYolu, yedek);
            Debug.Log("[SahneKurulum] Cuma 17:57 haritasının yedeği: " + yedek);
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
            // Cuma 17:57 haritası elle düzenleniyor: varsa yeniden kurulmaz, yalnızca hedefli düzeltmeler uygulanır (yoksa ilk kez kurulur)
            if (!File.Exists(AtlasYolu)) SahneInsaci.KurAtlas(AtlasYolu);
            else
            {
                Debug.Log("[SahneKurulum] Cuma 17:57 haritası elle düzenleniyor, yeniden kurulmadı: " + AtlasYolu);
                AtlasDuzelt();
            }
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

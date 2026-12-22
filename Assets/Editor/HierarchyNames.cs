using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Gives the GameObjects in the scenes and in the UI prefab clear English names (old name → new name tables in
    /// Assets/Editor/HierarchyNames/*.json). Code keeps using its UI keys (UIBindings), so nothing that looks objects
    /// up by key changes. A UI object that code finds by its old name under a screen gets the key "screen/oldName".
    /// Objects inside a model or prefab instance keep the names of their source asset.
    /// </summary>
    public static class HierarchyNames
    {
        const string Klasor = "Assets/Editor/HierarchyNames";
        static readonly string[] Sahneler =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Game.unity",
            "Assets/Scenes/GameFriday.unity",
        };

        static Dictionary<string, string> Yukle(string dosya)
        {
            var d = new Dictionary<string, string>();
            string yol = Path.Combine(Klasor, dosya);
            if (!File.Exists(yol)) { Debug.LogWarning("[HierarchyNames] table missing: " + yol); return d; }
            foreach (Match m in Regex.Matches(File.ReadAllText(yol), "\"((?:[^\"\\\\]|\\\\.)*)\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
                d[Regex.Unescape(m.Groups[1].Value)] = Regex.Unescape(m.Groups[2].Value);
            return d;
        }

        [MenuItem("Borsacı Paniği/Hiyerarşi Adlarını İngilizceye Çevir")]
        public static void HepsiniCevir()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var tablo = Yukle("SceneNames.json");
            int sayi = 0;
            foreach (var yol in Sahneler)
            {
                if (!File.Exists(yol)) continue;
                var sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Single);
                int once = sayi;
                foreach (var kok in sahne.GetRootGameObjects()) sayi += Cevir(kok.transform, tablo);
                if (sayi > once) { EditorSceneManager.MarkSceneDirty(sahne); EditorSceneManager.SaveScene(sahne); }
            }

            string prefab = $"Assets/Resources/{UIBindings.PREFAB}.prefab";
            var go = PrefabUtility.LoadPrefabContents(prefab);
            int ui = ApplyUI(go.transform, go.GetComponent<UIBindings>());
            if (ui > 0) PrefabUtility.SaveAsPrefabAsset(go, prefab);
            PrefabUtility.UnloadPrefabContents(go);
            AssetDatabase.SaveAssets();
            Debug.Log($"[HierarchyNames] renamed {sayi} scene objects and {ui} UI objects");
        }

        static int Cevir(Transform t, Dictionary<string, string> tablo)
        {
            int n = 0;
            bool icParca = PrefabUtility.IsPartOfPrefabInstance(t.gameObject) && !PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject);
            if (!icParca && tablo.TryGetValue(t.name, out var yeni)) { t.name = yeni; n++; }
            foreach (Transform c in t) n += Cevir(c, tablo);
            return n;
        }

        /// <summary>Renames the UI objects under root. Called by UIBuilder before it saves the prefab, so rebuilds stay English.</summary>
        public static int ApplyUI(Transform root, UIBindings b)
        {
            if (b == null) return 0;
            var tablo = Yukle("UINames.json");
            var anahtar = new Dictionary<GameObject, string>();
            foreach (var p in b.parcalar) if (p.nesne != null) anahtar[p.nesne] = p.ad;
            var yeniKayit = new List<(string, GameObject)>();
            int n = 0;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (!tablo.TryGetValue(t.name, out var yeni)) continue;
                if (!anahtar.ContainsKey(t.gameObject) && t.parent != null && anahtar.TryGetValue(t.parent.gameObject, out var ust))
                    yeniKayit.Add((ust + "/" + t.name, t.gameObject));
                t.name = yeni;
                n++;
            }
            foreach (var (ad, go) in yeniKayit) b.Kaydet(ad, go);
            return n;
        }
    }
}

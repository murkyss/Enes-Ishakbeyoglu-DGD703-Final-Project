using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Online oyuncu avatarları: paket karakterlerinden her oyuncu sırasına bir stajyer (ayakta: müfettişin koddan yürüyüşüyle,
    /// oturan: masadaki meslektaşlar gibi yazma klibiyle). Resources/NetPlayers/NetPlayer_N(_Seated).prefab olarak kaydedilir;
    /// oyun (Network/Game.Network.cs) bunları yükler. Sahnelere dokunmaz.
    /// Komut satırından: -executeMethod BorsaciPanigi.EditorTools.SceneBuilder.AgOyuncuModelleriKurVeCik
    /// </summary>
    public static partial class SceneBuilder
    {
        /// <summary>Oyuncu sırasına göre modeller (müfettiş ve masadaki meslektaşların modelleri kullanılmaz).</summary>
        static readonly string[] AG_MODELLER = { "mesh_office_m_suspenders01", "mesh_office_f_intern01", "mesh_office_m_hipster01", "mesh_office_f_it01" };

        [MenuItem("Borsacı Paniği/Online Oyuncu Modellerini Kur")]
        public static void AgOyuncuModelleriKur()
        {
            if (!PaketVar) { Debug.LogWarning("[SceneBuilder] Polygonal Mind paketi yok; online oyuncular kutu adam olarak görünecek."); return; }
            string klasor = $"{AssetUtils.RESOURCES}/NetPlayers";
            AssetUtils.Klasor(klasor);
            for (int i = 0; i < AG_MODELLER.Length; i++)
            {
                AvatarKaydet(AG_MODELLER[i], $"{klasor}/NetPlayer_{i}.prefab", null);
                AvatarKaydet(AG_MODELLER[i], $"{klasor}/NetPlayer_{i}_Seated.prefab", "Typing");
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[SceneBuilder] Online oyuncu modelleri kuruldu: " + klasor);
        }

        public static void AgOyuncuModelleriKurVeCik()
        {
            AgOyuncuModelleriKur();
            EditorApplication.Exit(0);
        }

        static void AvatarKaydet(string dosya, string yol, string anim)
        {
            var kok = new GameObject(System.IO.Path.GetFileNameWithoutExtension(yol));
            try
            {
                var k = PaketKarakter(dosya, kok.transform, 0, 0, 0, anim);
                if (k == null) return;
                if (anim == null)
                {
                    // Ayakta: animatör yok, yürüyüş koddan (MufettisYuruyus); kemikler modelin avatarından
                    var avatar = AssetDatabase.LoadAllAssetsAtPath($"{PAKET}/Characters/{dosya}.fbx").OfType<Avatar>().FirstOrDefault();
                    if (avatar != null && avatar.isHuman)
                    {
                        var adlar = avatar.humanDescription.human.ToDictionary(h => h.humanName, h => h.boneName);
                        var kemikler = k.GetComponentsInChildren<Transform>(true);
                        var y = k.AddComponent<InspectorWalk>();
                        y.kemik = InspectorWalk.Sira.Select(b => adlar.TryGetValue(HumanTrait.BoneName[(int)b], out var ad) ? kemikler.FirstOrDefault(t => t.name == ad) : null).ToArray();
                    }
                    else Debug.LogWarning($"[SceneBuilder] {dosya}: insansı avatar yok, avatar yürümeyecek");
                }
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
            }
            finally { Object.DestroyImmediate(kok); }
        }
    }
}

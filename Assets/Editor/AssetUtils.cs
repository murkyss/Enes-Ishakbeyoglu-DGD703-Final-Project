using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Üretilen materyal, mesh, doku, RenderTexture, ses ve prefabları Assets/Art, Assets/Audio ve Assets/Prefabs altına kaydeder.
    /// Kural: dosya zaten varsa ona dokunulmaz. Böylece materyal rengini değiştirdiysen ya da bir sesi
    /// kendi kaydınla değiştirdiysen "Sahneyi Kur" bunu ezmez. Sıfırdan üretmek için dosyayı silmen yeter.
    /// </summary>
    public static class AssetUtils
    {
        public const string MATERYAL = "Assets/Art/Materials", MESH = "Assets/Art/Meshes", DOKU = "Assets/Art/Textures",
            MODEL = "Assets/Art/Models", ANIMASYON = "Assets/Art/Animations", PREFAB = "Assets/Prefabs", SES = "Assets/Audio",
            RESOURCES = "Assets/Resources", SAHNE = "Assets/Scenes";

        public static void Klasor(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol)) return;
            string ust = Path.GetDirectoryName(yol).Replace('\\', '/');
            Klasor(ust);
            AssetDatabase.CreateFolder(ust, Path.GetFileName(yol));
        }

        public static T VarsaYoksaKaydet<T>(string yol, System.Func<T> uret) where T : Object
        {
            var eski = AssetDatabase.LoadAssetAtPath<T>(yol);
            if (eski != null) return eski;
            var yeni = uret();
            AssetDatabase.CreateAsset(yeni, yol);
            return yeni;
        }

        public static Mesh MeshKaydet(string ad, System.Func<Mesh> uret)
            => VarsaYoksaKaydet($"{MESH}/{AssetNames.Get(ad)}.asset", () => { var m = uret(); m.name = AssetNames.Get(ad); return m; });

        static readonly Dictionary<string, Material> materyaller = new Dictionary<string, Material>();
        static Shader psx;
        public static Shader Psx => psx != null ? psx : (psx = Resources.Load<Shader>("BorsaciPSX"));

        public static void Sifirla() { materyaller.Clear(); }

        /// <summary>PSX shader'ıyla tek renkli materyal (Art/Materials, dosya adı AssetNames.Get(ad)).</summary>
        public static Material Mat(string ad, Color renk, float isima = 0)
        {
            if (materyaller.TryGetValue(ad, out var m) && m != null) return m;
            m = VarsaYoksaKaydet($"{MATERYAL}/{AssetNames.Get(ad)}.mat", () =>
            {
                var y = new Material(Psx) { name = AssetNames.Get(ad) };
                y.SetColor("_Color", renk);
                y.SetFloat("_Emi", isima);
                return y;
            });
            return materyaller[ad] = m;
        }

        public static Material CamMat()
        {
            return VarsaYoksaKaydet($"{MATERYAL}/{AssetNames.Get("Cam")}.mat", () =>
            {
                var m = new Material(Psx) { name = AssetNames.Get("Cam"), renderQueue = 3000 };
                m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0);
                m.SetFloat("_Alpha", 0.16f);
                m.SetFloat("_Emi", 0.3f);
                m.SetColor("_Color", new Color(0.75f, 0.9f, 0.95f));
                return m;
            });
        }

        public static Material EkranMat(string ad, RenderTexture rt)
        {
            return VarsaYoksaKaydet($"{MATERYAL}/{AssetNames.Get("Ekran_" + ad)}.mat", () =>
            {
                var m = new Material(Psx) { name = AssetNames.Get("Ekran_" + ad) };
                m.SetFloat("_UseTex", 1);
                m.SetFloat("_Emi", 1);
                m.SetTexture("_MainTex", rt);
                return m;
            });
        }

        public static RenderTexture RT(string ad, int w, int h)
        {
            return VarsaYoksaKaydet($"{DOKU}/{AssetNames.Get("RT_" + ad)}.renderTexture", () =>
                new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32)
                { name = AssetNames.Get("RT_" + ad), filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = 1 });
        }

        /// <summary>Bellekte üretilen dokuyu PNG olarak kaydeder ve içe aktarma ayarlarını yapar.</summary>
        public static Texture2D Png(Texture2D t, string ad)
        {
            string yol = $"{DOKU}/{AssetNames.Get(ad)}.png";
            if (!File.Exists(yol))
            {
                File.WriteAllBytes(yol, t.EncodeToPNG());
                AssetDatabase.ImportAsset(yol);
                var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
                bool tekrar = ad.StartsWith("Tarama") || ad.StartsWith("Buzlu");
                bool keskin = tekrar || ad.Contains("Cerceve");
                imp.textureType = TextureImporterType.Default;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.wrapMode = tekrar ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                imp.filterMode = keskin ? FilterMode.Point : FilterMode.Bilinear;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        }

        /// <summary>16 bit mono WAV yazar (yoksa) ve döngü sesleri boşluksuz çalsın diye sıkıştırmasız alır.</summary>
        public static AudioClip Wav(string ad, float[] veri, int ornekHizi)
        {
            string yol = $"{SES}/{ad}.wav";
            if (!File.Exists(yol))
            {
                using (var fs = new FileStream(yol, FileMode.Create))
                using (var w = new BinaryWriter(fs))
                {
                    int n = veri.Length;
                    w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * 2);
                    w.Write(Encoding.ASCII.GetBytes("WAVE"));
                    w.Write(Encoding.ASCII.GetBytes("fmt ")); w.Write(16);
                    w.Write((short)1); w.Write((short)1); w.Write(ornekHizi); w.Write(ornekHizi * 2);
                    w.Write((short)2); w.Write((short)16);
                    w.Write(Encoding.ASCII.GetBytes("data")); w.Write(n * 2);
                    foreach (var x in veri) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(x * 32767f), -32768, 32767));
                }
                AssetDatabase.ImportAsset(yol);
                var imp = (AudioImporter)AssetImporter.GetAtPath(yol);
                var s = imp.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.PCM;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
        }
    }
}

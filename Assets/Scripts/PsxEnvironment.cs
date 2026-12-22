using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BorsaciPanigi
{
    /// <summary>
    /// Shader'ın global değerlerini (8 ışık, ortam ışığı, sis, el feneri, iç çözünürlük) her kare yazar.
    /// Editörde de çalışır; böylece sahne Play'e basmadan oyundaki gibi görünür.
    /// </summary>
    [ExecuteAlways]
    public class PsxEnvironment : MonoBehaviour
    {
        public PsxLight[] isiklar = new PsxLight[8];
        public Color ortamIsigi = new Color(0.2f, 0.19f, 0.16f);
        public Color sis = new Color(0.05f, 0.05f, 0.045f);
        [Tooltip("Editörde köşe titremesi için kullanılan çözünürlük (oyunda ekrana göre hesaplanır)")]
        public Vector2 cozunurluk = new Vector2(480, 300);

        // Oyun sırasında Game.cs doldurur
        [NonSerialized] public Color calismaOrtam, calismaSis;
        [NonSerialized] public Vector3 kameraKonum, kameraYon = Vector3.forward;
        [NonSerialized] public bool fener;
        [NonSerialized] public Vector2 calismaCozunurluk;
        [NonSerialized] public bool oyunYaziyor;

        static readonly int ID_LP = Shader.PropertyToID("_LP"), ID_LC = Shader.PropertyToID("_LC"), ID_Amb = Shader.PropertyToID("_Amb");
        static readonly int ID_CamPos = Shader.PropertyToID("_CamPos"), ID_FlDir = Shader.PropertyToID("_FlDir"), ID_Fl = Shader.PropertyToID("_Fl");
        static readonly int ID_Fog = Shader.PropertyToID("_Fog"), ID_Res = Shader.PropertyToID("_Res");
        readonly Vector4[] lp = new Vector4[8], lc = new Vector4[8];

        void LateUpdate() => Uygula();
        void OnValidate() => Uygula();
#if UNITY_EDITOR
        void OnEnable() { if (!Application.isPlaying) EditorApplication.update += EditorGuncelle; }
        void OnDisable() { EditorApplication.update -= EditorGuncelle; }
        void EditorGuncelle() { if (this != null && !Application.isPlaying) Uygula(); }
#endif

        public void Uygula()
        {
            for (int i = 0; i < 8; i++)
            {
                var l = i < isiklar.Length ? isiklar[i] : null;
                if (l != null && l.isActiveAndEnabled) { lp[i] = l.transform.position; lc[i] = l.Renk(); }
                else { lp[i] = new Vector4(0, -100, 0, 0); lc[i] = new Vector4(0, 0, 0, 1); }
            }
            Shader.SetGlobalVectorArray(ID_LP, lp);
            Shader.SetGlobalVectorArray(ID_LC, lc);

            bool oyun = Application.isPlaying && oyunYaziyor;
            Shader.SetGlobalVector(ID_Amb, oyun ? calismaOrtam : ortamIsigi);
            Shader.SetGlobalVector(ID_Fog, oyun ? calismaSis : sis);
            Shader.SetGlobalVector(ID_Res, oyun ? calismaCozunurluk : cozunurluk);
            Shader.SetGlobalFloat(ID_Fl, oyun && fener ? 1 : 0);

            Vector3 konum = kameraKonum, yon = kameraYon;
#if UNITY_EDITOR
            if (!oyun && SceneView.lastActiveSceneView != null && SceneView.lastActiveSceneView.camera != null)
            {
                konum = SceneView.lastActiveSceneView.camera.transform.position;
                yon = SceneView.lastActiveSceneView.camera.transform.forward;
            }
#endif
            Shader.SetGlobalVector(ID_CamPos, konum);
            Shader.SetGlobalVector(ID_FlDir, yon);
        }
    }
}

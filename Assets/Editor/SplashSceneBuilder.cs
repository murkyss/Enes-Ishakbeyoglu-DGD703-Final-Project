using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds Assets/Scenes/Splash.unity and puts it first in the Build Settings.</summary>
public static class SplashSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Splash.unity";
    const string BarSpritePath = "Assets/Art/UI/UI_Bar_Fill.png";

    [MenuItem("Borsacı Paniği/Splash Sahnesini Kur")]
    public static void Build()
    {
        var sprite = EnsureWhiteSprite();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("MainCamera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
        var cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(0x14, 0x10, 0x0a, 255);

        var canvasGo = new GameObject("SplashCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var alfa = AssetDatabase.LoadAssetAtPath<Font>("Assets/BorsaciPanigi/Arayuz/Fontlar/AlfaSlabOne-Regular.ttf");
        var mono = AssetDatabase.LoadAssetAtPath<Font>("Assets/BorsaciPanigi/Arayuz/Fontlar/IBMPlexMono-Medium.ttf");

        var logo = Box("LogoGroup", canvasGo.transform, new Vector2(0, 120), new Vector2(1400, 400));
        var logoGroup = logo.gameObject.AddComponent<CanvasGroup>();
        Label(Box("TitleText", logo, new Vector2(0, 60), new Vector2(1400, 200)), "BORSACI PANİĞİ", alfa, 170, new Color32(0xF2, 0xE6, 0xC8, 255));
        Label(Box("TaglineText", logo, new Vector2(0, -90), new Vector2(1400, 80)), "HİSSELERİ ÇÖKERT!", alfa, 56, new Color32(0xB8, 0x1C, 0x22, 255));

        var bar = Box("LoadingBar", canvasGo.transform, new Vector2(0, -220), new Vector2(900, 36));
        var back = bar.gameObject.AddComponent<Image>();
        back.sprite = sprite; back.color = new Color32(0x3a, 0x30, 0x20, 255); back.raycastTarget = false;

        var fillRect = Box("LoadingBarFill", bar, Vector2.zero, Vector2.zero);
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4, 4); fillRect.offsetMax = new Vector2(-4, -4);
        var fill = fillRect.gameObject.AddComponent<Image>();
        fill.sprite = sprite; fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.fillOrigin = 0;
        fill.color = new Color32(0xD3, 0x9B, 0x00, 255); fill.raycastTarget = false;

        var status = Label(Box("StatusText", canvasGo.transform, new Vector2(0, -300), new Vector2(900, 60)),
            "MESAİ BAŞLIYOR...", mono, 36, new Color32(0x47, 0xFF, 0x7A, 255));

        var splash = new GameObject("SplashScreen").AddComponent<SplashScreen>();
        var so = new SerializedObject(splash);
        so.FindProperty("logo").objectReferenceValue = logo;
        so.FindProperty("logoGroup").objectReferenceValue = logoGroup;
        so.FindProperty("barFill").objectReferenceValue = fill;
        so.FindProperty("barRoot").objectReferenceValue = bar;
        so.FindProperty("statusText").objectReferenceValue = status;
        so.FindProperty("root").objectReferenceValue = canvasGo.GetComponent<CanvasGroup>();
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);

        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == ScenePath);
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log("[Splash] Sahne kuruldu: " + ScenePath);
    }

    static Sprite EnsureWhiteSprite()
    {
        if (!System.IO.File.Exists(BarSpritePath))
        {
            var tex = new Texture2D(4, 4);
            var px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = Color.white;
            tex.SetPixels(px);
            System.IO.File.WriteAllBytes(BarSpritePath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(BarSpritePath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(BarSpritePath);
            imp.textureType = TextureImporterType.Sprite;
            imp.maxTextureSize = 32;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(BarSpritePath);
    }

    static RectTransform Box(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos; r.sizeDelta = size;
        return r;
    }

    static Text Label(RectTransform r, string text, Font font, int size, Color color)
    {
        var t = r.gameObject.AddComponent<Text>();
        t.text = text; t.font = font; t.fontSize = size; t.color = color;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        return t;
    }
}

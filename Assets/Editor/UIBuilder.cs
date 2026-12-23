using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Yeni arayüzü (Resources/GameUI.prefab) tasarım dosyalarından kurar.
    /// Kaynak: docs/Design/html (HTML tasarımlar) → node docs/Design/ihrac.js → Art/UI/UI_*.png + Art/UI/UILayout.json.
    /// Sabit parçalar (kâğıt, klasör, pano, mühür) resim; oyunda değişen her yazı ve öğe ayrı nesne.
    /// Menü: Borsacı Paniği → Arayüzü Kur. Komut satırı: -executeMethod BorsaciPanigi.EditorTools.UIBuilder.KurVeCik
    /// </summary>
    public static partial class UIBuilder
    {
        const string KOK = "Assets/Art/UI";
        const string GORSEL = KOK;
        const string DOKU = KOK + "/Textures";
        const string FONT = "Assets/Fonts";
        const string PREFAB_YOL = "Assets/Resources/" + UIBindings.PREFAB + ".prefab";
        const float W = 1920, H = 1080;

        [Serializable]
        class Element
        {
            public string ad, tur, ust, font, hiza, metin, sayfa;
            public float x, y, w, h, ix, iy, iw, ih, aci, boyut, satir, kenar, gen, pad;
            public int kalinlik;
            public bool italik, buyuk, sag, orta, ustHiza;
            public float[] renk, arka, kenarRenk;
        }
        [Serializable] class UILayout { public Element[] ogeler; }

        static Dictionary<string, Element> J;
        static UIBindings B;
        static readonly Dictionary<string, RectTransform> kap = new Dictionary<string, RectTransform>();
        static readonly Dictionary<RectTransform, Vector2> orijin = new Dictionary<RectTransform, Vector2>();
        static RectTransform ekran; // şu an kurulan ekranın 1920x1080 kökü

        [MenuItem("Borsacı Paniği/Arayüzü Kur")]
        public static void KurMenu()
        {
            Kur();
            EditorUtility.DisplayDialog("Arayüz", "Arayüz kuruldu: " + PREFAB_YOL + "\nOyun başlarken bu prefab yüklenir.", "Tamam");
        }

        public static void KurVeCik()
        {
            try { Kur(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        /// <summary>Sahnelere dokunmadan Mac için derler (komut satırı: -executeMethod ...UIBuilder.DerleVeCik).</summary>
        public static void DerleVeCik()
        {
            try { EditorApplication.Exit(SceneSetup.MacDerle() ? 0 : 1); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        /// <summary>
        /// Otomatik testi Unity Editor'ün Play modunda çalıştırır (derlenmiş uygulamada çıkmayan editör farklarını yakalamak için).
        /// Komut satırı: Unity -projectPath . -executeMethod BorsaciPanigi.EditorTools.UIBuilder.EditordeTest -otomatikTest &lt;klasör&gt;
        /// </summary>
        public static void EditordeTest()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
            EditorApplication.isPlaying = true;
        }

        public static void Kur()
        {
            AssetUtils.Klasor(DOKU);
            GorselleriAyarla();
            FontlariAyarla();
            var json = File.ReadAllText(KOK + "/UILayout.json");
            J = new Dictionary<string, Element>();
            foreach (var o in JsonUtility.FromJson<UILayout>(json).ogeler) J[o.ad] = o;
            kap.Clear(); orijin.Clear();

            var go = new GameObject(UIBindings.PREFAB, typeof(RectTransform)) { layer = 5 };
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(W, H);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // 4:3 gibi dar ekranlarda 1920x1080 tasarımın tamamı sığar (16:9 aynı kalır)
            sc.matchWidthOrHeight = 1;
            go.AddComponent<GraphicRaycaster>();
            B = go.AddComponent<UIBindings>();
            var kok = (RectTransform)go.transform;

            B.oyunGoruntu = UI.Resim(kok, null, Color.white); B.oyunGoruntu.name = "OyunGoruntusu"; UI.Gerdir(B.oyunGoruntu.rectTransform);
            B.doyumMateryali = Materyal("UIDoyum");
            B.mekanFotolari = new Texture[]
            {
                Foto("foto_iflas_ofis"), Foto("foto_patikoy_garaj"), Foto("foto_kesintron_kontrol"), Foto("foto_firar_havalimani"),
            };
            B.gazeteFotolari = new Texture[] { Foto("gazete_ceo_jet"), Foto("gazete_polis") };
            B.damgalar = new[] { Sp("ortak.dBaskin"), Sp("ortak.dMesai"), Sp("ortak.dYasak") };

            // Menülerin altındaki siyah zemin: geçişlerde ve 16:9 dışı ekranlarda oyun sahnesi görünmesin
            var zemin = UI.Panel(kok, Color.black, "MenuZemini"); UI.Gerdir(zemin.rectTransform); B.Kaydet("menuZemini", zemin.gameObject);
            var ekranlar = UI.Kutu(kok, "Ekranlar"); UI.Gerdir(ekranlar); B.ekranKoku = ekranlar;
            HudKur(ekranlar);
            EgitimKur(B.R("oyun"));
            AnaKur(ekranlar);
            SemaKur(ekranlar);
            FaksKur(ekranlar);
            DuraklatKur(ekranlar);
            AyarKur(ekranlar);
            MarketKur(ekranlar);
            SonKur(ekranlar);
            FinalDugmesiKur(B.R("son"));
            HikayeKur(ekranlar);
            JenerikKur(ekranlar);
            GecisKur(ekranlar);

            B.tarama = UI.Resim(kok, AssetUtils.Png(UI.TaramaDokusu(0.16f), "Tarama_16"), Color.white); B.tarama.name = "CRT_Tarama"; UI.Gerdir(B.tarama.rectTransform);
            // Köşe karartması (vinyet): ekranın ortası temiz, kenarlar hafif koyulaşır (dosya Art/Textures/CornerVignette.png; değiştirince sil, yeniden üretilir)
            var karart = UI.Resim(kok, AssetUtils.Png(UI.KoseKarartma(Color.black, 0.6f, 0.6f), "KoseKarartma"), Color.white);
            karart.name = "CRT_KoseKarartma"; UI.Gerdir(karart.rectTransform);

            foreach (var g in go.GetComponentsInChildren<Graphic>(true)) if (g.GetComponent<UIButtonHandler>() == null) g.raycastTarget = false;
            foreach (Transform t in ekranlar) t.gameObject.SetActive(false);
            HierarchyNames.ApplyUI(go.transform, B);   // Hierarchy adları İngilizce (anahtarlar aynı kalır)
            PrefabUtility.SaveAsPrefabAsset(go, PREFAB_YOL);
            Object.DestroyImmediate(go);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UIBuilder] Arayüz kuruldu ({B.parcalar.Count} adlı parça) → {PREFAB_YOL}");
        }

        // ===================== Varlıklar =====================

        static void GorselleriAyarla()
        {
            // Yalnızca yerleşim görselleri (AssetNames.Sprites): Art/UI'daki başka resimlere (UI_Bar_Fill...) dokunulmaz
            foreach (var kv in AssetNames.Sprites)
            {
                var imp = AssetImporter.GetAtPath($"{GORSEL}/{kv.Value}.png") as TextureImporter;
                if (imp == null) continue;
                string ad = kv.Key;
                bool degisti = imp.textureType != TextureImporterType.Sprite || imp.mipmapEnabled || imp.textureCompression != TextureImporterCompression.Uncompressed;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.maxTextureSize = 4096;
                imp.filterMode = FilterMode.Bilinear;
                imp.wrapMode = TextureWrapMode.Clamp;
                var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts);
                if (ts.spriteMeshType != SpriteMeshType.FullRect) { ts.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(ts); degisti = true; }
                // Dokuz dilimli parçalar: tuş ve fiş istenen boya uzar
                var kenar = ad == "ortak.tus" ? new Vector4(72, 72, 72, 72) : ad == "ortak.fis" ? new Vector4(80, 66, 80, 66) : Vector4.zero;
                if (imp.spriteBorder != kenar) { imp.spriteBorder = kenar; degisti = true; }
                if (degisti) imp.SaveAndReimport();
            }
        }

        static readonly string[] SEMBOL_FONTLARI = { "NotoSansSymbols2-Regular", "NotoSansMath-Regular" };

        static void FontlariAyarla()
        {
            var yedek = new List<Font>();
            foreach (var s in SEMBOL_FONTLARI) yedek.Add(AssetDatabase.LoadAssetAtPath<Font>($"{FONT}/{s}.ttf"));
            foreach (var yol in Directory.GetFiles(FONT, "*.ttf"))
            {
                var imp = AssetImporter.GetAtPath(yol.Replace('\\', '/')) as TrueTypeFontImporter;
                if (imp == null) continue;
                string ad = Path.GetFileNameWithoutExtension(yol);
                if (Array.IndexOf(SEMBOL_FONTLARI, ad) >= 0) continue;
                // ★ ▼ ● ✓ gibi işaretler bu yazı tiplerinde yok: Noto Sans Symbols 2 ve Math'ten gelir
                var refs = imp.fontReferences;
                if (refs == null || refs.Length != yedek.Count || refs[0] != yedek[0])
                {
                    imp.fontReferences = yedek.ToArray();
                    imp.fontTextureCase = FontTextureCase.Dynamic;
                    imp.includeFontData = true;
                    imp.SaveAndReimport();
                }
            }
        }

        static Material Materyal(string ad)
        {
            string yol = $"{KOK}/{AssetNames.Get(ad)}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m != null) return m;
            m = new Material(Shader.Find("BorsaciPanigi/UISaturation")) { name = AssetNames.Get(ad) };
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }

        static Texture Foto(string ad)
        {
            string hedef = $"{DOKU}/{AssetNames.UITexture(ad)}.png";
            if (!File.Exists(hedef))
            {
                File.Copy($"docs/Design/kaynak/psx/{ad}.png", hedef);
                AssetDatabase.ImportAsset(hedef);
                var imp = (TextureImporter)AssetImporter.GetAtPath(hedef);
                imp.mipmapEnabled = false; imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.npotScale = TextureImporterNPOTScale.None; imp.filterMode = FilterMode.Point; imp.wrapMode = TextureWrapMode.Clamp;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture>(hedef);
        }

        /// <summary>Koddan üretilen doku (Art/UI/Textures, dosya adı AssetNames.UITexture(ad)), yoksa yazar.</summary>
        static Texture2D Doku(string ad, Func<Texture2D> uret, bool tekrar = false, bool keskin = false)
        {
            string yol = $"{DOKU}/{AssetNames.UITexture(ad)}.png";
            if (!File.Exists(yol))
            {
                File.WriteAllBytes(yol, uret().EncodeToPNG());
                AssetDatabase.ImportAsset(yol);
                var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
                imp.textureType = TextureImporterType.Default; imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
                imp.textureCompression = TextureImporterCompression.Uncompressed; imp.npotScale = TextureImporterNPOTScale.None;
                imp.wrapMode = tekrar ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                imp.filterMode = keskin ? FilterMode.Point : FilterMode.Bilinear;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        }

        static Sprite Sp(string ad)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>($"{GORSEL}/{AssetNames.Sprite(ad)}.png");
            if (s == null) Debug.LogError("[UIBuilder] görsel yok: " + ad);
            return s;
        }

        static readonly Dictionary<string, Font> fontlar = new Dictionary<string, Font>();
        static Font Fnt(string dosya)
        {
            if (fontlar.TryGetValue(dosya, out var f) && f != null) return f;
            f = AssetDatabase.LoadAssetAtPath<Font>($"{FONT}/{dosya}.ttf");
            if (f == null) Debug.LogError("[UIBuilder] font yok: " + dosya);
            return fontlar[dosya] = f;
        }

        static Font FontSec(string aile, int kalin, bool italik)
        {
            switch (aile)
            {
                case "Alfa Slab One": return Fnt("AlfaSlabOne-Regular");
                case "Sofia Sans Extra Condensed": return Fnt(italik ? "SofiaSansExtraCondensed-BlackItalic" : "SofiaSansExtraCondensed-Black");
                case "Bitcount Single": return Fnt(kalin >= 550 ? "BitcountSingle-SemiBold" : "BitcountSingle-Regular");
                case "Jersey 15": case "Jersey 10": return Fnt("Jersey15-Regular");
                case "Handjet": return Fnt("Handjet-SemiBold");
                case "Tinos": return Fnt(italik ? "Tinos-Italic" : kalin >= 600 ? "Tinos-Bold" : "Tinos-Regular");
                case "Black Ops One": return Fnt("BlackOpsOne-Regular");
                case "Mansalva": return Fnt("Mansalva-Regular");
                case "Anton": return Fnt("Anton-Regular");
                case "IBM Plex Mono": return Fnt(kalin >= 700 ? "IBMPlexMono-Bold" : kalin >= 600 ? "IBMPlexMono-SemiBold" : "IBMPlexMono-Medium");
                case "VT323": return Fnt("VT323-Regular");
                case "Caveat": return Fnt("Caveat-Bold");
                case "Abril Fatface": return Fnt("AbrilFatface-Regular");
                case "Old Standard TT": return Fnt("OldStandardTT-Regular");
                case "Courier Prime": return Fnt("CourierPrime-Regular");
                default: return Fnt("BitcountSingle-Regular");
            }
        }

        // ===================== Yerleşim yardımcıları =====================

        static Element O(string ad)
        {
            if (!J.TryGetValue(ad, out var o)) throw new Exception("[UIBuilder] yerleşimde yok: " + ad);
            return o;
        }

        static Color Rk(float[] c) => c == null || c.Length < 4 ? Color.clear : new Color(c[0], c[1], c[2], c[3]);

        /// <summary>Tasarımdaki 1920x1080'lik ekran kökü (ortada, yüksekliğe göre ölçeklenir).</summary>
        static RectTransform Ekran(Transform ebeveyn, string ad)
        {
            var r = UI.Kutu(ebeveyn, ad);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(W, H);
            r.anchoredPosition = Vector2.zero;
            orijin[r] = Vector2.zero;
            ekran = r;
            B.Kaydet(ad, r.gameObject);
            return r;
        }

        static Vector2 Orijin(RectTransform r) => orijin.TryGetValue(r, out var v) ? v : Vector2.zero;

        static RectTransform UstBul(Element o) => !string.IsNullOrEmpty(o.ust) && kap.TryGetValue(o.ust, out var u) ? u : ekran;

        /// <summary>Sayfa koordinatıyla (sol-üst, piksel) ebeveynin içine yerleştirir; dönüş merkez etrafında.</summary>
        static void Konum(RectTransform r, RectTransform ebeveyn, float x, float y, float w, float h, float aci = 0)
        {
            var o = Orijin(ebeveyn);
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x - o.x + w / 2, -(y - o.y + h / 2));
            r.localEulerAngles = new Vector3(0, 0, -aci);
            orijin[r] = new Vector2(x, y);
        }

        static RectTransform Kutu(string ad, RectTransform ebeveyn, float x, float y, float w, float h, float aci = 0, bool kaydet = true)
        {
            var r = UI.Kutu(ebeveyn, ad);
            Konum(r, ebeveyn, x, y, w, h, aci);
            if (kaydet) B.Kaydet(ad, r.gameObject);
            return r;
        }

        /// <summary>Düz renkli dörtgen (sayfa koordinatıyla).</summary>
        static Image Panel(string ad, RectTransform ebeveyn, float x, float y, float w, float h, Color renk, float aci = 0, bool kaydet = true)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h, aci, kaydet);
            var im = r.gameObject.AddComponent<Image>();
            im.color = renk; im.raycastTarget = false;
            return im;
        }

        /// <summary>Dört kenar çizgisi.</summary>
        static RectTransform Cerceve(string ad, RectTransform ebeveyn, float x, float y, float w, float h, float k, Color renk)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h, 0, false);
            Panel("Top", r, x, y, w, k, renk, 0, false);
            Panel("Bottom", r, x, y + h - k, w, k, renk, 0, false);
            Panel("Left", r, x, y, k, h, renk, 0, false);
            Panel("Right", r, x + w - k, y, k, h, renk, 0, false);
            B.Kaydet(ad, r.gameObject);
            return r;
        }

        /// <summary>Tasarımdaki data-p parçası: boyut = öğenin kutusu, resim gölgesi taşacak kadar dolgulu.</summary>
        static RectTransform Parca(string ad, RectTransform ebeveyn = null, string kayitAdi = null, float? x = null, float? y = null, float? aci = null)
        {
            var o = O(ad);
            var ust = ebeveyn != null ? ebeveyn : UstBul(o);
            var r = Kutu(kayitAdi ?? ad, ust, x ?? o.x, y ?? o.y, o.w, o.h, aci ?? o.aci);
            var resim = UI.Kutu(r, "Resim");
            resim.anchorMin = Vector2.zero; resim.anchorMax = Vector2.one; resim.pivot = new Vector2(0.5f, 0.5f);
            resim.offsetMin = new Vector2(-o.pad, -o.pad); resim.offsetMax = new Vector2(o.pad, o.pad);
            var im = resim.gameObject.AddComponent<Image>();
            im.sprite = Sp(ad); im.raycastTarget = false;
            kap[kayitAdi ?? ad] = r;
            if (x == null && y == null) kap[ad] = r;
            return r;
        }

        /// <summary>Ekranı kaplayan arka plan resmi (ekran oranı farklıysa taşar, kenarlar boş kalmaz).</summary>
        static void ArkaPlan(string ad, Transform ebeveyn)
        {
            var r = UI.Kutu(ebeveyn, ad);
            UI.Gerdir(r);
            r.SetAsFirstSibling();
            var im = r.gameObject.AddComponent<Image>();
            im.sprite = Sp(ad); im.raycastTarget = false; im.preserveAspect = false;
            r.gameObject.AddComponent<BackgroundCover>();
        }

        /// <summary>Tam ekran renk katmanını üstten ve alttan yarım ekran taşırır: 16:9'dan dar ekranda (4:3) şerit açık kalmaz.</summary>
        static void DikeyTasir(RectTransform r) { r.offsetMin = new Vector2(0, -H / 2); r.offsetMax = new Vector2(0, H / 2); }

        /// <summary>Tam ekran yarı saydam perde (faks ve duraklatmada oyun görüntüsünü karartır).</summary>
        static void Perde(Transform ebeveyn, Color renk)
        {
            var im = UI.Panel(ebeveyn, renk, "Perde");
            UI.Gerdir(im.rectTransform); DikeyTasir(im.rectTransform);
            im.rectTransform.SetAsFirstSibling();
            im.raycastTarget = true;
        }

        static float DogalSatir(Font f, float boyut) => f == null || f.fontSize == 0 ? boyut * 1.2f : f.lineHeight / (float)f.fontSize * boyut;

        /// <summary>Tasarımdaki data-y öğesi: yazı tipi, boyut, renk, hizalama ve yer tasarımdan gelir.</summary>
        static Text Yazi(string ad, RectTransform ebeveyn = null, string kayitAdi = null, float dx = 0, float dy = 0, string metin = null)
        {
            var o = O(ad);
            var ust = ebeveyn != null ? ebeveyn : UstBul(o);
            float x = o.ix + dx, y = o.iy + dy, w = o.iw, h = o.ih;
            if (o.gen > 0)
            {
                if (o.sag) x = x + w - o.gen; else if (o.orta) x = x + w / 2 - o.gen / 2;
                w = o.gen;
            }
            var font = FontSec(o.font, o.kalinlik, o.italik);
            bool cok = o.ustHiza || h > o.satir * 1.6f;
            float dogal = DogalSatir(font, o.boyut);
            if (!cok)
            {
                float lh = Mathf.Max(h, o.satir, dogal);
                y -= (lh - h) / 2; h = lh;
            }
            var r = Kutu(kayitAdi ?? ad, ust, x, y, Mathf.Max(w, 2), Mathf.Max(h, 2), o.aci);
            var t = r.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = Mathf.RoundToInt(o.boyut);
            t.color = Rk(o.renk);
            t.supportRichText = true;
            t.raycastTarget = false;
            bool sag = o.sag || o.hiza == "right" || o.hiza == "end";
            bool orta = o.orta || o.hiza == "center";
            t.alignment = cok
                ? (sag ? TextAnchor.UpperRight : orta ? TextAnchor.UpperCenter : TextAnchor.UpperLeft)
                : (sag ? TextAnchor.MiddleRight : orta ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft);
            t.horizontalOverflow = cok ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = cok ? o.satir / dogal : 1;
            if (cok && o.satir > dogal) r.anchoredPosition -= new Vector2(0, (o.satir - dogal) / 2);
            if (o.buyuk) r.gameObject.AddComponent<Uppercase>();
            string m = metin ?? o.metin;
            t.text = o.buyuk ? m.ToUpper(new System.Globalization.CultureInfo("tr-TR")) : m;
            return t;
        }

        /// <summary>Yazı tipi ve boyutu verilen, tasarımda karşılığı olmayan yazı.</summary>
        static Text YaziYap(string ad, RectTransform ebeveyn, float x, float y, float w, float h, string font, int boyut, Color renk,
            TextAnchor hiza = TextAnchor.MiddleLeft, string metin = "", bool kaydet = true)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h, 0, kaydet);
            var t = r.gameObject.AddComponent<Text>();
            t.font = Fnt(font); t.fontSize = boyut; t.color = renk; t.alignment = hiza;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true; t.raycastTarget = false; t.text = metin;
            return t;
        }

        /// <summary>Tıklanabilir yap: üstüne gelince seçilir, tıklayınca Hud.FareTik çağrılır.</summary>
        static void Dugme(RectTransform r, string ad, int sira = 0)
        {
            var g = r.GetComponent<Graphic>();
            if (g == null) { var im = r.gameObject.AddComponent<Image>(); im.color = new Color(0, 0, 0, 0); g = im; }
            g.raycastTarget = true;
            var d = r.gameObject.AddComponent<UIButtonHandler>();
            d.ad = ad; d.sira = sira;
        }

        /// <summary>Saydam, tıklanabilir alan.</summary>
        static RectTransform Alan(string ad, RectTransform ebeveyn, float x, float y, float w, float h, string dugmeAdi, int sira = 0)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h);
            Dugme(r, dugmeAdi, sira);
            return r;
        }

        /// <summary>Dokuz dilimli resim (tuş, fiş).</summary>
        static Image Dilimli(string ad, RectTransform ebeveyn, string gorsel, float x, float y, float w, float h, float olcek = 1)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h);
            var im = r.gameObject.AddComponent<Image>();
            im.sprite = Sp(gorsel); im.type = Image.Type.Sliced; im.raycastTarget = false;
            im.pixelsPerUnitMultiplier = olcek;
            return im;
        }

        /// <summary>Tuş başlığı (bej klavye tuşu) + üstündeki yazı.</summary>
        static Text Tus(string ad, RectTransform ebeveyn, float x, float y, float h, string etiket, int boyut)
        {
            float w = Mathf.Max(h, boyut * 0.62f * etiket.Length + boyut * 0.8f);
            // ortak.tus: 64x44'lük tuş, her yanda 64 piksel gölge dolgusu; tuş yüksekliğine göre ölçeklenir
            float s = h / 44f;
            var im = Dilimli(ad, ebeveyn, "ortak.tus", x - 64 * s, y - 64 * s, w + 128 * s, h + 128 * s, 1f / s);
            var t = YaziYap(ad + ".yazi", (RectTransform)im.transform, x, y - 1, w, h, "BitcountSingle-SemiBold", boyut, new Color(0.13f, 0.13f, 0.13f), TextAnchor.MiddleCenter, etiket);
            return t;
        }

        /// <summary>Daire dokusu: dolgu ve kenar.</summary>
        static Texture2D DaireUret(int n, Color dolgu, Color kenar, float kalinlik)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            float r = n / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    float a = Mathf.Clamp01(r - d);
                    var c = d > r - kalinlik ? kenar : dolgu;
                    c.a *= a;
                    px[y * n + x] = c;
                }
            t.SetPixels(px); t.Apply();
            return t;
        }

        static RawImage DokuResim(string ad, RectTransform ebeveyn, Texture doku, float x, float y, float w, float h, Color renk, float aci = 0)
        {
            var r = Kutu(ad, ebeveyn, x, y, w, h, aci);
            var ri = r.gameObject.AddComponent<RawImage>();
            ri.texture = doku; ri.color = renk; ri.raycastTarget = false;
            return ri;
        }

        static RectTransform Tam(string ad, RectTransform ebeveyn)
        {
            var r = UI.Kutu(ebeveyn, ad);
            UI.Gerdir(r);
            B.Kaydet(ad, r.gameObject);
            return r;
        }

        /// <summary>HUD öğesini en yakın köşeye bağlar (farklı ekran oranlarında köşede kalsın).</summary>
        static void KoseyeBagla(RectTransform r)
        {
            // r, 1920x1080 ekran köküne sol-üstten bağlı; merkezini bul
            Vector2 merkez = new Vector2(r.anchoredPosition.x, H + r.anchoredPosition.y);
            float ax = merkez.x < W * 0.34f ? 0 : merkez.x > W * 0.66f ? 1 : 0.5f;
            float ay = merkez.y < H * 0.34f ? 0 : merkez.y > H * 0.66f ? 1 : 0.5f;
            r.anchorMin = r.anchorMax = new Vector2(ax, ay);
            r.anchoredPosition = merkez - new Vector2(ax * W, ay * H);
        }

        static string Buyuk(string s) => s.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
    }
}

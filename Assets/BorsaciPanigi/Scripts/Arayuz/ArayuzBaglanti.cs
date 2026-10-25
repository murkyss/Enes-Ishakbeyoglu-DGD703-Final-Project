using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BorsaciPanigi
{
    [Serializable]
    public class ArayuzParca
    {
        public string ad;
        public GameObject nesne;
    }

    /// <summary>
    /// Yeni arayüz (Resources/Arayuz.prefab). "Borsacı Paniği → Arayüzü Kur" tasarım dosyalarından kurar;
    /// her parça adıyla burada kayıtlıdır, Hud.cs oyun sırasında adla bulup günceller.
    /// Prefab'ı açıp yerleri, renkleri ve yazıları elle de değiştirebilirsin (yeniden kurulmadıkça korunur).
    /// </summary>
    public class ArayuzBaglanti : MonoBehaviour
    {
        public const string PREFAB = "Arayuz";

        [Header("Katmanlar")]
        public RawImage oyunGoruntu;
        public RawImage tarama;
        public RectTransform ekranKoku;

        [Header("Görseller")]
        [Tooltip("MekanTur sırasıyla: Ofis, Garaj, KontrolOdasi, Havalimani")] public Texture[] mekanFotolari;
        [Tooltip("0: CEO jette, 1: polis baskını")] public Texture[] gazeteFotolari;
        [Tooltip("0: baskın, 1: mesai bitti, 2: işlem yasağı")] public Sprite[] damgalar;
        [Tooltip("Hikaye sahnelerinin fotoğrafları, Hikaye.GORSELLER sırasıyla")] public Texture[] hikayeGorselleri;
        [Tooltip("Görüntüyü soldurmak için (devre kesici, iflas anı, batmış şirket fotoğrafı)")] public Material doyumMateryali;

        [Header("Adlı parçalar")]
        public List<ArayuzParca> parcalar = new List<ArayuzParca>();

        Dictionary<string, GameObject> sozluk;
        readonly Dictionary<(string, Type), Component> onbellek = new Dictionary<(string, Type), Component>();

        public void Kaydet(string ad, GameObject go)
        {
            parcalar.RemoveAll(p => p.ad == ad);
            parcalar.Add(new ArayuzParca { ad = ad, nesne = go });
            if (sozluk != null) sozluk[ad] = go;
            onbellek.Clear();
        }

        public GameObject G(string ad)
        {
            if (sozluk == null)
            {
                sozluk = new Dictionary<string, GameObject>();
                foreach (var p in parcalar) if (p.nesne != null) sozluk[p.ad] = p.nesne;
            }
            if (sozluk.TryGetValue(ad, out var go)) return go;
            Debug.LogWarning("[Arayüz] parça yok: " + ad);
            return null;
        }

        public bool Var(string ad)
        {
            if (sozluk == null) { sozluk = new Dictionary<string, GameObject>(); foreach (var p in parcalar) if (p.nesne != null) sozluk[p.ad] = p.nesne; }
            return sozluk.ContainsKey(ad);
        }

        public T C<T>(string ad) where T : Component
        {
            if (onbellek.TryGetValue((ad, typeof(T)), out var c)) return (T)c;
            var go = G(ad);
            var k = go != null ? go.GetComponent<T>() : null;
            if (k == null && go != null) k = go.GetComponentInChildren<T>(true);
            onbellek[(ad, typeof(T))] = k;
            return k;
        }

        public Text T(string ad) => C<Text>(ad);
        public RectTransform R(string ad) => (RectTransform)G(ad)?.transform;
        public Image I(string ad) => C<Image>(ad);

        /// <summary>Prefab'ı yükler ve sahneye koyar (yoksa null).</summary>
        public static ArayuzBaglanti Olustur()
        {
            var p = Resources.Load<ArayuzBaglanti>(PREFAB);
            if (p == null) return null;
            var a = Instantiate(p);
            a.name = PREFAB;
            if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            return a;
        }
    }
}

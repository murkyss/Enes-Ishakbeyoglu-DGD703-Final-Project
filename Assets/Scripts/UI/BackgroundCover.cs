using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Menü arka planı (masa, mantar pano) ekran oranı ne olursa olsun bütün ekranı kaplar; 16:9 dışında
    /// kenarlardan oyun sahnesi görünmez. Görüntü oranı korunur, taşan kısım kırpılır.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class BackgroundCover : MonoBehaviour
    {
        public Vector2 tasarim = new Vector2(1920, 1080);
        RectTransform r, kok;
        Vector2 sonBoy;

        void OnEnable() { r = (RectTransform)transform; Ayarla(true); }
        void LateUpdate() => Ayarla(false);

        void Ayarla(bool zorla)
        {
            if (kok == null)
            {
                var c = GetComponentInParent<Canvas>();
                if (c == null) return;
                kok = (RectTransform)c.rootCanvas.transform;
            }
            Vector2 boy = kok.rect.size;
            if (!zorla && boy == sonBoy) return;
            sonBoy = boy;
            float k = Mathf.Max(boy.x / tasarim.x, boy.y / tasarim.y, 1);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = tasarim * k;
        }
    }
}

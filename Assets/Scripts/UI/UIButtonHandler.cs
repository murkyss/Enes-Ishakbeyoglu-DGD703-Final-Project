using UnityEngine;
using UnityEngine.EventSystems;

namespace BorsaciPanigi
{
    /// <summary>Fareyle seçilip tıklanan arayüz öğesi (menü satırı, düğme, şirket kartı). Ne yapacağını Hud.cs adından bilir.</summary>
    public class UIButtonHandler : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        public string ad;
        public int sira;

        public void OnPointerEnter(PointerEventData e) => Hud.FareUstunde(ad, sira);
        public void OnPointerClick(PointerEventData e) => Hud.FareTik(ad, sira, e);
    }
}

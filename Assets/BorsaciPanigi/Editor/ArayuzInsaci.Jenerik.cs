using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi.EditorAraclari
{
    public static partial class ArayuzInsaci
    {
        // ===================== Emeği geçenler: Mali Polis soruşturma dosyası =====================
        static void JenerikKur(RectTransform kok)
        {
            var e = Ekran(kok, "jenerik");
            var siyah = UI.Panel(e, Color.black, "Siyah"); UI.Gerdir(siyah.rectTransform);
            siyah.rectTransform.offsetMin = new Vector2(-2000, -2000); siyah.rectTransform.offsetMax = new Vector2(2000, 2000);
            ArkaPlan("hik.arka", e);
            siyah.rectTransform.SetAsFirstSibling();
            Parca("jen.kagit");
            var m = Yazi("jen.metin");
            m.supportRichText = true; m.alignment = TextAnchor.UpperLeft;
            m.horizontalOverflow = HorizontalWrapMode.Wrap; m.verticalOverflow = VerticalWrapMode.Overflow;
            m.text = "";
            Yazi("jen.ipucu");
            Alan("jen.alan", e, 0, 0, W, H, "jen.tik");
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Oyun içi ekranların (borsa, monitörler, terminal, TV, kapı camı, poster) parçaları.
    /// "Sahneyi Kur" doldurur; ScreenDisplays.cs oyun sırasında bunları günceller.
    /// </summary>
    public class ScreenBindings : MonoBehaviour
    {
        [Header("Borsa ekranı")]
        public UIShape borsaSekil;
        public UIShape borsaUst;
        public CanvasGroup borsaGrup;
        public Text bSaat, bFiyat, bOk, bDegisim, bUstEt, bSifirEt, bBolge, bHiz, bAlarm, bUps;

        [Header("Bilgisayarlar")]
        public UIShape[] pcSekil = new UIShape[3];
        public GameObject[] pcHaber = new GameObject[3];
        public GameObject[] pcNormal = new GameObject[3];
        public Text[] pcManset = new Text[3];
        public Text[] pcPaylasim = new Text[3];

        [Header("Terminal, TV, kapı, poster")]
        public UIShape terminalSekil;
        public GameObject terminalGrup;
        public Text terminalDurum;
        public UIShape tvSekil;
        public GameObject tvGrup;
        public Text tvKayan;
        public RawImage kapiBuzlu;
        public RawImage kapiSiluet;
        public UIShape posterSekil;

        [Header("Şirkete özel yazılar (bölüm seçilince değişir)")]
        public Text bSirket;
        public Text[] pcAg = new Text[3];
        public Text[] pcTaslak = new Text[3];
        public Text kapiSirket, kapiAlt;

        [Header("Havalimanı kalkış panosu")]
        public UIShape panoSekil;
        public Text[] panoSatir = new Text[4];
    }
}

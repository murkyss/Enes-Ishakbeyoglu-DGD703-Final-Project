using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Oyun içi ekranların (borsa, monitörler, terminal, TV, kapı camı, poster) parçaları.
    /// "Sahneyi Kur" doldurur; Ekranlar.cs oyun sırasında bunları günceller.
    /// </summary>
    public class EkranBaglanti : MonoBehaviour
    {
        [Header("Borsa ekranı")]
        public UISekil borsaSekil;
        public UISekil borsaUst;
        public CanvasGroup borsaGrup;
        public Text bSaat, bFiyat, bOk, bDegisim, bUstEt, bSifirEt, bBolge, bHiz, bAlarm, bUps;

        [Header("Bilgisayarlar")]
        public UISekil[] pcSekil = new UISekil[3];
        public GameObject[] pcHaber = new GameObject[3];
        public GameObject[] pcNormal = new GameObject[3];
        public Text[] pcManset = new Text[3];
        public Text[] pcPaylasim = new Text[3];

        [Header("Terminal, TV, kapı, poster")]
        public UISekil terminalSekil;
        public GameObject terminalGrup;
        public Text terminalDurum;
        public UISekil tvSekil;
        public GameObject tvGrup;
        public Text tvKayan;
        public RawImage kapiBuzlu;
        public RawImage kapiSiluet;
        public UISekil posterSekil;

        [Header("Şirkete özel yazılar (bölüm seçilince değişir)")]
        public Text bSirket;
        public Text[] pcAg = new Text[3];
        public Text[] pcTaslak = new Text[3];
        public Text kapiSirket, kapiAlt;

        [Header("Havalimanı kalkış panosu")]
        public UISekil panoSekil;
        public Text[] panoSatir = new Text[4];
    }
}

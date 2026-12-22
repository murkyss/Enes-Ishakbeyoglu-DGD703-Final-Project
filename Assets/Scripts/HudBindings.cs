using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Arayüz parçaları (HUD, pager, menü, duraklatma, oyun sonu). "Sahneyi Kur" doldurur;
    /// Hud.cs oyun sırasında bunları günceller. Yerlerini ve renklerini sahnede değiştirebilirsin.
    /// </summary>
    public class HudBindings : MonoBehaviour
    {
        [Header("Görüntü katmanları")]
        public RawImage oyunGoruntu;
        public RawImage alarmKatman;
        public RawImage tarama;

        [Header("HUD")]
        public RectTransform hud;
        public RawImage nisangah;
        public Texture2D noktaDoku, cerceveDoku;
        public Text ipucu, bildirim, suphe, elde;
        public Image altyaziArka, alarmArka;
        public Text altyaziYazi, alarmYazi;

        [Header("Pager")]
        public Text pFiyat;
        public Text pOk, pBolge, pSure, pElektrik;
        public RectTransform pIbre;

        [Header("Ekranlar")]
        public GameObject menu;
        public GameObject duraklat;
        public GameObject son;
        public Text menuAlt, sonBaslik, sonAlt, sonMetin;
        public RectTransform sonTablo;
        public Button baslaDugme, devamDugme, tekrarDugme;

        [Header("Holding şeması ve faks")]
        [Tooltip("Şirket satırları oyun başlarken buraya dizilir")] public RectTransform menuSema;
        public GameObject faks;
        public RectTransform faksKagit;
        public Text faksUst, faksKonu, faksMetin, faksKurallar, faksImza;
        public Button faksBaslaDugme, faksGeriDugme;

        [Header("Oyun sonu gazetesi")]
        public GameObject sonGazete;
        public Text sonGazeteAd, sonManset, sonYildiz;
        public Button sonrakiDugme, semaDugme;
    }
}

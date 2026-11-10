namespace BorsaciPanigi
{
    /// <summary>
    /// Oyun içi müziğin katmanları (OyunMuzigi.cs) çöküş hızına göre:
    /// yeşil → yalnızca sakin; sarı (kontrollü çöküş) → bas ve hafif ritim eklenir; sınır aşıldı → gerilim yarım;
    /// Mali Polis alarmı → gerilim tam (siren yerine). Molada, telefonda ve karanlıkta kısılır. Online'da herkes kendi aynasından çalar.
    /// </summary>
    public partial class Oyun
    {
        void MuzikGuncelle()
        {
            if (bolumler == null || bolumler.Length == 0) return;
            OyunMuzigi.Hazirla(Bolum.no);   // menüde, şemada ve faksta bile: oyun başlayınca hazır olsun
            if (oyun.durum != "oyun" && oyun.durum != "duraklat") { OyunMuzigi.Hedef(0, 0, 0, 0); return; }

            string b = oyun.Bolge(A, oyun.gHiz);
            bool durdu = oyun.durdurma > 0;
            var (sakin, nabiz, gerilim) =
                oyun.alarm && !durdu ? (0.55f, 1f, 1f)
                : b == "kirmizi" && !durdu ? (0.7f, 1f, 0.55f)   // sınır aşıldı: polis henüz yok
                : durdu ? (0.9f, 0.3f, 0f)                       // devre kesici: fiyat donmuş
                : b == "sari" ? (0.9f, 0.8f, 0f)
                : (1f, 0f, 0f);
            float genel = oyun.durum == "duraklat" || Hud.Ekran != "oyun" ? 0.35f
                : oyun.hatKalan > 0 ? 0.6f
                : !oyun.elektrik ? 0.75f : 1f;
            OyunMuzigi.Hedef(sakin, nabiz, gerilim, genel);
        }
    }
}

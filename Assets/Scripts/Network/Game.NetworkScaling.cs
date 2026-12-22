using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Oyuncu sayısıyla ölçek (yol haritası 7. adım; rapor: "Dört bölüm online'da birer 'herkes dursun' anına dönüşüyor").
    /// Sarı bandın genişliği sabit kalır (oyunun çekirdeği o); değişenler: botların hisseyi yukarı itişi, dosya ve damacana
    /// miktarı, ödül haberinin ve müfettişin sıklığı. Tek kişide (N = 1) bölümün kendi ayarı olduğu gibi kullanılır.
    /// Herkes aynı N ile aynı kopyayı üretir (kurucu vardiya mesajında yollar): istemcinin iki ayna arası tahmini de tutar.
    /// Sayılar ilk tahmin; oyun testiyle ayarlanacak.
    /// </summary>
    public partial class Game
    {
        /// <summary>Bölüm ayarının N kişilik kopyası (bölüm varlığı değişmez).</summary>
        public static GameSettings OlcekliAyar(GameSettings t, int n)
        {
            var a = JsonUtility.FromJson<GameSettings>(JsonUtility.ToJson(t));
            if (n <= 1) return a;
            int e = n - 1;
            // Botlar her ek oyuncu için 0,2 $/sn daha iter (rapor: 0,22 + 0,2·(N−1))
            a.botYukselis = t.botYukselis + 0.2f * e;
            // Her oyuncuya iş düşsün: dosya ve damacana daha sık, aynı anda daha çok dosya
            float bol = 1 + 0.5f * e;
            a.dosyaAralik = t.dosyaAralik / bol;
            a.dosyaMax = t.dosyaMax + 2 * e;
            a.damacanaGelis = t.damacanaGelis / bol;
            // Frenleyen ödül haberi ve müfettiş biraz daha sık
            float sik = 1 + 0.25f * e;
            a.odulIlk = t.odulIlk / sik; a.odulAralik = t.odulAralik / sik;
            a.mufettisIlk = t.mufettisIlk / sik; a.mufettisAralik = t.mufettisAralik / sik;
            return a;
        }

        public GameSettings TestAyar => ayar;
    }
}

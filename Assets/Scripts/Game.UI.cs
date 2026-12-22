namespace BorsaciPanigi
{
    /// <summary>Ayarlar ekranının oyuna etkileri.</summary>
    public partial class Game
    {
        /// <summary>Tercihler değişince: iç çözünürlük yeniden kurulur (fare, sarsıntı ve ses her kare okunur).</summary>
        public void TercihleriUygula()
        {
            if (anaKamera != null && tutKamera != null && bolumler != null) RtKontrol();
        }
    }
}

# Borsacı Paniği: Hisseleri Çökert!

"Kontrollü Çöküş" temalı game jam demosu. 1999, tüplü monitörlü bir borsa ofisi: CEO kaçtı, mesai bitmeden
şirketin hissesini $100'dan $0'a indirmen lazım. Ama çok hızlı düşerse Mali Polis "manipülasyon" der,
çok yavaş düşerse mesai biter. Birinci şahıs, PSX görünümlü, tek odalı kaos.

## Çalıştırma

- **Unity sürümü:** 6000.6.7f1 (Built-in Render Pipeline)
- Projeyi Unity Hub'dan aç, `Assets/BorsaciPanigi/Sahne/BorsaciPanigi.unity` sahnesinde **Play**'e bas.
- Mac uygulaması üretmek için: üst menü **Borsacı Paniği → Mac için Derle** (çıktı `Builds/` klasörüne).

## Kontroller

| Tuş | İş |
| --- | --- |
| WASD / Shift | yürü / koş |
| Fare | bak |
| E | al, kullan, telefonu aç |
| Sol tık | fırlat, klavyeyi yumrukla, anahtarla vur |
| Q | elindekini bırak |
| F | el feneri |
| M | ses aç/kapa |
| Esc | duraklat |

## Nasıl oynanır

- **Sabotaj:** gizli dosyaları öğütücüye at, bilgisayarlarda klavyeyi yumruklayıp sahte haber bas,
  damacanayı sunuculara fırlat (şartel atabilir).
- **Fren:** alarm çalınca kırmızı telefonu aç; terminalden hisse geri alımı yap.
- **Kaos:** öğütücü sıkışır (İngiliz anahtarıyla vur), TV'den "ödül aldı" haberi çıkar,
  elektrik kesilir (sunucu odasındaki şartel), müfettiş buzlu camdan bakar (elinde kaçak eşya olmasın).

## Kod yapısı

Her şey koddan kurulur; sahnede tek bir `BorsaciPanigi` nesnesi var.

| Dosya | İçerik |
| --- | --- |
| `Scripts/Oyun.cs` | Denge ayarları (Inspector'dan değiştirilebilir), borsa ekonomisi, olaylar, oyun akışı |
| `Scripts/Oyun.Sahne.cs` | Ofis, sunucu odası, çarpışmalar, etkileşim noktaları |
| `Scripts/Oyun.Etkilesim.cs` | Al / bırak / fırlat, sabotaj ve fren eylemleri |
| `Scripts/Oyun.Cizim.cs` | Kameralar, düşük çözünürlüklü render, ışıklar, dinamik nesneler |
| `Scripts/Ekranlar.cs` | Borsa ekranı, monitörler, TV, kapı camı, poster |
| `Scripts/Hud.cs` | HUD, menüler, oyun sonu ekranı |
| `Scripts/Ses.cs` | Dosyasız, koddan sentezlenen sesler |
| `Scripts/Konusma.cs` | macOS `say` (Yelda) ile Türkçe replikler |
| `Resources/BorsaciPSX.shader` | PSX titremesi, dither, özel ışık hesabı |
| `Scripts/Oyun.Test.cs` | `-otomatikTest <klasör>` argümanıyla senaryo testi + ekran görüntüsü |

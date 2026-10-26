# Borsacı Paniği: Hisseleri Çökert!

"Kontrollü Çöküş" temalı game jam demosu. 1999, tüplü monitörlü bir borsa ofisi: CEO kaçtı, mesai bitmeden
şirketin hissesini $100'dan $0'a indirmen lazım. Ama çok hızlı düşerse Mali Polis "manipülasyon" der,
çok yavaş düşerse mesai biter. Birinci şahıs, PSX görünümlü, tek odalı kaos.

## Çalıştırma

- **Unity sürümü:** 6000.6.7f1 (Built-in Render Pipeline)
- Projeyi Unity Hub'dan aç, `Assets/BorsaciPanigi/Sahne/BorsaciPanigi.unity` sahnesinde **Play**'e bas.
- Arayüzü (şema, faks, gazete) koddan yeniden üretmek için: **Borsacı Paniği → Sahneyi Sıfırdan Kur**.
  Bu, eksik bölüm varlıklarını da `Resources/Bolumler/` altına yazar (var olanlara dokunmaz). Eski ofis baştan kurulur;
  elle düzenlenen Cuma 17:57 haritası yeniden kurulmaz, ona yalnızca hedefli düzeltmeler uygulanır (aşağıda).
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
| Esc | duraklat (devam ya da ana menüye dön) |

## Nasıl oynanır

- **Sabotaj:** gizli dosyaları öğütücüye at, bilgisayarlarda klavyeyi yumruklayıp sahte haber bas,
  damacanayı sunuculara fırlat (şartel atabilir).
- **Fren:** alarm çalınca kırmızı telefonu aç; terminalden hisse geri alımı yap.
- **Kaos:** öğütücü sıkışır (İngiliz anahtarıyla vur), TV'den "ödül aldı" haberi çıkar,
  elektrik kesilir (sunucu odasındaki şartel), müfettiş buzlu camdan bakar (elinde kaçak eşya olmasın).
- **Alarm:** kırmızıda 5 sn kalırsan Mali Polis basar. Kırmızı telefon çöküşü yavaşlatır ama 45 sn'de bir çalar.
- **Devre kesici:** kırmızıya ilk girişte işlemler 8 sn durur (fiyat donar, mesai akar). Hak bitince kırmızı doğrudan alarm.
- **SPK tedbirleri:** müfettiş her gördüğünde sıradaki tedbir gelir: brüt takas (geri alım yavaşlar),
  tek fiyat (ekranlar 10 sn'de bir güncellenir); 3. şüphe işlem yasağı, oyun biter.
- **İçeri giren müfettiş:** 2. bölümden itibaren elektrik kesilince elinde fenerle, devriye bölümünde aralıklarla içeri girer
  (1. bölümde hiç girmez; orada zorluğu Mali Polis taşır).
  Odaları bağlayan bir yol ağında ya rastgele bir rota çizer ya da oyuncuyu takip eder. Elde kaçak eşya görürse 1,
  sabotaj (yumruk, öğütme, kaçak fırlatma) görürse 2 şüphe yazar ve rapor için çıkışa koşar. Cam bölmelerin ardını göremez;
  fenerle görüşü dar ve kısadır. 2-4. bölümlerde müfettiş gelirken (sağda AYAK SESLERİ)
  boş bir masaya oturabilirsin (sandalyeye bak, E); o gidene kadar kalkılmaz, gidince kendiliğinden kalkarsın. Oturuyorsan kısa
  bir tur atıp çıkar, ayaktaysan yarım dakika peşine düşüp hesap sorar (`Scripts/Oyun.Oturma.cs`). 2. bölümün başında kısa bir
  eğitim notu bunu anlatır ve sandalyede müfettiş beklemeden deneme oturuşu yaptırır; 1. bölümde oturma yok. Gizli dosyalar bir modelin içine doğmaz (doğmadan önce yer denetlenir). Pakette yürüme klibi olmadığından adımları koddan atılır (`Scripts/MufettisYuruyus.cs`).
  Fener açıkken sağ eliyle göğüs hizasında önünde tutar ve ışık bu fenerden çıkar.

## Ana menü

"Mesaiye devam" holding şemasını açar (bölüm her zaman şemadan seçilir, sıradaki şirket seçili gelir).
"Online mod" şimdilik kapalı bir seçenek: seçilemez, tıklanınca yalnızca boş bip.

## Kapıdaki gölge

Buzlu camdaki gölge müfettiş modelinin kendisinden üretilir: sahne kurulumu modeli kolları yanda önden rasterleyip
`Resources/MufettisSiluet.png` olarak kaydeder (dosya varsa yeniden üretmez; model değişirse dosyayı silip sahneyi yeniden kurun).

## Bahamalar Kataloğu (market)

Her şirkette ilk kez kazanılan yıldız Bahamalar hesabına komisyon yatırır: ★ batır $300 · ★★ sarıda kal $200 · ★★★ görev $300
(aynı yıldız iki kez ödenmez). Katalog "Sonraki şirket"ten önce ve holding şemasında `M` ile açılır; ısmarlanan malzeme kalıcıdır:

| Malzeme | Fiyat | Etkisi |
| --- | --- | --- |
| Canlı borsa grafiği | $300 | Pager'daki son 30 sn grafiği (almadan önce pager'da grafik yok) |
| Koridor aynası | $500 | Müfettişin ayak sesleri 2 sn önce duyulur |
| Kırmızı hat | $400 | Telefon beklemesi 45 yerine 30 sn |
| Yedek sigorta | $600 | Her şirkette bir fazla devre kesici hakkı |

Fiyatlar ve ödüller `Scripts/Market.cs`, ekran `Scripts/Hud.Market.cs`, tasarım `Tasarim/html/13_market.html`. Kayıt PlayerPrefs'te.

## Kampanya

Holding şemasındaki şirketler sırayla batırılır; bir şirket batınca sıradaki açılır. Her bölüm kaçan
CEO'nun faksıyla ve bölümün ayarından üretilen kural kartıyla açılır, ertesi günün gazete manşetiyle kapanır.

- **Yıldızlar:** ★ hisseyi $0'a indir · ★★ sarı bölgede %65 · ★★★ şirkete özel görev. Kayıt `PlayerPrefs`'te.
- **Yeni şirket:** Project penceresinde *Create → Borsacı Paniği → Bölüm*, `Resources/Bolumler/` altına koy,
  `no` alanıyla sırasını ver. Denge, metinler, görev ve faks hep bu varlıkta.
- İlk iki şirket eski ofiste (`Sahne/BorsaciPanigi.unity`), 3. ve 4. şirket ekibin "Cuma 17:57" planında
  (`Sahne/BorsaciPanigi_Atlas.unity`) geçer; bölüm seçilince doğru sahne yüklenir. Her şirket kendi dekorunu ve
  tek bir yeni kuralı getirir. Kural kartı faksta "YENİ" diye en üstte yazar.

| Bölüm | Mekan | Yeni kural |
| --- | --- | --- |
| İflas Holding (İFLS) | 1999 plaza ofisi | — (öğretici bölüm) |
| Patiköy.com (PTKY) | Garaj girişimi: kepenk, armut koltuklar, Çorap Köpek maskotu | **Modem kopması:** hat arada kopar; botlar ve terminal susar, hisse kendiliğinden kayar. Fişi sen de çekebilirsin |
| Kesintron Enerji (KSNT) | Cuma 17:57 planı, kontrol odası giydirmesi: şebeke haritası, konsol | **Planlı kesinti:** 0:55 ve 1:55'te 10 sn karanlık; hisse kayar, müfettiş göremez. Harita sararınca kesinti yakın |
| Firar Havayolları (FRAR) | Cuma 17:57 planı, havalimanı giydirmesi: kalkış panosu, pist camı | **Devriye:** müfettiş salonda yürür; görüş alanındayken sabotaj ya da kaçak eşya = şüphe. Sunucu odasını göremez |

## Kod yapısı

Her şey koddan kurulur; sahnede tek bir `BorsaciPanigi` nesnesi var.

| Dosya | İçerik |
| --- | --- |
| `Scripts/Oyun.cs` | Denge ayarları, borsa ekonomisi, devre kesici, olaylar, kampanya ve oyun akışı |
| `Scripts/BolumVerisi.cs` | Bir bölüm (şirket): denge, metinler, görev, faks, gazete manşetleri |
| `Scripts/Kampanya.cs` | Varsayılan şirketler ("Sahneyi Kur" bunlardan varlık üretir) |
| `Scripts/Kayit.cs` | Batırılan şirketler ve yıldızlar (PlayerPrefs) |
| `Scripts/Oyun.Mekan.cs` | Mekan giydirme (renk, ışık, dekor grubu) ve bölüm kuralları: modem, kesinti, devriye |
| `Editor/SahneInsaci.Mekan.cs` | Eski ofisteki garaj dekoru |
| `Editor/SahneInsaci.Atlas.cs` | Cuma 17:57 planı: CEO odası, çay ocağı, açık ofis, sunucu odası, arşiv; Kesintron ve Firar dekorları |
| `Scripts/Oyun.Sahne.cs` | Ofis, sunucu odası, çarpışmalar, etkileşim noktaları |
| `Scripts/Oyun.Etkilesim.cs` | Al / bırak / fırlat, sabotaj ve fren eylemleri |
| `Scripts/Oyun.Cizim.cs` | Kameralar, düşük çözünürlüklü render, ışıklar, dinamik nesneler |
| `Scripts/Ekranlar.cs` | Borsa ekranı, monitörler, TV, kapı camı, poster |
| `Scripts/Hud.cs` | HUD, holding şeması, faks, oyun sonu gazetesi |
| `Scripts/Ses.cs` | Dosyasız, koddan sentezlenen sesler; oyun içi ofis ortamı (uzaktan klavye, telefon, fotokopi, zımba, mırıltı; Ayarlar → Ofis sesleri) |
| `Scripts/MuzikSentez.cs` | Menü müziği: Re minör bürokrasi marşı (notalar dosyada, ses koddan; `Sesler/menuMuzigi.wav` silinirse yeniden üretilir) |
| `Scripts/Konusma.cs` | macOS `say` (Yelda) ile Türkçe replikler |
| `Resources/BorsaciPSX.shader` | PSX titremesi, dither, özel ışık hesabı |
| `Scripts/Oyun.Test.cs` | `-otomatikTest <klasör>` argümanıyla senaryo testi + ekran görüntüsü |

## Cuma 17:57 planı

Plan ve modeller ekibin blockout projesinden ([murkyss/Borsaci_Panigi](https://github.com/murkyss/Borsaci_Panigi)):
`BlockoutBuilder.cs` yerleşimi PSX kurucusuyla yeniden kuruldu. `Modeller/DosyaKutusu.fbx` ve `Modeller/KagitOgutucu.fbx`
`Dokular/Atlas/` dokularıyla PSX malzemesinde kullanılır. Hesap makinesi, kahve makinesi, CEO kasası ve faks şimdilik dekor.

Harita artık elle düzenlenir (`SahneKurulum.cs`). **Borsacı Paniği → Cuma 17:57 Haritasını Düzelt** (Sahneyi Kur da çağırır)
haritadaki eşyaların yerine ve biçimine dokunmadan `Editor/SahneInsaci.Duzelt.cs` düzeltmelerini uygular: bilgisayar ve
terminal ekranları CRT camının önüne, çerçevenin içine; karanlıkta parlayan hazır modeller; öğütücünün ledi;
ağzı aşağı bakan damacana; büyütmede üst üste binen uyarı şeritleri; müfettiş rotasının
yazıcıdan ve kapı pervazlarından geçen noktaları; başka masaya kopyalanıp hâlâ eski klavyenin altında duran eşyalar;
masanın içinden geçen meslektaş kolları (`KlavyeKollari` dirseği kolun masaya girmediği yere koyar); müfettişin yürüyüşü;
bej gelen kırmızı telefon (dokusu aynı, malzeme rengi kırmızı); ne olduğu anlaşılmayan düz küp dekorlar (çöp torbası, bavul,
küplerden bekleme koltuğu, kablo yığını) kaldırılır.
Havalimanı pist camında kutulardan uçak yerine `Scripts/PistManzarasi.cs`: gökyüzü, bulutlar, terminal, kule, pist ve arada
bir kalkan uçak (doku her karede çizilir; kalkışta uzaktan jet sesi).

## Ortak eşyalar

Cuma 17:57 planına gelen modeller (PSX ofis paketi, Polygonal Mind ofis paketi, Cosmos faks, ekibin öğütücü ve dosya kutusu)
eski ofiste de aynı eşyaların yerine geçer (`Editor/SahneInsaci.EskiOfis.cs`): masa, koltuk, CRT monitör/kasa/klavye, kırmızı
telefon, kâğıt yığını, terminal monitörü, öğütücü, faks, dosya dolabı, sebil ve damacana, kupalar, gizli dosya kutusu,
çöp kovası, saksı ve müfettiş. Her model eski kutunun yerine ve ölçüsüne oturur; çarpışma ve etkileşim alanları aynı kalır.

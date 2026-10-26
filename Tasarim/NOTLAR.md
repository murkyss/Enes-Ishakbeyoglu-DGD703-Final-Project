# Borsacı Paniği — arayüz yenileme (tasarım aşaması)

Repo'ya dokunulmadı. Hepsi bu klasörde.

- `ekranlar/` → 1920×1080 PNG tasarımlar (olay panoları 1920×1360)
- `html/` → tasarımların kaynağı. Düzenleyip `html/ciz.sh` ile yeniden PNG üretilir.
- `kaynak/psx/` → oyunda kullanılacak, PSX'e indirgenmiş görseller (masa üstü, mantar pano, şirket polaroidleri, gazete fotoğrafları, çay bardağı)
- `kaynak/higgsfield/` → Higgsfield'ın ham çıktıları (10 görsel, 15 kredi)
- `eski_v1/` → ilk deneme (krem + manila). Ana menü ve holding şeması bu sürümden kullanılıyor (`html/ortak_v1.css`)
- `eski_v2/` → ana menü ve holding şemasının "Telli Dosya" sürümü (yerine v1 seçildi)

## Ekranlar → koddaki karşılığı

| Tasarım | Bugün kodda | Değişen |
| --- | --- | --- |
| 01 Ana menü (v1) | `Hud.MenuKur` (yeşil terminal) | Masadaki manila klasör: büyük logo, düşen kırmızı grafik, "Hisseleri çökert!" mührü; menü klasörün içinde, seçili satır fosforlu; pager ve gazete kupürü masada |
| 02 Holding şeması (v1) | `Hud.Sema` (metin satırları) | Mantar pano, polaroidler, kırmızı ip, "BATTI" mühürleri; sağda ataçlı şirket dosyası (yeni kural, yıldız görevleri, risk ölçekleri) |
| 03 Faks brifingi | `Hud.FaksKur` | Termal kâğıt makineden iner; kural kartı faksa basılı tablo; "YENİ" kural fosforla işaretli |
| 04 Duraklat | `Hud.DuraklatKur` | Kahve molası (ofis filtre kahvesi) + DOS menüsü; anlık durum ve yıldız ilerlemesi; kontroller |
| 05 HUD | `Hud.HudKur` | Pager büyüdü (mini grafik, bölge şeridi); şüphe = 3 dosya; görev notu; istem nesnenin yanında; bildirimler pager'dan çıkan fiş |
| 06–07 Olaylar | `Hud.Guncelle` üst şerit + `alarmKatman` | Her olayın kendi dili: siren şeridi, tehlike bandı, ELEKTRİK YOK levhası, DOS "NO CARRIER", son dakika bandı, SPK yazısı, İFLAS ETTİ mührü, polis çakarı |
| 08–09 Oyun sonu | `Hud.SonKur` | Tam sayfa gazete; istatistik "piyasa tablosu", oyun tarzı "günün analisti", yıldızlar mühür |
| 10 Ayarlar | yok | Yeni: sarı talep formu (ses, PSX çözünürlüğü, CRT, sarsıntı, çakar ışık, fare) |

## Unity'ye aktarırken

- Yazı tipleri Google Fonts'tan TTF indirilir (hepsi OFL): Alfa Slab One, Sofia Sans Extra Condensed, Bitcount Single, Jersey 15, Handjet, Tinos, Black Ops One, Mansalva.
- Ana menü ve holding şeması (v1) ayrıca şunları kullanır: Anton, IBM Plex Mono, VT323, Caveat, Abril Fatface, Old Standard TT.
- Türkçe karakterler hepsinde denendi. Pixelify Sans elendi, çünkü büyük "B" harfi "G" gibi okunuyordu.
- Bölge renkleri (#47FF7A / #FFD23A / #FF4433) oyundakiyle aynı bırakıldı.
- Mühür aşınması ve kâğıt dokusu tek bir PNG katmanı olarak yapılabilir; gerçek zamanlı filtre gerekmez.
- Yeni sesler önerisi: modem cızırtısı, mühür "pat", faks tıkırtısı (`faks.wav` zaten var).

## Sonradan eklenenler (2026-10-25)

- `animasyon/` → menü animasyonlarının tarayıcı önizlemesi (Unity: `Scripts/Arayuz/Animasyon`).
- `11_hikaye.html` → bölümler arası hikaye: masaya sırayla belge düşer (teletekst, gazete, faks, polaroid, Mali Polis iç yazışması, pager).
  Metinler `Scripts/Arayuz/Hikaye.cs`. Fotoğraflar `kaynak/hikaye` (Higgsfield; `_ht` gazete baskısı, `_fk` fotokopi).
- `12_egitim.html` → ilk bölüm eğitimi ("Stajyer El Kitabı"), adımlar `Scripts/Oyun.Egitim.cs`.
- `13_market.html` → Bahamalar Kataloğu (market): şirket batınca kazanılan komisyonla kalıcı malzeme ısmarlanır. Kurallar `Scripts/Market.cs`.

#!/bin/bash
# Kullanım: ./ciz.sh [dosya.html ...]  (boşsa hepsi) → ../ekranlar/<ad>.png (1920x1080)
cd "$(dirname "$0")"
CH="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
DOSYALAR=("$@"); [ ${#DOSYALAR[@]} -eq 0 ] && DOSYALAR=(0*.html)
for f in "${DOSYALAR[@]}"; do
  ad="${f%.html}"; Y=1080; case "$f" in *olaylar*) Y=1360;; esac
  "$CH" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --window-size=1920,$Y \
    --virtual-time-budget=6000 --allow-file-access-from-files --screenshot="$PWD/../ekranlar/$ad.png" "file://$PWD/$f" 2>/dev/null &
done
wait; echo bitti

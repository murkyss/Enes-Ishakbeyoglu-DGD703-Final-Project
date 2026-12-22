// Tasarım sayfalarını Unity'ye aktarır.
//   data-p="ad"   → saydam PNG (Assets/Art/UI/<AssetNames.Sprites[ad]>.png) + yer/döndürme bilgisi
//   data-y="ad;seçenek;..." → oyunda değişen öğe: resme girmez, yalnızca yeri, yazı tipi ve rengi kaydedilir
//                   seçenekler: sag | orta | ust (hizalama), w=NNN (genişlik)
//   data-olc="ad" → yalnızca ölçülür (resimde kalır)
// Çıktı: Art/UI/UI_*.png ve Art/UI/UILayout.json
// Kullanım: node docs/Design/ihrac.js   (puppeteer-core ve Google Chrome gerekir)
const path = require('path');
const fs = require('fs');
let puppeteer;
try { puppeteer = require('puppeteer-core'); }
catch { puppeteer = require(process.env.PUPPETEER_YOL || 'puppeteer-core'); }

const KOK = path.resolve(__dirname, '../..');
const HTML = path.join(__dirname, 'html');
const CIKTI = path.join(KOK, 'Assets/Art/UI');
const JSON_YOL = path.join(KOK, 'Assets/Art/UI/UILayout.json');
// Yerleşim anahtarı (ana.arka) → dosya adı (UI_Background_MainMenu): Assets/Editor/AssetNames.cs içindeki Sprites tablosu
const DOSYA_ADI = (() => {
  const cs = fs.readFileSync(path.join(KOK, 'Assets/Editor/AssetNames.cs'), 'utf8');
  const blok = cs.slice(cs.indexOf('Dictionary<string, string> Sprites'));
  const m = {};
  for (const [, k, v] of blok.slice(0, blok.indexOf('};')).matchAll(/\{ "([^"]+)", "([^"]+)" \}/g)) m[k] = v;
  return m;
})();
const dosyaAdi = ad => DOSYA_ADI[ad] || (console.warn('AssetNames.Sprites içinde yok:', ad), ad);
const CHROME = process.env.CHROME || '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome';
const SAYFALAR = ['01_ana_menu', '02_holding_semasi', '03_faks_brifing', '04_duraklat', '05_hud',
  '08_oyun_sonu_kazandi', '09_oyun_sonu_kaybetti', '10_ayarlar', '11_hikaye', '12_egitim', '13_market', '13_jenerik', 'parcalar'];
const PAD = 64;

async function hazirla(sayfa, ad) {
  await sayfa.setViewport({ width: 1920, height: 1080, deviceScaleFactor: 1 });
  await sayfa.goto('file://' + path.join(HTML, ad + '.html'), { waitUntil: 'load' });
  await sayfa.evaluate(async () => { await document.fonts.ready; document.body.setAttribute('data-ihrac', ''); });
  await new Promise(r => setTimeout(r, 400));
}

function olc() {
  const aci = el => {
    const t = getComputedStyle(el).transform;
    if (!t || t === 'none') return 0;
    const m = t.match(/matrix\(([^)]+)\)/); if (!m) return 0;
    const [a, b] = m[1].split(',').map(Number);
    return Math.round(Math.atan2(b, a) * 180 / Math.PI * 100) / 100;
  };
  const isaretli = [...document.querySelectorAll('[data-p],[data-y],[data-olc]')];
  const acilar = new Map(isaretli.map(e => [e, aci(e)]));
  // Ölçüm döndürülmemiş halde yapılır
  for (const e of document.querySelectorAll('*')) if (getComputedStyle(e).transform !== 'none') e.style.transform = 'none';
  const renk = c => { const m = c.match(/[\d.]+/g); if (!m) return [0, 0, 0, 0]; return [m[0] / 255, m[1] / 255, m[2] / 255, m.length > 3 ? +m[3] : 1]; };
  const sonuc = [];
  for (const e of isaretli) {
    const tur = e.hasAttribute('data-p') ? 'p' : e.hasAttribute('data-y') ? 'y' : 'o';
    const ham = e.getAttribute(tur === 'p' ? 'data-p' : tur === 'y' ? 'data-y' : 'data-olc');
    const [ad, ...ops] = ham.split(';');
    const ust = e.parentElement ? e.parentElement.closest('[data-p]') : null;
    const r = e.getBoundingClientRect();
    const s = getComputedStyle(e);
    const pl = parseFloat(s.paddingLeft) + parseFloat(s.borderLeftWidth), pr = parseFloat(s.paddingRight) + parseFloat(s.borderRightWidth);
    const pt = parseFloat(s.paddingTop) + parseFloat(s.borderTopWidth), pb = parseFloat(s.paddingBottom) + parseFloat(s.borderBottomWidth);
    const fs = parseFloat(s.fontSize);
    const lh = s.lineHeight === 'normal' ? fs * 1.2 : parseFloat(s.lineHeight);
    const o = {
      ad, tur, ust: ust ? ust.getAttribute('data-p') : '',
      x: r.left, y: r.top, w: r.width, h: r.height,
      ix: r.left + pl, iy: r.top + pt, iw: r.width - pl - pr, ih: r.height - pt - pb,
      aci: acilar.get(e),
      font: s.fontFamily.split(',')[0].replace(/["']/g, '').trim(), boyut: fs, kalinlik: parseInt(s.fontWeight), italik: s.fontStyle === 'italic',
      renk: renk(s.color), arka: renk(s.backgroundColor), kenarRenk: renk(s.borderTopColor), kenar: parseFloat(s.borderTopWidth),
      hiza: s.textAlign, satir: lh, buyuk: s.textTransform === 'uppercase', metin: (e.innerText || '').trim(),
      sag: ops.includes('sag'), orta: ops.includes('orta'), ustHiza: ops.includes('ust'),
      gen: +((ops.find(x => x.startsWith('w=')) || 'w=0').slice(2)),
    };
    sonuc.push(o);
  }
  return sonuc;
}

async function yakala(sayfa, ad, olcu) {
  const pad = ad.endsWith('.arka') ? 0 : PAD;
  const w = Math.ceil(olcu.w) + 2 * pad, h = Math.ceil(olcu.h) + 2 * pad;
  await sayfa.setViewport({ width: Math.max(1920, w), height: Math.max(1080, h), deviceScaleFactor: 1 });
  await sayfa.evaluate((ad, pad, ow, oh) => {
    document.querySelectorAll('[data-hedef]').forEach(e => e.removeAttribute('data-hedef'));
    let st = document.getElementById('ihracStil');
    if (!st) { st = document.createElement('style'); st.id = 'ihracStil'; document.head.appendChild(st); }
    st.textContent = `html,body{background:transparent!important}
      body *{visibility:hidden!important}
      [data-hedef],[data-hedef] *{visibility:visible!important}
      [data-hedef] [data-y],[data-hedef] [data-y] *,[data-hedef] [data-p],[data-hedef] [data-p] *{visibility:hidden!important}
      .crt::after{display:none!important}`;
    const e = document.querySelector(`[data-p="${ad}"]`);
    e.setAttribute('data-hedef', '');
    for (let a = e.parentElement; a; a = a.parentElement) a.style.transform = 'none';
    Object.assign(e.style, { position: 'fixed', left: pad + 'px', top: pad + 'px', right: 'auto', bottom: 'auto', margin: '0',
      width: ow + 'px', height: oh + 'px', transform: 'none', zIndex: 99999 });
  }, ad, pad, olcu.w, olcu.h);
  await new Promise(r => setTimeout(r, 60));
  await sayfa.screenshot({ path: path.join(CIKTI, dosyaAdi(ad) + '.png'), clip: { x: 0, y: 0, width: w, height: h }, omitBackground: true });
  return pad;
}

(async () => {
  fs.mkdirSync(CIKTI, { recursive: true });
  const tarayici = await puppeteer.launch({ executablePath: CHROME, headless: true, args: ['--allow-file-access-from-files', '--hide-scrollbars', '--font-render-hinting=none'] });
  const sayfa = await tarayici.newPage();
  const tumu = [];
  for (const s of SAYFALAR) {
    await hazirla(sayfa, s);
    const olculer = await sayfa.evaluate(olc);
    olculer.forEach(o => o.sayfa = s);
    for (const o of olculer.filter(o => o.tur === 'p')) {
      await hazirla(sayfa, s);
      o.pad = await yakala(sayfa, o.ad, o);
    }
    tumu.push(...olculer);
    console.log(s, olculer.length);
  }
  const adlar = new Set();
  for (const o of tumu) { if (adlar.has(o.ad)) console.warn('ÇİFT AD:', o.ad); adlar.add(o.ad); }
  fs.writeFileSync(JSON_YOL, JSON.stringify({ ogeler: tumu }, null, 1));
  await tarayici.close();
  console.log('bitti', tumu.length);
})();

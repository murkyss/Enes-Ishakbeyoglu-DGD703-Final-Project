// Borsacı Paniği · arayüz animasyon motoru (önizleme sürümü)
// Unity'deki ArayuzAnimator.cs ile aynı matematik ve aynı sözleşme:
//   - Yay: Remotion'daki spring() (kütle, sönüm, sertlik) — kapalı çözüm, kareden bağımsız
//   - Egri: cubic-bezier yumuşatma (Remotion Easing.bezier)
//   - Her iz bir öğenin bir özelliğini "başlangıç → hedef" arasında taşır; özellikler toplanır:
//     konum (px, y aşağı), aci (derece, saat yönü), olcek (x,y çarpan), saydam (0-1)
//   - Öğenin kendi CSS dönüşümüne dokunmaz: translate / rotate / scale / opacity ayrı özellikler
(function (dis) {
  'use strict';

  // ---------- Yay (spring) ----------
  const YAY = {
    YUMUSAK: { kutle: 1, sonum: 28,  sertlik: 200 },  // sarsıntısız, hızlı kayma (sayfa geçişi, ~0.5 sn)
    KAGIT:   { kutle: 1, sonum: 14,  sertlik: 120 },  // kâğıt/klasör masaya iner, hafif taşar
    ZIPLAK:  { kutle: 1, sonum: 10,  sertlik: 100 },  // pager, raptiye
    SERT:    { kutle: 1, sonum: 22,  sertlik: 260 },  // seçim çubuğu, düğme
    DAMGA:   { kutle: 1, sonum: 12,  sertlik: 260 },  // mühür vurur
    YAPRAK:  { kutle: 1, sonum: 6,   sertlik: 120 },  // yapışkan not sallanır
  };

  function yayDeger(t, a) {
    if (t <= 0) return 0;
    const m = a.kutle, c = a.sonum, k = a.sertlik;
    const w0 = Math.sqrt(k / m), z = c / (2 * Math.sqrt(k * m));
    if (z < 1) {
      const wd = w0 * Math.sqrt(1 - z * z);
      return 1 - Math.exp(-z * w0 * t) * (Math.cos(wd * t) + (z * w0 / wd) * Math.sin(wd * t));
    }
    if (Math.abs(z - 1) < 1e-6) return 1 - Math.exp(-w0 * t) * (1 + w0 * t);
    const s = Math.sqrt(z * z - 1), r1 = -w0 * (z - s), r2 = -w0 * (z + s);
    const c1 = r2 / (r2 - r1), c2 = -r1 / (r2 - r1);
    return 1 - (c1 * Math.exp(r1 * t) + c2 * Math.exp(r2 * t));
  }
  const sureOnbellek = new Map();
  function yaySure(a) {
    const k = a.kutle + ',' + a.sonum + ',' + a.sertlik;
    if (sureOnbellek.has(k)) return sureOnbellek.get(k);
    let son = 0;
    for (let t = 0; t < 10; t += 1 / 120) if (Math.abs(1 - yayDeger(t, a)) > 0.002) son = t;
    sureOnbellek.set(k, son + 1 / 60);
    return son + 1 / 60;
  }

  // ---------- Eğri (cubic-bezier) ----------
  function bezier(x1, y1, x2, y2) {
    const A = (a, b) => 1 - 3 * b + 3 * a, B = (a, b) => 3 * b - 6 * a, C = a => 3 * a;
    const f = (t, a, b) => ((A(a, b) * t + B(a, b)) * t + C(a)) * t;
    const d = (t, a, b) => 3 * A(a, b) * t * t + 2 * B(a, b) * t + C(a);
    return x => {
      if (x <= 0) return 0; if (x >= 1) return 1;
      let t = x;
      for (let i = 0; i < 8; i++) { const e = f(t, x1, x2) - x, dd = d(t, x1, x2); if (Math.abs(e) < 1e-6 || Math.abs(dd) < 1e-6) break; t -= e / dd; }
      return f(t, y1, y2);
    };
  }
  const EGRI = {
    LINEER: x => x,
    CIKIS: bezier(0.16, 1, 0.3, 1),        // hızlı başlar, yumuşak durur (expo-out)
    GIRIS: bezier(0.7, 0, 0.84, 0),        // yavaş başlar, hızlanarak çıkar
    GIRISCIKIS: bezier(0.65, 0, 0.35, 1),
    GERI: bezier(0.34, 1.56, 0.64, 1),     // hafif taşan (back-out)
  };

  // ---------- Saat (kayıt modunda kare kare ilerler) ----------
  const saat = () => (dis.__sahteZaman != null ? dis.__sahteZaman : performance.now() / 1000);

  // ---------- İzler ----------
  const izler = [];          // {el, oz, bas, a, b, yay, sure, egri, kalici, dongu, titresim, ...}
  const zamanli = [];        // {t, f}
  const her = [];            // {bas, sure, f}

  function iz(el, oz, a, b, s = {}) {
    if (!el) return;
    // aynı öğe + özellik için eski iz kalkar; istenirse yenisi eskinin şimdiki değerinden başlar
    const kanal = s.kanal || '';
    for (let i = izler.length - 1; i >= 0; i--) if (izler[i].el === el && izler[i].oz === oz && izler[i].kanal === kanal) {
      if (s.simdiden) a = izDeger(izler[i], saat());
      izler.splice(i, 1);
    }
    izler.push({ el, oz, kanal, a, b, bas: saat() + (s.gecikme || 0), yay: s.yay || null, sure: s.sure || 0.4,
      egri: s.egri || EGRI.CIKIS, kalici: !!s.kalici, dongu: s.dongu || 0, titresim: s.titresim || null });
  }

  function izDeger(z, simdi) {
    const t = simdi - z.bas;
    if (z.titresim) {
      const p = Math.min(1, Math.max(0, t / z.sure));
      const g = Math.sin(t * Math.PI * 2 * z.titresim.hz) * z.titresim.genlik * (1 - p);
      return z.oz === 'aci' ? [g] : [g, 0];
    }
    if (z.dongu) { const p = 0.5 - 0.5 * Math.cos(Math.max(0, t) * Math.PI * 2 / z.dongu); return z.a.map((v, i) => v + (z.b[i] - v) * p); }
    if (t <= 0) return z.a.slice();
    const p = z.yay ? yayDeger(t, z.yay) : z.egri(Math.min(1, t / z.sure));
    return z.a.map((v, i) => v + (z.b[i] - v) * p);
  }
  function bitti(z, simdi) {
    if (z.dongu) return false;
    const t = simdi - z.bas;
    return z.yay ? t >= yaySure(z.yay) : t >= z.sure;
  }

  const KIMLIK = { konum: [0, 0], aci: [0], olcek: [1, 1], saydam: [1] };

  // Giriş: öğe "başlangıç" hâlinden doğal hâline gelir (konum 0, açı 0, ölçek 1, saydam 1)
  function gir(el, s) {
    if (!el) return;
    const o = Object.assign({}, s);
    if (s.konum) iz(el, 'konum', s.konum.slice(), [0, 0], o);
    if (s.aci != null) iz(el, 'aci', [s.aci], [0], o);
    if (s.olcek != null) iz(el, 'olcek', Array.isArray(s.olcek) ? s.olcek.slice() : [s.olcek, s.olcek], [1, 1], o);
    if (s.saydam != null) iz(el, 'saydam', [s.saydam], [1], Object.assign({}, o, s.saydamSure ? { yay: null, sure: s.saydamSure, egri: EGRI.CIKIS } : {}));
  }
  // Çıkış: doğal hâlden verilen hâle gider ve orada kalır
  function cik(el, s) {
    if (!el) return;
    const o = Object.assign({ kalici: true }, s);
    if (s.konum) iz(el, 'konum', [0, 0], s.konum.slice(), o);
    if (s.aci != null) iz(el, 'aci', [0], [s.aci], o);
    if (s.olcek != null) iz(el, 'olcek', [1, 1], Array.isArray(s.olcek) ? s.olcek.slice() : [s.olcek, s.olcek], o);
    if (s.saydam != null) iz(el, 'saydam', [1], [s.saydam], o);
  }
  // Sol kenardan silme (fosforlu kalem çizgisi): ölçek x 0→1 ve sol kenar sabit
  function sil(el, s = {}) { if (!el) return; el.style.transformOrigin = 'left center'; iz(el, 'olcek', [0, 1], [1, 1], Object.assign({ sure: 0.2, egri: EGRI.CIKIS }, s)); }
  // Sallama ayrı kanalda: o an süren giriş hareketini bozmaz, üstüne eklenir
  function salla(el, s = {}) { iz(el, s.aci ? 'aci' : 'konum', s.aci ? [0] : [0, 0], s.aci ? [0] : [0, 0], Object.assign({ sure: 0.38, titresim: { hz: 9, genlik: 8 }, kanal: 'salla' }, s)); }
  function sonra(sn, f) { zamanli.push({ t: saat() + sn, f }); }
  function boyunca(sure, f, gecikme = 0) { her.push({ bas: saat() + gecikme, sure, f }); }
  function sifirla(kok) { for (let i = izler.length - 1; i >= 0; i--) if (!kok || kok.contains(izler[i].el)) { uygula(izler[i].el, null); izler.splice(i, 1); } }

  function uygula(el, d) {
    if (!d) { el.style.translate = ''; el.style.rotate = ''; el.style.scale = ''; el.style.opacity = ''; return; }
    el.style.translate = `${d.konum[0]}px ${d.konum[1]}px`;
    el.style.rotate = `${d.aci[0]}deg`;
    el.style.scale = `${d.olcek[0]} ${d.olcek[1]}`;
    el.style.opacity = d.saydam[0];
  }

  function kare() {
    const simdi = saat();
    for (let i = zamanli.length - 1; i >= 0; i--) if (simdi >= zamanli[i].t) { const f = zamanli[i].f; zamanli.splice(i, 1); f(); }
    for (let i = her.length - 1; i >= 0; i--) {
      const h = her[i], p = (simdi - h.bas) / h.sure;
      if (p < 0) continue;
      h.f(Math.min(1, p));
      if (p >= 1) her.splice(i, 1);
    }
    const toplam = new Map();
    for (let i = izler.length - 1; i >= 0; i--) {
      const z = izler[i];
      let v = izDeger(z, simdi);
      if (bitti(z, simdi)) { if (z.kalici) v = z.b.slice(); else { izler.splice(i, 1); if (!toplam.has(z.el)) toplam.set(z.el, null); continue; } }
      let d = toplam.get(z.el);
      if (!d) { d = { konum: [0, 0], aci: [0], olcek: [1, 1], saydam: [1] }; toplam.set(z.el, d); }
      if (z.oz === 'konum') { d.konum[0] += v[0]; d.konum[1] += v[1]; }
      else if (z.oz === 'aci') d.aci[0] += v[0];
      else if (z.oz === 'olcek') { d.olcek[0] *= v[0]; d.olcek[1] *= v[1]; }
      else d.saydam[0] *= Math.max(0, Math.min(1, v[0]));
    }
    for (const [el, d] of toplam) uygula(el, d);
  }

  function dongu() { kare(); if (dis.__sahteZaman == null) requestAnimationFrame(dongu); }
  requestAnimationFrame(dongu);

  dis.A = { YAY, EGRI, yayDeger, yaySure, bezier, iz, gir, cik, sil, salla, sonra, boyunca, sifirla, kare, saat };
})(window);

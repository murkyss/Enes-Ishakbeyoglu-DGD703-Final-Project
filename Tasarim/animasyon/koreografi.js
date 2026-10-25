// Borsacı Paniği · menü koreografisi (önizleme). Unity: ArayuzAnimasyon.cs aynı sayıları kullanır.
// Konum px (y aşağı), açı derece (saat yönü), gecikme saniye. Öğe adları tasarımdaki data-p / data-y adları.
(function (dis) {
  'use strict';
  const { YAY, EGRI } = A;
  const E = ad => document.querySelector(`[data-p="${ad}"],[data-y="${ad}"],[data-olc="${ad}"]`);
  const T = (sec) => [...document.querySelectorAll(sec)];
  const K = {};

  // Önizlemede seçim vurguları (Unity'de ayrı nesneler)
  const stil = document.createElement('style');
  stil.textContent = `.fosfor::before{transform-origin:left center; scale: var(--silme,1) 1}
    .on-cubuk{position:absolute;pointer-events:none;z-index:0}`;
  document.head.appendChild(stil);

  // ===================== Ana menü =====================
  K.anaGiris = (hafif) => {
    if (!hafif) {
      A.gir(E('ana.arka'), { olcek: 1.08, sure: 1.6, egri: EGRI.CIKIS });
      A.gir(E('ana.klasor'), { konum: [-320, 140], aci: -9, yay: YAY.KAGIT, gecikme: 0.05, saydam: 0, saydamSure: 0.2 });
      A.gir(E('ana.pager'), { konum: [160, -420], aci: 28, yay: YAY.ZIPLAK, gecikme: 0.4 });
      A.sonra(1.3, () => A.salla(E('ana.pager'), { aci: true, sure: 0.5, titresim: { hz: 24, genlik: 2.5 } }));   // titreşim: yeni faks
      A.gir(E('ana.kupur'), { konum: [60, 560], aci: 16, yay: YAY.KAGIT, gecikme: 0.55 });
      A.gir(E('ana.bant'), { konum: [0, 60], sure: 0.5, gecikme: 0.8 });
      A.gir(E('ana.surum'), { saydam: 0, sure: 0.6, gecikme: 1.0 });
    }
    for (let i = 1; i <= 4; i++) A.gir(E('ana.s' + i), { konum: [-40, 0], saydam: 0, saydamSure: 0.25, yay: YAY.SERT, gecikme: (hafif ? 0.1 : 0.32) + i * 0.06 });
    A.sonra(hafif ? 0.2 : 0.5, () => K.anaSecim(K._anaSec || 0, -1));
  };

  K.anaSecim = (i, onceki) => {
    K._anaSec = i;
    const satirlar = T('.secenek');
    satirlar.forEach((r, k) => {
      const ad = r.querySelector('.ad');
      ad.classList.toggle('fosfor', k === i);
      let ok = r.querySelector('.ok'), no = r.querySelector('.no');
      if (k === i && !ok) { ok = document.createElement('span'); ok.className = 'ok'; ok.textContent = '▸'; r.insertBefore(ok, ad); }
      if (k !== i && ok) ok.remove();
      if (!no && k !== i) { no = document.createElement('span'); no.className = 'no'; no.textContent = String(k + 1).padStart(2, '0'); r.insertBefore(no, ad); }
      if (no) no.style.display = k === i ? 'none' : '';
      r.classList.toggle('secili', k === i);
    });
    const ad = satirlar[i].querySelector('.ad');
    A.boyunca(0.22, p => ad.style.setProperty('--silme', EGRI.CIKIS(p)));     // fosforlu kalem soldan çizilir
    A.gir(ad, { konum: [-10, 0], yay: YAY.SERT });
    A.gir(satirlar[i].querySelector('.ok'), { konum: [-16, 0], saydam: 0, saydamSure: 0.12, yay: YAY.SERT });
  };

  K.anaBasma = (i) => A.gir(T('.secenek')[i], { olcek: 0.96, yay: YAY.SERT });

  // ===================== Holding şeması =====================
  K.semaGiris = (hafif) => {
    const g = hafif ? 0 : 0.12;
    A.gir(E('sema.etiket'), { konum: [0, -160], aci: -6, yay: YAY.KAGIT, gecikme: g });
    A.gir(E('sema.ozet'), { aci: 14, olcek: 0.8, saydam: 0, saydamSure: 0.15, yay: YAY.YAPRAK, gecikme: g + 0.35 });
    const kartlar = T('.kart');
    kartlar.forEach((k, j) => {
      const d = g + 0.1 + j * 0.09;
      A.gir(k, { konum: [0, -90], olcek: 1.25, saydam: 0, saydamSure: 0.12, yay: YAY.KAGIT, gecikme: d });
      A.gir(k.querySelector('.raptiye'), { olcek: 0, yay: YAY.ZIPLAK, gecikme: d + 0.18 });
    });
    // Kırmızı ip raptiyeler oturunca soldan sağa gerilir
    const ip = document.querySelector('.ip polyline');
    if (ip) {
      const L = ip.getTotalLength();
      ip.style.strokeDasharray = L; ip.style.strokeDashoffset = L;
      A.boyunca(0.55, p => ip.style.strokeDashoffset = L * (1 - EGRI.GIRISCIKIS(p)), g + 0.1 + kartlar.length * 0.09 + 0.15);
    }
    A.gir(E('sema.dosya'), { konum: [720, 0], aci: 5, yay: YAY.KAGIT, gecikme: g + 0.05 });
    T('.olcek i.d').forEach((q, j) => A.gir(q, { olcek: 0, yay: YAY.ZIPLAK, gecikme: g + 0.55 + j * 0.035 }));
    A.gir(E('sema.kisayol'), { saydam: 0, konum: [0, 30], sure: 0.4, gecikme: g + 0.7 });
    A.gir(E('sema.bant'), { konum: [0, 60], sure: 0.5, gecikme: g + 0.6 });
  };

  K.semaSecim = (k) => {
    const kart = T('.kart')[k];
    if (!kart) return;
    A.gir(kart, { olcek: 0.94, yay: YAY.DAMGA });
    const cember = document.querySelector('.cember');
    if (cember && cember.parentElement !== kart) kart.appendChild(cember);
    if (cember) A.gir(cember, { olcek: 1.25, saydam: 0, saydamSure: 0.15, yay: YAY.SERT });
    A.gir(E('sema.dosya'), { konum: [36, 0], aci: 1.2, saydam: 0.4, saydamSure: 0.2, yay: YAY.SERT });
    T('.olcek i.d').forEach((q, j) => A.gir(q, { olcek: 0, yay: YAY.ZIPLAK, gecikme: 0.08 + j * 0.03 }));
  };

  K.semaKilit = (k) => A.salla(T('.kart')[k]);

  // ===================== Faks =====================
  K.faksGiris = () => {
    A.gir(E('faks.makine'), { konum: [0, -140], yay: YAY.YUMUSAK });
    // Kâğıt makineden 16 adımda iner (Unity'de Hud.FaksAnimasyon yapıyor)
    A.iz(E('faks.kagit'), 'konum', [0, -1100], [0, 0], { sure: 1.1, egri: p => Math.floor(p * 16) / 16 });
    ['faks.sira', 'faks.sirket', 'faks.solNot'].forEach((a, j) => A.gir(E(a), { konum: [-60, 0], saydam: 0, saydamSure: 0.2, yay: YAY.SERT, gecikme: 0.2 + j * 0.07 }));
    ['faks.u1', 'faks.u2', 'faks.u3'].forEach((a, j) => A.gir(E(a), { saydam: 0, sure: 0.25, gecikme: 0.95 + j * 0.04 }));
    A.gir(E('faks.konu'), { saydam: 0, konum: [0, 8], sure: 0.35, gecikme: 1.0 });
    A.gir(E('faks.metin'), { saydam: 0, konum: [0, 8], sure: 0.35, gecikme: 1.08 });
    A.gir(E('faks.imza'), { saydam: 0, saydamSure: 0.1, olcek: 1.3, aci: -8, yay: YAY.DAMGA, gecikme: 1.25 });
    const satirlar = [E('faks.t.bas'), ...T('.kurallar .k'), E('faks.t.yildiz')];
    satirlar.forEach((r, j) => A.gir(r, { konum: [-24, 0], saydam: 0, saydamSure: 0.15, yay: YAY.SERT, gecikme: 1.35 + j * 0.12 }));
    const damga = E('faks.t.yeniDamga');
    if (damga) {
      A.gir(damga, { olcek: 2.6, aci: -22, saydam: 0, saydamSure: 0.06, yay: YAY.DAMGA, gecikme: 1.35 + 0.12 + 0.35 });
      A.sonra(1.35 + 0.12 + 0.45, () => A.salla(E('faks.kagit'), { sure: 0.25, titresim: { hz: 18, genlik: 5 } }));
    }
    A.gir(E('faks.foto'), { konum: [260, -380], aci: 38, yay: YAY.KAGIT, gecikme: 0.55 });
    ['faks.basla', 'faks.geri', 'faks.ipucu'].forEach((a, j) => A.gir(E(a), { konum: [80, 0], saydam: 0, saydamSure: 0.2, yay: YAY.SERT, gecikme: 1.7 + j * 0.07 }));
  };

  K.faksCikis = () => {
    A.cik(E('faks.kagit'), { konum: [0, -1250], sure: 0.42, egri: EGRI.GIRIS });
    A.cik(E('faks.foto'), { konum: [420, -700], aci: 40, sure: 0.38, egri: EGRI.GIRIS });
    ['faks.basla', 'faks.geri', 'faks.ipucu', 'faks.sira', 'faks.sirket', 'faks.solNot', 'faks.makine'].forEach(a => A.cik(E(a), { saydam: 0, sure: 0.25 }));
  };

  // ===================== Oyun içi (HUD) =====================
  K.hudGiris = () => {
    A.gir(E('hud.pager'), { konum: [0, 330], yay: YAY.KAGIT, gecikme: 0.12 });
    A.gir(E('hud.gorev'), { konum: [-360, 0], aci: -10, yay: YAY.KAGIT, gecikme: 0.22 });
    A.gir(document.querySelector('.suphe'), { konum: [320, 0], yay: YAY.KAGIT, gecikme: 0.3 });
    A.gir(E('hud.elde'), { konum: [420, 0], yay: YAY.KAGIT, gecikme: 0.38 });
  };

  // ===================== Duraklat =====================
  K.durGiris = () => {
    A.gir(E('dur.cay'), { konum: [-420, 380], aci: -24, yay: YAY.KAGIT, gecikme: 0.05 });
    A.iz(E('dur.buhar'), 'konum', [0, 8], [0, -12], { dongu: 2.4 });
    A.gir(E('dur.buhar'), { saydam: 0, sure: 0.8, gecikme: 0.5 });
    A.gir(E('dur.baslik'), { konum: [-80, 0], saydam: 0, saydamSure: 0.2, yay: YAY.SERT, gecikme: 0.12 });
    // DOS penceresi eski monitör gibi açılır: önce ince parlak çizgi, sonra boy
    A.gir(E('dur.dos'), { olcek: [1.04, 0.012], sure: 0.26, egri: EGRI.CIKIS, gecikme: 0.1, saydam: 0, saydamSure: 0.06 });
    for (let i = 1; i <= 5; i++) A.gir(E('dur.m' + i), { konum: [-14, 0], saydam: 0, sure: 0.25, gecikme: 0.34 + i * 0.045 });
    for (let i = 1; i <= 9; i++) A.gir(E('dur.s' + i), { saydam: 0, sure: 0.2, gecikme: 0.42 + i * 0.03 });
    A.gir(E('dur.kontrol'), { konum: [0, 40], saydam: 0, saydamSure: 0.2, yay: YAY.SERT, gecikme: 0.5 });
  };

  // Seçim çubuğu bir önceki satırdan yaylanarak gelir
  K.durSecim = (i, onceki) => {
    const sat = T('.menu .sec');
    sat.forEach((r, k) => {
      r.classList.toggle('aktif', k === i);
      const ad = r.querySelector('span');
      ad.textContent = (k === i ? '► ' : '  ') + ad.textContent.replace(/^[►\s ]+/, '');
    });
    if (onceki >= 0 && onceki !== i) A.gir(sat[i], { konum: [0, sat[onceki].offsetTop - sat[i].offsetTop], yay: YAY.SERT });
  };

  K.durCikis = () => A.cik(E('dur.dos'), { olcek: [1.04, 0.01], sure: 0.16, egri: EGRI.GIRIS });

  // ===================== Ayarlar =====================
  K.ayarGiris = () => {
    A.gir(E('ayar.form'), { konum: [40, -1150], aci: 9, yay: YAY.KAGIT });
    ['ayar.kaydet', 'ayar.vazgec'].forEach((a, j) => A.gir(E(a), { olcek: 0.8, saydam: 0, saydamSure: 0.15, yay: YAY.SERT, gecikme: 0.45 + j * 0.06 }));
    A.gir(E('ayar.yan'), { saydam: 0, konum: [40, 0], sure: 0.4, gecikme: 0.35 });
  };
  K.ayarCikis = () => A.cik(E('ayar.form'), { konum: [0, 1150], aci: -6, sure: 0.32, egri: EGRI.GIRIS });
  K.ayarTopuz = (r, eskiYuzde, yeniYuzde) => {
    const top = E(`ayar.r${r}.top`), c = E(`ayar.r${r}.cetvel`);
    if (!top || !c) return;
    top.style.left = yeniYuzde + '%';
    A.gir(top, { konum: [(eskiYuzde - yeniYuzde) / 100 * c.offsetWidth, 0], yay: YAY.ZIPLAK });
  };
  K.ayarIsaret = (el) => A.gir(el, { olcek: 2, aci: -20, saydam: 0, saydamSure: 0.08, yay: YAY.DAMGA });

  // ===================== Oyun sonu gazetesi =====================
  K.gazeteGiris = (kaybetti) => {
    A.gir(E('son.gazete') || document.querySelector('.gazete'), { aci: 720, olcek: 0.04, sure: 0.95, egri: EGRI.CIKIS });
    T('.ym').forEach((y, i) => {
      A.gir(y, { olcek: 2.4, aci: -25, saydam: 0, saydamSure: 0.06, yay: YAY.DAMGA, gecikme: 1.0 + i * 0.2 });
      A.sonra(1.08 + i * 0.2, () => A.salla(document.querySelector('.gazete'), { sure: 0.2, titresim: { hz: 20, genlik: 4 } }));
    });
    const baskin = document.querySelector('.gazete > .muhur');
    if (baskin) {
      A.gir(baskin, { olcek: 3, aci: -18, saydam: 0, saydamSure: 0.06, yay: YAY.DAMGA, gecikme: 1.65 });
      A.sonra(1.75, () => A.salla(document.querySelector('.gazete'), { sure: 0.3, titresim: { hz: 16, genlik: 7 } }));
    }
    // Piyasa tablosundaki sayılar sayarak dolar
    T('.tablo .s b').forEach((b, i) => {
      const asil = b.textContent;
      const sayilar = asil.match(/\d+/g);
      if (!sayilar) return;
      A.boyunca(0.7, p => { let j = 0; b.textContent = asil.replace(/\d+/g, n => Math.round(+n * EGRI.CIKIS(p)).toString().padStart(n.length > 1 && asil.includes(':') ? 2 : 1, '0')); }, 1.0 + i * 0.05);
    });
    T('.eylem > *').forEach((d, j) => A.gir(d, { konum: [0, 120], saydam: 0, saydamSure: 0.2, yay: YAY.SERT, gecikme: 1.3 + j * 0.07 }));
  };

  dis.K = K;
})(window);

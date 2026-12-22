// Gösteriyi kare kare video olarak kaydeder (Remotion'daki gibi: her kare kendi zamanında hesaplanır).
// Kullanım: node onizleme/kaydet.js  → onizleme/gosteri.mp4  (puppeteer-core ve ffmpeg-static gerekir)
const path = require('path'), fs = require('fs'), http = require('http'), { spawn } = require('child_process');
const mod = ad => require(process.env.MODUL_YOLU ? path.join(process.env.MODUL_YOLU, ad) : ad);
const puppeteer = mod('puppeteer-core'), ffmpeg = mod('ffmpeg-static');
// Sunucu kökü: repoda Design'ın üstü (docs/Design/animasyon), masaüstünde bu klasörün üstü
const KOK = path.resolve(__dirname, __dirname.includes(path.join('Design', 'animasyon')) ? '../..' : '..');
const FPS = 30, SURE = +(process.env.SURE || 26.5);
const CHROME = process.env.CHROME || '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome';
const TUR = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.png': 'image/png' };

const sunucu = http.createServer((q, r) => {
  const yol = path.join(KOK, decodeURIComponent(q.url.split('?')[0]));
  fs.readFile(yol, (h, v) => { if (h) { r.writeHead(404); r.end(); return; } r.writeHead(200, { 'Content-Type': TUR[path.extname(yol)] || 'application/octet-stream' }); r.end(v); });
}).listen(0, async () => {
  const port = sunucu.address().port;
  const tarayici = await puppeteer.launch({ executablePath: CHROME, headless: true, args: ['--hide-scrollbars'] });
  const s = await tarayici.newPage();
  await s.setViewport({ width: 1920, height: 1080, deviceScaleFactor: 1 });
  const sayfa = path.relative(KOK, path.join(__dirname, 'index.html')).split(path.sep).join('/');
  await s.goto(`http://localhost:${port}/${sayfa}?kayit=1`, { waitUntil: 'load' });
  await s.evaluate(() => window.hazir);
  const cikti = path.join(__dirname, process.env.CIKTI || 'gosteri.mp4');
  const ff = spawn(ffmpeg, ['-y', '-f', 'image2pipe', '-framerate', String(FPS), '-i', '-', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', '-preset', 'medium', cikti], { stdio: ['pipe', 'ignore', 'inherit'] });
  const n = Math.round(SURE * FPS);
  for (let i = 0; i <= n; i++) {
    await s.evaluate(t => window.kareyeGit(t), i / FPS);
    const kare = await s.screenshot({ type: 'jpeg', quality: 88 });
    if (!ff.stdin.write(kare)) await new Promise(r => ff.stdin.once('drain', r));
    if (i % 60 === 0) process.stdout.write(`${(i / FPS).toFixed(0)}s `);
  }
  ff.stdin.end();
  await new Promise(r => ff.on('close', r));
  await tarayici.close(); sunucu.close();
  console.log('\nbitti →', cikti);
});

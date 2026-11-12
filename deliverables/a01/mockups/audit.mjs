// DRW-21: re-checks chapter 6, section 6.9 on the mockups themselves. Run: node audit.mjs
// Text contrast of every visible label, touch-target size of every control, overlapping match controls, and the
// ship tints under colour-vision-deficiency simulation (Machado et al. 2009, CIEDE2000).
import { createRequire } from 'module';
import { fileURLToPath, pathToFileURL } from 'url';
import path from 'path';

const here = path.dirname(fileURLToPath(import.meta.url));
const puppeteer = createRequire(path.join(here, '../report/tools/diagrams/package.json'))('puppeteer');
const board = pathToFileURL(path.join(here, 'board.html')).href;

const lin = v => { v /= 255; return v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4; };
const hex = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
const lum = c => { const [r, g, b] = c.map(lin); return 0.2126 * r + 0.7152 * g + 0.0722 * b; };
const ratio = (a, b) => { const x = lum(a), y = lum(b); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05); };

const browser = await puppeteer.launch({ executablePath: process.env.PUPPETEER_EXECUTABLE_PATH || 'C:/Program Files/Google/Chrome/Application/chrome.exe' });
const page = await browser.newPage();
await page.setViewport({ width: 4800, height: 7600 });
await page.goto(board);
const ids = await page.evaluate(() => SCREENS.filter(s => !s.proto).map(s => s.id));
const pairs = new Map(), targets = new Map(), overflow = [], overlaps = [];

for (const id of ids) {
	await page.goto(`${board}?s=${id}`);
	await page.waitForFunction('window.__fitted === true');
	const r = await page.evaluate(() => {
		const col = s => { const m = s.match(/[\d.]+/g).map(Number); return m.length > 3 ? m : [...m, 1]; };
		const bg = e => {
			for (let n = e.parentElement; n; n = n.parentElement) {
				const c = col(getComputedStyle(n).backgroundColor);
				if (c[3] > 0) return c[3] < 1 ? [0, 1, 2].map(i => c[i] * c[3] + [16, 23, 42][i] * (1 - c[3])) : c.slice(0, 3);
			}
			return [11, 16, 32];
		};
		// Only what is on top counts: a label behind a window's dim layer is not being read.
		const onTop = e => {
			const b = e.getBoundingClientRect();
			const t = document.elementFromPoint(b.x + b.width / 2, b.y + b.height / 2);
			return t && (e === t || e.contains(t) || t.contains(e));
		};
		const labels = [], ctl = [], over = [], ov = [];
		document.querySelectorAll('.screen').forEach(s => {
			s.querySelectorAll('.label').forEach(l => {
				if (!onTop(l)) return;
				const inner = l.firstElementChild;
				if (inner && inner.offsetHeight > l.clientHeight + 1) over.push(s.dataset.name + ': ' + l.textContent.slice(0, 50));
				[l, ...l.querySelectorAll('span')].forEach(e => labels.push({ c: col(getComputedStyle(e).color).slice(0, 3), b: bg(l), t: l.textContent.slice(0, 40) }));
			});
			const round = [];
			s.querySelectorAll('.btn, .touch').forEach(b => {
				if (!onTop(b)) return;
				const r = b.getBoundingClientRect();
				const touch = b.className.includes('touch');
				ctl.push({ k: touch ? 'touch' : 'btn', h: Math.round(r.height), l: b.dataset.label || b.textContent });
				if (touch) round.push(r);
			});
			for (let i = 0; i < round.length; i++) for (let j = i + 1; j < round.length; j++) {
				const a = round[i], c = round[j];
				const d = Math.hypot(a.x + a.width / 2 - c.x - c.width / 2, a.y + a.height / 2 - c.y - c.height / 2);
				if (d < (a.width + c.width) / 2) ov.push(s.dataset.name);
			}
		});
		return { labels, ctl, over, ov };
	});
	r.labels.forEach(l => {
		const k = l.c.join() + '/' + l.b.map(Math.round).join();
		if (!pairs.has(k)) pairs.set(k, { ...l, n: 0, r: ratio(l.c, l.b) });
		pairs.get(k).n++;
	});
	r.ctl.forEach(c => { const k = `${c.k}|${c.h}`; targets.set(k, { ...c, n: (targets.get(k)?.n || 0) + 1 }); });
	overflow.push(...r.over);
	overlaps.push(...r.ov);
}
await browser.close();

const sorted = [...pairs.values()].sort((a, b) => a.r - b.r);
console.log(`TEXT: ${pairs.size} colour pairs, below 4.5:1: ${sorted.filter(p => p.r < 4.5).length}`);
sorted.slice(0, 8).forEach(p => console.log(' ', p.r.toFixed(2), `rgb(${p.c})`, 'on', `rgb(${p.b.map(Math.round)})`, `"${p.t}"`, 'x' + p.n));
console.log('OVERFLOW:', overflow.length, overflow.slice(0, 8));
console.log('MATCH CONTROLS OVERLAPPING:', overlaps.length, [...new Set(overlaps)]);
console.log('TARGETS (units; dp = units / 3; 48 dp = 144 units):');
[...targets.values()].sort((a, b) => a.h - b.h).forEach(c => console.log(' ', c.k, c.h, (c.h / 3).toFixed(0) + 'dp', c.h >= 144 ? 'pass' : 'FAIL', 'x' + c.n, c.l));

// Colour-vision simulation (matrices act on linear RGB).
const M = {
	protan: [[.152286, 1.052583, -.204868], [.114503, .786281, .099216], [-.003882, -.048116, 1.051998]],
	deutan: [[.367322, .860646, -.227968], [.280085, .672501, .047413], [-.01182, .04294, .968881]],
	tritan: [[1.255528, -.076749, -.178779], [-.078411, .930809, .147602], [.004733, .691367, .3039]],
};
const lab = l => {
	const X = (.4124564 * l[0] + .3575761 * l[1] + .1804375 * l[2]) / .95047;
	const Y = .2126729 * l[0] + .7151522 * l[1] + .072175 * l[2];
	const Z = (.0193339 * l[0] + .119192 * l[1] + .9503041 * l[2]) / 1.08883;
	const f = t => t > .008856 ? Math.cbrt(t) : 7.787 * t + 16 / 116;
	return [116 * f(Y) - 16, 500 * (f(X) - f(Y)), 200 * (f(Y) - f(Z))];
};
const de = ([L1, a1, b1], [L2, a2, b2]) => {
	const R = Math.PI / 180, Cm = (Math.hypot(a1, b1) + Math.hypot(a2, b2)) / 2;
	const G = .5 * (1 - Math.sqrt(Cm ** 7 / (Cm ** 7 + 25 ** 7)));
	const p1 = (1 + G) * a1, p2 = (1 + G) * a2, c1 = Math.hypot(p1, b1), c2 = Math.hypot(p2, b2);
	const ang = (b, a) => { const v = Math.atan2(b, a) / R; return v < 0 ? v + 360 : v; };
	const h1 = ang(b1, p1), h2 = ang(b2, p2);
	let d = h2 - h1;
	if (c1 * c2 === 0) d = 0; else if (d > 180) d -= 360; else if (d < -180) d += 360;
	const dH = 2 * Math.sqrt(c1 * c2) * Math.sin(d / 2 * R), Lm = (L1 + L2) / 2, cm = (c1 + c2) / 2;
	let hm = h1 + h2;
	if (c1 * c2 !== 0) hm = Math.abs(h1 - h2) <= 180 ? hm / 2 : (h1 + h2 < 360 ? (h1 + h2 + 360) / 2 : (h1 + h2 - 360) / 2);
	const T = 1 - .17 * Math.cos((hm - 30) * R) + .24 * Math.cos(2 * hm * R) + .32 * Math.cos((3 * hm + 6) * R) - .2 * Math.cos((4 * hm - 63) * R);
	const SL = 1 + .015 * (Lm - 50) ** 2 / Math.sqrt(20 + (Lm - 50) ** 2), SC = 1 + .045 * cm, SH = 1 + .015 * cm * T;
	const RT = -2 * Math.sqrt(cm ** 7 / (cm ** 7 + 25 ** 7)) * Math.sin(60 * Math.exp(-(((hm - 275) / 25) ** 2)) * R);
	return Math.sqrt(((L2 - L1) / SL) ** 2 + ((c2 - c1) / SC) ** 2 + (dH / SH) ** 2 + RT * ((c2 - c1) / SC) * (dH / SH));
};
const sets = {
	today: { red: '#FF5A5A', green: '#5AE07A', blue: '#5A9AFF', purple: '#C07AFF', teal: '#5AE0E6', grey: '#E8ECFF' },
	'O-17': { red: '#FF5A5A', yellow: '#F0E442', green: '#1FBF8F', pink: '#E07AB8', blue: '#3C8CFF', grey: '#E8ECFF' },
};
for (const [name, s] of Object.entries(sets)) for (const v of ['normal', 'protan', 'deutan', 'tritan']) {
	const e = Object.entries(s).map(([n, h]) => {
		let c = hex(h).map(lin);
		if (v !== 'normal') c = M[v].map(r => Math.max(0, Math.min(1, r[0] * c[0] + r[1] * c[1] + r[2] * c[2])));
		return [n, lab(c)];
	});
	let best = [1e9];
	for (let i = 0; i < e.length; i++) for (let j = i + 1; j < e.length; j++) {
		const d = de(e[i][1], e[j][1]);
		if (d < best[0]) best = [d, e[i][0] + '-' + e[j][0]];
	}
	console.log('CVD', name, v, best[0].toFixed(1), best[1]);
}

// Checks the prototype: every link points at a frame and a real button, then a long random walk over the buttons
// looks for screens reached in the wrong way. Run: node walk.mjs [steps]
import { createRequire } from 'module';
import { pathToFileURL, fileURLToPath } from 'url';
import path from 'path';

const here = path.dirname(fileURLToPath(import.meta.url));
const puppeteer = createRequire(path.join(here, '../report/tools/diagrams/package.json'))('puppeteer');
const steps = Number(process.argv[2] || 400);
const browser = await puppeteer.launch({ executablePath: process.env.PUPPETEER_EXECUTABLE_PATH || 'C:/Program Files/Google/Chrome/Application/chrome.exe' });
const page = await browser.newPage();
const errors = [];
page.on('pageerror', e => errors.push(e.message));
await page.setViewport({ width: 1280, height: 780 });
await page.goto(pathToFileURL(path.join(here, 'prototype.html')).href);
const wait = ms => new Promise(r => setTimeout(r, ms));
await wait(1200);

// 1. Static: targets exist, and every key finds its button on its frame.
const problems = await page.evaluate(() => {
	const out = [];
	for (const [name, links] of Object.entries(LINKS)) {
		if (!frames[name]) { out.push('no frame: ' + name); continue; }
		const host = document.createElement('div');
		document.body.appendChild(host);
		const s = el(host, 'screen');
		s._w = frames[name].w || 1920; s._h = frames[name].h || 1080;
		const parts = frames[name].build(s) || {};
		for (const [key, target] of Object.entries(links)) {
			if (!target.startsWith('<') && !frames[target]) out.push(`${name}: bad target ${target}`);
			if (key === 'auto' || key === 'any') continue;
			const found = Array.isArray(parts[key]) ? parts[key][0] : parts[key];
			if (!found && ![...s.querySelectorAll('.btn')].some(b => b.dataset.label === key)) out.push(`${name}: no button ${key}`);
		}
		host.remove();
	}
	return out;
});
console.log('STATIC PROBLEMS:', problems.length, problems);

// 2. Random walk. A menu screen may only reach the match through the launch screen or by closing a window in a match.
const isMatch = n => /^SCR-1[0-3] /.test(n);
const isMenu = n => /^SCR-0[1-8] /.test(n) || /^SCR-1[5-9] /.test(n) && !n.includes('hints') && !n.includes('Control-hint') && !n.includes('Over the pause');
const seen = new Set(), bad = new Set();
let flow = 0;
for (let i = 0; i < steps; i++) {
	if (i % 50 === 0) { await page.select('#flow', String(flow++ % 7)); await wait(450); }
	const before = await page.$eval('#name', e => e.textContent);
	const label = await page.evaluate(() => {
		const hot = [...document.querySelectorAll('.hot, .hot-screen')];
		if (!hot.length) return null;
		const e = hot[Math.floor(Math.random() * hot.length)];
		const text = e.dataset.label || 'screen';
		e.click();
		return text;
	});
	await wait(label ? 420 : 1700);
	const after = await page.$eval('#name', e => e.textContent);
	seen.add(after);
	if (label && isMenu(before) && isMatch(after)) bad.add(`${before} --${label}--> ${after}`);
	if (label && /^SCR-13/.test(after) && !/Left-handed/.test(before)) bad.add(`${before} --${label}--> ${after}`);
}
console.log('FRAMES VISITED:', seen.size);
console.log('WRONG TRANSITIONS:', bad.size);
bad.forEach(b => console.log('  ', b));
console.log('JS ERRORS:', errors.length ? [...new Set(errors)] : 'none');
await browser.close();

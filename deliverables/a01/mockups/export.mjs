// Exports the mockup boards to the report figures (Figure 6.8 design system, Figures 6.9-6.27 one board per screen).
// Run from this folder: node export.mjs [01 02 ... | ds]   (no argument: every board)
// Uses the puppeteer that mermaid-cli installs in ../report/tools/diagrams/node_modules and the Chrome on this machine
// (set PUPPETEER_EXECUTABLE_PATH if Chrome is elsewhere). Boards are drawn at half size (0.5), which keeps the
// report images readable and under a few MB each.
import { createRequire } from 'module';
import { fileURLToPath, pathToFileURL } from 'url';
import path from 'path';
import fs from 'fs';

const here = path.dirname(fileURLToPath(import.meta.url));
const require = createRequire(path.join(here, '../report/tools/diagrams/package.json'));
const puppeteer = require('puppeteer');
const chrome = process.env.PUPPETEER_EXECUTABLE_PATH ||
	['C:/Program Files/Google/Chrome/Application/chrome.exe', '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome']
		.find(p => fs.existsSync(p));
const SCALE = 0.5;

const browser = await puppeteer.launch({ executablePath: chrome, headless: true });
const page = await browser.newPage();
await page.setViewport({ width: 1200, height: 800 });
await page.goto(pathToFileURL(path.join(here, 'board.html')).href);
const boards = await page.evaluate(() => SCREENS.filter(s => !s.proto).map(s => ({ id: s.id, figure: s.figure })));
boards.push({ id: 'ds', figure: 'fig-6-8-design-system-sheet', file: 'design-system.html' });
const wanted = process.argv.slice(2);

for (const b of boards.filter(b => !wanted.length || wanted.includes(b.id))) {
	const url = pathToFileURL(path.join(here, b.file || 'board.html')).href + (b.file ? '' : `?s=${b.id}`);
	await page.setViewport({ width: 8000, height: 1000, deviceScaleFactor: SCALE });
	await page.goto(url, { waitUntil: 'load' });
	await page.evaluate(() => document.fonts.ready);
	if (!b.file) await page.waitForFunction('window.__fitted === true');
	const box = await page.$eval('#board', e => { const r = e.getBoundingClientRect(); return { x: r.x, y: r.y, width: r.width, height: r.height }; });
	await page.setViewport({ width: Math.ceil(box.width), height: Math.ceil(box.height), deviceScaleFactor: SCALE });
	const out = path.join(here, '../figures', b.figure + '.png');
	await page.screenshot({ path: out, clip: box });
	console.log('wrote', path.basename(out), `${Math.round(box.width * SCALE)}x${Math.round(box.height * SCALE)}`);
}
await browser.close();

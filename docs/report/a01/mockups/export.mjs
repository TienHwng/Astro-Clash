// Exports each mockup board to the report figure it belongs to (Figures 6.8-6.27).
// Run from this folder: node export.mjs [board.html ...]
// Uses the puppeteer that mermaid-cli installs in ../tools/diagrams/node_modules and the Chrome on this machine
// (set PUPPETEER_EXECUTABLE_PATH if Chrome is elsewhere).
import { createRequire } from 'module';
import { fileURLToPath, pathToFileURL } from 'url';
import path from 'path';
import fs from 'fs';

const here = path.dirname(fileURLToPath(import.meta.url));
const require = createRequire(path.join(here, '../tools/diagrams/package.json'));
const puppeteer = require('puppeteer');

// Board page -> report figure name (chapter 6, section 6.6).
const FIGURES = {
	'design-system.html': 'fig-6-8-design-system-sheet',
	'scr-01-title.html': 'fig-6-9-mockup-scr-01-title',
};

const chrome = process.env.PUPPETEER_EXECUTABLE_PATH ||
	['C:/Program Files/Google/Chrome/Application/chrome.exe', '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome']
		.find(p => fs.existsSync(p));
const pages = process.argv.slice(2).length ? process.argv.slice(2) : Object.keys(FIGURES);
const browser = await puppeteer.launch({ executablePath: chrome, headless: true });
const page = await browser.newPage();
for (const file of pages) {
	await page.setViewport({ width: 4200, height: 1200, deviceScaleFactor: 1 });
	await page.goto(pathToFileURL(path.join(here, file)).href, { waitUntil: 'load' });
	await page.evaluate(() => document.fonts.ready);
	const box = await page.$eval('#board', e => { const r = e.getBoundingClientRect(); return { x: r.x, y: r.y, width: r.width, height: r.height }; });
	await page.setViewport({ width: Math.ceil(box.width), height: Math.ceil(box.height), deviceScaleFactor: 1 });
	const out = path.join(here, '../figures', FIGURES[file] + '.png');
	await page.screenshot({ path: out, clip: box });
	console.log('wrote', path.relative(here, out), `${Math.round(box.width)}x${Math.round(box.height)}`);
}
await browser.close();

// Astro Clash hi-fi mockups: the game's UI kit (PixelUI.cs, PixelFont.cs) redrawn in HTML so each mockup frame
// matches the build. Every value comes from the code and from the tokens of chapter 6, section 6.4. A frame is
// 1920 x 1080 CSS pixels = the game's reference canvas (PixelUI.ReferenceWidth/Height).
//
// Layout follows Unity: place(el, anchor, position, size, pivot) with anchor and pivot in 0..1 and y pointing up,
// exactly like PixelUI.Place, and offsets(el, anchorMin, anchorMax, offsetMin, offsetMax) like RectTransform
// offsets, so screens are transcribed from their C# Build() methods. Data (font, icons, maps) is in data.js.

const T = {
	background: '#0B1020', surface: '#161E34', surfaceRaised: '#222D4C', edge: '#0A0D17', border: '#3C4A70',
	text: '#E8ECFF', muted: '#8A96B8', cyan: '#4FC3E6', yellow: '#FFD166', orange: '#FF9A2E',
	green: '#3FB86A', red: '#D94A4A', blue: '#2F6FD6', purple: '#7B52C9', scrim: 'rgba(0,0,0,0.7)',
};
const PX = 4;                 // PixelUI.PixelScale: one art pixel = 4 units
const BODY_SCALE = 1.2;       // PixelUI.BodyFontScale for VT323
const SHADOW = 'rgba(5,7,13,0.706)';

// ---- Colour -----------------------------------------------------------------------------------------------------

function rgb(hex) {
	const n = parseInt(hex.slice(1), 16);
	return [(n >> 16) & 255, (n >> 8) & 255, n & 255];
}
function lerp(a, b, t) {
	const x = rgb(a), y = rgb(b);
	return '#' + x.map((v, i) => Math.round(v + (y[i] - v) * t).toString(16).padStart(2, '0')).join('');
}

// ---- Pixel font (PixelFont.Render) ------------------------------------------------------------------------------

const HORN = '̛', DOT_BELOW = '̣';
const pixelCache = new Map();

function renderPixelText(text, top, bottom, outline = T.edge, shadow = SHADOW) {
	const key = [text, top, bottom, outline, shadow].join('|');
	if (pixelCache.has(key)) return pixelCache.get(key);
	const runs = [];
	for (const ch of text.normalize('NFD').toUpperCase()) {
		if (/\p{Mn}/u.test(ch)) {
			if (runs.length && runs[runs.length - 1].glyph) runs[runs.length - 1].marks.push(ch);
			continue;
		}
		runs.push({ glyph: ch === ' ' ? null : (GLYPHS[ch] || GLYPHS['?']), marks: [] });
	}
	const runWidth = r => r.glyph ? r.glyph[0].length + (r.marks.includes(HORN) ? 2 : 0) : 3;
	let above = 0, below = 0, textWidth = 0;
	for (const r of runs) {
		let stacked = 0;
		for (const m of r.marks) {
			if (m === DOT_BELOW) below = 2;
			else if (m === HORN) above = Math.max(above, 1);
			else if (ABOVE_MARKS[m]) stacked++;
		}
		above = Math.max(above, stacked * 3);
		textWidth += runWidth(r) + 1;
	}
	textWidth = Math.max(1, textWidth - 1);
	const width = textWidth + 3, height = 7 + above + below + 3, glyphTop = 1 + above;
	const ink = Array.from({ length: height }, () => new Array(width).fill(null));
	const plot = (x, y, shade) => {
		if (x >= 0 && x < width && y >= 0 && y < height) ink[y][x] = lerp(top, bottom, Math.min(1, Math.max(0, shade)));
	};
	let cursor = 1;
	for (const r of runs) {
		if (!r.glyph) { cursor += 4; continue; }
		const gw = r.glyph[0].length;
		r.glyph.forEach((row, gy) => [...row].forEach((c, gx) => { if (c === '#') plot(cursor + gx, glyphTop + gy, gy / 6); }));
		let stack = 0;
		for (const m of r.marks) {
			if (m === HORN) { plot(cursor + gw + 1, glyphTop, 0); plot(cursor + gw + 2, glyphTop - 1, 0); continue; }
			if (m === DOT_BELOW) { plot(cursor + Math.floor(gw / 2), glyphTop + 8, 1); continue; }
			const p = ABOVE_MARKS[m];
			if (!p) continue;
			const left = cursor + Math.floor((gw - p[0].length) / 2), markTop = glyphTop - 3 * (stack + 1);
			p.forEach((row, ry) => [...row].forEach((c, cx) => { if (c === '#') plot(left + cx, markTop + ry, 0); }));
			stack++;
		}
		cursor += runWidth(r) + 1;
	}
	const touches = (x, y) => {
		for (let dy = -1; dy <= 1; dy++) for (let dx = -1; dx <= 1; dx++) {
			const nx = x + dx, ny = y + dy;
			if (nx >= 0 && ny >= 0 && nx < width && ny < height && ink[ny][nx]) return true;
		}
		return false;
	};
	const outlined = (x, y) => !!ink[y][x] || (outline && touches(x, y));
	const canvas = document.createElement('canvas');
	canvas.width = width; canvas.height = height;
	const g = canvas.getContext('2d');
	for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) {
		let c = null;
		if (ink[y][x]) c = ink[y][x];
		else if (outline && touches(x, y)) c = outline;
		else if (shadow && x > 0 && y > 0 && outlined(x - 1, y - 1)) c = shadow;
		if (c) { g.fillStyle = c; g.fillRect(x, y, 1, 1); }
	}
	const r = { url: canvas.toDataURL(), w: width, h: height, above, below };
	pixelCache.set(key, r);
	return r;
}

// A pixel-font label as an <img>; size in units = sprite pixels x `pixel`. maxWidth steps the size down to fit.
function pixelText(parent, text, pixel, top, bottom = top, opts = {}) {
	const r = renderPixelText(text, top, bottom);
	let p = pixel;
	while (opts.maxWidth && p > 2 && r.w * p > opts.maxWidth) p -= 0.5;
	const img = document.createElement('img');
	img.src = r.url;
	img.alt = text;
	img.className = 'px';
	img._w = r.w * p; img._h = r.h * p; img._shift = (r.above - r.below) / 2 * p;
	img._lettersTopRow = 1 + r.above; img._pixel = p;
	img.style.width = img._w + 'px'; img.style.height = img._h + 'px';
	parent.appendChild(img);
	return img;
}

// ---- Layout (PixelUI.Place, RectTransform offsets) ----------------------------------------------------------------

function el(parent, cls = '', tag = 'div') {
	const e = document.createElement(tag);
	if (cls) e.className = cls;
	parent.appendChild(e);
	return e;
}

// A framed parent draws its 1-pixel edge as a CSS border, so its children are laid out from inside that border;
// Unity measures from the outer edge. The inset puts children back where Unity puts them.
const inset = p => p._framed ? PX : 0;

function place(e, anchor, pos, sz, pivot = anchor) {
	const p = e.parentElement;
	const [w, h] = sz || [e._w, e._h];
	e._w = w; e._h = h;
	e.style.position = 'absolute';
	e.style.width = w + 'px'; e.style.height = h + 'px';
	e.style.left = (anchor[0] * p._w + pos[0] - pivot[0] * w - inset(p)) + 'px';
	e.style.top = ((1 - anchor[1]) * p._h - pos[1] - (1 - pivot[1]) * h - inset(p)) + 'px';
	if (e._afterPlace) e._afterPlace();
	return e;
}

function offsets(e, aMin, aMax, oMin, oMax) {
	const p = e.parentElement;
	const left = aMin[0] * p._w + oMin[0], right = aMax[0] * p._w + oMax[0];
	const bottom = aMin[1] * p._h + oMin[1], top = aMax[1] * p._h + oMax[1];
	e._w = right - left; e._h = top - bottom;
	e.style.position = 'absolute';
	e.style.left = (left - inset(p)) + 'px';
	e.style.top = (p._h - top - inset(p)) + 'px';
	e.style.width = e._w + 'px'; e.style.height = e._h + 'px';
	if (e._afterPlace) e._afterPlace();
	return e;
}

function stretch(e, pad = 0) {
	return offsets(e, [0, 0], [1, 1], [pad, pad], [-pad, -pad]);
}

// Older pages used placeIn for children of frames; place() now handles the frame edge itself.
const placeIn = (e, framed, anchor, pos, sz, pivot = anchor) => place(e, anchor, pos, sz, pivot);

// PixelUI.PlaceByLetters: top-left anchored so the top of the letters (not the accents) is `lettersTop` down.
function placeByLetters(img, x, lettersTop) {
	return place(img, [0, 1], [x, -lettersTop + img._lettersTopRow * img._pixel]);
}

// ---- Frames (PixelUI.FrameSprite: 12 x 12 sprite, 9-sliced, 4 units per art pixel) ---------------------------------

function applyFrame(e, fillColor, border, raised = false) {
	e._framed = true;
	e.style.boxSizing = 'border-box';
	e.style.background = fillColor;
	e.style.border = `${PX}px solid ${T.edge}`;
	const shadows = [`inset 0 0 0 ${PX}px ${border}`];
	if (raised) {
		shadows.push(`inset 0 ${2 * PX}px 0 0 ${lerp(fillColor, '#ffffff', 0.25)}`);
		shadows.push(`inset 0 -${2 * PX}px 0 0 ${lerp(fillColor, '#000000', 0.35)}`);
	}
	e.style.boxShadow = shadows.join(', ');
	e.style.clipPath = `polygon(${PX}px 0, calc(100% - ${PX}px) 0, calc(100% - ${PX}px) ${PX}px, 100% ${PX}px,
		100% calc(100% - ${PX}px), calc(100% - ${PX}px) calc(100% - ${PX}px), calc(100% - ${PX}px) 100%, ${PX}px 100%,
		${PX}px calc(100% - ${PX}px), 0 calc(100% - ${PX}px), 0 ${PX}px, ${PX}px ${PX}px)`;
	return e;
}

function frame(parent, fillColor, border, cls = '') {
	return applyFrame(el(parent, 'frame ' + cls), fillColor, border);
}

function fill(parent, color) {
	const e = el(parent, 'fill');
	stretch(e);
	e.style.background = color;
	return e;
}

function dim(parent, alpha = 0.7) {
	return fill(parent, `rgba(0,0,0,${alpha})`);
}

// ---- Widgets ------------------------------------------------------------------------------------------------------

// VT323 text, as PixelUI.Label (font size x 1.2). Supports <color=#hex> tags like TextMeshPro.
function label(parent, text, sz, color, align = 'center', valign = 'middle') {
	const e = el(parent, 'label');
	e.innerHTML = '<div>' + String(text).replace(/&/g, '&amp;').replace(/</g, '&lt;')
		.replace(/&lt;color=(#[0-9a-fA-F]{6})>/g, '<span style="color:$1">').replace(/&lt;\/color>/g, '</span>')
		.replace(/\n/g, '<br>');
	e.style.fontSize = sz * BODY_SCALE + 'px';
	e.style.color = color;
	e.style.textAlign = align;
	e.style.display = 'flex';
	e.style.flexDirection = 'column';
	e.style.justifyContent = valign === 'top' ? 'flex-start' : valign === 'bottom' ? 'flex-end' : 'center';
	return e;
}

// PixelButton: raised frame, border = fill lightened 35%, white pixel label that shrinks to fit.
// state: 'default' | 'pressed' | 'disabled'
function button(parent, text, w, h, fillColor, labelPixel = 4, state = 'default') {
	let color = fillColor;
	if (state === 'disabled') color = lerp(fillColor, T.surface, 0.65);
	if (state === 'pressed') color = lerp(fillColor, '#000000', 0.2);
	const b = applyFrame(el(parent, 'btn'), color, lerp(color, '#ffffff', 0.35), state !== 'pressed');
	b._w = w; b._h = h;
	b.style.width = w + 'px'; b.style.height = h + 'px';
	b.dataset.label = text;
	if (text) {
		const img = pixelText(b, text, labelPixel, T.text, T.text, { maxWidth: w - 24 });
		if (state === 'disabled') img.style.opacity = 0.45;
		place(img, [0.5, 0.5], [0, (state === 'pressed' ? -2 : 2) + img._shift], null, [0.5, 0.5]);
	}
	return b;
}

// PixelUI.Window: a framed panel with a pixel title bar, centred on its parent.
function windowBox(parent, title, w, h, accent, pos = [0, 0]) {
	const win = frame(parent, T.surface, T.border, 'window');
	place(win, [0.5, 0.5], pos, [w, h]);
	if (title) {
		const bar = frame(win, T.surfaceRaised, accent, 'titlebar');
		place(bar, [0.5, 1], [0, -16], [w - 32, 84]);
		win._titleBar = bar;
		win._title = place(pixelText(bar, title, 6, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	}
	return win;
}

// PixelUI.InputField: an edge-coloured well with VT323 text or an italic muted placeholder. Built once placed.
function field(parent, value, placeholder = '', fontSize = 34) {
	const f = frame(parent, T.edge, T.muted, 'field'); // border.input: 5.6:1, Table 6.34
	f._afterPlace = () => {
		f.innerHTML = '';
		const t = label(f, value || placeholder, fontSize, value ? T.text : T.muted, 'left');
		if (!value) t.style.fontStyle = 'italic';
		stretch(t, 0);
		t.style.paddingLeft = '16px';
	};
	return f;
}

// PixelUI.Slider: an edge well with a cyan fill and a white handle with a yellow border. Built once placed.
function slider(parent, value) {
	const s = frame(parent, T.edge, T.muted, 'slider'); // border.input: 5.6:1, Table 6.34
	s._afterPlace = () => {
		s.innerHTML = '';
		const area = el(s); offsets(area, [0, 0], [1, 1], [12, 12], [-12, -12]);
		const f = el(area); f.style.background = T.cyan; offsets(f, [0, 0], [value, 1], [0, 0], [0, 0]);
		const handle = applyFrame(el(s), T.text, T.yellow, true);
		const x = 20 + (s._w - 40) * value;
		offsets(handle, [0, 0], [0, 1], [x - 20, 0], [x + 20, 0]);
	};
	return s;
}

// PixelUI.Row: a framed list row, stacked top to bottom in `list` like ScrollList (spacing `gap`).
function rows(list, height, builders, gap = 12, top = 0) {
	builders.forEach((b, i) => {
		const r = frame(list, b.fill || T.surfaceRaised, T.border, 'row');
		offsets(r, [0, 1], [1, 1], [0, -top - i * (height + gap) - height], [0, -top - i * (height + gap)]);
		b(r);
	});
}

// Starfield: a dark sky with small pixel stars (PixelUI.Starfield), drawn once per seed.
const starCache = new Map();
function starfield(parent, seed = 7, count = 220) {
	if (!starCache.has(seed)) {
		const c = document.createElement('canvas');
		c.width = 480; c.height = 270;
		const g = c.getContext('2d');
		g.fillStyle = T.background; g.fillRect(0, 0, c.width, c.height);
		let s = seed;
		const rnd = () => (s = (s * 1103515245 + 12345) % 2147483648) / 2147483648;
		for (let i = 0; i < count; i++) {
			const x = Math.floor(rnd() * c.width), y = Math.floor(rnd() * c.height), b = rnd();
			g.fillStyle = b > 0.85 ? '#ffffff' : b > 0.5 ? '#9aa6d0' : '#4a5480';
			g.fillRect(x, y, 1, 1);
			if (b > 0.97) { g.fillRect(x - 1, y, 3, 1); g.fillRect(x, y - 1, 1, 3); }
		}
		starCache.set(seed, c.toDataURL());
	}
	const bg = el(parent, 'starfield');
	stretch(bg);
	bg.style.backgroundImage = `url(${starCache.get(seed)})`;
	bg.style.backgroundSize = '1920px 1080px';
	bg.style.imageRendering = 'pixelated';
	return bg;
}

// One of the six ship skins from Art/Ships/Ships.png (32 x 32 cells, Ships_0 at the top).
function ship(parent, index, sz, rotate = 0, opacity = 1) {
	const e = el(parent, 'ship');
	e.style.width = e.style.height = sz + 'px';
	e._w = e._h = sz;
	e.style.backgroundImage = 'url(assets/ships.png)';
	e.style.backgroundSize = `${sz}px ${sz * 6}px`;
	e.style.backgroundPosition = `0 ${-index * sz}px`;
	e.style.imageRendering = 'pixelated';
	if (rotate) e.style.transform = `rotate(${rotate}deg)`;
	e.style.opacity = opacity;
	return e;
}

// A 16 x 16 item icon from ItemIcons.cs (Missile, Laser, Shockwave, SpreadShot, BlackHole, Shield, Repair ...).
const iconCache = new Map();
function itemIcon(parent, name, sz) {
	if (!iconCache.has(name)) {
		const c = document.createElement('canvas');
		c.width = c.height = 16;
		const g = c.getContext('2d');
		ICONS[name].forEach((r, y) => [...r].forEach((ch, x) => { if (ICON_COLORS[ch]) { g.fillStyle = ICON_COLORS[ch]; g.fillRect(x, y, 1, 1); } }));
		iconCache.set(name, c.toDataURL());
	}
	const img = el(parent, 'px', 'img');
	img.src = iconCache.get(name);
	img._w = img._h = sz;
	img.style.width = img.style.height = sz + 'px';
	return img;
}

// MapCatalog.CreatePreview: one pixel per preview character, walls in the map's accent on a dark floor.
function mapPreview(parent, map, scale) {
	const c = document.createElement('canvas');
	c.width = map.preview[0].length; c.height = map.preview.length;
	const g = c.getContext('2d');
	map.preview.forEach((r, y) => [...r].forEach((ch, x) => { g.fillStyle = ch === '#' ? map.accent : '#101628'; g.fillRect(x, y, 1, 1); }));
	const img = el(parent, 'px', 'img');
	img.src = c.toDataURL();
	img._w = c.width * scale; img._h = c.height * scale;
	img.style.width = img._w + 'px'; img.style.height = img._h + 'px';
	return img;
}

// A round touch button (MobileControls.CreateButton): filled circle, dark rim, lighter inner ring, pixel label.
function touchButton(parent, text, sz, color, labelPixel, icon = null) {
	const b = el(parent, 'touch');
	b._w = b._h = sz;
	b.style.width = b.style.height = sz + 'px';
	b.style.borderRadius = '50%';
	b.style.background = `radial-gradient(circle at 50% 42%, ${lerp(color, '#ffffff', 0.1)} 0 60%, ${color} 61% 100%)`;
	b.style.boxShadow = `inset 0 0 0 ${PX}px ${lerp(color, '#ffffff', 0.3)}, 0 0 0 ${PX}px ${T.edge}, inset 0 -${2 * PX}px 0 ${lerp(color, '#000000', 0.3)}`;
	if (icon) place(itemIcon(b, icon, 96), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	else if (text) { const t = pixelText(b, text, labelPixel, T.text); place(t, [0.5, 0.5], [0, t._shift], null, [0.5, 0.5]); }
	return b;
}

// TextMeshPro auto-size (PixelUI.Label): a label too long for its box shrinks, down to 60% of its size.
function fitLabels(root) {
	root.querySelectorAll('.label').forEach(e => {
		const inner = e.firstElementChild;
		if (!inner || !e.clientHeight) return;
		let size = parseFloat(e.style.fontSize);
		const min = size * 0.6;
		while (size > min && inner.offsetHeight > e.clientHeight + 1) { size -= 1; e.style.fontSize = size + 'px'; }
	});
}

// ---- Boards ---------------------------------------------------------------------------------------------------

// ?figma&frame=N shows only the N-th frame of the board (1-based), alone, so one capture gives one clean frame.
const QUERY = new URLSearchParams(location.search);
const ONLY_FRAME = QUERY.has('frame') ? parseInt(QUERY.get('frame'), 10) : 0;
let frameCount = 0;

// A mockup frame of the reference canvas with its name above it ("SCR-01 / Default").
function screenFrame(board, name, w = 1920, h = 1080) {
	frameCount++;
	const wrap = el(board, 'screen-wrap');
	if (ONLY_FRAME && frameCount !== ONLY_FRAME) wrap.style.display = 'none';
	if (ONLY_FRAME === frameCount) document.title = name;
	const cap = el(wrap, 'screen-name');
	cap.textContent = name;
	const s = el(wrap, 'screen');
	s.dataset.name = name;
	s.style.width = w + 'px'; s.style.height = h + 'px';
	s._w = w; s._h = h;
	return s;
}

// ?figma in the address: one column 1920 wide; with &frame=N, one frame filling the page.
if (QUERY.has('figma')) document.addEventListener('DOMContentLoaded', () => {
	document.body.classList.add('figma');
	if (ONLY_FRAME) { document.body.classList.add('single'); document.documentElement.classList.add('single'); }
});

// Astro Clash hi-fi mockups: the game's UI kit (PixelUI.cs, PixelFont.cs) redrawn in HTML so each mockup frame
// matches the build pixel for pixel. Every value below comes from the code and from the tokens of chapter 6,
// section 6.4. A frame is 1920 x 1080 CSS pixels = the game's reference canvas (PixelUI.ReferenceWidth/Height).
//
// Coordinates follow Unity: place(el, parent, anchor, position, size, pivot) with anchor and pivot in 0..1 and
// y pointing up, exactly like PixelUI.Place, so screens can be transcribed from their C# Build() methods.

const T = {
	background: '#0B1020', surface: '#161E34', surfaceRaised: '#222D4C', edge: '#0A0D17', border: '#3C4A70',
	text: '#E8ECFF', muted: '#8A96B8', cyan: '#4FC3E6', yellow: '#FFD166', orange: '#FF9A2E',
	green: '#3FB86A', red: '#D94A4A', blue: '#2F6FD6', purple: '#7B52C9', scrim: 'rgba(0,0,0,0.7)',
};
const PX = 4;                 // PixelUI.PixelScale: one art pixel = 4 units
const BODY_SCALE = 1.2;       // PixelUI.BodyFontScale for VT323
const SHADOW = 'rgba(5,7,13,0.706)';

// ---- Colour helpers -------------------------------------------------------------------------------------------

function rgb(hex) {
	const n = parseInt(hex.slice(1), 16);
	return [(n >> 16) & 255, (n >> 8) & 255, n & 255];
}
function lerp(a, b, t) {
	const x = rgb(a), y = rgb(b);
	return '#' + x.map((v, i) => Math.round(v + (y[i] - v) * t).toString(16).padStart(2, '0')).join('');
}

// ---- Pixel font (PixelFont.Render) ----------------------------------------------------------------------------

const HORN = '̛', DOT_BELOW = '̣';

function renderPixelText(text, top, bottom, outline = T.edge, shadow = SHADOW) {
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
	return { url: canvas.toDataURL(), w: width, h: height, above, below };
}

// A pixel-font label as an <img>; size in units = sprite pixels x `pixel`.
function pixelText(parent, text, pixel, top, bottom = top, opts = {}) {
	const r = renderPixelText(text, top, bottom);
	const img = document.createElement('img');
	img.src = r.url;
	img.alt = text;
	img.className = 'px';
	img.dataset.text = text;
	img._w = r.w * pixel; img._h = r.h * pixel; img._shift = (r.above - r.below) / 2 * pixel;
	img.style.width = img._w + 'px'; img.style.height = img._h + 'px';
	if (opts.maxWidth) {
		let p = pixel;
		while (p > 2 && r.w * p > opts.maxWidth) p -= 0.5;
		img._w = r.w * p; img._h = r.h * p; img._shift = (r.above - r.below) / 2 * p;
		img.style.width = img._w + 'px'; img.style.height = img._h + 'px';
	}
	parent.appendChild(img);
	return img;
}

// ---- Layout (PixelUI.Place) -----------------------------------------------------------------------------------

function el(parent, cls = '', tag = 'div') {
	const e = document.createElement(tag);
	if (cls) e.className = cls;
	parent.appendChild(e);
	return e;
}

function size(e) {
	return [e._w ?? parseFloat(e.style.width), e._h ?? parseFloat(e.style.height)];
}

function place(e, anchor, pos, sz, pivot = anchor) {
	const p = e.parentElement;
	const pw = p._w ?? p.clientWidth, ph = p._h ?? p.clientHeight;
	const [w, h] = sz || size(e);
	e._w = w; e._h = h;
	e.style.position = 'absolute';
	e.style.width = w + 'px'; e.style.height = h + 'px';
	e.style.left = (anchor[0] * pw + pos[0] - pivot[0] * w) + 'px';
	e.style.top = ((1 - anchor[1]) * ph - pos[1] - (1 - pivot[1]) * h) + 'px';
	return e;
}

function stretch(e, inset = 0) {
	const p = e.parentElement;
	e.style.position = 'absolute';
	e.style.left = e.style.top = inset + 'px';
	e.style.right = e.style.bottom = inset + 'px';
	e._w = (p._w ?? p.clientWidth) - 2 * inset; e._h = (p._h ?? p.clientHeight) - 2 * inset;
	return e;
}

// ---- Frames (PixelUI.FrameSprite: 12 x 12 sprite, 9-sliced, 4 units per art pixel) -------------------------------

function applyFrame(e, fill, border, raised = false) {
	e.style.boxSizing = 'border-box';
	e.style.background = fill;
	e.style.border = `${PX}px solid ${T.edge}`;
	const shadows = [`inset 0 0 0 ${PX}px ${border}`];
	if (raised) {
		shadows.push(`inset 0 ${2 * PX}px 0 0 ${lerp(fill, '#ffffff', 0.25)}`);
		shadows.push(`inset 0 -${2 * PX}px 0 0 ${lerp(fill, '#000000', 0.35)}`);
	}
	e.style.boxShadow = shadows.join(', ');
	// The cut corners: one art pixel missing at each corner.
	e.style.clipPath = `polygon(${PX}px 0, calc(100% - ${PX}px) 0, calc(100% - ${PX}px) ${PX}px, 100% ${PX}px,
		100% calc(100% - ${PX}px), calc(100% - ${PX}px) calc(100% - ${PX}px), calc(100% - ${PX}px) 100%, ${PX}px 100%,
		${PX}px calc(100% - ${PX}px), 0 calc(100% - ${PX}px), 0 ${PX}px, ${PX}px ${PX}px)`;
	return e;
}

function frame(parent, fill, border, cls = '') {
	return applyFrame(el(parent, 'frame ' + cls), fill, border);
}

// ---- Widgets --------------------------------------------------------------------------------------------------

// VT323 text, as PixelUI.Label (font size x 1.2).
function label(parent, text, sz, color, align = 'center', valign = 'middle') {
	const e = el(parent, 'label');
	e.textContent = text;
	e.style.fontSize = sz * BODY_SCALE + 'px';
	e.style.color = color;
	e.style.textAlign = align;
	e.style.display = 'flex';
	e.style.alignItems = valign === 'top' ? 'flex-start' : valign === 'bottom' ? 'flex-end' : 'center';
	e.style.justifyContent = align === 'left' ? 'flex-start' : align === 'right' ? 'flex-end' : 'center';
	return e;
}

// PixelButton: raised frame, border = fill lightened 35%, white pixel label that shrinks to fit.
// state: 'default' | 'pressed' | 'disabled'
function button(parent, text, w, h, fill, labelPixel = 4, state = 'default') {
	let color = fill;
	if (state === 'disabled') color = lerp(fill, T.surface, 0.65);
	if (state === 'pressed') color = lerp(fill, '#000000', 0.2);
	const b = applyFrame(el(parent, 'btn'), color, lerp(color, '#ffffff', 0.35), state !== 'pressed');
	b._w = w; b._h = h;
	b.style.width = w + 'px'; b.style.height = h + 'px';
	b.dataset.label = text;
	const img = pixelText(b, text, labelPixel, T.text, T.text, { maxWidth: w - 24 });
	if (state === 'disabled') img.style.opacity = 0.45;
	const dy = (state === 'pressed' ? 2 - 4 : 2) + img._shift;
	placeIn(img, b, [0.5, 0.5], [0, dy], null, [0.5, 0.5]);
	return b;
}

// A framed window with a pixel title bar (PixelUI.Window).
function windowBox(parent, title, w, h, accent, pos = [0, 0]) {
	const win = frame(parent, T.surface, T.border, 'window');
	place(win, [0.5, 0.5], pos, [w, h]);
	if (title) {
		const bar = frame(win, T.surfaceRaised, accent, 'titlebar');
		placeIn(bar, win, [0.5, 1], [0, -16], [w - 32, 84]);
		const t = pixelText(bar, title, 6, T.yellow, T.orange);
		placeIn(t, bar, [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	}
	return win;
}

// Place inside a framed element: Unity measures from the frame's outer edge, CSS from inside the border.
function placeIn(e, framed, anchor, pos, sz, pivot = anchor) {
	place(e, anchor, pos, sz, pivot);
	e.style.left = (parseFloat(e.style.left) - PX) + 'px';
	e.style.top = (parseFloat(e.style.top) - PX) + 'px';
	return e;
}

// Input field (PixelUI.InputField): edge-coloured well with VT323 text or a muted placeholder.
function inputField(parent, value, placeholder, fontSize = 34) {
	const f = frame(parent, T.edge, T.border, 'field');
	const t = label(f, value || placeholder, fontSize, value ? T.text : T.muted, 'left');
	if (!value) t.style.fontStyle = 'italic';
	stretch(t, 0);
	t.style.paddingLeft = '16px';
	return f;
}

// Starfield: a dark sky with two layers of small pixel stars (PixelUI.Starfield).
function starfield(parent, seed, count = 220) {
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
	const bg = el(parent, 'starfield');
	stretch(bg);
	bg.style.backgroundImage = `url(${c.toDataURL()})`;
	bg.style.backgroundSize = '100% 100%';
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
	e.style.transform = `rotate(${rotate}deg)`;
	e.style.opacity = opacity;
	return e;
}

// ---- Boards ---------------------------------------------------------------------------------------------------

// A mockup frame of the reference canvas with its name above it ("SCR-01 / Default").
// ?figma&frame=N shows only the N-th frame of the board (1-based), alone and without its name, so one
// html.to.design capture gives exactly one clean Figma frame.
const QUERY = new URLSearchParams(location.search);
const ONLY_FRAME = QUERY.has('frame') ? parseInt(QUERY.get('frame'), 10) : 0;
let frameCount = 0;

function screenFrame(board, name, w = 1920, h = 1080) {
	frameCount++;
	const wrap = el(board, 'screen-wrap');
	if (ONLY_FRAME && frameCount !== ONLY_FRAME) wrap.style.display = 'none';
	if (ONLY_FRAME) document.title = name;
	const cap = el(wrap, 'screen-name');
	cap.textContent = name;
	const s = el(wrap, 'screen');
	s.dataset.name = name;
	s.style.width = w + 'px'; s.style.height = h + 'px';
	s._w = w; s._h = h;
	return s;
}

// ?figma in the address: the single-column layout for html.to.design (see README).
if (location.search.includes('figma')) document.addEventListener('DOMContentLoaded', () => {
	document.body.classList.add('figma');
	if (ONLY_FRAME) { document.body.classList.add('single'); document.documentElement.classList.add('single'); }
});

// Every mockup screen and state of chapter 6, Table 6.29 (SCR-01 to SCR-19). Built screens are transcribed from
// their C# Build() methods (sizes and positions as in the code); Planned screens (SCR-17, SCR-18, the Practice
// setup and the online-data deletion) follow the wireframes chosen in Figure 6.7 and the specs of section 6.5.
// board.html?s=NN draws one screen's board; prototype.html links the frames along flows P-1 to P-6.

const OPEN_ARENA = MAPS[0], ASTRO_STATION = MAPS[1];

// ---- Shared pieces --------------------------------------------------------------------------------------------------

function titleScreen(s, o = {}) {
	starfield(s, 7, 260);
	[[0, 150, -620, 300, 40], [2, 120, 700, -120, -30], [4, 100, -760, -380, 70], [5, 140, 820, 330, 200]]
		.forEach(([i, sz, x, y, r]) => place(ship(s, i, sz, r, 0.55), [0.5, 0.5], [x, y], [sz, sz], [0.5, 0.5]));
	const title = el(s); place(title, [0.5, 0.5], [0, 250], [1200, 420], [0.5, 0.5]);
	place(pixelText(title, 'ASTRO', 17, T.yellow, T.orange), [0.5, 0.5], [0, 105], null, [0.5, 0.5]);
	place(pixelText(title, 'CLASH', 17, T.orange, T.red), [0.5, 0.5], [0, -65], null, [0.5, 0.5]);
	place(pixelText(title, 'RECOIL ARENA', 6, T.cyan, lerp(T.cyan, '#ffffff', 0.4)), [0.5, 0.5], [0, -190], null, [0.5, 0.5]);
	place(pixelText(s, 'PILOT', 4, T.muted), [0, 1], [40, -40]);
	place(field(s, o.name ?? 'khoi'), [0, 1], [40, -90], [460, 80]);
	const col = 660, half = (col - 20) / 2;
	const b = {};
	b.play = place(button(s, 'PLAY', col, 110, T.green, 8), [0.5, 0.5], [0, -95], null, [0.5, 0.5]);
	b.practice = place(button(s, 'PRACTICE', col, 88, T.orange, 6), [0.5, 0.5], [0, -210], null, [0.5, 0.5]);
	b.tutorial = place(button(s, 'TUTORIAL', half, 88, T.purple, 5), [0.5, 0.5], [-(half + 20) / 2, -310], null, [0.5, 0.5]);
	b.settings = place(button(s, 'SETTINGS', half, 88, T.blue, 5), [0.5, 0.5], [(half + 20) / 2, -310], null, [0.5, 0.5]);
	if (o.historyRow) {
		b.history = place(button(s, 'HISTORY', half, 88, T.surfaceRaised, 5), [0.5, 0.5], [-(half + 20) / 2, -410], null, [0.5, 0.5]);
		b.leaderboard = place(button(s, 'LEADERBOARD', half, 88, T.surfaceRaised, 5), [0.5, 0.5], [(half + 20) / 2, -410], null, [0.5, 0.5]);
		place(pixelText(s, 'PLANNED', 4, T.yellow), [0.5, 0.5], [half + 60, -410], null, [0, 0.5]);
	}
	place(label(s, 'v1.1  -  Mobile Application Development', 24, T.muted, 'right'), [1, 0], [-30, 20], [900, 40]);
	return b;
}

// LobbyScreen: top bar, LOADOUT on the left, the right panel (title bar + content view). Returns the parts.
function lobbyBase(s, o = {}) {
	starfield(s, 11, 200);
	const b = {};
	place(pixelText(s, 'LOBBY', 8, T.yellow, T.orange), [0, 1], [40, -26]);
	place(pixelText(s, 'PILOT', 4, T.muted), [0, 1], [370, -48]);
	place(field(s, o.name ?? 'khoi'), [0, 1], [510, -26], [460, 80]);
	b.back = place(button(s, 'BACK', 220, 80, T.red), [1, 1], [-40, -26]);
	b.settings = place(button(s, 'SETTINGS', 320, 80, T.surfaceRaised), [1, 1], [-280, -26]);

	const lo = windowBox(s, 'LOADOUT', 560, 900, T.cyan);
	place(lo, [0, 0], [40, 30], [560, 900]);
	const shipCard = place(frame(lo, T.surfaceRaised, T.border), [0.5, 1], [0, -120], [500, 250]);
	const pad = place(frame(shipCard, T.edge, T.border), [0, 0.5], [24, 0], [200, 200]);
	place(ship(pad, o.skin ?? 5, 160), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	place(pixelText(shipCard, 'SHIP', 5, T.text), [0, 1], [250, -40]);
	b.ship = place(button(shipCard, 'CHANGE', 220, 80, T.blue), [0, 0], [250, 30]);
	const map = o.map ?? OPEN_ARENA;
	const mapCard = place(frame(lo, T.surfaceRaised, T.border), [0.5, 1], [0, -395], [500, 330]);
	place(pixelText(mapCard, 'MAP', 5, T.text), [0, 1], [24, -24]);
	place(pixelText(mapCard, map.name, 4, map.accent), [1, 1], [-24, -30]);
	const mapPad = place(frame(mapCard, T.edge, T.border), [0.5, 1], [0, -90], [452, 232]);
	place(mapPreview(mapPad, map, 9), [0.5, 0.5], [0, 14], null, [0.5, 0.5]);
	if (o.guestMap) place(label(mapPad, 'The host picks the map', 24, T.muted), [0.5, 0], [0, 18], [420, 40]);
	else b.map = place(button(mapPad, 'CHANGE', 220, 64, T.orange), [0.5, 0], [0, 8]);
	b.powerUps = place(button(lo, 'POWER-UPS', 500, 96, T.purple, 5), [0.5, 0], [0, 40]);

	const panel = offsets(frame(s, T.surface, T.border), [0, 0], [1, 1], [640, 30], [-40, -150]);
	const bar = offsets(frame(panel, T.surfaceRaised, T.yellow), [0, 1], [1, 1], [16, -100], [-16, -16]);
	place(pixelText(bar, o.title ?? 'LOBBY LIST', 6, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	b.panel = panel;
	b.view = offsets(el(panel), [0, 0], [1, 1], [0, 0], [0, -110]);
	if (o.status) offsets(label(panel, o.status, 26, T.yellow), [0, 0], [1, 0], [30, 140], [-30, 180]);
	return b;
}

const NAME_COL = [0.03, 0.33], MODE_COL = [0.35, 0.53], MAP_COL = [0.55, 0.71], PLAYERS_COL = [0.73, 0.84];
const inColumn = (e, c) => offsets(e, [c[0], 0], [c[1], 1], [0, 0], [0, 0]);

// The LOBBY LIST view. lobbies: [{name, mode, map, players}]; filter: 0 ALL, 1 QUICK MATCH, 2 CLASSIC.
function browseView(b, o = {}) {
	const v = b.view, state = o.disabled ? 'disabled' : 'default';
	b.create = place(button(v, 'CREATE', 250, 84, T.green, 4, state), [0, 1], [30, -10]);
	place(button(v, 'REFRESH', 270, 84, T.blue, 4, state), [0, 1], [300, -10]);
	b.joinCode = place(button(v, 'JOIN', 180, 84, T.orange, 4, state), [1, 1], [-30, -10]);
	place(field(v, o.code ?? '', 'Lobby code'), [1, 1], [-230, -10], [280, 84]);
	place(pixelText(v, 'SHOW', 3, T.muted), [0, 1], [34, -126]);
	let x = 120;
	['ALL', 'QUICK MATCH', 'CLASSIC'].forEach((t, i) => {
		const w = [140, 260, 200][i], sel = (o.filter ?? 0) === i;
		place(button(v, t, w, 56, sel ? [T.cyan, T.blue, T.orange][i] : T.surfaceRaised, 3), [0, 1], [x, -110]);
		x += w + 14;
	});
	[['NAME', NAME_COL], ['MODE', MODE_COL], ['MAP', MAP_COL], ['PLAYERS', PLAYERS_COL]].forEach(([t, c]) =>
		place(pixelText(v, t, 3, T.muted), [c[0], 1], [30, -186], null, [0, 1]));
	const list = offsets(el(v), [0, 0], [1, 1], [30, 200], [-30, -230]);
	b.rows = [];
	rows(list, 96, (o.lobbies || []).map(l => r => {
		inColumn(label(r, l.name, 32, T.text, 'left'), NAME_COL);
		inColumn(label(r, l.mode, 28, l.mode === 'Classic' ? T.orange : T.cyan, 'left'), MODE_COL);
		inColumn(label(r, l.map.name, 28, l.map.accent, 'left'), MAP_COL);
		inColumn(label(r, l.players, 30, T.muted, 'left'), PLAYERS_COL);
		b.rows.push(place(button(r, 'JOIN', 170, 64, T.green), [1, 0.5], [-20, 0], null, [1, 0.5]));
	}));
	b.quick = place(button(v, 'QUICK JOIN', 540, 90, T.green, 5, state), [0.5, 0], [-290, 30]);
	b.lan = place(button(v, 'LAN PLAY (SAME WI-FI)', 540, 90, T.cyan, 4), [0.5, 0], [290, 30]);
	if (o.empty) place(label(v, o.empty, 30, T.muted), [0.5, 0.5], [0, 40], [1000, 90]);
	if (o.offline) {
		const a = el(v); place(a, [0.5, 0.5], [0, -50], [640, 84], [0.5, 0.5]);
		b.practice = place(button(a, 'PRACTICE', 300, 84, T.orange, 5), [0, 0.5], [0, 0]);
		place(button(a, 'RETRY', 300, 84, T.blue, 5), [1, 0.5], [0, 0]);
	}
	return b;
}

const LOBBIES = [
	{ name: "Linh's room", mode: 'Quick Match 120s', map: OPEN_ARENA, players: '2 / 4' },
	{ name: 'Friday night', mode: 'Classic', map: ASTRO_STATION, players: '1+2 / 4' },
	{ name: "Minh's room", mode: 'Quick Match 60s', map: ASTRO_STATION, players: '3 / 4' },
];

// The ROOM view (online room, SCR-04).
function roomView(b, o = {}) {
	const v = b.view;
	const name = label(v, o.room ?? "khoi's room", 44, T.text, 'left', 'top'); name.style.fontWeight = 'bold';
	place(name, [0, 1], [40, -14], [760, 60]);
	place(pixelText(v, 'CODE ' + (o.code ?? 'TRQM6N'), 5, T.yellow), [1, 1], [-40, -20]);
	place(label(v, o.mapLine ?? 'Map: Open Arena   -   2 + 1 bots / 4', 30, T.orange, 'left', 'top'), [0, 1], [40, -84], [560, 44]);
	place(label(v, o.matchLine ?? 'Quick Match 120s  -  1 normal bot', 30, T.cyan, 'right', 'top'), [1, 1], [-40, -84], [580, 44]);
	const list = offsets(el(v), [0, 0], [1, 1], [30, 200], [-30, -150]);
	const isHost = o.host !== false;
	rows(list, 96, (o.players || []).map(p => Object.assign(r => {
		offsets(label(r, p.you ? `${p.name}  (you)` : p.name, 34, T.text, 'left'), [0, 0], [1, 1], [30, 0], [-360, 0]);
		if (p.host) place(pixelText(r, 'HOST', 4, T.yellow, T.orange), [1, 0.5], [-220, 0], null, [1, 0.5]);
		if (p.bot) place(pixelText(r, 'AI', 4, T.cyan), [1, 0.5], [-220, 0], null, [1, 0.5]);
		if (isHost && p.bot) place(button(r, 'REMOVE', 190, 64, T.red), [1, 0.5], [-20, 0], null, [1, 0.5]);
		else if (isHost && !p.you) place(button(r, 'KICK', 160, 64, T.red), [1, 0.5], [-20, 0], null, [1, 0.5]);
	}, { fill: p.bot ? lerp(T.surfaceRaised, T.purple, 0.15) : p.you ? lerp(T.surfaceRaised, T.cyan, 0.15) : T.surfaceRaised })));
	b.leave = place(button(v, 'LEAVE', 260, 96, T.red, 5), [0, 0], [30, 30]);
	b.matchSettings = place(button(v, isHost ? 'MATCH SETTINGS' : 'VIEW SETTINGS', 440, 96, T.purple, 4), [0, 0], [310, 30]);
	if (isHost) b.start = place(button(v, 'START', 300, 96, T.green, 6), [1, 0], [-30, 30]);
	else place(label(v, 'Waiting for the host to start...', 30, T.muted, 'right'), [1, 0], [-40, 56], [700, 44]);
	return b;
}

// The launch overlay (SCR-09) over whatever is behind it.
function launchOverlay(s, headline, tip) {
	dim(s, 0.85);
	place(pixelText(s, headline, 9, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	place(pixelText(s, 'TIP', 4, T.cyan), [0.5, 0], [0, 210]);
	place(label(s, tip, 34, T.text), [0.5, 0], [0, 90], [1500, 110]);
}

// LobbyScreen.BuildLanDialog. rooms: [{host, details}]
function lanDialog(s, o = {}) {
	dim(s);
	const w = windowBox(s, 'LAN PLAY', 1100, 960, T.cyan);
	const b = {};
	place(pixelText(w, 'ROOMS ON THIS WI-FI', 4, T.text), [0, 1], [60, -128]);
	const box = place(frame(w, T.edge, T.border), [0.5, 1], [0, -170], [980, 300]);
	if (!o.rooms || !o.rooms.length) stretch(label(box, 'Looking for rooms... Ask a friend on the same Wi-Fi to press HOST.', 26, T.muted), 30);
	b.rooms = [];
	(o.rooms || []).forEach((room, i) => {
		const r = offsets(frame(box, T.surfaceRaised, T.border), [0, 1], [1, 1], [12, -12 - i * 72 - 64], [-12, -12 - i * 72]);
		offsets(label(r, `${room.host}'s room`, 26, T.text, 'left', 'bottom'), [0, 0], [1, 1], [20, 32], [-190, -2]);
		offsets(label(r, room.details, 22, T.muted, 'left', 'top'), [0, 0], [1, 1], [20, 2], [-190, -32]);
		b.rooms.push(place(button(r, 'JOIN', 160, 50, T.green), [1, 0.5], [-10, 0]));
	});
	place(pixelText(w, 'MATCH', 4, T.text), [0, 1], [60, -505]);
	place(label(w, o.summary ?? 'Quick Match 120s  -  no bots', 28, T.cyan, 'left'), [0, 1], [220, -497], [560, 44]);
	b.change = place(button(w, 'CHANGE', 220, 76, T.purple), [1, 1], [-60, -487]);
	b.host = place(button(w, 'HOST A ROOM', 560, 100, T.green, 6), [0.5, 1], [0, -585]);
	place(pixelText(w, 'OR BY ADDRESS', 3, T.muted), [0, 1], [60, -735]);
	place(field(w, o.address ?? '192.168.1.', '', 30), [1, 1], [-260, -715], [420, 70]);
	b.join = place(button(w, 'JOIN', 180, 70, T.blue), [1, 1], [-60, -715]);
	if (o.status) place(label(w, o.status, 26, T.yellow), [0.5, 1], [0, -800], [980, 40]);
	b.cancel = place(button(w, 'CANCEL', 280, 84, T.surfaceRaised, 5), [0.5, 0], [0, 30]);
	return b;
}

// MatchSettingsPanel (SCR-05). o: {mode, seconds, bots, level, editable, practice}
function matchSettings(s, o = {}) {
	dim(s);
	const w = windowBox(s, o.practice ? 'PRACTICE' : 'MATCH SETTINGS', 1320, 960, T.yellow);
	const b = {};
	const section = (t, y) => place(pixelText(w, t, 4, T.muted), [0, 1], [50, y]);
	const quick = (o.mode ?? 0) === 0, editable = o.editable !== false;
	section('MODE', -120);
	const card = (x, title, accent, text, selected, selFill, selBorder, icon) => {
		const c = place(frame(w, selected ? selFill : T.surfaceRaised, selected ? selBorder : T.border), [0.5, 1], [x, -160], [600, 220]);
		const pic = icon(c); place(pic, [0, 0.5], [30, 0], [130, 130]);
		placeByLetters(pixelText(c, title, 5, accent, lerp(accent, '#ffffff', 0.4)), 185, 42);
		place(label(c, text, 26, T.text, 'left', 'top'), [0, 1], [185, -100], [390, 100]);
		return c;
	};
	b.quickCard = card(-330, 'QUICK MATCH', T.blue, 'Most kills when time runs out.\n3 health, respawn after 3 s.', quick,
		lerp(T.surfaceRaised, T.blue, 0.35), T.cyan, c => ship(c, 5, 130));
	b.classicCard = card(330, 'CLASSIC', T.orange, 'Last pilot standing wins the round.\nFirst to 5 points wins. 1 hull + pilot.', !quick,
		lerp(T.surfaceRaised, T.orange, 0.3), T.yellow, c => ship(c, 1, 130));
	section('TIME', -430);
	if (quick) {
		const row = place(el(w), [0.5, 1], [60, -410], [1000, 84]);
		[30, 60, 90, 120].forEach((sec, i) => place(button(row, `${sec}S`, 210, 84, sec === (o.seconds ?? 120) ? T.cyan : T.surfaceRaised, 4,
			editable ? 'default' : 'disabled'), [0, 0.5], [i * 230, 0]));
	} else place(label(w, 'No clock: rounds go on until one pilot is left.', 30, T.muted, 'left'), [0.5, 1], [60, -430], [1000, 44]);
	section('BOTS', -560);
	const bots = o.bots ?? 0, maxBots = o.practice ? 7 : 3;
	const botRow = place(el(w), [0.5, 1], [60, -540], [1000, 84]);
	place(button(botRow, '-', 90, 84, T.surfaceRaised, 6, editable && bots > (o.practice ? 1 : 0) ? 'default' : 'disabled'), [0, 0.5], [0, 0]);
	place(pixelText(botRow, String(bots), 6, T.yellow), [0, 0.5], [110, 0]);
	place(button(botRow, '+', 90, 84, T.surfaceRaised, 6, editable && bots < maxBots ? 'default' : 'disabled'), [0, 0.5], [190, 0]);
	const levelRow = place(el(botRow), [1, 0.5], [0, 0], [680, 84]);
	['EASY', 'NORMAL', 'HARD'].forEach((t, i) => place(button(levelRow, t, 210, 84,
		i === (o.level ?? 1) ? [T.green, T.orange, T.red][i] : T.surfaceRaised, 4, editable && bots > 0 ? 'default' : 'disabled'), [0, 0.5], [i * 230, 0]));
	if (!editable) place(label(w, 'Only the host can change these.', 28, T.muted), [0.5, 0], [0, 140], [1000, 40]);
	if (o.practice) {
		b.back = place(button(w, 'BACK', 300, 90, T.surfaceRaised, 5), [0.5, 0], [-170, 36]);
		b.start = place(button(w, 'START', 300, 90, T.green, 5), [0.5, 0], [170, 36]);
	} else b.done = place(button(w, 'DONE', 300, 90, T.green, 5), [0.5, 0], [0, 36]);
	return b;
}

// The match: arena, HUD (PlayerStatusHud, MatchHud timer, mini map, MENU) and touch controls (MobileControls).
function matchBase(s, o = {}) {
	const b = {};
	const a = el(s, 'arena'); stretch(a);
	a.style.background = `linear-gradient(#1a223a 2px, transparent 2px) 0 0 / 96px 96px,
		linear-gradient(90deg, #1a223a 2px, transparent 2px) 0 0 / 96px 96px, #10172a`;
	const block = (x, y, w, h, hazard) => {
		const e = el(a); place(e, [0.5, 0.5], [x, y], [w, h], [0.5, 0.5]);
		e.style.background = hazard ? 'repeating-linear-gradient(45deg, #FF9A2E 0 16px, #3a2408 16px 32px)' : '#2a3452';
		e.style.boxShadow = hazard ? 'none' : 'inset 0 0 0 4px #4FC3E6, inset 0 0 0 8px #2a3452, inset 0 0 0 10px #3b4770';
	};
	[[-640, 120, 520, 120], [380, -40, 130, 420], [-40, 470, 130, 220], [700, -260, 360, 120]].forEach(w => block(...w));
	[[60, 300, 1120, 44, true], [-480, 0, 44, 640, true]].forEach(w => block(...w));
	// Ships: own in the centre, enemies around.
	const tag = (x, y, skin, name, color, hp, rot) => {
		const g = el(a); place(g, [0.5, 0.5], [x, y], [220, 200], [0.5, 0.5]);
		place(ship(g, skin, 100, rot), [0.5, 0.5], [0, -14], null, [0.5, 0.5]);
		place(pixelText(g, name, 3, color), [0.5, 1], [0, -6], null, [0.5, 1]);
		for (let i = 0; i < 3; i++) {
			const p = el(g); p.style.background = i < hp ? '#4fd07a' : '#2a3048'; p.style.outline = `3px solid ${T.edge}`;
			place(p, [0.5, 1], [(i - 1) * 22, -46], [14, 10], [0.5, 1]);
		}
	};
	if (!o.noShip) {
		tag(0, -20, 5, o.me ?? 'KHOI', T.cyan, o.hp ?? 3, 0);
		const ring = el(a); place(ring, [0.5, 0.5], [0, -34], [170, 170], [0.5, 0.5]);
		ring.style.borderRadius = '50%'; ring.style.border = '4px dashed rgba(79,195,230,0.6)';
	}
	tag(600, 40, 1, 'BOT 1', T.red, 2, 200);
	tag(-300, -330, 3, 'BOT 2', T.red, 3, 30);
	// Bullets
	[[60, 60], [90, 100], [120, 140]].forEach(([x, y]) => { const d = el(a); place(d, [0.5, 0.5], [x, y], [10, 10], [0.5, 0.5]); d.style.background = T.cyan; });
	if (o.lastLife) a.style.boxShadow = 'inset 0 0 160px 40px rgba(217,74,74,0.7)';

	// Status panel: HP and DASH, or a state word.
	const panel = place(frame(s, 'rgba(23,31,51,0.85)', T.border), [0, 1], [30, -30], [500, 160]);
	if (o.state) place(pixelText(panel, o.state, 5, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	else {
		place(pixelText(panel, 'HP', 4, T.text), [0, 1], [24, -30]);
		for (let i = 0; i < 3; i++) place(frame(panel, i < (o.hp ?? 3) ? '#4fd07a' : '#1a2033', T.edge), [0, 1], [176 + i * 86, -24], [76, 44]);
		if (o.shield) place(frame(panel, T.cyan, T.edge), [0, 1], [176 + 3 * 86, -24], [44, 44]);
		place(pixelText(panel, 'DASH', 4, T.text), [0, 1], [24, -100]);
		const track = place(frame(panel, T.edge, T.border), [0, 1], [176, -96], [248, 40]);
		for (let i = 0; i < 3; i++) { const sg = el(track); place(sg, [0, 0.5], [6 + i * 78, 0], [72, 20], [0, 0.5]); sg.style.background = i < (o.dash ?? 3) ? T.yellow : '#2a3048'; }
	}
	// Timer plate (Quick Match) or ROUND n (Classic).
	const plate = place(frame(s, 'rgba(23,31,51,0.85)', T.border), [0.5, 1], [0, -20], [o.round ? 380 : 300, 110]);
	const timerText = o.round || o.timer || '1:59';
	const urgent = /^0:0/.test(timerText);
	place(pixelText(plate, timerText, o.round ? 4.9 : 7, urgent ? T.red : T.text, urgent ? lerp(T.red, T.orange, 0.5) : T.cyan), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	// Mini map (top right) and MENU beside it.
	const mini = place(frame(s, 'rgba(10,15,28,0.85)', T.border), [1, 1], [-30, -30], [376, 210]);
	const outline = el(mini); place(outline, [0.5, 0.5], [0, 0], [300, 150], [0.5, 0.5]); outline.style.outline = `3px solid ${T.orange}`;
	[[-60, 20, T.cyan], [90, -30, T.red], [-120, -50, T.red]].forEach(([x, y, c]) => { const d = el(mini); place(d, [0.5, 0.5], [x, y], [14, 14], [0.5, 0.5]); d.style.background = c; });
	[[0, 0], [40, 30], [-40, -30], [100, 40]].forEach(([x, y]) => { const d = el(mini); place(d, [0.5, 0.5], [x, y], [6, 6], [0.5, 0.5]); d.style.background = T.yellow; });
	b.menu = place(button(s, 'MENU', 200, 80, T.surfaceRaised), [1, 1], [-(30 + 376 + 20), -30]);
	if (o.ping) place(label(s, 'PING 24 ms', 22, T.green), [1, 1], [-(30 + 376 + 20), -116], [200, 30]);
	if (o.feed) o.feed.forEach((line, i) => place(pixelText(s, line[0], 3.5, line[1]), [1, 1], [-30, -260 - i * 48], null, [1, 1]));

	// Touch controls: joystick bottom-left, FIRE / DASH / POWER bottom-right (mirrored when left-handed).
	const k = o.scale ?? 1, left = o.leftHanded;
	const side = (x) => left ? [0, 0] : [1, 0];
	const stick = el(s); place(stick, left ? [1, 0] : [0, 0], [(left ? -1 : 1) * (80 + 160) * k, (80 + 160) * k], [320 * k, 320 * k], [0.5, 0.5]);
	stick.style.borderRadius = '50%'; stick.style.background = 'rgba(34,45,76,0.55)';
	stick.style.boxShadow = `0 0 0 6px ${T.muted}, inset 0 0 0 60px rgba(28,38,66,0.6)`;
	const knob = el(stick); place(knob, [0.5, 0.5], [0, 0], [130 * k, 130 * k], [0.5, 0.5]);
	knob.style.borderRadius = '50%'; knob.style.background = '#3a5a8a'; knob.style.boxShadow = `0 0 0 6px ${T.cyan}, 0 0 0 10px ${T.edge}`;
	const mirror = x => left ? -x : x;
	b.fire = place(touchButton(s, 'FIRE', 240 * k, o.noAmmo ? '#3a4a5a' : '#1f7f9c', 7 * k), side(), [mirror(-200 * k), 210 * k], null, [0.5, 0.5]);
	b.dash = place(touchButton(s, 'DASH', 170 * k, '#c0721c', 4 * k), side(), [mirror(-440 * k), 370 * k], null, [0.5, 0.5]);
	b.power = place(touchButton(s, o.item ? '' : 'POWER', 170 * k, '#6a44b8', 4 * k, o.item), side(), [mirror(-460 * k), 145 * k], null, [0.5, 0.5]);
	// Ammo pips around FIRE: five, empty ones dark.
	for (let i = 0; i < 5; i++) {
		const ang = Math.PI * (0.15 + 0.7 * i / 4), r = 150 * k;
		const d = el(s); d.style.borderRadius = '50%'; d.style.background = i < (o.ammo ?? 5) ? T.yellow : '#2a3048';
		d.style.boxShadow = `0 0 0 3px ${T.edge}`;
		place(d, side(), [mirror(-200 * k) - Math.cos(ang) * r, 210 * k + Math.sin(ang) * r], [24 * k, 24 * k], [0.5, 0.5]);
	}
	if (o.countdown) place(pixelText(s, o.countdown, o.countdown === 'FIGHT!' ? 16 : 22,
		o.countdown === 'FIGHT!' ? T.yellow : T.text, o.countdown === 'FIGHT!' ? T.orange : T.cyan), [0.5, 0.5], [0, 120], null, [0.5, 0.5]);
	if (o.toast) place(label(s, o.toast, 40, T.yellow), [0.5, 1], [0, -150], [900, 70]);
	return b;
}

// Result window (MatchHud.BuildUi). o: {title, colors, subtitle, scores:[[rank,name,score,you,leader]], unit, statsTitle,
// reason, line, buttons:[[label,color]], waiting, winner, sync}
function resultWindow(s, o) {
	fill(s, 'rgba(0,0,0,0.55)');
	const w = windowBox(s, 'RESULTS', 1000, 950, T.yellow);
	const b = {};
	place(pixelText(w, o.title, 11, o.colors[0], o.colors[1]), [0.5, 1], [0, -130]);
	if (o.winner !== undefined) {
		place(ship(w, o.winner, 140, -20), [0.5, 1], [-400, -115], [140, 140]);
		place(ship(w, o.winner, 140, 20), [0.5, 1], [400, -115], [140, 140]);
	}
	place(label(w, o.subtitle, 30, T.muted), [0.5, 1], [0, -255], [900, 44]);
	const board = place(frame(w, T.edge, T.border), [0.5, 1], [0, -310], [760, 260]);
	const list = el(board); offsets(list, [0, 0], [1, 1], [70, 20], [-50, -20]);
	list.style.display = 'flex'; list.style.flexDirection = 'column'; list.style.justifyContent = 'center';
	o.scores.forEach(([rank, name, score, you, leader]) => {
		const color = you ? T.cyan : leader ? T.yellow : T.text;
		const line = document.createElement('div'); list.appendChild(line);
		Object.assign(line.style, { display: 'flex', fontFamily: 'VT323', fontSize: 38 * BODY_SCALE + 'px', color, lineHeight: '1.1' });
		line.innerHTML = `<span style="width:72%">${rank}.&nbsp;&nbsp;${name}${you ? ' (you)' : ''}</span><span>${score} ${o.unit}</span>`;
	});
	const stats = place(frame(w, T.surfaceRaised, T.border), [0.5, 1], [0, -585], [900, 150]);
	place(pixelText(stats, o.statsTitle, 5, T.yellow, T.orange), [0, 1], [30, -22]);
	place(label(stats, o.reason, 26, T.muted, 'right'), [1, 1], [-30, -26], [480, 40]);
	place(label(stats, o.line, 30, T.text, 'left'), [0, 0], [30, 22], [840, 44]);
	if (o.waiting) place(label(w, o.waiting[0], 32, o.waiting[1]), [0.5, 0], [0, 150], [700, 44]);
	if (o.sync) place(label(board, o.sync, 24, T.muted), [0.5, 0], [0, 8], [700, 32]);
	const width = 290, gap = 20, n = o.buttons.length;
	let x = -(n * width + (n - 1) * gap) / 2 + width / 2;
	o.buttons.forEach(([t, c, state]) => { b[t] = place(button(w, t, width, 96, c, 4, state), [0.5, 0], [x, 40]); x += width + gap; });
	return b;
}

// SettingsPanel: two columns, rows at y 250, 140, 30, -80, -190.
function settingsWindow(s, o = {}) {
	dim(s);
	const COL = 800, LABEL = 270, GAP = 10, Y = [250, 140, 30, -80, -190];
	const w = windowBox(s, 'SETTINGS', 2 * COL + 80, 900, T.cyan);
	const b = {};
	const L = -COL / 2 - 20, R = COL / 2 + 20;
	const lab = (cx, y, t) => place(pixelText(w, t, 4, T.text), [0.5, 0.5], [cx - COL / 2 + 20, y], null, [0, 0.5]);
	const choice = (cx, y, i, n, t, sel, color = T.blue) => {
		const areaLeft = cx - COL / 2 + LABEL, areaW = COL - LABEL - 20, cw = (areaW - GAP * (n - 1)) / n;
		return place(button(w, t, cw, 80, sel ? color : T.surfaceRaised), [0.5, 0.5], [areaLeft + i * (cw + GAP) + cw / 2, y], [cw, 80], [0.5, 0.5]);
	};
	const sliderRow = (cx, y, t, v, text) => {
		lab(cx, y, t);
		const areaLeft = cx - COL / 2 + LABEL, sw = COL - LABEL - 20 - 120 - 16;
		place(slider(w, v), [0.5, 0.5], [areaLeft + sw / 2, y], [sw, 60], [0.5, 0.5]);
		place(pixelText(w, text, 4, T.yellow), [0.5, 0.5], [cx + COL / 2 - 20, y], null, [1, 0.5]);
	};
	sliderRow(L, Y[0], 'MASTER', 0.8, '80%');
	sliderRow(L, Y[1], 'MUSIC', 0.6, '60%');
	sliderRow(L, Y[2], 'SOUND FX', 1, '100%');
	lab(L, Y[3], 'FPS'); [30, 60, 120].forEach((f, i) => choice(L, Y[3], i, 3, String(f), f === 60));
	lab(L, Y[4], 'VIBRATE'); choice(L, Y[4], 0, 2, 'ON', true); choice(L, Y[4], 1, 2, 'OFF', false);
	lab(R, Y[0], 'LANGUAGE'); choice(R, Y[0], 0, 2, 'ENGLISH', true); choice(R, Y[0], 1, 2, 'TIẾNG VIỆT', false);
	sliderRow(R, Y[1], 'BUTTONS', 0.4, '100%');
	lab(R, Y[2], 'HAND'); choice(R, Y[2], 0, 2, 'RIGHT', true); b.left = choice(R, Y[2], 1, 2, 'LEFT', false);
	lab(R, Y[3], 'AIM HELP'); choice(R, Y[3], 0, 2, 'ON', true); choice(R, Y[3], 1, 2, 'OFF', false);
	lab(R, Y[4], 'GUIDE'); b.hints = choice(R, Y[4], 0, 1, 'SHOW CONTROL HINTS', true, T.purple);
	if (o.note) place(label(w, o.note[0], 26, o.note[1] ?? T.yellow), [0.5, 0], [0, 150], [1400, 40]);
	// Planned (FR-33): DELETE ONLINE DATA bottom-left, away from CLOSE; only outside a match.
	if (!o.inMatch) b.delete = place(button(w, 'DELETE ONLINE DATA', 440, 90, T.red, 4, o.deleteDisabled ? 'disabled' : 'default'), [0, 0], [40, 40]);
	if (o.deleteDisabled && !o.inMatch) place(label(w, 'Nothing is stored online yet.', 24, T.muted, 'left'), [0, 0], [44, 136], [600, 36]);
	b.close = place(button(w, 'CLOSE', 300, 90, T.blue, 5), [0.5, 0], [0, 40]);
	return { b, w };
}

// The delete confirmation (wireframe A of Figure 6.7) over the settings window.
function deleteConfirm(s, o = {}) {
	dim(s, 0.6);
	const w = windowBox(s, 'DELETE ONLINE DATA?', 1100, 680, T.red);
	place(pixelText(w, 'DELETED', 4, T.red), [0, 1], [70, -140]);
	place(label(w, 'Online account\nProfile on the server\nUploaded match results\nMatch history on this phone', 30, T.text, 'left', 'top'), [0, 1], [70, -190], [460, 200]);
	place(pixelText(w, 'KEPT', 4, T.green), [0.5, 1], [40, -140], null, [0, 1]);
	place(label(w, 'Settings\nPilot name\nShip', 30, T.text, 'left', 'top'), [0.5, 1], [40, -190], [420, 200], [0, 1]);
	if (o.message) place(label(w, o.message[0], 28, o.message[1]), [0.5, 0], [0, 150], [980, 80]);
	else place(label(w, 'This cannot be undone.', 28, T.muted), [0.5, 0], [0, 150], [980, 44]);
	const state = o.busy ? 'disabled' : 'default';
	const b = {};
	b.cancel = place(button(w, 'CANCEL', 300, 96, T.surfaceRaised, 5, state), [0.5, 0], [-200, 36]);
	b.delete = place(button(w, o.busy ? 'DELETING...' : 'DELETE', 300, 96, T.red, 5, state), [0.5, 0], [200, 36]);
	return b;
}

// TutorialPanel. page: {title, body, ship, icons, n}
function tutorialWindow(s, page) {
	dim(s);
	const w = windowBox(s, 'HOW TO PLAY', 1240, 800, T.green);
	place(pixelText(w, page.title, 7, T.yellow, T.orange), [0.5, 1], [0, -130]);
	if (page.ship) place(ship(w, 5, 140), [0.5, 1], [0, -230], [140, 140]);
	if (page.icons) {
		const r = place(el(w), [0.5, 1], [0, -240], [1000, 110]);
		page.icons.forEach((ic, i) => place(itemIcon(r, ic, 96), [0.5, 0.5], [(i - (page.icons.length - 1) / 2) * 130, 0], null, [0.5, 0.5]));
	}
	place(label(w, page.body, 34, T.text, 'center', 'top'), [0.5, 1], [0, -390], [1080, 260]);
	const b = {};
	b.back = place(button(w, 'BACK', 260, 90, T.surfaceRaised, 5, page.n === 1 ? 'disabled' : 'default'), [0, 0], [40, 36]);
	b.next = place(button(w, page.n === 5 ? 'DONE' : 'NEXT', 260, 90, T.green, 5), [1, 0], [-40, 36]);
	place(pixelText(w, `${page.n}/5`, 5, T.muted), [0.5, 0], [0, 56]);
	return b;
}

const TUTORIAL = [
	{ n: 1, title: 'FLY WITH RECOIL', ship: true, body: 'Your ship has no engine. Every shot pushes it the opposite way.\n\nShoot <color=#ffd166>behind</color> you to fly forward, and shoot at a wall to brake before you hit it.' },
	{ n: 2, title: 'CONTROLS', body: 'The <color=#4fc3e6>left joystick</color> aims. <color=#4fc3e6>FIRE</color> shoots; DASH and POWER sit next to it on the right.\n\nYou carry <color=#ffd166>5 bullets</color>; one comes back every 0.8 seconds. MENU > CONTROLS LAYOUT lets you move the buttons.' },
	{ n: 3, title: 'DASH', body: '<color=#ffd166>Hold and drag</color> DASH: an arrow shows where you will go. Let go to shoot straight there. A <color=#ffd166>tap</color> dashes the way you face.\n\nDashing into an enemy hurts them. Walls stop the dash. Each dash uses a third of the bar under your health.' },
	{ n: 4, title: 'ITEMS', icons: ['Missile', 'Laser', 'SpreadShot', 'BlackHole', 'Shockwave', 'Shield', 'Repair'], body: 'Fly over an item to pick it up. You hold one at a time, and the POWER button shows which.\n\nPress POWER to use it. Open POWER-UPS in the lobby to see what each one does.' },
	{ n: 5, title: 'GAME MODES', body: '<color=#4fc3e6>QUICK MATCH</color>: 30 to 120 seconds, 3 health, respawn after 3 seconds. Most kills wins.\n\n<color=#ff9a2e>CLASSIC</color>: 1 hull. A destroyed ship ejects its pilot, who rebuilds the ship after 4 seconds. Only pilot kills score. Last pilot standing wins the round; first to 5 points wins the match.' },
];

// PowerUpGuideMenu: two columns of cards.
function powerUpGuide(s) {
	dim(s);
	const entries = [
		['Missile', 'Homing Missile', 'Turns slowly toward an enemy ahead. 1 damage.'],
		['Laser', 'Laser', 'Instant beam across the map; walls stop it. 1 damage.'],
		['Shockwave', 'Shockwave', 'Knocks nearby enemies away and wipes out their shots. 1 damage.'],
		['SpreadShot', 'Spread Shot', '5 bullets in a fan and a huge kick back. No ammo used.'],
		['BlackHole', 'Black Hole', 'Pulls enemies in for 3 s; the core deals 1 damage.'],
		['Shield', 'Shield', 'Blocks the next hit of any kind, then breaks.'],
		['Repair', 'Repair Kit', 'Restores 1 health. Not found in Classic.'],
	];
	const CW = 720, CH = 150, GAP = 16, TOP = -128, rowsN = 4;
	const width = 2 * CW + GAP + 80, height = -TOP + rowsN * (CH + GAP) + 190;
	const w = windowBox(s, 'POWER-UPS', width, height, T.purple);
	entries.forEach(([icon, name, text], i) => {
		const c = place(frame(w, T.surfaceRaised, T.border), [0.5, 1], [((i % 2) - 0.5) * (CW + GAP), TOP - Math.floor(i / 2) * (CH + GAP)], [CW, CH]);
		const pad = place(frame(c, T.edge, T.border), [0, 0.5], [18, 0], [112, 112], [0, 0.5]);
		stretch(itemIcon(pad, icon, 84), 14);
		placeByLetters(pixelText(c, name, 4.5, T.yellow, T.orange, { maxWidth: CW - 170 }), 150, 40);
		place(label(c, text, 26, T.text, 'left', 'top'), [0, 1], [150, -80], [CW - 170, CH - 88]);
	});
	place(label(w, 'Fly over an item to take it. Tap POWER to use it; drag POWER to aim.', 28, T.yellow), [0.5, 0], [0, 132], [width - 80, 44]);
	return { done: place(button(w, 'DONE', 300, 90, T.blue, 5), [0.5, 0], [0, 30]) };
}

// LanRoom. o: {host, players:[name,...], bots, how, address, waiting, connecting, launching, startDisabled}
function lanRoom(s, o) {
	dim(s, 0.85);
	const w = windowBox(s, 'LAN ROOM', 1100, 900, T.cyan);
	if (o.launching) {
		w._title.remove();
		place(pixelText(w._titleBar, 'LAUNCHING...', 6, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	}
	const b = {};
	place(label(w, o.host ? 'Others on this Wi-Fi open LAN PLAY and tap JOIN next to this room.' : 'You are in the room. The host starts the match.', 30, T.yellow), [0.5, 1], [0, -112], [1000, 44]);
	if (o.host) place(label(w, o.address ?? 'Not showing up? Address 192.168.1.14 (tap to copy)', 22, o.copied ? T.yellow : T.muted), [0.5, 1], [0, -152], [1000, 32]);
	place(pixelText(w, 'MATCH', 4, T.text), [0, 1], [60, -215]);
	place(label(w, o.summary ?? 'Quick Match 90s  -  1 normal bot', 28, T.cyan, 'left'), [0, 1], [220, -205], [560, 44]);
	if (o.host) b.change = place(button(w, 'CHANGE', 220, 76, T.purple), [1, 1], [-60, -192]);
	place(pixelText(w, 'PLAYERS', 4, T.text), [0, 1], [60, -300]);
	const board = place(frame(w, T.edge, T.border), [0.5, 1], [0, -345], [980, 330]);
	const lines = (o.players || []).map((p, i) => `<color=${i === 0 ? '#ffd166' : '#e8ecff'}>${i + 1}.  ${p}${i === 0 ? '  (host)' : ''}</color>`);
	if (o.bots) lines.push(`<color=#8a96b0>+ ${o.bots} bot${o.bots > 1 ? 's' : ''}</color>`);
	if (o.connecting) lines.push('Connecting...');
	stretch(label(board, lines.join('\n'), 32, T.text, 'left', 'top'), 24);
	place(label(w, o.waiting, 28, T.muted), [0.5, 0], [0, 150], [1000, 44]);
	b.leave = place(button(w, 'LEAVE', 300, 96, T.red, 5), [0.5, 0], [o.host ? -180 : 0, 36]);
	if (o.host) b.start = place(button(w, 'START', 300, 96, T.green, 6, o.startDisabled || o.launching ? 'disabled' : 'default'), [0.5, 0], [180, 36]);
	return b;
}

// Planned SCR-17 (wireframe A of Figure 6.7): totals cards above the list, full-width rows.
function historyWindow(s, o = {}) {
	titleScreen(s, { historyRow: true });
	dim(s);
	const w = windowBox(s, 'HISTORY', 1600, 920, T.cyan);
	const b = {};
	if (o.updating) place(label(w, 'Updating...', 26, T.muted, 'right'), [1, 1], [-40, -112], [300, 36]);
	if (o.banner) {
		const ban = place(frame(w, lerp(T.surface, T.yellow, 0.18), T.yellow), [0.5, 1], [0, -112], [1520, 70]);
		place(label(ban, 'Showing matches saved on this phone', 30, T.yellow, 'left'), [0, 0.5], [24, 0], [900, 50]);
		b.retry = place(button(ban, 'RETRY', 200, 54, T.blue), [1, 0.5], [-12, 0]);
	}
	const top = o.banner ? -196 : -150;
	if (o.empty) {
		place(label(w, 'No matches yet. Play one!', 40, T.text), [0.5, 0.5], [0, 60], [1200, 60]);
		b.practice = place(button(w, 'PRACTICE', 360, 96, T.orange, 5), [0.5, 0.5], [0, -60], null, [0.5, 0.5]);
	} else {
		const card = (x, title, accent, line) => {
			const c = place(frame(w, T.surfaceRaised, T.border), [0.5, 1], [x, top], [750, 130]);
			place(pixelText(c, title, 5, accent, lerp(accent, '#ffffff', 0.4)), [0, 1], [28, -24]);
			place(label(c, line, 32, T.text, 'left'), [0, 0], [28, 16], [700, 44]);
		};
		card(-385, 'QUICK MATCH', T.cyan, '12 matches  ·  5 wins  ·  31 kills');
		card(385, 'CLASSIC', T.orange, '4 matches  ·  1 win  ·  9 kills');
		const headY = top - 160;
		const cols = [['DATE', 40], ['MODE', 230], ['MAP', 560], ['RESULT', 860], ['KILLS', 1080], ['DEATHS', 1230]];
		cols.forEach(([t, x]) => place(pixelText(w, t, 3, T.muted), [0, 1], [x + 40, headY]));
		const list = offsets(el(w), [0, 0], [1, 1], [40, 140], [-40, headY - 40]);
		const data = [
			['07/11', 'Quick Match', 'Open Arena', 'WIN', 4, 1], ['07/11', 'Classic', 'Astro Station', 'LOSS', 1, 5],
			['06/11', 'Quick Match', 'Open Arena', 'WIN', 3, 2, true], ['06/11', 'Quick Match', 'Astro Station', 'DRAW', 2, 2],
		];
		rows(list, 72, data.map(d => r => {
			const cell = (text, x, color, wdt = 300) => place(label(r, text, 32, color, 'left'), [0, 0.5], [x, 0], [wdt, 50]);
			cell(d[0], cols[0][1] - 40 + 40, T.text); cell(d[1], cols[1][1], d[1] === 'Classic' ? T.orange : T.cyan);
			cell(d[2], cols[2][1], T.text); cell(d[3], cols[3][1], d[3] === 'WIN' ? T.green : d[3] === 'LOSS' ? '#FF8080' : T.muted);
			cell(String(d[4]), cols[4][1], T.text, 120); cell(String(d[5]), cols[5][1], T.text, 120);
			if (d[6] && o.notSynced) place(label(r, 'Not synced', 26, T.yellow, 'right'), [1, 0.5], [-20, 0], [220, 40]);
		}), 8);
	}
	b.close = place(button(w, 'CLOSE', 300, 90, T.blue, 5), [0.5, 0], [0, 30]);
	return b;
}

// Planned SCR-18 (wireframe A): mode tabs, table, own row highlighted or pinned under the list.
function leaderboardWindow(s, o = {}) {
	titleScreen(s, { historyRow: true });
	dim(s);
	const w = windowBox(s, 'LEADERBOARD', 1500, 920, T.yellow);
	const b = {};
	b.quick = place(button(w, 'QUICK MATCH', 320, 72, T.blue), [0, 1], [40, -120]);
	b.classic = place(button(w, 'CLASSIC', 240, 72, T.surfaceRaised), [0, 1], [376, -120]);
	const cols = [['RANK', 40], ['SHIP', 150], ['PILOT', 300], ['WINS', 900], ['KILLS', 1120]];
	cols.forEach(([t, x]) => place(pixelText(w, t, 3, T.muted), [0, 1], [x, -222]));
	const list = offsets(el(w), [0, 0], [1, 1], [30, o.pinned ? 250 : 150], [-30, -260]);
	if (o.loading) {
		rows(list, 72, [0, 1, 2, 3, 4].map(() => r => { const bar = el(r); place(bar, [0, 0.5], [30, 0], [700, 20], [0, 0.5]); bar.style.background = '#2c3858'; }), 10);
	} else if (o.empty || o.offline) {
		place(label(list, o.offline ? 'Leaderboard needs an Internet connection.' : 'No scores yet for this mode.', 38, T.text), [0.5, 0.5], [0, 40], [1200, 60]);
		if (o.offline) b.retry = place(button(list, 'RETRY', 260, 84, T.blue, 5), [0.5, 0.5], [0, -50], null, [0.5, 0.5]);
	} else {
		const data = [[1, 0, 'Linh', 41, 210], [2, 2, 'Minh', 38, 175], [3, 4, 'An', 30, 160], [4, 3, 'Huy', 27, 140], [5, 5, o.pinned ? 'Lan' : 'khoi', 25, 131, !o.pinned]];
		rows(list, 72, data.map(d => Object.assign(r => {
			const cell = (t, x, c, wdt = 200) => place(label(r, t, 32, c, 'left'), [0, 0.5], [x - 30, 0], [wdt, 50]);
			cell(String(d[0]), cols[0][1], d[0] === 1 ? T.yellow : T.text);
			place(ship(r, d[1], 56), [0, 0.5], [cols[1][1] - 30, 0]);
			cell(d[2] + (d[5] ? '  (you)' : ''), cols[2][1], d[5] ? T.cyan : T.text, 500);
			cell(String(d[3]), cols[3][1], T.text); cell(String(d[4]), cols[4][1], T.text);
		}, { fill: d[5] ? lerp(T.surfaceRaised, T.cyan, 0.12) : T.surfaceRaised })), 8);
		if (o.pinned) {
			const r = offsets(frame(w, lerp(T.surfaceRaised, T.cyan, 0.12), T.cyan), [0, 0], [1, 0], [30, 140], [-30, 212]);
			const cell = (t, x, c, wdt = 200) => place(label(r, t, 32, c, 'left'), [0, 0.5], [x - 30, 0], [wdt, 50]);
			cell('87', cols[0][1], T.cyan); place(ship(r, 5, 56), [0, 0.5], [cols[1][1] - 30, 0]);
			cell('khoi  (you)', cols[2][1], T.cyan, 500); cell('5', cols[3][1], T.text); cell('31', cols[4][1], T.text);
		}
	}
	b.close = place(button(w, 'CLOSE', 300, 90, T.blue, 5), [0.5, 0], [0, 30]);
	return b;
}

// The control-hint overlay (ControlHintOverlay): numbered boxes on the real controls and a legend window.
function controlHints(s) {
	const m = matchBase(s, { timer: '1:57' });
	dim(s, 0.45);
	const mark = (target, n, pad = 16) => {
		const r = target.getBoundingClientRect ? null : null;
		const box = el(s); box.style.position = 'absolute';
		const l = parseFloat(target.style.left) - pad, t = parseFloat(target.style.top) - pad;
		Object.assign(box.style, { left: l + 'px', top: t + 'px', width: target._w + 2 * pad + 'px', height: target._h + 2 * pad + 'px', outline: `4px solid ${T.yellow}` });
		const tag = frame(s, T.edge, T.yellow); tag._w = 64; tag._h = 64;
		Object.assign(tag.style, { position: 'absolute', left: l + target._w + 2 * pad - 40 + 'px', top: t - 40 + 'px', width: '64px', height: '64px' });
		place(pixelText(tag, String(n), 7, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
	};
	const stick = [...s.children].find(e => e.style.borderRadius === '50%' && e._w === 320);
	if (stick) mark(stick, 1);
	mark(m.fire, 2); mark(m.dash, 3); mark(m.power, 4);
	const w = windowBox(s, 'CONTROLS', 900, 620, T.yellow, [0, 80]);
	const rowsData = [['1', 'AIM', 'Drag to turn your ship.'], ['2', 'FIRE', 'Shoot. The recoil pushes your ship back!'],
		['3', 'DASH', 'Drag to aim the arrow, let go to dash. Tap to dash straight ahead.'],
		['4', 'POWER', 'Use the item you picked up. Laser and missile: drag to aim, let go to fire.']];
	rowsData.forEach(([n, name, text], i) => {
		const y = -130 - i * 104;
		const box = place(frame(w, T.edge, T.yellow), [0, 1], [40, y], [72, 72]);
		place(pixelText(box, n, 7, T.yellow, T.orange), [0.5, 0.5], [0, 0], null, [0.5, 0.5]);
		place(pixelText(w, name, 5, T.yellow, T.orange), [0, 1], [140, y - 14]);
		place(label(w, text, 28, T.text, 'left'), [0, 1], [330, y], [530, 76]);
	});
	place(pixelText(w, 'TAP ANYWHERE TO PLAY', 4, T.muted), [0.5, 0], [0, 30]);
}

// ---- The screens and their states (Table 6.29) --------------------------------------------------------------------

const SCREENS = [
	{ id: '01', figure: 'fig-6-9-mockup-scr-01-title', title: 'SCR-01 Title screen', frames: [
		{ name: 'SCR-01 / Default', build: s => titleScreen(s) },
		{ name: 'SCR-01 / First launch (welcome)', build: s => {
			titleScreen(s, { name: 'Player4821' });
			dim(s);
			const w = windowBox(s, 'WELCOME, PILOT!', 1060, 640, T.yellow);
			place(label(w, 'What should we call you?', 34, T.text), [0.5, 1], [0, -130], [960, 50]);
			place(field(w, 'Player4821'), [0.5, 1], [0, -200], [620, 90]);
			place(label(w, 'New here? A practice match against 3 bots is the best way to learn.', 28, T.muted), [0.5, 1], [0, -330], [960, 80]);
			return { practiceFirst: place(button(w, 'PRACTICE FIRST', 500, 100, T.orange, 5), [0.5, 0], [-230, 40]),
				later: place(button(w, 'LATER', 320, 100, T.surfaceRaised, 5), [0.5, 0], [290, 40]) };
		} },
		{ name: 'SCR-01 / With HISTORY and LEADERBOARD (Planned)', build: s => titleScreen(s, { historyRow: true }) },
	] },
	{ id: '02', figure: 'fig-6-10-mockup-scr-02-lobby', title: 'SCR-02 Lobby: room list', frames: [
		{ name: 'SCR-02 / Connecting', build: s => browseView(lobbyBase(s), { disabled: true, empty: 'Connecting to online services...' }) },
		{ name: 'SCR-02 / List', build: s => browseView(lobbyBase(s), { lobbies: LOBBIES }) },
		{ name: 'SCR-02 / Empty', build: s => browseView(lobbyBase(s), { empty: 'No open lobbies yet. Create one!' }) },
		{ name: 'SCR-02 / Filter empty', build: s => browseView(lobbyBase(s), { filter: 2, empty: 'No lobbies with this mode. Try ALL, or create one!' }) },
		{ name: 'SCR-02 / Offline', build: s => browseView(lobbyBase(s), { disabled: true, offline: true, empty: 'Online play is not available right now. LAN PLAY and PRACTICE still work.' }) },
		{ name: 'SCR-02 / Error status', build: s => browseView(lobbyBase(s, { status: 'Could not join with that code.' }), { lobbies: LOBBIES.slice(0, 2), code: 'ABC12' }) },
	] },
	{ id: '03', figure: 'fig-6-11-mockup-scr-03-create', title: 'SCR-03 Create room dialog', frames: [false, true, 'creating'].map(v => ({
		name: `SCR-03 / ${v === 'creating' ? 'Creating' : v ? 'Private' : 'Default'}`,
		build: s => {
			browseView(lobbyBase(s, { status: v === 'creating' ? 'Creating the lobby...' : null }), { lobbies: v === 'creating' ? [] : LOBBIES.slice(0, 1) });
			if (v === 'creating') return {};
			dim(s);
			const w = windowBox(s, 'CREATE LOBBY', 960, 640, T.green);
			place(pixelText(w, 'NAME', 4, T.text), [0, 1], [60, -150]);
			place(field(w, "khoi's room"), [1, 1], [-60, -130], [600, 80]);
			place(pixelText(w, 'PLAYERS', 4, T.text), [0, 1], [60, -270]);
			place(button(w, '-', 90, 80, T.surfaceRaised, 6), [1, 1], [-480, -250]);
			place(pixelText(w, '4', 6, T.yellow), [1, 1], [-330, -260]);
			place(button(w, '+', 90, 80, T.surfaceRaised, 6, 'disabled'), [1, 1], [-150, -250]);
			place(pixelText(w, 'TYPE', 4, T.text), [0, 1], [60, -390]);
			place(button(w, v ? 'PRIVATE' : 'PUBLIC', 330, 80, v ? T.purple : T.blue), [1, 1], [-150, -370]);
			return { cancel: place(button(w, 'CANCEL', 280, 90, T.surfaceRaised, 5), [0.5, 0], [-170, 40]),
				create: place(button(w, 'CREATE', 280, 90, T.green, 5), [0.5, 0], [170, 40]) };
		},
	})) },
	{ id: '04', figure: 'fig-6-12-mockup-scr-04-room', title: 'SCR-04 Room', frames: [
		{ name: 'SCR-04 / Host with players and bots', build: s => roomView(lobbyBase(s, { title: 'ROOM' }), {
			players: [{ name: 'khoi', you: true, host: true }, { name: 'Linh' }, { name: 'Bot 1', bot: true }] }) },
		{ name: 'SCR-04 / Host alone', build: s => roomView(lobbyBase(s, { title: 'ROOM' }), {
			mapLine: 'Map: Open Arena   -   1 / 4', matchLine: 'Quick Match 120s  -  no bots', players: [{ name: 'khoi', you: true, host: true }] }) },
		{ name: 'SCR-04 / Guest view', build: s => roomView(lobbyBase(s, { title: 'ROOM', name: 'Linh', guestMap: true }), {
			host: false, room: "khoi's room", players: [{ name: 'khoi', host: true }, { name: 'Linh', you: true }, { name: 'Bot 1', bot: true }] }) },
		{ name: 'SCR-04 / Error status', build: s => roomView(lobbyBase(s, { title: 'ROOM', status: 'Could not change the bots.' }), {
			players: [{ name: 'khoi', you: true, host: true }, { name: 'Linh' }] }) },
	] },
	{ id: '05', figure: 'fig-6-13-mockup-scr-05-match', title: 'SCR-05 Match settings', frames: [
		{ name: 'SCR-05 / Room (host)', build: s => { roomView(lobbyBase(s, { title: 'ROOM' }), { players: [{ name: 'khoi', you: true, host: true }] }); return matchSettings(s, { bots: 1 }); } },
		{ name: 'SCR-05 / Room (guest, read-only)', build: s => { roomView(lobbyBase(s, { title: 'ROOM' }), { host: false, players: [{ name: 'khoi', host: true }, { name: 'Linh', you: true }] }); return matchSettings(s, { bots: 1, editable: false }); } },
		{ name: 'SCR-05 / Classic', build: s => { roomView(lobbyBase(s, { title: 'ROOM' }), { players: [{ name: 'khoi', you: true, host: true }] }); return matchSettings(s, { mode: 1, bots: 2, level: 2 }); } },
		{ name: 'SCR-05 / Practice with START (Planned)', build: s => { titleScreen(s); return matchSettings(s, { practice: true, bots: 3 }); } },
	] },
	{ id: '06', figure: 'fig-6-14-mockup-scr-06-lan', title: 'SCR-06 LAN play dialog', frames: [
		{ name: 'SCR-06 / Rooms found', build: s => { browseView(lobbyBase(s), {}); return lanDialog(s, { address: '192.168.1.14',
			rooms: [{ host: 'khoi', details: '1 player   ·   Quick Match 90s  -  no bots' }, { host: 'Linh', details: '2 players + 1 bots   ·   Classic  -  1 normal bot' }] }); } },
		{ name: 'SCR-06 / Looking for rooms (address with the network part)', build: s => { browseView(lobbyBase(s), {}); return lanDialog(s, {}); } },
		{ name: 'SCR-06 / Error message', build: s => { browseView(lobbyBase(s), {}); return lanDialog(s, { address: '192.168.1.20', rooms: [{ host: 'khoi', details: '1 player   ·   Quick Match 90s  -  no bots' }],
			status: 'Could not reach the host. Check the IP and that both devices are on the same Wi-Fi.' }); } },
	] },
	{ id: '07', figure: 'fig-6-15-mockup-scr-07-ship', title: 'SCR-07 Ship skin picker', frames: [
		{ name: 'SCR-07 / Default with selection', build: s => {
			browseView(lobbyBase(s, { skin: 1 }), { lobbies: LOBBIES.slice(0, 2) });
			dim(s);
			const w = windowBox(s, 'CHOOSE YOUR SHIP', 1170, 760, T.cyan);
			const pad = place(frame(w, T.edge, T.border), [0.5, 0.5], [0, 110], [300, 300], [0.5, 0.5]);
			stretch(ship(pad, 1, 240), 30);
			for (let i = 0; i < 6; i++) {
				const sel = i === 1;
				const slot = place(frame(w, sel ? lerp(T.surfaceRaised, T.cyan, 0.3) : T.surfaceRaised, sel ? T.cyan : T.border), [0.5, 0.5], [(i - 2.5) * 175, -150], [150, 150], [0.5, 0.5]);
				stretch(ship(slot, i, 106), 22);
			}
			return { done: place(button(w, 'DONE', 300, 90, T.blue, 5), [0.5, 0], [0, 30]) };
		} },
	] },
	{ id: '08', figure: 'fig-6-16-mockup-scr-08-map', title: 'SCR-08 Map picker', frames: [
		{ name: 'SCR-08 / Host', build: s => {
			browseView(lobbyBase(s), { lobbies: LOBBIES.slice(0, 2) });
			dim(s);
			const w = windowBox(s, 'CHOOSE MAP', 1160, 760, T.orange);
			MAPS.forEach((m, i) => {
				const sel = i === 0;
				const c = place(frame(w, sel ? lerp(T.surfaceRaised, m.accent, 0.25) : T.surfaceRaised, sel ? m.accent : T.border), [0.5, 0.5], [(i - 0.5) * 560, 10], [520, 500], [0.5, 0.5]);
				const pv = mapPreview(c, m, 9); place(pv, [0.5, 1], [0, -30]);
				place(pixelText(c, m.name, 5, m.accent, lerp(m.accent, '#ffffff', 0.4)), [0.5, 1], [0, -60 - pv._h]);
				place(label(c, m.description, 25, sel ? T.text : T.muted, 'center', 'top'), [0.5, 0], [0, 26], [460, 110]);
			});
			return { done: place(button(w, 'DONE', 300, 90, T.blue, 5), [0.5, 0], [0, 30]) };
		} },
		{ name: 'SCR-08 / Guest (the host picks the map)', build: s => roomView(lobbyBase(s, { title: 'ROOM', name: 'Linh', guestMap: true }), {
			host: false, players: [{ name: 'khoi', host: true }, { name: 'Linh', you: true }] }) },
	] },
	{ id: '09', figure: 'fig-6-17-mockup-scr-09-launch', title: 'SCR-09 Launch screen', frames: [
		{ name: 'SCR-09 / LAUNCHING', build: s => { roomView(lobbyBase(s, { title: 'ROOM' }), { players: [{ name: 'khoi', you: true, host: true }, { name: 'Bot 1', bot: true }] });
			launchOverlay(s, 'LAUNCHING...', 'Red arrows at the screen edge point to the nearest enemy.'); } },
		{ name: 'SCR-09 / CONNECTING (online)', build: s => { roomView(lobbyBase(s, { title: 'ROOM', name: 'Linh' }), { host: false, players: [{ name: 'khoi', host: true }, { name: 'Linh', you: true }] });
			launchOverlay(s, 'CONNECTING...', 'Shoot at a wall just before you hit it to brake.'); } },
		{ name: 'SCR-09 / PRACTICE', build: s => { titleScreen(s); launchOverlay(s, 'PRACTICE', 'Shoot behind you to fly forward. Every shot is also your engine.'); } },
	] },
	{ id: '10', figure: 'fig-6-18-mockup-scr-10-match', title: 'SCR-10 Match HUD and touch controls', frames: [
		{ name: 'SCR-10 / Countdown', build: s => matchBase(s, { timer: '2:00', countdown: '3' }) },
		{ name: 'SCR-10 / Playing (right-handed, 100%)', build: s => matchBase(s, { feed: [['KHOI > BOT 2', T.cyan]] }) },
		{ name: 'SCR-10 / Left-handed at 130%', build: s => matchBase(s, { leftHanded: true, scale: 1.3 }) },
		{ name: 'SCR-10 / Low ammo, holding a missile', build: s => matchBase(s, { ammo: 0, noAmmo: true, item: 'Missile' }) },
		{ name: 'SCR-10 / Last life', build: s => matchBase(s, { hp: 1, lastLife: true, timer: '0:07' }) },
		{ name: 'SCR-10 / RESPAWNING', build: s => matchBase(s, { state: 'RESPAWNING', noShip: true, feed: [['BOT 1 SHOT DOWN KHOI', T.red]] }) },
		{ name: 'SCR-10 / SPECTATING (Classic)', build: s => matchBase(s, { state: 'SPECTATING', noShip: true, round: 'ROUND 2' }) },
		{ name: 'SCR-10 / Toast', build: s => matchBase(s, { toast: 'Linh left the match', ping: true }) },
		{ name: 'SCR-10 / 19.5:9 (2340 x 1080)', w: 2340, h: 1080, build: s => matchBase(s, {}) },
		{ name: 'SCR-10 / 4:3 (1920 x 1440)', w: 1920, h: 1440, build: s => matchBase(s, {}) },
	] },
	{ id: '11', figure: 'fig-6-19-mockup-scr-11-pause', title: 'SCR-11 Pause menu', frames: ['online', 'practice', 'layout'].map(v => ({
		name: `SCR-11 / ${v === 'online' ? 'Online (running)' : v === 'practice' ? 'Practice (paused)' : 'Controls layout editing'}`,
		build: s => {
			const m = matchBase(s, { ping: v === 'online' });
			if (v === 'layout') {
				[m.fire, m.dash, m.power].forEach(e => { e.style.outline = `4px dashed ${T.yellow}`; e.style.outlineOffset = '8px'; });
				place(pixelText(s, 'DRAG THE CONTROLS TO MOVE THEM', 4, T.yellow, T.orange), [0.5, 1], [0, -200]);
				return { done: place(button(s, 'DONE', 240, 72, T.blue), [0.5, 0], [-135, 24]), reset: place(button(s, 'RESET', 240, 72, T.red), [0.5, 0], [135, 24]) };
			}
			dim(s);
			const w = windowBox(s, 'MENU', 620, 840, T.yellow);
			const b = {};
			['RESUME', 'POWER-UPS', 'CONTROLS LAYOUT', 'SETTINGS', 'LEAVE'].forEach((t, i) =>
				b[t] = place(button(w, t, 460, 96, [T.green, T.purple, T.blue, T.surfaceRaised, T.red][i], 5), [0.5, 1], [0, -130 - i * 120]));
			if (v === 'practice') place(label(w, 'Game paused', 28, T.muted), [0.5, 0], [0, 36], [560, 40]);
			return b;
		},
	})) },
	{ id: '12', figure: 'fig-6-20-mockup-scr-12-result', title: 'SCR-12 Result screen', frames: [
		{ name: 'SCR-12 / Win (host), sync line', build: s => { matchBase(s, { timer: '0:00' }); return resultWindow(s, {
			title: 'YOU WIN!', colors: [T.yellow, T.green], winner: 5, subtitle: 'Quick Match  -  most kills wins',
			scores: [[1, 'khoi', 4, true], [2, 'Bot 1', 3]], unit: 'kills', statsTitle: 'HUNTER', reason: '4 or more kills',
			line: 'You:  4 kills   3 deaths   8% accuracy   Missile x5', buttons: [['PLAY AGAIN', T.green], ['LEAVE', T.red]],
			sync: 'Saved on this phone  ·  uploading...' }); } },
		{ name: 'SCR-12 / Lose (client, waiting)', build: s => { matchBase(s, { timer: '0:00', me: 'LINH' }); return resultWindow(s, {
			title: 'YOU LOSE', colors: [T.red, T.purple], winner: 5, subtitle: 'Quick Match  -  most kills wins',
			scores: [[1, 'khoi', 4, false, true], [2, 'Linh', 0, true]], unit: 'kills', statsTitle: 'ROOKIE', reason: 'keep flying, it gets easier',
			line: 'You:  0 kills   4 deaths   -  accuracy   no items', buttons: [['READY', T.green], ['LEAVE', T.red]],
			waiting: ['Waiting for host...', T.muted], sync: 'Will upload when online' }); } },
		{ name: 'SCR-12 / Draw', build: s => { matchBase(s, { timer: '0:00' }); return resultWindow(s, {
			title: 'DRAW', colors: [T.text, T.muted], subtitle: 'Quick Match  -  most kills wins',
			scores: [[1, 'khoi', 2, true], [1, 'Bot 1', 2, false, true]], unit: 'kills', statsTitle: 'ACE PILOT', reason: 'more kills than deaths',
			line: 'You:  2 kills   1 deaths   12% accuracy   Laser x1', buttons: [['PLAY AGAIN', T.green], ['LEAVE', T.red]], sync: 'Saved online' }); } },
		{ name: 'SCR-12 / Classic round', build: s => { matchBase(s, { round: 'ROUND 1', state: 'SPECTATING', noShip: true }); return resultWindow(s, {
			title: 'ROUND WON!', colors: [T.yellow, T.green], winner: 5, subtitle: 'Round 1 went to khoi  -  first to 5 points wins',
			scores: [[1, 'khoi', 1, true], [2, 'Bot 1', 0]], unit: 'pts', statsTitle: 'SURVIVOR', reason: 'nobody took you out',
			line: 'This match:  1 kills   0 deaths   0% accuracy   Shield x1',
			buttons: [['PLAY AGAIN', T.green], ['NEXT ROUND', T.orange], ['LEAVE', T.red]] }); } },
	] },
	{ id: '13', figure: 'fig-6-21-mockup-scr-13-connection', title: 'SCR-13 Connection-lost panel', frames: [
		{ name: 'SCR-13 / Default with countdown', build: s => {
			matchBase(s, { me: 'LINH' });
			dim(s, 0.85);
			const w = windowBox(s, 'HOST LEFT', 1100, 600, T.red);
			place(label(w, 'The host left the match, or the connection dropped.', 40, T.text), [0.5, 0.5], [0, 60], [980, 140]);
			place(label(w, 'Back to the lobby in 4...', 30, T.muted), [0.5, 0.5], [0, -50], [980, 44]);
			return { back: place(button(w, 'BACK TO LOBBY', 520, 100, T.blue, 5), [0.5, 0], [0, 40]) };
		} },
	] },
	{ id: '14', figure: 'fig-6-22-mockup-scr-14-settings', title: 'SCR-14 Settings', frames: [
		{ name: 'SCR-14 / Default', build: s => { titleScreen(s); return settingsWindow(s).b; } },
		{ name: 'SCR-14 / DELETE disabled (Planned)', build: s => { titleScreen(s); return settingsWindow(s, { deleteDisabled: true }).b; } },
		{ name: 'SCR-14 / Confirmation (Planned)', build: s => { titleScreen(s); settingsWindow(s); return deleteConfirm(s); } },
		{ name: 'SCR-14 / Deleting (Planned)', build: s => { titleScreen(s); settingsWindow(s); return deleteConfirm(s, { busy: true, message: ['Deleting...', T.yellow] }); } },
		{ name: 'SCR-14 / Deleted (Planned)', build: s => { titleScreen(s); return settingsWindow(s, { deleteDisabled: true, note: ['Your online data was deleted.', T.green] }).b; } },
		{ name: 'SCR-14 / Error (Planned)', build: s => { titleScreen(s); settingsWindow(s); return deleteConfirm(s, {
			message: ['Could not delete your online data. Check your connection and try again. Nothing was deleted.', T.yellow] }); } },
	] },
	{ id: '15', figure: 'fig-6-23-mockup-scr-15-tutorial', title: 'SCR-15 Tutorial and control hints', frames: [
		...TUTORIAL.map(p => ({ name: `SCR-15 / Tutorial page ${p.n}`, build: s => { titleScreen(s); return tutorialWindow(s, p); } })),
		{ name: 'SCR-15 / Control-hint overlay (first match)', build: s => controlHints(s) },
	] },
	{ id: '16', figure: 'fig-6-24-mockup-scr-16-power', title: 'SCR-16 Power-up guide', frames: [
		{ name: 'SCR-16 / Default', build: s => { browseView(lobbyBase(s), { lobbies: LOBBIES.slice(0, 2) }); return powerUpGuide(s); } },
	] },
	{ id: '17', figure: 'fig-6-25-mockup-scr-17-match', title: 'SCR-17 Match history (Planned)', frames: [
		{ name: 'SCR-17 / Loading', build: s => historyWindow(s, { updating: true }) },
		{ name: 'SCR-17 / List with totals', build: s => historyWindow(s) },
		{ name: 'SCR-17 / Empty', build: s => historyWindow(s, { empty: true }) },
		{ name: 'SCR-17 / Offline banner', build: s => historyWindow(s, { banner: true }) },
		{ name: 'SCR-17 / Not-synced row', build: s => historyWindow(s, { notSynced: true }) },
	] },
	{ id: '18', figure: 'fig-6-26-mockup-scr-18-leaderboard', title: 'SCR-18 Leaderboard (Planned)', frames: [
		{ name: 'SCR-18 / Loading', build: s => leaderboardWindow(s, { loading: true }) },
		{ name: 'SCR-18 / List with own row', build: s => leaderboardWindow(s) },
		{ name: 'SCR-18 / Own row pinned below', build: s => leaderboardWindow(s, { pinned: true }) },
		{ name: 'SCR-18 / Empty', build: s => leaderboardWindow(s, { empty: true }) },
		{ name: 'SCR-18 / Offline', build: s => leaderboardWindow(s, { offline: true }) },
	] },
	{ id: 'p', proto: true, title: 'Windows opened from other screens (prototype only)', frames: [
		{ name: 'SCR-05 / Over the LAN dialog', build: s => { browseView(lobbyBase(s), {}); lanDialog(s, {}); return matchSettings(s, {}); } },
		{ name: 'SCR-05 / Over the LAN room', build: s => { browseView(lobbyBase(s), {}); lanRoom(s, { host: true, players: ['khoi'], waiting: 'Waiting for players to join...', startDisabled: true }); return matchSettings(s, { bots: 1 }); } },
		{ name: 'SCR-14 / Over the lobby', build: s => { browseView(lobbyBase(s), { lobbies: LOBBIES }); return settingsWindow(s).b; } },
		{ name: 'SCR-14 / In a match', build: s => { matchBase(s, { ping: true }); return settingsWindow(s, { inMatch: true }).b; } },
		{ name: 'SCR-16 / Over the pause menu', build: s => { matchBase(s, { ping: true }); dim(s); return powerUpGuide(s); } },
		{ name: 'SCR-15 / Control hints from the menus', build: s => controlHints(s) },
	] },
	{ id: '19', figure: 'fig-6-27-mockup-scr-19-lan', title: 'SCR-19 LAN room', frames: [
		{ name: 'SCR-19 / Host alone (START disabled)', build: s => { browseView(lobbyBase(s), {}); return lanRoom(s, { host: true, players: ['khoi'], waiting: 'Waiting for players to join...', startDisabled: true, summary: 'Quick Match 90s  -  no bots' }); } },
		{ name: 'SCR-19 / Host with players and bots', build: s => { browseView(lobbyBase(s), {}); return lanRoom(s, { host: true, players: ['khoi', 'Linh'], bots: 1, waiting: 'Press START when everyone is in.' }); } },
		{ name: 'SCR-19 / Guest connecting', build: s => { browseView(lobbyBase(s, { name: 'Linh' }), {}); return lanRoom(s, { players: [], connecting: true, waiting: 'Connecting to the host...' }); } },
		{ name: 'SCR-19 / Guest waiting', build: s => { browseView(lobbyBase(s, { name: 'Linh' }), {}); return lanRoom(s, { players: ['khoi', 'Linh'], bots: 1, waiting: 'Waiting for the host to start...' }); } },
		{ name: 'SCR-19 / LAUNCHING', build: s => { browseView(lobbyBase(s), {}); return lanRoom(s, { host: true, launching: true, players: ['khoi', 'Linh'], bots: 1, waiting: 'Press START when everyone is in.' }); } },
		{ name: 'SCR-19 / Address copied', build: s => { browseView(lobbyBase(s), {}); return lanRoom(s, { host: true, copied: true, address: 'Copied: 192.168.1.14', players: ['khoi'], waiting: 'Waiting for players to join...', startDisabled: true }); } },
	] },
];

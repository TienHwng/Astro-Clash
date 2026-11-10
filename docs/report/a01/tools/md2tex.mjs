// Turns one A01 Markdown file into LaTeX for main.tex (HCMUT report template, article class).
// Headings: "#" -> \section (chapter or appendix), "##" -> \subsection, "###" -> \subsubsection, "####" -> \paragraph.
// It understands only the Markdown the A01 chapters use: headings, paragraphs, lists, pipe tables, code blocks,
// blockquotes, bold, italics, inline code and links. The Markdown stays the source; never edit the .tex it writes.
//
// Conventions it relies on:
// - "**Table 2.1 — Title** (optional note)" right before a table becomes that table's caption.
// - "**Figure 2.1 — Title** (note)" before a ```plantuml or ```mermaid block becomes the figure caption; a Mermaid
//   "title Figure 2.2 - Title" line works too. The figure is named fig-<chapter>-<n>-<slug>, the slug made from the
//   caption (figureName below), e.g. fig-2-1-use-case-diagram. Its source is written to figures/src/<name>.puml or
//   .mmd, and the report shows figures/<name>.png (or .pdf) once someone exports it, or a TODO box until then.
// - The same caption before an image line "![what to add](path)" makes a numbered figure for a picture with no
//   text source (a mockup, a photo). It is named from the caption the same way, the path is ignored, and the
//   TODO box shows the alt text until figures/<name>.png exists.
// - Blockquotes before the first "##" heading are authoring notes and are dropped; later ones become quotes.
// - A heading that starts with a number ("2.3 Use Case Specifications") is numbered by LaTeX; others are not.

const SYMBOLS = {
	'→': '$\\rightarrow$', '←': '$\\leftarrow$', '↔': '$\\leftrightarrow$',
	'≤': '$\\le$', '≥': '$\\ge$', '≠': '$\\neq$', '≈': '$\\approx$', '±': '$\\pm$',
	'−': '$-$', '×': '$\\times$', '‖': '$\\|$', '·': '$\\cdot$', '°': '$^\\circ$', '²': '$^2$',
	'′': "$'$", '†': '\\textsuperscript{\\dag}', '✓': '$\\checkmark$', '§': '\\S{}',
	'—': '---', '–': '--', '…': '\\ldots{}',
	'‘': '`', '’': "'", '“': '``', '”': "''",
	'<': '\\textless{}', '>': '\\textgreater{}', '|': '\\textbar{}',
};
const SPECIAL = {
	'\\': '\\textbackslash{}', '&': '\\&', '%': '\\%', '$': '\\$', '#': '\\#', '_': '\\_',
	'{': '\\{', '}': '\\}', '~': '\\textasciitilde{}', '^': '\\textasciicircum{}',
};

// Escapes plain text for LaTeX and swaps symbols the default fonts lack for math or text commands.
function escapeText(text) {
	let out = '';
	const chars = [...text];
	for (let i = 0; i < chars.length; i++) {
		const c = chars[i];
		// A letter followed by a combining circumflex (the unit vector d̂) becomes \hat{d}.
		if (chars[i + 1] === '̂' && /[A-Za-z]/.test(c)) {
			out += `$\\hat{${c}}$`;
			i++;
		} else if (SPECIAL[c]) out += SPECIAL[c];
		else if (SYMBOLS[c]) out += SYMBOLS[c];
		else out += c;
	}
	return out;
}

// Inline code: escaped like text, with break points after . / _ , - and between camelCase words,
// so long class names wrap inside narrow table cells.
function escapeCode(code) {
	let out = '';
	const chars = [...code];
	for (let i = 0; i < chars.length; i++) {
		const c = chars[i];
		const prev = chars[i - 1];
		if (prev && /[a-z]/.test(prev) && /[A-Z]/.test(c)) out += '\\allowbreak{}';
		out += escapeText(c);
		if ('./_,-'.includes(c)) out += '\\allowbreak{}';
	}
	return out;
}

export function inline(text) {
	const kept = [];
	const keep = latex => `\u0000${kept.push(latex) - 1}\u0000`;

	let s = text.replace(/`([^`]+)`/g, (_, code) => keep(`\\texttt{${escapeCode(code)}}`));
	s = s.replace(/\[([^\]]+)\]\(([^)\s]+)\)/g, (_, label, url) =>
		/^https?:/.test(url) ? keep(`\\href{${url.replace(/[%#&_]/g, m => '\\' + m)}}{${escapeText(label)}}`) : label);
	s = escapeText(s);
	// Upper-case names such as MATCH_PARTICIPANTS may wrap after an underscore in narrow table columns.
	s = s.replace(/\\_(?=\w)/g, '\\_\\allowbreak{}');
	s = s.replace(/"([^"]+)"/g, "``$1''");
	s = s.replace(/\*\*(.+?)\*\*/g, '\\textbf{$1}');
	s = s.replace(/(^|[^*\w])\*([^*\s][^*]*?)\*(?![*\w])/g, '$1\\emph{$2}');
	return s.replace(/\u0000(\d+)\u0000/g, (_, i) => kept[Number(i)]);
}

// Heading text: like inline(), but a math symbol also gets its Unicode form for the PDF bookmarks
// ("Findings → Requirements"), which cannot hold math.
function headingText(text) {
	let s = inline(text);
	for (const [symbol, tex] of Object.entries(SYMBOLS))
		if (tex.startsWith('$')) s = s.split(tex).join(`\\texorpdfstring{${tex}}{${symbol}}`);
	return s;
}

function plainLength(cell) {
	return cell.replace(/[`*]/g, '').replace(/\[([^\]]+)\]\([^)]*\)/g, '$1').length;
}

function splitRow(line) {
	const cells = [];
	let cell = '';
	let inCode = false;
	const body = line.trim().replace(/^\|/, '').replace(/\|$/, '');
	for (const c of body) {
		if (c === '`') inCode = !inCode;
		if (c === '|' && !inCode) {
			cells.push(cell.trim());
			cell = '';
		} else cell += c;
	}
	cells.push(cell.trim());
	return cells;
}

// The longest word that cannot break. A slash does not split words outside code: LaTeX does not break
// "Lobby/Relay" there. Inside code only the escapeCode break points split it ("Environment/" stays whole,
// "MatchManager" is "Match" + "Manager"); typewriter letters are about 1.1 times as wide, and the comma or
// bracket that often follows a code span cannot go to the next line, so a code piece counts one more letter.
function longestWord(cell) {
	const words = cell.replace(/`[^`]*`/g, ' ').replace(/[*]/g, '').split(/\s+/);
	const pieces = [...cell.matchAll(/`([^`]*)`/g)]
		.flatMap(m => m[1].split(/(?<=[./_,\- ])|(?<=[a-z])(?=[A-Z])/));
	return Math.max(0, ...words.map(w => w.length), ...pieces.map(p => 1.1 * (p.trim().length + 1)));
}

// Column widths follow how much text each column holds, so ID columns stay narrow and prose columns get room.
// No column is narrower than its longest word (about 0.0095 of the line per character at \footnotesize, so bold headers fit).
function columnSpec(rows) {
	const n = rows[0].length;
	const scores = [];
	const minimums = [];
	for (let col = 0; col < n; col++) {
		const lengths = rows.map(r => plainLength(r[col] || ''));
		const avg = lengths.reduce((a, b) => a + b, 0) / lengths.length;
		const max = Math.min(Math.max(...lengths), 120);
		scores.push(Math.max(4, 0.6 * avg + 0.4 * max));
		// Header words are bold capitals-heavy ("MoSCoW"), so they count as 1.3 characters each.
		const widest = Math.max(1.3 * longestWord(rows[0][col] || ''), ...rows.slice(1).map(r => longestWord(r[col] || '')));
		// 0.045 covers the two \tabcolsep paddings, so an ID such as NFR-01 never breaks at its hyphen.
		minimums.push(Math.min(0.3, 0.045 + 0.0095 * widest));
	}
	const total = scores.reduce((a, b) => a + b, 0);
	let fractions = scores.map((s, col) => Math.max(minimums[col], s / total));
	// Take the room the minimums added from the columns that are above their minimum.
	const excess = fractions.reduce((a, b) => a + b, 0) - 1;
	const flexible = fractions.map((f, col) => f - minimums[col]);
	const slack = flexible.reduce((a, b) => a + b, 0);
	if (excess > 0 && slack >= excess) fractions = fractions.map((f, col) => f - excess * flexible[col] / slack);
	// When the minimums alone pass the line width (many columns of long words), share the line in their proportion
	// instead; taking more than the slack would give a column a negative width.
	else if (excess > 0) {
		const minimumSum = minimums.reduce((a, b) => a + b, 0);
		fractions = minimums.map(m => m / minimumSum);
	}
	return '@{}' + fractions.map(f =>
		`>{\\raggedright\\arraybackslash}p{\\dimexpr ${f.toFixed(3)}\\linewidth-2\\tabcolsep\\relax}`).join('') + '@{}';
}

function table(rows, caption, label) {
	const header = rows[0];
	const body = rows.slice(2).map(r => {
		while (r.length < header.length) r.push('');
		return r.slice(0, header.length);
	});
	const n = header.length;
	const head = header.map(h => `\\textbf{${inline(h)}}`).join(' & ') + ' \\\\';
	const lines = ['\\begingroup\\footnotesize', `\\begin{longtable}{${columnSpec([header, ...body])}}`];
	if (caption) lines.push(`\\caption[${inline(caption.short)}]{${inline(caption.long)}}\\label{${label}} \\\\`);
	lines.push('\\toprule', head, '\\midrule', '\\endfirsthead');
	lines.push(`\\multicolumn{${n}}{@{}l}{\\textit{${caption ? 'Table \\thetable{} ' : ''}(continued)}} \\\\`);
	lines.push('\\toprule', head, '\\midrule', '\\endhead', '\\bottomrule', '\\endlastfoot');
	for (const r of body) lines.push(r.map(inline).join(' & ') + ' \\\\');
	lines.push('\\end{longtable}');
	// longtable steps the table counter even without a caption; undo it so the numbers match the Markdown captions.
	if (!caption) lines.push('\\addtocounter{table}{-1}');
	lines.push('\\endgroup', '');
	return lines.join('\n');
}

// Up to four words of the caption, without filler words: "Use case diagram of Astro Clash" -> "use-case-diagram".
const FILLER = new Set(['a', 'an', 'the', 'of', 'and', 'for', 'in', 'on', 'to', 'with', 'astro', 'clash']);
function figureName(chapter, number, caption) {
	const words = (caption || '').normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase()
		.split(/[^a-z0-9]+/).filter(w => w && !FILLER.has(w));
	return [`fig-${chapter}-${number}`, ...words.slice(0, 4)].join('-');
}

const CAPTION = /^\*\*(Table|Figure) (\d+\.\d+) — (.+?)\*\*\s*(.*)$/;

// md: the Markdown text. options: { chapter: '2', title, numbered: true, skip: ['Rubric Check'], source }
// Returns { tex, figures: [{ name, ext, code }] }.
export function convert(md, options) {
	const chapter = String(options.chapter);
	const numbered = options.numbered !== false;
	const skip = new Set(options.skip || []);
	const out = [];
	const figures = [];
	const lines = md.replace(/\r\n/g, '\n').split('\n');

	let paragraph = [];
	let list = null; // { kind: 'itemize' | 'enumerate', items: [] , start }
	let quote = [];
	let pendingCaption = null;
	let seenSection = false;
	let skipLevel = 0; // while > 0, drop everything until a heading of this level or higher
	let figureCount = 0;
	let tableCount = 0;

	const flushParagraph = () => {
		if (paragraph.length) out.push(inline(paragraph.join(' ')), '');
		paragraph = [];
	};
	const flushList = () => {
		if (!list) return;
		const start = list.kind === 'enumerate' && list.start !== 1 ? `[start=${list.start}]` : '';
		out.push(`\\begin{${list.kind}}${start}`, ...list.items.map(i => `  \\item ${inline(i)}`), `\\end{${list.kind}}`, '');
		list = null;
	};
	const flushQuote = () => {
		if (quote.length && seenSection) out.push('\\begin{quote}', inline(quote.join(' ')), '\\end{quote}', '');
		quote = [];
	};
	const flushAll = () => {
		flushParagraph();
		flushList();
		flushQuote();
	};

	for (let i = 0; i < lines.length; i++) {
		const line = lines[i];
		const heading = /^(#{1,4}) (.*)$/.exec(line);

		if (heading && skipLevel && heading[1].length <= skipLevel) skipLevel = 0;
		if (skipLevel) {
			if (/^```/.test(line)) while (++i < lines.length && !/^```/.test(lines[i]));
			continue;
		}

		if (/^```/.test(line)) {
			flushAll();
			const lang = line.slice(3).trim();
			const code = [];
			while (++i < lines.length && !/^```/.test(lines[i])) code.push(lines[i]);
			if (lang === 'plantuml' || lang === 'mermaid') {
				figureCount++;
				let caption = pendingCaption && pendingCaption.kind === 'Figure' ? pendingCaption.title : null;
				const titleLine = code.findIndex(l => /^\s*title\s+Figure\s/.test(l));
				if (titleLine >= 0) {
					caption = caption || code[titleLine].replace(/^\s*title\s+Figure\s+[\d.]+\s*[-—]\s*/, '');
					code.splice(titleLine, 1);
				}
				const name = figureName(chapter, figureCount, caption);
				const ext = lang === 'plantuml' ? 'puml' : 'mmd';
				figures.push({ name, ext, code: code.join('\n') + '\n' });
				out.push(`\\astrofigure${/^ERD/.test(caption || '') ? 'full' : ''}{${name}}{${inline(caption || name)}}{src/${name}.${ext}}`, '');
			} else {
				// \small fits about 95 typewriter characters on the A4 text width.
				out.push('\\begingroup\\small', '\\begin{verbatim}', ...code, '\\end{verbatim}', '\\endgroup', '');
			}
			pendingCaption = null;
			continue;
		}

		if (heading) {
			flushAll();
			pendingCaption = null;
			const level = heading[1].length;
			let text = heading[2].trim();
			if (level === 1) {
				const title = options.title || text.replace(/^Chapter \d+\s*[—-]\s*/, '');
				// The HCMUT template is an article: a chapter is a \section (chapters follow each other without a forced page break; placeins keeps figures inside theirs).
				out.push(`\\section{${headingText(title)}}\\label{ch:${chapter}}`, '');
				continue;
			}
			if (skip.has(text.replace(/^\d+(\.\d+)*\s+/, ''))) {
				skipLevel = level;
				continue;
			}
			if (level === 2) {
				seenSection = true;
				// A figure stays in its own section: it may not float past the next heading.
				out.push('\\FloatBarrier');
			}
			const number = /^\d+(\.\d+)+\s+/.exec(text);
			if (number) text = text.slice(number[0].length);
			const command = ['subsection', 'subsubsection', 'paragraph'][level - 2];
			if (numbered && number) out.push(`\\${command}{${headingText(text)}}`, '');
			else {
				out.push(`\\${command}*{${headingText(text)}}`);
				if (numbered && level <= 3) out.push(`\\addcontentsline{toc}{${command}}{${headingText(text)}}`);
				out.push('');
			}
			continue;
		}

		if (/^\|/.test(line)) {
			flushAll();
			const rows = [];
			while (i < lines.length && /^\|/.test(lines[i])) rows.push(splitRow(lines[i++]));
			i--;
			let caption = null;
			let label = '';
			if (pendingCaption && pendingCaption.kind === 'Table') {
				tableCount++;
				caption = {
					short: pendingCaption.title,
					long: pendingCaption.title + (pendingCaption.note ? ' ' + pendingCaption.note : ''),
				};
				label = `tab:${pendingCaption.number}`;
			}
			out.push(table(rows, caption, label));
			pendingCaption = null;
			continue;
		}

		const image = /^!\[([^\]]*)\]\(([^)]*)\)\s*$/.exec(line.trim());
		if (image) {
			flushAll();
			figureCount++;
			const caption = pendingCaption && pendingCaption.kind === 'Figure' ? pendingCaption.title : image[1];
			const name = figureName(chapter, figureCount, caption);
			// A board holds several phone frames; 55% of the text width keeps all 19 boards to a few pages.
			const width = /^Mockup of /.test(caption || '') ? '[0.55\\linewidth]' : '';
			out.push(`\\begin{figure}[${width ? '!htb' : 'htbp'}]`, '  \\centering', ...(width ? ['  \\renewcommand{\\astroturnratio}{100}%'] : []),
				`  \\astroimage${width}{${name}}{${inline(image[1] || 'add this image')}}`,
				`  \\caption{${inline(caption || name)}}\\label{fig:${name}}`, '\\end{figure}', '');
			pendingCaption = null;
			continue;
		}

		if (/^>/.test(line)) {
			flushParagraph();
			flushList();
			if (seenSection) quote.push(line.replace(/^>\s?/, ''));
			continue;
		}
		flushQuote();

		if (/^---+\s*$/.test(line)) {
			flushAll();
			continue;
		}

		const caption = CAPTION.exec(line.trim());
		if (caption && !paragraph.length) {
			flushAll();
			pendingCaption = { kind: caption[1], number: caption[2], title: caption[3], note: caption[4] };
			continue;
		}

		const bullet = /^\s*[-*] (.*)$/.exec(line);
		const numberedItem = /^\s*(\d+)\. (.*)$/.exec(line);
		if (bullet || numberedItem) {
			flushParagraph();
			const kind = bullet ? 'itemize' : 'enumerate';
			if (!list || list.kind !== kind) {
				flushList();
				list = { kind, items: [], start: numberedItem ? Number(numberedItem[1]) : 1 };
			}
			list.items.push(bullet ? bullet[1] : numberedItem[2]);
			continue;
		}

		if (!line.trim()) {
			flushParagraph();
			flushList();
			continue;
		}

		if (list && /^\s{2,}\S/.test(line)) {
			list.items[list.items.length - 1] += ' ' + line.trim();
			continue;
		}
		flushList();
		paragraph.push(line.trim());
	}
	flushAll();

	const header = `% Generated from ${options.source} by tools/build.mjs. Edit the Markdown, not this file.\n\n`;
	return { tex: header + out.join('\n').replace(/\n{3,}/g, '\n\n'), figures };
}

// Regenerates the LaTeX chapters and appendices from the A01 Markdown files.
// Run from anywhere: node deliverables/a01/report/tools/build.mjs
// A chapter whose Markdown does not exist yet keeps its hand-written placeholder in chapters/.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { convert } from './md2tex.mjs';

// This folder is deliverables/a01/report; the Markdown it reads lives in docs/en and docs/en/a01.
const latexDir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const enDir = path.resolve(latexDir, '..', '..', '..', 'docs', 'en');
const figuresDir = path.resolve(latexDir, '..', 'figures'); // shared with the presentation and the mockups
const a01Dir = path.join(enDir, 'a01');

// File names: chapter N is chN-<topic>.md in docs/en/a01/ and chapters/chN-<topic>.tex here; appendix X is
// appendices/app-<x>-<topic>.tex. See "Naming" in ../README.md.
const jobs = [
	'ch1-problem-analysis',
	'ch2-functional-requirements',
	'ch3-non-functional-requirements',
	'ch4-architecture',
	'ch5-data-and-api',
	'ch6-ui-ux',
	'ch7-traceability',
].map(name => ({ md: `${name}.md`, tex: `chapters/${name}.tex`, chapter: name[2] }))
	.map(job => ({ ...job, md: path.join(a01Dir, job.md), skip: ['Rubric Check'] }));

const appendices = [
	// The full row-by-row AI log stays in docs/en/ai-usage-log.md; the report prints a one-page summary of it.
	{ md: path.join(a01Dir, 'ai-usage-summary.md'), tex: 'appendices/app-a-ai-usage.tex', chapter: 'A', title: 'AI Usage Declaration' },
	// Only the decisions with an O-n ID are printed: those are the ones the chapters cite.
	{ md: path.join(enDir, 'decisions.md'), tex: 'appendices/app-b-decisions.tex', chapter: 'B', title: 'Decision and Change Log',
		keepRows: /\bO-\d+\b/, skip: ['Proposals Awaiting Confirmation'] },
	{ md: path.join(a01Dir, 'survey', 'google-form.md'), tex: 'appendices/app-c-survey-form.tex', chapter: 'C',
		title: 'Survey Form', skip: ['How to Run It', 'After Closing'] },
	{ md: path.join(a01Dir, 'survey', 'interview-script.md'), tex: 'appendices/app-d-interview-script.tex', chapter: 'D',
		title: 'Interview and Playtest Script', skip: ['Before the Session', 'Note Sheet (one per participant)', 'After All Sessions'] },
	// The evidence itself (tasks COL-02, COL-03); until the team writes these files the placeholders in appendices/ stay.
	{ md: path.join(a01Dir, 'survey', 'results.md'), tex: 'appendices/app-e-survey-results.tex', chapter: 'E', title: 'Survey Results',
		// The result tables are printed once, in section 1.5; this appendix keeps how the data was collected.
		skip: ['A. About the Respondent', 'B. Play Habits', 'C. Playing with Friends', 'D. Reaction to the Game Idea'] },
	{ md: path.join(a01Dir, 'survey', 'interview-notes.md'), tex: 'appendices/app-f-interview-notes.tex', chapter: 'F',
		title: 'Interview and Playtest Notes' },
].map(job => ({ ...job, numbered: false }));

fs.mkdirSync(path.join(figuresDir, 'src'), { recursive: true });

for (const job of [...jobs, ...appendices]) {
	if (!fs.existsSync(job.md)) {
		console.log(`skip   ${path.relative(enDir, job.md)} (not written yet)`);
		continue;
	}
	const source = path.relative(path.join(enDir, '..', '..'), job.md).replaceAll('\\', '/');
	let markdown = fs.readFileSync(job.md, 'utf8');
	if (job.keepRows) {
		markdown = markdown.split(/\r?\n/).filter(line => !/^\| \d{4}-/.test(line) || job.keepRows.test(line)).join('\n');
	}
	const { tex, figures } = convert(markdown, { ...job, source });
	fs.mkdirSync(path.dirname(path.join(latexDir, job.tex)), { recursive: true });
	fs.writeFileSync(path.join(latexDir, job.tex), tex);
	// Drop this chapter's old diagram sources first, so a renamed caption leaves no stale file behind.
	const srcDir = path.join(figuresDir, 'src');
	for (const old of fs.readdirSync(srcDir)) if (old.startsWith(`fig-${job.chapter}-`)) fs.rmSync(path.join(srcDir, old));
	for (const figure of figures) {
		fs.writeFileSync(path.join(figuresDir, 'src', `${figure.name}.${figure.ext}`), figure.code);
	}
	console.log(`wrote  ${job.tex}` + (figures.length ? `  (+${figures.length} diagram sources)` : ''));
}

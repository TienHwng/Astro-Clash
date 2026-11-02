# A01 task split, LaTeX report and slides

- **Date:** 2026-11-02
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (compile check pending: TeX Live was still installing)

## What Changed
- `docs/en/a01/task-split.md` (+ `docs/vi/a01/task-split.md`): every A01 task to collect, draw, write and submit, with role, file name and date (deadline assumed 2026-11-10).
- `docs/en/a01/latex/`: `report.tex` (HCMUT cover, team, revision history, summary, chapters 1–7, appendices A–D, references) and `slides.tex` (Beamer, game palette, one section per criterion).
- `latex/tools/build.mjs` converts the chapter Markdown into `chapters/*.tex`, the AI log, decision log, survey form and interview script into appendices, and writes diagram sources to `figures/src/`.

## Decisions
- The documents folder is now `docs/` (lower case). After merging `dev`, move any file your branch added under `Docs/` into `docs/` (`git mv Docs/<path> docs/<path>`), or Git keeps two folders that Windows shows as one.
- New naming rules (table "Naming" in `docs/en/a01/latex/README.md`): `00-outline.md` is now `outline.md`, chapters are `chN-<topic>.md` (e.g. `ch2-functional-requirements.md`), appendices `app-<letter>-<topic>.tex`, figures `fig-<N>-<n>-<slug>` (e.g. `fig-2-1-use-case-diagram.png`), team tasks `COL-/DRW-/WRT-/REP-nn`. Update any path you type by hand.
- The chapter Markdown stays the source; never edit generated `.tex`. Chapters refer to appendices/sections, not repo files (rule added to `/a01-chapter`).
- Chapter 7 gains section 7.4 "Work committed before A02".

## Next
- The team has 3 members; the shared work is split among them (TV1 lecturer contact and chapter 7, TV2 report, slides and submission, TV3 screenshots). Put names in Table 1 of `task-split.md` and send it to the team.
- TV2: compile `report.tex` and `slides.tex` with TeX Live after each `build.mjs` run.
- Every member: export your figures to `latex/figures/fig-<chapter>-<n>-<slug>.png` as named in the task split.
- After each new chapter: `node docs/en/a01/latex/tools/build.mjs`.

## AI Use
- Claude Code wrote the task split, LaTeX files and converter. Checked by: pending.

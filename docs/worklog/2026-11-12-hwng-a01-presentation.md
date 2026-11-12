# A01 presentation online; submitted work moved to deliverables/

- **Date:** 2026-11-12
- **Member:** Hwng
- **Branch:** feat/a01-team-data
- **Status:** done (not committed yet)

## What Changed
- `docs/report/` is gone. What is submitted now lives in `deliverables/` at the root (layout in `deliverables/README.md`):
  - `deliverables/a01/report/`: LaTeX report and `slides.tex`; build with `node deliverables/a01/report/tools/build.mjs`, then `latexmk` in that folder.
  - `deliverables/a01/figures/`: images shared by the report (`../figures/`), the deck and the mockups.
  - `deliverables/a01/mockups/`: Khôi's UI kit and prototype; `export.mjs` uses `../report/tools/diagrams/` for puppeteer.
  - `deliverables/a01/presentation/` and `deliverables/site/`: the HTML deck and the Pages root.
  - CI, `.gitattributes`, `.editorconfig`, the a01-chapter skill and the chapter links were updated.
- `deliverables/a01/presentation/` is the A01 deck: 19 slides, about 13:05. It is split into `index.html`, `css/` and `js/`, works offline and in Live Server, and uses images from `../figures/`. It has count-up numbers (`data-value`), growing charts, C4 layers, and a presenter view (S) with EN/VI notes and a timer. `?print` gives the PDF. `.github/workflows/presentation-pages.yml` publishes it to GitHub Pages from `dev` and `main`.
- Speakers: Hưng (intro, 1.2, 1.5, 1.7, end, 4:50), Huy (1.1, 1.3, 4:15), Khôi (1.4, 1.6, 4:00). Notes hold the handover lines.
- `slides.tex` was rewritten to the same 19 slides as a Beamer backup.

## Decisions
- Old `slides.tex` numbers were wrong. The deck uses the chapter values: 33 FRs (not 32), 132 acceptance criteria (not 119), 29 Musts (not 28).
- Accessibility figures not in chapter 6 (4.6–16.1:1, 57–107 dp) were dropped.
- NFR tiles show targets only; COL-09 baselines are still TODO.
- One folder per assignment under `deliverables/`, with `figures/` shared at the assignment level (decision log, 2026-11-12).

## Next
- Huy: once COL-09 has measurements, add them to slide 8 (HTML and `slides.tex`).
- All: rehearse with the presenter view and check the 10–15 minute limit.
- Owner: set Settings > Pages > Source to GitHub Actions once, and allow `dev` in Settings > Environments > github-pages.
- Anyone with an open branch that touches `docs/report/` must move those changes to `deliverables/a01/report/`, or to `deliverables/a01/figures/` for images.
- Khôi: run `npm install` again in `deliverables/a01/report/tools/diagrams/` before `export.mjs` or `render.sh`, because `node_modules` was not moved.

## AI Use
- Claude Code built the deck and notes, rewrote `slides.tex` and moved the folders. Logged in `ai-usage-log.md`; checked by: pending.

# A01 Report and Slides (LaTeX)

The report (`report.tex`) and the presentation (`slides.tex`) for A01. The chapter Markdown in `docs/en/a01/` stays the source: `tools/build.mjs` turns it into the LaTeX in `chapters/` and `appendices/`.

## Build

1. After a chapter changes, regenerate: `node docs/report/a01/tools/build.mjs` (Node 18 or later, no packages needed).
2. Compile with **pdfLaTeX**:
   - **TeX Live (the team's setup):** in this folder run `latexmk -pdf report.tex` and `latexmk -pdf slides.tex` (needs the `vntex` package for Vietnamese, included in a full install).
   - **Overleaf (optional):** zip this folder (`docs/report/a01/`), New Project > Upload Project, Menu > Compiler: pdfLaTeX, Main document: `report.tex` (or `slides.tex`).

## Layout of the Report

Academic style on white A4 portrait: margins 3 cm left, 2 cm right, 2.5 cm top and bottom; Times-style body (TeX Gyre Termes, `tgtermes`) at 11 pt with 1.15 line spacing, tables single-spaced at `\footnotesize`; black headings; a double frame on the cover only. Front matter (cover, team, revision history, executive summary, contents, lists of figures and tables, abbreviations) uses roman page numbers; chapters, references and appendices use arabic. Colour appears only in the orange `TODO(team)` boxes, which must all be gone before submission. Slides keep the game palette; whether A01 has a presentation is still open (task COL-01).

## Folders

| Path | What | Edit by hand? |
| --- | --- | --- |
| `report.tex`, `slides.tex` | Main files | Yes |
| `astro-macros.tex` | Game palette, `\teamtodo`, `\astroimage`, `\astrofigure` | Yes |
| `frontmatter/` | Cover, team and contributions, revision history, executive summary, list of abbreviations | Yes |
| `chapters/` | One file per chapter; generated once the chapter's `.md` exists, a placeholder before that | **No** (edit the `.md`) |
| `appendices/` | A: AI usage log, B: decision log, C: survey form, D: interview script, E: survey results, F: interview notes; generated (E and F are placeholders until `survey/results.md` and `survey/interview-notes.md` exist) | **No** |
| `figures/src/` | Diagram sources extracted from the chapters (`.puml`, `.mmd`); generated | **No** |
| `figures/` | Exported images, named as in "Naming" below | Yes (add images) |
| `references.bib` | Bibliography; every entry is printed | Yes |

## Naming

One rule per kind of file, so a name tells where a thing belongs and the same thing has the same name everywhere.

| Kind | Rule | Example |
| --- | --- | --- |
| Chapter source | `docs/en/a01/ch<N>-<topic>.md`, N = chapter = rubric criterion 1.N | `ch2-functional-requirements.md` |
| Chapter in the report | `chapters/ch<N>-<topic>.tex`, the same base name as its Markdown | `chapters/ch2-functional-requirements.tex` |
| Outline (not in the report) | `docs/en/a01/outline.md` | |
| Appendix | `appendices/app-<letter>-<topic>.tex`, letter as printed in the report | `appendices/app-b-decisions.tex` |
| Report figure | `figures/fig-<N>-<n>-<slug>`: Figure N.n, slug = up to four words of the caption, lower case, no filler words (made by `tools/md2tex.mjs`) | Figure 2.1 "Use case diagram of Astro Clash" → `fig-2-1-use-case-diagram.png` |
| Diagram source | `figures/src/` + the figure name + `.puml` or `.mmd` | `figures/src/fig-2-1-use-case-diagram.puml` |
| Slide-only image | `figures/slide-<slug>.png` | `slide-gameplay.png` |
| Logo | `figures/logo-<owner>.png` | `logo-hcmut.png` |
| Team task | `COL-nn` collect and ask, `DRW-nn` draw, `WRT-nn` write, `REP-nn` report, slides, submission (`docs/en/a01/task-split.md`) | `DRW-06` |

Task IDs avoid single letters so they never read as Appendix A–F or as A01/A02, and avoid `T-`, which chapter 2 uses for test conditions. A renamed caption renames its figure: rebuild (the build replaces the chapter's sources in `figures/src/`) and rename the exported image to match.

## Figures

The report shows `figures/<name>.pdf`, `.png` or `.jpg`, whichever exists; until then an orange **TODO(team)** box names the file to add. Export rules:

- **All at once**: `tools/diagrams/render.sh` exports every source in `figures/src/` in the report style (setup in `tools/diagrams/README.md`).
- **PlantUML** (`.puml`): paste into the PlantUML web server or use the VS Code PlantUML extension; export PNG.
- **Mermaid** (`.mmd`): paste into mermaid.live; export PNG at 2× (or SVG and convert to PDF).
- Save as `figures/<same name as the source file>.png`.
- A slide that shows a report figure uses that figure's file: once the chapter exists, replace the `slide-…` placeholder name in `slides.tex` with the `fig-…` name (no copies). Only images that appear on slides alone are `slide-<slug>.png`.

The list of figures to make, with owners and dates, is in `docs/en/a01/task-split.md` (Vietnamese: `docs/vi/a01/task-split.md`).

## Before Submission

- No orange TODO box left in the PDF (search the PDF for "TODO").
- No `pending` left in Appendix A: every member has filled "Checked and understood by" in `docs/en/ai-usage-log.md`; then rebuild.
- References checked (task REP-04); team table and cover filled (task COL-07).

# A01 report moved onto the HCMUT LaTeX template

- **Date:** 2026-11-06
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** done (builds with 0 warnings, 169 pages)

## What Changed
- `docs/report/a01/` follows github.com/TienHwng/hcmut-latex-report-template: `main.tex` replaces `report.tex`; `config/report.sty` (template, unchanged), `config/metadata.tex` (course, lecturer, members), `config/abbreviations.tex`, `config/assets/` (logo, cover background); `bib/references.bib` (IEEEtran); `.latexmkrc` puts auxiliary files in `build/`.
- Cover, member/workload and lecturer's assessment tables are generated from `\addmember`; `frontmatter/cover.tex`, `team.tex` and `abbreviations.tex` are gone.
- `tools/md2tex.mjs`: `#` is now `\section` (article class), headings one level down, Unicode arrows in bookmarks, break points after `_`. Chapter Markdown and table/figure numbers are unchanged.

## Decisions
- Report uses the HCMUT template (row in `decisions.md`, en and vi).

## Next
- Build with `latexmk` in `docs/report/a01/` (not `latexmk -pdf report.tex`); Overleaf main document is `main.tex`.
- COL-07 now edits `config/metadata.tex`: class code, Khôi's student ID, each member's share.
- The placeholder of Figure 6.4 overflows its page until the figures are exported; check `grep -cF 'Overfull \vbox' build/main.log` again after DRW tasks.

## AI Use
- Claude Code did the move and the converter change. Checked by: pending.

# A01 report moved to docs/report, academic layout, test devices

- **Date:** 2026-11-03
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (report compiles, 71 pages; nothing committed yet)

## What Changed
- The LaTeX folder moved from `docs/en/a01/latex/` to `docs/report/a01/`; `tools/build.mjs`, the `/a01-chapter` skill, task split, README index, outline and decisions now point there. Build: `node docs/report/a01/tools/build.mjs`, then `latexmk -pdf report.tex` in that folder.
- Report restyled as an academic A4 portrait document (Times-style font, black headings, framed cover, abbreviations list, more references); Vietnamese text in code font now compiles; converter keeps tables inside the margins.
- Package 01 with Huy: team names and IDs on the cover, team page and task split; `docs/en/a01/test-devices.md` (+ vi) with iPhone 17 and Galaxy S23+ specs and the API-level check.

## Decisions
- None new (refers to `2026-11-02-hwng-a01-report-latex.md` for the naming rules; only the folder changed).

## Next
- **Player Settings bug:** Minimum API Level is 36 in the working copy (should be 26) and Target is Automatic (should be 36). Fix in the Editor before Khôi's test build.
- Khôi: student ID for the cover; export Figures 2.1, 2.2 and the HCMUT logo into `docs/report/a01/figures/`.
- Models of DEV-03 (Android, ~4 GB) and DEV-04 (iPhone) still to come.
- Branches that still have files under `docs/en/a01/latex/` must move them to `docs/report/a01/` after merging.

## AI Use
- Claude Code: layout, path fixes, device specs, converter fixes. Checked by: pending.

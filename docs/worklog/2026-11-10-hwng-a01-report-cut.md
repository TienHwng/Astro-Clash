# A01 report cut from 205 to 107 pages

- **Date:** 2026-11-10
- **Member:** Hwng
- **Branch:** feat/a01-team-data
- **Status:** in progress (team data from the earlier entry is still missing)

## What Changed
- Chapters 1–7 keep only what the CO3043 A01 criteria ask for. Removed: Rubric Check tables, product vision, data dictionary, Row Level Security table, usability plan, game-feel table, per-chapter gap tables (now only section 7.3), glossary, defect list.
- Chapter 6: the 19 screen tables are one table of loading, empty and error states; mockups print at 62% width. Chapter 5: the internal API is one table.
- Second pass: revision history and list of abbreviations hidden in `main.tex` (files kept); long prose shortened; SQL listing, Data safety table, per-endpoint error table and chapter roadmaps removed; chapters no longer start on a new page, and `placeins` keeps figures in their section.
- Every section, table and figure is renumbered and PNGs in `figures/` renamed to match. `outline.md` and `task-split.md` keep the old numbers and say so at the top.
- 2026-11-11: COL-05 done (Table 1.1 figures checked, Gamota row added, access dates set); COL-08 done (4 chapter 2 criteria differ from the code, listed in the COL-08 row of `task-split.md`). A01 deadline is Friday 2026-11-13.
- Appendix A prints `docs/en/a01/ai-usage-summary.md`; Appendix B prints only decisions with an O-n ID; Appendix E prints only the collection table.

## Decisions
- One row in `decisions.md` (en, vi). The longer draft stays in commit `4ea1f41`.

## Next
- Do not re-add Rubric Check tables or the removed sections when running `/a01-chapter`, unless the team wants the longer report back.
- Hưng: decide the 4 COL-08 items (Table 2.28 bot values: keep as target or match the code). Someone with Unity: set Disconnect Timeout MS on Unity Transport in both game scenes from 30000 to about 4000 so AC-24.1 (HOST LEFT within 5 s) can pass.
- Open items from `2026-11-10-hwng-a01-survey-data.md` still apply.

## AI Use
- Claude Code made the cut and the renumbering. Checked by: pending.

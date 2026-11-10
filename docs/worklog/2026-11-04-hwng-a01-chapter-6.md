# A01 chapter 6: UI/UX, screen specifications and accessibility

- **Date:** 2026-11-04
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written and compiled; mockups, prototype and usability results still TODO(team))

## What Changed
- `docs/en/a01/ch6-ui-ux.md`: information architecture and navigation map; 5 user-flow diagrams from launch to the end of a match, with error branches; design tokens taken from `PixelUI` (colours, type, spacing, sizes, motion, component states); one spec table per screen SCR-01–SCR-18 with loading, empty and error states, using the exact strings in the code; Material/HIG mapping with deviations; accessibility checklist A1–A16 with computed contrast, touch-target and colour-blind (CIEDE2000) numbers; micro-interactions; usability test plan; gaps before A02 (6.12).
- Converter `docs/report/a01/tools/md2tex.mjs`: `![…](path)` after a Figure caption becomes a numbered image slot; column widths no longer go negative in wide tables.
- Report: chapter 6 and figures `fig-6-1`–`fig-6-6` generated (all 6 Mermaid sources render with mermaid 10.9.1); revision row 0.5; abbreviations (dp, pt, sp, CIEDE2000; API and NFR ranges fixed); slides point at Figures 6.2, 6.10, 6.18, 6.20; DRW-15–DRW-21 in task split (en, vi). Report 155 pages, exit 0.

## Decisions
- None made. Two proposals opened in `decisions.md` (en, vi) and outline section 3, awaiting Hwng: **O-16** menu buttons are 21–37 dp tall, below NFR-09's 48 dp (proposed: minimum 144×144 canvas units); **O-17** ship tints fail colour-blind checks (ΔE00 2.7 for deuteranopia) and NFR-09 says "8 player colours" while the game has 6 skins (proposed Okabe–Ito-based set, ΔE00 ≥ 12).

## Next
- Hwng: answer O-16 and O-17; reword NFR-09 in chapter 3 if O-17 is accepted.
- Team (DRW-15–DRW-21): paper wireframe photo, design system sheet, 18 Figma frames, clickable prototype link, accessibility re-check on the frames, usability sessions U-1–U-7.
- Code before A02: UI fixes listed in chapter 6 section 6.12 and outline section 7 (input-field and joystick borders `#8A96B8`, victory/defeat sounds, offline lobby state, LAN IP check, DELETE ONLINE DATA, SCR-17/18).
- Next chapter: `/a01-chapter 1` once survey data is in, then 7.

## AI Use
- Claude Code wrote chapter 6, the converter changes and the outline, decisions, slide and task-split updates. Checked by: pending.

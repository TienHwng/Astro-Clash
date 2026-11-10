# A01 figures, hi-fi mockups and clickable prototype

- **Date:** 2026-11-07
- **Member:** Khoi
- **Branch:** feat/a01-figures
- **Status:** in progress (figures done; DRW-01–05 wait for survey data)

## What Changed
- Every figure of chapters 2, 4, 5 and 6 exists; none is a TODO box. Mermaid text 20 px, Figures 1.1, 1.5, 6.1, 6.2 re-laid out; Figure 2.1 redrawn by hand (`tools/diagrams/handmade/`); `\astroimage` uses 0.85 of the page and turns wide figures.
- `figures/screens/`: 43 build screenshots (DRW-24). Figure 6.7: lo-fi wireframes (DRW-17).
- `mockups/`: HTML UI kit copied from `PixelUI.cs` with the game's pixel font, icons and maps; Figures 6.8–6.27 (19 screens, ~70 states); `prototype.html` with flows P-1–P-6, live at https://visionary-froyo-b11846.netlify.app (section 6.7).
- Chapter 6 sections 6.3, 6.4, 6.6, 6.7 now describe this instead of paper and Figma.

## Decisions
- Mockups and prototype are HTML built from the game code, not Figma (rubric 1.6 names no tool; html.to.design free imports too few).

## Next
- Hưng: review chapter 6 changes; ';' outside quotes in the Figure 4.10 and 5.3 sources.
- Huy: survey CSV and competitor screenshots for DRW-01–DRW-03; then DRW-04/05 (SWOT, USP) and DRW-21 contrast check.
- After a UI change in the game, update `mockups/screens.js` and run `node export.mjs`.

## AI Use
- Claude Code drew the wireframes, mockups, prototype and Figure 2.1 and re-exported figures (rows in ai-usage-log.md, checked by Khôi).

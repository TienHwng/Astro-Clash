# A01 deck restructured as a 16-slide story

- **Date:** 2026-11-12
- **Member:** Hwng
- **Branch:** feat/a01-deck-story
- **Status:** done, committed, not pushed (pushing to dev deploys Pages)

## What Changed
- `deliverables/a01/presentation/index.html` has 16 main slides in story order: Hook (1–2), Problem (3–5), Answer (6), Demo (7), How (8–11), Proof (12–13), Status (14–16). Talk is about 12:25 plus a 3:00 live demo (15:25). Hưng presents 1–2 and 12–16 (4:20), Huy 3–5 and 11 (3:55), Khôi 6–10 and the demo (4:10 + 3:00).
- The old 19 slides are backups B1–B13 after the thank-you slide; B0 is the demo fallback (video plus screenshots). End jumps to the thank-you slide.
- `js/deck.js`: backup slides (no timer, no progress bar, labelled Bx), x/16 numbering, presenter plan time, video fallback. `css/deck.css`: main-slide text is 28px or more, plus the new story layouts.
- Pages workflow also publishes the 6 `figures/screens/` images the deck uses (not the whole 20 MB folder).
- `deliverables/a01/report/slides.tex` is marked OUTDATED (still the old 19 slides). Use `index.html?print` for a PDF.

## Decisions
- Slide 10 shows only "3 levels run today"; the designed aim-error values (±15/7/2°) sit in backup B13 labelled "designed values", because the code uses 3° for Hard.
- Only targets are shown as targets (FR-25, NFR-05, NFR-22, "two taps", Supabase planned).

## Next
- Hwng: record `presentation/assets/demo-fallback.mp4` (about 60 s, under 15 MB); until then B0 shows a TODO.
- Team: rehearse with the presenter view (S); resolve the listed chapter mismatches (Hard aim error 3° vs 2°, current-state vs ch7 on Practice setup).
- Rewrite `slides.tex` if a Beamer PDF is still wanted.

## AI Use
- Claude (Claude Code): story restructure, deck engine and CSS changes, workflow change, README; logged in `docs/en/ai-usage-log.md`.

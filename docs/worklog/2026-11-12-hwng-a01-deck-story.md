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
- Bot parameters now follow the code (option C, decision 2026-11-12): chapter 2 Table 2.28, `ai-features.md` and backup B13 give the values of `Bots.Profile()` (Hard aim error ±3°, decision cycle 0.25/0.12/0.07 s). Slide 10 names the 3 levels without numbers.
- Persona Minh now has a 15-minute break (ch1 Table 1.16; length checked in the interviews); slide 2 uses it.
- FR-04 stays Partial: the Practice setup is built (2026-11-07), but Unity Services still start at launch (AC-04.4); W-02 now names only that part.
- Only targets are shown as targets (FR-25, NFR-05, NFR-22, "two taps", Supabase planned).

## Next
- Hwng: record `presentation/assets/demo-fallback.mp4` (about 60 s, under 15 MB); until then B0 shows a TODO.
- Team: rehearse with the presenter view (S), following `presentation/rehearsal-guide.md`.
- Khôi: run playtest tasks T2 (start a practice match) and T7 (join on the same Wi-Fi) with the 5 participants of Appendix D and fill ch1 Table 1.14, so "two taps" and "within a minute" (target ≤ 30 s) become measured.
- The Evade state of ST-1 (ch4) still says "the level's dodge roll"; Table 2.28 no longer has a dodge chance, so W-04 must define it.
- Rewrite `slides.tex` if a Beamer PDF is still wanted.

## AI Use
- Claude (Claude Code): story restructure, deck engine and CSS changes, workflow change, README; logged in `docs/en/ai-usage-log.md`.

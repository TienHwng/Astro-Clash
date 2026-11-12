# Short A01 deck at 16 slides along the Minh story

- **Date:** 2026-11-13
- **Member:** Hwng
- **Branch:** feat/a01-short-deck-polish
- **Status:** done, pushed to PR #16 into dev (not merged)

## What Changed
- `deliverables/a01/presentation/short.html` has 16 slides: 13:00 of talk plus a 3:00 demo. `index.html` is untouched.
- Speakers (team decision): Hưng 1–5 (3:45), Khôi 6–10 (4:05 + demo 3:00), Huy 11–16 (5:10).
- Slides 2–5 follow Minh (ch1 Table 1.16): meet Minh → is it just Minh (survey) → what would make his friends say yes → why not an existing game.
- Slides 6–7 are Khôi's versions; slide 10 merges "who runs the match" with the two-ship picture.
- MoSCoW is four horizontal bands; traceability has a larger SCR-10 picture; the summary closes on Minh's one-minute test.
- Notes of slides 11 and 13 have a glossary and likely lecturer questions, so Huy can answer alone.
- `css/deck.css`: the `sd-` block was rewritten; classes no longer used by short.html were removed.

## Decisions
- Online play (Unity Lobby + Relay, FR-07–FR-09) does not run yet; only LAN does. The deck says "LAN today, online next" everywhere.
- The summary keeps 21 of 29 Musts until the team corrects the report.

## Next
- Team: fix the report, where FR-07–FR-09 are listed as Built:
  - ch2 Table 2.20, ch7 Table 7.1 and its Status line, ch6 Table 6.1 (SCR-03, SCR-04), ch4 CMP-20 and CMP-24;
  - `outline.md`, `current-state.md` (EN, VI), the matching `.tex` files and `slides.tex`.
- If those 3 FRs are not Built, the count becomes 18 of 29; update slide 15 of short.html after the report.

## AI Use
- Claude (Claude Code): slides, CSS, notes, README. Row added to `docs/en/ai-usage-log.md` and `docs/vi/ai-usage-log.md`.

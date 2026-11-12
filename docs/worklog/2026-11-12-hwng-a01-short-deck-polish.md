# Short A01 deck polished to 14 slides

- **Date:** 2026-11-12
- **Member:** Hwng
- **Branch:** feat/a01-short-deck-polish
- **Status:** done, PR open into dev (not merged)

## What Changed
- `deliverables/a01/presentation/short.html` has 14 slides: 11:00 of talk plus a 3:00 demo. `index.html` is untouched.
  - Hưng: slides 1, 9, 10, 11, 13, 14 (4:00).
  - Huy: slides 2, 3, 12 (3:10).
  - Khôi: slides 4–8 (3:50) plus the demo (3:00).
- What changed on each slide:
  - 7: real match-settings screenshot with an orange frame on the BOTS row.
  - 8: two-phone match picture next to Phones → Unity Lobby + Relay.
  - 10: MoSCoW cards with the 29 Musts in eight groups (ch2 Table 2.20).
  - 11: new traceability chain FR-15 → UC-09 → AC-15.2 → SCR-10 → CMP-04, 08, 12, built click by click.
  - 13: three screenshots and a 21/29 Musts bar (ch7 7.1.2).
  - 12: numbers count up after their tile appears.
  - 1 and 14: larger lecturer and member names.
- `js/deck.js`: new `data-step` option on a `.num` (counts one by one); no other slide uses it.
- `css/deck.css`: a block of `sd-` classes used only by `short.html`.

## Decisions
- Slide 11 shows SCR-10 only. Table 7.1 lists both SCR-10 and SCR-12 for FR-15.
- The Must groups come from ch2 Table 2.20 and match the 29 Musts.

## Next
- Team: rehearse `short.html` with the presenter view (S) against the 14:00 plan.

## AI Use
- Claude (Claude Code): layout, engine option, notes, README; logged in `docs/en/ai-usage-log.md`.

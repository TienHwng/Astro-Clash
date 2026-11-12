# Short A01 deck reworked to 15 slides with new speakers

- **Date:** 2026-11-12
- **Member:** Hwng
- **Branch:** feat/a01-short-deck-polish
- **Status:** done, PR #16 open into dev (not merged)

## What Changed
- `deliverables/a01/presentation/short.html` has 15 slides: 12:00 of talk plus a 3:00 demo. `index.html` is untouched.
- Speakers:
  - Hưng: slides 1–4 (3:05).
  - Khôi: slides 5–9 (3:50) plus the demo (3:00).
  - Huy: slides 10–15 (5:05).
  - Handover lines and every note (EN, VI) follow the new speakers.
- Slides 2–3 come from `index.html` slides 3–4:
  - 2 is the survey: 35 players, the Q11 bars, 82.9%, and Minh in one line.
  - 3 is the decisions: each survey number → the decision → a crop of the real build (room code 9KNJ79, the welcome box, the BOTS row). One click per row; the picture appears after the number.
- Slide 11 (MoSCoW) is four columns, with every FR inside its own column. Won't reasons come from ch2 Table 2.31; the Must groups come from ch2 Table 2.20.
- Slide 12 (traceability):
  - five equal-height nodes for FR-15;
  - below them, rows FR-05, 12, 15 and 23 copied from ch7 Table 7.1, with FR-15 highlighted.
- `js/deck.js` has a new `data-step` option on a `.num` (counts one by one); no other slide uses it.
- `css/deck.css` has a block of `sd-` classes used only by `short.html`.

## Decisions
- Talk time stays uneven: Huy talks 2:00 longer than Hưng. It is reported to the team; no slides were moved between speakers.
- The traceability table calls the API column "Messages"; values are copied as written in Table 7.1, with the ID prefix added.

## Next
- Team: decide whether to even out the talk time (for example, Hưng takes slide 10 or 14).
- Team: rehearse `short.html` with the presenter view (S).

## AI Use
- Claude (Claude Code): layout, notes, README; logged in `docs/en/ai-usage-log.md`.

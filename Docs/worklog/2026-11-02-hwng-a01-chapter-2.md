# A01 chapter 2: functional requirements

- **Date:** 2026-11-02
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written; Figure 2.1 still needs rendering, team review pending)

## What Changed
- `Docs/en/a01/02-functional-requirements.md`: actors, PlantUML use case diagram, UC-01–UC-18 specifications, FR-01–FR-32, US/AC (Given/When/Then, values read from the code), MoSCoW (28 Must, 3 Should, 1 Could), Impact/Effort matrix, MVP, rule constants table.
- `00-outline.md`: FR-31, FR-32, O-10–O-12, new code work in section 7; FR-24 is now Partial.

## Decisions
- Ricochet bullets and Hard one-bounce shots are Should (FR-31); in code bullets vanish on first contact.
- One bot level per match is Must (FR-22); a level per bot is Should (FR-32).

## Next
- Code before A02: Unity Transport disconnect timeout 30 s → 5 s (O-12, FR-24); the bot FSM rewrite now also needs a state overlay in development builds (AC-21.8).
- Everyone: these acceptance criteria are what A02 is graded against. Read the ones for your area and say now if a number is wrong.
- Render Figure 2.1 (PlantUML) and Figure 2.2 (Mermaid) as images for the exported document.
- Next chapter: `/a01-chapter 4` (or 3) in a new session.

## AI Use
- Claude Code wrote chapter 2 and the doc updates. Checked by: pending.

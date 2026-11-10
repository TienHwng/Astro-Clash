# A01 chapter 4: system architecture

- **Date:** 2026-11-03
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written and compiled; 12 figures to export, team review pending)

## What Changed
- `docs/en/a01/ch4-architecture.md`: C4 context, container and component diagrams; host-authoritative model (who decides what; positions corrected by `PlayerSnapshot` on each shot, dash and hit, since `NetworkTransform` syncs only rotation); three layers mapped to every script folder; dependency rule; game loop and state tables; CMP-01–CMP-26 with real classes; SD-1–SD-5; ST-1–ST-3; technology choices with rejected options; security per trust boundary; gaps before A02 (section 4.9).
- `outline.md`, `ch2-functional-requirements.md`: "loading screen" is now the launch screen (SCR-09); O-13 added. `outline.md` also: code locations of CMP-01, CMP-07 (camera, `AudioManager`), CMP-19 (`SessionExit`), CMP-20 (`GameSessionManager`).
- Report: figure names in `slides.tex`, chapter 4 row in `summary.tex`; `tools/md2tex.mjs` now counts code words when it sizes table columns (removed the table overflows in chapters 2–4). Report 90 pages, slides 26.

## Decisions
- O-13: remove `LoadingScene` and `LoadingSceneControl`; the `LobbyScreen` launch overlay is SCR-09 and FR-11 cites it (row in `decisions.md`). The layering rule (Domain may make fire-and-forget feedback calls; only `Bots.LevelColor`/`LevelLabel` break it, fixed with the FSM rewrite) is a design statement in the chapter.

## Next
- Khôi: export DRW-08–DRW-12 from `docs/report/a01/figures/src/fig-4-*.mmd` (all 12 render in Mermaid 11).
- O-13 done (2026-11-03): `LoadingScene` and `LoadingSceneControl` deleted in the Editor, `SceneName` keeps only `MainMenuScene` and `LobbyScene`, `current-state.md` updated. Build Settings still lists the deleted scene as a disabled entry; remove it with the minus button when convenient.
- Chapter 5 must confirm SD-4: each phone uploads its own player's result, keyed by a client match ID.
- Next chapter: `/a01-chapter 5` in a new session.

## AI Use
- Claude Code wrote chapter 4, the outline and report updates and the converter fix. Checked by: pending.

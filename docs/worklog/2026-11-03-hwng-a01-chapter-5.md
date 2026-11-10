# A01 chapter 5: data and API design

- **Date:** 2026-11-03
- **Member:** Hwng
- **Branch:** feat/a01-outline
- **Status:** in progress (written and compiled; 3 figures to export, team review pending)

## What Changed
- `docs/en/a01/ch5-data-and-api.md`: data stores; backend ERD (auth users, profiles, ship_skins, matches, match_participants) and phone data model; data dictionary; every real PlayerPrefs key; `match-history.json` (one file is both history and upload queue, atomic write); sync and conflict rules; Row Level Security; REST contract API-01–API-11 mapped to Supabase with JSON and the `submit_match_result` function; error handling per status and per endpoint; internal API (RPCs, NetworkVariables, named-message byte layouts, Lobby keys, bandwidth estimate about 2.6 MB per 2-minute match); ScriptableObject schemas; gaps (5.11).
- New IDs in `outline.md`: FR-33, API-09, API-10 (token refresh), API-11 (totals), API-29 (snapshot and death RPCs). Chapters 2–4 aligned: FR-33 with US-33 and AC-33.1–33.4 (29 Musts), AC-25.3 and UC-14 use the shared match ID, SD-4 redrawn (refresh on 401, never re-sign-in), MASVS-PRIVACY-4 row and deletion text in chapter 3.
- Report: chapter 5 generated, revision row 0.4, abbreviations, slides (ERD figure name, API rows, 21 of 29 Musts), DRW-13/DRW-14 file names in task split (en, vi). Report 119 pages, no overflow in chapter 5.

## Decisions
- O-14: FR-33 Must, delete online data from Settings (API-09). O-15: the host creates one match ID per match and sends it in `MatchState`; each phone uploads only its own result keyed by (match ID, player). Rows in `decisions.md` (en, vi).
- 2026-11-04: bot matches count toward the leaderboard and totals (Hwng). Risk of farming wins against offline bots is limited by the overlap check in `submit_match_result` (one player cannot play two matches at once), the 30-per-minute limit, and the new `matches.bot_level` column (the ranking can be limited to PvP later without migration). AC-27.3 added in chapter 2. Row in `decisions.md` (en, vi).

## Next
- Chapter 2 UC-01 4a now gives the default skin as index 5, as in code.
- Khôi: export DRW-13/DRW-14 from `docs/report/a01/figures/src/fig-5-*.mmd` (not test-rendered here, no Mermaid CLI).
- Code before A02: match ID in `MatchState`, DELETE ONLINE DATA, Supabase tables, RLS and functions, `ApiClient`, `MatchHistoryStore` (outline section 7).
- Next chapter: `/a01-chapter 6` in a new session.

## AI Use
- Claude Code wrote chapter 5 and the chapter 2–4, outline and report updates. Checked by: pending.

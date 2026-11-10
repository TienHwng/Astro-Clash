# Game: bot self-destruct fix, Flight School, offline lobby, Practice setup

- **Date:** 2026-11-07
- **Member:** Khoi
- **Branch:** merged into dev (PR #6, #7, #8)
- **Status:** in progress (merged; phone test still to do)

## What Changed
- PR #6: bots no longer hit their own bullets (`ProjectileBase`); Flight School in-match checklist for new players (`FlightSchool.cs`); lobby offline state with PRACTICE / LAN / RETRY when Unity Services fail (`NetworkBootstrap`, `LobbyScreen`); PC-only hints and QUIT removed; POWER-UPS guide as cards; Vietnamese wording reviewed.
- PR #7: PRACTICE opens the Practice setup (`MatchSettingsPanel.ShowPractice`: mode, time, 1–7 bots, level, BACK / START), choices saved (`Bots.SavedPracticeCount`).
- PR #8: closing Settings > SHOW CONTROL HINTS returns to Settings.

## Decisions
- Pilot rank / XP was built and removed again: it waits for the development phase (A02).
- Settings > DELETE ONLINE DATA (Planned) appears only outside a match.

## Next
- Test PR #7 and #8 on a phone (Practice setup, Android Back, hints from the pause menu).
- Online play still fails on the team's build: read the `[Online]` log line to find the Unity Cloud setting at fault.

## AI Use
- Claude Code wrote the code of all three PRs (rows in ai-usage-log.md, checked by Khôi).

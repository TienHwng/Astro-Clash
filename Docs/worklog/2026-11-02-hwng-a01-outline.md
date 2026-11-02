# A01 chapter 0: outline, master ID table and survey tools

- **Date:** 2026-11-02
- **Member:** Hwng
- **Branch:** feat/a01-outline (from feat/agent-docs-a01-skill; not committed yet)
- **Status:** in progress

## What Changed
- `Docs/en/a01/00-outline.md`: document settings, master ID tables (FR-01–FR-30, NFR-01–NFR-18, UC-01–UC-18, SCR-01–SCR-18, CMP-01–CMP-26, API-01–API-28) checked against the code at `13f3ede`, outlines of chapters 1–7, data the team must collect, and the code work the spec commits to before A02.
- `Docs/en/a01/survey/`: Google Form (18 questions, Vietnamese, each mapped to a requirement) and a 5-person interview and playtest script.
- `decisions.md`, `PROJECT_BRIEF.md`, `ai-features.md`, `README.md` (and `vi/` copies) updated with the decisions below.

## Decisions
- English docs moved to `Docs/en/` (Vietnamese in `Docs/vi/`; worklog and original files stay in `Docs/`). Update any path you type by hand.
- Code names now match the spec: `MatchMode.QuickMatch` / `MatchMode.Classic`, `QuickMatchSeconds`, `ClassicHull` (values 0/1 unchanged). Branches that still use `MatchMode.Deathmatch` / `Rounds` will not compile after merging this; rename them there too.
- A01 is in English; modes are officially Quick Match and Classic; Quick Match, Classic and AI-03 are Must.
- Bot AI: the code follows the spec, a 6-state FSM with Evade, Must. `BotBrain` must be rewritten before A02.
- O-1–O-8 decided as suggested (straight dash, 7 power-ups, 8 ships, Supabase, offline practice, balance ScriptableObjects, Classic = code, Unity player ID); O-9: minimum Android 8.0 (API 26).

## Next
- TV1: send the survey now (≥ 30 responses by 2026-11-05) and run the 5 interviews.
- TV3: start the Figma mockups for SCR-01–SCR-18.
- Next chapter: `/a01-chapter 2` in a new session.
- Done in code: lobby button QUICK MATCH renamed QUICK JOIN (`LobbyManager.QuickJoin`). Mode labels now show QUICK MATCH / CLASSIC (enum names and PlayerPrefs keys unchanged). Still to do: Minimum API Level 26 in the Unity Editor.
- Khoi: add the original reason for the straight dash to `decisions.md`.

## AI Use
- Claude Code wrote the outline, ID tables, survey tools and doc updates. Checked by: pending.

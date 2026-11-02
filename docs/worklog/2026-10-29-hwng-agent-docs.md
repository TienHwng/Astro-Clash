# Agent document set and team worklog

- **Date:** 2026-10-29
- **Member:** Hwng
- **Branch:** feature/ios-port (not committed yet)
- **Status:** in progress

## What Changed
- Fixed `docs/` and `docs/vi/`: file contents had been saved under the wrong names; each file now matches its heading. Rewrote the lost index `docs/README.md`.
- Agent instructions moved to `AGENTS.md`; `CLAUDE.md` only imports it. `docs/vi/CLAUDE.md` renamed to `AGENTS.vi.md` so no tool loads it.
- `docs/current-state.md` updated to commit `25c2443`: bots, Rounds mode (Classic), Relay online, practice vs 3 bots, Vietnamese UI, dash joystick with stamina, aim assist.
- Team worklog added: `docs/worklog/`, SessionStart hook `.claude/hooks/session-start.sh`, `/handoff` skill.

## Decisions
- Only big work goes into the worklog; small edits stay in commit messages.
- No GitHub Issues or draft PRs for now; the worklog and pushed branches are the shared progress record.

## Next
- Commit `AGENTS.md`, `CLAUDE.md`, `.claude/` and `docs/` so teammates get them; each teammate opens a new Claude Code session to check that the hook runs.
- Resolve the gaps listed in `current-state.md` before A01: bot FSM/Evade vs `ai-features.md`, mode names (Quick Match/Classic vs Deathmatch/Rounds), hard-coded balance numbers.

## AI Use
- Claude Code: reorganized the documents, wrote the hook, the `/handoff` skill and this entry. Checked by Hwng.

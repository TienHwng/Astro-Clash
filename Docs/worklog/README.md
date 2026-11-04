# Team Worklog

> Shared progress log so every member's AI agent knows what the others have done and where the work is heading.
> Each entry is its own file, committed and pushed together with the work it describes. One file per entry means entries from different branches never conflict when merged.
> When Claude Code starts, `.claude/hooks/session-start.sh` shows the newest entries from every pushed branch to the agent automatically.

## Log Only Big Work

The worklog shows the flow of the project, not every edit. Write an entry when one of these happens:

- A feature, or a self-contained part of one, is finished or reaches a usable state (e.g. bot Evade state, backend login, Classic sudden death).
- A design or architecture decision changes how others work (new folder structure, new network flow, a rule change). Also add it to `decisions.md`.
- An A01/A02 chapter or a major document is drafted or reworked.
- A large branch is merged, or work is handed over to another member.
- Work stops on a blocker that others need to know about.
- The direction changes: a plan is dropped, a Must becomes a Should, a task is split differently.

Do **not** write an entry for: typo or formatting fixes, small bug fixes, renaming, tuning a number, answering questions, or exploring code without a result. Those live in commit messages.

When in doubt: would a teammate starting work tomorrow be surprised or blocked without knowing this? If not, skip it.

## File Name

`YYYY-MM-DD-<member>-<topic>.md`, all lowercase, words joined by `-`. Example: `2026-10-29-hwng-agent-docs.md`.

## Template

Keep an entry under about 25 lines. Write in English so every agent reads the same thing.

```markdown
# <What was done, in a few words>

- **Date:** YYYY-MM-DD
- **Member:** <name>
- **Branch:** <branch>
- **Status:** done | in progress | blocked

## What Changed
- <The result, not the steps. Name the main files or systems.>

## Decisions
- <Decision and reason, or "None".>

## Next
- <What is left, who should pick it up, what others should watch out for.>

## AI Use
- <Tool and what it produced, or "None". Copy this into ../en/ai-usage-log.md.>
```

## Rules

- Write the entry in the same commit as the work, or right after it, and push the branch. Agents on other machines see only what has been pushed.
- Never rewrite another member's entry. If something changed, write a new entry that refers to the old file name.
- In Claude Code, run `/handoff` to have the agent write the entry from the session.

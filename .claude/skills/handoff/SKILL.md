---
name: handoff
description: Write a team worklog entry in docs/worklog/ for a big piece of work finished or paused in this session, so teammates' agents on other machines can follow the project. Use when the user runs /handoff, says they are wrapping up or handing work over, or when a big piece of work (as defined in docs/worklog/README.md) has just been completed. Skip small edits.
---

# Handoff: Write a Worklog Entry

Teammates' agents read `docs/worklog/` at the start of every session (through `.claude/hooks/session-start.sh`). Your entry is how they learn what happened here.

## 1. Decide Whether It Is Big Work

Read `docs/worklog/README.md` and check this session's work against "Log Only Big Work".

- If nothing qualifies, tell the user in one line that no entry is needed and why, then stop. Do not write an entry for small edits just because `/handoff` was run.
- If several unrelated big pieces were done, write one entry per piece.

## 2. Gather the Facts

Use what happened in this session, then confirm it with git rather than memory:

- `git branch --show-current` for the branch.
- `git config user.name` for the member name; shorten it to the name the team uses in file names (for example `hwng`) and ask the user if unsure.
- `git status --short` and `git log --oneline -10` for what changed and what is still uncommitted.
- `ls docs/worklog/` to avoid repeating an entry that already covers this work. If one exists for the same work, write a new entry that refers to it instead of editing it.

## 3. Write the Entry

- File: `docs/worklog/YYYY-MM-DD-<member>-<topic>.md`, today's date, lowercase, words joined by `-`.
- Follow the template in `docs/worklog/README.md` exactly. Write in English, under about 25 lines.
- **What Changed** states results and names the main files or systems, not the steps you took.
- **Next** says what is left and anything teammates must watch out for (a changed API, a scene others must not edit, a blocker).
- Status is `done`, `in progress` or `blocked`. Be honest: untested work is `in progress`.

## 4. Keep the Other Documents in Step

Only when it applies:

- The code state changed in a way `docs/en/current-state.md` describes (a feature added, a gap closed, a new risk): update it and its copy in `docs/vi/`, and update the "Last checked against commit" line.
- A decision was made: add a row to `docs/en/decisions.md` and its copy in `docs/vi/`.
- AI produced a significant part: add a row to `docs/en/ai-usage-log.md` and its copy in `docs/vi/`, using the entry's "AI Use" line, unless a row for this work is already there. Commits carry no AI credit, so this row is the only declaration. Set "Checked and understood by" to `pending` for the member to fill in.

## 5. Report

- Show the user the entry's path and a two-line summary of it.
- Do not commit or push unless the user asks. Remind them: the entry reaches other machines only after it is committed with the work and the branch is pushed.

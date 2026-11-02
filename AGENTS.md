# Astro Clash

Before doing anything, read (full index in `Docs/en/README.md`):

1. `Docs/en/PROJECT_BRIEF.md`: source of truth for the assignment, game modes, AI features, backend, scope and workflow.
2. `Docs/en/course/CO3043-rubric.md`: the course assignment and grading criteria. Every document and all code must serve these criteria.
3. `Docs/en/current-state.md` and `Docs/en/decisions.md`: current code state and confirmed decisions.

## Summary

- A 2D space-shooter PvP mobile game with pixel art and integrated AI. Assignment for the CO3043 Mobile App Development course.
- **Goal: full marks.** A01 100/100 and A02 100/100 (10/10 for the project). Aim every document and every change at the Excellent band of each CO3043 criterion, and flag anything that would cost points.
- Unity 6000.3.26f1, URP 2D, Input System, Netcode for GameObjects (host-authoritative), Unity Lobby + Relay, separate REST backend.
- 2 rule sets (Quick Match, Classic) × 3 connection methods (Offline vs Bot, LAN, Online).

## Rules

- Work on `feat/*` or `fix/*` branches split from `dev`; open PRs into `dev`. Do not commit directly to `dev` or `main`. Do not push unless asked.
- Do not put API keys or secrets into code or the repo.
- Do not hand-edit `.unity`, `.prefab`, `.asset` files; do not touch `Library/`, `Temp/`, or `.meta` files.
- Balance numbers belong in ScriptableObjects, not hard-coded.
- Any new prefab with a NetworkObject must be added to `MainNetworkPrefabsList`.
- Follow `.editorconfig`.
- After every change, list the test steps to run in the Unity Editor and on a phone.
- Commits and PRs carry no AI attribution (set in `.claude/settings.json`), so `Docs/en/ai-usage-log.md` is the only place AI use is declared, and the rubric requires it. When you produce a significant part (code, documents, diagrams, assets), add a row there yourself, newest at the top, and in its copy in `Docs/vi/`. Leave "Checked and understood by" as `pending`; only the member fills it in after reviewing the work.
- CO3043 Mobile App is the only graded course. Every document, report and the A01/A02 structure follow the CO3043 rubric and lecture terms (one A01 chapter per criterion 1.1–1.7; use cases, MoSCoW, measurable NFRs, architecture, ERD/API, mockups, traceability). Never use the CO3045 GDD template, its criteria or game-only chapters (story, level design) as the frame.
- CO3045 Game Programming knowledge is used only as supporting depth inside CO3043 sections, to make the game more complete and impress the lecturer (`Docs/en/course/CO3045-game-knowledge.md`, section "Weaving Game Knowledge into CO3043"). It never replaces something a CO3043 criterion asks for.
- Explain the code you write clearly enough that team members can present it again during the oral defense.

## Team Progress

- At session start, Claude Code shows the newest entries of `Docs/worklog/` from every pushed branch (hook `.claude/hooks/session-start.sh`). Read them before starting, and tell the user if the task overlaps someone else's work. Without the hook, read the newest files in `Docs/worklog/` yourself.
- After finishing or pausing a big piece of work (defined in `Docs/worklog/README.md`), write a worklog entry; in Claude Code, run `/handoff`. Do not log small edits.

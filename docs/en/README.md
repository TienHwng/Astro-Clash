# Astro Clash — Document Index

> Table of contents and reading order for the `docs/` folder, for team members and AI agents.
>
> **Folder layout:** `docs/en/` holds the English documents (the ones agents follow, this index included); `docs/vi/` holds their Vietnamese copies with the same file names; `docs/worklog/` is the shared team log (language-neutral, read by the SessionStart hook); everything submitted for grading lives outside `docs/`, in `deliverables/` at the repository root (`deliverables/a01/` for A01: `report/`, `figures/`, `mockups/`, `presentation/`). The original files `game-design.md`, `README_Install_And_Play.md` and `maps/` stay in `docs/` for now.
> `AGENTS.md` at the repo root (imported by `CLAUDE.md`) points here. If two documents disagree, `PROJECT_BRIEF.md` wins; a direct instruction from the user wins over both, and the documents must then be updated.

## Reading Order for Agents

Read these before doing anything:

1. [`PROJECT_BRIEF.md`](PROJECT_BRIEF.md): source of truth for the assignment, game modes, AI features, backend, scope and workflow.
2. [`course/CO3043-rubric.md`](course/CO3043-rubric.md): the assignment and grading criteria. Every document and all code must serve these criteria.
3. [`current-state.md`](current-state.md): what the code does today and what is missing.
4. [`decisions.md`](decisions.md): confirmed decisions, proposals awaiting confirmation, and the change log.

Then read only what the task needs, from the table below.

## All Documents

| Document | Used for | Read when |
| --- | --- | --- |
| [`PROJECT_BRIEF.md`](PROJECT_BRIEF.md) | Project context, game, modes, AI, backend, architecture, MoSCoW, NFRs, workflow | Always |
| [`course/CO3043-rubric.md`](course/CO3043-rubric.md) | Assignment, scoring, A01/A02 criteria | Always; before writing any A01 chapter |
| [`current-state.md`](current-state.md) | Branches, what is built on `dev` and `feature/ios-port`, gaps, technical risks | Always; update after a large merge |
| [`decisions.md`](decisions.md) | Decision log and open proposals | Always; add a row for every new decision |
| [`a01-plan.md`](a01-plan.md) | Chapter-by-chapter checklist for writing A01 | Writing the specification |
| [`a01/`](a01/outline.md) | The A01 document itself: outline and master ID table (`outline.md`), one file per chapter, survey tools in `a01/survey/`, raw evidence in `a01/evidence/`, task split in `a01/task-split.md`, test devices in `a01/test-devices.md` | Writing any A01 chapter (`/a01-chapter N`), splitting A01 work |
| [`deliverables/`](../../deliverables/README.md) | What is submitted: per assignment (`a01/`, later `a02/`) the LaTeX report and Beamer slides (`report/`, built from the chapter Markdown by `report/tools/build.mjs`), the shared images (`figures/`), the HTML mockups and prototype (`mockups/`) and the HTML presentation (`presentation/`); `site/` is the GitHub Pages root | Building, presenting or submitting A01/A02 |
| [`ai-features.md`](ai-features.md) | Bot AI (FSM, difficulty levels) and AI Coach specification | Working on bots or the AI Coach |
| [`game-design.md`](../game-design.md) | GDD 1.0: detailed Classic rules (`MatchMode.Classic` in code; older than the A01 spec) | Working on Classic rules, ships, power-ups |
| [`README_Install_And_Play.md`](../README_Install_And_Play.md) | Quick Match rules (`MatchMode.QuickMatch` in code), build steps, controls, known issues | Building, testing, Quick Match work |
| [`art-direction.md`](art-direction.md) | Pixel art, Unity sprite settings, UI, sound, asset licensing | Adding art, UI or sound |
| [`ai-usage-log.md`](ai-usage-log.md) | Declaration of AI tool use (required by the rubric) | After producing any significant part with AI |
| [`worklog/`](../worklog/README.md) | Team progress log: one entry per big piece of work, read by agents at session start | Starting a session; after finishing big work (`/handoff`) |
| [`course/CO3043-lecture-notes.md`](course/CO3043-lecture-notes.md) | Mobile App course theory (Chapters 1–2) | Writing A01 in the lecturer's terms |
| [`course/CO3045-game-knowledge.md`](course/CO3045-game-knowledge.md) | Game Programming course knowledge, **reference only, not graded** | Adding game-programming depth to A01 |
| [`maps/generate_astro_station.py`](../maps/generate_astro_station.py) | Script that generates the Astro Station map layout | Changing the map |

## Vietnamese Copies

[`vi/`](../vi/) holds Vietnamese translations of the same documents with the same file names (plus `vi/AGENTS.vi.md`, a translation of the root `AGENTS.md`, named so that no tool loads it as instructions). The English files in `docs/en/` are the ones agents follow. When you change an English document, update its Vietnamese copy in the same commit.

## Rules for Keeping These Documents Useful

- One topic per file; the file name must match its heading.
- Update `current-state.md` when a large branch is merged, and record the commit it was checked against.
- Every spec change after A01 is submitted gets a row in `decisions.md` with a reason.
- Write every document and report to the CO3043 rubric; CO3045 knowledge only adds depth inside CO3043 sections.

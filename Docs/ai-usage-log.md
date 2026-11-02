# AI Tool Usage Log

> The CO3043 rubric allows the use of AI tools but **requires declaring them**. Not declaring them, or not being able to explain the code, will be penalized under criterion 2.8 and in the individual coefficient.
> For every significant use of AI (code, documents, diagrams, assets), add one line. Newest at the top.
> Commits and PRs do not credit AI (`.claude/settings.json` turns that off), so this file is the only record of AI use. Keep it complete.
> Agents: when you produce a significant part, add the row yourself and leave "Checked and understood by" as `pending`. The member replaces `pending` with their name only after reviewing and understanding the work.

| Date | Member | Tool | Used for | File / section affected | Checked and understood by |
| --- | --- | --- | --- | --- | --- |
| 2026-10-31 | Hwng | Claude (Claude Code) | `/a01-chapter` skill: step-by-step instructions for agents writing each A01 chapter to the Excellent band | `.claude/skills/a01-chapter/SKILL.md`, `Docs/a01-plan.md`, `Docs/vi/a01-plan.md` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Recording the full-marks goal for A01 and A02 in the agent and project docs | `AGENTS.md`, `Docs/PROJECT_BRIEF.md`, `Docs/decisions.md`, `Docs/a01-plan.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Making CO3043 the only frame for documents and reports, and mapping CO3045 knowledge onto every CO3043 criterion (A01 and A02) | `AGENTS.md`, `Docs/PROJECT_BRIEF.md`, `Docs/README.md`, `Docs/a01-plan.md`, `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Correcting the AI requirement (a game must integrate AI; bots are enough) and moving the AI Coach and ML bot to future directions across the docs | `Docs/course/CO3043-rubric.md`, `Docs/PROJECT_BRIEF.md`, `Docs/ai-features.md`, `Docs/decisions.md`, `Docs/current-state.md`, `Docs/a01-plan.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Recording the CO3043 written brief (three idea options; AI required only for option 3), correcting the "AI is mandatory" wording, recording the CO3043-only decision | `Docs/course/CO3043-rubric.md`, `Docs/PROJECT_BRIEF.md`, `Docs/ai-features.md`, `Docs/decisions.md`, `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/` | pending |
| 2026-10-31 | Hwng | Claude (Claude Code) | Summarizing the CO3045 rubric, GDD template and Chapter 1/1* slides into the game knowledge notes | `Docs/course/CO3045-game-knowledge.md`, `Docs/vi/course/CO3045-game-knowledge.md` | pending |
| 2026-10-30 | Hwng | Claude (Claude Code) | Auditing the course knowledge files against the official CO3043 rubric and the Chapter 1–2 slides; adding all grade bands, the missed lecture points and "Gaps to Verify" sections | `Docs/course/`, `Docs/vi/course/` | pending |
| 2026-10-29 | Hwng | Claude (Claude Code) | Fixing misnamed `Docs/` files, rewriting the index and `current-state.md`, moving agent instructions to `AGENTS.md`, team worklog with SessionStart hook and `/handoff` skill, turning off AI attribution in commits/PRs | `AGENTS.md`, `CLAUDE.md`, `.claude/`, `Docs/README.md`, `Docs/current-state.md`, `Docs/worklog/`, `Docs/vi/` | Hwng |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `097be2a`) | Straight dash with three-dash stamina, new items Shockwave/Spread Shot/Black Hole, bigger mines, longer lasers | `Scripts/PowerUps`, `Scripts/Ships`, `Scripts/UI` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `25c2443`) | Mobile controls (DASH joystick, POWER aim, aim assist), dash stamina, hit/explosion effects, settings and UI polish | `Scripts/UI`, `Scripts/Ships`, `Scripts/Core`, `Scripts/Projectiles`, `Scripts/Effects` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `ca2b635`) | Start from the lobby scene, require internet on Android | `ProjectSettings` | pending |
| 2026-10-29 | Khoi Pham | Claude Opus 5.5 (commit `f9c04bf`) | Pixel UI, match modes (Deathmatch/Rounds), bot AI, mobile polish, Vietnamese language | `Scripts/UI`, `Scripts/Ships` (incl. `Bots/`), `Scripts/Core`, `Scripts/Networking`, `Scripts/Projectiles` | pending |
| 2026-10-27 | AndrewPham3101 | Claude Haiku 5.5 (commit `9895958`) | Merging `origin/feature/ios-port` into `feature/sound-effects` | `Audio`, `Scripts/UI`, `Scripts/Ships`, `Scripts/PowerUps`, `Scripts/Core` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `0f28687`) | Unity-generated settings updates | `ProjectSettings`, URP global settings | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `bba208e`) | Power-up guide, fix Enter re-pressing buttons | `Scripts/UI`, `Scripts/PowerUps` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `79caf71`) | Touch controls, ship skins, map items | `Scripts/Ships`, `Scripts/PowerUps`, `Scripts/Core`, `Scripts/UI`, `Scripts/Data` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `edf25f4`) | Astro Station arena with pixel-art decoration | `Scripts/Environment`, `Scenes`, `ProjectSettings`, `Docs` | pending |
| 2026-10-26 | Khoi Pham | Claude Sonnet 5.5 (commit `72c58a4`) | Connection-lost screen, player-left notice | `Scripts/UI` | pending |
| 2026-10-23 | Khoi Pham | Claude Sonnet 5.5 (commit `07cf8ec`) | Draft install and play guide with known issues | `Docs/README_Install_And_Play.md` | pending |
| 2026-10-23 | Khoi Pham | Claude Sonnet 5.5 (commit `e95decd`) | 120-second match timer, result screen, Play Again | `Scripts/UI`, `Scripts/Networking`, `Scripts/Core`, `Prefabs` | pending |
| 2026-10-23 | Khoi Pham | Claude Haiku 5.5 (commit `c868b90`) | Set ship max health to 3 | `Data` | pending |
| 2026-10-27 | Hwng | Claude | Reading the repo, summarizing the rubric, planning A01, drafting the `Docs/` document set for agents | `CLAUDE.md`, `Docs/*.md` | Hwng |

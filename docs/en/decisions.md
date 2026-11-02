# Decision Log

> Every important decision is recorded here with its date, reason and decider. After A01 is submitted, every change to the spec is also recorded here (the CO3043 rubric requires a change log with reasons).
> Newest at the top.

| Date | Decision | Reason | Decided by |
| --- | --- | --- | --- |
| 2026-11-02 | **The documents folder is `docs/` (lower case),** no longer `Docs/`; every path in the documents, skills and hook was changed. The worklog hook still reads `Docs/worklog/` on branches made before this | Team preference; Unity only fixes the names of `Assets`, `Packages` and `ProjectSettings`, so the documents folder can follow the common lower-case `docs/` | Hwng |
| 2026-11-02 | **A01 naming rules:** chapters `chN-<topic>.md` (same base name for `chapters/chN-<topic>.tex`), outline `outline.md`, appendices `app-<letter>-<topic>.tex`, figures `fig-<N>-<n>-<slug>` (slug from the caption), slide-only images `slide-<slug>`, team tasks `COL-/DRW-/WRT-/REP-nn`. Full table: "Naming" in `a01/latex/README.md` | Old task IDs A1–D6 read like Appendix A–D and A01/A02; numbered figure names did not say what they show; one rule per kind of file keeps references from breaking | Hwng |
| 2026-11-02 | **Ricochet is Should (O-10, FR-31):** in code a bullet is removed on its first contact; ricochet bullets (one bounce, `r = d − 2(d·n)n`) and Hard bots' one-bounce shots become a Should. Must acceptance criteria keep today's behaviour | Every Must must pass A02; ricochet changes game feel and needs playtesting, so it is built only if time allows | Hwng |
| 2026-11-02 | **Bot level per bot is Should (O-11, FR-32):** FR-22 (Must) is one level for every bot in the match, as in code (`Bots.Level`); choosing a level for each bot is a Should | Already works with one level; per-bot levels need room-data and UI changes, done later | Hwng |
| 2026-11-02 | **`feature/ios-port` merged into `dev`** through PR #1 (merge commit `f3f280d`); `dev` is now the mobile build, and `feature/ios-port` and `feature/android-core` take no new work | Every new branch starts from the build that runs on phones; A01 describes `dev` | Hwng |
| 2026-11-02 | **Docs layout:** English documents move to `docs/en/` (Vietnamese copies stay in `docs/vi/`); `docs/worklog/` and the original files `game-design.md`, `README_Install_And_Play.md`, `maps/` stay in `docs/` for now | One folder per language; the worklog is language-neutral and its path is used by the SessionStart hook | Hwng |
| 2026-11-02 | **Code names match the documents:** `MatchMode.Deathmatch` / `Rounds` renamed `MatchMode.QuickMatch` / `Classic` (values 0 and 1 kept, so network messages, lobby data and saved settings still work); related names such as `QuickMatchSeconds`, `ClassicHull`; the saved length key is now `Match.QuickMatchSeconds`, and the old `Match.DeathmatchSeconds` is still read when the new key is missing | Developers read the same names as the spec; no player loses a saved setting | Hwng |
| 2026-11-02 | **Minimum Android version: 8.0 (API 26)** (O-9). Player Settings change from API 25 to 26 | Matches NFR-08 as already written; Android 7.1 phones are very rare, and one minimum version is easier to test | Hwng |
| 2026-11-02 | **Identity (O-8):** backend anonymous sign-in stores the Unity Authentication player ID, so one device has one profile; linking an email is Could | Lobby/Relay already use the Unity player ID; no login screen is needed to play | Hwng |
| 2026-11-02 | **Classic scope (O-7):** Classic is what the code does (1 hull, pilot, 4 s recovery, scoring, sudden death, next map each round, 3 s countdown, 0.5 s spawn protection). The GDD ship/upgrade selection, Armor, spectating, nebulae, asteroids and host map pool are Could or Won't | Every Must must pass A02; these GDD features are not built | Hwng |
| 2026-11-02 | **Balance data (O-6):** bot, match-rule, dash and aim-assist numbers move into ScriptableObjects (`BotProfileSO`, `MatchRulesSO`, `DashStatsSO`) before A02; the bot parameters are those of `ai-features.md` plus `leadFactor` | `AGENTS.md` rule; tuning without code changes; rubric 2.2 | Hwng |
| 2026-11-02 | **Offline vs Bot (O-5):** Practice reuses the Match Settings panel (bot count, level, mode), and Unity Services start only when the online lobby opens | NFR-05 requires a full match in airplane mode | Hwng |
| 2026-11-02 | **Backend provider (O-4): Supabase** (Postgres, Auth, auto REST, Row Level Security) | Free tier, no server to host, anonymous auth built in | Hwng |
| 2026-11-02 | **Players per match (O-3):** up to 8 ships (players + bots), as in code (`LobbyManager.MAX_PLAYERS = 8`); NFR-01 is measured with 8 ships | Already works; no code change | Hwng |
| 2026-11-02 | **Power-ups (O-2):** the 7 power-ups in code (Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole) are Must; Mine and Clone are Won't (design change of commit `097be2a`) | Built in commit `097be2a`; the spec follows what is built | Hwng |
| 2026-11-02 | **Dash (O-1):** a straight 6-unit dash with 3 stamina charges replaces the ArcDash orbit (design change of commit `097be2a`; class and RPC names `ArcDash` kept) | Built by Khoi Pham in commit `097be2a`; the spec follows what is built. `TODO(team)`: Khoi adds the original design reason | Hwng |
| 2026-11-02 | **Bot AI: the code follows the spec.** The bot becomes an explicit FSM with the six states of `ai-features.md` (Roam, Chase, Attack, Evade, Collect, Reload); AI-01 and AI-02, including Evade, are **Must**. `BotBrain.Think()` (priority list, no Evade) must be rewritten before A02 | The FSM is the AI the lecturer grades and the team explains in the defense; a priority list without dodging is weaker game AI | Hwng |
| 2026-11-02 | **MoSCoW:** Quick Match, Classic and AI-03 (bots in LAN/Online rooms) are all **Must** | All three already run on `feature/ios-port`, so they can pass A02 acceptance | Hwng |
| 2026-11-02 | **Official mode names: Quick Match and Classic** (code: `MatchMode.Deathmatch`, `MatchMode.Rounds`). The UI labels `DEATHMATCH` / `ROUNDS` are renamed, and the lobby button `QUICK MATCH` (join any open room) gets another name (suggested `QUICK JOIN`) | Keep the names already used in every document | Hwng |
| 2026-11-02 | **A01 is written in English** | Matches the agent documents and the rubric terms; survey forms for respondents stay in Vietnamese | Hwng |
| 2026-10-31 | Goal: **full marks for the whole project**, A01 100/100 and A02 100/100 (extends the A01-only goal of 2026-10-27) | The team aims for the Excellent band on every CO3043 criterion | Hwng |
| 2026-10-31 | **AI requirement:** a game must integrate AI (lecturer's rule for both CO3043 and CO3045), and bots are enough. Bots (AI-01, AI-02, AI-03) are the AI scope now; AI Coach (AI-04) and the machine-learning bot (AI-05) are **future directions**, not built now | The written brief lists AI only under option 3, but the lecturer requires it for games; bots already exist in code, while the AI Coach needs an LLM, backend endpoint and API fees | Hwng (lecturer's requirement) |
| 2026-10-31 | Astro Clash is **not** the team's CO3045 project; it is used only for CO3043. The CO3045 rubric and GDD template stay reference material | Reconfirmed by Hwng after reading the CO3045 rubric | Hwng |
| 2026-10-27 | Have an **own backend** (Supabase proposed, provider not yet final) | Store profiles, match history, leaderboard; keep the LLM API key for the AI Coach; rubric 1.5 requires an ERD + API, 2.4 requires a real backend, 2.6 forbids exposing keys | Team (Hwng) |
| 2026-10-27 | **3 connection methods:** Offline vs Bot, LAN, Online via Unity Lobby + Relay; the host can add bots to LAN/Online rooms | Offline meets the no-network NFR; LAN already exists on `feature/ios-port`; Relay enables playing over the Internet with a room code | Team (Hwng) |
| 2026-10-27 | **2 rule sets:** Quick Match (`feature/ios-port` rules) and Classic (GDD rules on `dev`). Mode names are proposals | Keep the version that already runs on mobile and the in-depth design of the GDD | Team (Hwng) |
| 2026-10-27 | Graphics: **pixel art, indie style** | The team's visual identity | Team (Hwng) |
| 2026-10-27 | Goal for this phase: **A01 scores 100/100**, due around 2026-11-10 | New project | Hwng |
| 2026-10-27 | 2D game (the lecturer allows 2D or 3D) | The existing code is 2D | Lecturer |
| 2026-10-27 | Astro Clash **is submitted only for the CO3043 Mobile App course**; knowledge from the Game course is used only to impress | Confirmed by Hwng | Hwng |
| Before 2026-10 | Host-authoritative network model with Netcode for GameObjects | Original design in GDD 1.0 | Team |

## Proposals Awaiting Confirmation

| Proposal | Status |
| --- | --- |
| None open right now | — |

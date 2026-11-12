# Astro Clash — Project Brief (source of truth for people and AI agents)

> **Status:** Draft v0.1, 2026-10-27, awaiting team approval.
> **Proposed location:** `docs/en/PROJECT_BRIEF.md` in the repo, linked from `AGENTS.md` (which `CLAUDE.md` imports).
> **Rule:** Every agent reads this file BEFORE doing anything. If this file conflicts with other documents, this file wins; if it conflicts with a direct instruction from the user, the user wins and this file must be updated.

---

## 1. Project Context

| Item | Value |
| --- | --- |
| Course | **CO3043 Mobile App Development** (HCMUT). Only this course is submitted. |
| Assignment | Option 2 of the brief: **a mobile game**, which the lecturer requires to **integrate AI**; bots are enough (see `docs/en/course/CO3043-rubric.md`). |
| Team | 3 people. |
| Deliverables | **A01** = software specification document (50%), due around 2026-11-10. **A02** = product (50%), graded against A01. |
| Goal | **Full marks:** A01 100/100 and A02 100/100 (10/10 for the project). Every criterion aims at the Excellent band. |
| Rubric | `docs/en/course/CO3043-rubric.md` (summary in the repo); original PDF in project files `course/app-dev/`. |
| Game course (CO3045) | **Not a grading criterion.** Documents and reports follow CO3043 only, never the CO3045 GDD template or criteria. Game knowledge (game AI, FSM, game loop, physics math, netcode, playtesting) is added as depth inside the CO3043 sections of A01 and A02, after each CO3043 criterion is fully met. |

**Consequences for agents:**
- Every document must follow the CO3043 rubric (use cases, MoSCoW, measurable NFRs, architecture, sequence diagrams, ERD, API contract, mockups, traceability matrix).
- Everything marked **Must** in the spec will be graded in A02. Do not add a Must that the team is not sure it can finish.
- Every change to the spec after A01 is submitted must be recorded in the change log with a reason.
- Use of AI tools must be declared; each member must be able to explain their own code.

## 2. What the Game Is

**Astro Clash** is a 2D top-down space shooter PvP game for 2–8 ships per match (players and bots), running on Android (iOS is a secondary target).

Distinctive feature: **the ship has no movement buttons.** Each shot pushes the ship opposite to the bullet direction (recoil), so shooting, moving, dodging and managing ammo are one and the same decision. The second way to move is the **dash** (`ArcDash` in code): a straight burst of 6 units with 3 stamina charges that refill over time. It replaced the earlier orbit around a point (decided 2026-11-02).

**Design pillars:**
- Every shot is a commitment: an attack, it costs ammo, and it changes position.
- Movement through skill: recoil and ArcDash replace directional keys.
- Readable combat: a powerful attack can still be dodged if you predict and react well.
- Short matches, suited to playing on a phone.

**Graphic style:** pixel art, indie style (see section 9 and `art-direction.md`).

## 3. Game Modes

The game has **2 rule sets** and **3 connection methods**. These two axes are independent: every rule set works with every connection method.

### 3.1 Two Rule Sets

Official names (decided 2026-11-02): **Quick Match** and **Classic**. In code they are `MatchMode.QuickMatch` and `MatchMode.Classic`.

| | **Quick Match** (rules from `feature/ios-port`) | **Classic** (GDD rules) |
| --- | --- | --- |
| Health | 3 HP per ship | 1 Hull + Armor by upgrade |
| When a ship explodes | Respawns after ~3 seconds | Becomes a small pilot; if it survives 4 seconds the ship is rebuilt; if shot, it is removed from the round |
| Scoring | +1 kill when an opponent is destroyed | +1 when a pilot is killed; −1 for suicide; points never go negative |
| Ending | Ends after **120 seconds**; most kills wins; a tie is a draw | Multiple rounds; a round ends when 1 player is left; the first to reach **Target Score 5** wins; a tie goes to sudden death |
| Length | ~2 minutes | Several minutes |
| Code status | **Working** on `dev` | **Working** on `dev` (pilot, multi-round, sudden death); the GDD upgrade selection, Armor and spectating are not built (O-7) |

Detailed Classic rules: `docs/game-design.md` (GDD 1.0). Detailed Quick Match rules: `docs/README_Install_And_Play.md` and the code `MatchManager.cs`.

### 3.2 Three Connection Methods

| Method | Description | Needs network | Code status |
| --- | --- | --- | --- |
| **Offline vs Bot** | Play alone against 1–5 AI bots. No login, no network needed. | No | PRACTICE vs 3 bots on `dev`; not yet checked with the phone fully offline (O-5) |
| **LAN** | Same Wi-Fi; the host shows an IP, others enter it to join. | Local Wi-Fi | Done on `dev` |
| **Online (Lobby + Relay)** | The host creates a room with a code; players on any network enter the code to join, via Unity Lobby + Relay services. | Internet | Working on `dev` (`LobbyManager`, `RelayManager`) |

**Bots in a room:** in both LAN and Online, the host can **add bots to the room** to play together with people. Bots run on the host's device (host-authoritative).

## 4. AI Integration (required for a game; bots are enough)

| Code | Feature | AI type | Proposed MoSCoW |
| --- | --- | --- | --- |
| AI-01 | Opponent bot for Offline mode | Game AI: finite state machine (Roam, Chase, Attack, Evade, Collect, Reload), predictive aiming, uses recoil and ArcDash to move | Must |
| AI-02 | 3 difficulty levels (Easy, Normal, Hard) | Parameters: decision cycle, aim error, lead factor, delay between shots, engage range, dash chance (chapter 2, Table 2.28) | Must |
| AI-03 | Add bots to LAN/Online rooms | Bot runs on the host, syncs like a normal player | Must (decided 2026-11-02; already runs in code) |
| AI-04 | AI Coach after a match | The app sends match statistics to the backend; the backend calls an LLM; returns 3 pieces of advice. Without a network, pre-written advice is shown | Won't (this version; future direction) |
| AI-05 | Machine-learning bot (ML-Agents) | Reinforcement learning | Won't (this version) |

The bots (AI-01 to AI-03) meet the AI requirement. Deeper AI (AI-04 AI Coach, AI-05 machine-learning bot) is recorded as a **future direction** and is not built now.

Detailed specification (FSM, difficulty parameters, future AI Coach API): `ai-features.md`.

**Mandatory rule (if an LLM is added later):** the LLM API key lives only on the backend, never in the app or in the repo.

## 5. Own Backend

The team has chosen to **have its own backend**. Provider: **Supabase** (Postgres + Auth + Edge Functions), called via REST from Unity (decided 2026-11-02).

The backend is used for:
- **Accounts and profiles:** login (anonymous or email), display name, skins, settings.
- **Match history and statistics:** number of matches, kills, win rate per mode.
- **Leaderboard.**
- **AI Coach (future direction, not built now):** an endpoint that receives match statistics, calls the LLM, and returns advice.

Relay does **not** replace the backend: Relay only carries data during play; the backend stores data long-term.

**Offline-first:** Offline and LAN matches still work without Internet. Match results are saved locally and synced to the backend when the network is back.

## 6. Architecture (overview)

```
[Unity app on the phone]
   ├── Presentation: screens, HUD, touch controls
   ├── Domain: match rules (Quick Match / Classic), bot AI (FSM), scoring
   └── Data: local storage (PlayerPrefs, JSON), API client, network connection
        │
        ├── Netcode for GameObjects ── LAN (Unity Transport, direct IP)
        ├── Netcode for GameObjects ── Unity Lobby + Relay (Internet)
        └── HTTPS/REST ── Backend (Supabase) ── LLM (AI Coach, future)
```

- Network model: **host-authoritative** (the host device runs match logic and bots; clients send inputs).
- Engine: Unity 6000.3.26f1 (the version on `dev` since PR #1), URP 2D, Input System, Netcode for GameObjects 2.13.3.
- Mobile controls: aiming joystick on the left; FIRE, DASH and POWER buttons on the right; button positions are adjustable.

## 7. Scope (temporary MoSCoW, pending team confirmation in A01)

> The A01 proposal in `docs/en/a01/outline.md` (Table 4.1) is more detailed and supersedes this list where they differ.

**Must**
- An Android build that can be installed (APK), landscape screen, runs well on many screen sizes.
- Touch controls, recoil, straight dash with stamina.
- Quick Match and Classic modes (both Must, decided 2026-11-02).
- 3 connection methods: Offline vs Bot, LAN, Online via Lobby + Relay.
- Bot AI with 3 difficulty levels; adding bots to a room.
- Backend: login, profile, saving match history.
- Handling network loss (notification, return to menu, no crash).
- At least 1 map, at least 1 ship (Striker), all existing power-ups.

**Should**
- Leaderboard.
- Ship skins.

**Could**
- More maps, random maps between rounds.
- Sudden death, upgrades before a match.
- iOS running on a real device.

**Won't (this version)**
- The Twin, Spectre, Nova ships; Team mode; host migration; machine-learning bots.

## 8. Non-Functional Requirements (target values, to be re-measured on real devices)

| Code | Requirement |
| --- | --- |
| NFR-01 | ≥ 30 FPS stable (target 60) on a mid-range Android device with 4 GB RAM |
| NFR-02 | Startup to the menu ≤ 5 seconds |
| NFR-03 | APK ≤ 150 MB |
| NFR-04 | Works with network latency ≤ 150 ms; network loss is reported within ≤ 5 seconds |
| NFR-05 | Offline vs Bot runs completely without a network |
| NFR-06 | No secrets in the app or repo; all backend calls over HTTPS; tokens stored securely |
| NFR-07 | Permissions: Android only INTERNET; iOS adds Local Network, requested only when needed |
| NFR-08 | Android 8.0 (API 26) or later |
| NFR-09 | Touch buttons ≥ 48 dp; text contrast ≥ 4.5:1; player colors distinguishable for colorblind players |

## 9. Graphic Style and Sound

- **Pixel art, indie.** Texture Filter Mode = Point, no compression; use Pixel Perfect Camera; the same Pixels Per Unit for all assets.
- Fixed palette (16–32 colors); each player has their own color.
- Pixel font with an open license. Chiptune / 8-bit SFX.
- Downloaded assets must credit their author and license; AI-generated assets must be declared.

## 10. Working Process

- **Branches:** `dev` is the main working branch. Every new branch (`feat/*`, `fix/*`) is split from `dev` and merged back into `dev` through a PR. Merge `dev` into `main` only after testing on `dev`.
- **Agents must NOT** commit directly to `dev` or `main`, and must not push unless the user asks.
- **Small, frequent commits.** The rubric checks Git history; individual scores depend on Git contribution.
- **Do not hand-edit** `.unity`, `.prefab`, `.asset` files unless requested; instead, guide the user through the steps in the Unity Editor.
- Agents cannot run Unity: after every change, list the steps the user must test.

## 11. Document Map

Full table of contents and reading order: [`docs/en/README.md`](README.md). Summary:

| Document | Used for |
| --- | --- |
| `course/CO3043-rubric.md` | Assignment and grading criteria |
| `current-state.md` | Current code state, what is missing |
| `decisions.md` | Confirmed decisions, proposals awaiting confirmation, change log |
| `ai-features.md` | Bot AI and AI Coach specification |
| `game-design.md` | Detailed Classic mode rules (GDD 1.0) |
| `README_Install_And_Play.md` | Quick Match rules, build, controls |
| `art-direction.md` | Pixel art, UI, sound |
| `a01-plan.md` | Plan for writing A01 |
| `course/CO3043-lecture-notes.md` | Mobile App course theory |
| `course/CO3045-game-knowledge.md` | Game course knowledge (reference only) |
| `ai-usage-log.md` | AI usage declaration |

## 12. Open Questions

- The exact A01 due date.

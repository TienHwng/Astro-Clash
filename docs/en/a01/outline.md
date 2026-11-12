# A01 Outline and Master ID Table

> **Numbering note (2026-11-10):** the report was cut from 205 to 107 pages to focus on the CO3043 A01 criteria. Section, table and figure numbers in this file are those of the longer draft (commit `4ea1f41`), where the cut parts can still be read; the current numbers are in the chapters themselves.

> Chapter 0 of the A01 specification (CO3043). Built with `/a01-chapter 0` on 2026-11-02, checked against the code on `feature/ios-port` at commit `13f3ede`.
> Every later chapter (`/a01-chapter 1`–`7`) reads this file first and uses **only** the IDs defined here. A new item gets a new ID in this file in the same change; existing IDs are never renumbered.
> Goal: Excellent (90–100%) on each of 1.1–1.7 in `docs/en/course/CO3043-rubric.md`.

## 1. Document Settings

| Setting | Value |
| --- | --- |
| Language | **English** (decided 2026-11-02). Survey forms for respondents are in Vietnamese, with an English copy in the appendix. |
| Format | `TODO(team)`: ask the lecturer for file type, page limit, template and where to submit (see "Gaps to Verify" in the rubric file). Until then: one Markdown file per chapter in `docs/en/a01/`, converted by `deliverables/a01/report/tools/build.mjs` and assembled into one PDF by `deliverables/a01/report/main.tex` (the PDF is the assembled A01; no separate `A01-full.md`). |
| Mode names | **Quick Match** and **Classic** (decided 2026-11-02). In code they are `MatchMode.QuickMatch` and `MatchMode.Classic` (renamed from `Deathmatch` / `Rounds` on 2026-11-02). |
| Diagrams | PlantUML for the use case diagram; Mermaid for sequence, state, flow, ER and architecture diagrams. Source kept in the chapter file. |
| Numbering | Figures `Figure <chapter>.<n>`, tables `Table <chapter>.<n>`. |
| Code status words | **Built** = works on `dev` (merged from `feature/ios-port`); **Partial** = exists but differs from this spec; **Planned** = not in code yet. |

### ID Scheme

| Prefix | Item | Defined in | Rule |
| --- | --- | --- | --- |
| FR-xx | Functional requirement | Table 4.1 here; detailed in chapter 2 | One testable capability each |
| NFR-xx | Non-functional requirement | Table 4.2 here; detailed in chapter 3 | NFR-01–09 keep the numbers of `PROJECT_BRIEF.md` |
| UC-xx | Use case | Table 4.3 here; specified in chapter 2 | |
| US-xx | User story | Chapter 2 | **US-nn tells the story of FR-nn** (same number), so no separate table is needed |
| AC-xx.y | Acceptance criterion | Chapter 2 | Criterion y of US-xx, Given/When/Then |
| SCR-xx | Screen | Table 4.4 here; specified in chapter 6 | |
| CMP-xx | Architecture component | Table 4.5 here; detailed in chapter 4 | Tied to a real folder/class, or marked Planned |
| API-xx | Interface | Table 4.6 here; detailed in chapter 5 | API-01–19 backend REST; API-20+ in-game network messages (internal API) |
| SD-x / ST-x | Sequence / state diagram | Chapter 4 | |
| AI-xx | AI feature | `docs/en/ai-features.md` | Mapped to FR-21–23; AI-04 and AI-05 are future directions |
| TC-xx | Test case | A02 test report | Each AC maps to at least one TC |

## 2. Decisions This Outline Relies On

Settled with Hwng on 2026-11-02 and recorded in `docs/en/decisions.md`:

1. A01 is written in English.
2. Official mode names: Quick Match and Classic. The UI labels `DEATHMATCH` / `ROUNDS` must be renamed, and the lobby button `QUICK MATCH` (join any open room) must get another name, suggested `QUICK JOIN`.
3. Classic and AI-03 (bots in LAN/Online rooms) are **Must**. Both already run in code.
4. Bot AI: **the code follows the spec.** The bot becomes an explicit finite state machine with the six states of `ai-features.md` (Roam, Chase, Attack, Evade, Collect, Reload), and Evade (predicting incoming bullets) is Must. `BotBrain.Think()` must be rewritten before A02.

5. Open items O-1–O-8 below are **decided as suggested**, and O-9 is decided as **Android 8.0 (API 26)** (Hwng, 2026-11-02; rows in `docs/en/decisions.md`).

## 3. Docs-vs-Code Items (decided 2026-11-02; O-13–O-15 on 2026-11-03; O-16–O-17 on 2026-11-08, built in A02)

Kept for the record: each conflict found while building this outline and how it was settled. The "Decision" column is final; chapters follow it.

| # | Conflict or open proposal | Evidence | Decision | Needed by |
| --- | --- | --- | --- | --- |
| O-1 | Dash: the documents describe ArcDash as an orbit around a point; the code does a straight 6-unit burst with 3 stamina charges (commit `097be2a`) | `ShipArcDash.cs`; `PROJECT_BRIEF.md` §2, `game-design.md` §3.3 | **Spec follows the code** (straight dash), logged in `decisions.md` as a design change | Ch2 |
| O-2 | Power-ups: GDD lists Shield, Repair, Mine, Laser, Missile, Clone; the code spawns Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole (Mine and Clone no longer spawn) | `ItemSystem.cs`; `game-design.md` §8 | **Spec follows the code**: 7 power-ups are Must; Mine and Clone are Won't | Ch2 |
| O-3 | Players per match: documents say 2–6 with bots taking slots; code allows up to 8 (`LobbyManager.MAX_PLAYERS = 8`, `Bots.MaxBots = 7`) | `LobbyManager.cs`, `Bots.cs` | **Limit 8 ships (players + bots)** as in code, and NFR-01 is measured with 8 ships | Ch2, Ch3 |
| O-4 | Backend provider (needed for real backend integration, rubric 2.4) | `decisions.md` proposals | **Supabase** (Postgres + Auth + auto REST + Row Level Security; free tier; no server to host) | Ch4, Ch5 |
| O-5 | Offline vs Bot: PRACTICE always plays 3 bots at the saved level, and `NetworkBootstrap` signs in to Unity Services at startup, so offline play is not verified | `LobbyScreen.HostPractice`, `NetworkBootstrap.cs` | Practice reuses the Match Settings panel (bot count 1–7, level, mode); Unity Services start only when the player opens the online lobby | Ch2, Ch3 |
| O-6 | Balance numbers are hard-coded (`BotProfile`, `MatchRules`, dash stamina, aim assist), while `AGENTS.md` requires ScriptableObjects; `ai-features.md` AI-02 parameters differ from the `BotProfile` fields | `Bots.cs`, `MatchRules.cs`, `ShipArcDash.cs`, `ShipInputHandler.cs` | Spec names the ScriptableObjects (`BotProfileSO`, `MatchRulesSO`, `DashStatsSO`) and the parameters of `ai-features.md` plus `leadFactor`; code moves the numbers before A02 | Ch4, Ch5 |
| O-7 | Classic in the GDD has features not in code: 30-second ship/upgrade selection, Armor, spectating, nebulae, asteroids, host-selected map pool | `game-design.md` §2, §4, §7, §9 | **Classic = what the code does** (1 hull, pilot, 4 s recovery, scoring, sudden death, next map each round, 3 s countdown, 0.5 s spawn protection). The rest is Could or Won't | Ch2 |
| O-8 | Identity: Unity Authentication (anonymous) already gives a player ID for Lobby/Relay; the backend needs its own user | `NetworkBootstrap.cs` | Backend anonymous sign-in stores the Unity player ID as a column, so one device = one profile; email link is Could | Ch4, Ch5 |
| O-10 | Ricochet: `ai-features.md` and this outline described Hard bots firing via one bounce, but in code every bullet is removed on its first contact (`ProjectileBase.HandleHit`) | `ProjectileBase.cs` | **Should** (FR-31): Must criteria keep today's behaviour; ricochet bullets and Hard one-bounce shots are built only if time allows (Hwng, 2026-11-02) | Ch2 |
| O-11 | Bot level per bot: `ai-features.md` AI-03 said the host picks a level for each bot; code uses one level for all bots (`Bots.Level`) | `Bots.cs`, `LobbyManager.cs` | **Should** (FR-32); FR-22 (Must) is one level per match (Hwng, 2026-11-02) | Ch2 |
| O-12 | Connection-loss time: NFR-04 and FR-24 require ≤ 5 s, but Unity Transport's disconnect timeout is 30 000 ms in every scene, so a silent Wi-Fi drop shows the panel only after 30 s | `m_DisconnectTimeoutMS: 30000` in the scenes | Set the timeout to 5 000 ms (in the Editor on the `UnityTransport` component, or from code before connecting) before A02; FR-24 is Partial until then | Ch2, Ch3 |
| O-9 | Minimum Android version: `PROJECT_BRIEF.md` NFR-08 says Android 8.0 (API 26); Player Settings use `AndroidMinSdkVersion: 25` (Android 7.1) | `ProjectSettings/ProjectSettings.asset` | **Android 8.0 (API 26)**: Player Settings change from 25 to 26 (the suggested API 25 was not chosen); the test plan includes one Android 8.x device or emulator | Ch3 |
| O-13 | Loading scene: `LoadingSceneControl` (added 2026-01-21) shows a timed 3 s progress bar, then loads `GameScene`, which is disabled in Build Settings; a merge on 2026-01-23 removed the only call to it, so Practice, LAN and Online load the map directly behind the `LobbyScreen` launch overlay, which already shows a tip | `LoadingSceneControl.cs`, `GameSessionManager.cs`, `EditorBuildSettings` | **Remove** `LoadingScene` and `LoadingSceneControl`; the launch overlay is SCR-09 (Hwng, 2026-11-03; done in the Editor the same day) | Ch2, Ch4 |
| O-14 | Deleting the profile: chapter 3 Table 3.9 (Data safety) promised that a player can delete their data, but no endpoint or FR did it | Chapter 3 section 3.6.2 | **Keep the promise**: new FR-33 (Must) DELETE ONLINE DATA in Settings, endpoint API-09 (Hwng, 2026-11-03) | Ch2, Ch3, Ch5 |
| O-15 | Match ID: SD-4 had each phone generate its own match ID, so one match of 4 players became 4 unrelated matches on the backend | Chapter 4 SD-4; chapter 5 ERD | **The host generates one UUID per match** and sends it in `MatchState` (API-20); each phone still uploads only its own result, keyed by (match ID, player) (Hwng, 2026-11-03) | Ch4, Ch5 |
| O-16 | Touch targets: NFR-09 promises ≥ 48 dp, but at the 360 dp design floor (3 reference units per dp) menu buttons are 64–110 units = 21–37 dp tall, DASH/POWER at 80% size 45 dp, captions 24–28 units ≈ 10 sp | `PixelUI.Button` callers, `MobileControls`, chapter 6 Table 6.35 | **Decided 2026-11-08, built in A02:** keep 48 dp / 12 sp; hit area ≥ 144 units via raycast padding, visible frame ≥ 112, centre pitch ≥ 144, captions ≥ 30, PixelFont ≥ p 4 | Ch3, Ch6 |
| O-17 | Ship tints: blue and purple ships differ by CIEDE2000 2.7 under deuteranopia (3.8 protanopia), green–teal 5.4 under tritanopia; NFR-09 says "8 player colours" but there are 6 skins | `ShipSkins.Tints`, `Ships.png`, chapter 6 Table 6.36 | **Decided 2026-11-08, built in A02:** recolour 4 sprites to red, yellow, green, pink, blue, grey (min 12.0 under all simulations); NFR-09 reworded to "the 6 ship tints, with the pilot name on every ship" | Ch3, Ch6 |

## 4. Master ID Tables

### Table 4.1 — Functional Requirements

MoSCoW was checked against the code and confirmed in chapter 2 (29 Must, 3 Should, 1 Could; FR-33 added with chapter 5); Must items marked Partial or Planned are work the team commits to before A02 (section 7).

| ID | Requirement (short) | MoSCoW | Code status | UC | SCR | CMP | API |
| --- | --- | --- | --- | --- | --- | --- | --- |
| FR-01 | Set a pilot name (1–20 letters, digits, space, `. - _`), saved on the device; a random name on first launch | Must | Built (`PlayerProfile`) | UC-01 | SCR-01, SCR-02 | CMP-02, CMP-03, CMP-17 | API-03 |
| FR-02 | Choose a ship skin, shown to every player in the match | Must | Built (`ShipSkinMenu`, `ShipSkins`) | UC-01 | SCR-07 | CMP-02, CMP-17, CMP-21 | API-03, API-27 |
| FR-03 | Sign in anonymously to the backend and sync the profile (name, skin); the game stays playable when sign-in fails | Must | Planned | UC-01 | SCR-01 | CMP-22, CMP-25 | API-01, API-02, API-03, API-10 |
| FR-04 | Play Offline vs Bot without any network, choosing bot count, level and mode | Must | Partial (O-5) | UC-02 | SCR-01, SCR-05, SCR-09 | CMP-03, CMP-15, CMP-19 | — |
| FR-05 | Host a LAN room on the Wi-Fi (port 7777) that others find; the room lists who joined and the host starts the match for everyone | Must | Built (`LobbyScreen.HostLan`, `LanRoom`, `LanDiscovery`) | UC-03 | SCR-06, SCR-19 | CMP-03, CMP-19 | API-30, API-31 |
| FR-06 | Join a LAN room from the list found on the same Wi-Fi with one tap; by address as a fallback (network part filled in, last address remembered) | Must | Built (`LobbyScreen.JoinLan`, `LanDiscovery`) | UC-04 | SCR-06, SCR-19 | CMP-03, CMP-19 | API-30, API-31 |
| FR-07 | Create an online room (name, max players, public/private) that gets a room code | Must | Built (`LobbyManager.CreateLobby`) | UC-05 | SCR-02, SCR-03, SCR-04 | CMP-03, CMP-20, CMP-24 | API-28 |
| FR-08 | Browse public rooms, filter by mode, refresh the list | Must | Built | UC-06 | SCR-02 | CMP-03, CMP-20, CMP-24 | API-28 |
| FR-09 | Join a room by code, from the list, or with Quick Join (any open room) | Must | Built | UC-06 | SCR-02, SCR-04 | CMP-03, CMP-20, CMP-24 | API-28 |
| FR-10 | Host configures the match: mode, Quick Match length (30/60/90/120 s), map, bot count and level; kicks players and removes bots | Must | Built (`MatchSettingsPanel`, `MapSelectMenu`) | UC-07 | SCR-04, SCR-05, SCR-06, SCR-08, SCR-19 | CMP-02, CMP-03, CMP-08, CMP-16, CMP-20, CMP-24 | API-28 |
| FR-11 | Host starts the match; every device loads the same map behind the launch screen (online) or with a fade from the LAN room | Must | Built (`GameSessionManager`, `LobbyScreen.ShowLaunch`, `LanRoom.StartMatch`) | UC-07 | SCR-04, SCR-09, SCR-19 | CMP-16, CMP-19, CMP-20, CMP-24 | API-20, API-28 |
| FR-12 | Aim with the joystick and fire; each shot pushes the ship backwards (recoil); ammo is limited and reloads | Must | Built (`ShipCombat`, `ShipMovement`) | UC-08 | SCR-10 | CMP-05, CMP-07, CMP-11, CMP-14, CMP-21 | API-24, API-27, API-29 |
| FR-13 | Dash in a straight line with 3 stamina charges that refill over time; a dash stops at walls | Must | Built (`ShipArcDash`; O-1) | UC-08 | SCR-10 | CMP-05, CMP-07, CMP-11 | API-25 |
| FR-14 | Collect power-ups on the map and use them with the POWER button, aiming those that need a direction | Must | Built (`ItemSystem`; O-2) | UC-08 | SCR-10, SCR-16 | CMP-05, CMP-07, CMP-13 | API-22, API-26, API-27, API-29 |
| FR-15 | Quick Match rules: 3 HP, respawn after 3 s, +1 per kill, most kills when time runs out wins, equal kills is a draw | Must | Built (`MatchManager`, `MatchRules`) | UC-09 | SCR-10, SCR-12 | CMP-04, CMP-08, CMP-12 | API-20, API-21, API-27, API-29 |
| FR-16 | Classic rules: 1 hull, a destroyed ship ejects a pilot that rebuilds after 4 s, +1 per pilot kill, −1 per suicide (never below 0), last pilot standing ends the round, first to 5 wins, sudden death for ties, next map each round | Must | Built (O-7) | UC-10 | SCR-10, SCR-12 | CMP-04, CMP-08, CMP-12, CMP-16 | API-20, API-21, API-27, API-29 |
| FR-17 | Each match/round starts with a 3 s countdown (aim only) and 0.5 s of spawn protection | Must | Built (`MatchManager.CountdownSeconds`, `Health.SpawnProtectionSeconds`) | UC-09, UC-10 | SCR-10 | CMP-04, CMP-08, CMP-12 | API-20 |
| FR-18 | Result screen: winner/draw, every player's score, and the local player's kills, deaths, accuracy, favourite item and title | Must | Built (`MatchHud`, `MatchStats`) | UC-11 | SCR-12 | CMP-04, CMP-10 | API-20 |
| FR-19 | Rematch: on the result screen non-host players press READY, everyone sees how many are ready, and the host starts the next match | Must | Built (`RematchVotes`) | UC-11 | SCR-12 | CMP-04, CMP-09 | API-23 |
| FR-20 | Pause menu (the match keeps running when other humans are present, freezes when the player is the only human) and leave the match at any time | Must | Built (`GameMenu`) | UC-12 | SCR-11 | CMP-02, CMP-19 | — |
| FR-21 | AI-01: bot opponent driven by a 6-state FSM (Roam, Chase, Attack, Evade, Collect, Reload), using only what a player can see and the same server calls as a player | Must | Partial (decision 4) | UC-18, UC-02 | SCR-10 | CMP-11, CMP-15 | API-24, API-25, API-26 |
| FR-22 | AI-02: three bot levels (Easy, Normal, Hard) set by ScriptableObject parameters; one level for every bot in the match | Must | Partial (O-6) | UC-18, UC-07, UC-02 | SCR-05 | CMP-15, CMP-18 | API-28 |
| FR-23 | AI-03: the host adds bots to LAN and Online rooms; bots run on the host and sync like players | Must | Built (`LobbyManager`, `Bots.SavedLanCount`) | UC-07 | SCR-04, SCR-05, SCR-06, SCR-19 | CMP-15, CMP-20 | API-28 |
| FR-24 | Detect a lost connection within 5 s, show the connection-lost panel and return to the menu without a crash; announce players who leave | Must | Partial (`MatchHud.UpdateConnectionLost`, `NetworkManagerGuard`; transport disconnect timeout is 30 s, O-12) | UC-13 | SCR-13 | CMP-04, CMP-19 | — |
| FR-25 | Save every finished match locally and upload it to the backend when online (offline-first queue, no duplicates) | Must | Planned | UC-14 | SCR-12, SCR-17 | CMP-08, CMP-10, CMP-22, CMP-23, CMP-25 | API-04, API-20 |
| FR-26 | View one's own match history and totals (matches, wins, kills per mode) | Must | Planned | UC-14 | SCR-17 | CMP-22, CMP-23, CMP-25 | API-05, API-11 |
| FR-27 | View a leaderboard per mode | Should | Planned | UC-15 | SCR-18 | CMP-22, CMP-25 | API-06 |
| FR-28 | Settings saved on the device: language (EN/VI), master/music/SFX volume, frame-rate cap (30/60/120), vibration, button size (80–130%), left-handed layout, aim assist | Must | Built (`GameSettings`, `SettingsPanel`) | UC-16 | SCR-14 | CMP-02, CMP-05, CMP-06, CMP-07, CMP-17 | — |
| FR-29 | Learn the game: tutorial pages, on-screen control hints, power-up guide | Must | Built (`TutorialPanel`, `ControlHintOverlay`, `PowerUpGuideMenu`) | UC-17 | SCR-15, SCR-16 | CMP-02, CMP-05 | — |
| FR-30 | Link the anonymous profile to an email account to keep it on another device | Could | Planned | UC-01 | SCR-14 | CMP-22, CMP-25 | API-07 |
| FR-31 | Bullets bounce once off walls (`r = d − 2(d·n)n`) and Hard bots plan one-bounce shots (O-10) | Should | Planned | UC-08, UC-18 | SCR-10 | CMP-14, CMP-15 | API-24 |
| FR-32 | The host sets a different level for each bot in a room (O-11) | Should | Planned | UC-07 | SCR-04, SCR-05 | CMP-03, CMP-15, CMP-20 | API-28 |
| FR-33 | Delete one's online data (anonymous account, profile, uploaded results) from Settings after a confirmation; the match history on the phone is erased with it (O-14) | Must | Planned | UC-01 | SCR-14 | CMP-02, CMP-22, CMP-23, CMP-25 | API-09 |

**Won't (this version), listed in the MoSCoW table of chapter 2 without an FR:** AI-04 AI Coach (future direction), AI-05 machine-learning bot (future direction), The Twin / Spectre / Nova ships, Team mode, spectator mode, host migration, lobby upgrade system and Armor, Mine and Clone power-ups, nebulae, asteroids and breakable blocks. **Could:** iOS on a real device, email link (FR-30), Classic map pool chosen by the host, more maps.

### Table 4.2 — Non-Functional Requirements

Thresholds are targets; chapter 3 adds the test device, tool and procedure for each. Measured values are an A02 result, not an A01 claim. Where an outside standard sets the bar, the threshold cites it: Android vitals (startup, crash and ANR rates), the Google Play target API rule, WCAG 2.2, OWASP MASVS v2.1. Chapter 3 groups the NFRs by the nine product quality characteristics of ISO/IEC 25010:2023 to show that every one is covered or deliberately left out.

| ID | Category | Requirement (metric and threshold) | How it is measured | Applies to |
| --- | --- | --- | --- | --- |
| NFR-01 | Performance | ≥ 30 FPS 1% low and ≥ 55 FPS average with 8 ships on a mid-range Android phone (4 GB RAM); frame budget 16.6 ms at 60 FPS | Unity Profiler / Android GPU Inspector over a 2-minute match | FR-12–FR-17, FR-21, FR-23 |
| NFR-02 | Performance | Cold start: first frame (TTID) < 5 s, the limit Android vitals flags as excessive, and the title screen usable ≤ 4 s | `adb shell am start -S -W` (TotalTime) for TTID, screen recording for the title screen; median of 5 runs | All |
| NFR-03 | Size | APK ≤ 150 MB | Build report | All |
| NFR-04 | Network | Playable at RTT ≤ 150 ms; a lost connection is shown within ≤ 5 s | Android network-shaping (developer options or Clumsy on the host PC); stopwatch | FR-05–FR-11, FR-19, FR-24 |
| NFR-05 | Offline | Offline vs Bot starts and finishes a match in airplane mode | Manual test in airplane mode | FR-04, FR-21, FR-22 |
| NFR-06 | Security | No secrets in the app or repo; every backend call over HTTPS; the session token is stored only in device storage, never logged (OWASP MASVS-STORAGE, MASVS-NETWORK) | Secret scan of the repo; proxy check of traffic; code review | FR-03, FR-07–FR-11, FR-25–FR-27, FR-30, FR-33 |
| NFR-07 | Permissions | Android declares only normal (install-time) permissions: INTERNET, VIBRATE and the network-state permission Unity adds, no runtime permission; iOS asks for Local Network only when LAN is first used | `aapt dump permissions`; iOS Info.plist | FR-05, FR-06, FR-28 |
| NFR-08 | Platform | Runs on Android 8.0 (API 26) or later and targets Android 16 (API 36), which Google Play requires of new apps and updates since 2026-08-31; ARM64; iOS (Could) minimum 15.0; landscape (Player Settings set to minimum 26 and target 36 on 2026-11-04) | Player Settings; merged manifest (`minSdkVersion`, `targetSdkVersion`); install on the oldest test device | All |
| NFR-09 | Accessibility | Touch targets ≥ 48 dp, text contrast ≥ 4.5:1 (WCAG 2.2 SC 1.4.3), icons, HUD, joysticks and button borders ≥ 3:1 against their background (SC 1.4.11), 6+ player colours distinguishable with deuteranopia/protanopia | Contrast checker on the design tokens and mockups; colour-blind simulator | SCR-01–SCR-19; FR-12, FR-28 |
| NFR-10 | Battery | ≤ 8% battery per 15 minutes of play at the 60 FPS cap; a 30 FPS option exists | Android battery stats over 15 minutes, brightness fixed at 50% | FR-12–FR-17, FR-28 |
| NFR-11 | Screens | Every screen usable from 16:9 to 21:9 and on 4:3 tablets, inside the notch safe area, with no clipped text | Device Simulator presets + 2 real phones | SCR-01–SCR-19 |
| NFR-12 | Network data | Online play uses ≤ 3 MB per client for a 2-minute Quick Match | Android data usage per app | FR-07–FR-11 |
| NFR-13 | Responsiveness | Backend calls p95 ≤ 800 ms, timeout 10 s, never block a menu or a match; every wait shows a loading state within 100 ms | Request timing logs; screen recording | FR-03, FR-25–FR-27, FR-30, FR-33 |
| NFR-14 | Offline-first sync | Queued results upload within 30 s after the network returns; a retried upload never creates a duplicate | Toggle airplane mode; check backend rows | FR-25 |
| NFR-15 | Localization | 100% of menu text available in English and Vietnamese | String audit of `Loc.cs` | FR-18, FR-28, FR-29 |
| NFR-16 | Privacy | Only the pilot name, an anonymous ID, skin and match statistics are stored; no personal data, contacts or location (OWASP MASVS-PRIVACY) | Data dictionary review | FR-01–FR-03, FR-25–FR-27, FR-30, FR-33 |
| NFR-17 | Reliability | 10 matches in a row without a crash or ANR, and memory grows ≤ 50 MB from match 1 to match 10; release target below the Android vitals bad-behaviour thresholds (user-perceived crash rate 1.09%, ANR rate 0.47%) | Unity Memory Profiler; `adb logcat` for crashes and ANRs | All |
| NFR-18 | Input latency | Touch-to-shot on screen ≤ 100 ms on the host; ≤ RTT + 100 ms on a client | 240 FPS slow-motion video | FR-12–FR-14 |
| NFR-19 | Store compliance | Every data type the app sends off the device (Unity Authentication, Lobby and Relay identifiers; backend profile and match data) is listed in a Google Play Data safety table with its purpose, and nothing outside the table leaves the device | Compare the table with Unity's data safety pages for each service in use and a proxy capture of one session | FR-03, FR-05–FR-11, FR-25–FR-27, FR-30, FR-33 |
| NFR-20 | Maintainability | 100% of the balance values of chapter 2 section 2.8 read from ScriptableObjects; every AC marked "unit test" has a passing EditMode test (added in chapter 3, 2026-11-03) | Code review; Unity Test Runner | FR-12, FR-13, FR-15, FR-16, FR-21, FR-22, FR-31, FR-32 |
| NFR-21 | Safety | No effect flashes more than 3 times per second over more than a quarter of the screen (WCAG 2.2 SC 2.3.1) (added in chapter 3) | Frame-by-frame review of a 60 FPS recording | FR-12, FR-14 |
| NFR-22 | Interruptions | A client back from the background within 3 s stays in the match; later, it reaches the lobby without a crash; a host away > 5 s ends the match for clients within 5 s; Offline vs Bot resumes (added in chapter 3) | Stopwatch and screen recording | FR-04, FR-20, FR-24 |

### Table 4.3 — Use Cases

Actors: **Player** (primary), **Host** (a Player who owns the room; generalizes Player), **AI Bot** (system actor run by the host), **Unity Lobby/Relay** (external service), **Backend** (external service), **LLM** (future, AI-04 only).

| ID | Use case | Primary actor | Secondary actors | FR |
| --- | --- | --- | --- | --- |
| UC-01 | Set up the pilot profile | Player | Backend | FR-01, FR-02, FR-03, FR-30, FR-33 |
| UC-02 | Play Offline vs Bot | Player | AI Bot | FR-04, FR-21, FR-22 |
| UC-03 | Host a LAN match | Host | — | FR-05 |
| UC-04 | Join a LAN match | Player | — | FR-06 |
| UC-05 | Create an online room | Host | Unity Lobby/Relay | FR-07 |
| UC-06 | Find and join an online room | Player | Unity Lobby/Relay | FR-08, FR-09 |
| UC-07 | Configure and start the match | Host | Unity Lobby/Relay, AI Bot | FR-10, FR-11, FR-22, FR-23, FR-32 |
| UC-08 | Control the ship | Player | — | FR-12, FR-13, FR-14, FR-31 |
| UC-09 | Play a Quick Match | Player | AI Bot | FR-15, FR-17 |
| UC-10 | Play a Classic match | Player | AI Bot | FR-16, FR-17 |
| UC-11 | View results and vote for a rematch | Player | — | FR-18, FR-19 |
| UC-12 | Pause or leave a match | Player | — | FR-20 |
| UC-13 | Recover from a lost connection | Player | — | FR-24 |
| UC-14 | Sync and view match history | Player | Backend | FR-25, FR-26 |
| UC-15 | View the leaderboard | Player | Backend | FR-27 |
| UC-16 | Change settings | Player | — | FR-28 |
| UC-17 | Learn the controls | Player | — | FR-29 |
| UC-18 | Bot plays a match | AI Bot | — | FR-21, FR-22, FR-31 |

Relationships for the diagram (Figure 2.1): Host generalizes Player; UC-09 and UC-10 `<<include>>` UC-08; UC-02 `<<include>>` UC-07 (Practice uses the same Match Settings panel); UC-13 `<<extend>>` UC-09/UC-10; UC-14 `<<extend>>` UC-11 (upload after a match). Adding bots is a step of UC-07, not a separate use case.

### Table 4.4 — Screens

| ID | Screen | Code | Status | FR |
| --- | --- | --- | --- | --- |
| SCR-01 | Title screen (with first-launch name prompt) | `UI/Menu/MainMenu.cs` | Built | FR-01, FR-03, FR-04 |
| SCR-02 | Lobby: room list | `UI/Lobby/LobbyScreen.cs` (Browse view) | Built | FR-01, FR-07, FR-08, FR-09 |
| SCR-03 | Create room dialog | `LobbyScreen.BuildCreateDialog` | Built | FR-07 |
| SCR-04 | Room (waiting room) | `LobbyScreen.ShowRoom` | Built | FR-07, FR-09, FR-10, FR-11, FR-23, FR-32 |
| SCR-05 | Match settings panel | `UI/Menu/MatchSettingsPanel.cs` | Built | FR-04, FR-10, FR-22, FR-23, FR-32 |
| SCR-06 | LAN play dialog (rooms found on this Wi-Fi, HOST A ROOM, join by address) | `LobbyScreen.BuildLanDialog` | Built | FR-05, FR-06, FR-10, FR-23 |
| SCR-07 | Ship skin picker | `UI/Menu/ShipSkinMenu.cs` | Built | FR-02 |
| SCR-08 | Map picker | `UI/Menu/MapSelectMenu.cs` | Built | FR-10 |
| SCR-09 | Launch screen (overlay with a gameplay tip while the map loads) | `LobbyScreen.BuildLaunchOverlay`, `ShowLaunch` | Built | FR-04, FR-11 |
| SCR-10 | Match HUD and touch controls | `UI/Match/MatchHud.cs`, `PlayerStatusHud.cs`, `UI/Mobile/MobileControls.cs` | Built | FR-12–FR-17, FR-21, FR-31 |
| SCR-11 | Pause menu | `UI/Menu/GameMenu.cs` | Built | FR-20 |
| SCR-12 | Result screen | `MatchHud` (ResultWindow) | Built | FR-15, FR-16, FR-18, FR-19, FR-25 |
| SCR-13 | Connection-lost panel | `MatchHud` (ConnectionLostPanel) | Built | FR-24 |
| SCR-14 | Settings | `UI/Menu/SettingsPanel.cs` | Built (DELETE ONLINE DATA Planned) | FR-28, FR-30, FR-33 |
| SCR-15 | Tutorial and control hints | `UI/Menu/TutorialPanel.cs`, `UI/Mobile/ControlHintOverlay.cs` | Built | FR-29 |
| SCR-16 | Power-up guide | `UI/Menu/PowerUpGuideMenu.cs` | Built | FR-14, FR-29 |
| SCR-17 | Match history | — | Planned | FR-25, FR-26 |
| SCR-18 | Leaderboard | — | Planned (Should) | FR-27 |
| SCR-19 | LAN room (waiting room: players, bots, match settings, START, LEAVE; added 2026-11-04) | `UI/Lobby/LanRoom.cs` | Built | FR-05, FR-06, FR-10, FR-11, FR-23 |

### Table 4.5 — Architecture Components

Paths are under `Assets/_Project/Scripts/`.

| ID | Component | Layer | Code location | Status |
| --- | --- | --- | --- | --- |
| CMP-01 | Pixel UI kit (drawing, font, buttons, windows) | Presentation | `UI/Common/PixelUI.cs`, `PixelFont.cs`, `ScreenFx.cs` (and the other helpers in `UI/Common/`) | Built |
| CMP-02 | Menu screens | Presentation | `UI/Menu/*` | Built |
| CMP-03 | Lobby UI | Presentation | `UI/Lobby/*` (`LobbyScreen`, `LanRoom`, `LanDiscovery`), `UI/Common/CopyOnTap.cs` | Built |
| CMP-04 | Match HUD, result and connection-lost panels | Presentation | `UI/Match/*` | Built |
| CMP-05 | Touch controls and hints | Presentation | `UI/Mobile/*` | Built |
| CMP-06 | Localization | Presentation | `UI/Common/Loc.cs` | Built |
| CMP-07 | Game feel (effects, haptics, sound, camera) | Presentation | `Effects/*`, `Camera/CameraHandler.cs`, `Ships/ShipBase/ShipFx.cs` and the ship visuals beside it, `Core/Haptics.cs`, `Assets/_Project/Audio/AudioManager.cs` | Built |
| CMP-08 | Match manager and rules | Domain | `Core/Match/MatchManager.cs`, `MatchRules.cs` | Built |
| CMP-09 | Rematch votes | Domain | `Core/Match/RematchVotes.cs` | Built |
| CMP-10 | Match statistics | Domain | `Core/Match/MatchStats.cs` | Built |
| CMP-11 | Ship control (fire, recoil, dash, input, aim guide) | Domain | `Ships/ShipBase/ShipCombat.cs`, `ShipMovement.cs`, `ShipArcDash.cs`, `ShipInputHandler.cs`, `ShipAimGuide.cs` | Built |
| CMP-12 | Health, damage, pilot state | Domain | `Core/Combat/Health.cs` | Built |
| CMP-13 | Power-up system | Domain | `PowerUps/*` | Built |
| CMP-14 | Projectiles | Domain | `Projectiles/*` | Built |
| CMP-15 | Bot AI (FSM, difficulty) | Domain | `Ships/Bots/BotBrain.cs`, `Bots.cs` | Partial (FSM refactor) |
| CMP-16 | Maps and arena | Domain | `Core/MapCatalog.cs`, `Environment/*` | Built |
| CMP-17 | Local settings and profile | Data | `Core/GameSettings.cs`, `Core/PlayerProfile.cs` (PlayerPrefs) | Built |
| CMP-18 | Balance data (ScriptableObjects) | Data | `Data/*` (`ShipStatsSO`, `PowerUpSO`, `ProjectileDatabaseSO`); planned `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` | Partial (O-6) |
| CMP-19 | Network session (NGO, Unity Transport, spawning, scene loading, leaving) | Data | `Networking/NetworkBootstrap.cs`, `NetworkManagerGuard.cs`, `PlayerSpawner.cs`, `SessionExit` in `Core/Match/MatchRules.cs` | Built |
| CMP-20 | Lobby and Relay client | Data | `Networking/Lobby/LobbyManager.cs`, `Networking/Relay/RelayManager.cs`, `Core/GameSessionManager.cs` (starts an online match) | Built |
| CMP-21 | Ship network state | Data | `Ships/ShipBase/ShipNetwork.cs`, `Networking/Data/PlayerSnapshot.cs` | Built |
| CMP-22 | Backend API client | Data | planned `Backend/ApiClient.cs` | Planned |
| CMP-23 | Local match history and sync queue (JSON) | Data | planned `Backend/MatchHistoryStore.cs` | Planned |
| CMP-24 | Unity Gaming Services (Authentication, Lobby, Relay) | External | package `com.unity.services.multiplayer` | Built |
| CMP-25 | Backend service (Supabase, O-4): auth, database, REST | External | outside the repo | Planned |
| CMP-26 | LLM provider behind the backend (AI-04) | External | — | Future direction |

### Table 4.6 — Interfaces

Backend paths are provider-neutral here; chapter 5 maps them to Supabase (O-4). API-09–API-11 and API-29 were added with chapter 5 (2026-11-03).

| ID | Interface | Direction | Purpose | FR | Status |
| --- | --- | --- | --- | --- | --- |
| API-01 | `POST /auth/anonymous` | App → Backend | Anonymous sign-in, returns a session token | FR-03 | Planned |
| API-02 | `GET /profiles/me` | App → Backend | Read the profile | FR-03 | Planned |
| API-03 | `PUT /profiles/me` | App → Backend | Save name and skin | FR-01, FR-02, FR-03 | Planned |
| API-04 | `POST /matches` | App → Backend | Upload one match result (the host's match ID plus the player makes it idempotent, O-15) | FR-25 | Planned |
| API-05 | `GET /matches?limit=20&before=` | App → Backend | Own match history, paged | FR-26 | Planned |
| API-06 | `GET /leaderboard?mode=&limit=` | App → Backend | Leaderboard per mode | FR-27 | Planned (Should) |
| API-07 | `POST /auth/link-email` | App → Backend | Link the profile to an email | FR-30 | Planned (Could) |
| API-08 | `POST /coach/analyze` | App → Backend → LLM | AI Coach tips | — (AI-04) | Future direction |
| API-09 | `DELETE /profiles/me` | App → Backend | Delete the anonymous account, profile and uploaded results (O-14) | FR-33 | Planned |
| API-10 | `POST /auth/refresh` | App → Backend | Renew the session with the refresh token, so the profile is kept when the access token expires | FR-03 | Planned |
| API-11 | `GET /profiles/me/totals` | App → Backend | Own totals per mode (matches, wins, draws, kills, deaths) | FR-26 | Planned |
| API-20 | Named message `MatchState` | Host → all | Match phase, mode, timer, countdown, scores; plus the match ID (O-15) | FR-11, FR-15–FR-18, FR-25 | Built (match ID Planned) |
| API-21 | Named message `KillFeed` | Host → all | Kill and suicide announcements | FR-15, FR-16 | Built |
| API-22 | Named messages `ItemState`, `ItemSound` | Host → all / owner | Power-ups on the map and in use | FR-14 | Built |
| API-23 | Named messages `AstroClash.RematchReady`, `AstroClash.RematchCount` | Client → host, host → all | Rematch vote | FR-19 | Built |
| API-24 | `ShipCombat.ShootServerRpc` / `ShootClientRpc` / `PilotThrustClientRpc`, `ProjectileBase.InitClientRpc`, `ShipMovement.SetLookDirectionServerRpc` | Client → host → all | Aim and fire | FR-12, FR-21, FR-31 | Built |
| API-25 | `ShipArcDash.ServerTryActivateServerRpc`, `ServerTryDeactivateServerRpc`, `SetDirectionServerRpc`, `ArcDashActivateClientRpc`, `ArcDashDeactivateClientRpc`, `InterruptKnockbackClientRpc` | Client → host → all | Dash | FR-13, FR-21 | Built |
| API-26 | `ShipPowerUpInventory.TryConsumePowerUpServerRpc` | Client → host | Use the held power-up | FR-14, FR-21 | Built |
| API-27 | NetworkVariables: `Health.CurrentHealth`, `HasShield`, `IsPilot`; `ShipCombat.Ammo`; `ShipNetwork.playerName`, `skinIndex`, `botId`; `ShipPowerUpInventory.heldPowerUp` | Host → all | Replicated ship state | FR-02, FR-12, FR-14–FR-16 | Built |
| API-28 | Unity Lobby data (map, bots, bot level, mode, match length) and Relay join code | App ↔ Unity Lobby/Relay | Room setup and connection | FR-07–FR-11, FR-22, FR-23, FR-32 | Built |
| API-29 | `ShipNetwork.SyncPlayerSnapshotClientRpc`, `PlayDeathEffectsClientRpc` | Host → all | A ship's authoritative position and velocity after a hit or item push; death effects | FR-12, FR-14–FR-16 | Built |
| API-30 | Named messages `AstroClash.LanHello`, `AstroClash.LanRoster` | Client → host, host → all | LAN room: a joining player's name; the roster, bot count and match summary (every 1 s) | FR-05, FR-06 | Built |
| API-31 | LAN room finder: UDP probe `ASTRO_CLASH_FIND_1` to every address of the local /24 on port 47777, reply `ASTRO_CLASH_ROOM_1\|name\|players\|bots\|summary\|port` | Phone ↔ LAN host (outside NGO) | Find LAN rooms without typing an address | FR-05, FR-06 | Built |

## 5. Chapter Outlines

Each row names the Excellent phrase of the rubric it serves. `TODO(team)` marks content that needs real data; the owner follows `task-split.md` (Huy collects data, Khôi draws, Hưng writes; REP work is the whole team's).

### Chapter 1 — Problem Analysis and Requirements Elicitation (1.1, 15 points)

| Section | Content | Excellent phrase | Needs from the team |
| --- | --- | --- | --- |
| 1.1 Context | Mobile gaming in Vietnam and worldwide; why a phone PvP game with short sessions | Clear problem statement | `TODO(team)`: figures from GSMA Mobile Economy and Digital 2025 (Huy), with sources |
| 1.2 Problem statement | Concrete and verifiable: friends who meet in person or online lack a PvP game that starts in under a minute, needs no account, works on the same Wi-Fi or with no network, and offers matches of at most two minutes. Reworded after the survey (H-1 refuted) | Clear problem statement | Survey numbers that confirm or change it |
| 1.3 Stakeholders | Casual players, players with friends, room hosts, development team, lecturer, Unity Gaming Services, backend provider | Stakeholders | — |
| 1.4 Elicitation method | Survey (n ≥ 30), 5 interviews with a moderated playtest, competitor play sessions; why each method | Evidence of real elicitation | — |
| 1.5 Survey results | Charts and tables per question (Table 1.x) | Evidence of real elicitation (surveys) | Done 2026-11-10: 35 responses (Appendix E); channels `TODO(team)` (Huy) |
| 1.6 Interviews and playtest | Key quotes, task completion and time per task, observed problems | Evidence of real elicitation (interviews) | `TODO(team)`: 5 sessions with `survey/interview-script.md` (Huy) |
| 1.7 Personas | 2–3 personas: demographics, goals, pain points, mobile usage behaviour, built from 1.5–1.6 | Personas | Survey and interview data |
| 1.8 Competitor analysis | Astro Party (direct, same-device party game), Mini Militia (direct, Wi-Fi/online PvP shooter on phones), Brawl Stars (indirect, online PvP with long sessions and accounts); feature comparison table; why each works | Competitor app analysis | `TODO(team)`: play each for 30 min, screenshots (Huy) |
| 1.9 SWOT | Internal/external, ending with a strategic move | Competitor analysis | — |
| 1.10 USP | Lecture's USP zones; USP from the winning zone (e.g. recoil-only movement + instant LAN/offline play with bots) | Clear problem statement (value) | Survey importance ratings |
| 1.11 Findings → requirements | Each finding traced to the FR/NFR it produced | Evidence of real elicitation | — |
| 1.12 Product vision and MVP | Business goals pillar (free, no ads, no pay-to-win), MVP lifecycle from the lecture | (supports 1.1 and 1.2) | — |

Game depth: the core loop (shoot → move → dodge → score) as part of the value proposition; why the reference games are fun.

**Drafted** in `ch1-problem-analysis.md` (2026-11-04) before the team's data: everything except the survey and interview results, the confirmed personas and the competitor session numbers, which are `TODO(team)` slots (COL-02–COL-05, DRW-01–DRW-05, DRW-25).

### Chapter 2 — Functional Requirements (1.2, 20 points)

| Section | Content | Excellent phrase |
| --- | --- | --- |
| 2.1 Actors | Table of actors from Table 4.3 | Use case diagram |
| 2.2 Use case diagram | Figure 2.1 (PlantUML), UC-01–UC-18 with include/extend | Use case diagram |
| 2.3 Use case specifications | One table per UC: ID, actors, FR, preconditions, trigger, main flow, alternative flows, error flows, postconditions | Use case specs |
| 2.4 Functional requirements | FR-01–FR-30 in full (Table 2.x) | Use case specs |
| 2.5 User stories and acceptance criteria | US-nn for each FR, with AC-nn.y in Given/When/Then and concrete numbers (e.g. "respawn after 3.0 ± 0.1 s", "Easy bot loses ≥ 70% of 20 matches against a new player"); every story checked against INVEST (Independent, Negotiable, Valuable, Estimable, Small, Testable) | User stories with testable acceptance criteria |
| 2.6 MoSCoW | Every FR plus Won't items and future directions AI-04, AI-05, with the reason for each priority | MoSCoW prioritization |
| 2.7 Impact/Effort matrix and MVP | The lecture's matrix applied to Should/Could items; MVP definition | MoSCoW prioritization (justified) |

Game depth: recoil `v' = v − d̂·F/m`, ricochet `r = d − 2(d·n)n`, lead targeting and dash values as verifiable numbers inside AC; bot behaviour per level as AC.

### Chapter 3 — Non-Functional Requirements and Mobile Constraints (1.3, 10 points)

| Section | Content | Excellent phrase |
| --- | --- | --- |
| 3.1 Mobile constraints | Short sessions, unstable networks, battery, hardware range (lecture Chapter 1) and how each shaped the NFRs | Mobile constraints |
| 3.2 NFR table | NFR-01–NFR-22: category, metric, threshold, the outside standard or reason behind it, FR | Measurable NFRs |
| 3.3 Test devices and methods | Reference devices DEV-01–DEV-05 (chapter 2 T-1 refers here); tool, procedure, device and runs per NFR; baseline of today's build | Measurable NFRs; platform/OS versions | `TODO(team)`: DEV-03, DEV-04 models (COL-06); baselines (COL-09, Huy) |
| 3.4 Coverage of ISO/IEC 25010:2023 | The nine product quality characteristics, each with its NFRs | Measurable NFRs (completeness) |
| 3.5 Permissions | Each permission, type, why, and when it is requested | Permissions |
| 3.6 Security and privacy | OWASP MASVS v2.1 controls, secrets, LAN decision; Google Play Data safety table (NFR-19) | Security | `TODO(team)`: data each Unity service sends (task COL-11, Huy) |
| 3.7 Offline and network behaviour | Per connection method: no network, weak network, lost network, network back, app in background | Offline behaviour, battery/network |
| 3.8 Performance and battery | Frame budget, frame cap, fixed timestep, tick rate, pooling, Sprite Atlas | Battery/network (depth) |
| 3.9 Gaps before A02 | Where the build misses an NFR today; feeds section 7.4 | (honest status) |

**Written** in `ch3-non-functional-requirements.md` (2026-11-03).

Game depth: frame budget 16.6 ms, fixed timestep for physics, object pooling and Sprite Atlas as the means to meet NFR-01 and NFR-10.

### Chapter 4 — System Architecture (1.4, 20 points)

| Section | Content | Excellent phrase |
| --- | --- | --- |
| 4.1 Overall architecture | Figure 4.1: phone app ↔ Unity Lobby/Relay ↔ host; app ↔ LAN host; app ↔ Backend; LLM dashed (future). Drawn as C4 levels: system context, then containers (app, Unity services, backend, database); Figure 4.2 is the component level of the app | Overall architecture (app ↔ backend ↔ external services) |
| 4.2 Network model | Host-authoritative listen server; what the host decides, what clients send | Overall architecture |
| 4.3 In-app architecture | Figure 4.2: Presentation / Domain / Data layers mapped to CMP-01–CMP-23 and real folders; dependency rule; where the game loop sits; state management (host state + NetworkVariables + `MatchSnapshot`, local settings) | In-app architecture |
| 4.4 Components | CMP table with responsibilities and FR | In-app architecture |
| 4.5 Sequence diagrams | SD-1 create and join a room via Relay; SD-2 one shot synchronized through the host; SD-3 bot decision cycle; SD-4 match result saved offline and synced; SD-5 connection lost mid-match; SD-6 host and join a LAN room | Sequence diagrams for main flows |
| 4.6 State diagrams | ST-1 bot FSM (6 states); ST-2 match phases; ST-3 Classic ship → pilot → rebuilt/eliminated | (supports sequence and in-app design) |
| 4.7 Technology choices | Unity vs Flutter / React Native / native (lecture comparison criteria); NGO vs Mirror / Photon; Relay vs dedicated server; backend (O-4) vs Firebase / own Node server; PlayerPrefs + JSON vs SQLite; each with rejected options and reasons | Justified technology choices |
| 4.8 Security architecture | Keys only on the backend; anonymous auth; row-level security | Justified technology choices |

**Written** in `ch4-architecture.md` (2026-11-03), with a section 4.9 on the gaps between the code and the design.

### Chapter 5 — Data and API Design (1.5, 10 points)

| Section | Content | Excellent phrase |
| --- | --- | --- |
| 5.1 Where the data lives | Build, PlayerPrefs, JSON file, network session, backend; source of truth of each | Local storage strategy |
| 5.2 ERDs | Figure 5.1 backend (auth users, profiles, ship skins, matches, match participants) with keys and cardinality; Figure 5.2 data on the phone | ERD/data model |
| 5.3 Data dictionary | Every field: type, constraint, source class, FR; read models; capacity | ERD/data model |
| 5.4 Local storage strategy | Every real PlayerPrefs key; the match history JSON file and its safety rules; why each storage | Local storage strategy |
| 5.5 Sync and conflict rules | Upload states (Figure 5.3), source of truth and conflict rule per data, shared match ID (O-15), flush, backoff, deletion (O-14) | Local storage strategy |
| 5.6 Row Level Security | Access rules per table and function | API contract (auth) |
| 5.7 REST API contract | API-01–API-11: neutral path, Supabase request, auth, request and response JSON | API contract |
| 5.8 Error codes | Policy per status and handling of 400/401/429/500/503 per endpoint | Error codes |
| 5.9 Internal network API | API-20–API-29: RPCs, NetworkVariables, named-message layouts, Lobby keys, bandwidth budget | API contract (depth) |
| 5.10 Balance data model | ScriptableObject schemas (O-6) | Data model (depth) |
| 5.11 Gaps before A02 | Feeds section 7.4 | (honest status) |

**Written** in `ch5-data-and-api.md` (2026-11-03).

### Chapter 6 — UI/UX and Mockups (1.6, 15 points)

| Section | Content | Excellent phrase | Needs from the team |
| --- | --- | --- | --- |
| 6.1 Information architecture | Navigation map of SCR-01–SCR-19 | Complete user flows | — |
| 6.2 User flows | Figure 6.x: first launch → name → title → Practice / LAN / Online → room → match → result → rematch or leave; error branches | Complete user flows | — |
| 6.3 Low-fidelity stage | Low-fidelity wireframes of key screens (Figure 6.7) | (process evidence) | Done 2026-11-07 (Khôi, AI-assisted, Appendix A) |
| 6.4 Design system | Tokens: palette hex values from `PixelUI`, VT323 type scale, 8-unit grid; components and their states (default, pressed, disabled, error, empty) | Consistent hi-fi mockups | — |
| 6.5 Screen specifications | Per SCR: purpose, elements, actions → FR, loading / empty / error states | Loading/empty/error states | — |
| 6.6 Hi-fi mockups | One figure per SCR | Consistent hi-fi mockups following Material/HIG | Done 2026-11-07: HTML boards drawn with the game's UI kit, Figures 6.8–6.27 (Khôi, AI-assisted) |
| 6.7 Clickable prototype | Link and the flows it covers | Clickable prototype | Done 2026-11-07: `mockups/prototype.html`, https://visionary-froyo-b11846.netlify.app (Khôi, AI-assisted) |
| 6.8 Material/HIG mapping | Which guideline each pattern follows, and where pixel art deviates and why | Following Material/HIG | — |
| 6.9 Accessibility | Checklist: text contrast 4.5:1 and non-text contrast 3:1 (WCAG 2.2), touch targets, colour-blind palette, left-handed layout, button size, language; system font scaling and TalkBack labels, which a Unity canvas does not get for free, stated as known limits with the reason and what the game does instead | Accessibility considered | — |
| 6.10 Micro-interactions and game feel | Trigger → rules → feedback for hits, kills, dash, low ammo; haptics | (supports hi-fi quality) | — |
| 6.11 Usability evaluation | Moderated test on the prototype or build; Nielsen heuristics pass/fail | (supports Excellent) | `TODO(team)`: results (task REP-02, team, to split) |
| 6.12 Gaps before A02 | Where today's UI misses this design; feeds section 7.4 | (honest status) | — |

**Written** in `ch6-ui-ux.md` (2026-11-04). Figures 6.1–6.6 are Mermaid flows (DRW-15, DRW-16); Figures 6.7–6.26 are image slots for the paper wireframes, the design system sheet and one mockup board per screen (DRW-17–DRW-19).

### Chapter 7 — Traceability and Document Quality (1.7, 10 points)

| Section | Content | Excellent phrase |
| --- | --- | --- |
| 7.1 Traceability matrix | FR → UC → US → SCR → CMP → API, built from Table 4.1; NFR → CMP → test method | Requirement → use case → screen → component matrix |
| 7.2 Consistency check | Names, numbers and IDs checked across chapters | Consistent, professional presentation |
| 7.3 Glossary | Game and technical terms (recoil, host, Relay, FSM, NGO...) | Professional presentation |
| 7.4 Work committed before A02 | Every Must that is Partial or Planned, with its FR, size and owner (from section 7 of this outline); chapter 2 refers to it as "section 7.4" | A02 acceptance scope |
| Report rule | The report is LaTeX in `deliverables/a01/report/`, generated from the chapter Markdown by `tools/build.mjs`; chapters refer to appendices and sections, never to repo files such as `decisions.md` | Professional presentation |
| Front matter | Title page, team and roles, revision history, table of contents, list of figures and tables | Professional presentation |
| Appendix A | AI usage declaration from `docs/en/ai-usage-log.md` | (course rule) |
| Appendix B | Change log from `docs/en/decisions.md` | (course rule) |
| Appendix C | Survey form | Evidence of elicitation |
| Appendix D | Interview and playtest script | Evidence of elicitation |
| Appendix E | Survey results from `survey/results.md` (task COL-02) | Evidence of real elicitation (surveys) |
| Appendix F | Interview and playtest notes from `survey/interview-notes.md` (task COL-03) | Evidence of real elicitation (interviews) |
| References | Bibliography after the appendices (market reports, Material/HIG, Unity docs) | Professional presentation |

**Written** in `ch7-traceability.md` (2026-11-04): matrices (Tables 7.1–7.5), consistency check with 32 defects fixed in their source chapters (Tables 7.6–7.8), glossary (Table 7.9), work before A02 W-01–W-28 (Table 7.10).

## 6. Data the Team Must Collect

| What | For | Owner | Suggested deadline |
| --- | --- | --- | --- |
| A01 format, page limit, deadline from the lecturer | Whole document | All | As soon as possible |
| ≥ 30 survey responses (`survey/google-form.md`) | 1.5, 1.7, 1.10 | Huy | 2026-11-05 |
| 5 interviews with playtest (`survey/interview-script.md`) | 1.6, 1.7, 6.11 | Huy | 2026-11-06 |
| Market figures with sources | 1.1 | Huy | 2026-11-06 |
| Competitor play sessions and screenshots | 1.8 | Huy | 2026-11-06 |
| Test device models and Android versions | 3.4 | Huy | 2026-11-05 |
| Baseline measurements of today's build (startup, FPS, APK size, RTT, battery) | 3.2 | Huy | 2026-11-06 |
| Data each Unity service and the backend send off the device | 3.6 (NFR-19) | Huy | 2026-11-05 |
| Lo-fi wireframe photos | 6.3 | Khôi | 2026-11-04 |
| Figma hi-fi mockups for SCR-01–SCR-19 and the prototype link | 6.6, 6.7 | Khôi | 2026-11-08 |
| Usability test results | 6.11 | Team (REP-02, to split) | 2026-11-09 |

## 7. Code Work This Specification Commits To (before A02)

Every Must below is Partial or Planned, so A02 criterion 2.1 fails if it is not done. Each item goes on its own `feat/*` branch.

| Work | FR / NFR | Size estimate |
| --- | --- | --- |
| ~~Rename UI labels `DEATHMATCH` / `ROUNDS` to Quick Match / Classic~~ **Done 2026-11-02** (UI labels, tutorial, power-up guide, `Loc`: TRẬN NHANH / CỔ ĐIỂN; enum names and PlayerPrefs keys unchanged) | FR-08, FR-10, FR-15, FR-16 | Small |
| ~~Rename the lobby QUICK MATCH button to QUICK JOIN~~ **Done 2026-11-02** (`LobbyScreen`, `LobbyManager.QuickJoin`, `Loc`) | FR-09 | Small |
| ~~Set Minimum API Level to 26 and Target API Level to 36 in Player Settings~~ **Done 2026-11-04** (in the Unity Editor; the test build checks the manifest) | NFR-08 | Small |
| Rewrite `BotBrain` as an explicit 6-state FSM with Evade (predicted bullet collision) and a development-build overlay that shows each bot's state (AC-21.8) | FR-21, FR-22 | Large |
| Set the Unity Transport disconnect timeout to 5 s (O-12) | FR-24, NFR-04 | Small |
| Relay over DTLS (`isSecure`) on host and client; remove the player-ID log line from `NetworkBootstrap` | NFR-06 | Small |
| Check what Unity's hardware statistics and engine diagnostics send; turn them off or declare them (COL-11) | NFR-19 | Small |
| Test the app going to the background; resume Offline vs Bot where it was | NFR-22 | Small |
| EditMode unit tests for the ACs marked "unit test" in chapter 2 | NFR-20 | Medium |
| Should: ricochet bullets (one bounce) and Hard one-bounce shots (O-10) | FR-31 | Medium |
| Should: a level per bot in the room (O-11) | FR-32 | Small |
| Move bot, match, dash and aim-assist numbers into ScriptableObjects | FR-22, O-6 | Medium |
| Practice setup (bot count, level, mode) and starting Unity Services only for the online lobby | FR-04, NFR-05 | Medium |
| Backend: anonymous sign-in and refresh, profile, match upload, history and totals, leaderboard, deletion (chapter 5: tables, Row Level Security, functions, `ApiClient`, `MatchHistoryStore`) | FR-03, FR-25–FR-27, FR-33 | Large |
| Host creates a match ID at match start and sends it in `MatchState` (O-15) | FR-25 | Small |
| DELETE ONLINE DATA in Settings with a confirmation (O-14) | FR-33 | Small |
| Match history screen with loading/empty/error states | FR-26 | Medium |
| UI fixes of chapter 6 section 6.12: input, slider and joystick borders to 3:1; lobby offline state; HISTORY / LEADERBOARD buttons; result sync line, button order and victory/defeat sounds; hint for a room with only the host | NFR-09, NFR-13, FR-06, FR-18, FR-25–FR-27 | Small each |
| O-16: menu touch targets and caption sizes | NFR-09 | Medium |
| O-17: recolour 4 ship sprites and their tints | NFR-09 | Medium (art) |
| Fix the README build instructions (the A02 build gate) | NFR-08 | Small |
| ~~Merge the LAN room finder and waiting room (`60f1dfa`) into `dev`~~ **Done 2026-11-04** (PR #5, merge commit `e92f092`) | FR-05, FR-06, FR-11 | Small |

Chapter 7 (section 7.4, Table 7.10) is the version of this list that the report prints, numbered W-01–W-28 and merged with the gap tables of chapters 3–6.

## Rubric Check (coverage of every Excellent phrase)

| Criterion | Excellent phrase | Where the outline meets it | Status |
| --- | --- | --- | --- |
| 1.1 | Clear problem statement | 1.1, 1.2, 1.10, 1.12 | Drafted (`ch1-problem-analysis.md`, 2026-11-04); hypothesis results filled from the survey (H-1 and H-4 refuted) |
| 1.1 | Stakeholders and personas | 1.3, 1.7 | Stakeholders written; personas checked against the survey; interviews pending |
| 1.1 | Evidence of real elicitation (interviews, surveys, competitor analysis) | 1.4–1.6, 1.8–1.11, Appendix C–F; tools in `survey/` | Method and competitor analysis written; interview and session data `TODO(team)` |
| 1.2 | Use case diagram | 2.2, Table 4.3 | Written (`ch2-functional-requirements.md`, 2026-11-02) |
| 1.2 | Use case specs / user stories with testable acceptance criteria | 2.3, 2.5 | Written |
| 1.2 | MoSCoW prioritization | 2.6, 2.7, Table 4.1 | Written |
| 1.3 | Measurable NFRs: response time, offline, security, permissions, platform/OS, battery/network | 3.1–3.9, Table 4.2 (NFR-01–NFR-22) | Written (`ch3-non-functional-requirements.md`, 2026-11-03); baselines and DEV-03/04 `TODO(team)` |
| 1.4 | Overall architecture (app ↔ backend ↔ external services) | 4.1, 4.2 | Written (`ch4-architecture.md`, 2026-11-03); figures to export (DRW-08–DRW-12) |
| 1.4 | In-app architecture | 4.3, 4.4, Table 4.5 | Written |
| 1.4 | Sequence diagrams for main flows | 4.5 (SD-1–SD-6), 4.6 (ST-1–ST-3) | Written |
| 1.4 | Justified technology choices | 4.7, 4.8 | Written |
| 1.5 | ERD/data model | 5.2, 5.3, 5.10 | Written (`ch5-data-and-api.md`, 2026-11-03); figures to export (DRW-13, DRW-14) |
| 1.5 | Local storage strategy | 5.1, 5.4, 5.5 | Written |
| 1.5 | API contract (endpoints, request/response, error codes) | 5.6–5.9, Table 4.6 | Written |
| 1.6 | Complete user flows | 6.1, 6.2 | Written (`ch6-ui-ux.md`, 2026-11-04); Figures 6.1–6.6 to export (DRW-15, DRW-16) |
| 1.6 | Consistent hi-fi mockups following Material/HIG | 6.4, 6.6, 6.8 | Tokens, frame list and Material/HIG mapping written; images `TODO(team)` Figma (DRW-18, DRW-19) |
| 1.6 | Loading/empty/error states | 6.5 | Written (all 19 screens) |
| 1.6 | Clickable prototype | 6.7 | Six flows specified; link `TODO(team)` (DRW-20) |
| 1.6 | Accessibility considered | 6.9, NFR-09 | Written; computed contrast and colour-blind checks; O-16, O-17 decided for A02 |
| 1.7 | Requirement → use case → screen → component matrix | 7.1, Table 4.1 columns | Written (`ch7-traceability.md`, 2026-11-04): Tables 7.1–7.5, links checked both ways |
| 1.7 | Consistent, professional presentation | Section 1 settings, 7.2, 7.3, front matter | Written: 12 checks, 32 defects fixed in their chapters, glossary |

# Current Code State (as of 2026-11-02)

> A snapshot of the repo state so agents don't have to guess. Update this file when a large branch is merged.
> Last checked against commit `f3f280d` on `dev` (PR #1, which brought in `feature/ios-port` up to `13f3ede`), plus the mode renames on `feat/a01-outline`.

## Branches

| Branch | Role | Notes |
| --- | --- | --- |
| `main` | Stable version | Merged from `dev` only after testing |
| `dev` | Main working branch | All new branches are split from here. Contains `feature/ios-port` since PR #1 (merged 2026-11-02) |
| `feature/ios-port` | Former mobile build branch | Fully merged into `dev`; no new work goes here |
| `feature/android-core` | The first 3 commits of `feature/ios-port` | Merged through ios-port; can be deleted |
| `feature/sound-effects` | Shooting/hit/bomb sounds | Already merged into `feature/ios-port` |
| Other `feature/*` | Older features | Most have been merged into `dev` |

Branch naming convention for new work: `feat/<name>`, `fix/<name>`, `chore/<name>` (the old README wrote `feature/*`).

## On `dev` (since `feature/ios-port` was merged on 2026-11-02)

The older `dev` (Unity 6000.3.10f1, NGO 2.9.2, PC mouse and keyboard, ~60 files) no longer applies; everything below is now on `dev`.

About 101 C# files, ~15,600 lines in `Assets/_Project/Scripts`.

**Platform and versions**
- Unity **6000.3.26f1**, Netcode **2.13.3**, Input System 1.20.0, Multiplayer Services 2.3.3. The whole team must use the same versions.
- Android build profile, package `com.astroclash.mobile`, version 1.1 (code 2), pixel-art app icon, landscape screen, INTERNET permission. iOS has a post-build script and a haptics plugin (`Assets/Plugins/iOS/AstroHaptics.mm`) but has not been tested on a real iPhone.
- Build scenes in order: `LobbyScene` (start), `GameScene_Quang`, `GameScene_AstroStation`. `LoadingScene` and `LoadingSceneControl` were removed on 2026-11-03 (O-13); the `LobbyScreen` launch overlay covers map loading.

**Controls and UI**
- Touch controls (`UI/Mobile/MobileControls.cs`): aiming joystick on the left; FIRE, DASH, POWER on the right; button positions adjustable; safe-area handling.
  - DASH: hold and drag to aim (a pixel arrow shows the path, red when it would ram an enemy, grey without stamina), let go to dash, tap to dash ahead. Dragging back onto the X in the middle of DASH or POWER cancels.
  - POWER aims lasers, missiles, Spread Shot and Black Hole like a joystick, with an aim line that stops at walls (also on the mini map).
  - Aim assist (Settings toggle, on by default) pulls the joystick aim toward a ship in a narrow cone; it only changes the aim point, the host still decides hits. A dotted aim guide shows the shot (`ShipAimGuide.cs`).
  - On-screen control guide (`ControlHintOverlay.cs`).
- Pixel UI drawn from code (`UI/Common/PixelUI.cs`, `PixelFont.cs`) with the open-license VT323 font (`Resources/Fonts/VT323-OFL.txt`).
- English/Vietnamese menu language (`UI/Common/Loc.cs`, Settings > LANGUAGE); text without a Vietnamese entry stays English.
- Settings (`Core/GameSettings.cs`: language, master volume, aim assist, button size), haptics (`Core/Haptics.cs`), player name tags.
- Game feel (`Effects/GameEffects.cs`, `LaserFlash.cs`, `ShipFx.cs`, `ScreenFx.cs`): hit markers, red edge glow toward where a hit came from (`UI/Match/HitDirectionIndicator.cs`), "+1" on kills, bullet trails, explosion shockwave, warp-in on spawn, dash afterimages.

**Rule sets** (`Core/Match/MatchRules.cs`, `MatchManager.cs`). Since 2026-11-02 the code uses the document names (`MatchMode.QuickMatch`, `MatchMode.Classic`; the saved match length moved to the PlayerPrefs key `Match.QuickMatchSeconds`, with the old key still read), the UI shows Quick Match / Classic (Vietnamese TRẬN NHANH / CỔ ĐIỂN), and the lobby button that joins any open room is QUICK JOIN:

| Documents | Code (`MatchMode`) | State |
| --- | --- | --- |
| Quick Match | `QuickMatch` | 3 HP, respawn after 3 s, 120-second match, most kills wins, result screen, rematch vote (`RematchVotes.cs`) |
| Classic | `Classic` | 1 hull, a destroyed ship ejects a pilot that rebuilds after 4 s, only pilot kills score, suicide costs a point, last pilot standing ends the round, first to 5 wins, sudden death for ties, next map each round (`MapCatalog.cs`) |

Match statistics are collected in `MatchStats.cs` (could feed the AI Coach, a future direction).

**Connection methods**

| Method | State |
| --- | --- |
| Offline vs Bot | **PRACTICE** on the title screen hosts a private match on `127.0.0.1` against 3 bots (`LobbyScreen.HostPractice`). Not yet verified with the phone fully offline (`NetworkBootstrap` initializes Unity Services at startup). |
| LAN | Since `60f1dfa` on `feature/ios-port` (2026-11-04, not yet in `dev`): HOST A ROOM opens a LAN waiting room (`LanRoom`: names, bots, settings, START, LEAVE), and LAN PLAY lists the rooms on the same Wi-Fi (`LanDiscovery`, UDP probe to the local /24 on port 47777, unicast so iOS needs only Local Network). Joining by address stays as a fallback (port fixed at 7777, network part filled in, incomplete address refused); Tailscale still works by address. The host can add bots (`Bots.SavedLanCount`). |
| Online | Unity Lobby + Relay in the mobile build (`LobbyManager`, `RelayManager`); the host sets the bot count and bot level in the lobby. |

**Bot AI** (`Ships/Bots/BotBrain.cs`, `Bots.cs`)
- Runs on the host and drives the ship through the same server calls as a player, so it obeys recoil, ammo, ArcDash and items.
- Decides every `thinkInterval` seconds by priority: avoid walls by shooting at them → if an enemy is visible and in range, aim with prediction and fire → otherwise travel toward an item or the nearest enemy by shooting away from the goal. As a pilot it flees. Also uses items and ArcDash.
- Dash: bots dash straight at their target.
- 3 levels Easy / Normal / Hard (`BotProfile`: reaction time, aim error, prediction, firing delay, range, dash chance). Up to 7 bots; bots use player ids from `Bots.BotIdBase` for scoring.

**Other**
- **Dash is a straight burst of 6 units, no longer an ArcDash orbit** (`ShipArcDash`; the class and RPC names were kept so prefabs and network messages did not change). Stamina holds three dashes (HUD bar in three parts) and refills over `arcDashCooldown`. A dash stops at walls.
- Connection-lost screen, notice when a player leaves the match, `NetworkManagerGuard`.
- Astro Station map (pixel art decoration, `ArenaBounds.cs`), ship skins, power-up guide.
- Power-ups in `ItemSystem.cs`: Missile, Repair, Shield, Laser, and new Shockwave (knocks enemies away, clears their shots), Spread Shot (5-bullet fan, big recoil) and Black Hole (`BlackHoleView.cs`, pulls enemies in). Mine and Clone no longer spawn on the map; mines are 5× larger with an area blast, lasers reach across the map. The `ItemState` network message changed, so every player in a match needs the same build.
- Documents: `docs/README_Install_And_Play.md` (draft, with known issues).

## Still Missing Compared to the Plan

- **Own backend** and API client (login, profile, match history, leaderboard).
- **Unit tests**: no test scripts yet (only the Test Framework package).
- **Connection-loss time**: Unity Transport's disconnect timeout is 30 000 ms in every scene, so a silent Wi-Fi drop shows the HOST LEFT panel only after 30 s; FR-24 and NFR-04 require 5 s (O-12 in `a01/outline.md`).
- Bot differences from `ai-features.md`: the bot uses a priority list in `Think()`, not a named-state FSM, and has no Evade state that predicts incoming bullets (it only dashes by chance when an enemy is close). Either the code or the spec must change before A01 is final.
- Balance numbers for bots (`Bots.Profile`, constants in `BotBrain`), `MatchRules`, dash stamina (`ShipArcDash`) and aim assist (`ShipInputHandler`) are hard-coded, not in ScriptableObjects as `AGENTS.md` requires.
- The design changes of `097be2a` (straight dash instead of the ArcDash orbit; Shockwave/Spread Shot/Black Hole instead of Mine/Clone) were logged in `decisions.md` on 2026-11-02. `game-design.md` (GDD 1.0) still describes the orbit and the old power-ups; the A01 spec in `docs/en/a01/` supersedes it where they differ.
- `AGENTS.md`, `CLAUDE.md` and the `docs/` agent document set are not committed yet.

## Known Technical Risks

- Large scripts: `ItemSystem.cs` 1,457 lines, `MobileControls.cs` 863, `LobbyManager.cs` 670, `PixelUI.cs` 634, `MatchManager.cs` 577. Rubric 2.2 grades layering and clean code.
- No pull requests on GitHub so far; rubric 2.2 checks for branches and PRs.
- Small cleanups: `ShipArcDash.SetDirectionServerRpc` is no longer called; `ShipArcDash.HitsWall` allocates a new array with `CircleCastAll` every physics step while dashing.
- Per-person assets still in the build: scene `GameScene_Quang` (in Build Settings) and prefab `Striker_Quang`. One main scene must be chosen.
- Warning: Rigidbody2D without NetworkRigidbody2D on the ship prefab (recorded in the known issues; not re-checked).
- The main `README.md` still only describes a Windows build and lists `GameScene_Huy`, which no longer exists: this breaks the "build from README" gate unless fixed before A02.

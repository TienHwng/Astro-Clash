# Chapter 4 — System Architecture

> A01 specification, criterion 1.4 (20 points). Written with `/a01-chapter 4` on 2026-11-03 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`) and the scenes, prefabs and project settings of the working copy of that day. Every class named below was checked in `Assets/_Project/Scripts/` (and `Assets/_Project/Audio/AudioManager.cs`).
> IDs come from the master tables in `outline.md` (CMP-01–CMP-26, API-01–API-28, FR, NFR). SD-1–SD-6 and ST-1–ST-3 are defined here, as the ID scheme says. No new FR, NFR or CMP was needed; the code locations of CMP-01, CMP-07, CMP-19 and CMP-20 in Table 4.2 of the outline were completed in the same change.
> Facts from chapter 3 this chapter reflects: physics 120 Hz, NGO tick 80 in the game scenes, effect pool of 400, Relay over plain UDP (DTLS planned, NFR-06), Unity Services signed in at launch (O-5), transport disconnect timeout 30 s (O-12), no `OnApplicationPause` handling (NFR-22), balance numbers still constants (O-6), bot not yet a 6-state FSM (decision 4).
> **A02 is accepted against this chapter** under criterion 2.2 ("follows the designed architecture"). A change to a layer, component or flow after submission is a design change and goes into the decision log with its reason.

This chapter answers the question chapters 2 and 3 leave open: *how is Astro Clash built so that it does what chapter 2 asks, as well as chapter 3 asks?*

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this design; *Planned* = not in code yet; *Future* = a future direction outside this version (AI-04). Diagrams draw Planned parts with a short dashed border and future parts with a long dashed border.

---

## 4.1 Overall Architecture

The overall architecture is drawn as the first two levels of the C4 model (Simon Brown): a **system context** diagram that shows Astro Clash as one box among the people and systems around it, and a **container** diagram that opens that box into the separately running pieces. Level 3, the components inside the app, is section 4.3.

### 4.1.1 Level 1: system context

**Figure 4.1 — C4 system context diagram**

```mermaid
flowchart LR
    player(["Player<br/>[Person]<br/>plays on an Android phone"])
    host(["Host<br/>[Person, a Player]<br/>owns the room or LAN session"])
    app["Astro Clash<br/>[Software system]<br/>2D PvP space shooter with AI bots"]
    ugs["Unity Gaming Services<br/>[External system]<br/>Authentication, Lobby, Relay"]
    backend["Astro Clash backend<br/>[Software system on Supabase, Planned]<br/>profiles, match history, leaderboard"]
    llm["LLM provider<br/>[External system, future AI-04]<br/>coaching tips"]
    player -->|"plays, finds and joins rooms"| app
    host -->|"hosts, configures the match, adds bots"| app
    app -->|"sign-in, rooms, relayed game traffic<br/>HTTPS and UDP"| ugs
    app -->|"profile and match results<br/>HTTPS, REST"| backend
    backend -.->|"match statistics, future<br/>HTTPS"| llm
    classDef planned stroke-dasharray: 4 3
    classDef future stroke-dasharray: 10 5
    class backend planned
    class llm future
```

Two things are deliberately **not** in the context: there is no dedicated game server (the host's phone is the server, section 4.2), and a LAN match needs no outside system at all; neither does Offline vs Bot.

### 4.1.2 Level 2: containers

A C4 *container* is something that runs on its own and holds code or data. Figure 4.2 shows them for all three connection methods at once.

**Figure 4.2 — C4 container diagram**

```mermaid
flowchart TB
    player(["Player [Person]"])
    subgraph phone["Player's phone"]
        app["Astro Clash app<br/>[Container: Unity 6, C#, IL2CPP, Android ARM64]<br/>UI, game rules, bots, network session"]
        local[("Local storage<br/>[Container: PlayerPrefs and a JSON file]<br/>settings, profile, match history, upload queue")]
    end
    subgraph hostphone["Host's phone: LAN, Online, or the same phone in Practice"]
        hostapp["Astro Clash app as host<br/>[Container: the same build, NGO host]<br/>authoritative simulation, bots"]
    end
    subgraph ugs["Unity Gaming Services [External]"]
        auth["Authentication<br/>anonymous player ID"]
        lobby["Lobby<br/>rooms and room data"]
        relay["Relay<br/>forwards game packets"]
    end
    subgraph supa["Backend on Supabase [Planned]"]
        sauth["Supabase Auth<br/>anonymous sessions"]
        rest["REST API<br/>[PostgREST]"]
        db[("Postgres database<br/>Row Level Security")]
        fn["Edge Function<br/>coach endpoint, future"]
    end
    llm["LLM provider [External, future AI-04]"]
    player --> app
    app --- local
    app -->|"LAN room finder: UDP probe to port 47777"| hostapp
    app -->|"LAN: UDP to IP:7777"| hostapp
    app -->|"HTTPS"| auth
    app -->|"HTTPS, poll every 1.1 s"| lobby
    hostapp -->|"HTTPS, heartbeat every 15 s"| lobby
    app -->|"UDP, DTLS planned"| relay
    relay -->|"UDP, DTLS planned"| hostapp
    app -->|"HTTPS, Planned"| sauth
    app -->|"HTTPS, Planned"| rest
    rest --> db
    sauth --> db
    app -.->|"HTTPS, future"| fn
    fn -.->|"HTTPS, API key kept here"| llm
    classDef planned stroke-dasharray: 4 3
    classDef future stroke-dasharray: 10 5
    class sauth,rest,db planned
    class fn,llm future
```

**Table 4.1 — Containers**

| Container | Technology | Responsibility | CMP | Status |
| --- | --- | --- | --- | --- |
| Astro Clash app | Unity 6000.3.26f1, C#, URP 2D, Input System, Netcode for GameObjects (NGO) 2.13.3, IL2CPP ARM64 build | Every screen, the game rules, the bots, the network session; the same build is client and host | CMP-01–CMP-23 | Built (backend client Planned) |
| Local storage | Unity `PlayerPrefs` (app-private); one JSON file, `match-history.json`, in `Application.persistentDataPath` | Settings, pilot name, skin, last LAN address, saved room choices; match history and upload queue | CMP-17, CMP-23 | PlayerPrefs Built; JSON Planned |
| Unity Authentication | Unity Gaming Services, package `com.unity.services.multiplayer` 2.3.3 | Anonymous sign-in; the player ID Lobby and Relay require | CMP-24 | Built |
| Unity Lobby | Same package | Public and private rooms, room data, member list; hands the Relay join code to the members when the host starts | CMP-24 | Built |
| Unity Relay | Same package, through Unity Transport | Forwards UDP packets between the host and clients on different networks, so nobody opens a port | CMP-24 | Built |
| Supabase Auth | Supabase (decision O-4) | Anonymous sign-in; the session token the REST API checks (decision O-8 stores the Unity player ID with the profile) | CMP-25 | Planned |
| REST API | PostgREST, generated by Supabase from the tables | Endpoints API-01–API-07 and API-09–API-11 (chapter 5) | CMP-25 | Planned |
| Postgres database | Supabase Postgres with Row Level Security | Profiles, matches, leaderboard view (ERD in chapter 5) | CMP-25 | Planned |
| Edge Function | Supabase Edge Functions | API-08: the only place that holds the LLM key and calls the LLM | CMP-25, CMP-26 | Future |

This split is what makes NFR-05 possible: the offline path touches no external container, and the only network call it could make, the backend upload, waits in the local queue.

---

## 4.2 Network Model: Host-Authoritative Listen Server

All three connection methods use **one** network model: a *listen server* in which the host's phone runs the authoritative game and also plays it. Netcode for GameObjects provides the session, Unity Transport carries the packets (directly on LAN and in Practice, through Relay online), and the code decides what the host owns.

**Figure 4.3 — Host-authoritative network model**

```mermaid
flowchart LR
    subgraph client["Client phone: owner of its ship"]
        input["Touch input<br/>MobileControls, ShipInputHandler"]
        csim["Local physics, 120 Hz<br/>moves ships and bullets between events"]
        view["HUD and effects<br/>MatchHud, GameEffects"]
    end
    subgraph hostp["Host phone: server and its own player"]
        rules["Authority over rules and results<br/>ammo, hits, health, shield, pilot, deaths,<br/>scores, timer, power-ups, bots"]
        hsim["Authoritative physics, 120 Hz"]
    end
    input -->|"ServerRpc: look direction, shoot, dash, use item"| rules
    rules -->|"NetworkVariables: health, shield, pilot, ammo,<br/>held item, name, skin, bot ID"| view
    rules -->|"ClientRpc with PlayerSnapshot:<br/>position and velocity at each shot, dash, hit"| csim
    rules -->|"Named messages: MatchState, KillFeed,<br/>ItemState, rematch votes"| view
    hsim -->|"NetworkTransform: rotation, 80 ticks/s"| csim
    rules --- hsim
```

**Why host-authoritative.** (1) *Fairness without a server bill*: every rule is decided in one place, so two phones never disagree about who was hit, and no paid dedicated server is needed. (2) *One model for three methods*: Practice is the same host with no clients, LAN is the host on a local address, Online is the host behind Relay; only the transport's address changes. (3) *Bots for free*: bots are ships the host flies through the same server calls (AC-21.1), so they sync to clients like humans (FR-23). The cost is that the host could cheat and that clients see their own shots one round trip late; both are accepted for a casual game among friends (resilience is out of scope, chapter 3 section 3.5), and NFR-18 bounds the delay at RTT + 100 ms.

**Why snapshots on events instead of continuous position sync.** Ships move only by impulses: recoil, dash, knockback. Between two impulses every phone integrates the same motion with the same 120 Hz fixed step, so they stay close; at each impulse the host sends the authoritative position and velocity (`PlayerSnapshot`) with the event, and every phone resets to it before applying the impulse. This costs a few bytes per event instead of a stream of positions at 80 ticks per second (NFR-12), and recoil feels immediate on the host. Drift after wall bounces is corrected at the next event; NFR-04 measures it (no rubber-banding beyond 0.5 ship lengths).

**Timing values.** Physics runs at a fixed 120 Hz step; NGO's tick is 80 per second in the game scenes; Unity Transport sends a heartbeat after 500 ms of silence and declares the link dead after the disconnect timeout, 30 s today and 5 s after decision O-12 (FR-24, NFR-04).

---

## 4.3 In-App Architecture

### 4.3.1 Three layers applied to Unity

The lecture's three-layer architecture (CO3043 Chapter 1) separates *Presentation*, *Business logic (Domain)* and *Data*. Astro Clash applies it to a Unity game as follows; Figure 4.4 is also level 3 of the C4 model, the components of the app container.

**Figure 4.4 — C4 component diagram of the app in three layers**

```mermaid
flowchart TB
    subgraph P["Presentation: what the player sees and touches"]
        direction LR
        c01["CMP-01 Pixel UI kit"]
        c02["CMP-02 Menu screens"]
        c03["CMP-03 Lobby UI"]
        c04["CMP-04 Match HUD"]
        c05["CMP-05 Touch controls"]
        c06["CMP-06 Localization"]
        c07["CMP-07 Game feel"]
    end
    subgraph D["Domain: game rules, decided on the host"]
        direction LR
        c08["CMP-08 Match manager, rules"]
        c09["CMP-09 Rematch votes"]
        c10["CMP-10 Match statistics"]
        c11["CMP-11 Ship control"]
        c12["CMP-12 Health, pilot"]
        c13["CMP-13 Power-ups"]
        c14["CMP-14 Projectiles"]
        c15["CMP-15 Bot AI, Partial"]
        c16["CMP-16 Maps, arena"]
    end
    subgraph DA["Data: storage, network session, services"]
        direction LR
        c17["CMP-17 Settings, profile"]
        c18["CMP-18 Balance data, Partial"]
        c19["CMP-19 Network session"]
        c20["CMP-20 Lobby, Relay client"]
        c21["CMP-21 Ship network state"]
        c22["CMP-22 Backend API client"]
        c23["CMP-23 History, sync queue"]
    end
    subgraph X["External containers"]
        direction LR
        c24["CMP-24 Unity Gaming Services"]
        c25["CMP-25 Supabase backend"]
        c26["CMP-26 LLM, future"]
    end
    P -->|"calls; subscribes to events"| D
    P -->|"plain data: settings, room list"| DA
    D -->|"reads balance data, sends network state"| DA
    DA -->|"HTTPS, UDP"| X
    c05 -->|"aim, fire, dash"| c11
    c04 -->|"reads MatchSnapshot"| c08
    c15 -->|"same calls as a player"| c11
    c11 -->|"ServerRpc, NetworkVariables"| c21
    c08 -->|"MatchState message"| c19
    c21 --> c19
    c03 -->|"room list, join, start"| c20
    c10 -->|"finished match"| c23
    c23 --> c22
    c22 -->|"HTTPS"| c25
    c20 -->|"Lobby, Relay"| c24
    c25 -.-> c26
    classDef planned stroke-dasharray: 4 3
    classDef future stroke-dasharray: 10 5
    class c22,c23,c25 planned
    class c26 future
```

The arrows between the layers carry the dependency rule (section 4.3.2); the arrows between components show the main paths of a match (touch → ship → network state) and of a result (statistics → history → backend). Every kind of call between layers is listed in Table 4.3.

**Table 4.2 — The three layers in Unity**

| Layer | Responsibility (lecture) | In Astro Clash | Unity building blocks | Folders under `Assets/_Project/Scripts/` |
| --- | --- | --- | --- | --- |
| Presentation | Screens and components | Menus, lobby, HUD, touch controls, text in two languages, effects, sound, haptics, camera | uGUI canvases built from code (`PixelUI`), TextMeshPro, URP 2D renderer, `MonoBehaviour.Update` for input | `UI/`, `Effects/`, `Camera/`; `Audio/` (outside `Scripts/`) |
| Domain (business logic) | State management, validation, rules | Match phases and scoring, ship control and recoil, health and pilot, power-ups, projectiles, bots, maps; every rule runs on the host | `NetworkBehaviour` scripts that act only `if (IsServer)`; C# events; `FixedUpdate` physics | `Core/` (match, combat, maps), `Ships/`, `PowerUps/`, `Projectiles/`, `Environment/`, `Interfaces/` |
| Data | Local storage and remote sources | PlayerPrefs settings and profile, ScriptableObject balance data, the NGO session, Lobby and Relay clients, replicated ship state; planned backend client and JSON store | `PlayerPrefs`, ScriptableObjects in `Resources/`, `NetworkManager`, `UnityTransport`, NetworkVariables, Unity Services SDK, `UnityWebRequest` (planned) | `Core/GameSettings.cs`, `Core/PlayerProfile.cs`, `Data/`, `Networking/`, `Ships/ShipBase/ShipNetwork.cs`; planned `Backend/` |

**Relation to MVVM and Clean Architecture.** The rubric names MVVM and Clean as examples. A game engine has no data-binding framework, so Astro Clash uses the idea of MVVM without its classes: Domain components expose state that others can observe: NetworkVariables with their `OnValueChanged` callbacks, the `MatchSnapshot` with the `MatchManager.StateChanged` event, and the `GameSettings.Changed` event. Presentation components only render that state and send commands back (a ServerRpc, a settings setter). `MatchSnapshot` plays the role of a view model for the HUD: one immutable object with everything the match screen shows. From Clean Architecture it takes the dependency direction: rules do not depend on screens (section 4.3.2).

### 4.3.2 Dependency rule

**Rule.** Presentation may call Domain and may read or write plain data in the Data layer (settings, room list). Domain may call Data. Data may use Domain *value types* only (`MatchMode`, `BotLevel`, `PlayerSnapshot`), never Domain behaviour. Domain never reads anything from Presentation; it tells Presentation what happened through **C# events and NetworkVariable callbacks**, and it may make *fire-and-forget feedback calls* (an effect, a sound, a vibration, a hit indicator, a screen fade) that carry no game state and return nothing.

**Table 4.3 — How the layers talk**

| From → to | Mechanism | Examples in the code |
| --- | --- | --- |
| Presentation → Domain | Method call or ServerRpc (a command) | `MobileControls` → `ShipInputHandler` → `ShipNetwork.HandleInput` → `ShipCombat.ShootServerRpc`; `MatchHud` → `MatchManager.ServerRestartMatch`, `ServerNextRound`; `RematchVotes.SendReady` |
| Domain → Presentation | C# event or NetworkVariable callback (an observation) | `MatchManager.StateChanged` and `KillHappened` → `MatchHud`; `Health.OnHealthChanged` → `PlayerStatusHud`; `GameSettings.Changed` → screens |
| Domain → Presentation | Fire-and-forget feedback | `GameEffects.HitSparks`, `Haptics.Play`, `AudioManager.PlayFire`, `HitDirectionIndicator.LocalShipHit`, `ScreenFx.FadeOutThen` |
| Presentation → Data | Plain data | `SettingsPanel` → `GameSettings`; `LobbyScreen` → `LobbyManager.CreateLobby`, `JoinLobbyByCode`, `QuickJoin` |
| Domain → Data | Read balance data, replicate state, spawn | `ShipController.stats` (`ShipStatsSO`); `Health.CurrentHealth` NetworkVariable; `MatchManager` → `PlayerSpawner.RespawnPlayer` |

One place breaks the rule today: `Bots.LevelColor` and `Bots.LevelLabel` (Domain) return UI colours and labels from `PixelUI`. They move to the match settings screen with the FSM rewrite of `Bots.cs` (section 7.3).

## 4.4 Components

Table 4.4 gives each component of Figure 4.4 its responsibility, its real classes and the requirements it serves; its layer is the one shown in Figure 4.4. Chapter 7 uses this table for the traceability matrix.

**Table 4.4 — Components** (classes checked in the code on 2026-11-03)

| ID | Component | Responsibility | Main classes | FR / NFR | Status |
| --- | --- | --- | --- | --- | --- |
| CMP-01 | Pixel UI kit | Draws every window, button, label and fade in the pixel style; palette constants | `PixelUI`, `PixelFont`, `ScreenFx`, `BackButton`, `InputWindowUI` | All SCR; NFR-09, NFR-11 | Built |
| CMP-02 | Menu screens | Title, pause, settings, match settings, map and skin pickers, tutorial, power-up guide | `MainMenu`, `GameMenu`, `SettingsPanel`, `MatchSettingsPanel`, `MapSelectMenu`, `ShipSkinMenu`, `TutorialPanel`, `PowerUpGuideMenu` | FR-01, FR-02, FR-10, FR-20, FR-28, FR-29, FR-33; NFR-02 | Built (DELETE ONLINE DATA Planned) |
| CMP-03 | Lobby UI | Room list, create and join dialogs, waiting room, LAN dialog with the room finder, LAN room, launch overlay, Practice start | `LobbyScreen`, `LanRoom`, `LanDiscovery`, `CopyOnTap` | FR-01, FR-04–FR-10, FR-32; NFR-07 | Built |
| CMP-04 | Match HUD, result and connection-lost panels | Timer, scores, kill feed, toasts, result window, rematch buttons, HOST LEFT panel | `MatchHud`, `PlayerStatusHud`, `HitDirectionIndicator`, `EdgeIndicators` | FR-15–FR-19, FR-24 | Built |
| CMP-05 | Touch controls and hints | Aim joystick, FIRE, DASH, POWER with drag-to-aim and cancel; safe area; left-handed mirror; control hints | `MobileControls`, `ControlHintOverlay`, `FireAmmoRing` | FR-12–FR-14, FR-28, FR-29; NFR-09, NFR-18 | Built |
| CMP-06 | Localization | English and Vietnamese strings | `Loc` | FR-28; NFR-15 | Built |
| CMP-07 | Game feel | Pooled effects, screen shake, haptics, sound, camera follow | `GameEffects`, `LaserFlash`, `ShipFx`, `Haptics`, `AudioManager`, `CameraHandler` | FR-12–FR-14, FR-28; NFR-01, NFR-07, NFR-17, NFR-21 | Built |
| CMP-08 | Match manager and rules | Match phases, countdown, timer, scoring, round end, sudden death, next round, rematch restart | `MatchManager`, `MatchSnapshot`, `MatchRules` | FR-10, FR-15–FR-17, FR-25; NFR-22 | Built |
| CMP-09 | Rematch votes | READY votes from clients, count sent to everyone | `RematchVotes` | FR-19 | Built |
| CMP-10 | Match statistics | The local player's kills, deaths, shots, accuracy, favourite item, title; the source of the uploaded result | `MatchStats` | FR-18, FR-25 | Built |
| CMP-11 | Ship control | Look direction, firing and recoil, ammo reload, straight dash with stamina, aim guide and aim assist | `ShipController`, `ShipInputHandler`, `ShipMovement`, `ShipCombat`, `ShipArcDash`, `ShipAbilities`, `ShipAimGuide` | FR-12, FR-13, FR-21 | Built |
| CMP-12 | Health, damage, pilot state | Damage, shield, spawn protection, Classic pilot and rebuild | `Health` | FR-15–FR-17 | Built |
| CMP-13 | Power-up system | Spawn points, pickup, the seven power-ups and their effects | `ItemSystem`, `ShipPowerUpInventory`, `PowerUpPickup`, `BlackHoleView` | FR-14 | Built |
| CMP-14 | Projectiles | Bullet and missile flight, hit detection on the host, lifetime | `ProjectileBase`, `BulletNetwork`, `MissileBullet` | FR-12, FR-31 | Built (ricochet Planned) |
| CMP-15 | Bot AI | Decision cycle, sensing, aiming with lead, items, dash; 6-state FSM (ST-1) | `BotBrain`, `Bots`, `BotProfile` | FR-04, FR-21–FR-23, FR-31, FR-32; NFR-01, NFR-20 | Partial (FSM rewrite Planned) |
| CMP-16 | Maps and arena | Map list and next-map order, arena size by player count, decoration | `MapCatalog`, `ArenaBounds`, `MapDecorator`, `WoodenCrate` | FR-10, FR-11, FR-16 | Built |
| CMP-17 | Local settings and profile | PlayerPrefs for settings, pilot name, skin | `GameSettings`, `PlayerProfile`, `ShipSkins` | FR-01, FR-02, FR-28; NFR-01, NFR-10 (frame-rate cap) | Built |
| CMP-18 | Balance data | ScriptableObjects for ship, power-up and projectile values; planned bot, match and dash values | `ShipStatsSO`, `PowerUpSO`, `PowerUpDatabaseSO`, `ProjectileDatabaseSO`, `MissileStatsSO`, `ShipSkinDatabaseSO`; planned `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` | FR-22; NFR-20 | Partial (decision O-6) |
| CMP-19 | Network session | Unity Services start, one `NetworkManager` per session, spawning players and bots, respawn, leaving a session | `NetworkBootstrap`, `NetworkManagerGuard`, `PlayerSpawner`, `SessionExit` | FR-04–FR-06, FR-11, FR-20, FR-24; NFR-02, NFR-04, NFR-05, NFR-06, NFR-07, NFR-17, NFR-22 | Built (O-5, O-12 changes Planned) |
| CMP-20 | Lobby and Relay client | Create, list, join, quick-join and leave rooms; room data; heartbeat and polling; Relay allocation and join; starting an online match | `LobbyManager`, `RelayManager`, `GameSessionManager` | FR-07–FR-11, FR-23, FR-32; NFR-06 | Built |
| CMP-21 | Ship network state | Pilot name, skin and bot ID as NetworkVariables; input sending; position and velocity snapshots | `ShipNetwork`, `PlayerSnapshot` | FR-02, FR-12; NFR-04, NFR-12 | Built |
| CMP-22 | Backend API client | Anonymous sign-in, profile, match upload, history, leaderboard over HTTPS with a 10 s timeout | planned `ApiClient` | FR-03, FR-25–FR-27, FR-30, FR-33; NFR-06, NFR-13, NFR-16 | Planned |
| CMP-23 | Local match history and sync queue | Saves every finished match to one JSON file before any upload; each record keeps its upload state, so the file is also the queue | planned `MatchHistoryStore` | FR-25, FR-26, FR-33; NFR-14 | Planned |
| CMP-24 | Unity Gaming Services | Authentication, Lobby, Relay | package `com.unity.services.multiplayer` | FR-07–FR-11; NFR-06, NFR-19 | Built |
| CMP-25 | Backend service | Supabase Auth, REST, Postgres with Row Level Security | outside the repository | FR-03, FR-25–FR-27, FR-30, FR-33; NFR-06, NFR-16, NFR-19 | Planned |
| CMP-26 | LLM provider | AI Coach tips, called only by the backend | — | AI-04 | Future |

Three requirements belong to the build as a whole rather than to one component: NFR-03 (APK size) and NFR-08 (Android API levels, ARM64) are set in the Player Settings and the IL2CPP build, and NFR-17 (no crash in 10 matches) is a property of every component together, with CMP-07 (effect pool) and CMP-19 (clean session shutdown) as the two that matter most. Chapter 7 (Table 7.2) traces every NFR to its components and test method.

---

## 4.5 Sequence Diagrams

Six sequence diagrams cover the main flows: getting into an online match (SD-1), the core action of the game (SD-2), the AI (SD-3), the backend (SD-4), the most likely failure (SD-5) and getting into a LAN match with no Internet (SD-6). Participants are named after the real classes; Planned classes are marked.

### SD-1 Create and join an online room through Relay (UC-05, UC-06, UC-07)

**Figure 4.5 — SD-1 Create and join an online room**

```mermaid
sequenceDiagram
    autonumber
    actor H as Host player
    participant HL as Host app: LobbyScreen, LobbyManager
    participant HS as Host app: GameSessionManager, RelayManager, NGO
    participant UL as Unity Lobby
    participant UR as Unity Relay
    participant CL as Client app: LobbyManager, RelayManager, NGO
    actor C as Client player
    Note over HL,CL: Both apps are signed in anonymously (NetworkBootstrap). Today at launch, after O-5 when the online lobby opens
    H->>HL: CREATE with room name, max players, public or private
    HL->>UL: CreateLobbyAsync with room data: map, bots, mode, bot level, time, StartedGame = 0
    UL-->>HL: lobby and lobby code
    loop every 15 s while hosting
        HL->>UL: SendHeartbeatPingAsync
    end
    C->>CL: type the code, JOIN
    CL->>UL: JoinLobbyByCodeAsync
    UL-->>CL: lobby with players and room data
    loop every 1.1 s while in the room
        CL->>UL: GetLobbyAsync
        UL-->>CL: room data and players
    end
    H->>HL: START
    HL->>HS: HostStartGame()
    HS->>UR: CreateAllocationAsync(7)
    UR-->>HS: allocation
    HS->>UR: GetJoinCodeAsync
    UR-->>HS: Relay join code
    HS->>HS: SetRelayServerData, StartHost, bots and rules from the room data
    HS->>UL: SetRelayCode: UpdateLobbyAsync with StartedGame = join code, members only
    HS->>HS: NGO SceneManager.LoadScene(map) for every peer
    CL->>UL: GetLobbyAsync (next poll)
    UL-->>CL: StartedGame = join code
    CL->>UR: JoinAllocationAsync(join code)
    UR-->>CL: join allocation
    CL->>CL: SetClientRelayData, StartClient
    CL->>UR: connect over UDP
    UR->>HS: forward the connection
    HS-->>CL: accept, load the same map, spawn the client's ship (PlayerSpawner)
    alt a Lobby or Relay call fails
        HS-->>H: message on the room screen, the room stays open
    end
```

How to read it: the Lobby carries only the *setup* (room data, then the join code); the game itself goes through Relay. The join code is visible only to members, so a stranger browsing public rooms cannot connect to a match in progress. Error paths: a failed `CreateAllocationAsync` makes `CreateRelay` return `"0"` and the host stays in the room; a lobby that disappears (`LobbyNotFound`) raises `OnKickedFromLobby` and the client returns to the room list (UC-06 error flows in chapter 2).

### SD-2 One shot synchronised through the host (UC-08, FR-12)

**Figure 4.6 — SD-2 One shot synchronised through the host**

```mermaid
sequenceDiagram
    autonumber
    actor P as Client player
    participant CI as Client: MobileControls, ShipInputHandler, ShipNetwork
    participant HC as Host: ShipCombat
    participant HB as Host: BulletNetwork (ProjectileBase)
    participant HH as Host: Health, ShipNetwork, MatchManager
    participant AP as Every peer, host included
    P->>CI: thumb on FIRE, aim from the joystick
    CI->>HC: ShootServerRpc(target)
    Note over HC: Checks: countdown over, ship is not a pilot (a pilot gets thrust instead), Ammo above 0
    HC->>HC: Ammo.Value minus 1 (NetworkVariable)
    HC->>HB: Instantiate at the nose, NetworkObject.Spawn, Init(target, shooter ID)
    HB->>AP: InitClientRpc(direction, owner): velocity 20 units/s, shooter's colour
    HC->>AP: ShootClientRpc(target, PlayerSnapshot)
    AP->>AP: SyncPlayerSnapshot, ApplyRecoil (impulse 8 against the aim), muzzle flash, sound, MatchStats.ShotFired
    HC-->>AP: Ammo update at the next tick (ammo ring on FIRE)
    Note over HB: Host physics only: OnTriggerEnter2D or OnCollisionEnter2D
    alt the bullet hits a ship that is not protected
        HB->>HH: TakeDamage(1, shooter ID)
        HH->>HH: a shield absorbs the hit, otherwise CurrentHealth minus 1
        HH-->>AP: CurrentHealth or HasShield update (sparks, flash, vibration on the victim's phone)
        HB->>AP: ServerSyncPlayerSnapshot of the hit ship
        opt health reaches 0
            HH->>HH: HandleDeath: Classic hull ejects the pilot, otherwise OnPlayerDied
            HH->>AP: KillFeed and MatchState named messages
        end
    else it hits a wall, or its 2 s lifetime ends
        HB->>HB: Despawn
    end
    HB->>AP: bullet removed on every peer
```

How to read it: the client sends an *intention* (step 2); everything after it is decided by the host. A client cannot fire without ammo, during the countdown or as a pilot, because those checks run only on the host. When the host itself fires, step 2 is a local call and the shot is visible in the same frame (NFR-18 ≤ 100 ms on the host); a client sees it about one round trip later. The recoil is applied by every peer from the same snapshot, so every screen moves the ship the same way.

### SD-3 Bot decision cycle (UC-18, FR-21, FR-22)

**Figure 4.7 — SD-3 Bot decision cycle**

```mermaid
sequenceDiagram
    autonumber
    participant U as Unity player loop, host only
    participant B as BotBrain
    participant W as World queries: MatchManager, Physics2D, ItemSystem
    participant S as Ship server calls: ShipMovement, ShipCombat, ShipArcDash, ShipPowerUpInventory
    loop every frame while MatchManager.IsPlaying
        U->>B: Update()
        opt decision cycle due: Easy 0.25 s, Normal 0.12 s, Hard 0.07 s (Table 2.28)
            B->>W: FindNearestEnemy, HasLineOfSight (Linecast), WallAhead (Raycast), TryGetNearestPickup
            W-->>B: enemy, distance, visible or not, nearest power-up, own ammo and health
            B->>B: choose the state of ST-1 by priority: Evade, Reload, Attack, Collect, Chase, Roam
            B->>B: aim at P + V·t·leadFactor, plus the level's aim error
            opt the state uses the held item
                B->>S: TryConsumePowerUpServerRpc()
            end
            opt the state dashes: to dodge, close in or escape
                B->>S: ServerTryActivateServerRpc(args)
            end
        end
        B->>S: SetLookDirectionServerRpc(lookDirection)
        opt a shot is pending, the nose is within 14 degrees of the aim and the shot delay has passed
            B->>S: ShootServerRpc(target)
        end
    end
    Note over B,S: From here the shot follows SD-2 from step 3: the same checks as a human's input. The bot never moves its Rigidbody or edits its ammo (AC-21.1)
```

How to read it: the bot *thinks* on a decision cycle and *acts* every frame, which keeps its cost on the host small (NFR-01) while its aim stays smooth. It senses only what a player could see: a `Linecast` against walls decides line of sight (AC-21.9). Today `Think()` is a priority list rather than named states, without Evade, its cycles are 0.25/0.12/0.07 s and its lead uses distance ÷ bullet speed instead of the quadratic of AC-21.4; the FSM rewrite with `BotProfileSO` changes exactly the "choose the state" and "aim" steps (section 7.3).

### SD-4 Match result saved offline and synced (UC-14, FR-25) — Planned

**Figure 4.8 — SD-4 Match result saved offline and synced**

```mermaid
sequenceDiagram
    autonumber
    participant HM as Host: MatchManager
    participant MM as This phone: MatchManager and MatchHud
    participant MS as MatchStats
    participant HS as MatchHistoryStore (Planned)
    participant AC as ApiClient (Planned)
    participant SA as Supabase Auth
    participant API as Backend REST API
    HM->>MM: MatchState with the match ID the host created at the start (API-20, decision O-15)
    HM->>MM: MatchState, phase Ended
    MS-->>HS: local player's result: mode, score, kills, deaths, shots, hits, favourite item
    HS->>HS: append the record (match ID, sync state pending) to match-history.json before any upload
    HS->>AC: Flush() after a match, at launch, and when the network comes back
    alt no network
        AC-->>HS: keep the record pending, try again later
    else network available
        opt no session yet
            AC->>SA: anonymous sign-in (API-01)
            SA-->>AC: session, kept in app-private storage
        end
        AC->>API: POST rpc/submit_match_result (API-04): match ID, result, bearer token, 10 s timeout
        alt 200 stored, or 409 already stored
            API-->>AC: stored
            AC->>HS: mark the record synced
        else 401
            API-->>AC: access token expired
            AC->>SA: refresh the session (API-10), then retry once
        else 429, 5xx or timeout
            API-->>AC: try later
            AC->>HS: keep it pending, retry with a growing delay
        else 400 or 403
            API-->>AC: record rejected
            AC->>HS: mark it rejected: kept in local history as not synced, never retried
        end
    end
```

How to read it: the result is written to the phone *before* any network call, so a crash, airplane mode or a dead backend loses nothing (offline-first, NFR-14). Every phone of the match uploads its own player's result, because only it knows its `MatchStats`, but all of them use the **same match ID**, created by the host when the match starts and sent in `MatchState` (decision O-15); the backend therefore stores one match with one result row per signed-in player. The pair (match ID, player) is the key of the result row, so a retry after a lost response returns 409 and never stores a duplicate (AC-25.3). On 401 the app *refreshes* the session instead of signing in again, because a new anonymous sign-in would create a new, empty profile. Chapter 5 gives the payload, the tables it lands in and the full error handling (sections 5.4, 5.5.4, 5.6).

### SD-5 Connection lost during a match (UC-13, FR-24)

**Figure 4.9 — SD-5 Connection lost during a match**

```mermaid
sequenceDiagram
    autonumber
    participant H as Host app
    participant T as Client: UnityTransport
    participant N as Client: NetworkManager
    participant HUD as Client: MatchHud
    participant X as Client: GameSessionManager, LobbyManager, SessionExit
    actor C as Client player
    Note over H: The host loses Wi-Fi, quits, or stays in the background (NFR-22)
    loop heartbeat after 500 ms of silence
        T--xH: no answer
    end
    Note over T: Disconnect timeout: 30 s in today's scenes, 5 s after O-12 (FR-24, NFR-04)
    T->>N: transport disconnect
    N->>HUD: OnClientDisconnectCallback(LocalClientId), DisconnectReason
    HUD->>C: HOST LEFT panel with the reason and Back to the lobby in 6
    loop every frame, unscaled time
        HUD->>C: countdown text
    end
    HUD->>X: after 6 s or BACK: QuitGame, LeaveLobby
    X->>X: SessionExit.Leave: NetworkManager.Shutdown, load LobbyScene
    X-->>C: lobby screen, no crash (AC-24.2)
    alt another player leaves instead, the link to the host is fine
        N->>HUD: OnClientDisconnectCallback(that client's ID)
        HUD->>C: toast with the player's name for 4 s, the match goes on (AC-24.3)
    end
```

How to read it: the client cannot tell a host that quit from a host behind a dead Wi-Fi; both look like silence, which is why the disconnect timeout alone decides how fast the panel appears. The panel runs on unscaled time so it also works from a paused Practice menu, and `SessionExit.IsLeaving` stops a player's own *leave* from being shown as "host left".

### SD-6 Host and join a LAN room on the same Wi-Fi (UC-03, UC-04, FR-05, FR-06)

**Figure 4.10 — SD-6 Host and join a LAN room**

```mermaid
sequenceDiagram
    autonumber
    actor HP as Host player
    participant HD as Host: LAN dialog (LobbyScreen)
    participant HN as Host: NetworkManager, UnityTransport
    participant HR as Host: LanRoom, LanDiscovery
    participant CD as Client: LAN dialog, LanDiscovery
    participant CN as Client: NetworkManager, LanRoom
    actor CP as Joining player
    HP->>HD: HOST A ROOM
    HD->>HN: StartHost, listen on every interface, port 7777
    HD->>HR: LanRoom.OpenAsHost, LanDiscovery.StartAnswering
    CP->>CD: open LAN PLAY
    loop every 2.5 s while the dialog is open (API-31)
        CD->>HR: UDP 47777 ASTRO_CLASH_FIND_1 to each address of the /24, loopback, broadcast
        HR-->>CD: ASTRO_CLASH_ROOM_1, host name, players, bots, match summary, port
        CD->>CP: room list, a room silent for 7 s is dropped
    end
    CP->>CD: JOIN on the friend's room
    CD->>CN: StartClient to the host's address, port 7777; LanRoom.OpenAsClient
    alt connected within 15 s
        HN-->>CN: connection approved
        CN->>HR: LanHello with the pilot name (API-30)
        HR->>HR: clean the name as in FR-01
        loop on every join, leave, hello or settings change, and at least every 1 s
            HR->>CN: LanRoster: names in join order, bots, match summary (API-30)
            CN->>CP: player list, Waiting for the host to start...
        end
        HP->>HR: START, with at least one other player or one bot
        HR->>HN: LAUNCHING..., fade, NetworkManager.SceneManager.LoadScene(selected map)
        HN-->>CN: same map loaded on every phone, ships spawn (UC-07 step 7)
    else no answer within 15 s, or the session is full (8 ships)
        CN->>CN: Shutdown
        CN->>CP: Could not reach the host. Check the IP and that both devices are on the same Wi-Fi.
    end
```

How to read it: finding a room (API-31) happens outside Netcode, with plain UDP text on port 47777, so a phone can list rooms before any session exists; nothing in it needs the Internet (NFR-05). Once a client has connected on port 7777, the waiting room is kept by two named messages over the same Netcode connection the match will use (API-30): the client sends its name once, and the host, which owns the room, sends the whole roster to everybody. The host stays the only authority, exactly as in the match (section 4.2), and START loads the map through Netcode's scene manager, so every phone arrives in the same scene.

---

## 4.6 State Diagrams

### ST-1 Bot finite state machine (AI-01, FR-21) — Partial

The bot is a finite state machine with six states (decision 4 in Appendix B). Every decision cycle it checks the conditions in a fixed **priority order**, highest first: **Evade → Reload → Attack → Collect → Chase → Roam**. Evade can interrupt any state, so Figure 4.11 draws the other five inside one composite state. Wall avoidance (shooting at a wall the ship is about to hit, so the recoil brakes it) is a steering rule used in every state, not a state of its own.

**Figure 4.11 — ST-1 Bot finite state machine**

```mermaid
stateDiagram-v2
    [*] --> Play: spawned, first shot after 0.8 to 1.6 s
    state Play {
        [*] --> Roam
        Roam --> Chase: enemy visible beyond engage range
        Roam --> Attack: enemy visible within engage range
        Roam --> Collect: power-up closer than any enemy, hand empty
        Chase --> Attack: within engage range with line of sight
        Chase --> Roam: target no longer visible
        Attack --> Chase: target beyond engage range
        Attack --> Roam: target destroyed or hidden
        Collect --> Roam: picked up or taken by another ship
        Collect --> Attack: enemy within engage range with line of sight
        Roam --> Reload: ammo 0
        Chase --> Reload: ammo 0
        Attack --> Reload: ammo 0
        Reload --> Roam: ammo back to 2
    }
    Play --> Evade: bullet predicted to hit within 0.5 s and the level's dodge roll passes
    Evade --> Play: no hit predicted, states re-checked by priority
    Play --> [*]: ship destroyed or pilot killed
    Evade --> [*]: ship destroyed or pilot killed
```

While its ship is a pilot (Classic), a bot cannot shoot, so every visible enemy counts as a threat: it stays in Evade or Roam and uses FIRE only as thrust away from danger, as today's code does. In a development build each bot shows its state name above its ship (AC-21.8), which is how the FSM is tested and demonstrated.

### ST-2 Match phases (FR-15, FR-16, FR-17, FR-19)

The phase is kept by `MatchManager` in `MatchPhase` (`Waiting`, `Playing`, `Ended`). Figure 4.12 opens `Playing` into its countdown and fight, and `Ended` into its outcomes, because the HUD and the rules behave differently in each.

**Figure 4.12 — ST-2 Match phases**

```mermaid
stateDiagram-v2
    [*] --> Waiting: map scene loaded
    Waiting --> Countdown: first ship registers (StartMatch)
    Countdown --> Fight: 3 s pass, FIGHT shown
    Fight --> MatchOver: Quick Match timer reaches 0
    state RoundEnd <<choice>>
    Fight --> RoundEnd: Classic, one ship or none left for 1 s (EndRound)
    RoundEnd --> MatchOver: unique top score of 5 or more, or the sudden-death finalist survives
    RoundEnd --> NextRound: no winner yet, or a tie at 5 or more (only the tied players play on)
    NextRound --> Waiting: host taps NEXT ROUND, the next map loads
    MatchOver --> Countdown: host taps PLAY AGAIN after READY votes (RestartRoutine)
    MatchOver --> [*]: players leave (SessionExit)
    note right of Countdown
        Countdown and Fight are MatchPhase.Playing.
        NextRound and MatchOver are MatchPhase.Ended.
    end note
```

During Countdown players can aim but not shoot (`ShootServerRpc` returns while `IsCountingDown`) and bots wait (`IsPlaying` is false). The host broadcasts `MatchState` at every phase change, every second of the Quick Match timer and, in Classic, as a periodic keep-alive, so a client that missed a message catches up within a second.

## 4.7 Technology Choices

### 4.7.1 Every technology and the options rejected

**Table 4.5 — Technology choices** (each row: what was chosen, what was rejected, why)

| Concern | Chosen | Rejected options | Why chosen, and why the others were rejected | Serves |
| --- | --- | --- | --- | --- |
| Engine | Unity 6000.3.26f1, URP 2D | Godot 4; Flutter + Flame; React Native; native | Godot is free and light, but has no first-party lobby or relay service for phones behind NAT, and the team's code is in Unity | FR-12–FR-17; NFR-01 |
| Multiplayer library | Netcode for GameObjects 2.13.3 | Mirror; Photon Fusion or PUN; Fish-Net | NGO is Unity's own, works with Unity Transport, Lobby and Relay in one package, and runs the same code on LAN and online. Photon has its own cloud and room model, so LAN play and Relay would be two code paths, and its free tier caps concurrent users. Mirror and Fish-Net need a third-party relay for play across networks | FR-05–FR-11, FR-23 |
| Network topology | Host-authoritative listen server (section 4.2) | Dedicated server; peer-to-peer lockstep | A dedicated server costs money, needs hosting and cannot exist offline. Lockstep needs a deterministic simulation, and Unity's 2D physics is not guaranteed to give identical results on different phones | FR-04–FR-06, FR-21; NFR-05 |
| Play across networks | Unity Relay with Unity Lobby | Port forwarding to the host's IP; Photon cloud; an own matchmaking server | Phones on mobile data or campus Wi-Fi are behind NAT and cannot accept connections; Relay forwards packets without opening ports, and Lobby gives room lists and codes. An own server would add hosting and security work for no gain | FR-07–FR-09; NFR-04 |
| Backend (decision O-4) | Supabase: Postgres, Auth, auto-generated REST, Row Level Security, Edge Functions | Firebase (Firestore); an own Node.js server; Unity Cloud Save and Leaderboards | Relational tables fit the match and participant data and a leaderboard query (chapter 5); anonymous sign-in is built in; Row Level Security lets the app talk to the database safely with only the publishable key; nothing to host; plain HTTPS, so no native SDK in the APK (NFR-03). Firestore makes aggregate leaderboard queries harder and its Unity SDK adds native libraries; an own server puts hosting, uptime and security on the team; Unity's services would lock the data model to Unity and keep the rules of an upload out of the team's hands. With Supabase the business rules run on the server, in Postgres functions (`submit_match_result` with its rate limit and plausibility check, `get_leaderboard`, `delete_my_account`) behind Row Level Security: this is the backend's domain layer, and the REST contract in front of it is the team's own (chapter 5, section 5.5) | FR-03, FR-25–FR-27; NFR-06, NFR-13 |
| HTTP client (Planned) | `UnityWebRequest` with JSON | A community Supabase C# SDK | Built into Unity, works with IL2CPP on Android and iOS, no extra dependency to audit; the REST calls are few (API-01–API-07, API-09–API-11) | FR-03, FR-25–FR-27 |
| Local storage | `PlayerPrefs` for small settings; one JSON file for the history, which is also the upload queue (Planned) | SQLite; Realm | The data is small (settings, at most a few hundred match records) and read whole. SQLite needs a native plugin per platform and a schema migration story; MongoDB deprecated the Realm SDKs in 2024 | FR-01, FR-02, FR-25, FR-26, FR-28; NFR-14 |
| Balance data | ScriptableObjects (`ShipStatsSO` today; `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` planned) | Constants in scripts; remote config | Values are tuned in the Editor without touching code and reviewed as assets (project rule, decision O-6). Constants mix tuning with logic; remote config needs a network and would break NFR-05 | FR-22; NFR-20 |
| UI technology | uGUI canvases built from code (`PixelUI`) with TextMeshPro and the VT323 font | UI Toolkit; screens laid out by hand in scenes and prefabs | Building screens in code keeps one pixel style, merges cleanly in Git (scenes and prefabs are not edited by hand in this project) and makes localization and button scaling one code path. UI Toolkit's runtime styling of pixel fonts and the team's experience were weaker | FR-28, FR-29; NFR-09, NFR-11, NFR-15 |
| Input | Input System 1.20 with on-screen controls (`MobileControls`) | Legacy Input Manager | Multi-touch and on-screen sticks are first-class; the old Input Manager is kept by Unity only for compatibility | FR-12–FR-14; NFR-18 |
| Architecture pattern | Three layers with observable state (section 4.3) | Full MVVM framework; Entity Component System (DOTS) | The lecture's three layers map directly to Unity folders, and events give MVVM's one-way data flow without a binding framework. ECS performs better with thousands of entities; a match has at most 8 ships and a few hundred bullets, and NGO for ECS is a different package | Rubric 2.2; NFR-20 |
| AI technique | Finite state machine with hand-tuned parameters | Behaviour tree; machine learning with ML-Agents (AI-05) | Six states with clear transitions are easy to test (AC-21.8 overlay) and to explain in the defense; a behaviour tree adds a framework for little gain at this size; ML-Agents needs training time and gives behaviour that is hard to tune per level (Won't, chapter 2) | FR-21, FR-22 |
| LLM for the AI Coach (Future) | Called from a backend Edge Function only | Calling the LLM from the app | An API key in an app can be extracted from the APK; on the backend it stays secret (section 3.5) | AI-04; NFR-06 |

---

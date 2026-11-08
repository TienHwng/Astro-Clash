# Chapter 6 — UI/UX and Mockups

> A01 specification, criterion 1.6 (15 points). Written with `/a01-chapter 6` on 2026-11-04 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`). Every colour, size, label, message and timing below was read from `Assets/_Project/Scripts/UI/` (`PixelUI`, `PixelFont`, `LobbyScreen`, `MainMenu`, `MatchHud`, `MobileControls`, `SettingsPanel`, `GameMenu` and the others named in each table); Planned screens and states follow chapters 2 and 5.
> IDs come from the master tables in `outline.md` (SCR-01–SCR-19; SCR-09 is the launch screen since decision O-13; SCR-14 carries DELETE ONLINE DATA, FR-33). SCR-19 (LAN room) was added on 2026-11-04, when Khôi's LAN commit `60f1dfa` replaced typing an IP and port with a room finder and a waiting room; sections 6.1, 6.2.3, 6.5, 6.6 and 6.9.3 follow that code. Two new docs-vs-code items found while writing are listed as decisions O-16 (touch targets and text sizes) and O-17 (ship tints) in `outline.md` and `decisions.md`; both were decided on 2026-11-08 for A02.
> Contrast ratios and colour distances in sections 6.4 and 6.9 were computed by the agent from the hex tokens with the WCAG 2.2 relative-luminance formula, the Machado et al. (2009) colour-vision-deficiency matrices and CIEDE2000; task DRW-21 re-checks them on the mockups with WebAIM and a Figma simulator. Mockup images, the prototype link, the lo-fi photos and the usability results are `TODO(team)`.
> **A02 is accepted against this chapter** under criterion 2.3 (matches the mockups, handles loading/empty/error states, works across screen sizes).

This chapter specifies what the player sees and touches. Section 6.1 lays out the information architecture: every screen, how it is reached and how it is left. Section 6.2 draws the user flows from launch to the end of a match, including every error branch. Section 6.3 records the low-fidelity stage. Section 6.4 is the design system: units, colour, type, spacing and motion tokens and the states of every component. Section 6.5 specifies each of the 19 screens with its loading, empty and error states. Sections 6.6 and 6.7 hold the high-fidelity mockups and the clickable prototype. Section 6.8 maps the design to Material Design 3 and Apple's Human Interface Guidelines, and says where pixel art deviates and why. Section 6.9 is the accessibility checklist, section 6.10 the micro-interactions that give the game its feel, section 6.11 the usability evaluation, and section 6.12 lists where today's UI differs from this design.

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this design; *Planned* = not in code yet; *Decided for A02* = decided in O-16 or O-17 (2026-11-08) and built in A02; the build and the mockups still show today's values.

---

## 6.1 Information Architecture

Astro Clash is a landscape, full-screen game, so it does not use the bottom navigation bar of content apps. It keeps the rule behind that pattern, *3–5 primary destinations, always one tap away*, in a **hub-and-spoke** structure: the title screen (SCR-01) is the hub with five primary actions (PLAY, PRACTICE, TUTORIAL, SETTINGS and, Planned, HISTORY / LEADERBOARD); every secondary task opens as a **window** over the current screen (the lecture's "modal sheet for a temporary sub-task"); and a match is a separate full-screen **mode** whose only persistent control is the MENU button. Three rules hold everywhere:

1. **Back is predictable.** The Android Back button (Escape on PC) closes the top-most window; with nothing open in a match it opens the pause menu (`BackButton.cs`). Every window also has its own CLOSE, DONE, CANCEL or BACK button, because iPhones have no system Back button.
2. **Settings are never more than one tap away**: from the title screen, the lobby top bar and the in-match pause menu.
3. **Leaving a match always lands somewhere known**: Practice returns to the title screen, LAN and Online return to the lobby (`MainMenu.ShowOnNextVisit`, `SessionExit`).

**Table 6.1 — Screen inventory**

| ID | Screen | Kind | Opened from | Leads to | FR | Code | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| SCR-01 | Title screen (welcome window on first launch) | Full screen, hub | App launch; leaving a Practice match | SCR-02, SCR-05 (Practice), SCR-14, SCR-15, SCR-17, SCR-18 | FR-01, FR-03, FR-04 | `UI/Menu/MainMenu.cs` | Built (HISTORY / LEADERBOARD row Planned) |
| SCR-02 | Lobby: room list | Full screen | SCR-01 PLAY; leaving an online or LAN match | SCR-01, SCR-03, SCR-04, SCR-06, SCR-07, SCR-08, SCR-14, SCR-16 | FR-01, FR-07–FR-09 | `UI/Lobby/LobbyScreen.cs` (Browse view) | Built |
| SCR-03 | Create room dialog | Window | SCR-02 CREATE | SCR-04 | FR-07 | `LobbyScreen.BuildCreateDialog` | Built |
| SCR-04 | Room (waiting room) | Full screen (replaces the list in the right panel) | SCR-03; joining a room | SCR-05, SCR-09, SCR-02 | FR-07, FR-09–FR-11, FR-23, FR-32 | `LobbyScreen.ShowRoom` | Built |
| SCR-05 | Match settings panel | Window | SCR-04, SCR-06, SCR-19 (host), SCR-01 PRACTICE, offline SCR-02 PRACTICE | Back to its opener; SCR-09 (Practice START) | FR-04, FR-10, FR-22, FR-23, FR-32 | `UI/Menu/MatchSettingsPanel.cs` | Built (Practice use built 2026-11-07, decision O-5) |
| SCR-06 | LAN play dialog: rooms on this Wi-Fi, HOST A ROOM, join by address | Window | SCR-02 LAN PLAY (SAME WI-FI); SCR-19 when the room closes | SCR-05, SCR-19 | FR-05, FR-06, FR-10, FR-23 | `LobbyScreen.BuildLanDialog` | Built |
| SCR-07 | Ship skin picker | Window | SCR-02 loadout CHANGE | Back to SCR-02 | FR-02 | `UI/Menu/ShipSkinMenu.cs` | Built |
| SCR-08 | Map picker | Window | SCR-02 loadout CHANGE (host or no room) | Back to SCR-02 | FR-10 | `UI/Menu/MapSelectMenu.cs` | Built |
| SCR-09 | Launch screen (gameplay tip while the map loads) | Full-screen overlay | START in SCR-04 or SCR-05 (Practice); an online client when the host starts | SCR-10; back to the opener on failure | FR-04, FR-11 | `LobbyScreen.BuildLaunchOverlay`, `ShowLaunch` | Built |
| SCR-10 | Match HUD and touch controls | Full screen (game mode) | SCR-09 | SCR-11, SCR-12, SCR-13 | FR-12–FR-17, FR-21, FR-31 | `UI/Match/MatchHud.cs`, `PlayerStatusHud.cs`, `UI/Mobile/MobileControls.cs` | Built |
| SCR-11 | Pause menu | Window over the match | SCR-10 MENU or Back | SCR-10, SCR-14, SCR-16, controls layout editor; leave → SCR-01 or SCR-02 | FR-20 | `UI/Menu/GameMenu.cs` | Built |
| SCR-12 | Result screen | Window over the match | End of match or round | SCR-10 (rematch, next round); leave → SCR-01 or SCR-02 | FR-15, FR-16, FR-18, FR-19, FR-25 | `MatchHud` (ResultWindow) | Built (sync line Planned) |
| SCR-13 | Connection-lost panel | Window over the match, above everything | Losing the host | SCR-02 (button or after 6 s) | FR-24 | `MatchHud` (ConnectionLostPanel) | Built |
| SCR-14 | Settings | Window | SCR-01, SCR-02, SCR-11 | Back to its opener; control-hint preview (SCR-15) | FR-28, FR-30, FR-33 | `UI/Menu/SettingsPanel.cs` | Built (DELETE ONLINE DATA Planned) |
| SCR-15 | Tutorial and control hints | Window; overlay on the first match | SCR-01 TUTORIAL; first match; SCR-14 GUIDE | Back to its opener | FR-29 | `UI/Menu/TutorialPanel.cs`, `UI/Mobile/ControlHintOverlay.cs` | Built |
| SCR-16 | Power-up guide | Window | SCR-02 POWER-UPS, SCR-11 POWER-UPS | Back to its opener | FR-14, FR-29 | `UI/Menu/PowerUpGuideMenu.cs` | Built |
| SCR-17 | Match history | Window | SCR-01 HISTORY | SCR-01; empty state → SCR-05 (Practice) | FR-25, FR-26 | planned `UI/Menu/MatchHistoryPanel.cs` | Planned |
| SCR-18 | Leaderboard | Window | SCR-01 LEADERBOARD | SCR-01 | FR-27 | planned `UI/Menu/LeaderboardPanel.cs` | Planned (Should) |
| SCR-19 | LAN room (waiting room) | Window over the lobby | SCR-06 HOST A ROOM, a room's JOIN or the address JOIN | SCR-10 (host START); SCR-05 (host CHANGE); SCR-06 (LEAVE, room closed, host unreachable) | FR-05, FR-06, FR-10, FR-11, FR-23 | `UI/Lobby/LanRoom.cs` | Built |

Figure 6.1 draws the same structure as a navigation map. Solid arrows are built; dashed arrows are Planned. A box with a dashed outline is a screen drawn a second time: the windows that open from several places (SCR-14, SCR-16) appear next to each opener, and the screen a button goes back to is shown at the end of that button's arrow, so no line has to cross the whole map. Table 6.1 lists every entry and exit.

**Figure 6.1 — Navigation map of the screens**

```mermaid
flowchart TD
  launch([App launch]) --> S01["SCR-01 Title"]
  S01 -->|TUTORIAL| S15["SCR-15 Tutorial"]
  S01 -->|SETTINGS| S14a["SCR-14 Settings"]
  S01 -.->|HISTORY| S17["SCR-17 Match history"]
  S01 -.->|LEADERBOARD| S18["SCR-18 Leaderboard"]
  S01 -->|PLAY| S02["SCR-02 Lobby: room list"]
  S01 -.->|PRACTICE| S05["SCR-05 Match settings"]
  S17 -.->|PRACTICE on empty state| S05
  S02 -->|SHIP CHANGE| S07["SCR-07 Skin picker"]
  S02 -->|MAP CHANGE| S08["SCR-08 Map picker"]
  S02 -->|POWER-UPS| S16a["SCR-16 Power-up guide"]
  S02 -->|SETTINGS| S14b["SCR-14 Settings"]
  S02 -->|BACK| B01a(["back to SCR-01"])
  S02 -->|CREATE| S03["SCR-03 Create room"]
  S03 -->|CREATE| S04["SCR-04 Room"]
  S02 -->|JOIN / QUICK JOIN / row JOIN| S04
  S02 -->|LAN PLAY| S06["SCR-06 LAN dialog"]
  S06 -->|HOST A ROOM / JOIN| S19["SCR-19 LAN room"]
  S19 -->|LEAVE / room closed| B06(["back to SCR-06"])
  S04 -->|MATCH SETTINGS| S05
  S06 -->|CHANGE| S05
  S19 -->|CHANGE, host| S05
  S04 -->|START| S09["SCR-09 Launch screen"]
  S05 -.->|START in Practice| S09
  S09 --> S10["SCR-10 Match HUD"]
  S19 -->|host: START| S10
  S10 -->|MENU / Back| S11["SCR-11 Pause menu"]
  S10 -->|time up / round end| S12["SCR-12 Result"]
  S10 -->|host lost| S13["SCR-13 Connection lost"]
  S11 -->|RESUME| B10a(["back to SCR-10"])
  S11 -->|SETTINGS| S14c["SCR-14 Settings"]
  S11 -->|POWER-UPS| S16b["SCR-16 Power-up guide"]
  S11 -->|LEAVE| B02a(["back to SCR-02"])
  S11 -->|LEAVE from Practice| B01b(["back to SCR-01"])
  S12 -->|PLAY AGAIN / NEXT ROUND| B10b(["back to SCR-10"])
  S12 -->|LEAVE| B02b(["back to SCR-02"])
  S13 -->|BACK TO LOBBY or 6 s| B02c(["back to SCR-02"])
  classDef again stroke-dasharray: 5 4,fill:#ffffff
  class S14b,S14c,S16b,B01a,B01b,B02a,B02b,B02c,B06,B10a,B10b again
```

---

## 6.2 User Flows

A user flow is the path a player takes to finish one task; every arrow is a place where the player may hesitate or give up, so each one below has a screen, a feedback and an error branch. Figure 6.2 is the whole journey from launch to the end of a match; Figures 6.3–6.6 open each part with its error branches. Diamonds are decisions, rounded boxes are states the system shows, and the red-labelled branches are errors. In Figure 6.2 a rounded box with a dashed outline is a step the flow returns to, drawn where the flow goes back instead of as a long arrow.

### 6.2.1 Main flow: launch to the end of a match

**Figure 6.2 — Main user flow from launch to the end of a match**

```mermaid
flowchart LR
  subgraph S1["Before the match"]
    direction TB
    A([Launch]) --> B{"Name saved on this phone?"}
    B -- no --> C["Welcome window: suggested name Player####"]
    C -->|LATER| T["Title screen (SCR-01)"]
    B -- yes --> T
    C -->|PRACTICE FIRST| P["Practice setup (SCR-05)"]
    T -->|PRACTICE| P
    T -->|PLAY| L["Lobby (SCR-02)"]
    L --> M{"How to play?"}
    M -->|QUICK JOIN or JOIN| R["Room (SCR-04)"]
    M -->|CREATE| R
    M -->|LAN PLAY| N["LAN dialog (SCR-06)"]
    N -->|HOST A ROOM or JOIN| NR["LAN room (SCR-19): players, bots, settings"]
    P -->|START| G["Launch screen with tip (SCR-09)"]
    R -->|host: START| G
    G --> GO(["the match starts"])
    NR -->|"host: START (screen fades)"| GO
  end
  subgraph S2["The match"]
    direction TB
    H["Countdown 3-2-1, FIGHT! (SCR-10)"] --> I["Play: aim, fire, dash, power-ups"]
    I --> J{"Match over?"}
    J -- "no: Classic round ends" --> H2(["next round: back to the countdown"])
    J -- yes --> K["Result screen (SCR-12): winner, scores, own stats; result saved"]
    K --> Q{"Again?"}
    Q -->|"PLAY AGAIN / READY"| H3(["back to the countdown"])
    Q -->|LEAVE| X{"Practice?"}
    X -- yes --> T2(["back to the Title screen (SCR-01)"])
    X -- no --> L2(["back to the Lobby (SCR-02)"])
  end
  S1 --> S2
  classDef again stroke-dasharray: 5 4,fill:#ffffff
  class GO,H2,H3,T2,L2 again
```

**Table 6.2 — Main flow: steps, feedback and effort**

| Step | Screen | What the player does | What the game shows | FR | Taps (fewest) |
| --- | --- | --- | --- | --- | --- |
| 1 | SCR-01 | Opens the app | Title within NFR-02 (≤ 4 s); welcome window on the first launch only | FR-01 | 0 |
| 2 | SCR-01 welcome | Keeps or types a name, taps PRACTICE FIRST | Name saved; Practice setup opens with defaults | FR-01, FR-04 | 1 (keeping the suggested name) |
| 3 | SCR-05 | Taps START | Launch screen with a tip | FR-04 | 1 |
| 4 | SCR-09 → SCR-10 | Waits | Map loads, control hints on the first match, 3-second countdown | FR-11, FR-17, FR-29 | 0 |
| 5 | SCR-10 | Plays | HUD, haptics and effects (section 6.10) | FR-12–FR-17 | — |
| 6 | SCR-12 | Reads the result, taps PLAY AGAIN or LEAVE | Result within 1 s of time-up (AC-18.1); record saved locally | FR-18, FR-19, FR-25 | 1 |
| Online alternative | SCR-01 → SCR-02 → SCR-04 | PLAY, QUICK JOIN | "Looking for a match...", then the room; the host starts | FR-09 | 2 to be in a room |

From a fresh install to a running practice match is **two taps**, and from the title screen to an online room is also two, which serves the problem statement of chapter 1 ("a PvP game that starts in under a minute, needs no account"). The usability test of section 6.11 times these paths (tasks U-1 and U-2).

### 6.2.2 Online room flow and its errors

**Figure 6.3 — Online room flow with error branches**

```mermaid
flowchart TD
  A["Lobby opens (SCR-02)"] --> B{"Online services ready?"}
  B -- "not yet" --> C["List area: Connecting to online services..."]
  C --> B
  B -- "no Internet after 10 s (Planned)" --> C2["Offline state: No Internet connection. LAN PLAY and PRACTICE still work. RETRY"]
  B -- yes --> D{"Any open room?"}
  D -- no --> E["Empty state: No open lobbies yet. Create one!"]
  D -- yes --> F["Room rows: name, mode, map, players, JOIN"]
  E -->|CREATE| G["Create room window (SCR-03)"]
  F -->|JOIN| H["Status: Joining..."]
  A -->|"code + JOIN"| H
  A -->|QUICK JOIN| Q["Status: Looking for a match..."]
  Q -- "no room found" --> G2["A new room is created for the player"]
  G -->|CREATE| G3["Status: Creating the lobby..."]
  H --> I{"Joined?"}
  I -- yes --> R["Room (SCR-04)"]
  G2 --> R
  G3 --> R
  I -- "error" --> J["Status line: Could not join that lobby. / Could not join with that code. / The lobby is no longer available."]
  J --> A
  R -->|"host: START"| S["Launch screen (SCR-09)"]
  R -->|"kicked or room closed"| K["Back to the list: You are no longer in that lobby."]
  S -- "map loaded" --> M["Match (SCR-10)"]
  S -- "Relay fails or 25 s pass" --> T["Back to the room: The game did not start. Check your connection and try again."]
```

### 6.2.3 Practice and LAN flows and their errors

Practice (Offline vs Bot) never touches the network (NFR-05); LAN needs only the shared Wi-Fi. Figure 6.4 shows both, with the Practice setup of decision O-5 (built on 2026-11-07: PRACTICE opens it before the match).

**Figure 6.4 — Practice and LAN flow with error branches**

```mermaid
flowchart TD
  T["Title (SCR-01)"] -->|PRACTICE| P["Practice setup (SCR-05): mode, length, bots 1-7, level"]
  P -->|START| P1{"Local host started?"}
  P1 -- yes --> G["Launch screen: PRACTICE + tip (SCR-09)"]
  P1 -- no --> P2["Title status: Could not start practice. Try again in a moment."]
  L["Lobby (SCR-02)"] -->|"LAN PLAY (SAME WI-FI)"| N["LAN dialog (SCR-06): rooms found on this Wi-Fi, HOST A ROOM, address"]
  N -->|HOST A ROOM| H1{"Port 7777 free?"}
  H1 -- no --> H2["In dialog: Could not host. Is the port already in use?"]
  H1 -- yes --> R["LAN room (SCR-19), host: Waiting for players to join..."]
  R -->|"a player or a bot is in: START"| G2["Room title LAUNCHING..., screen fades"]
  N -->|"JOIN on a listed room"| J1["LAN room (SCR-19), guest: Connecting to the host..."]
  N -->|"JOIN by address"| J0{"Full IPv4 address?"}
  J0 -- no --> J5["In dialog: Type the host's full address, shown in its LAN room."]
  J0 -- yes --> J1
  J1 --> J2{"Host reached within 15 s?"}
  J2 -- no --> J3["Dialog again: Could not reach the host. Check the IP and that both devices are on the same Wi-Fi."]
  J2 -- yes --> W["Waiting for the host to start..."]
  W -->|host leaves| J4["Dialog again: The host closed the room."]
  W -->|host starts| M["Match (SCR-10)"]
  G --> M
  G2 --> M
```

### 6.2.4 In-match flow

**Figure 6.5 — In-match flow from countdown to result**

```mermaid
flowchart TD
  A["Countdown 3-2-1 (aim only)"] --> B["FIGHT! 0.5 s spawn protection"]
  B --> C["Playing"]
  C -->|"MENU or Back"| D["Pause menu (SCR-11)"]
  D --> D1{"Only human in the match?"}
  D1 -- "yes (Practice)" --> D2["Game frozen, note: game paused"]
  D1 -- no --> D3["Match keeps running behind the menu"]
  D2 -->|RESUME| C
  D3 -->|RESUME| C
  D -->|LEAVE| Z["Title (Practice) or lobby"]
  C -->|"Quick Match: ship destroyed"| E["RESPAWNING, back after 3 s"]
  E --> C
  C -->|"Classic: hull destroyed"| F["Pilot ejected, rebuilds after 4 s unless shot"]
  F --> C
  F -->|"pilot shot"| F2["ELIMINATED, then SPECTATING until the round ends"]
  C -->|"another player leaves"| G["Toast 4 s: <name> left the match"]
  G --> C
  C -->|"host lost (≤ 5 s, NFR-04)"| H["HOST LEFT panel (SCR-13): Back to the lobby in 6..."]
  H -->|"BACK TO LOBBY or 6 s"| L["Lobby (SCR-02)"]
  C -->|"time up / round won / target score"| R["Result (SCR-12)"]
  R --> R0["Record saved on the phone; upload queued (FR-25)"]
  R -->|"host: PLAY AGAIN / NEXT ROUND"| A
  R -->|"client: READY"| R2["You are ready. Waiting for the host..."]
  R2 --> A
  R -->|LEAVE| Z
```

### 6.2.5 Profile, settings, history and leaderboard flows

**Figure 6.6 — Profile, settings, history and leaderboard flows**

```mermaid
flowchart TD
  T["Title (SCR-01)"] -->|SETTINGS| S["Settings (SCR-14)"]
  S -->|"change any value"| S1["Applied and saved at once"]
  S -->|"DELETE ONLINE DATA (Planned)"| S2{"Signed in with online data?"}
  S2 -- no --> S3["Button disabled: Nothing is stored online yet."]
  S2 -- yes --> S4["Confirmation window: what is deleted, what stays; DELETE / CANCEL"]
  S4 -->|CANCEL| S
  S4 -->|DELETE| S5["Deleting... (≤ 10 s)"]
  S5 -- ok --> S6["Your online data was deleted."]
  S5 -- "offline / error" --> S7["Could not delete your online data. Check your connection and try again. Nothing was deleted."]
  T -->|"HISTORY (Planned)"| H["Match history (SCR-17)"]
  H --> H1{"Any match on this phone?"}
  H1 -- no --> H2["No matches yet. Play one! PRACTICE"]
  H1 -- yes --> H3["Local list at once, Updating... while the server list loads"]
  H3 -- "server ok" --> H4["Merged list, totals per mode"]
  H3 -- "offline / error" --> H5["Banner: Showing matches saved on this phone. RETRY"]
  T -->|"LEADERBOARD (Planned, Should)"| B["Leaderboard (SCR-18)"]
  B --> B1["Loading rows"]
  B1 -- ok --> B2["Top 50, own row highlighted"]
  B1 -- "no scores" --> B3["No scores yet for this mode."]
  B1 -- "offline" --> B4["Leaderboard needs an Internet connection. RETRY"]
  T -->|"PLAY: PILOT field"| N["Name edited; invalid characters removed, 20 max"]
```

**Table 6.3 — Every use case has a flow**

| Use case | Flow | Screens |
| --- | --- | --- |
| UC-01 Set up the pilot profile | Figures 6.2 (welcome), 6.6 (name, deletion) | SCR-01, SCR-02, SCR-07, SCR-14 |
| UC-02 Play Offline vs Bot | Figure 6.4 | SCR-01, SCR-05, SCR-09, SCR-10 |
| UC-03 Host a LAN match / UC-04 Join a LAN match | Figure 6.4 | SCR-06, SCR-19 |
| UC-05 Create an online room / UC-06 Find and join | Figure 6.3 | SCR-02, SCR-03, SCR-04 |
| UC-07 Configure and start the match | Figures 6.3, 6.4 | SCR-04, SCR-05, SCR-06, SCR-08, SCR-09, SCR-19 |
| UC-08 Control the ship / UC-09 Quick Match / UC-10 Classic | Figure 6.5 | SCR-10 |
| UC-11 Results and rematch | Figure 6.5 | SCR-12 |
| UC-12 Pause or leave | Figure 6.5 | SCR-11 |
| UC-13 Recover from a lost connection | Figure 6.5 | SCR-13 |
| UC-14 Sync and view match history | Figures 6.5 (save), 6.6 (view) | SCR-12, SCR-17 |
| UC-15 View the leaderboard | Figure 6.6 | SCR-18 |
| UC-16 Change settings | Figure 6.6 | SCR-14 |
| UC-17 Learn the controls | Figures 6.1, 6.2 (first match hints) | SCR-15, SCR-16 |
| UC-18 Bot plays a match | No screen of its own: bots appear in SCR-10 under their names (Bot 1–Bot 7) | SCR-10 |

---

## 6.3 Low-Fidelity Stage

Most screens already exist in the build, so the low-fidelity stage is used where layout is still open: the Planned screens (SCR-17 history, SCR-18 leaderboard, the Practice setup in SCR-05, the DELETE ONLINE DATA confirmation) and the menus that must grow to meet the touch-target rule of section 6.9 (decision O-16). Following the lecture, each is drawn in two or three quick layouts, the team picks one, and only that one is drawn in Figma. The wireframes are grey boxes on a 16:9 landscape frame, with no colour, font or art, so the choice is about layout only. They were drawn digitally with an AI assistant from the screen specifications of section 6.5 and reviewed by Khôi, who confirmed each choice (Appendix A). For the match HUD the equivalent of a wireframe is the greybox: the HUD is already playable, so its layout is judged in a real match on a phone.

**Figure 6.7 — Low-fidelity wireframes of the key screens** (task DRW-17: title screen with the new row, Practice setup, SCR-17, SCR-18, delete confirmation; three variants each, the chosen one in a thick frame)

![Low-fidelity wireframes (task DRW-17, Khôi)](../../report/a01/figures/fig-6-7-low-fidelity-wireframes-key.png)

Why each chosen variant won (the rejected ones are in Figure 6.7):

- **SCR-01 title:** a third row of two buttons under TUTORIAL / SETTINGS keeps one column and one size, so every target stays ≥ 48 dp (section 6.9.3) and one tap away. Corner icons are guessed and too small; one PROFILE button adds a tap and a tab switch.
- **SCR-05 Practice setup:** the built match settings window, titled PRACTICE with START instead of DONE, shows every option with its default, so starting is one tap. A three-step wizard needs three screens; starting at once with a "change settings" link hides mode, time and bot level.
- **SCR-17 history:** totals cards per mode above the list show the totals first (AC-26.2) and leave the list the full width for date, mode, map, result, kills and deaths. Mode tabs drop the totals; a totals column halves the list.
- **SCR-18 leaderboard:** mode tabs and a table, with the player's own row pinned under the list when outside the top 50 (AC-27.1), reuse the history's table pattern. A podium uses half the window; one list for both modes mixes scores that are not comparable.
- **SCR-14 delete confirmation (FR-33):** two lists, DELETED and KEPT, with CANCEL on the left and DELETE on the right, show both sides before the decision. Typing DELETE brings up a keyboard that covers a landscape window; hold-to-delete is not discoverable and does not say what goes.

---

## 6.4 Design System

The UI is drawn in code by one kit, `PixelUI` (CMP-01), so every screen already shares one palette, one frame and two fonts. This section turns that kit into named tokens, so the mockups (section 6.6) and any new screen use exactly the same values, and so A02 can check "matches the mockups" value by value.

### 6.4.1 Canvas, units and dp

Every screen is laid out on a **1920 × 1080 reference canvas** in landscape. `AdaptiveScaler` scales it to the screen by height on phones (wider than 16:9: the 1080 height fills the screen and the extra width is shared out by the anchors) and by width on 4:3 tablets. `SafeAreaFitter` keeps every control inside `Screen.safeArea`, away from notches, rounded corners and the home indicator (NFR-11). One art pixel is **4 reference units** (`PixelUI.PixelScale`), so frames and fonts stay crisp.

Material measures touch targets in dp and Apple in points, so Table 6.4 converts units to dp. The design floor is a phone whose short side is **360 dp**, the smallest common Android width class; on it one dp is 3 units, so **48 dp = 144 units**. Larger phones only make a target bigger.

**Table 6.4 — Reference units in dp and points**

| Screen | Height used for scaling | 1 dp (or pt) in units | 48 dp / 44 pt in units |
| --- | --- | --- | --- |
| Design floor: Android phone 360 dp tall in landscape | 360 dp | 3.00 | **144** (48 dp) |
| Android phone, 1080 px tall at 420 dpi | 411 dp | 2.63 | 126 (48 dp) |
| DEV-01 iPhone 17: 1206 px at @3x | 402 pt | 2.69 | 118 (44 pt) |
| 4:3 tablet 1024 dp wide (scaled by width) | 1920 units = 1024 dp | 1.88 | 90 (48 dp) |

Rule: a size in this chapter is in reference units unless it says dp, pt or sp; "≥ 48 dp" always means ≥ 144 units, so it holds on every phone at or above the floor.

### 6.4.2 Colour tokens

The palette is 14 colours, all from `PixelUI` (the 16–32 colour limit of the art direction leaves room for the ship and map art). Each token has one role, in the spirit of Material's colour roles: surfaces, content on them, and accents that mean the same thing on every screen.

**Table 6.5 — Colour tokens** (hex values from `PixelUI.cs`; ratios computed against the surface they are used on, section 6.9.1)

| Token | Hex | Code | Role | Material role it plays |
| --- | --- | --- | --- | --- |
| `color.background` | `#0B1020` | `PixelUI.Background` | Screen background, starfield base | Background |
| `color.surface` | `#161E34` | `PixelUI.Panel` | Window body | Surface |
| `color.surface-raised` | `#222D4C` | `PixelUI.PanelLight` | Title bars, cards, neutral buttons (CANCEL, SETTINGS, MENU) | Surface container high |
| `color.edge` | `#0A0D17` | `PixelUI.Edge` | Font outline, input and slider wells | Outline variant (dark) |
| `color.border` | `#3C4A70` | `PixelUI.Border` | Window frame lines (decorative) | Outline (decorative only) |
| `color.on-surface` | `#E8ECFF` | `PixelUI.Text` | Body and label text | On surface |
| `color.on-surface-muted` | `#8A96B8` | `PixelUI.Muted` | Hints, notes, placeholders, footers | On surface variant |
| `color.accent-cyan` | `#4FC3E6` | `PixelUI.Cyan` | "You": own name, own row, own kill feed name; info windows (SETTINGS, LAN) | Primary |
| `color.accent-yellow` | `#FFD166` | `PixelUI.Yellow` | Titles (gradient top), status messages, ammo and warning cues | Tertiary |
| `color.accent-orange` | `#FF9A2E` | `PixelUI.Orange` | Titles (gradient bottom), map, Classic, PRACTICE | Secondary |
| `color.success` | `#3FB86A` | `PixelUI.Green` | Go-forward actions: PLAY, CREATE, START, READY, PLAY AGAIN | Primary container (go) |
| `color.danger` | `#D94A4A` | `PixelUI.Red` | Leave and remove actions: BACK, LEAVE, KICK, REMOVE; HOST LEFT; last health pip | Error |
| `color.info` | `#2F6FD6` | `PixelUI.Blue` | Neutral confirm: DONE, CLOSE, REFRESH, JOIN (LAN), Quick Match | Secondary container |
| `color.special` | `#7B52C9` | `PixelUI.Purple` | Learning and options: TUTORIAL, POWER-UPS, MATCH SETTINGS, private room | Tertiary container |
| `color.scrim` | black at 70% (85% for HOST LEFT) | `PixelUI.Dim` | Behind every window | Scrim |

Player identity colours are separate tokens: own name `color.accent-cyan`, other players white `#FFFFFF` on the ship, `#FF8080` in the kill feed, bots grey; and the six ship tints of `ShipSkins` (section 6.9.4, decision O-17).

### 6.4.3 Type tokens

Two fonts carry the pixel identity. **PixelFont** is the game's own 5 × 7 bitmap font, drawn in code with a vertical gradient, a 1-art-pixel `color.edge` outline and a drop shadow; it is used for titles, headings and every button label, and draws Vietnamese marks above or below the base letter. **VT323** (SIL Open Font License, `Resources/Fonts`) is used for body text that may hold any character: names, descriptions, scoreboards, messages; it is drawn 1.2 × the size asked for because its letters are small for their size, and auto-sizes down to 60% to fit its box.

A PixelFont size is given as the *pixel size* p (units per font pixel); its capital letters are 7p units tall, which reads like a font of about 10p units. Sizes in sp below are at the 360 dp design floor (3 units per sp).

**Table 6.6 — Type scale**

| Token | Font | Size in code | Height on screen | ≈ sp at the floor | Used for | Example |
| --- | --- | --- | --- | --- | --- | --- |
| `type.display` | PixelFont, yellow→orange gradient | p = 17 | caps 119 units | 40 sp | Logo | ASTRO CLASH |
| `type.headline` | PixelFont | p = 11 | caps 77 units | 26 sp | Result title, countdown (p = 22) | YOU WIN!, TIME UP |
| `type.title` | PixelFont | p = 6–8 | caps 42–56 units | 14–19 sp | Window and screen titles | LOBBY, SETTINGS |
| `type.label` | PixelFont, white on the button fill | p = 4–6 (buttons shrink to 2 to fit; floor 4 for text the player must read, decision O-16) | caps 28–42 units | 13–20 sp | Buttons, row labels, HUD labels | PLAY, HP, DASH |
| `type.body-large` | VT323 | 34–44 | 41–53 units drawn | 14–18 sp | Names, room name, messages in windows | "What should we call you?" |
| `type.body` | VT323 | 32–38 (floor 32, decision O-16) | 38–46 units drawn | 13–15 sp | Scoreboard, list rows, tips | "No open lobbies yet. Create one!" |
| `type.caption` | VT323, `color.on-surface-muted` | 30 (24–28 today) | 36 units drawn | 12 sp | Notes, footers, hints | "The host picks the map" |

The floor of 12 sp for any text is Material 3's Body Small size. Today's captions at 24–28 (about 10–11 sp at the floor) and the two PixelFont lines at p = 3 ("TAP ANYWHERE TO CLOSE", "SHOW") are below it; they grow under decision O-16 (section 6.12).

### 6.4.4 Spacing, shape, elevation and motion

**Table 6.7 — Spacing, size, shape and motion tokens**

| Token | Value | Where it comes from | Rule |
| --- | --- | --- | --- |
| `space.unit` | 8 units (2 art pixels) | `PixelUI.PixelScale` = 4 | Every margin, gap and size is a multiple of 8 |
| `space.window-padding` | 16 / 32 units | `PixelUI.Window` (title bar inset 16, side inset 32) | Content starts below the 84-unit title bar |
| `space.screen-margin` | 30–80 units inside the safe area | `LobbyScreen` (30), `MobileControls.Margin` (80) | Controls never touch the safe-area edge |
| `size.target-min` | **144 × 144 units hit area** (48 dp at the floor) | NFR-09, Material 48 dp, HIG 44 pt | Decision O-16 (A02): the visible frame may be smaller (≥ 112 units tall) if transparent padding (`Graphic.raycastPadding`) brings the hit area to 144; centres of neighbouring targets ≥ 144 apart |
| `size.button` | Primary 144 tall (decision O-16; 88–110 today); window buttons 112 visual + padding (80–100 today) | `PixelUI.Button` callers | Width fits the longest translation; the label shrinks before it overflows |
| `size.control` | Joystick 320, FIRE 240, DASH and POWER 170, × button size 0.8–1.3 | `MobileControls` constants, `GameSettings.ControlScale` | Hit area never below 144 at any button size (decision O-16) |
| `shape.frame` | Pixel frame with clipped corners, 1-art-pixel border, light bevel (+25% white) top-left and dark bevel (−35%) bottom-right | `PixelUI.FrameSprite` | Every window, card, button and field uses it |
| `elevation.raised` | Bevel shown | `FrameSprite(raised: true)` | Buttons at rest; pressing removes the bevel, so the button looks pushed in |
| `elevation.modal` | `color.scrim` behind the window | `PixelUI.Dim` | Every window that blocks the screen behind it |
| `motion.press` | Immediate (same frame) + square-wave click blip | `PixelButton`, `ScreenFx.Click` | Feedback well under the lecture's 400 ms |
| `motion.fade` | 0.3 s to black and back between scenes | `ScreenFx.FadeSeconds` | Scene changes never pop |
| `motion.toast` | 4 s (in match), status line 6 s (lobby) | `MatchHud.ShowToast`, `LobbyScreen.StatusSeconds` | Messages that need no action disappear by themselves |
| `motion.timeout` | Launch 25 s; backend 10 s (NFR-13); host lost ≤ 5 s (NFR-04), panel auto-leaves after 6 s | `LobbyScreen.LaunchTimeoutSeconds`, chapter 5 | A wait never lasts for ever |

### 6.4.5 Components and their states

The lecture's hand-off list asks for every component in its Default, Pressed, Disabled, Error and Empty states. Table 6.8 defines them once; the screens in section 6.5 only say which components they use.

**Table 6.8 — Components and their states**

| Component | Default | Pressed / active | Disabled | Error | Empty / loading | Code |
| --- | --- | --- | --- | --- | --- | --- |
| Button | Fill token + white PixelFont label, raised bevel | 20% darker, bevel removed, click blip | Fill blended 65% toward `color.surface`, label at 45% opacity, no sound | — (errors show beside it, never by recolouring the button) | — | `PixelButton` |
| Choice button (two or three options) | `color.surface-raised` | Selected option takes its accent fill | As Button | — | — | `SettingsPanel.AddChoice`, `MatchSettingsPanel` |
| Stepper "−  N  +" | Value in the middle | As Button | − or + disabled at the limit (bots 0–7, Practice 1–7) | — | — | `PixelUI.Stepper` |
| Slider | Cyan fill in a dark well, value in % beside it | Handle follows the finger | — | — | — | `PixelUI.Slider` |
| Text field | Dark well, `color.border` frame (to become `color.on-surface-muted`, section 6.9.2), muted italic placeholder | Caret, text in `color.on-surface` | — | Invalid input is cleaned (name) or explained in the status line (code, IP) | Placeholder ("Your name", "Lobby code", "Lobby name") | `PixelUI.InputField` |
| List row | `color.surface-raised` row with columns | Row JOIN button | — | — | List shows the empty message in its middle | `PixelUI.ScrollList`, `Row` |
| Window | `color.surface` body, title bar with accent frame, scrim behind | — | — | Red accent (HOST LEFT) | — | `PixelUI.Window` |
| Status line / toast | Yellow VT323 line at the bottom of the panel (lobby) or under the timer (match) | — | — | Same component carries the error text | — | `LobbyScreen.ShowStatus`, `MatchHud.ShowToast` |
| Banner (Planned) | Yellow line above a list + RETRY | — | — | "Showing matches saved on this phone" | — | planned, SCR-17 |
| Loading indicator | Animated PixelFont dots ("Updating...", "Joining...") or skeleton rows | — | — | — | Shown within 100 ms of a request (NFR-13) | status line today; skeleton rows Planned |
| Launch overlay | Full-screen starfield, PixelFont headline, TIP + random tip | — | — | Times out after 25 s | It is itself the loading state | `LobbyScreen.BuildLaunchOverlay` |

**Figure 6.8 — Design system sheet** (task DRW-18: tokens of Tables 6.5–6.7 and every state of Table 6.8, drawn with the same UI kit as the mockups)

![Design system sheet (task DRW-18, Khôi)](../../report/a01/figures/fig-6-8-design-system-sheet.png)

The sheet and every mockup are drawn by one small UI kit (`docs/report/a01/mockups/astro-ui.js`) that copies `PixelUI` and reads the pixel font, the item icons and the map previews straight from the game code (`PixelFont.cs`, `ItemIcons.cs`, `MapCatalog.cs`). A token is defined once there, so changing it changes every mockup, and the mockups cannot drift from the build.

---

## 6.5 Screen Specifications

### 6.5.1 Rules shared by every state

**Table 6.9 — Rules for loading, empty and error states**

| Rule | Detail | Source |
| --- | --- | --- |
| R1 Visible within 100 ms | Any wait longer than a frame shows a loading state within 100 ms: a status line, the launch overlay or skeleton rows | NFR-13; lecture: visibility of system status |
| R2 Never for ever | Every wait has a limit: launch 25 s, backend 10 s, lost host ≤ 5 s; then the screen moves to its error state | NFR-04, NFR-13 |
| R3 Errors say what and what next | An error message names what failed and the next step ("Check the IP and that both devices are on the same Wi-Fi"), in the player's language; no codes or stack traces | Nielsen heuristic 9; chapter 5 Table 5.13 |
| R4 Errors stay in their screen | Backend errors never open a blocking pop-up and never stop a menu or a match; the screen that made the call shows them | Chapter 5 section 5.8 |
| R5 Empty is an invitation | An empty list says why it is empty and offers the next action (CREATE, PRACTICE, ALL filter) | Material empty states |
| R6 Local first | A screen that has local data shows it at once and refreshes from the network behind it | FR-25, FR-26 |
| R7 No state by colour alone | Every state also has text or shape (label, icon, greyed-out button) | WCAG 2.2 SC 1.4.1 |
| R8 Not applicable is explained | A screen with no loading, empty or error state says why in its table | — |

### 6.5.2 Screens

Each table lists the screen's elements with the FR they serve, then its three states. Messages in quotes are the exact strings in the code (Built) or in chapters 2 and 5 (Planned); all exist in English and Vietnamese (`Loc`, NFR-15).

**Table 6.10 — SCR-01 Title screen** (`MainMenu`, Built)

| Item | Specification |
| --- | --- |
| Purpose | The hub: start playing, learn, change settings |
| Elements | Logo ASTRO CLASH / RECOIL ARENA over two drifting starfield layers and passing ships; PILOT name top-left; PLAY (`color.success`), PRACTICE (`color.accent-orange`), TUTORIAL / SETTINGS row; Planned row HISTORY / LEADERBOARD; QUIT only on desktop (phones close apps from the system); version footer |
| Actions → FR | PLAY → SCR-02 (FR-07–FR-09); PRACTICE → SCR-05 in Practice mode (FR-04, O-5); TUTORIAL → SCR-15 (FR-29); SETTINGS → SCR-14 (FR-28); HISTORY → SCR-17 (FR-26); LEADERBOARD → SCR-18 (FR-27) |
| First launch | Welcome window "WELCOME, PILOT!": "What should we call you?", name field with `Player####`, tip "New here? A practice match against 3 bots is the best way to learn.", PRACTICE FIRST and LATER (FR-01, AC-01.1) |
| Loading | None of its own: the screen is built in code in the first frame and fades in (0.3 s); the time before it is the cold start, bounded by NFR-02 (title usable ≤ 4 s) |
| Empty | No saved name = the first-launch state above |
| Error | Nothing on this screen depends on the network; backend sign-in failures are silent and retried (AC-03.3). A name with nothing usable keeps the previous name (AC-01.4) |

**Table 6.11 — SCR-02 Lobby: room list** (`LobbyScreen` Browse view, Built)

| Item | Specification |
| --- | --- |
| Purpose | Find or make an online room; reach LAN play; set the loadout |
| Elements | Top bar: LOBBY, PILOT name field, BACK, SETTINGS. Left: LOADOUT window (SHIP card + CHANGE, MAP card + CHANGE, POWER-UPS). Right: LOBBY LIST window with CREATE, REFRESH, code field + JOIN, filter ALL / QUICK MATCH / CLASSIC, columns NAME, MODE, MAP, PLAYERS, rows with JOIN, QUICK JOIN, LAN PLAY (SAME WI-FI), status line |
| Actions → FR | Name → FR-01; CHANGE ship → SCR-07 (FR-02); CHANGE map → SCR-08 (FR-10); CREATE → SCR-03 (FR-07); REFRESH, filter → FR-08; JOIN, code, QUICK JOIN → FR-09; LAN PLAY → SCR-06 (FR-05, FR-06) |
| Loading | List area: "Connecting to online services..." until Unity Services are ready; the list refreshes by itself while visible; status line "Joining...", "Looking for a match...", "Creating the lobby..." |
| Empty | "No open lobbies yet. Create one!" in the middle of the list, with CREATE and QUICK JOIN still visible (QUICK JOIN creates a room when none is open); with a filter: "No lobbies with this mode. Try ALL, or create one!" |
| Error | Status line (6 s): "Could not load the lobby list.", "Could not join that lobby.", "Could not join with that code.", "The lobby is no longer available.", "Type a lobby code first.", "Still connecting to online services. Try again in a moment.", "You are no longer in that lobby." **Planned offline state:** after 10 s without Internet the list area shows "No Internet connection. LAN PLAY and PRACTICE still work." with RETRY, instead of "Connecting..." for ever (R2) |

**Table 6.12 — SCR-03 Create room dialog** (`LobbyScreen.BuildCreateDialog`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Name a room and choose its size and visibility |
| Elements | Window CREATE LOBBY (green accent): NAME field (30 characters), PLAYERS stepper (2–8), TYPE toggle PUBLIC (blue) / PRIVATE (purple), CANCEL, CREATE |
| Actions → FR | CREATE → room created with a code (FR-07, API-28); CANCEL closes |
| Loading | The dialog closes and the lobby status line shows "Creating the lobby..."; the room view opens when it exists |
| Empty | An empty name is allowed: the room is called "Astro Clash room" |
| Error | "Could not create the lobby." in the status line; the list stays usable so the player can try again |

**Table 6.13 — SCR-04 Room (waiting room)** (`LobbyScreen.ShowRoom`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Wait for players, set up the match, start it |
| Elements | ROOM title, room name, CODE (to share), map, player count; one row per player (HOST badge, KICK for the host) and per bot (REMOVE); LEAVE, MATCH SETTINGS (host) or VIEW SETTINGS (others), START (host only) |
| Actions → FR | MATCH SETTINGS → SCR-05 (FR-10, FR-22, FR-23); KICK, REMOVE → FR-10; START → SCR-09 (FR-11); LEAVE → SCR-02 |
| Loading | Player rows update from the lobby poll; START shows the launch overlay at once (SCR-09) |
| Empty | Only the host in the room: the list shows the host's row and, Planned, the line "Share the code or add bots in MATCH SETTINGS." The host may start alone with bots (FR-23) |
| Error | Status line: "Could not change the mode.", "Could not change the bots.", "Could not change the map.", "Could not change the bot level.", "Could not change the match time.", "Could not remove that player.", "Could not tell the lobby that the game started." Kicked or room closed → list with "You are no longer in that lobby." Start failure → "The game did not start. Check your connection and try again." (AC-11.2) |

**Table 6.14 — SCR-05 Match settings panel** (`MatchSettingsPanel`, Built, including the Practice use)

| Item | Specification |
| --- | --- |
| Purpose | Every match option on one window, all choices visible (no cycling buttons) |
| Elements | MODE: two cards QUICK MATCH (blue) and CLASSIC (orange), each with one line on what it means; TIME 30 / 60 / 90 / 120 s (for Classic replaced by the note "No clock: rounds go on until one pilot is left."); BOTS stepper and level EASY / NORMAL / HARD; DONE. Practice (O-5): title PRACTICE, bots 1–7, BACK and START instead of DONE, choices remembered on the phone |
| Actions → FR | Mode, time → FR-10; bots, level → FR-22, FR-23 (FR-32 per-bot level is Should); START (Practice) → SCR-09 (FR-04) |
| Loading | Not applicable: values are local (LAN, Practice) or written to the lobby data in the background (room); the card changes at once |
| Empty | Not applicable: every option has a default (Quick Match, 120 s, Normal; 0 bots in a room or LAN, 3 in Practice) |
| Error | Room: the lobby write fails → the status line of SCR-04 ("Could not change ...") and the value goes back on the next poll. Non-hosts see the values read-only with "Only the host can change these." |

**Table 6.15 — SCR-06 LAN play dialog** (`LobbyScreen.BuildLanDialog`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Find or open a game on the same Wi-Fi, with no Internet and no address to type |
| Elements | Window LAN PLAY (cyan): ROOMS ON THIS WI-FI list (up to 4 rows, each "<name>'s room · <players> + <bots> bots · <match summary>" with JOIN), MATCH summary + CHANGE (→ SCR-05, used when this phone hosts), HOST A ROOM, OR BY ADDRESS: address field + JOIN, status line, CANCEL |
| Actions → FR | HOST A ROOM → FR-05 (→ SCR-19); a room's JOIN or the address JOIN → FR-06 (→ SCR-19); CHANGE → FR-10, FR-23 |
| Loading | While the dialog is open the phone looks for rooms every 2.5 s (API-31); a room that stops answering leaves the list after 7 s. A JOIN moves straight to SCR-19, which shows "Connecting to the host..." |
| Empty | No room found: "Looking for rooms... Ask a friend on the same Wi-Fi to press HOST." The address field holds this network's part (for example `192.168.1.`) or the last address used on it; the first room found fills it in |
| Error | In the status line: "Could not host. Is the port already in use?", "Type the host's full address, shown in its LAN room.", "Could not start the connection." Back from SCR-19: "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." (after 15 s) or "The host closed the room." |

**Table 6.16 — SCR-07 Ship skin picker** (`ShipSkinMenu`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Choose the ship every player sees |
| Elements | Window CHOOSE YOUR SHIP: one card per skin (6, from `ShipSkinDatabaseSO`), the selected one framed; DONE |
| Actions → FR | Tap a card → saved at once (FR-02) |
| Loading | Not applicable: sprites are in the build |
| Empty | Not applicable: the build always has 6 skins |
| Error | Not applicable: no network; during a match the picker is not offered (AC-02.3) |

**Table 6.17 — SCR-08 Map picker** (`MapSelectMenu`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Choose the arena |
| Elements | Window CHOOSE MAP (orange): one card per map with a pixel preview of its layout; DONE |
| Actions → FR | Tap a card → map saved, room data updated for the host (FR-10) |
| Loading | Not applicable: previews are drawn from the build |
| Empty | Not applicable |
| Error | Non-host in a room: CHANGE is disabled with "The host picks the map". Room write fails → "Could not change the map." in the lobby status line |

**Table 6.18 — SCR-09 Launch screen** (`LobbyScreen.ShowLaunch`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Cover the map load and teach one thing while the player waits |
| Elements | Full-screen starfield, headline LAUNCHING..., CONNECTING... or PRACTICE, TIP label and one random gameplay tip (English or Vietnamese) |
| Actions → FR | None; it closes when the map is ready (FR-04, FR-06, FR-11) |
| Loading | This screen is the loading state of every start path (decision O-13) |
| Empty | Not applicable |
| Error | After 25 s without the map the overlay closes and the opener shows "The game did not start. Check your connection and try again." (LAN no longer uses this screen: the LAN room covers the wait, Table 6.28) |

**Table 6.19 — SCR-10 Match HUD and touch controls** (`MatchHud`, `PlayerStatusHud`, `MobileControls`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Play: everything the player needs without looking away from the ship |
| Elements | Top-left: MENU, HP blocks (or PILOT), DASH stamina bar. Top-centre: timer plate (Quick Match) or ROUND n (Classic). Top-right: mini map with every ship and pickup, kill feed under it. Centre: countdown 3-2-1 / FIGHT!, streak banners, beginner tips. Bottom-left: aim joystick. Bottom-right: FIRE with the ammo ring, DASH, POWER with the held item. World: name tag and health pips above every ship, own name in cyan. Edges: red arrow to the nearest off-screen enemy, yellow warnings for incoming bullets, red glow on the side a hit came from |
| Actions → FR | Joystick → aim (FR-12); FIRE → shot and recoil (FR-12); DASH (tap or drag to aim) → FR-13; POWER (tap, or drag to aim Laser and Missile) → FR-14; MENU → SCR-11 |
| Loading | Countdown 3 s with ships held (FR-17); between Classic rounds the round banner; first match: control-hint overlay (SCR-15) during the countdown |
| Empty | No item held: POWER shows an empty slot and does nothing. No ammo: FIRE greys out while the ring refills. Own ship destroyed: "RESPAWNING" (Quick Match) or "ELIMINATED" then "SPECTATING" (Classic) |
| Error | Another player leaves: toast "<name> left the match" for 4 s (AC-24.3). Own link to the host lost: SCR-13 |

**Table 6.20 — SCR-11 Pause menu** (`GameMenu`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Stop or change something mid-match, or leave |
| Elements | Window MENU (yellow): RESUME, POWER-UPS, CONTROLS LAYOUT, SETTINGS, LEAVE; note "Game paused" when the player is the only human |
| Actions → FR | RESUME, LEAVE → FR-20; POWER-UPS → SCR-16; CONTROLS LAYOUT → drag every control, DONE / RESET (FR-28); SETTINGS → SCR-14 |
| Loading | LEAVE: scene fade (0.3 s); the lobby or title loads within 3 s (AC-20.3) |
| Empty | Not applicable |
| Error | Not applicable: leaving always succeeds locally; if the host's link is lost while the menu is open, SCR-13 opens above it |

**Table 6.21 — SCR-12 Result screen** (`MatchHud` ResultWindow, Built; sync line Planned)

| Item | Specification |
| --- | --- |
| Purpose | Show who won and give a reason to play again |
| Elements | Headline YOU WIN! / YOU LOSE / DRAW / TIME UP / ROUND WON! / ROUND LOST / NO SURVIVOR with the winner's ship and fireworks; subtitle; scoreboard by score (leader gold, you cyan, equal scores share a rank); own line: kills, deaths, accuracy, favourite item, title (ROOKIE … UNTOUCHABLE) and its reason; buttons: host PLAY AGAIN, NEXT ROUND (Classic), LEAVE; others READY, LEAVE; ready count line. Planned sync line: "Saved on this phone · uploading..." → "Saved online" or "Will upload when online" |
| Actions → FR | READY, PLAY AGAIN → FR-19; NEXT ROUND → FR-16; LEAVE → FR-20; record saved → FR-25 |
| Loading | Clients: "Waiting for host...", after READY "You are ready. Waiting for the host..." (READY disabled); host: "n/m ready" |
| Empty | DRAW (equal kills) or NO SURVIVOR (Classic, nobody left): no fireworks, no winner ship |
| Error | Host leaves during the result: SCR-13. Upload failure never shows here: the sync line says "Will upload when online" and the record waits in the queue (NFR-14) |

**Table 6.22 — SCR-13 Connection-lost panel** (`MatchHud` ConnectionLostPanel, Built)

| Item | Specification |
| --- | --- |
| Purpose | Tell the player the match is over for them and take them back safely |
| Elements | 85% scrim, window HOST LEFT (red accent), reason ("The host left the match, or the connection dropped." or the host's disconnect reason), countdown "Back to the lobby in 6...", BACK TO LOBBY |
| Actions → FR | BACK TO LOBBY or the countdown → SCR-02 without a crash (FR-24) |
| Loading | Not applicable: it is itself the error state of SCR-10 to SCR-12 |
| Empty | Not applicable |
| Error | Shown within 5 s of the loss (NFR-04; Partial until the transport timeout is set to 5 s, O-12) |

**Table 6.23 — SCR-14 Settings** (`SettingsPanel`, Built; DELETE ONLINE DATA Planned)

| Item | Specification |
| --- | --- |
| Purpose | Adjust sound, performance, language, controls and data |
| Elements | Window SETTINGS (cyan), two columns. Left: MASTER, MUSIC, SOUND FX sliders with %; FPS 30 / 60 / 120; VIBRATE ON / OFF (plays a sample). Right: LANGUAGE ENGLISH / TIẾNG VIỆT; BUTTONS size slider 80–130%; HAND RIGHT / LEFT; AIM HELP ON / OFF; GUIDE: SHOW CONTROL HINTS (preview over sample controls). Planned: DELETE ONLINE DATA (`color.danger`, bottom-left, away from CLOSE; only when Settings is opened outside a match, from SCR-01 or SCR-02, so it cannot be tapped by mistake mid-match); FR-30 link email (Could). CLOSE |
| Actions → FR | Every value → applied and saved at once (FR-28, AC-28.1–AC-28.4); DELETE ONLINE DATA → confirmation → API-09 (FR-33) |
| Loading | Settings: not applicable (local, instant). Deletion: "Deleting..." on the confirmation window with its buttons disabled, at most 10 s |
| Empty | Never signed in or nothing uploaded: DELETE ONLINE DATA disabled with "Nothing is stored online yet." |
| Error | Deletion (chapter 5 Table 5.13): "Could not delete your online data. Check your connection and try again. Nothing was deleted." (offline, AC-33.3); "... Try again in a minute. Nothing was deleted." (429); success: "Your online data was deleted." (AC-33.1). The confirmation names what goes (online account, profile, uploaded results, match history on this phone) and what stays (settings, name, ship), with CANCEL on the left and DELETE in `color.danger` on the right |

**Table 6.24 — SCR-15 Tutorial and control hints** (`TutorialPanel`, `ControlHintOverlay`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Teach recoil movement and the controls |
| Elements | Window HOW TO PLAY: five pages FLY WITH RECOIL, CONTROLS, DASH, ITEMS, GAME MODES; BACK, NEXT (DONE on page 5). Overlay on the first match: screen dimmed, a blinking numbered box on each control, one CONTROLS panel placed in the free space between the controls, "TAP ANYWHERE TO PLAY" |
| Actions → FR | NEXT, BACK, DONE (FR-29, AC-29.1); tap closes the overlay (AC-29.2) |
| Loading | Not applicable |
| Empty | Not applicable; the overlay appears only on the first match and again when GUIDE is used in Settings |
| Error | Not applicable |

**Table 6.25 — SCR-16 Power-up guide** (`PowerUpGuideMenu`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Explain the seven power-ups |
| Elements | Window POWER-UPS (purple): one row per item (Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole) with its icon and a one-line effect; hint line; DONE |
| Actions → FR | Read only (FR-14, FR-29, AC-29.3) |
| Loading | Not applicable: icons and text are in the build |
| Empty | Not applicable |
| Error | Not applicable |

**Table 6.26 — SCR-17 Match history** (Planned, Must)

| Item | Specification |
| --- | --- |
| Purpose | Show the player's own matches and totals, on and off line |
| Elements | Window HISTORY (cyan): totals per mode (matches, wins, kills; AC-26.2) as two cards QUICK MATCH and CLASSIC; list of the 20 newest matches, newest first: date, mode, map, result (WIN / LOSS / DRAW text plus colour), kills, deaths; a "Not synced" mark on records that are Pending or Rejected; next 20 loaded at the end of the list (AC-26.1); CLOSE |
| Actions → FR | Open (FR-26); scroll (API-05 paging); RETRY (banner) |
| Loading | Local list at once (R6) and "Updating..." within 100 ms while API-05 and API-11 load (AC-26.4) |
| Empty | "No matches yet. Play one!" with PRACTICE (AC-26.3); after a deletion (FR-33) the same empty state |
| Error | Offline, timeout, 429, 500, 503: local list and totals with the banner "Showing matches saved on this phone" and RETRY; no freeze (AC-26.4, Table 5.13) |

**Table 6.27 — SCR-18 Leaderboard** (Planned, Should)

| Item | Specification |
| --- | --- |
| Purpose | Compare with other players per mode |
| Elements | Window LEADERBOARD (yellow): tabs QUICK MATCH / CLASSIC; rows rank, ship icon, pilot name, wins, kills; own row in cyan and marked YOU, or pinned below the list at its rank when outside the top 50 (AC-27.1); CLOSE |
| Actions → FR | Switch mode, RETRY (FR-27) |
| Loading | Five skeleton rows within 100 ms |
| Empty | "No scores yet for this mode." |
| Error | Offline: "Leaderboard needs an Internet connection." with RETRY (AC-27.2); 429: "Leaderboard is not available right now. Try again later." with RETRY; the rest of the app is unaffected |

**Table 6.28 — SCR-19 LAN room** (`LanRoom`, Built)

| Item | Specification |
| --- | --- |
| Purpose | Gather everyone on the same Wi-Fi before the match, so the whole room starts together |
| Elements | Window LAN ROOM (cyan) over an 85% scrim: a how-to line (host: "Others on this Wi-Fi open LAN PLAY and tap JOIN next to this room."; guest: "You are in the room. The host starts the match."); host only: "Not showing up? Address <IP> (tap to copy)"; MATCH summary + CHANGE (host); PLAYERS board with the names in join order, the host first in yellow with "(host)", then "+ N bots"; a waiting line; LEAVE (red); START (green, host only) |
| Actions → FR | START → FR-11; CHANGE → FR-10, FR-23; LEAVE or Back → leave (the host's LEAVE closes the room for everyone); tapping the address copies it ("Copied: <IP>" for 1.5 s) |
| Loading | Guest: "Connecting..." on the board and "Connecting to the host..." until connected, at most 15 s. START: the title becomes LAUNCHING..., START is disabled and the screen fades to the map |
| Empty | Host alone with no bots: START is disabled and the waiting line says "Waiting for players to join...". A player who has just joined shows as "Player <n>" until their name arrives (under 1 s) |
| Error | Guest not connected after 15 s, or refused: back to SCR-06 with "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." Host leaves: every guest is back in SCR-06 with "The host closed the room." |

---

## 6.6 High-Fidelity Mockups

The hi-fi mockups are frames built from the components of Figure 6.8, one frame per screen and state. Instead of redrawing the game in a design tool, they are drawn by the UI kit of section 6.4 in HTML (`docs/report/a01/mockups/`): each built screen is transcribed from its `Build()` method with the same anchors, sizes and positions, and uses the game's own pixel font, ship art and item icons, so a mockup and the build show the same pixels. The Planned screens (SCR-17, SCR-18, the Practice setup and the deletion) follow the wireframes chosen in Figure 6.7. They were drawn with an AI assistant and reviewed by Khôi (Appendix A). `node export.mjs` re-exports Figures 6.8–6.27. They follow three rules so that A02 can compare the build with them screen by screen (criterion 2.3):

1. **Same sizes as the build.** Frames are 1920 × 1080 (the reference canvas), with a 2340 × 1080 variant (19.5:9, DEV-02) for SCR-02, SCR-10 and SCR-12 and a 1920 × 1440 variant (4:3) for SCR-10, showing how anchors share the extra space (NFR-11). The safe area of a notched phone is drawn as a guide.
2. **Only tokens.** Every colour, font size, spacing and frame comes from section 6.4; a value that is not a token is a defect.
3. **Every state is a frame**, named `SCR-nn / State` (for example `SCR-17 / Empty`), using the exact messages of section 6.5.

**Table 6.29 — Mockup frames to draw** (task DRW-19)

| Screen | Frames (states) | Figure | Built screen to start from (DRW-24 screenshot) |
| --- | --- | --- | --- |
| SCR-01 | Default; First launch (welcome); with the HISTORY / LEADERBOARD row | 6.9 | Yes |
| SCR-02 | Connecting; List; Empty; Filter empty; Offline (Planned); Error status | 6.10 | Yes |
| SCR-03 | Default; Private; Creating | 6.11 | Yes |
| SCR-04 | Host with players and bots; Host alone; Guest view; Error status | 6.12 | Yes |
| SCR-05 | Room (host); Room (guest, read-only); Classic; Practice with START | 6.13 | Partly (Practice is new) |
| SCR-06 | Rooms found; Looking for rooms (empty); Address with the network part; Each error message | 6.14 | Yes |
| SCR-07 | Default with selection | 6.15 | Yes |
| SCR-08 | Host; Guest (disabled) | 6.16 | Yes |
| SCR-09 | LAUNCHING; CONNECTING (online); PRACTICE | 6.17 | Yes |
| SCR-10 | Countdown; Playing (right-handed, 100%); Left-handed at 130%; Low ammo; Last life; RESPAWNING; ELIMINATED / SPECTATING; Toast; 19.5:9 and 4:3 variants | 6.18 | Yes |
| SCR-11 | Online (running); Practice (paused); Controls layout editing | 6.19 | Yes |
| SCR-12 | Win (host); Lose (client, waiting); Draw; Classic round; Sync line states | 6.20 | Yes (sync line new) |
| SCR-13 | Default with countdown | 6.21 | Yes |
| SCR-14 | Default; DELETE disabled; Confirmation; Deleting; Deleted; Error | 6.22 | Partly (deletion is new) |
| SCR-15 | Tutorial page; Control-hint overlay | 6.23 | Yes |
| SCR-16 | Default | 6.24 | Yes |
| SCR-17 | Loading; List with totals; Empty; Offline banner; Not-synced row | 6.25 | No (new) |
| SCR-18 | Loading; List with own row; Own row pinned below; Empty; Offline | 6.26 | No (new) |
| SCR-19 | Host alone (START disabled); Host with players and bots; Guest connecting; Guest waiting; LAUNCHING; Address copied | 6.27 | Yes |

**Figure 6.9 — Mockup of SCR-01 title screen** (default, first-launch welcome, Planned HISTORY / LEADERBOARD row)

![Mockup frames of SCR-01 (task DRW-19)](../../report/a01/figures/fig-6-9-mockup-scr-01-title.png)

**Figure 6.10 — Mockup of SCR-02 lobby room list** (connecting, list, empty, filter empty, offline, error status)

![Mockup frames of SCR-02 (task DRW-19)](../../report/a01/figures/fig-6-10-mockup-scr-02-lobby.png)

**Figure 6.11 — Mockup of SCR-03 create room dialog** (default, private, creating)

![Mockup frames of SCR-03 (task DRW-19)](../../report/a01/figures/fig-6-11-mockup-scr-03-create.png)

**Figure 6.12 — Mockup of SCR-04 room waiting room** (host with players and bots, host alone, guest view, error)

![Mockup frames of SCR-04 (task DRW-19)](../../report/a01/figures/fig-6-12-mockup-scr-04-room.png)

**Figure 6.13 — Mockup of SCR-05 match settings panel** (room host, guest read-only, Classic, Practice with START)

![Mockup frames of SCR-05 (task DRW-19)](../../report/a01/figures/fig-6-13-mockup-scr-05-match.png)

**Figure 6.14 — Mockup of SCR-06 LAN play dialog** (rooms found, looking for rooms, join by address, error messages)

![Mockup frames of SCR-06 (task DRW-19)](../../report/a01/figures/fig-6-14-mockup-scr-06-lan.png)

**Figure 6.15 — Mockup of SCR-07 ship skin picker**

![Mockup frames of SCR-07 (task DRW-19)](../../report/a01/figures/fig-6-15-mockup-scr-07-ship.png)

**Figure 6.16 — Mockup of SCR-08 map picker** (host, guest)

![Mockup frames of SCR-08 (task DRW-19)](../../report/a01/figures/fig-6-16-mockup-scr-08-map.png)

**Figure 6.17 — Mockup of SCR-09 launch screen** (launching, connecting, practice)

![Mockup frames of SCR-09 (task DRW-19)](../../report/a01/figures/fig-6-17-mockup-scr-09-launch.png)

**Figure 6.18 — Mockup of SCR-10 match HUD and touch controls** (countdown, playing, left-handed 130%, low ammo, last life, respawning, eliminated, toast, 19.5:9 and 4:3)

![Mockup frames of SCR-10 (task DRW-19)](../../report/a01/figures/fig-6-18-mockup-scr-10-match.png)

**Figure 6.19 — Mockup of SCR-11 pause menu** (online, practice paused, controls layout)

![Mockup frames of SCR-11 (task DRW-19)](../../report/a01/figures/fig-6-19-mockup-scr-11-pause.png)

**Figure 6.20 — Mockup of SCR-12 result screen** (win host, lose client waiting, draw, Classic round, sync line)

![Mockup frames of SCR-12 (task DRW-19)](../../report/a01/figures/fig-6-20-mockup-scr-12-result.png)

**Figure 6.21 — Mockup of SCR-13 connection-lost panel**

![Mockup frames of SCR-13 (task DRW-19)](../../report/a01/figures/fig-6-21-mockup-scr-13-connection.png)

**Figure 6.22 — Mockup of SCR-14 settings** (default, delete disabled, confirmation, deleting, deleted, error)

![Mockup frames of SCR-14 (task DRW-19)](../../report/a01/figures/fig-6-22-mockup-scr-14-settings.png)

**Figure 6.23 — Mockup of SCR-15 tutorial and control hints**

![Mockup frames of SCR-15 (task DRW-19)](../../report/a01/figures/fig-6-23-mockup-scr-15-tutorial.png)

**Figure 6.24 — Mockup of SCR-16 power-up guide**

![Mockup frames of SCR-16 (task DRW-19)](../../report/a01/figures/fig-6-24-mockup-scr-16-power.png)

**Figure 6.25 — Mockup of SCR-17 match history** (loading, list with totals, empty, offline banner, not-synced row)

![Mockup frames of SCR-17 (task DRW-19)](../../report/a01/figures/fig-6-25-mockup-scr-17-match.png)

**Figure 6.26 — Mockup of SCR-18 leaderboard** (loading, list, own row pinned, empty, offline)

![Mockup frames of SCR-18 (task DRW-19)](../../report/a01/figures/fig-6-26-mockup-scr-18-leaderboard.png)

**Figure 6.27 — Mockup of SCR-19 LAN room** (host alone, host with players and bots, guest connecting, guest waiting, launching, address copied)

![Mockup frames of SCR-19 (task DRW-19)](../../report/a01/figures/fig-6-27-mockup-scr-19-lan-room.png)

Each board shows all frames of one screen side by side. `node export.mjs` writes them under the names above; `node audit.mjs` runs the checks of section 6.9 on the frames (section 6.9.7).

---

## 6.7 Clickable Prototype

The prototype links the frames of section 6.6 along the flows of section 6.2, so that a tester taps through the app before the Planned screens are coded. The build already works for the Built screens, but it cannot show every state on demand (an empty lobby, a failed join, an offline history), so the prototype is where those states are tested (section 6.11).

**Table 6.30 — Prototype flows** (task DRW-20)

| Flow | Start frame | Path | Covers |
| --- | --- | --- | --- |
| P-1 First launch to practice | `SCR-01 / First launch` | Welcome → PRACTICE FIRST → `SCR-05 / Practice` → START → `SCR-09 / PRACTICE` → `SCR-10 / Countdown` → `SCR-12 / Win (host)` → LEAVE → `SCR-01 / Default` | Figure 6.2, UC-01, UC-02 |
| P-2 Online quick join | `SCR-01 / Default` | PLAY → `SCR-02 / List` → QUICK JOIN → `SCR-04` → START → `SCR-09` → `SCR-10` | Figure 6.3, UC-06, UC-07 |
| P-3 Create a room and share the code | `SCR-02 / Empty` | CREATE → `SCR-03` → `SCR-04 / Host alone` → MATCH SETTINGS → add bots → START | Figure 6.3, UC-05, UC-07 |
| P-4 LAN join with an error | `SCR-02 / List` | LAN PLAY → `SCR-06 / Rooms found` → address JOIN with `192.168.1.` → `SCR-06 / Error` (full address) → a room's JOIN → `SCR-19 / Guest waiting` | Figure 6.4, UC-04 |
| P-5 Mid-match: pause, settings, host lost | `SCR-10 / Playing` | MENU → `SCR-11` → SETTINGS → left-handed → back → `SCR-10 / Left-handed` → `SCR-13` → `SCR-02` | Figure 6.5, UC-12, UC-13, UC-16 |
| P-6 History, leaderboard and deletion | `SCR-01 / Default` | HISTORY → `SCR-17 / Offline banner` → RETRY → `SCR-17 / List` → LEADERBOARD → `SCR-18` → SETTINGS → DELETE ONLINE DATA → confirm → `SCR-14 / Deleted` → HISTORY → `SCR-17 / Empty` | Figure 6.6, UC-01, UC-14, UC-15 |

The prototype is `docs/report/a01/mockups/prototype.html`: it shows one frame at a time scaled to the screen, so it also runs on a phone browser, and a menu at the top starts each flow P-1 to P-6. Hotspots cover the whole button (the 144-unit hit area of `size.target-min`), so the prototype also tests the target sizes; "Show tappable areas" outlines them. Transitions are the 0.3 s fade of the build, and the screens the game leaves by itself (launch, countdown, deleting) move on after a moment.

**Prototype link:** <https://visionary-froyo-b11846.netlify.app> (opens `prototype.html`; the menu at the top starts flows P-1 to P-6). The same `mockups/` folder is in the submission, where opening `prototype.html` works offline.

---

## 6.8 Following Material Design and Apple's HIG

A pixel-art game cannot look like a stock Android or iOS app, and players would not want it to. It follows the *principles* of both guidelines and deviates from their *appearance* only where the art style requires it, each time with a reason and a substitute that keeps the principle. Table 6.31 maps them.

**Table 6.31 — Material Design 3 and HIG mapping**

| Guideline (source) | How Astro Clash applies it | Where | Deviation and reason |
| --- | --- | --- | --- |
| Touch targets 48 × 48 dp (Material) / 44 × 44 pt (HIG) | `size.target-min` = 144 units hit area at the 360 dp floor | Every button, field and control | Today's menu buttons are 21–37 dp tall: gap, decision O-16 (section 6.9.3) |
| Colour roles and contrast (Material colour system) | 14 tokens with one role each (Table 6.5); text ≥ 4.5:1 | All | No light theme: a dark space game; the dark palette meets the contrast rules on its own |
| Typography scale (Material type scale; HIG Dynamic Type) | Named type tokens with an sp floor of 12 sp (Table 6.6) | All | Pixel fonts instead of Roboto / San Francisco for the art style; VT323 for any text with Vietnamese; no Dynamic Type (section 6.9.6) |
| Dialogs: scrim, title, short content, actions at the bottom; dismiss on the left, confirm on the right (Material dialogs; HIG alerts) | `PixelUI.Window` with scrim and title bar; CANCEL left, CREATE / DELETE right | SCR-03, SCR-06, SCR-14 confirmation | Result window puts LEAVE on the right: gap (section 6.12) |
| Confirm destructive actions (Material; HIG "destructive" style) | DELETE ONLINE DATA asks first and says what is deleted, button in `color.danger` | SCR-14 | LEAVE in the pause menu does not ask: it already takes two deliberate taps (MENU, LEAVE) and a match is short; an extra dialog would slow every intentional exit |
| Snackbar for brief, non-blocking messages, 4–10 s (Material) | Status line 6 s (lobby), toast 4 s (match) | SCR-02, SCR-10 | Shown as a pixel line rather than a bottom bar, so it never covers the touch controls |
| Progress indicators within a short delay (Material; HIG) | Status lines, launch overlay, skeleton rows; R1 (≤ 100 ms) | SCR-02, SCR-09, SCR-17, SCR-18 | Animated pixel dots instead of a circular spinner |
| Empty states with an action (Material) | Message + action (CREATE, PRACTICE, ALL) | SCR-02, SCR-17, SCR-18 | — |
| Navigation: 3–5 primary destinations (Material navigation bar; HIG tab bar) | Hub with 5 primary actions on SCR-01 | SCR-01 | Hub instead of a bar: a landscape full-screen game; a bar would take play area and be pressed by accident |
| System Back (Android predictive back) | Back closes the top window, then opens the pause menu (`BackButton`) | All | — |
| Respect the safe area (HIG layout; Android display cutouts) | `SafeAreaFitter` on every canvas | All | — |
| Do not quit apps programmatically (HIG) | QUIT only on desktop builds | SCR-01 | — |
| Haptics: use system patterns, light / medium / heavy, user can turn them off (HIG playing haptics; Android `VibrationEffect`) | `Haptics.Strength` Light (hit dealt, dash), Medium (hit taken), Heavy (kill, death); VIBRATE ON / OFF | SCR-10, SCR-14 | — |
| Touch controls in games: in thumb reach, customizable, not covering content (HIG game controls) | Joystick bottom-left, actions bottom-right, mirrored for left hand, size 80–130%, drag-to-move layout | SCR-10, SCR-11 | — |
| Onboarding: teach in context, let players skip (HIG onboarding) | Practice suggested on first launch (LATER skips); control hints during the first countdown, closed by any tap; tips in the first matches | SCR-01, SCR-10, SCR-15 | — |
| Elevation and states (Material elevation, state layers, ripple) | Pixel bevel for raised, bevel removed for pressed, lighter on hover, 65% blend for disabled (Table 6.8) | All buttons | Bevel instead of shadow and ripple: soft shadows and ripples break the 4-unit pixel grid |
| Localisation (Material and HIG writing guidance) | English and Vietnamese for every string (`Loc`); buttons shrink labels to fit the longer language | All | — |

---

## 6.9 Accessibility

### 6.9.1 Checklist

**Table 6.32 — Accessibility checklist**

| # | Check | Threshold and source | How Astro Clash meets it | Evidence | Status |
| --- | --- | --- | --- | --- | --- |
| A1 | Text contrast | ≥ 4.5:1 (WCAG 2.2 SC 1.4.3, NFR-09) | Every text token on every surface it is used on | Table 6.33, section 6.9.7 | Met (computed; re-checked on the mockups by DRW-21) |
| A2 | Non-text contrast: button edges, fields, joystick, HUD | ≥ 3:1 (SC 1.4.11, NFR-09) | Button borders 3.7–11.5:1; HUD and knob pass; field, slider-well and joystick-base edges do not yet | Table 6.34 | Gap: 3 components (section 6.12) |
| A3 | Touch targets | ≥ 48 dp / 44 pt (lecture; Material; HIG; NFR-09) | Match controls pass; menu buttons do not | Table 6.35 | Decided (O-16), built in A02 |
| A4 | Colour-blind-safe player colours | Ship tints distinguishable under protanopia, deuteranopia, tritanopia (NFR-09) | Names on every ship; tints to be recoloured | Table 6.36 | Decided (O-17), built in A02 |
| A5 | Colour is never the only cue | SC 1.4.1 Use of Color | Result as text (YOU WIN!), health as a count of blocks, own row in cyan and listed by name, kill feed with words, WIN/LOSS as text in history | Screen specs, section 6.5 | Met |
| A6 | Left-handed layout | NFR-09; lecture | HAND = LEFT mirrors joystick and buttons (AC-28.3); any control can be dragged (CONTROLS LAYOUT) | `MobileControls.SetMirrored`, `LayoutPrefix` | Met (Built) |
| A7 | Adjustable control size | FR-28 | BUTTONS 80–130% | `GameSettings.ControlScale` | Met (Built); hit area at 80% under O-16 |
| A8 | Language | NFR-15 | English and Vietnamese, Vietnamese marks drawn in both fonts | `Loc`, `PixelFont` | Met (Built) |
| A9 | Photosensitive safety | ≤ 3 flashes per second over > 25% of the screen (SC 2.3.1, NFR-21) | Last-life vignette pulses at 0.95 per second, hint boxes at 1.27 per second; hit flash only on the ship sprite; explosions, Shockwave and Black Hole to be measured | `PlayerStatusHud.UpdateVignette` (`|sin 3t|`), `HintBlink` (`|sin 4t|`) | Met for pulses (computed); effects measured in A02 (chapter 3 Table 3.4) |
| A10 | Sound has a visual equivalent | Common game-accessibility practice: no information by sound alone | Every sound event also shows: hit marker, "+1", kill feed, red edge glow, incoming-bullet arrows, countdown digits | Section 6.10 | Met (Built) |
| A11 | Haptics optional | HIG haptics | VIBRATE OFF stops every vibration | `Haptics.Play` checks `GameSettings.Vibration` | Met (Built) |
| A12 | Screens and orientation | NFR-11; SC 1.3.4 allows a fixed orientation when essential | Landscape only (a two-thumb game needs it); safe area respected; 16:9 to 21:9 and 4:3 | `AdaptiveScaler`, `SafeAreaFitter` | Met; checked in the Device Simulator (chapter 3) |
| A13 | Error prevention and recovery | Nielsen 5 and 9; lecture "confirm destructive actions" | Name cleaned instead of refused; deletion confirmed; every error says what to do (R3) | Section 6.5 | Met (deletion Planned) |
| A14 | Timing | SC 2.2.1 (real-time games are an exception) | Toasts that need no action disappear; HOST LEFT also has a button | SCR-13 | Met |
| A15 | System font scaling | Lecture: support font scaling | **Known limit** (section 6.9.6) | — | Known limit, with mitigation |
| A16 | Screen reader labels (TalkBack, VoiceOver) | Lecture: labels that describe the action | **Known limit** (section 6.9.6) | — | Known limit, with mitigation |

### 6.9.2 Contrast

Ratios below were computed from the hex tokens with the WCAG 2.2 relative-luminance formula. Pixel-font labels have a 1-art-pixel `color.edge` outline round every letter, so the colour right next to a letter is the outline, not the button fill; the table gives both.

**Table 6.33 — Text contrast** (≥ 4.5:1 required)

| Text | On | Ratio | Result |
| --- | --- | --- | --- |
| `color.on-surface` `#E8ECFF` | background / surface / surface-raised | 16.1 / 14.1 / 11.6 | Pass |
| `color.on-surface-muted` `#8A96B8` | background / surface / surface-raised / field well | 6.4 / 5.6 / 4.6 / 6.6 | Pass (4.6 on raised cards is the closest; muted text is not used on raised cards smaller than a title bar) |
| `color.accent-yellow` (status, titles) | surface / background | 11.5 / 13.1 | Pass |
| `color.accent-cyan` (own name, values) | surface / background / surface-raised | 8.1 / 9.3 / 6.6 | Pass |
| `color.accent-orange` | surface / background | 7.8 / 8.9 | Pass |
| `color.success` | surface | 6.5 | Pass |
| `color.danger` as text (ROUND LOST, gradient top) | surface | 4.0 | Pass as large text (≥ 3:1: PixelFont p = 11 is 77 units tall), and the outline gives 4.5+ |
| Kill-feed name of other players `#FF8080` | background | 7.8 | Pass |
| White button label | its outline `color.edge` | 19.4 | Pass |
| White button label, measured on the fill only | success / info / danger / accent-orange / special / surface-raised | 2.5 / 4.8 / 4.2 / 2.1 / 5.4 / 13.6 | Pass only through the outline on green and orange; the outline is therefore part of the `type.label` token and may never be removed |
| Disabled label (45% white) | disabled fill | — | Exempt (SC 1.4.3 excludes inactive components); the greyed look is the cue |

**Table 6.34 — Non-text contrast** (≥ 3:1 against the adjacent colour)

| Element | Against | Ratio | Result |
| --- | --- | --- | --- |
| Button border (fill + 35% white) | surface / background: success 9.1 / 10.4, info 6.3 / 7.2, danger 6.5 / 7.5, accent-orange 10.1 / 11.5, special 6.0 / 6.9, surface-raised 3.7 / 4.2 | ≥ 3.7 | Pass |
| HP block `#4FD07A` | lost block `#1A2033` | 8.2 | Pass |
| Joystick knob ring (cyan) | joystick base | 7.9 | Pass |
| FIRE / DASH / POWER icons (white with dark outline) | button | ≥ 19 to the outline | Pass |
| Text field and slider well border `color.border` | surface | 1.9 | **Fail**: border becomes `color.on-surface-muted` (5.6) |
| Joystick base border `color.border` | base over the arena floor `#161D2E` | 1.9 | **Fail**: border becomes `color.on-surface-muted` (5.5) |
| Window frame border | background | 2.2 | Not required: a window frame is decoration, not a control (SC 1.4.11) |

### 6.9.3 Touch targets

**Table 6.35 — Touch targets today, in dp at the 360 dp floor and in pt on DEV-01** (≥ 48 dp and ≥ 44 pt required)

| Target | Height in units | dp at the floor | pt on iPhone 17 | Result |
| --- | --- | --- | --- | --- |
| Joystick (100%) | 320 | 107 | 119 | Pass |
| FIRE (100% / 80%) | 240 / 192 | 80 / 64 | 89 / 71 | Pass |
| DASH, POWER (100% / 80%) | 170 / 136 | 57 / 45 | 63 / 51 | Pass at 100%; fails 48 dp at 80% |
| PLAY | 110 | 37 | 41 | Fail |
| Title and window buttons (PRACTICE, DONE, CREATE, LEAVE, START...) | 84–100 | 28–33 | 31–37 | Fail |
| Settings choices, MENU, fields | 80–84 | 27–28 | 30–31 | Fail |
| Row buttons JOIN, KICK, REMOVE | 64 | 21 | 24 | Fail |
| LAN room-list JOIN, address JOIN (SCR-06) | 50 / 70 | 17 / 23 | 19 / 26 | Fail |

The match controls, where speed matters most, pass at the default size; nearly every menu button is too short, although all are wide. **Decision O-16** (2026-11-08, built in A02): keep NFR-09 at 48 dp and change the menus. Every target gets a hit area of at least 144 × 144 units through transparent padding (`Graphic.raycastPadding`) on a visible frame at least 112 units tall; stacked buttons are spaced so that hit areas do not overlap (centre pitch ≥ 144); list rows grow to 144 units; DASH and POWER keep a 144-unit hit area at any button size, so 80% shrinks only how they look. Lowering the bar instead (for example to WCAG 2.2's 24 px minimum) was not suggested, because the lecture teaches 48 dp and NFR-09 already promises it.

### 6.9.4 Colour-blind-safe player colours

Each ship has one of six tints (`ShipSkins.Tints`, used for the ship, its bullets and its trail). With up to 8 ships and 6 skins, two players can share a tint, so the game never relies on tint alone: every ship carries its pilot name, the own name is cyan and bots are grey (`ShipNameTag`). Table 6.36 checks the tints anyway, because in a fast fight a player reads the colour of a bullet before the name.

**Table 6.36 — Ship tints under colour-vision-deficiency simulation** (smallest CIEDE2000 difference between any two tints; Machado et al. 2009 at full severity; ≥ 10 taken as "clearly different at a glance", a threshold chosen by the team)

| Set | Tints | Normal vision | Protanopia | Deuteranopia | Tritanopia | Contrast with the arena floor |
| --- | --- | --- | --- | --- | --- | --- |
| Today | red `#FF5A5A`, green `#5AE07A`, blue `#5A9AFF`, purple `#C07AFF`, teal `#5AE0E6`, grey `#E8ECFF` | 24.0 | **3.8** (blue–purple) | **2.7** (blue–purple) | **5.4** (green–teal) | 5.5–14.3 |
| Decision O-17 | red `#FF5A5A`, yellow `#F0E442`, green `#1FBF8F`, pink `#E07AB8`, blue `#3C8CFF`, grey `#E8ECFF` | 23.3 | 12.0 | 14.8 | 12.7 | 5.1–14.3 |

Today blue and purple look the same to about 1 in 12 men (red-green colour blindness), and green and teal are close for tritanopes. **Decision O-17** (2026-11-08, built in A02) keeps red and grey and recolours the other four ship sprites to the set above, built from the Okabe–Ito colour-blind-safe palette and lightened for the dark floor; every pair then stays at least 12 apart under all three simulations and above 5:1 against the floor. With 6 skins, NFR-09 now reads "the 6 ship tints, with the pilot name on every ship".

**Re-check on the mockups (task DRW-21, 2026-11-08).** `docs/report/a01/mockups/audit.mjs` recomputed Table 6.36 independently: today's tints 3.8 (protanopia), 2.6 (deuteranopia), 5.5 (tritanopia); decision O-17 12.2, 14.8, 12.7. The small differences from the table are rounding; the conclusion is the same.

### 6.9.5 One-handed and left-handed play

The game needs two thumbs, so "one-handed" here means the menus: every menu action can be done with one thumb with a single tap (no swipe-only or long-press-only action; sliders also move by tapping on their track). In the match, DASH and POWER also work with a plain tap, so their drag-to-aim is never required; only the aim joystick needs a drag, which WCAG 2.2 SC 2.5.7 Dragging Movements allows because aiming by drag is essential to the game. For left-handed players HAND = LEFT mirrors the whole control layout, and CONTROLS LAYOUT lets any player drag each control where their thumb rests; positions are saved per device.

### 6.9.6 Known limits and what the game does instead

| Limit | Reason | What the game does instead |
| --- | --- | --- |
| **System font size** (Android font scale, iOS Dynamic Type) is not applied | Unity draws its own UI on one surface; it does not receive the system font scale, and the pixel font is rendered to bitmaps at whole art-pixel sizes, so arbitrary scaling would blur it and break the fixed landscape layouts | Every text is at least 12 sp at the 360 dp floor (Table 6.6, O-16); VT323 auto-sizes to its box; the BUTTONS slider enlarges the match controls to 130%. Reading system font scale and scaling the type tokens (by whole art pixels, up to 1.5×) is a Could for a later version |
| **TalkBack / VoiceOver** do not read the menus | A Unity canvas is one view for the operating system; Unity 6 offers an accessibility-hierarchy API, but each screen's nodes would have to be built and kept in sync by hand. The match itself is a real-time visual shooter that cannot be played without sight, so labels would make only the menus accessible | Menus use few, large, clearly labelled buttons; every message is text, not only an icon. Labelling the menus with Unity's accessibility API is listed as a Could |
| **Reduce motion** is not offered | Screen shake is short (strength 0.25 for 0.18 s, only when the own ship is hit) and no scene animates for long | Shake and flashes are kept below the NFR-21 limit; a REDUCE MOTION switch is a Could |

### 6.9.7 Accessibility check on the mockups

Task DRW-21 ran the checks on the rendered mockups with a script (`docs/report/a01/mockups/audit.mjs`, WCAG 2.2 formula) instead of on the token list alone, reading every label and control that is on top in all 19 boards. It covers the mockups, not the build, and was not repeated with an outside tool.

- **Text contrast.** The first run found three pairs under 4.5:1 that the token table could not show, because they sit on tinted fills: the muted map description on the selected map card (2.75), LOSS in `color.danger` on a history row (3.25) and the cyan own name on the highlighted leaderboard row (4.43). The mockups now use `color.on-surface`, `#FF8080` and a weaker row tint. The map card exists in the build, which must make the same change in A02.
- **Non-text contrast.** Field, slider-well and joystick-base borders use `color.on-surface-muted`, as Table 6.34 requires. The build still uses `color.border` until A02.
- **Layout.** No text overflows its box after auto-size, and no two match controls overlap, including left-handed at 130%.
- **Touch targets.** The mockups keep today's button heights (50–110 units, 17–37 dp), so every menu button still fails 48 dp, as Table 6.35 says; the match controls pass (57–104 dp). Decision O-16 closes this in A02. The boards of the affected screens are redrawn then, because rows closer than 144 units must be re-laid out; until that work they show today's sizes.

---

## 6.10 Micro-Interactions and Game Feel

The lecture's model of a micro-interaction (trigger → rules → feedback → loops and modes) is how the game's feel is designed: each event the player causes or suffers has visual, sound and touch feedback, all well under 400 ms so it feels instant.

**Table 6.37 — Micro-interactions**

| Trigger | Rules | Feedback (visual / sound / haptic) | Loops and modes | Code |
| --- | --- | --- | --- | --- |
| Tap any menu button | Same frame | Button pushed in (bevel removed, 20% darker) / square-wave click blip / — | Disabled buttons give no sound | `PixelButton`, `ScreenFx.Click` |
| FIRE | One bullet per tap if ammo > 0; recoil pushes the ship back | Muzzle flash 0.07 s, ship moves back / shot sound / — | Ammo ring loses a pip and refills like a clock; empty → FIRE greys out | `GameEffects.MuzzleFlash`, `FireAmmoRing` |
| Own bullet hits an enemy | Bullet removed near a ship | Hit marker / — / light vibration | Counts toward accuracy on the result screen | `MatchStats.BulletGone` |
| Own ship is hit | Health drops | White flash on the ship, camera shake 0.25 for 0.18 s, red glow on the side the hit came from / hit sound (`AudioManager.PlayHit`) / medium vibration | At 1 HP in Quick Match: red edge vignette pulses about once a second | `Health.PlayHitEffects`, `HitDirectionIndicator`, `PlayerStatusHud` |
| Kill | Own kill confirmed by the host | "+1" floating over the victim, kill-feed line / hit sound of the last hit / heavy vibration | 2+ quick kills: DOUBLE KILL banner | `MatchStats.Kill`, `MatchHud` |
| Own death | Ship destroyed | Explosion, RESPAWNING or pilot ejected / hit sound / heavy vibration | Quick Match: back after 3 s; Classic: pilot rebuilds after 4 s | `MatchStats.Kill`, `PlayerStatusHud` |
| DASH | A stamina charge is available | Ship bursts forward, stamina bar drops; while held, an arrow shows the dash direction / — / light vibration | 3 charges refill over time | `ShipArcDash`, `MobileControls` |
| POWER with Laser or Missile | Held item, drag to aim | Ship turns with the drag; release fires after 0.12 s / the item's own sound / — | Drag back to the centre X to cancel | `MobileControls.PowerFireDelay` |
| Enemy off screen; bullet incoming from off screen | Nearest enemy outside the view | Red arrow on the edge; small yellow warnings / — / — | Blinks to catch the eye | `EdgeIndicators` |
| Match starts | Host's countdown | 3-2-1 in large digits, FIGHT! / — / — | Ships held, aiming allowed | `MatchHud` |
| Match ends | Result | YOU WIN! with the winner's ship and pixel fireworks, or YOU LOSE / — (`AudioManager` has victory and defeat clips that nothing plays yet: gap, section 6.12) / — | — | `MatchHud`, `UiFireworks` |

---

## 6.11 Usability Evaluation

The lecture asks for usability testing on the prototype before production code, by observation (moderated) and by numbers. The test is task REP-02, moderated by a member who did not design the screens; it reuses the consent and think-aloud rules of the interview script (Appendix D).

**Table 6.38 — Usability tasks and success criteria** (5 participants who have not played Astro Clash; prototype for P-3, P-6 and the Planned screens, build on DEV-02 for the rest)

| Task | Instruction to the participant | Success | Target |
| --- | --- | --- | --- |
| U-1 | "Start a practice match against bots." | Reaches the countdown | ≤ 30 s, ≤ 1 misclick |
| U-2 | "Join any online game." | In a room | ≤ 20 s |
| U-3 | "Create a private room and tell me its code." | Reads the code aloud | ≤ 45 s |
| U-4 | "Join your friend's game on the same Wi-Fi." Then, with the room finder blocked: "Join again; the address is on your friend's screen." | Joins the listed room; then joins by the address shown in the host's room | ≤ 60 s |
| U-5 | "Put the joystick on the right and make the buttons bigger." | HAND = LEFT and BUTTONS > 100% | ≤ 40 s |
| U-6 | "Find how many matches you have won." | Reads the total in SCR-17 | ≤ 20 s |
| U-7 | "Remove everything the game stored about you online." | Confirms the deletion, can say what stayed | ≤ 40 s |

Measures per task: completion rate, time on task, misclicks (taps outside a target or on a wrong one), and one "what did you expect here?" note per hesitation. Every failed task becomes a fix before A02, logged in Appendix B.

**Table 6.39 — Nielsen's heuristics, preliminary review by the authors** (from the code and this specification; REP-02 confirms or overturns each line)

| Heuristic | Verdict | Evidence or problem |
| --- | --- | --- |
| 1 Visibility of system status | Pass | Status lines, launch overlay, countdown, ready count; R1 |
| 2 Match with the real world | Pass | Plain words (HOST, JOIN, READY); tips during loading |
| 3 User control and freedom | Pass | Back closes windows; every window has a way out; LEAVE at any time |
| 4 Consistency and standards | Partial | One kit for every screen; but LEAVE sits on the right of the result window while dialogs put the forward action on the right (section 6.12) |
| 5 Error prevention | Partial | Name cleaned; an incomplete LAN address is refused before connecting; LAN rooms are picked from a list instead of typed; deletion confirmation Planned (FR-33) |
| 6 Recognition rather than recall | Pass | All match options visible at once (SCR-05); room code shown in the room |
| 7 Flexibility and efficiency | Pass | QUICK JOIN; LAN rooms found automatically, address as a shortcut; movable controls |
| 8 Aesthetic and minimalist design | Pass | One accent per window; HUD only in corners |
| 9 Recognise, diagnose, recover from errors | Pass | Messages say what and what next (R3) |
| 10 Help and documentation | Pass | Tutorial, control hints, power-up guide |

**Table 6.40 — Usability results**

| Task | Completion (n = 5) | Median time | Misclicks | Problems seen | Fix |
| --- | --- | --- | --- | --- | --- |
| U-1 to U-7 | TODO(team) | TODO(team) | TODO(team) | TODO(team) | TODO(team) |

`TODO(team)`: results of REP-02 (moderator to be chosen when REP is split; not Khôi), filled by 2026-11-09 morning so chapter 7 can use them. If the prototype is late, U-1, U-2, U-4 and U-5 run on the build and the COL-03 playtests (Appendix F) are cited as well.

---

## 6.12 Gaps Between Today's UI and This Design

Each row is work committed before A02 and is listed in section 7.4; rows marked O-16 or O-17 follow those decisions of 2026-11-08.

**Table 6.41 — UI gaps to close before A02**

| Gap | Screens | Change before A02 | Requirement | Size |
| --- | --- | --- | --- | --- |
| Menu targets 21–37 dp tall (O-16) | SCR-01–SCR-08, SCR-11–SCR-14 | Hit area ≥ 144 × 144 units with raycast padding, visible frame ≥ 112, centre pitch ≥ 144, rows 144 tall | NFR-09 | Medium |
| DASH and POWER below 48 dp at 80% size (O-16) | SCR-10 | Keep a 144-unit hit area at every button size | NFR-09, FR-28 | Small |
| Captions at 24–28 units and PixelFont at p = 3 (O-16) | SCR-01, SCR-02, SCR-06, SCR-15, SCR-19 (address line at 22) | Caption ≥ 30, PixelFont ≥ 4 for anything the player must read | NFR-09 | Small |
| Field, slider-well and joystick-base borders at 1.9:1 | SCR-02, SCR-03, SCR-06, SCR-10, SCR-14 | Border `color.on-surface-muted` | NFR-09 | Small |
| Blue and purple ships the same under red-green colour blindness (O-17) | SCR-07, SCR-10 | Recolour 4 ship sprites and `ShipSkins.Tints` to the proposed set | NFR-09 | Medium (art) |
| No offline state in the lobby | SCR-02 | After 10 s without Internet: offline message + RETRY | NFR-13, R2 | Done 2026-11-06 (PR #6) |
| PRACTICE starts at once with 3 bots (O-5) | SCR-01, SCR-05 | Practice setup in SCR-05 with START | FR-04 | Done 2026-11-07 (PR #7) |
| No HISTORY / LEADERBOARD entry | SCR-01 | Row of two buttons | FR-26, FR-27 | Small |
| No match history screen | SCR-17 | Screen with the states of Table 6.26 | FR-26 | Medium (already in section 7.4) |
| No leaderboard screen | SCR-18 | Screen with the states of Table 6.27 | FR-27 (Should) | Medium |
| No DELETE ONLINE DATA | SCR-14 | Button, confirmation and states of Table 6.23 | FR-33 | Small (already in section 7.4) |
| No sync line on the result | SCR-12 | Saved / uploading / will upload line | FR-25 | Small |
| LEAVE on the right of the result window | SCR-12 | Order LEAVE, then PLAY AGAIN / READY on the right | Heuristic 4 | Small |
| Victory and defeat clips never played | SCR-12 | Call `AudioManager.PlayVictory` / `PlayDefeat` when the result opens | FR-18 | Small |
| Room with only the host gives no hint | SCR-04 | "Share the code or add bots in MATCH SETTINGS." | FR-07, FR-23 | Small |

---

## Rubric Check

**Table 6.42 — Coverage of the Excellent band of criterion 1.6**

| Excellent phrase (rubric 1.6) | Where this chapter meets it | Status |
| --- | --- | --- |
| Complete user flows | 6.1 information architecture with all 19 screens (Table 6.1, Figure 6.1); 6.2 main flow from launch to the end of a match (Figure 6.2, Table 6.2) and four detailed flows with every error branch (Figures 6.3–6.6); every use case mapped to a flow (Table 6.3) | Met; Figures 6.1–6.6 to export (DRW-15, DRW-16) |
| Consistent hi-fi mockups | 6.4 design system with tokens taken from the code (Tables 6.4–6.8); 6.6 rules for the frames, 19 boards with every state listed (Table 6.29, Figures 6.9–6.27) | Spec met; images `TODO(team)` (DRW-18, DRW-19) |
| Following Material/HIG | 6.8: 17 guidelines mapped, each deviation with its reason (Table 6.31) | Met |
| Loading/empty/error states | 6.5: shared rules (Table 6.9) and the three states of every screen, SCR-01–SCR-19, with the exact messages (Tables 6.10–6.28); component states (Table 6.8) | Met |
| Clickable prototype | 6.7: six prototype flows covering Figures 6.2–6.6 (Table 6.30) | Spec met; link `TODO(team)` (DRW-20) |
| Accessibility considered | 6.9: 16-point checklist (Table 6.32), computed contrast (Tables 6.33–6.34), touch targets in dp and pt (Table 6.35), colour-blind simulation with a proposed palette (Table 6.36), left-handed and one-thumb menus, font scaling and screen readers as known limits with reasons | Met; three gaps (O-16, O-17, borders) committed in 6.12; DRW-21 re-checks the mockups |
| (Process) wireframe → mockup → prototype, usability testing | 6.3 lo-fi stage (Figure 6.7); 6.11 test plan (Table 6.38), heuristic review (Table 6.39) | Plan met; photos and results `TODO(team)` (DRW-17, REP-02) |

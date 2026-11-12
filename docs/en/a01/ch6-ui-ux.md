# Chapter 6 — UI/UX and Mockups

> A01 specification, criterion 1.6 (15 points). Written with `/a01-chapter 6` on 2026-11-04 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`). Every colour, size, label, message and timing below was read from `Assets/_Project/Scripts/UI/` (`PixelUI`, `PixelFont`, `LobbyScreen`, `MainMenu`, `MatchHud`, `MobileControls`, `SettingsPanel`, `GameMenu` and the others named in each table); Planned screens and states follow chapters 2 and 5.
> IDs come from the master tables in `outline.md` (SCR-01–SCR-19; SCR-09 is the launch screen since decision O-13; SCR-14 carries DELETE ONLINE DATA, FR-33). SCR-19 (LAN room) was added on 2026-11-04, when Khôi's LAN commit `60f1dfa` replaced typing an IP and port with a room finder and a waiting room; sections 6.1, 6.2.3, 6.4, 6.5 and 6.8 follow that code. Two new docs-vs-code items found while writing are listed as decisions O-16 (touch targets and text sizes) and O-17 (ship tints) in `outline.md` and `decisions.md`; both were decided on 2026-11-08 for A02.
> Contrast ratios and colour distances in sections 6.3 and 6.8 were computed by the agent from the hex tokens with the WCAG 2.2 relative-luminance formula, the Machado et al. (2009) colour-vision-deficiency matrices and CIEDE2000; task DRW-21 re-checks them on the mockups with WebAIM and a Figma simulator. Mockup images, the prototype link, the lo-fi photos and the usability results are `TODO(team)`.
> **A02 is accepted against this chapter** under criterion 2.3 (matches the mockups, handles loading/empty/error states, works across screen sizes).

This chapter specifies what the player sees and touches.

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this design; *Planned* = not in code yet; *Decided for A02* = decided in O-16 or O-17 (2026-11-08) and built in A02; the build and the mockups still show today's values.

---

## 6.1 Information Architecture

Astro Clash is a landscape, full-screen game, so it does not use the bottom navigation bar of content apps. It keeps the rule behind that pattern, *3–5 primary destinations, always one tap away*, in a **hub-and-spoke** structure: the title screen (SCR-01) is the hub with five primary actions (PLAY, PRACTICE, TUTORIAL, SETTINGS and, Planned, HISTORY / LEADERBOARD); every secondary task opens as a **window** over the current screen (the lecture's "modal sheet for a temporary sub-task"); and a match is a separate full-screen **mode** whose only persistent control is the MENU button. Three rules hold everywhere:

1. **Back is predictable.** The Android Back button (Escape on PC) closes the top-most window; with nothing open in a match it opens the pause menu (`BackButton.cs`). Every window also has its own CLOSE, DONE, CANCEL or BACK button, because iPhones have no system Back button.
2. **Settings are never more than one tap away**: from the title screen, the lobby top bar and the in-match pause menu.
3. **Leaving a match always lands somewhere known**: Practice returns to the title screen, LAN and Online return to the lobby (`MainMenu.ShowOnNextVisit`, `SessionExit`).

**Table 6.1 — Screen inventory**

| ID | Screen | Opened from | Leads to | FR | Status |
| --- | --- | --- | --- | --- | --- |
| SCR-01 | Title screen (welcome window on first launch) | App launch; leaving a Practice match | SCR-02, SCR-05 (Practice), SCR-14, SCR-15, SCR-17, SCR-18 | FR-01, FR-03, FR-04 | Built (HISTORY / LEADERBOARD row Planned) |
| SCR-02 | Lobby: room list | SCR-01 PLAY; leaving an online or LAN match | SCR-01, SCR-03, SCR-04, SCR-06, SCR-07, SCR-08, SCR-14, SCR-16 | FR-01, FR-07–FR-09 | Built |
| SCR-03 | Create room dialog | SCR-02 CREATE | SCR-04 | FR-07 | Built |
| SCR-04 | Room (waiting room) | SCR-03; joining a room | SCR-05, SCR-09, SCR-02 | FR-07, FR-09–FR-11, FR-23, FR-32 | Built |
| SCR-05 | Match settings panel | SCR-04, SCR-06, SCR-19 (host), SCR-01 PRACTICE, offline SCR-02 PRACTICE | Back to its opener; SCR-09 (Practice START) | FR-04, FR-10, FR-22, FR-23, FR-32 | Built (Practice use built 2026-11-07, decision O-5) |
| SCR-06 | LAN play dialog: rooms on this Wi-Fi, HOST A ROOM, join by address | SCR-02 LAN PLAY (SAME WI-FI); SCR-19 when the room closes | SCR-05, SCR-19 | FR-05, FR-06, FR-10, FR-23 | Built |
| SCR-07 | Ship skin picker | SCR-02 loadout CHANGE | Back to SCR-02 | FR-02 | Built |
| SCR-08 | Map picker | SCR-02 loadout CHANGE (host or no room) | Back to SCR-02 | FR-10 | Built |
| SCR-09 | Launch screen (gameplay tip while the map loads) | START in SCR-04 or SCR-05 (Practice); an online client when the host starts | SCR-10; back to the opener on failure | FR-04, FR-11 | Built |
| SCR-10 | Match HUD and touch controls | SCR-09 | SCR-11, SCR-12, SCR-13 | FR-12–FR-17, FR-21, FR-31 | Built |
| SCR-11 | Pause menu | SCR-10 MENU or Back | SCR-10, SCR-14, SCR-16, controls layout editor; leave → SCR-01 or SCR-02 | FR-20 | Built |
| SCR-12 | Result screen | End of match or round | SCR-10 (rematch, next round); leave → SCR-01 or SCR-02 | FR-15, FR-16, FR-18, FR-19, FR-25 | Built (sync line Planned) |
| SCR-13 | Connection-lost panel | Losing the host | SCR-02 (button or after 6 s) | FR-24 | Built |
| SCR-14 | Settings | SCR-01, SCR-02, SCR-11 | Back to its opener; control-hint preview (SCR-15) | FR-28, FR-30, FR-33 | Built (DELETE ONLINE DATA Planned) |
| SCR-15 | Tutorial and control hints | SCR-01 TUTORIAL; first match; SCR-14 GUIDE | Back to its opener | FR-29 | Built |
| SCR-16 | Power-up guide | SCR-02 POWER-UPS, SCR-11 POWER-UPS | Back to its opener | FR-14, FR-29 | Built |
| SCR-17 | Match history | SCR-01 HISTORY | SCR-01; empty state → SCR-05 (Practice) | FR-25, FR-26 | Planned |
| SCR-18 | Leaderboard | SCR-01 LEADERBOARD | SCR-01 | FR-27 | Planned (Should) |
| SCR-19 | LAN room (waiting room) | SCR-06 HOST A ROOM, a room's JOIN or the address JOIN | SCR-10 (host START); SCR-05 (host CHANGE); SCR-06 (LEAVE, room closed, host unreachable) | FR-05, FR-06, FR-10, FR-11, FR-23 | Built |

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

A user flow is the path a player takes to finish one task; every arrow is a place where the player may hesitate or give up, so each one below has a screen, a feedback and an error branch. Figure 6.2 is the whole journey from launch to the end of a match; Figures 6.3–6.6 open each part with its error branches.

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

From a fresh install to a running practice match is **two taps**, and from the title screen to an online room is also two, which serves the problem statement of chapter 1 ("a PvP game that starts in under a minute, needs no account").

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

---

## 6.3 Design System

The UI is drawn in code by one kit, `PixelUI` (CMP-01), so every screen already shares one palette, one frame and two fonts. This section turns that kit into named tokens, so the mockups (section 6.5) and any new screen use exactly the same values, and so A02 can check "matches the mockups" value by value.

### 6.3.1 Colour tokens

The palette is 14 colours, all from `PixelUI` (the 16–32 colour limit of the art direction leaves room for the ship and map art). Each token has one role, in the spirit of Material's colour roles: surfaces, content on them, and accents that mean the same thing on every screen.

**Table 6.2 — Colour tokens** (hex values from `PixelUI.cs`; ratios computed against the surface they are used on, section 6.8.1)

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

Player identity colours are separate tokens: own name `color.accent-cyan`, other players white `#FFFFFF` on the ship, `#FF8080` in the kill feed, bots grey; and the six ship tints of `ShipSkins` (section 6.8, decision O-17).

### 6.3.2 Components and their states

The lecture's hand-off list asks for every component in its Default, Pressed, Disabled, Error and Empty states. Table 6.3 defines them once; the screens in section 6.4 only say which components they use.

**Table 6.3 — Components and their states**

| Component | Default | Pressed / active | Disabled | Error | Empty / loading | Code |
| --- | --- | --- | --- | --- | --- | --- |
| Button | Fill token + white PixelFont label, raised bevel | 20% darker, bevel removed, click blip | Fill blended 65% toward `color.surface`, label at 45% opacity, no sound | — (errors show beside it, never by recolouring the button) | — | `PixelButton` |
| Choice button (two or three options) | `color.surface-raised` | Selected option takes its accent fill | As Button | — | — | `SettingsPanel.AddChoice`, `MatchSettingsPanel` |
| Stepper "−  N  +" | Value in the middle | As Button | − or + disabled at the limit (bots 0–7, Practice 1–7) | — | — | `PixelUI.Stepper` |
| Slider | Cyan fill in a dark well, value in % beside it | Handle follows the finger | — | — | — | `PixelUI.Slider` |
| Text field | Dark well, `color.border` frame (to become `color.on-surface-muted`, section 6.8), muted italic placeholder | Caret, text in `color.on-surface` | — | Invalid input is cleaned (name) or explained in the status line (code, IP) | Placeholder ("Your name", "Lobby code", "Lobby name") | `PixelUI.InputField` |
| List row | `color.surface-raised` row with columns | Row JOIN button | — | — | List shows the empty message in its middle | `PixelUI.ScrollList`, `Row` |
| Window | `color.surface` body, title bar with accent frame, scrim behind | — | — | Red accent (HOST LEFT) | — | `PixelUI.Window` |
| Status line / toast | Yellow VT323 line at the bottom of the panel (lobby) or under the timer (match) | — | — | Same component carries the error text | — | `LobbyScreen.ShowStatus`, `MatchHud.ShowToast` |
| Banner (Planned) | Yellow line above a list + RETRY | — | — | "Showing matches saved on this phone" | — | planned, SCR-17 |
| Loading indicator | Animated PixelFont dots ("Updating...", "Joining...") or skeleton rows | — | — | — | Shown within 100 ms of a request (NFR-13) | status line today; skeleton rows Planned |
| Launch overlay | Full-screen starfield, PixelFont headline, TIP + random tip | — | — | Times out after 25 s | It is itself the loading state | `LobbyScreen.BuildLaunchOverlay` |

**Figure 6.7 — Design system sheet** (task DRW-18: colour tokens of Table 6.2 and every state of Table 6.3, drawn with the same UI kit as the mockups)

![Design system sheet (task DRW-18, Khôi)](../../../deliverables/a01/figures/fig-6-7-design-system-sheet.png)

The sheet and every mockup are drawn by one small UI kit (`deliverables/a01/mockups/astro-ui.js`) that copies `PixelUI` and reads the pixel font, the item icons and the map previews straight from the game code (`PixelFont.cs`, `ItemIcons.cs`, `MapCatalog.cs`). A token is defined once there, so changing it changes every mockup, and the mockups cannot drift from the build.

---

## 6.4 Screen Specifications

### 6.4.1 Rules shared by every state

**Table 6.4 — Rules for loading, empty and error states**

| Rule | Detail | Source |
| --- | --- | --- |
| R1 Visible within 100 ms | Any wait longer than a frame shows a loading state within 100 ms: a status line, the launch overlay or skeleton rows | NFR-13; lecture: visibility of system status |
| R2 Never for ever | Every wait has a limit: launch 25 s, backend 10 s, lost host ≤ 5 s; then the screen moves to its error state | NFR-04, NFR-13 |
| R3 Errors say what and what next | An error message names what failed and the next step ("Check the IP and that both devices are on the same Wi-Fi"), in the player's language; no codes or stack traces | Nielsen heuristic 9; chapter 5 Table 5.5 |
| R4 Errors stay in their screen | Backend errors never open a blocking pop-up and never stop a menu or a match; the screen that made the call shows them | Chapter 5 section 5.6 |
| R5 Empty is an invitation | An empty list says why it is empty and offers the next action (CREATE, PRACTICE, ALL filter) | Material empty states |
| R6 Local first | A screen that has local data shows it at once and refreshes from the network behind it | FR-25, FR-26 |
| R7 No state by colour alone | Every state also has text or shape (label, icon, greyed-out button) | WCAG 2.2 SC 1.4.1 |
| R8 Not applicable is explained | A screen with no loading, empty or error state says why in its table | — |

### 6.4.2 Screens

Table 6.5 gives the three states of every screen; the mockups of section 6.5 show its elements, and Table 7.1 traces each screen to its requirements. Messages in quotes are the exact strings in the code (Built) or in chapters 2 and 5 (Planned); all exist in English and Vietnamese (`Loc`, NFR-15).

**Table 6.5 — Loading, empty and error states of every screen**

| Screen | Loading | Empty | Error |
| --- | --- | --- | --- |
| SCR-01 Title screen (Built) | None of its own: the screen is built in code in the first frame and fades in (0.3 s); the time before it is the cold start, bounded by NFR-02 (title usable ≤ 4 s) | No saved name = the first-launch state above | Nothing on this screen depends on the network; backend sign-in failures are silent and retried (AC-03.3). A name with nothing usable keeps the previous name (AC-01.4) |
| SCR-02 Lobby: room list (Built) | List area: "Connecting to online services..." until Unity Services are ready; the list refreshes by itself while visible; status line "Joining...", "Looking for a match...", "Creating the lobby..." | "No open lobbies yet. Create one!" in the middle of the list, with CREATE and QUICK JOIN still visible (QUICK JOIN creates a room when none is open); with a filter: "No lobbies with this mode. Try ALL, or create one!" | Status line (6 s): "Could not load the lobby list.", "Could not join that lobby.", "Could not join with that code.", "The lobby is no longer available.", "Type a lobby code first.", "Still connecting to online services. Try again in a moment.", "You are no longer in that lobby." **Planned offline state:** after 10 s without Internet the list area shows "No Internet connection. LAN PLAY and PRACTICE still work." with RETRY, instead of "Connecting..." for ever (R2) |
| SCR-03 Create room dialog (Built) | The dialog closes and the lobby status line shows "Creating the lobby..."; the room view opens when it exists | An empty name is allowed: the room is called "Astro Clash room" | "Could not create the lobby." in the status line; the list stays usable so the player can try again |
| SCR-04 Room (waiting room) (Built) | Player rows update from the lobby poll; START shows the launch overlay at once (SCR-09) | Only the host in the room: the list shows the host's row and, Planned, the line "Share the code or add bots in MATCH SETTINGS." The host may start alone with bots (FR-23) | Status line: "Could not change the mode.", "Could not change the bots.", "Could not change the map.", "Could not change the bot level.", "Could not change the match time.", "Could not remove that player.", "Could not tell the lobby that the game started." Kicked or room closed → list with "You are no longer in that lobby." Start failure → "The game did not start. Check your connection and try again." (AC-11.2) |
| SCR-05 Match settings panel (Built) | Not applicable: values are local (LAN, Practice) or written to the lobby data in the background (room); the card changes at once | Not applicable: every option has a default (Quick Match, 120 s, Normal; 0 bots in a room or LAN, 3 in Practice) | Room: the lobby write fails → the status line of SCR-04 ("Could not change ...") and the value goes back on the next poll. Non-hosts see the values read-only with "Only the host can change these." |
| SCR-06 LAN play dialog (Built) | While the dialog is open the phone looks for rooms every 2.5 s (API-31); a room that stops answering leaves the list after 7 s. A JOIN moves straight to SCR-19, which shows "Connecting to the host..." | No room found: "Looking for rooms... Ask a friend on the same Wi-Fi to press HOST." The address field holds this network's part (for example `192.168.1.`) or the last address used on it; the first room found fills it in | In the status line: "Could not host. Is the port already in use?", "Type the host's full address, shown in its LAN room.", "Could not start the connection." Back from SCR-19: "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." (after 15 s) or "The host closed the room." |
| SCR-07 Ship skin picker (Built) | Not applicable: sprites are in the build | Not applicable: the build always has 6 skins | Not applicable: no network; during a match the picker is not offered (AC-02.3) |
| SCR-08 Map picker (Built) | Not applicable: previews are drawn from the build | Not applicable | Non-host in a room: CHANGE is disabled with "The host picks the map". Room write fails → "Could not change the map." in the lobby status line |
| SCR-09 Launch screen (Built) | This screen is the loading state of every start path (decision O-13) | Not applicable | After 25 s without the map the overlay closes and the opener shows "The game did not start. Check your connection and try again." (LAN no longer uses this screen: the LAN room SCR-19 covers the wait) |
| SCR-10 Match HUD and touch controls (Built) | Countdown 3 s with ships held (FR-17); between Classic rounds the round banner; first match: control-hint overlay (SCR-15) during the countdown | No item held: POWER shows an empty slot and does nothing. No ammo: FIRE greys out while the ring refills. Own ship destroyed: "RESPAWNING" (Quick Match) or "ELIMINATED" then "SPECTATING" (Classic) | Another player leaves: toast "<name> left the match" for 4 s (AC-24.3). Own link to the host lost: SCR-13 |
| SCR-11 Pause menu (Built) | LEAVE: scene fade (0.3 s); the lobby or title loads within 3 s (AC-20.3) | Not applicable | Not applicable: leaving always succeeds locally; if the host's link is lost while the menu is open, SCR-13 opens above it |
| SCR-12 Result screen (Built) | Clients: "Waiting for host...", after READY "You are ready. Waiting for the host..." (READY disabled); host: "n/m ready" | DRAW (equal kills) or NO SURVIVOR (Classic, nobody left): no fireworks, no winner ship | Host leaves during the result: SCR-13. Upload failure never shows here: the sync line says "Will upload when online" and the record waits in the queue (NFR-14) |
| SCR-13 Connection-lost panel (Built) | Not applicable: it is itself the error state of SCR-10 to SCR-12 | Not applicable | Shown within 5 s of the loss (NFR-04; Partial until the transport timeout is set to 5 s, O-12) |
| SCR-14 Settings (Built) | Settings: not applicable (local, instant). Deletion: "Deleting..." on the confirmation window with its buttons disabled, at most 10 s | Never signed in or nothing uploaded: DELETE ONLINE DATA disabled with "Nothing is stored online yet." | Deletion (chapter 5 Table 5.5): "Could not delete your online data. Check your connection and try again. Nothing was deleted." (offline, AC-33.3); "... Try again in a minute. Nothing was deleted." (429); success: "Your online data was deleted." (AC-33.1). The confirmation names what goes (online account, profile, uploaded results, match history on this phone) and what stays (settings, name, ship), with CANCEL on the left and DELETE in `color.danger` on the right |
| SCR-15 Tutorial and control hints (Built) | Not applicable | Not applicable; the overlay appears only on the first match and again when GUIDE is used in Settings | Not applicable |
| SCR-16 Power-up guide (Built) | Not applicable: icons and text are in the build | Not applicable | Not applicable |
| SCR-17 Match history (Planned) | Local list at once (R6) and "Updating..." within 100 ms while API-05 and API-11 load (AC-26.4) | "No matches yet. Play one!" with PRACTICE (AC-26.3); after a deletion (FR-33) the same empty state | Offline, timeout, 429, 500, 503: local list and totals with the banner "Showing matches saved on this phone" and RETRY; no freeze (AC-26.4, Table 5.5) |
| SCR-18 Leaderboard (Planned) | Five skeleton rows within 100 ms | "No scores yet for this mode." | Offline: "Leaderboard needs an Internet connection." with RETRY (AC-27.2); 429: "Leaderboard is not available right now. Try again later." with RETRY; the rest of the app is unaffected |
| SCR-19 LAN room (Built) | Guest: "Connecting..." on the board and "Connecting to the host..." until connected, at most 15 s. START: the title becomes LAUNCHING..., START is disabled and the screen fades to the map | Host alone with no bots: START is disabled and the waiting line says "Waiting for players to join...". A player who has just joined shows as "Player <n>" until their name arrives (under 1 s) | Guest not connected after 15 s, or refused: back to SCR-06 with "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." Host leaves: every guest is back in SCR-06 with "The host closed the room." |

## 6.5 High-Fidelity Mockups

The hi-fi mockups show every frame of a screen on one board, one frame per state, built from the components of Figure 6.7. They are drawn in HTML by a UI kit that copies the game's layout, pixel font and art, so a mockup and the build show the same pixels; they were drawn with an AI assistant and reviewed by Khôi (Appendix A). Frames use the 1920 × 1080 reference canvas, with 19.5:9 and 4:3 variants for the key screens (NFR-11), only design tokens, and the exact messages of section 6.4, so A02 can compare the build with them screen by screen.

**Figure 6.8 — Mockup of SCR-01 title screen** (default, first-launch welcome, Planned HISTORY / LEADERBOARD row)

![Mockup frames of SCR-01 (task DRW-19)](../../../deliverables/a01/figures/fig-6-8-mockup-scr-01-title.png)

**Figure 6.9 — Mockup of SCR-02 lobby room list** (connecting, list, empty, filter empty, offline, error status)

![Mockup frames of SCR-02 (task DRW-19)](../../../deliverables/a01/figures/fig-6-9-mockup-scr-02-lobby.png)

**Figure 6.10 — Mockup of SCR-03 create room dialog** (default, private, creating)

![Mockup frames of SCR-03 (task DRW-19)](../../../deliverables/a01/figures/fig-6-10-mockup-scr-03-create.png)

**Figure 6.11 — Mockup of SCR-04 room waiting room** (host with players and bots, host alone, guest view, error)

![Mockup frames of SCR-04 (task DRW-19)](../../../deliverables/a01/figures/fig-6-11-mockup-scr-04-room.png)

**Figure 6.12 — Mockup of SCR-05 match settings panel** (room host, guest read-only, Classic, Practice with START)

![Mockup frames of SCR-05 (task DRW-19)](../../../deliverables/a01/figures/fig-6-12-mockup-scr-05-match.png)

**Figure 6.13 — Mockup of SCR-06 LAN play dialog** (rooms found, looking for rooms, join by address, error messages)

![Mockup frames of SCR-06 (task DRW-19)](../../../deliverables/a01/figures/fig-6-13-mockup-scr-06-lan.png)

**Figure 6.14 — Mockup of SCR-07 ship skin picker**

![Mockup frames of SCR-07 (task DRW-19)](../../../deliverables/a01/figures/fig-6-14-mockup-scr-07-ship.png)

**Figure 6.15 — Mockup of SCR-08 map picker** (host, guest)

![Mockup frames of SCR-08 (task DRW-19)](../../../deliverables/a01/figures/fig-6-15-mockup-scr-08-map.png)

**Figure 6.16 — Mockup of SCR-09 launch screen** (launching, connecting, practice)

![Mockup frames of SCR-09 (task DRW-19)](../../../deliverables/a01/figures/fig-6-16-mockup-scr-09-launch.png)

**Figure 6.17 — Mockup of SCR-10 match HUD and touch controls** (countdown, playing, left-handed 130%, low ammo, last life, respawning, eliminated, toast, 19.5:9 and 4:3)

![Mockup frames of SCR-10 (task DRW-19)](../../../deliverables/a01/figures/fig-6-17-mockup-scr-10-match.png)

**Figure 6.18 — Mockup of SCR-11 pause menu** (online, practice paused, controls layout)

![Mockup frames of SCR-11 (task DRW-19)](../../../deliverables/a01/figures/fig-6-18-mockup-scr-11-pause.png)

**Figure 6.19 — Mockup of SCR-12 result screen** (win host, lose client waiting, draw, Classic round, sync line)

![Mockup frames of SCR-12 (task DRW-19)](../../../deliverables/a01/figures/fig-6-19-mockup-scr-12-result.png)

**Figure 6.20 — Mockup of SCR-13 connection-lost panel**

![Mockup frames of SCR-13 (task DRW-19)](../../../deliverables/a01/figures/fig-6-20-mockup-scr-13-connection.png)

**Figure 6.21 — Mockup of SCR-14 settings** (default, delete disabled, confirmation, deleting, deleted, error)

![Mockup frames of SCR-14 (task DRW-19)](../../../deliverables/a01/figures/fig-6-21-mockup-scr-14-settings.png)

**Figure 6.22 — Mockup of SCR-15 tutorial and control hints**

![Mockup frames of SCR-15 (task DRW-19)](../../../deliverables/a01/figures/fig-6-22-mockup-scr-15-tutorial.png)

**Figure 6.23 — Mockup of SCR-16 power-up guide**

![Mockup frames of SCR-16 (task DRW-19)](../../../deliverables/a01/figures/fig-6-23-mockup-scr-16-power.png)

**Figure 6.24 — Mockup of SCR-17 match history** (loading, list with totals, empty, offline banner, not-synced row)

![Mockup frames of SCR-17 (task DRW-19)](../../../deliverables/a01/figures/fig-6-24-mockup-scr-17-match.png)

**Figure 6.25 — Mockup of SCR-18 leaderboard** (loading, list, own row pinned, empty, offline)

![Mockup frames of SCR-18 (task DRW-19)](../../../deliverables/a01/figures/fig-6-25-mockup-scr-18-leaderboard.png)

**Figure 6.26 — Mockup of SCR-19 LAN room** (host alone, host with players and bots, guest connecting, guest waiting, launching, address copied)

![Mockup frames of SCR-19 (task DRW-19)](../../../deliverables/a01/figures/fig-6-26-mockup-scr-19-lan-room.png)

---

## 6.6 Clickable Prototype

The prototype links the frames of section 6.5 along the flows of section 6.2 (flows P-1 to P-6), so a tester can tap through every state, including those the build cannot show on demand. It is a web page that also runs on a phone browser.

**Prototype link:** <https://visionary-froyo-b11846.netlify.app> (opens `prototype.html`; the menu at the top starts flows P-1 to P-6). The same `mockups/` folder is in the submission, where opening `prototype.html` works offline.

---

## 6.7 Following Material Design and Apple's HIG

A pixel-art game cannot look like a stock Android or iOS app, and players would not want it to. It follows the *principles* of both guidelines and deviates from their *appearance* only where the art style requires it, each time with a reason and a substitute that keeps the principle. Table 6.6 maps them.

**Table 6.6 — Material Design 3 and HIG mapping**

| Guideline (source) | How Astro Clash applies it | Where | Deviation and reason |
| --- | --- | --- | --- |
| Touch targets 48 × 48 dp (Material) / 44 × 44 pt (HIG) | `size.target-min` = 144 units hit area at the 360 dp floor | Every button, field and control | Today's menu buttons are 21–37 dp tall: gap, decision O-16 (section 6.8) |
| Colour roles and contrast (Material colour system) | 14 tokens with one role each (Table 6.2); text ≥ 4.5:1 | All | No light theme: a dark space game; the dark palette meets the contrast rules on its own |
| Typography scale (Material type scale; HIG Dynamic Type) | Named type tokens with an sp floor of 12 sp | All | Pixel fonts instead of Roboto / San Francisco for the art style; VT323 for any text with Vietnamese; no Dynamic Type (section 6.8.2) |
| Dialogs: scrim, title, short content, actions at the bottom; dismiss on the left, confirm on the right (Material dialogs; HIG alerts) | `PixelUI.Window` with scrim and title bar; CANCEL left, CREATE / DELETE right | SCR-03, SCR-06, SCR-14 confirmation | Result window puts LEAVE on the right: gap (section 7.3) |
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
| Elevation and states (Material elevation, state layers, ripple) | Pixel bevel for raised, bevel removed for pressed, lighter on hover, 65% blend for disabled (Table 6.3) | All buttons | Bevel instead of shadow and ripple: soft shadows and ripples break the 4-unit pixel grid |
| Localisation (Material and HIG writing guidance) | English and Vietnamese for every string (`Loc`); buttons shrink labels to fit the longer language | All | — |

---

## 6.8 Accessibility

### 6.8.1 Checklist

**Table 6.7 — Accessibility checklist**

| # | Check | Threshold and source | How Astro Clash meets it | Evidence | Status |
| --- | --- | --- | --- | --- | --- |
| A1 | Text contrast | ≥ 4.5:1 (WCAG 2.2 SC 1.4.3, NFR-09) | Every text token on every surface it is used on | Computed from Table 6.2; re-checked on the mockups | Met (computed; re-checked on the mockups by DRW-21) |
| A2 | Non-text contrast: button edges, fields, joystick, HUD | ≥ 3:1 (SC 1.4.11, NFR-09) | Button borders 3.7–11.5:1; HUD and knob pass; field, slider-well and joystick-base edges do not yet | Computed from Table 6.2 | Gap: 3 components (section 7.3) |
| A3 | Touch targets | ≥ 48 dp / 44 pt (lecture; Material; HIG; NFR-09) | Match controls pass; menu buttons do not | Computed from the layout code | Decided (O-16), built in A02 |
| A4 | Colour-blind-safe player colours | Ship tints distinguishable under protanopia, deuteranopia, tritanopia (NFR-09) | Names on every ship; tints to be recoloured | Simulated at full severity (Machado et al. 2009) | Decided (O-17), built in A02 |
| A5 | Colour is never the only cue | SC 1.4.1 Use of Color | Result as text (YOU WIN!), health as a count of blocks, own row in cyan and listed by name, kill feed with words, WIN/LOSS as text in history | Screen specs, section 6.4 | Met |
| A6 | Left-handed layout | NFR-09; lecture | HAND = LEFT mirrors joystick and buttons (AC-28.3); any control can be dragged (CONTROLS LAYOUT) | `MobileControls.SetMirrored`, `LayoutPrefix` | Met (Built) |
| A7 | Adjustable control size | FR-28 | BUTTONS 80–130% | `GameSettings.ControlScale` | Met (Built); hit area at 80% under O-16 |
| A8 | Language | NFR-15 | English and Vietnamese, Vietnamese marks drawn in both fonts | `Loc`, `PixelFont` | Met (Built) |
| A9 | Photosensitive safety | ≤ 3 flashes per second over > 25% of the screen (SC 2.3.1, NFR-21) | Last-life vignette pulses at 0.95 per second, hint boxes at 1.27 per second; hit flash only on the ship sprite; explosions, Shockwave and Black Hole to be measured | `PlayerStatusHud.UpdateVignette` (`|sin 3t|`), `HintBlink` (`|sin 4t|`) | Met for pulses (computed); effects measured in A02 |
| A10 | Sound has a visual equivalent | Common game-accessibility practice: no information by sound alone | Every sound event also shows: hit marker, "+1", kill feed, red edge glow, incoming-bullet arrows, countdown digits | `MatchHud` | Met (Built) |
| A11 | Haptics optional | HIG haptics | VIBRATE OFF stops every vibration | `Haptics.Play` checks `GameSettings.Vibration` | Met (Built) |
| A12 | Screens and orientation | NFR-11; SC 1.3.4 allows a fixed orientation when essential | Landscape only (a two-thumb game needs it); safe area respected; 16:9 to 21:9 and 4:3 | `AdaptiveScaler`, `SafeAreaFitter` | Met; checked in the Device Simulator (chapter 3) |
| A13 | Error prevention and recovery | Nielsen 5 and 9; lecture "confirm destructive actions" | Name cleaned instead of refused; deletion confirmed; every error says what to do (R3) | Section 6.4 | Met (deletion Planned) |
| A14 | Timing | SC 2.2.1 (real-time games are an exception) | Toasts that need no action disappear; HOST LEFT also has a button | SCR-13 | Met |
| A15 | System font scaling | Lecture: support font scaling | **Known limit** (section 6.8.2) | — | Known limit, with mitigation |
| A16 | Screen reader labels (TalkBack, VoiceOver) | Lecture: labels that describe the action | **Known limit** (section 6.8.2) | — | Known limit, with mitigation |

### 6.8.2 Known limits and what the game does instead

| Limit | Reason | What the game does instead |
| --- | --- | --- |
| **System font size** is not applied | Unity draws its own UI and does not receive the system font scale; the pixel font would blur | Text is at least 12 sp at the 360 dp floor (O-16); the BUTTONS slider enlarges the match controls to 130% |
| **TalkBack / VoiceOver** do not read the menus | A Unity canvas is one view for the operating system; the match cannot be played without sight | Few, large, labelled buttons; every message is text. Labelling the menus is a Could |
| **Reduce motion** is not offered | Screen shake is short (0.18 s, only when the own ship is hit) | Shake and flashes stay below the NFR-21 limit |


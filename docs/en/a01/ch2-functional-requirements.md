# Chapter 2 — Functional Requirements

> A01 specification, criterion 1.2 (20 points). Written with `/a01-chapter 2` on 2026-11-02 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`).
> IDs come from the master tables in `outline.md` (FR, UC, SCR, CMP, API). US-nn tells the story of FR-nn; AC-nn.y is acceptance criterion y of US-nn.
> **A02 is accepted against this chapter.** Every acceptance criterion below is a pass/fail check; changing one after submission is a design change and goes into `docs/en/decisions.md` with its reason.

This chapter answers one question: *what must Astro Clash do, and how will anyone check that it does it?* It starts from the people and systems that use the game (2.1), shows them in one use case diagram (2.2), specifies each use case step by step (2.3), lists every functional requirement (2.4), turns each requirement into a user story with numbered acceptance criteria (2.5), and finally prioritises them with MoSCoW and the lecture's Impact/Effort matrix (2.6, 2.7). Section 2.8 lists the game-rule constants behind the acceptance criteria and where each lives in the code.

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this specification; *Planned* = not in code yet. Every Must that is Partial or Planned is listed in section 7.4 as work the team commits to before A02.

---

## 2.1 Actors

**Table 2.1 — Actors**

| Actor | Kind | Description | Goals in the system |
| --- | --- | --- | --- |
| Player | Primary, human | Anyone who opens the app on an Android phone (iOS is Could). Needs no account. | Play a short PvP match alone against bots, with friends on the same Wi-Fi, or online with a room code |
| Host | Primary, human; **specialises Player** | The Player who created the session (Practice, LAN host or online room owner). The host's device runs the authoritative simulation (host-authoritative model, chapter 4). | Set up the match, add bots, start, rematch or end the session |
| AI Bot | Secondary, system actor | A computer-controlled pilot run on the host's device by `BotBrain` (CMP-15). Uses the same server calls as a human (API-24–API-26). | Give the human players a fair opponent at the chosen level |
| Unity Lobby/Relay | Secondary, external service | Unity Gaming Services: anonymous Authentication, Lobby (room list and room data) and Relay (traffic through NAT) (CMP-24). | Find rooms and connect devices over the Internet |
| Backend | Secondary, external service | Supabase project (decision O-4): anonymous auth, Postgres, REST, Row Level Security (CMP-25). | Keep the profile, match history and leaderboard |
| LLM | Future, external service | Large language model behind the backend for the AI Coach (AI-04). **Not part of this version** (Won't, section 2.6). | — |

---

## 2.2 Use Case Diagram

**Figure 2.1 — Use case diagram of Astro Clash** (PlantUML source; render with any PlantUML server or the VS Code PlantUML extension and paste the image into the exported document)

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Player" as Player
actor "Host" as Host
actor "AI Bot\n<<system>>" as Bot
actor "Unity Lobby/Relay\n<<external>>" as UGS
actor "Backend\n<<external>>" as BE

Host -|> Player

rectangle "Astro Clash (mobile app)" {
  usecase "UC-01 Set up the pilot profile" as UC01
  usecase "UC-02 Play Offline vs Bot" as UC02
  usecase "UC-03 Host a LAN match" as UC03
  usecase "UC-04 Join a LAN match" as UC04
  usecase "UC-05 Create an online room" as UC05
  usecase "UC-06 Find and join an online room" as UC06
  usecase "UC-07 Configure and start the match" as UC07
  usecase "UC-08 Control the ship" as UC08
  usecase "UC-09 Play a Quick Match" as UC09
  usecase "UC-10 Play a Classic match" as UC10
  usecase "UC-11 View results and vote for a rematch" as UC11
  usecase "UC-12 Pause or leave a match" as UC12
  usecase "UC-13 Recover from a lost connection" as UC13
  usecase "UC-14 Sync and view match history" as UC14
  usecase "UC-15 View the leaderboard" as UC15
  usecase "UC-16 Change settings" as UC16
  usecase "UC-17 Learn the controls" as UC17
  usecase "UC-18 Bot plays a match" as UC18
}

Player --> UC01
Player --> UC04
Player --> UC06
Player --> UC08
Player --> UC09
Player --> UC10
Player --> UC11
Player --> UC12
Player --> UC14
Player --> UC15
Player --> UC16
Player --> UC17
Host --> UC02
Host --> UC03
Host --> UC05
Host --> UC07

UC01 --> BE
UC05 --> UGS
UC06 --> UGS
UC07 --> UGS
UC14 --> BE
UC15 --> BE
Bot --> UC18

UC09 ..> UC08 : <<include>>
UC10 ..> UC08 : <<include>>
UC02 ..> UC07 : <<include>>
UC13 ..> UC09 : <<extend>>\n(connection lost)
UC13 ..> UC10 : <<extend>>\n(connection lost)
UC11 ..> UC14 : <<include>>\n(save the result)
@enduml
```

How to read Figure 2.1:

- **Host specialises Player**: a host can do everything a player can, plus UC-02, UC-03, UC-05 and UC-07. Every player becomes a host by starting a session, so UC-02 is open to every player.
- **UC-09 and UC-10 include UC-08**: there is no match without controlling a ship.
- **UC-02 includes UC-07**: in Practice the player is the host of a local session and sets bot count, level and mode in the same Match Settings panel (decision O-5).
- **UC-13 extends UC-09/UC-10** at the extension point "connection lost": it runs only when the link drops. **UC-11 includes UC-14**: every finished match is saved and queued for upload (step 1 of UC-14), so the relation is mandatory, not an extension; the rest of UC-14 (viewing HISTORY) is started by the player.
- **AI Bot** is drawn as a system actor. A UML actor is a role played towards the system, not a separate machine: the bot plays the role of a pilot, sends the same server calls as a human (API-24–API-26) and the match rules treat it as one. The code that plays the role, `BotBrain` (CMP-15), lives in the app (chapter 4); UC-18 describes the role's behaviour. Bots join a match through UC-07 (AI-03).
- The LLM (AI-04) is not drawn: it is a future direction with no use case in this version.

---

## 2.3 Use Case Specifications

Every specification uses the same fields. Flow numbers are steps of the main flow; `3a` is an alternative or error branch that starts at step 3. **E** marks an error flow. Screens use the SCR IDs specified in chapter 6.

### UC-01 Set up the pilot profile

**Table 2.2 — UC-01 specification: Set up the pilot profile**

| Field | Content |
| --- | --- |
| Actors | Player (primary); Backend (secondary) |
| Requirements | FR-01, FR-02, FR-03, FR-30 (Could), FR-33 |
| Priority | Must (FR-30: Could) |
| Screens | SCR-01 Title (welcome prompt), SCR-02 Lobby (name field), SCR-07 Skin picker, SCR-14 Settings (DELETE ONLINE DATA) |
| Preconditions | The app is installed and launched. |
| Trigger | First launch (no saved name), or the player edits the PILOT name or opens the skin picker, or taps DELETE ONLINE DATA in Settings. |
| Main flow | 1. On first launch the title screen opens a welcome window with a suggested name `Player####`. 2. The player types a name and taps PRACTICE FIRST or LATER. 3. The app removes characters other than letters, digits, space, `.`, `-`, `_`, trims to 20 characters and saves the name on the device. 4. The player opens the skin picker and taps a ship. 5. The app saves the skin index on the device. 6. When the device is online, the app signs in anonymously to the Backend (API-01) with the Unity player ID and saves name and skin to the profile (API-03). |
| Alternative flows | 3a. Nothing usable is left after cleaning: the suggested name is kept. 4a. The player skips the skin picker: the default skin is used (index 5, the grey ship, `ShipSkins.DefaultIndex`). 6a. The profile already exists on the Backend: the device's name and skin overwrite it (last write wins, chapter 5). D1. FR-33, at any time after step 6: the player taps DELETE ONLINE DATA in Settings and confirms; the app asks the Backend to delete the account, profile and uploaded results (API-09), and only after the Backend confirms it erases the match history on the phone and shows "Your online data was deleted."; settings, name and skin stay on the phone. D1a. The player cancels the confirmation: nothing is deleted. |
| Error flows | **E6a.** No network or the Backend fails (timeout 10 s, NFR-13): the profile stays local, no dialog blocks the menu, and sign-in is retried the next time the online lobby or the history screen opens. **ED1.** The deletion in D1 fails (no network, timeout or Backend error): "Could not delete your online data. Check your connection and try again. Nothing was deleted."; nothing is erased on the phone or the Backend. |
| Postconditions | A valid name and skin are saved on the device and used by every later match; when online, the Backend profile matches them. |

### UC-02 Play Offline vs Bot

**Table 2.3 — UC-02 specification: Play Offline vs Bot**

| Field | Content |
| --- | --- |
| Actors | Player as Host (primary); AI Bot (secondary) |
| Requirements | FR-04, FR-21, FR-22 |
| Priority | Must |
| Screens | SCR-01 Title, SCR-05 Match settings, SCR-09 Launch screen, SCR-10 HUD, SCR-12 Result |
| Preconditions | No network is required (airplane mode allowed). |
| Trigger | The player taps PRACTICE on the title screen (or PRACTICE FIRST in the welcome window). |
| Main flow | 1. The app opens the Match Settings panel with the values used last time. 2. The player picks the mode (Quick Match or Classic), the Quick Match length, the number of bots (1–7) and their level (include UC-07, configuration part). 3. The player taps START. 4. The app hosts a private session on `127.0.0.1` without contacting any online service. 5. The launch screen (SCR-09) shows a gameplay tip while the map loads. 6. The bots spawn and the match runs (UC-09 or UC-10, with UC-18 for every bot). 7. The result screen opens (UC-11). |
| Alternative flows | 2a. The player taps BACK: nothing is hosted and the title screen returns. 6a. The player opens the pause menu: because no other human is in the match, the game freezes until RESUME (UC-12). |
| Error flows | **E4a.** The local port is busy or the session cannot start: the message "Could not start practice. Try again in a moment." shows in the status line for 6 s and the title screen stays usable. |
| Postconditions | A complete match was played without any network traffic; the result is saved locally (UC-14). |

### UC-03 Host a LAN match

**Table 2.4 — UC-03 specification: Host a LAN match**

| Field | Content |
| --- | --- |
| Actors | Host (primary) |
| Requirements | FR-05 |
| Priority | Must |
| Screens | SCR-06 LAN dialog, SCR-05 Match settings, SCR-19 LAN room |
| Preconditions | The device is on a Wi-Fi network (or a hotspot) that other players can reach. |
| Trigger | The host taps LAN PLAY in the lobby and then HOST A ROOM. |
| Main flow | 1. The LAN dialog shows the rooms found on this Wi-Fi and a summary of the match settings. 2. The host optionally changes the settings (UC-07). 3. The host taps HOST A ROOM. 4. The app listens on every network interface on port 7777 and opens the LAN room (SCR-19), which shows the host's address and answers the room finder of other phones (API-31). 5. Other players join (UC-04); the room lists every name in join order, the bots and the match settings, refreshed every second (API-30). 6. With at least one other player or one bot, the host taps START: the room shows LAUNCHING..., the screen fades and every device loads the same map (UC-07 step 7). |
| Alternative flows | 2a. The host leaves the settings unchanged: the values saved last time are used. 5a. The host taps CHANGE in the room: the settings panel opens (UC-07) and every phone in the room sees the new summary within 1 s. 5b. A friend's phone does not list the room (some guest or school Wi-Fi blocks the finder): the host reads out the address shown in the room ("Not showing up? Address … (tap to copy)") and the friend joins by address (UC-04 2b). 6a. Alone with no bots: START stays disabled and the room says "Waiting for players to join...". |
| Error flows | **E4a.** The port is already in use: "Could not host. Is the port already in use?" shows in the dialog and no room opens. **E6a.** The host taps LEAVE or Back: the session stops and every client returns to its LAN dialog with "The host closed the room." |
| Postconditions | A LAN session is running with the host's device as the authority, and every player in the room is in the match. |

### UC-04 Join a LAN match

**Table 2.5 — UC-04 specification: Join a LAN match**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-06 |
| Priority | Must |
| Screens | SCR-06 LAN dialog, SCR-19 LAN room |
| Preconditions | A host is running UC-03 on the same network. |
| Trigger | The player taps LAN PLAY in the lobby. |
| Main flow | 1. The dialog looks for rooms on this Wi-Fi (API-31) and lists each one with the host's name, players, bots and match settings, refreshed every 2.5 s. 2. The player taps JOIN next to the friend's room. 3. The app connects to that host on port 7777 and opens the LAN room (SCR-19) with "Connecting to the host...", then the list of players and "Waiting for the host to start...". 4. The host starts the match: the host's map loads and the player's ship spawns. |
| Alternative flows | 1a. No room found yet: the list says "Looking for rooms... Ask a friend on the same Wi-Fi to press HOST." 2b. Join by address (the Wi-Fi blocks the finder): the address field already holds this network's part (for example `192.168.1.`) or the last address used on this network; the player types the host's last number, shown in the host's room, and taps JOIN. |
| Error flows | **E2a.** The typed address is not a full IPv4 address: "Type the host's full address, shown in its LAN room." and nothing connects. **E3a.** The host cannot be reached within 15 s: "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." shows in the LAN dialog for another try. **E3b.** The session is full (8 ships): the host refuses the connection and the same message shows. **E3c.** The host leaves the room: "The host closed the room." shows in the LAN dialog. |
| Postconditions | The player is in the host's match with the same map and rules. |

### UC-05 Create an online room

**Table 2.6 — UC-05 specification: Create an online room**

| Field | Content |
| --- | --- |
| Actors | Host (primary); Unity Lobby/Relay (secondary) |
| Requirements | FR-07 |
| Priority | Must |
| Screens | SCR-02 Lobby, SCR-03 Create room dialog, SCR-04 Room |
| Preconditions | The device is online and Unity Services have finished signing in (the lobby shows "Connecting to online services..." until then). |
| Trigger | The host taps CREATE in the lobby. |
| Main flow | 1. The create dialog asks for a room name (up to 30 characters), the maximum number of players (2–8) and PUBLIC or PRIVATE. 2. The host taps CREATE. 3. The status line shows "Creating the lobby...". 4. Unity Lobby creates the room and returns a room code; the app keeps the room alive with a heartbeat. 5. The room screen shows the room name, `CODE <code>`, the map, the player list and the match settings. |
| Alternative flows | 1a. The name field starts filled with "<pilot name>'s room"; if the host clears it, "Astro Clash room" is used. 1b. PRIVATE: the room is hidden from the list and can only be joined by code. |
| Error flows | **E2a.** Services are still signing in: "Still connecting to online services. Try again in a moment." **E4a.** Lobby returns an error (rate limit, no network): the reason is shown in the status line for 6 s and the lobby list stays usable. |
| Postconditions | A room exists in Unity Lobby with the host as owner; other players can find it (public) or join by code. |

### UC-06 Find and join an online room

**Table 2.7 — UC-06 specification: Find and join an online room**

| Field | Content |
| --- | --- |
| Actors | Player (primary); Unity Lobby/Relay (secondary) |
| Requirements | FR-08, FR-09 |
| Priority | Must |
| Screens | SCR-02 Lobby, SCR-04 Room |
| Preconditions | The device is online and Unity Services are signed in. |
| Trigger | The player taps PLAY on the title screen. |
| Main flow | 1. The lobby lists public rooms that still have a free slot and refreshes the list every 5 s. 2. The player optionally filters by ALL, QUICK MATCH or CLASSIC. 3. The player taps a room. 4. The status line shows "Joining..." and the room screen opens with every member's name. 5. When the host starts, the player connects through Relay (UC-07, step 6). |
| Alternative flows | 3a. The player types a room code and taps JOIN. 3b. The player taps QUICK JOIN: the app joins any open room ("Looking for a match..."); if none is open, it creates a public 4-player room "<pilot name>'s room" and the player becomes its host (UC-05). 1a. No rooms: "No open lobbies yet. Create one!" 2a. No room matches the filter: "No lobbies with this mode. Try ALL, or create one!" |
| Error flows | **E3a.** The code field is empty: "Type a lobby code first." **E3b.** The room is full, gone or the code is wrong: Lobby's reason is shown and the list stays open. **E4a.** The host kicks the player or closes the room: "You are no longer in that lobby." and the list returns. **E1a.** Planned (W-20): the list has not loaded after 10 s because there is no Internet: the lobby shows "No Internet connection. LAN PLAY and PRACTICE still work." with RETRY in place of the list; RETRY loads the list again. |
| Postconditions | The player is a member of the room and receives the host's settings. |

### UC-07 Configure and start the match

**Table 2.8 — UC-07 specification: Configure and start the match**

| Field | Content |
| --- | --- |
| Actors | Host (primary); Unity Lobby/Relay, AI Bot (secondary) |
| Requirements | FR-10, FR-11, FR-22, FR-23, FR-32 (Should) |
| Priority | Must (FR-32: Should) |
| Screens | SCR-04 Room, SCR-05 Match settings, SCR-06 LAN dialog, SCR-19 LAN room, SCR-08 Map picker, SCR-09 Launch screen |
| Preconditions | The host owns a session: a Practice setup (UC-02), a LAN room (UC-03) or an online room (UC-05). |
| Trigger | The host opens Match Settings or the map picker, or taps START. |
| Main flow | 1. The host picks the mode: Quick Match or Classic. 2. For Quick Match the host picks the length: 30, 60, 90 or 120 s. 3. The host picks the map. 4. The host sets the number of bots (players + bots ≤ 8) and their level (Easy, Normal, Hard). 5. The app saves the choices on the device and, online, writes them to the room data (API-28) so every member sees them. 6. The host taps START: online, the app creates a Relay allocation and shares its join code through the room; every member connects. 7. Every device shows the launch screen (SCR-09) and loads the same map; the host spawns one ship per player and per bot. |
| Alternative flows | 1a. Classic is chosen: the length option is hidden ("No clock: rounds go on until one pilot is left."). 4a. Should (FR-32): the host sets a different level for each bot. 4b. The host removes a bot or kicks a player from the room list. 3a. A non-host opens the map picker: it is read-only ("The host picks the map"). |
| Error flows | **E6a.** Relay allocation or the connection fails, or the map has not loaded 25 s after START: "The game did not start. Check your connection and try again." and every member returns to the room screen. **E4a.** Adding a bot would exceed 8 ships: the + button is disabled. |
| Postconditions | Every device is in the same map with the same mode, length and bots; the 3-second countdown begins (FR-17). |

### UC-08 Control the ship

**Table 2.9 — UC-08 specification: Control the ship**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-12, FR-13, FR-14, FR-31 (Should) |
| Priority | Must (FR-31: Should) |
| Screens | SCR-10 HUD and touch controls, SCR-16 Power-up guide |
| Preconditions | The player's ship is alive in a match after the countdown. |
| Trigger | The player touches the joystick, FIRE, DASH or POWER. |
| Main flow | 1. The player drags the joystick: the ship turns to the aim direction and a dotted aim guide shows the shot line. 2. The player taps FIRE: if ammo > 0, the host spawns a bullet toward the aim point, takes one ammo and pushes the ship backwards (recoil); everyone sees the shot. 3. Ammo refills one bullet at a time. 4. The player holds DASH, drags to aim (a pixel arrow shows the path) and releases: the ship dashes 6 units in a straight line, using one of three stamina charges. 5. The player flies over a power-up while holding none: it is stored in the POWER slot. 6. The player taps POWER (or drags it to aim, for aimed items) and releases: the item takes effect. |
| Alternative flows | 2a. Ammo is 0: FIRE does nothing; the ammo pips show the reload. 4a. The player taps DASH without dragging: the ship dashes straight ahead. 4b./6b. The player drags back onto the X in the middle of DASH or POWER: the action is cancelled. 4c. A wall is in the path: the dash stops at the wall. 1a. Aim assist is on and an enemy is within the narrow assist cone: the aim snaps toward it (the host still decides hits). 2b. Classic pilot: FIRE pushes the pilot toward the aim point instead of shooting. |
| Error flows | **E2a.** Stamina is empty: the dash arrow turns grey and no dash starts. **E5a.** The ship already holds a power-up: it flies over the pickup without taking it. |
| Postconditions | The host's simulation has applied every accepted input; all devices show the same ship positions within the network delay of NFR-04. |

### UC-09 Play a Quick Match

**Table 2.10 — UC-09 specification: Play a Quick Match**

| Field | Content |
| --- | --- |
| Actors | Player (primary); AI Bot (secondary) |
| Requirements | FR-15, FR-17 |
| Priority | Must |
| Screens | SCR-10 HUD, SCR-12 Result |
| Preconditions | UC-07 finished with mode Quick Match. |
| Trigger | The map has loaded on every device. |
| Main flow | 1. A 3-second countdown runs; players can aim but not fire; "FIGHT!" shows at 0. 2. Every ship starts with 3 health and 0.5 s of spawn protection. 3. Players fight (include UC-08); each bullet hit removes 1 health. 4. A ship at 0 health explodes; its killer gets +1 kill and the kill feed announces it; the destroyed player respawns after 3 s with full health. 5. The timer counts down in m:ss and turns urgent in the last 10 s. 6. At 0:00 the match ends and the player with the most kills wins. |
| Alternative flows | 4a. Self-destruction (own bullet, item): no kill is added and nobody loses one. 6a. Several players share the most kills, or nobody scored: the result is a draw. 3a. Two or more kills in a row without dying: the HUD calls DOUBLE KILL, TRIPLE KILL or "N IN A ROW". |
| Error flows | **E3a.** Connection lost: extend with UC-13. **E3b.** A player leaves: a toast announces it and the match continues. |
| Postconditions | Winner (or draw) and every player's kills are known; UC-11 starts. |

### UC-10 Play a Classic match

**Table 2.11 — UC-10 specification: Play a Classic match**

| Field | Content |
| --- | --- |
| Actors | Player (primary); AI Bot (secondary) |
| Requirements | FR-16, FR-17 |
| Priority | Must |
| Screens | SCR-10 HUD, SCR-12 Result |
| Preconditions | UC-07 finished with mode Classic. |
| Trigger | The map has loaded on every device. |
| Main flow | 1. The HUD shows "ROUND n"; the 3-second countdown runs (FR-17). 2. Every ship has 1 hull. 3. A destroyed ship ejects its pilot (1 health). The pilot cannot shoot; FIRE pushes it toward the aim point. 4. A pilot that survives 4 s rebuilds its ship with full hull and 0.5 s of protection. 5. A pilot that is hit is out for the rest of the round; the player who hit it gets +1 point. 6. One second after only one pilot (or none) is left, the round ends; the survivor wins the round. 7. If one player has a unique top score of at least 5, that player wins the match. 8. Otherwise the host taps NEXT ROUND and the next map in the catalogue loads with scores kept. |
| Alternative flows | 5a. A player destroys their own pilot: −1 point, never below 0. 3a. Destroying a ship (not a pilot) only shows in the kill feed; it scores nothing. 7a. Two or more players tie at 5 or more: a SUDDEN DEATH round follows with only the tied players; the others sit out and stay on the scoreboard. 7b. Nobody survives a sudden-death round: it is played again. |
| Error flows | **E3a.** Connection lost: extend with UC-13. **E6a.** All other players leave and only one ship remains: the round ends by step 6. |
| Postconditions | Match winner and every player's points are known; UC-11 starts. |

### UC-11 View results and vote for a rematch

**Table 2.12 — UC-11 specification: View results and vote for a rematch**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-18, FR-19 |
| Priority | Must |
| Screens | SCR-12 Result |
| Preconditions | UC-09 ended, or a Classic round ended (UC-10). |
| Trigger | The host's match state changes to Ended. |
| Main flow | 1. The result window shows the outcome for this player (YOU WIN!, YOU LOSE, DRAW, TIME UP; for a Classic round ROUND WON!, ROUND LOST, NO SURVIVOR). 2. It lists every player ranked by score, with the local player highlighted. 3. It shows the local player's kills, deaths, accuracy, favourite item and a title (for example SHARPSHOOTER) with its reason. 4. A non-host player taps READY; every device shows how many players are ready. 5. The host taps PLAY AGAIN: a new match starts with the same players, scores reset. 6. The match result is saved locally and queued for upload (extend UC-14). |
| Alternative flows | 5a. Classic between rounds: the host sees NEXT ROUND instead (UC-10 step 8). 5b. Any player taps LEAVE: they return to the lobby; the others continue. |
| Error flows | **E5a.** The host leaves before choosing: the remaining players see the connection-lost panel (UC-13). |
| Postconditions | Either a new match has started or the player is back in the lobby. |

### UC-12 Pause or leave a match

**Table 2.13 — UC-12 specification: Pause or leave a match**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-20 |
| Priority | Must |
| Screens | SCR-11 Pause menu |
| Preconditions | The player is in a match. |
| Trigger | The player taps MENU or presses the Android Back button. |
| Main flow | 1. The pause window opens over the match. 2. Online or on LAN with other humans, the match keeps running for everyone, including this player's ship. 3. The player taps RESUME (or Back again) to close the window. |
| Alternative flows | 2a. The player is the only human (Practice, or a host alone with bots): the game freezes and the window says so until it closes. 3a. The player taps LEAVE: the session ends for this player and the lobby (or title) screen loads. 3b. The host leaves: the session ends for everyone; clients go through UC-13. |
| Error flows | — |
| Postconditions | The player is back in the match, or out of it with no running session on this device. |

### UC-13 Recover from a lost connection

**Table 2.14 — UC-13 specification: Recover from a lost connection**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-24 |
| Priority | Must |
| Screens | SCR-13 Connection-lost panel |
| Preconditions | The player is a client (not the host) in a LAN or online match. |
| Trigger | The link to the host drops: the host quits, Wi-Fi or mobile data is lost, or the transport times out. |
| Main flow | 1. Within 5 s of the drop (NFR-04) the HOST LEFT panel opens with the reason. 2. A countdown shows "Back to the lobby in N...". 3. After 6 s, or when the player taps BACK TO LOBBY, the app shuts the session down, leaves the room and loads the lobby. |
| Alternative flows | 1a. Another player (not the host) leaves: only a toast "<name> left the match" shows for 4 s and the match continues. |
| Error flows | **E3a.** The lobby service is unreachable while leaving: the app still loads the lobby scene; the room is cleaned up by Lobby's own timeout. |
| Postconditions | No dead session remains; the app did not crash; the player can join or host again. |

### UC-14 Sync and view match history

**Table 2.15 — UC-14 specification: Sync and view match history**

| Field | Content |
| --- | --- |
| Actors | Player (primary); Backend (secondary) |
| Requirements | FR-25, FR-26 |
| Priority | Must |
| Screens | SCR-12 Result, SCR-17 Match history |
| Preconditions | At least one match has finished on this device. |
| Trigger | A match ends (save and upload), or the player opens HISTORY. |
| Main flow | 1. When a match ends, the app writes one record (the match ID chosen by the host, mode, map, duration, result, kills, deaths, accuracy, favourite item) to a local JSON file and to an upload queue. 2. When the device is online and signed in (UC-01), the app uploads queued records one by one (API-04). 3. The player opens HISTORY: the app shows the local records at once with a loading indicator, then merges the server list (API-05). 4. The screen shows the last 20 matches, newest first, and totals per mode (matches, wins, kills). 5. Scrolling to the end loads the next 20. |
| Alternative flows | 4a. No match yet: the empty state "No matches yet. Play one!" with a PRACTICE button. 2a. A record was already uploaded (same match ID and player): the Backend answers 409 and the app removes it from the queue. |
| Error flows | **E2a.** No network or the Backend fails: the record stays in the queue and is retried when the network returns (NFR-14). **E3a.** The server list cannot be loaded: the local list stays visible with the banner "Showing matches saved on this phone" and a RETRY button. |
| Postconditions | Every finished match is on the device and, once online, on the Backend exactly once. |

### UC-15 View the leaderboard (Should)

**Table 2.16 — UC-15 specification: View the leaderboard (Should)**

| Field | Content |
| --- | --- |
| Actors | Player (primary); Backend (secondary) |
| Requirements | FR-27 |
| Priority | Should |
| Screens | SCR-18 Leaderboard |
| Preconditions | The device is online and signed in. |
| Trigger | The player opens LEADERBOARD. |
| Main flow | 1. The screen shows a loading state. 2. The app requests the top 50 for the selected mode (API-06). 3. The list shows rank, pilot name, wins and kills; the player's own row is highlighted, or shown under the list when outside the top 50. 4. The player switches between QUICK MATCH and CLASSIC. |
| Alternative flows | 3a. Nobody has played the mode: "No scores yet for this mode." |
| Error flows | **E2a.** Offline or Backend error: "Leaderboard needs an Internet connection." with RETRY; the rest of the app is unaffected. |
| Postconditions | The player has seen the current ranking. |

### UC-16 Change settings

**Table 2.17 — UC-16 specification: Change settings**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-28 |
| Priority | Must |
| Screens | SCR-14 Settings |
| Preconditions | — (available from the title screen and the pause menu) |
| Trigger | The player taps SETTINGS. |
| Main flow | 1. The settings window shows language, master/music/SFX volume, frame-rate cap, vibration, button size, left-handed layout and aim assist with their current values. 2. The player changes a value. 3. The app applies it at once (volume plays at the new level, buttons resize or swap sides on screen) and saves it on the device. |
| Alternative flows | 2a. Language changes: every open menu text switches between English and Vietnamese. |
| Error flows | — |
| Postconditions | The new values are saved and survive an app restart. |

### UC-17 Learn the controls

**Table 2.18 — UC-17 specification: Learn the controls**

| Field | Content |
| --- | --- |
| Actors | Player (primary) |
| Requirements | FR-29 |
| Priority | Must |
| Screens | SCR-15 Tutorial and control hints, SCR-16 Power-up guide |
| Preconditions | — |
| Trigger | The player taps TUTORIAL, opens the power-up guide, or starts a first match. |
| Main flow | 1. TUTORIAL opens a 5-page "HOW TO PLAY" window: Fly with recoil, Controls, Dash, Items, Game modes. 2. The player moves with NEXT and BACK; NEXT on the last page closes it. 3. In the first match on the device, the control-hint overlay labels the joystick, FIRE, DASH and POWER. 4. The power-up guide shows each of the 7 power-ups with its icon and effect. |
| Alternative flows | 3a. The hints were shown before: they do not show again (they can be reopened from the tutorial). |
| Error flows | — |
| Postconditions | The player has seen how to move, fire, dash and use items. |

### UC-18 Bot plays a match

**Table 2.19 — UC-18 specification: Bot plays a match**

| Field | Content |
| --- | --- |
| Actors | AI Bot (primary, system actor) |
| Requirements | FR-21, FR-22, FR-31 (Should) |
| Priority | Must (ricochet shots: Should) |
| Screens | SCR-10 HUD (bots appear as ships named "Bot n") |
| Preconditions | The host added at least one bot (UC-02 or UC-07) and the match is Playing. |
| Trigger | The bot's decision timer expires (every 0.3 / 0.2 / 0.1 s for Easy / Normal / Hard). |
| Main flow | 1. The bot reads only what a player could see: ship positions and velocities, bullets on screen, power-ups, walls, its own ammo, stamina and health. 2. It chooses one state of its finite state machine: Roam, Chase, Attack, Evade, Collect or Reload (transition rules in AC-21.2–AC-21.7). 3. It acts through the same server calls as a human player: set look direction, shoot, dash, use item (API-24–API-26). 4. The host simulates the result exactly as for a human. |
| Alternative flows | 2a. The bot's ship is destroyed in Classic: as a pilot it flees from the nearest enemy until it rebuilds or is hit. 2b. Should (FR-31): on Hard, with no direct line to the target, it fires a shot planned to bounce once off a wall. |
| Error flows | **E3a.** The host leaves: the bots are removed together with the session. |
| Postconditions | The bot has played by the same rules as a human until the match ends. |

---

## 2.4 Functional Requirements

**Table 2.20 — Functional requirements** (the master list; the same IDs are used in chapters 3–7)

| ID | Requirement | MoSCoW | Code status | UC |
| --- | --- | --- | --- | --- |
| FR-01 | The app shall let the player set a pilot name of 1–20 characters (letters of any language, digits, space, `.`, `-`, `_`), remove any other character, save it on the device, and give a random name `Player####` on first launch. | Must | Built | UC-01 |
| FR-02 | The app shall let the player choose a ship skin before a match, save the choice, and show that skin to every player in the match. | Must | Built | UC-01 |
| FR-03 | The app shall sign in anonymously to the Backend, keyed by the Unity player ID, and sync name and skin; the game shall stay fully playable when sign-in fails. | Must | Planned | UC-01 |
| FR-04 | The app shall start an Offline vs Bot match with no network, letting the player choose bot count (1–7), bot level and mode. | Must | Partial (fixed 3 bots; Unity Services start at launch) | UC-02 |
| FR-05 | The app shall host a LAN room on the device's Wi-Fi (port 7777) that other phones on the network can find, list the players who joined, and start the match for the whole room when the host taps START. | Must | Built | UC-03 |
| FR-06 | The app shall list the LAN rooms found on the same Wi-Fi and join one with a tap; joining by the host's address stays as a fallback, with the network part filled in. | Must | Built | UC-04 |
| FR-07 | The app shall create an online room with a name, a maximum of 2–8 players and public/private visibility, and show its room code. | Must | Built | UC-05 |
| FR-08 | The app shall list public rooms with free slots, refresh the list every 5 s, and filter it by mode. | Must | Built | UC-06 |
| FR-09 | The app shall join a room by code, from the list, or with QUICK JOIN (any open room). | Must | Built | UC-06 |
| FR-10 | The host shall configure mode, Quick Match length (30/60/90/120 s), map, bot count and bot level, and kick players and remove bots. | Must | Built | UC-07 |
| FR-11 | The host shall start the match, and every device shall load the same map, behind the launch screen online or with a fade from the LAN room. | Must | Built | UC-07 |
| FR-12 | The player shall aim with the joystick and fire; each shot shall push the ship backwards (recoil); ammo shall be limited to 5 and refill one bullet every 0.8 s. | Must | Built | UC-08 |
| FR-13 | The player shall dash 6 units in a straight line using one of 3 stamina charges that refill over 2.5 s; a dash shall stop at walls. | Must | Built | UC-08 |
| FR-14 | The player shall collect one of 7 power-ups (Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole), hold one at a time, and use it with POWER, aiming those that need a direction. | Must | Built | UC-08 |
| FR-15 | In Quick Match the system shall give each ship 3 health, respawn it after 3 s, award +1 per kill, and at time-up declare the player with the most kills the winner, or a draw on a tie. | Must | Built | UC-09 |
| FR-16 | In Classic the system shall give each ship 1 hull and eject a pilot from a destroyed ship that rebuilds after 4 s; it shall award +1 per pilot kill and −1 per self-kill (never below 0), end the round when one pilot is left, declare the first to 5 with a unique top score the winner (sudden death on a tie) and move to the next map each round. | Must | Built | UC-10 |
| FR-17 | Every match and round shall start with a 3 s countdown (aim only) and give each spawned or rebuilt ship 0.5 s of spawn protection. | Must | Built | UC-09, UC-10 |
| FR-18 | The result screen shall show the outcome, every player's score, and the local player's kills, deaths, accuracy, favourite item and title. | Must | Built | UC-11 |
| FR-19 | Non-host players shall vote READY on the result screen, everyone shall see the ready count, and the host shall start the next match. | Must | Built | UC-11 |
| FR-20 | The player shall open a pause menu (the match keeps running when other humans are present, and freezes when the player is the only human) and leave the match at any time. | Must | Built | UC-12 |
| FR-21 | AI-01: a bot shall play as a 6-state finite state machine (Roam, Chase, Attack, Evade, Collect, Reload), using only information a player can see and the same server calls as a player. | Must | Partial (priority list, no Evade) | UC-18, UC-02 |
| FR-22 | AI-02: bots shall have three levels, Easy, Normal and Hard, whose parameters are stored in a ScriptableObject; one level applies to every bot in the match. | Must | Partial (numbers hard-coded) | UC-18, UC-02, UC-07 |
| FR-23 | AI-03: the host shall add bots to LAN and online rooms (players + bots ≤ 8); bots run on the host and synchronise like players. | Must | Built | UC-07 |
| FR-24 | The app shall detect a lost connection to the host within 5 s, show the connection-lost panel, return to the lobby without crashing, and announce players who leave. | Must | Partial (transport disconnect timeout is 30 s) | UC-13 |
| FR-25 | The app shall save every finished match locally and upload it to the Backend when online, through a queue that survives restarts and never creates duplicates. | Must | Planned | UC-14 |
| FR-26 | The player shall view their match history (last 20, paged) and totals per mode. | Must | Planned | UC-14 |
| FR-27 | The player shall view a leaderboard (top 50) per mode. | Should | Planned | UC-15 |
| FR-28 | The app shall save settings on the device: language (EN/VI), master/music/SFX volume, frame-rate cap (30/60/120), vibration, button size (80–130%), left-handed layout, aim assist. | Must | Built | UC-16 |
| FR-29 | The app shall teach the game with a 5-page tutorial, first-match control hints and a power-up guide. | Must | Built | UC-17 |
| FR-30 | The player shall link the anonymous profile to an email address to keep it on another device. | Could | Planned | UC-01 |
| FR-31 | Bullets shall bounce once off walls (reflection `r = d − 2(d·n)n`) and Hard bots shall plan one-bounce shots. | Should | Planned | UC-08, UC-18 |
| FR-32 | The host shall set a different level for each bot in a room. | Should | Planned | UC-07 |
| FR-33 | The player shall delete their online data (anonymous account, profile and uploaded match results) from Settings after a confirmation; the match history on the phone shall be erased with it, while settings, name and skin stay on the phone. | Must | Planned | UC-01 |

FR-31 and FR-32 were added on 2026-11-02, and FR-33 on 2026-11-03 with chapter 5, so that the Data safety declaration of chapter 3 (Table 3.9) can promise deletion; the decisions and their reasons are in the decision log (Appendix B).

---

## 2.5 User Stories and Acceptance Criteria

### Test conditions that apply to every criterion

**Table 2.21 — General test conditions**

| # | Condition |
| --- | --- |
| T-1 | Tests run on the release APK installed on the reference phones of chapter 3 (section 3.3), unless a criterion says "unit test" or "Editor". |
| T-2 | Times are measured from a 60 FPS screen recording (one frame = 16.7 ms) and pass within **±0.1 s** of the stated value, unless another tolerance is given. |
| T-3 | Multiplayer criteria are run with 2 phones on the same Wi-Fi (LAN) and again online through Relay; both must pass. |
| T-4 | "Host" means the device that created the session; "client" means any other human player's device. |
| T-5 | Numbers marked † come from a ScriptableObject (FR-22, decision O-6). If the team tunes one after playtesting, the new value replaces it here through a dated row in the decision log (Appendix B); the criterion's behaviour stays the same. |
| T-6 | Each AC maps to at least one test case `TC-xx` in the A02 test report; unit tests are named after the AC they cover (for example `AC12_2_RecoilImpulse`). |

### 2.5.1 Profile and appearance

- **US-01** — As a player, I want to choose my pilot name, so that friends recognise me in the room and on the scoreboard.
- **US-02** — As a player, I want to pick a ship skin, so that my ship looks like mine and is easy to spot in a crowded arena.
- **US-03** — As a player, I want my profile kept on a server without creating an account, so that my history and ranking follow my device without a login screen.
- **US-30** (Could) — As a player who changes phone, I want to link my profile to my email, so that I keep my history on the new phone.
- **US-33** — As a player who cares about privacy, I want to delete everything the game stored about me online, so that no data of mine remains on a server once I stop playing.

**Table 2.22 — Acceptance criteria: profile**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-01.1 | A fresh install (no saved data) | The app opens | The welcome window shows a suggested name matching `Player` + 4 digits within 1 s of the title screen appearing |
| AC-01.2 | The welcome window or the PILOT field | The player enters `Tiến#Hưng!!` | The saved name is `TiếnHưng` (characters other than letters, digits, space, `.`, `-`, `_` removed; Vietnamese letters kept) |
| AC-01.3 | The PILOT field | The player enters 25 letters | Only the first 20 are saved |
| AC-01.4 | The PILOT field holds `Minh` | The player enters `@@@` (nothing usable) | The name stays `Minh` |
| AC-01.5 | A name was saved | The app is force-closed and reopened | The same name shows and the welcome window does not appear |
| AC-02.1 | The skin picker | The player taps the third skin and starts a LAN match with a second phone | Both phones show the player's ship with the third skin |
| AC-02.2 | A skin was chosen | The app is restarted | The same skin is selected |
| AC-02.3 | A match is running | The player opens the pause menu | The skin cannot be changed until the match ends |
| AC-03.1 | A fresh install, online | The player opens the online lobby for the first time | Within 10 s one profile row exists on the Backend holding the Unity player ID, the name and the skin index |
| AC-03.2 | The profile exists | The player changes the name and reopens the lobby | The Backend row holds the new name within 10 s |
| AC-03.3 | Airplane mode | The app starts and the player plays Practice | No error dialog appears and the match can be played; sign-in is retried when the network returns |
| AC-30.1 (Could) | A signed-in anonymous profile | The player links an email and confirms the link on a second device | The second device shows the same name and history |
| AC-33.1 | A profile with 3 uploaded matches, online | The player taps DELETE ONLINE DATA in Settings and confirms | Within 10 s the Backend holds no account, profile or result row for that player ID, the history screen shows its empty state, and "Your online data was deleted." appears; settings, name and skin are unchanged |
| AC-33.2 | The confirmation is shown | The player taps CANCEL | Nothing is deleted on the Backend or the phone |
| AC-33.3 | Airplane mode | The player confirms the deletion | "Could not delete your online data. Check your connection and try again. Nothing was deleted." shows within 1 s; Backend rows and local history are unchanged |
| AC-33.4 | AC-33.1 has passed | The player finishes one online match | The match is uploaded under a new player ID, and none of the 3 deleted matches reappears on the Backend or in the history |

### 2.5.2 Connection methods

- **US-04** — As a player with no Internet (on a bus, in class), I want to play against bots, so that I can still enjoy a match.
- **US-05** — As a host, I want to host a match on my Wi-Fi, so that friends next to me can join without the Internet.
- **US-06** — As a player, I want my friend's LAN room to appear on my phone so I can join it with one tap, so that we can play together without typing an address.
- **US-07** — As a host, I want to create an online room with a code, so that friends far away can join me.
- **US-08** — As a player, I want to browse and filter open rooms, so that I can find a match in the mode I like.
- **US-09** — As a player, I want to join by code or with one tap, so that I get into a match quickly.

**Table 2.23 — Acceptance criteria: connection methods**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-04.1 | Airplane mode, a fresh launch | The player taps PRACTICE, keeps the default settings and taps START | The match starts within 10 s and can be played to the result screen with no network error |
| AC-04.2 | The Practice settings panel | The player sets 5 Hard bots, Classic | Exactly 5 bots named Bot 1–Bot 5 spawn and the HUD shows "ROUND 1" |
| AC-04.3 | The Practice settings panel | The player tries to set 0 or 8 bots | The value stays within 1–7 |
| AC-04.4 | Airplane mode | The app runs from launch to the end of a Practice match | No request to Unity Services or the Backend is made (checked in the device log) |
| AC-05.1 | Phone A on Wi-Fi, LAN dialog | A taps HOST A ROOM | Within 2 s the LAN room opens on A, lists A as host and shows A's Wi-Fi address |
| AC-05.2 | Port 7777 is already used on phone A | A taps HOST A ROOM | "Could not host. Is the port already in use?" shows and the dialog stays open |
| AC-05.3 | A's room with B joined, 0 bots | A taps START | Both phones load the same map within 10 s and both show both ships |
| AC-05.4 | A's room, nobody joined, 0 bots | — | START is disabled and the room says "Waiting for players to join..." |
| AC-05.5 | A's room with B joined | A taps LEAVE | Within 5 s B is back in its LAN dialog with "The host closed the room." |
| AC-06.1 | Phone A hosting a room, phone B on the same Wi-Fi | B opens LAN PLAY | A's room (A's name, players, match settings) is listed within 5 s; B taps JOIN and appears in A's room on both phones within 5 s |
| AC-06.2 | B joined A once, both still on that Wi-Fi | B reopens the LAN dialog | A's address is already in the address field |
| AC-06.3 | No host at the typed address | B taps JOIN | Within 15 s "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." shows |
| AC-06.4 | The address field holds `192.168.1.` | B taps JOIN | "Type the host's full address, shown in its LAN room." shows and no connection starts |
| AC-07.1 | Online, services signed in | Host creates a public room "Test", max 4 | The room screen shows "Test" and `CODE` followed by the room code; the room appears on a second phone's list within 6 s |
| AC-07.2 | The create dialog | Host enters a 40-character name | Only 30 characters are accepted |
| AC-07.3 | Host creates a private room | A second phone opens the list | The room does not appear, but joining by its code succeeds |
| AC-08.1 | 3 public rooms exist, one full | The list opens | The 2 rooms with a free slot appear; the full one does not |
| AC-08.2 | Rooms in both modes | The player taps CLASSIC | Only Classic rooms remain; tapping ALL shows every room again |
| AC-08.3 | No open rooms | The list opens | "No open lobbies yet. Create one!" shows in place of the list |
| AC-08.4 | The list is open | A new room is created on another phone | It appears without a manual refresh within 6 s (5 s refresh + 1 s tolerance) |
| AC-08.5 | Planned (W-20): airplane mode on, Wi-Fi off | The player opens the online lobby | Within 10 ± 1 s "No Internet connection. LAN PLAY and PRACTICE still work." and RETRY replace the list; after the network is back, RETRY shows the room list within 6 s |
| AC-09.1 | A room with code C | The player types C and taps JOIN | The player is in the room within 5 s and sees the host's settings |
| AC-09.2 | The code field is empty | The player taps JOIN | "Type a lobby code first." shows |
| AC-09.3 | At least one open room | The player taps QUICK JOIN | The player joins one of the open rooms within 5 s |
| AC-09.4 | No open room | The player taps QUICK JOIN | Within 5 s the player is host of a new public room for 4 players named "<pilot name>'s room" |

### 2.5.3 Match setup

- **US-10** — As a host, I want to choose the mode, length, map and bots, so that the match fits our group and the time we have.
- **US-11** — As a host, I want to start the match for everyone at once, so that all players begin together on the same map.
- **US-23** — As a host with only one friend online, I want to fill the room with bots, so that the match still feels lively.
- **US-32** (Should) — As a host, I want to give each bot its own level, so that I can mix easy and hard opponents.

**Table 2.24 — Acceptance criteria: match setup**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-10.1 | The host's Match Settings | The host cycles the Quick Match length | The values go 30 → 60 → 90 → 120 → 30 s; the default on a fresh install is 120 s |
| AC-10.2 | Online room with a client | The host changes mode to Classic | The client's room screen shows Classic within 6 s |
| AC-10.3 | The host chose Classic | The settings panel shows | The length option is hidden and "No clock: rounds go on until one pilot is left." shows |
| AC-10.4 | A client in the room | The host taps the client's kick button | The client returns to the list with "You are no longer in that lobby." |
| AC-10.5 | A client opens the map picker | — | It is read-only and shows "The host picks the map" |
| AC-10.6 | Online room with the host, 1 client and 2 bots | The host taps REMOVE on one bot | That bot's row disappears on both phones within 6 s and the next match starts with 1 bot |
| AC-11.1 | Online room with 2 clients | The host taps START | All 3 phones show the launch screen and then the same map within 15 s |
| AC-11.2 | Relay fails during START (network cut on the host), or the map has not loaded 25 s after START | — | Every member returns to the room screen with "The game did not start. Check your connection and try again."; no phone stays on the launch screen longer than 25 s |
| AC-23.1 | Online room with host + 1 client | The host adds 6 bots and starts | 8 ships spawn; the + button is disabled at 6 bots |
| AC-23.2 | A match with bots | A client watches a bot fire | The bot's ship, shots and score appear on the client exactly like a human player's |
| AC-23.3 | A LAN session with 2 bots saved | The host opens the LAN dialog again | The bot count shows 2 |
| AC-32.1 (Should) | A room with 3 bots | The host sets Bot 1 Easy, Bot 2 Normal, Bot 3 Hard | Each bot plays with its own level's parameters (checked with the state overlay of AC-21.8) |

### 2.5.4 Ship control

- **US-12** — As a player, I want to aim and fire with my thumb, and move by recoil, so that every shot is also a movement decision.
- **US-13** — As a player, I want a dash with a few charges, so that I can escape or close in at the right moment.
- **US-14** — As a player, I want to pick up and use power-ups, so that every match has surprises and comebacks.
- **US-31** (Should) — As a player, I want bullets to bounce off walls once, so that I can hit enemies hiding behind corners.

**Table 2.25 — Acceptance criteria: ship control**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-12.1 | A ship with ammo after the countdown | The player drags the joystick to the right | The ship's nose turns right within 100 ms on the host (NFR-18) and the dotted aim guide follows |
| AC-12.2 | **Unit test**: a ship at rest with Rigidbody2D mass *m* | One shot is fired along unit vector **d̂** | The ship's velocity becomes **v′ = v − d̂ · F / m** with F = 8 † (recoil force), within 1% |
| AC-12.3 | A full ship | The player taps FIRE 5 times quickly | 5 bullets fly, the ammo pips show 0, and a sixth tap fires nothing |
| AC-12.4 | Ammo 0 | The player waits | One bullet returns every 0.8 s †; the ship is full again after 4.0 s ± 0.2 s |
| AC-12.5 | A client fires | — | The host and every other client show the shot and the recoil |
| AC-13.1 | Full stamina | The player releases DASH after aiming | The ship travels 6.0 ± 0.3 units in a straight line in 0.24 ± 0.05 s and stops |
| AC-13.2 | Full stamina | The player dashes 3 times in a row | All 3 dashes run; a fourth press within 0.8 s does nothing and the arrow is grey |
| AC-13.3 | Stamina empty | The player waits | The bar is full again after 2.5 s † (one charge about every 0.83 s) |
| AC-13.4 | A wall 3 units ahead | The player dashes toward it | The ship stops at the wall and does not pass through |
| AC-13.5 | A dash in progress | The ship is hit | The dash stops at once |
| AC-13.6 | DASH held and dragged | The player drags back onto the X and releases | No dash happens and no stamina is used |
| AC-14.1 | A ship holding nothing | It flies over a power-up | The POWER slot shows that power-up's icon and the pickup disappears from the map |
| AC-14.2 | A ship holding a power-up | It flies over another | The second pickup stays on the map |
| AC-14.3 | A pickup was taken | 12 s pass | A new power-up appears on one of the 8 pickup spots |
| AC-14.4 | Each of the 7 power-ups held | The player uses it | Missile: a homing missile seeks an enemy within 60° of the nose and 18 units, 1 damage. Repair: +1 health up to the maximum. Shield: the next hit is absorbed and the shield breaks. Laser: a beam to the first wall, 1 damage to ships on it. Shockwave: enemies within 5 units take 1 damage, are pushed away and lose their bullets in flight. Spread Shot: 5 bullets in a 48° fan, 3× normal recoil, no ammo used. Black Hole: thrown 7 units, pulls ships within 7 units for 3 s, 1 damage in its core |
| AC-14.5 | Laser, Missile, Spread Shot or Black Hole held | The player drags POWER | An aim line shows and stops at walls; releasing uses the item in that direction |
| AC-31.1 (Should) | **Unit test**: bullet direction **d** hits a wall with normal **n** | Reflection is computed | The new direction is **r = d − 2(d·n)n**, within 0.001 |
| AC-31.2 (Should) | A bullet fired at 45° into a straight wall | It reaches the wall | It bounces once at 45° the other way; at the next wall it disappears |

### 2.5.5 Match rules

- **US-15** — As a player with a few minutes free, I want a timed match where kills count, so that I know exactly how long it lasts.
- **US-16** — As a competitive player, I want round-based matches where surviving matters, so that every life counts.
- **US-17** — As a player, I want a short countdown and a moment of protection at spawn, so that the start and respawns are fair.

**Table 2.26 — Acceptance criteria: match rules**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-15.1 | Quick Match | The match starts | Every ship has 3 health; each bullet hit removes 1 |
| AC-15.2 | Quick Match, ship A destroyed by B | — | B's kills increase by 1 on every device, the kill feed shows B → A, and A respawns after 3.0 s with 3 health |
| AC-15.3 | Quick Match | A ship destroys itself | Nobody's kills change |
| AC-15.4 | Quick Match, length 60 s | The match runs | The timer shows 1:00 down to 0:00, is highlighted from 0:10, and the match ends at 0:00 |
| AC-15.5 | Time-up, kills A = 3, B = 2 | — | A sees YOU WIN!, B sees YOU LOSE |
| AC-15.6 | Time-up, kills A = 2, B = 2 (highest) or all 0 | — | Every player sees DRAW |
| AC-16.1 | Classic | The round starts | Every ship has 1 hull; the HUD shows "ROUND n" |
| AC-16.2 | Classic, A's ship destroyed | — | A becomes a pilot with 1 health; FIRE pushes the pilot toward the aim point instead of shooting |
| AC-16.3 | A pilot survives | 4.0 s pass | The ship is rebuilt with full hull and 0.5 s of protection |
| AC-16.4 | B hits A's pilot | — | B's score +1; A is out until the next round |
| AC-16.5 | A destroys their own pilot with score 0 | — | A's score stays 0; with score 2 it becomes 1 |
| AC-16.6 | Two pilots left, one is hit | 1.0 s passes | The round ends; the survivor sees ROUND WON! |
| AC-16.7 | After a round, scores A = 5, B = 3 | — | A wins the match; the host sees PLAY AGAIN, not NEXT ROUND |
| AC-16.8 | After a round, scores A = 5, B = 5, C = 2 | The host taps NEXT ROUND | The HUD shows SUDDEN DEATH; only A and B spawn; C stays on the scoreboard |
| AC-16.9 | Round 1 on Open Arena, no winner yet | The host taps NEXT ROUND | Round 2 loads on Astro Station with the scores kept; round 3 returns to Open Arena |
| AC-17.1 | Any match or round | The map loads | A 3 → 2 → 1 → FIGHT! countdown runs for 3.0 s; FIRE does nothing during it, aiming works |
| AC-17.2 | A ship has just spawned or been rebuilt | A bullet hits it within 0.5 s | It takes no damage and the bullet passes through |

### 2.5.6 Results, pause and connection loss

- **US-18** — As a player, I want a clear result with my own stats and a title, so that I see how I did and what to improve.
- **US-19** — As a player, I want to say I am ready for another round, so that the host knows the group wants a rematch.
- **US-20** — As a player, I want to pause or leave at any time, so that real life can interrupt the game.
- **US-24** — As a player, I want the game to tell me when the connection is lost and take me back, so that I am never stuck in a dead match.

**Table 2.27 — Acceptance criteria: results, pause, connection loss**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-18.1 | A finished Quick Match with 3 players | The result window opens | All 3 players are listed by kills, the local player's row is highlighted, and the window opens within 1 s of time-up |
| AC-18.2 | The local player fired 10 shots and hit 5 | — | Accuracy shows 50% |
| AC-18.3 | 3 kills and 0 deaths | — | The title is UNTOUCHABLE with the reason "3 or more kills without going down" (title rules: last row of Table 2.33) |
| AC-18.4 | The player used Laser twice and Shield once | — | The favourite item shows Laser |
| AC-19.1 | Result screen, host + 2 clients | Client 1 taps READY | All 3 phones show "1/2 ready" within 1 s; client 1's button cannot be pressed again |
| AC-19.2 | Ready votes exist | The host taps PLAY AGAIN | A new match starts for everyone, kills reset to 0, and the ready count clears |
| AC-20.1 | Online match with 2 humans | Player A taps MENU | The pause window opens and the match keeps running on both phones (B's ship still moves on A's screen) |
| AC-20.2 | Practice | The player presses Android Back | The pause window opens, the game freezes (timer stops), and a note says the game is paused |
| AC-20.3 | The pause window | The player taps LEAVE | The lobby (or title) loads within 3 s and no network session remains on the device |
| AC-24.1 | A client in an online match | The host's phone is switched to airplane mode | The client shows HOST LEFT within 5 s |
| AC-24.2 | The HOST LEFT panel | The player does nothing | After 6 s the lobby loads and the app has not crashed (10 runs, 0 crashes) |
| AC-24.3 | A match with 3 humans | A non-host player leaves | The others see "<name> left the match" for 4 s and continue |

### 2.5.7 AI bots (AI-01, AI-02)

- **US-21** — As a player, I want bots that move, aim, dodge and collect items like a human, so that playing alone still feels like a real duel.
- **US-22** — As a player, I want to choose how hard the bots are, so that beginners can win and experienced players are challenged.

The bot is a **finite state machine** decided every *decision cycle* (not every frame, to save CPU on phones). Table 2.28 gives its parameters, Table 2.29 its acceptance criteria.

**Table 2.28 — Bot parameters per level** (stored in `BotProfileSO`, decision O-6; † tunable under T-5)

| Parameter | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Decision cycle | 0.3 s | 0.2 s | 0.1 s |
| Reaction time before the first shot at a new target | 0.6 s | 0.35 s | 0.15 s |
| Aim error (uniform random, each side) | ±15° | ±7° | ±2° |
| Lead factor (share of the target's predicted movement used) | 0 (no prediction) | 0.7 | 0.95 |
| Chance to dodge a bullet predicted to hit within 0.5 s | 20% | 50% | 85% |
| Dash use | Rarely (only to dodge) | To dodge and to close in | To dodge, close in and escape |
| One-bounce shots (FR-31, Should) | No | No | Yes |

**Table 2.29 — Acceptance criteria: bots**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-21.1 | **Code review** | `BotBrain` is read | Every action goes through `SetLookDirectionServerRpc`, `ShootServerRpc`, `ServerTryActivateServerRpc` or `TryConsumePowerUpServerRpc`; no code moves the bot's Rigidbody or changes its ammo, health or stamina directly |
| AC-21.2 | Roam: no enemy within the engage range | 5 s pass | The bot moves at least 5 units (it never stays still for more than 3 s) |
| AC-21.3 | Chase: the target is visible but beyond the engage range | One decision cycle passes | The bot fires away from the target so that recoil moves it closer; the distance shrinks within 3 s |
| AC-21.4 | Attack: the target is within range with a clear line of sight | The reaction time passes | The bot fires at the target's predicted position **P + V·t·leadFactor**, where *t* is the smallest positive root of **‖P + V·t − B‖ = s·t** (B = muzzle, s = bullet speed 20 units/s) |
| AC-21.5 | Evade: 40 bullets fired from 8 units straight at a bot in a test scene | The bot reacts | Bullets avoided: Hard ≥ 60%, Normal 35–59%, Easy 5–34% (Table 2.28 sets the dodge chance at 85%, 50% and 20%) |
| AC-21.6 | Collect: a power-up closer than any enemy and the bot holds none | The bot reacts | It picks the power-up up within 8 s in at least 4 of 5 trials |
| AC-21.7 | Reload: ammo 0 | One decision cycle passes | The bot stops trying to shoot, keeps more than its engage range from the nearest enemy where possible, and leaves Reload when ammo is back to 2 |
| AC-21.8 | A development build with the bot overlay on | A match with bots runs | Each bot shows its current state name (ROAM, CHASE, ATTACK, EVADE, COLLECT, RELOAD) above its ship, and every state appears at least once in a 2-minute match with 3 bots |
| AC-21.9 | A bot with no line of sight to an enemy (wall between) | — | It does not shoot at that enemy (no information through walls) |
| AC-22.1 | **Unit test** | `BotProfileSO` assets for the three levels are loaded | Their values equal Table 2.28 |
| AC-22.2 | 5 testers who have played ≤ 3 matches, 4 one-on-one Quick Matches (60 s) each against 1 bot | The level is Easy | The testers win at least 14 of the 20 matches |
| AC-22.3 | The same testers and setup | The level is Hard | The testers win at most 6 of the 20 matches |
| AC-22.4 | Bot level set to Hard in the room | The match starts | Every bot in the match plays at Hard |

### 2.5.8 History, leaderboard, settings and learning

- **US-25** — As a player, I want every match saved even when I am offline, so that no result is lost.
- **US-26** — As a player, I want to see my past matches and totals, so that I can see whether I am improving.
- **US-27** (Should) — As a competitive player, I want a leaderboard per mode, so that I can compare myself with others.
- **US-28** — As a player, I want to adjust language, sound, frame rate and controls, so that the game fits my phone, my hands and my battery.
- **US-29** — As a new player, I want a short tutorial and on-screen hints, so that I understand recoil movement before my first match.

**Table 2.30 — Acceptance criteria: history, leaderboard, settings, learning**

| AC | Given | When | Then |
| --- | --- | --- | --- |
| AC-25.1 | Airplane mode | The player finishes 3 Practice matches and restarts the app | All 3 matches are in the local history and in the upload queue |
| AC-25.2 | 3 queued matches | The network returns | All 3 rows exist on the Backend within 30 s (NFR-14) and the queue is empty |
| AC-25.3 | An upload whose response is lost (connection cut after sending) | The app retries | The Backend still holds exactly one result row for that match ID and player (the retry is answered 409 and the record is marked synced) |
| AC-26.1 | 25 saved matches | The player opens HISTORY | The 20 newest show, newest first, with mode, map, result, kills, deaths and date; scrolling to the end shows the other 5 |
| AC-26.2 | Known matches: Quick Match 4 played, 2 won, 9 kills | The totals area | Shows exactly those numbers for Quick Match |
| AC-26.3 | No match ever played | The player opens HISTORY | The empty state "No matches yet. Play one!" shows with a PRACTICE button |
| AC-26.4 | Online, Backend unreachable | The player opens HISTORY | A loading indicator shows within 100 ms, then the local list with "Showing matches saved on this phone" and RETRY; no screen freezes |
| AC-27.1 (Should) | 60 profiles with Quick Match results | The player opens LEADERBOARD | The top 50 show by wins, then kills; the player's own row is highlighted or shown below at its rank |
| AC-27.2 (Should) | Offline | The player opens LEADERBOARD | "Leaderboard needs an Internet connection." with RETRY shows |
| AC-27.3 (Should) | A player whose only results are 3 Practice wins against bots, uploaded | The player opens LEADERBOARD | The player's row counts those 3 wins: matches against bots count (decision of 2026-11-04, chapter 5, section 5.7.7) |
| AC-28.1 | Settings | The player sets Vietnamese | Every menu text that has a Vietnamese entry switches immediately (for example QUICK MATCH → TRẬN NHANH) |
| AC-28.2 | Settings | The player sets the frame-rate cap to 30 | The game runs at 30 FPS or less (checked with the Profiler or the GPU overlay) |
| AC-28.3 | Settings | The player sets button size to 130% and left-handed | The joystick moves to the right side, the buttons to the left, both 1.3× larger, without overlapping |
| AC-28.4 | Any changed setting | The app is restarted | Every value is the same as before; on a fresh install the defaults are English, master 100%, music and SFX 80%, 60 FPS, vibration on, button size 100%, right-handed, aim assist on |
| AC-28.5 | An Android or iOS phone in a Practice match, vibration on | The player is hit, turns VIBRATE OFF in Settings and is hit again | The first hit vibrates; the second does not; SFX at 0% makes no hit sound while music keeps playing |
| AC-28.6 | A Practice match, one bot still 10 units away, aim assist on | The player aims the joystick 8° to the side of the bot and fires, then turns AIM ASSIST off and does the same | With aim assist the shot bends towards the bot (within 12° and 16 units the aim is pulled 75% of the way, `ShipInputHandler`); without it the shot leaves exactly along the joystick |
| AC-29.1 | The title screen | The player taps TUTORIAL | A 5-page window opens: Fly with recoil, Controls, Dash, Items, Game modes; NEXT on page 5 closes it |
| AC-29.2 | A fresh install | The first match starts | The control-hint overlay labels the joystick, FIRE, DASH and POWER; in the second match it does not appear |
| AC-29.3 | The power-up guide | It opens | All 7 power-ups appear, each with its icon and a one-line effect |

---

## 2.6 MoSCoW Prioritisation

The rule the team used (from the CO3043 grading rubric, where A02 accepts every Must): **Must** = the game is not acceptable without it *and* the team is certain to pass its acceptance criteria in A02; **Should** = important and planned, but the game still works without it; **Could** = nice to have if time remains; **Won't** = considered and deliberately left out of this version, with the reason.

**Table 2.31 — MoSCoW table**

| Priority | Item | Reason |
| --- | --- | --- |
| Must | FR-01, FR-02 | Players must recognise each other in a shared match; built |
| Must | FR-03 | The rubric (2.4) requires a real backend; anonymous sign-in has no login screen, so it adds no friction; Supabase gives it ready-made |
| Must | FR-04 | Part (3) of the problem statement (chapter 1), the lecture's offline column, the course AI requirement and NFR-05; the survey refuted H-4, so it left the USP but stays Must; the work left is medium (decision O-5) |
| Must | FR-05, FR-06 | Same-room play on Wi-Fi is one of the three connection methods; built |
| Must | FR-07–FR-11 | Online play with a room code is the third connection method; built on Unity Lobby and Relay |
| Must | FR-12–FR-14 | The core loop shoot → move → dodge → score; without them there is no game; built |
| Must | FR-15, FR-16, FR-17 | Both rule sets are the product's two modes and already run (decision 2026-11-02) |
| Must | FR-18, FR-19, FR-20 | Closing the loop (result, rematch) and leaving safely are basic mobile expectations (short sessions, interruptions) |
| Must | FR-21, FR-22, FR-23 | The lecturer requires a game to integrate AI; bots are that AI. FSM with Evade is the AI the team defends (decision 2026-11-02) |
| Must | FR-24 | Unstable mobile networks (lecture chapter 1): a dead match must never trap the player |
| Must | FR-25, FR-26 | Offline-first sync and history make the backend useful to the player and give the data layer a real job (rubric 1.5, 2.4) |
| Must | FR-28, FR-29 | Accessibility and onboarding (rubric 1.6); recoil movement is unusual, so teaching it is essential; built |
| Must | FR-33 | A player must be able to remove the data the game stored online (OWASP MASVS-PRIVACY-4, user control over data; Google Play expects apps that create accounts to offer deletion); small once the backend exists: one database function and one confirmation (decision O-14) |
| Should | FR-27 Leaderboard | Adds motivation, but needs enough players to be meaningful; history (Must) already proves the backend |
| Should | FR-31 Ricochet bullets and Hard one-bounce shots | Deepens tactics and shows reflection math, but the game is complete without it and it changes game feel, so it needs playtesting (decision 2026-11-02) |
| Should | FR-32 Level per bot | Useful for mixed groups; one level per match already covers the AI-02 requirement (decision 2026-11-02) |
| Could | FR-30 Email link | Only matters when changing phone; anonymous profiles cover the course scope |
| Could | iOS build on a real iPhone | Code and plugin exist, but no team member has tested on an iPhone; Android is the target platform (NFR-08) |
| Could | Classic map pool chosen by the host; more maps | Two maps already rotate in Classic |
| Won't | AI-04 AI Coach (LLM tips after a match) | Future direction: needs an LLM provider, API fees and a backend endpoint; bots already meet the AI requirement. The design (flow, API, rule-based fallback tips) is kept for a later version |
| Won't | AI-05 Machine-learning bot (Unity ML-Agents) | Long training in Python, hard to combine with Netcode, hard to explain in the oral defense |
| Won't | Ships The Twin, Spectre, Nova; lobby upgrade system and Armor | Designs from the team's earlier game design document (GDD 1.0) that were never built; one ship with skins keeps balance simple |
| Won't | Mine and Clone power-ups | Replaced by Shockwave, Spread Shot and Black Hole in commit `097be2a` (decision O-2) |
| Won't | Team mode, spectator mode, host migration | Each needs large netcode work; free-for-all modes fit short sessions |
| Won't | Nebulae, asteroids, breakable blocks | GDD map objects not built; the two maps are complete without them |

**Count:** 29 Must, 3 Should (FR-27, FR-31, FR-32) and 1 Could (FR-30) among FR-01–FR-33. Rubric 2.1 asks for 100% of Musts and "most" Shoulds, so at least 2 of the 3 Shoulds must pass in A02.

---

## 2.7 Impact/Effort Matrix and MVP

The lecture's Impact/Effort matrix ranks the work that is **not built yet**, so the team does Quick Wins first and never starts a Thankless Task. Impact is judged against the problem statement and the rubric; effort is the estimate in section 7.4. Each item is scored from 0 to 1 on both axes (its point in Figure 2.2), and the quadrant follows the score, split at 0.5; the words in the Impact and Effort columns are bands of that score (Low below 0.35, Medium 0.35–0.65, High above 0.65), so two Medium items can fall in different quadrants.

**Table 2.32 — Impact/Effort of the remaining work**

| Work | FR | Priority | Impact | Effort | Quadrant | Order |
| --- | --- | --- | --- | --- | --- | --- |
| Transport disconnect timeout 30 s → 5 s | FR-24 | Must | High | Low | Quick win | 1 |
| Practice settings and no online services before the lobby | FR-04 | Must | High | Medium | Quick win | 2 |
| Balance numbers into ScriptableObjects | FR-22 | Must | Medium | Medium | Major project (small) | 3 |
| Bot FSM with Evade and state overlay | FR-21 | Must | High | High | Major project | 4 |
| Backend sign-in, profile, match upload queue | FR-03, FR-25 | Must | High | High | Major project | 5 |
| Match history screen | FR-26 | Must | Medium | Medium | Major project (small) | 6 |
| Delete online data | FR-33 | Must | Medium | Low (the backend exists by then) | Quick win | 7 |
| Leaderboard | FR-27 | Should | Medium | Low (the backend exists by then) | Quick win | 8 |
| Level per bot | FR-32 | Should | Low | Low | Fill-in | 9 |
| Ricochet bullets and Hard one-bounce shots | FR-31 | Should | Medium | Medium | Fill-in | 10 |
| Email link | FR-30 | Could | Low | Medium | Fill-in | 11 |
| ML bot (AI-05) | — | Won't | Low for players | Very high | Thankless task | — |

```mermaid
quadrantChart
    title Figure 2.2 - Impact/Effort of the remaining work
    x-axis Low effort --> High effort
    y-axis Low impact --> High impact
    quadrant-1 Major projects
    quadrant-2 Quick wins
    quadrant-3 Fill-ins
    quadrant-4 Thankless tasks
    Disconnect timeout FR-24: [0.10, 0.85]
    Practice setup FR-04: [0.40, 0.80]
    Balance SOs FR-22: [0.55, 0.55]
    Bot FSM FR-21: [0.80, 0.90]
    Backend sync FR-03 FR-25: [0.85, 0.80]
    History screen FR-26: [0.55, 0.60]
    Delete data FR-33: [0.20, 0.60]
    Leaderboard FR-27: [0.25, 0.55]
    Level per bot FR-32: [0.20, 0.25]
    Ricochet FR-31: [0.45, 0.40]
    Email link FR-30: [0.45, 0.15]
    ML bot AI-05: [0.95, 0.10]
```

### MVP

Following the lecture's lifecycle (Idea → Prototype → **MVP** → User feedback → Improvement → Release), the MVP is **exactly the 29 Must requirements**: a player can open the app, play alone with no network, play with friends on Wi-Fi or online with a code, against fair bots at three levels, in both modes, and find every match in their history. Everything else is left out of the first release.

| Stage | Contents | State on 2026-11-04 |
| --- | --- | --- |
| Prototype | Recoil movement, one map, LAN | Done (GDD vertical slice) |
| MVP (A02 acceptance) | All Must FRs: three connection methods, two modes, bot FSM, backend history | 21 of 29 Musts built; 8 Partial or Planned: FR-03, FR-04, FR-21, FR-22, FR-24, FR-25, FR-26, FR-33 (section 7.4) |
| Improvement after feedback | Shoulds FR-27, FR-31, FR-32; tuning of every † value from playtests | Planned |
| Future directions | AI-04 AI Coach, iOS release, more maps | Not in this version |

---

## 2.8 Game Rules as Verifiable Values

The acceptance criteria above use exact numbers so that A02 can be graded objectively. Table 2.33 lists each rule constant with the component that implements it, so a tester can find the number and a developer can change it in one place.

**Table 2.33 — Rule constants behind the acceptance criteria**

| Rule | Value | Formula or meaning | Where it lives (CMP) | AC |
| --- | --- | --- | --- | --- |
| Recoil | F = 8 impulse per shot | **v′ = v − d̂·F/m** (impulse opposite to the aim, ForceMode2D.Impulse) | `ShipStatsSO.recoilForce`, `ShipMovement.ApplyRecoil` (CMP-11, CMP-18) | AC-12.2 |
| Ammo | 5 bullets, +1 every 0.8 s | Empty → full in 5 × 0.8 = 4.0 s | `ShipStatsSO.maxAmmo`, `reloadPerBullet` (CMP-18) | AC-12.3, AC-12.4 |
| Bullet speed | 20 units/s, lifetime 2 s | Range ≈ 40 units | `ProjectileBase.speed`, `lifetime` (CMP-14) | AC-21.4 |
| Dash | 6 units at 25 units/s | Duration 6 / 25 = 0.24 s; 3 charges, each 1/3 of the bar; bar refills in 2.5 s | `ShipArcDash.DashDistance`, `ShipStatsSO.arcDashSpeed`, `arcDashCooldown` → `DashStatsSO` (CMP-11, CMP-18) | AC-13.1–AC-13.3 |
| Health | Quick Match 3, Classic hull 1, pilot 1 | 1 damage per bullet | `ShipStatsSO.maxHealth`, `MatchRules.ClassicHull`, `Health.EnterPilot` (CMP-12) | AC-15.1, AC-16.1 |
| Respawn / rebuild | 3 s / 4 s | — | `PlayerSpawner.RespawnPlayer`, `MatchRules.PilotRecoverySeconds` → `MatchRulesSO` (CMP-08) | AC-15.2, AC-16.3 |
| Countdown / protection | 3 s / 0.5 s | — | `MatchManager.CountdownSeconds`, `Health.SpawnProtectionSeconds` (CMP-08, CMP-12) | AC-17.1, AC-17.2 |
| Classic target | 5 points, unique top score | Tie at ≥ 5 → sudden death among the tied players | `MatchRules.TargetScore`, `MatchManager.EndRound` (CMP-08) | AC-16.7, AC-16.8 |
| Round end grace | 1 s | Lets a last bullet land before the round closes | `MatchRules.RoundEndGraceSeconds` (CMP-08) | AC-16.6 |
| Quick Match length | 30 / 60 / 90 / 120 s, default 120 | — | `MatchRules.QuickMatchTimes` (CMP-08) | AC-10.1 |
| Power-up spawns | 8 spots, 12 s respawn, one held at a time | — | `ItemSystem` (CMP-13) | AC-14.1–AC-14.3 |
| Lead targeting | Smallest positive *t* with ‖P + V·t − B‖ = s·t | Quadratic (V·V − s²)t² + 2(V·(P−B))t + (P−B)·(P−B) = 0 | `BotBrain` (CMP-15) | AC-21.4 |
| Ricochet (Should) | 1 bounce | **r = d − 2(d·n)n** | Planned in `ProjectileBase` (CMP-14) | AC-31.1, AC-31.2 |
| Result titles | First rule that fits, best first | UNTOUCHABLE (≥ 3 kills, 0 deaths), SHARPSHOOTER (≥ 8 shots, ≥ 45% accuracy), HUNTER (≥ 4 kills), SURVIVOR (0 deaths, fired), GADGETEER (≥ 3 items), TRIGGER HAPPY (≥ 40 shots), ACE PILOT (kills > deaths), otherwise ROOKIE | `MatchStats.Title` (CMP-10) | AC-18.3 |

---

## Rubric Check

**Table 2.34 — Coverage of the Excellent band of criterion 1.2**

| Excellent phrase (rubric 1.2) | Where this chapter meets it | Status |
| --- | --- | --- |
| Use case diagram | 2.1 actors, 2.2 Figure 2.1 (18 use cases, include/extend, actor generalisation, external services) | Met (render the PlantUML image for the exported document) |
| Use case specs | 2.3, Tables 2.2–2.19: actors, FR, priority, screens, preconditions, trigger, main, alternative and error flows, postconditions for every UC | Met |
| User stories | 2.5, one "As a…, I want…, so that…" story per FR (US-01–US-33) | Met |
| Testable acceptance criteria | 2.5, Tables 2.22–2.30: Given/When/Then with numbers and tolerances; general test conditions Table 2.21; constants traced to code in Table 2.33 | Met; a few thresholds (AC-21.5, AC-22.2, AC-22.3) are targets to confirm in the first playtest under T-5 |
| MoSCoW prioritisation | 2.6 Table 2.31 with a reason per item, including Won't and the future directions AI-04, AI-05; 2.7 Impact/Effort matrix and MVP (lecture chapter 2) | Met |

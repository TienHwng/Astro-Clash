# Chapter 5 — Data and API Design

> A01 specification, criterion 1.5 (10 points). Written with `/a01-chapter 5` on 2026-11-03 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`). Every PlayerPrefs key, RPC, NetworkVariable and named message below was read from `Assets/_Project/Scripts/`; the backend is Planned (decision O-4: Supabase) and is specified here so that A02 builds exactly this.
> IDs come from the master tables in `outline.md`. New in this chapter, added to the outline in the same change: FR-33 (delete online data, Must, decision O-14), API-09 (delete), API-10 (refresh the session), API-11 (totals), API-29 (ship snapshot and death RPCs); API-20 gains a match ID (decision O-15). Chapters 2, 3 and 4 were updated for O-14 and O-15 in the same change.
> **A02 is accepted against this chapter** under criterion 2.4 (real backend, network loss handled, input validation, offline/cache). A change to a table, endpoint or error rule after submission is a design change and goes into the decision log with its reason.

This chapter answers the question chapter 4 leaves open: *what data does Astro Clash keep, where, in what shape, and through which interfaces does it move?* Section 5.1 maps every kind of data to the place it lives. Section 5.2 draws the entity-relationship diagrams of the backend and of the phone, and section 5.3 defines every field. Section 5.4 is the local storage strategy and section 5.5 the rules for synchronising the phone with the backend, including what happens on conflict. Section 5.6 shows how the database protects each player's rows. Sections 5.7 and 5.8 are the REST API contract: every endpoint with its method, URL, authentication, request and response, then every error code and what the app does about it. Section 5.9 documents the in-game network messages as the app's internal API, section 5.10 the balance data the game reads from ScriptableObjects, and section 5.11 lists where today's code differs from this design.

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this design; *Planned* = not in code yet; *Future* = outside this version (AI-04).

---

## 5.1 Where the Data Lives

Astro Clash keeps data in five stores: one in the build, two on the phone, one in the running match and one on the backend. Each kind of data has exactly one *source of truth*; every other copy is derived from it and can be rebuilt (chapter 4, section 4.3.5).

**Table 5.1 — The five data stores**

| Store | Technology | What it holds | Lifetime | Source of truth for | Status |
| --- | --- | --- | --- | --- | --- |
| Build | ScriptableObject assets inside the APK | Balance values (ship, power-ups, projectiles, bots, match rules, dash), ship skins, map list | One app version | Game rules and tuning (section 5.10) | Partial (decision O-6) |
| Device: PlayerPrefs | Unity `PlayerPrefs` (Android: an app-private preferences file) | Settings, pilot name, skin, last room choices, last LAN address, control layout, onboarding flags, the backend session | Until the app is uninstalled or its data cleared | Everything the player sets on this phone (section 5.4.1) | Built (session Planned) |
| Device: JSON file | `match-history.json` in `Application.persistentDataPath` | Every match finished on this phone and its upload state | Until uninstall, or until the player deletes it (FR-33) | Match results before upload (section 5.4.2) | Planned |
| Network session | Host memory, replicated by Netcode for GameObjects | Match phase, scores, ship state, power-ups on the map | One match | The running match (section 5.9) | Built |
| Backend | Supabase Postgres behind PostgREST, with Supabase Auth | Anonymous accounts, profiles, uploaded match results; totals and leaderboard computed from them | Until the player deletes it (FR-33) | Shared data: profiles, everyone's results, the leaderboard (sections 5.2, 5.3) | Planned |

The split follows the three connection methods (chapter 4, Table 4.3): Offline vs Bot and LAN use only the build, PlayerPrefs, the JSON file and the network session, so they work with no Internet (NFR-05); the backend is reached only by the upload queue and the screens that need it (history, leaderboard, settings).

---

## 5.2 Entity-Relationship Diagrams

### 5.2.1 Backend database

Figure 5.1 is the logical model of the backend. `AUTH_USERS` is Supabase's own table of accounts (one per anonymous sign-in); the four tables below it belong to Astro Clash. Keys are marked PK (primary) and FK (foreign); crow's-foot ends give the cardinality.

**Figure 5.1 — ERD of the backend database**

```mermaid
erDiagram
    AUTH_USERS ||--|| PROFILES : "owns"
    SHIP_SKINS ||--o{ PROFILES : "chosen by"
    PROFILES ||--o{ MATCH_PARTICIPANTS : "plays as"
    MATCHES ||--|{ MATCH_PARTICIPANTS : "has"
    SHIP_SKINS ||--o{ MATCH_PARTICIPANTS : "flown in"
    PROFILES |o--o{ MATCHES : "first uploaded"
    AUTH_USERS {
        uuid id PK "Supabase Auth user, anonymous"
        boolean is_anonymous
        timestamptz created_at
    }
    PROFILES {
        uuid id PK, FK "= AUTH_USERS.id"
        text unity_player_id "Unity Authentication ID, nullable"
        text pilot_name "1 to 20 characters"
        smallint skin_index FK "default 5"
        timestamptz created_at
        timestamptz updated_at
    }
    SHIP_SKINS {
        smallint id PK "0 to 5"
        text name
        char tint_hex
    }
    MATCHES {
        uuid id PK "chosen by the host, O-15"
        smallint mode "0 Quick Match, 1 Classic"
        smallint connection "0 Practice, 1 LAN, 2 Online"
        text map_scene "first map"
        timestamptz started_at
        smallint duration_s
        smallint rounds
        smallint ship_count "players and bots"
        smallint human_count
        smallint bot_level "null when no bots"
        uuid created_by FK "nullable"
        timestamptz created_at
    }
    MATCH_PARTICIPANTS {
        uuid match_id PK, FK
        uuid player_id PK, FK
        text pilot_name "name at match time"
        smallint skin_index FK
        text result "win, loss, draw"
        smallint place
        smallint score
        smallint kills
        smallint deaths
        smallint shots
        smallint hits
        smallint items_used
        smallint favourite_item "PowerUpType, nullable"
        text title
        timestamptz finished_at
        timestamptz uploaded_at
    }
```

**Table 5.2 — Relationships and their cardinality**

| Relationship | Cardinality | Rule behind it | Enforced by |
| --- | --- | --- | --- |
| AUTH_USERS → PROFILES | 1 to 1 | One anonymous account has one pilot profile; the profile's key *is* the account ID (decision O-8) | `profiles.id` PK and FK to `auth.users(id)` `on delete cascade` |
| SHIP_SKINS → PROFILES | 1 to 0..n | Every profile flies one of the 6 skins of the build | FK `skin_index` |
| PROFILES → MATCH_PARTICIPANTS | 1 to 0..n | A player has one result row per match played; a new player has none | FK `player_id` `on delete cascade` |
| MATCHES → MATCH_PARTICIPANTS | 1 to 1..n | A match row is only ever created together with its first result (section 5.7.4), and the delete function removes matches left with no result (API-09), so a match always has at least one participant | Function `submit_match_result`, function `delete_my_account` |
| MATCH_PARTICIPANTS key | (match_id, player_id) unique | The same player cannot store the same match twice; this makes every upload idempotent (NFR-14, AC-25.3) | Composite PK |
| PROFILES → MATCHES (`created_by`) | 0..1 to 0..n | Records whose upload created the match row, for audit; cleared when that player deletes their data | FK `on delete set null` |
| SHIP_SKINS → MATCH_PARTICIPANTS | 1 to 0..n | The skin flown in that match, kept even if the profile's skin changes later | FK `skin_index` |

Two read models are computed from these tables and are not stored: **player totals** (a view, one row per player and mode: matches, wins, draws, kills, deaths) and the **leaderboard** (a function that ranks players per mode). Storing them would create a second copy that could disagree with the results; computing them in the database keeps one source of truth.

**Why one row per match *and* one per participant.** A match is played by up to 8 ships, but only the humans who are signed in upload, and each phone knows only its own player's statistics (`MatchStats` counts shots, hits and items on the local phone, chapter 4, Table 4.9). Splitting the shared facts (mode, map, duration, number of ships) from each player's numbers gives every player their own row to write, protected by their own key, while all players of one match still point to the same `MATCHES` row through the match ID the host generates (decision O-15, section 5.5.3). Bots are counted in `ship_count` but have no participant row: they have no profile.

### 5.2.2 Data on the phone

Figure 5.2 is the data the app keeps on the phone. PlayerPrefs entries are grouped into the entities they describe; the match history is one JSON file in which each record carries its own upload state, so the history and the upload queue can never disagree (section 5.4.2).

**Figure 5.2 — Data model on the phone**

```mermaid
erDiagram
    DEVICE_PROFILE ||--|| PLAYER_SETTINGS : "configures"
    DEVICE_PROFILE ||--|| ROOM_PREFERENCES : "remembers"
    DEVICE_PROFILE ||--o| BACKEND_SESSION : "signed in as"
    DEVICE_PROFILE ||--o{ LOCAL_MATCH_RECORD : "finished"
    LOCAL_MATCH_RECORD ||--|| SYNC_STATE : "tracks upload of"
    DEVICE_PROFILE {
        string pilot_name "PlayerPrefs Player.Name"
        int skin_index "PlayerPrefs ShipSkinIndex"
        bool profile_dirty "Planned: name or skin not uploaded yet"
    }
    PLAYER_SETTINGS {
        float master_volume
        float music_volume
        float sfx_volume
        int frame_rate_cap "30, 60, 120"
        bool vibration
        float control_scale "0.8 to 1.3"
        bool left_handed
        int language "0 EN, 1 VI"
        bool aim_assist
        float control_positions "x and y per control"
    }
    ROOM_PREFERENCES {
        int mode
        int quick_match_seconds
        int bot_level
        int lan_bot_count
        int selected_map
        string last_lan_ip
        int last_lan_port
    }
    BACKEND_SESSION {
        string user_id PK "Planned"
        string access_token
        string refresh_token
        long expires_at
    }
    LOCAL_MATCH_RECORD {
        string match_id PK "UUID from the host"
        int mode
        int connection
        string map_scene
        string started_at
        int duration_s
        string result
        int score
        int kills
        int deaths
        int shots
        int hits
        int rounds
        int ship_count
        int human_count
        int bot_level
        string pilot_name
        int skin_index
        int place
        int items_used
        int favourite_item
        string title
        string finished_at
    }
    SYNC_STATE {
        string state "pending, synced, rejected, local_only"
        int attempts
        string next_attempt_at
        int last_status
    }
```

Each `LOCAL_MATCH_RECORD` maps one to one onto a `MATCH_PARTICIPANTS` row plus the shared fields of its `MATCHES` row; the field names are the same on both sides (Tables 5.5 and 5.6), so the upload is a copy, not a translation.

---

## 5.3 Data Dictionary

Types are Postgres types. "Check" constraints are enforced by the database, so a bad value is rejected even if the app has a bug (MASVS-CODE-4). Enumerations use the same numbers as the C# enums, which already go over the network and into PlayerPrefs (`MatchMode`: 0 Quick Match, 1 Classic; `PowerUpType`: 0 None, 1 Shield, 2 Mine, 3 Laser, 4 Missile, 5 Clone, 6 Repair, 7 Shockwave, 8 Spread Shot, 9 Black Hole), so one value set is used everywhere.

**Table 5.3 — `profiles`** (one row per player)

| Field | Type | Constraint | Meaning, and where the app gets it | FR |
| --- | --- | --- | --- | --- |
| `id` | uuid | PK; FK `auth.users(id)` on delete cascade; must equal `auth.uid()` (section 5.6) | The anonymous account that owns the profile | FR-03 |
| `unity_player_id` | text | Nullable; 1–64 characters; indexed, not unique | Unity Authentication player ID (`AuthenticationService.PlayerId`), sent once Unity Services have started (decision O-5); links the profile to Lobby and Relay (decision O-8). Not unique: a player whose backend session is lost gets a new account on the same phone, and must not be blocked by the old one | FR-03 |
| `pilot_name` | text | Not null; 1–20 characters; only letters of any language, digits, space, `.`, `-`, `_` | `PlayerProfile.PlayerName`, already cleaned by `PlayerProfile.CleanName` (AC-01.2); the database repeats the check | FR-01 |
| `skin_index` | smallint | Not null; default 5; FK `ship_skins(id)` | `ShipSkins.SelectedIndex` (index 5, the grey ship, is the build's default) | FR-02 |
| `created_at` | timestamptz | Default `now()` | First sign-in | — |
| `updated_at` | timestamptz | Set to `now()` by a trigger on every update | Server time of the last write; used by the last-write-wins rule (section 5.5.2) | FR-03 |

**Table 5.4 — `ship_skins`** (read-only reference data, seeded from the build)

| Field | Type | Constraint | Meaning | FR |
| --- | --- | --- | --- | --- |
| `id` | smallint | PK, 0–5 | Index in `ShipSkinDatabaseSO.skins`, in menu order | FR-02 |
| `name` | text | Not null, unique | Red, Green, Blue, Purple, Teal, Grey | FR-02 |
| `tint_hex` | char(7) | Not null, `#RRGGBB` | Bullet and trail colour from `ShipSkins.TintFor` (for the leaderboard and history icons) | FR-26, FR-27 |

**Table 5.5 — `matches`** (one row per match, shared by its participants)

| Field | Type | Constraint | Meaning, and where the app gets it | FR |
| --- | --- | --- | --- | --- |
| `id` | uuid | PK | Generated by the host when the match starts and sent in `MatchState` (API-20, decision O-15); the same on every phone of the match | FR-25 |
| `mode` | smallint | Not null; 0 or 1 | `MatchSnapshot.mode` | FR-15, FR-16 |
| `connection` | smallint | Not null; 0 Practice, 1 LAN, 2 Online | How the session was started (`LobbyScreen` / `GameSessionManager`) | FR-26 |
| `map_scene` | text | Not null; one of the scene names in `MapCatalog.Maps` (`GameScene_Quang`, `GameScene_AstroStation`) | The map of the first round (Classic changes map each round) | FR-26 |
| `started_at` | timestamptz | Not null | Device time when `MatchState` first reported `Playing` | FR-26 |
| `duration_s` | smallint | 1–3600 | Seconds from start to the `Ended` phase (Classic: all rounds) | FR-26 |
| `rounds` | smallint | 1–99; default 1 | `MatchSnapshot.round` at the end; 1 for Quick Match | FR-16 |
| `ship_count` | smallint | 1–8 | Ships in the match, players and bots (`MatchSnapshot.playerIds.Length`; decision O-3) | FR-26 |
| `human_count` | smallint | 1–8 and ≤ `ship_count` | Ships that are not bots (`ShipNetwork.IsBot`); shows whether a win came against players or bots (section 5.7.7) | FR-27 |
| `bot_level` | smallint | Nullable; 0 Easy, 1 Normal, 2 Hard; null exactly when `human_count = ship_count` | `Bots.Level` of the match (one level for every bot, FR-22); kept so that wins against bots can be audited (section 5.7.7) | FR-22, FR-27 |
| `created_by` | uuid | Nullable; FK `profiles(id)` on delete set null | The player whose upload created the row | — |
| `created_at` | timestamptz | Default `now()` | Server time of the first upload | — |

**Table 5.6 — `match_participants`** (one row per signed-in player per match)

| Field | Type | Constraint | Meaning, and where the app gets it | FR |
| --- | --- | --- | --- | --- |
| `match_id` | uuid | PK (with `player_id`); FK `matches(id)` on delete cascade | The host's match ID | FR-25 |
| `player_id` | uuid | PK (with `match_id`); FK `profiles(id)` on delete cascade; set by the server to `auth.uid()`, never taken from the request | The uploading player | FR-25 |
| `pilot_name` | text | Same rule as `profiles.pilot_name` | The name shown in that match (a later rename does not rewrite history) | FR-26 |
| `skin_index` | smallint | FK `ship_skins(id)` | The skin flown in that match | FR-26 |
| `result` | text | `win`, `loss` or `draw` | `win` if `MatchSnapshot.winnerId` is the local player, `draw` if it is `NoWinner` (Quick Match tie), otherwise `loss` | FR-18, FR-26 |
| `place` | smallint | 1–8 and ≤ `ship_count` | 1 + the number of ships with a higher score | FR-18 |
| `score` | smallint | 0–999 | Kills in Quick Match, points in Classic (`MatchSnapshot.ScoreOf`) | FR-15, FR-16 |
| `kills`, `deaths` | smallint | 0–999 each | `MatchStats.Kills`, `MatchStats.Deaths` | FR-18, FR-26 |
| `shots`, `hits` | smallint | 0–9999; `hits` ≤ `shots` | `MatchStats.Shots`, `MatchStats.Hits`; accuracy = hits ÷ shots is computed, not stored | FR-18 |
| `items_used` | smallint | 0–999 | `MatchStats.ItemsUsed` | FR-18 |
| `favourite_item` | smallint | Nullable; 1–9 (`PowerUpType`) | `MatchStats.FavouriteItem`; null when no item was used | FR-18 |
| `title` | text | One of UNTOUCHABLE, SHARPSHOOTER, HUNTER, SURVIVOR, GADGETEER, TRIGGER HAPPY, ACE PILOT, ROOKIE | `MatchStats.Title` (chapter 2, Table 2.33) | FR-18 |
| `finished_at` | timestamptz | Not null | Device time of the `Ended` phase; history is ordered and paged by it | FR-26 |
| `uploaded_at` | timestamptz | Default `now()` | Server time of the upload | FR-25 |

Index: `(player_id, finished_at desc)` serves the history page (API-05) and the totals view without a full scan.

**Read models.** The view `player_totals` runs with the caller's rights (`security_invoker`), so Row Level Security shows each player only their own rows; it returns one row per player and mode with the number of matches, wins and draws and the sums of kills and deaths (API-11, AC-26.2). The function `get_leaderboard` takes a mode and a limit and returns, per profile, the rank, pilot name, skin, wins, kills, matches and whether the row is the caller's; it counts every match of the mode, against players or bots (decision of 2026-11-04, section 5.7.7), and ranks by wins, then kills, with ties sharing a rank (API-06, AC-27.1).

**Capacity.** A participant row is about 150 bytes and a match row about 120 bytes. At 30 testers × 20 matches a day, the database grows by about 0.2 MB a day, far inside the 500 MB of Supabase's free plan, so no data is ever deleted for space; only the player deletes their own data (FR-33).

---

## 5.4 Local Storage Strategy

The phone stores three kinds of data in three ways, each chosen for its size and how it is read (technology comparison in chapter 4, Table 4.15: PlayerPrefs and JSON were chosen over SQLite and Realm).

**Table 5.7 — What is stored where on the phone, and why**

| Data | Where | Why this storage | Size |
| --- | --- | --- | --- |
| Settings, pilot name, skin, room choices, LAN address, control layout, onboarding flags | PlayerPrefs | Small key-value pairs, read one at a time when a screen opens; written immediately (`PlayerPrefs.Save` after the name and skin), so a force-close loses nothing (AC-01.5, AC-02.2) | < 2 KB |
| Backend session (Planned) | PlayerPrefs key `Backend.Session` | One small JSON string read at launch; PlayerPrefs live in the app's private storage, which other apps cannot read (MASVS-STORAGE-1, NFR-06) | < 2 KB |
| Match history and upload state (Planned) | One JSON file, `match-history.json` | A list read whole when the history screen opens and appended once per match; JSON is readable in a text editor for debugging and needs no native plugin | About 400 bytes per record; at most 200 records ≈ 80 KB |
| Balance values, skins, maps | ScriptableObjects in the build | Read-only data that belongs to an app version; tuned in the Editor without code changes (section 5.10) | — |

### 5.4.1 PlayerPrefs keys

Every key the code reads or writes today, plus the Planned ones. Defaults apply when the key is missing (first launch); every value is clamped to its range when read, so a corrupted or hand-edited value cannot break a screen.

**Table 5.8 — PlayerPrefs keys** (checked in the code on 2026-11-03)

| Key | Type | Default and range | Class | FR | Status |
| --- | --- | --- | --- | --- | --- |
| `Player.Name` | string | `Player` + 4 random digits; 1–20 allowed characters | `PlayerProfile` | FR-01 | Built |
| `ShipSkinIndex` | int | 5; 0–5 | `ShipSkins` | FR-02 | Built |
| `Settings.Master` | float | 1.0; 0–1 | `GameSettings` | FR-28 | Built |
| `Settings.Music`, `Settings.Sfx` | float | 0.8; 0–1 (fall back to the old `Settings.Volume` key of earlier builds, read only) | `GameSettings` | FR-28 | Built |
| `Settings.FrameRate` | int | 60; 30, 60 or 120 | `GameSettings` | FR-28, NFR-10 | Built |
| `Settings.Vibration` | int (bool) | 1 | `GameSettings` | FR-28 | Built |
| `Settings.ControlScale.v3` | float | 1.0; 0.8–1.3 (`.v3` reset everyone to 100% after an earlier bug) | `GameSettings` | FR-28 | Built |
| `Settings.LeftHanded` | int (bool) | 0 | `GameSettings` | FR-28 | Built |
| `Settings.Language` | int | 0 English; 1 Vietnamese | `GameSettings` | FR-28, NFR-15 | Built |
| `Settings.AimAssist` | int (bool) | 1 | `GameSettings` | FR-28 | Built |
| `MobileLayout.v2.<control>.x`, `.y` | float | Missing = the default position; `<control>` is `Aim` or a button name | `MobileControls` | FR-28 | Built |
| `Match.Mode` | int | 0 Quick Match; 0–1 | `MatchRules` | FR-10 | Built |
| `Match.QuickMatchSeconds` | int | 120; 30, 60, 90 or 120 (falls back to `Match.DeathmatchSeconds` of earlier builds) | `MatchRules` | FR-10 | Built |
| `Bots.Level` | int | 1 Normal; 0–2 | `Bots` | FR-22 | Built |
| `Bots.LanCount` | int | 0; 0–7 | `Bots` | FR-23 | Built |
| `Lobby.SelectedMap` | int | 0; index in `MapCatalog.Maps` | `MapCatalog` | FR-10 | Built |
| `Lan.LastIp` | string | Empty; the LAN dialog offers it again only while the phone is on the same network, otherwise it fills in this network's part (`192.168.1.`) | `LobbyScreen`, `GameMenu` | FR-06 | Built |
| `Lan.LastPort` | int | 7777; the lobby always uses 7777 since 2026-11-04, only the in-match `GameMenu` of the older LAN scenes still writes it | `GameMenu` | FR-05, FR-06 | Built |
| `Tips.MatchesShown` | int | 0; beginner tips show in the first 3 matches | `MatchHud` | FR-29 | Built |
| `Hints.ControlsShown` | int (bool) | 0 | `ControlHintOverlay` | FR-29 | Built |
| `Backend.Session` | string (JSON) | Missing = not signed in; `{"user_id","access_token","refresh_token","expires_at"}` | planned `ApiClient` | FR-03 | Planned |
| `Backend.ProfileDirty` | int (bool) | 0; 1 while a name or skin change has not reached the backend | planned `ApiClient` | FR-03 | Planned |

The Unity Authentication SDK also keeps its own session token in PlayerPrefs; it is managed by the SDK, not by the app.

**Security of what is stored.** No password, email or personal data exists on the phone. The backend tokens are the only sensitive values: they stay in app-private storage, are sent only in the `Authorization` header over HTTPS, and are never written to a log (NFR-06, MASVS-STORAGE-2). Before A02 the team checks in the merged Android manifest whether Auto Backup is on; if it is, `Backend.Session` is excluded from the backup so that a restored phone signs in again instead of reusing another device's token.

### 5.4.2 The match history file

`match-history.json` holds every match finished on this phone, newest first. Each record carries its own `sync` object, so "the history" and "the upload queue" are the same file: the queue is simply the records whose `sync.state` is `pending`, oldest first. One file written in one step means the two can never disagree after a crash, which two separate files could.

**Example record** (one entry of the `records` array; a Classic match against 2 bots and 1 friend over LAN):

```json
{
  "schemaVersion": 1,
  "records": [
    {
      "match_id": "8d3f6c1e-2b7a-4f0e-9a51-6e2c4b8d7f10",
      "mode": 1,
      "connection": 1,
      "map_scene": "GameScene_AstroStation",
      "started_at": "2026-11-03T08:15:02Z",
      "duration_s": 214,
      "rounds": 6,
      "ship_count": 4,
      "human_count": 2,
      "bot_level": 1,
      "pilot_name": "Minh",
      "skin_index": 2,
      "result": "win",
      "place": 1,
      "score": 5,
      "kills": 5,
      "deaths": 2,
      "shots": 41,
      "hits": 14,
      "items_used": 3,
      "favourite_item": 4,
      "title": "HUNTER",
      "finished_at": "2026-11-03T08:18:36Z",
      "sync": {
        "state": "pending",
        "attempts": 1,
        "next_attempt_at": "2026-11-03T08:18:40Z",
        "last_status": 503
      }
    }
  ]
}
```

**Rules for the file** (all Planned, in `MatchHistoryStore`, CMP-23):

1. **Write before upload.** A record is written the moment the `Ended` phase arrives (SD-4), before any network call, so a crash, a dead battery right after the match or airplane mode loses nothing (AC-25.1).
2. **Atomic write.** The new content goes to `match-history.json.tmp`, then replaces the old file in one step (`File.Replace`, keeping `match-history.json.bak`). A crash in the middle leaves either the old or the new file, never half of one.
3. **Corruption.** If the file cannot be parsed, the app loads the `.bak`; if that fails too, it renames the broken file to `match-history.corrupt.json` (kept for diagnosis) and starts an empty history. The game never fails to start because of the history.
4. **Schema version.** `schemaVersion` lets a later app version convert old records instead of discarding them.
5. **Cap.** At most 200 records. When a new one would exceed it, the oldest *synced* record is dropped (it is still on the backend); a `pending` record is never dropped.
6. **Who writes.** Only the main thread writes the file (Unity's API is not thread-safe); uploads only change `sync`.

---

## 5.5 Synchronisation and Conflict Rules

### 5.5.1 Life of a match record

**Figure 5.3 — Upload states of a match record**

```mermaid
stateDiagram-v2
    [*] --> Pending: match ends, record written to match-history.json
    Pending --> Uploading: flush triggered and network reachable
    Uploading --> Synced: 200 stored, or 409 already stored
    Uploading --> Pending: no network, timeout, 429, 500, 503; retry with backoff
    Uploading --> Uploading: 401, session refreshed (API-10), retried once
    Uploading --> Rejected: 400 or 403, the data itself is refused
    Synced --> [*]: dropped from the file only when over 200 records
    Pending --> LocalOnly: player deletes online data (FR-33)
    Synced --> LocalOnly: player deletes online data (FR-33)
    Rejected --> LocalOnly: player deletes online data (FR-33)
    LocalOnly --> [*]: history erased with the online data
```

A `Rejected` record stays in the local history with a "not synced" mark and is never retried, because sending the same data again would be refused again; its status code is kept in `sync.last_status` for diagnosis. `LocalOnly` exists for the instant between the server confirming a deletion and the local history being erased (section 5.5.4).

### 5.5.2 Rules per kind of data

**Table 5.9 — Source of truth, sync trigger and conflict rule for each kind of data**

| Data | Source of truth | When it is sent | Conflict rule | Requirement |
| --- | --- | --- | --- | --- |
| Settings, room choices, control layout | The phone | Never; device-only | None possible | FR-28 |
| Pilot name and skin | The phone | At sign-in, and after each change (API-03); while offline `Backend.ProfileDirty` remembers to send it | **Last write wins, the phone wins**: one phone owns one profile (decision O-8), so the phone's value always overwrites the backend. After an email link on a second phone (FR-30, Could) the backend's value is pulled once (API-02) and the phone continues from it | FR-01–FR-03 |
| Match results | The phone until uploaded, then the backend | After every match, at launch, and when the network returns (flush) | **No conflict possible**: a result is written once and never edited (insert-only). A retry of the same result hits the key (`match_id`, `player_id`) and returns 409, which the app counts as success | FR-25, NFR-14 |
| Shared match row | The first upload of the match | With the first result of that match | **First writer wins**: later uploads of the same match ID leave the row as it is (`on conflict do nothing`); a later upload whose mode differs from the stored row is refused with 400, because a real participant of the same match cannot disagree on the mode | FR-25 |
| History list | Local file first, then the backend | When the history screen opens | Union by `match_id`: local records show at once, server records missing locally are added, and a local record whose ID is on the server is marked synced | FR-26 |
| Totals per mode | Backend (API-11) when online | When the history screen opens | Server totals replace the locally computed ones when they arrive; offline the screen computes them from the local file and shows the "saved on this phone" banner (AC-26.4) | FR-26 |
| Leaderboard | Backend, computed by `get_leaderboard` | When the leaderboard opens or the mode tab changes; never cached | None: read-only | FR-27 |
| Session tokens | Supabase Auth | Access token refreshed when it has less than 60 s left, or after a 401 (API-10) | A refresh token can be used once; if refreshing fails with 400, the session is discarded and the app signs in again (API-01), which creates a new empty profile | FR-03 |

### 5.5.3 The shared match ID (decision O-15)

Every phone in a match must upload its result under the *same* match ID; otherwise one match of 4 players would become 4 unrelated matches on the backend and the one-to-many relationship of Figure 5.1 would mean nothing. The design:

1. When a match enters `Playing` for the first time, the host creates a random UUID (`System.Guid.NewGuid()`): for every Quick Match and rematch, and once per Classic match at round 1 (kept in `MatchRules` across the rounds, like the Classic scores).
2. The host sends it in every `MatchState` message (API-20, 16 more bytes, section 5.9.3), so a client that joins the scene late or misses one message still has it.
3. Each phone writes its own player's record with that ID, and uploads it with its own token. The database derives the player from the token, so a phone cannot upload a result in someone else's name.
4. Offline vs Bot works the same way: the phone is its own host.

Why not let the host upload everyone's results: the host does not know the other players' backend accounts, cannot write their rows under Row Level Security without a privileged function, and in LAN or Practice may have no Internet when the match ends; and only each phone knows its own shots, hits and items (`MatchStats`). Why not let each phone choose its own ID (the first draft of SD-4): the backend could never group the results of one match, so `matches` would hold one row per player and `ship_count`, `human_count` and the overlap check of section 5.7.4 would not be checkable.

### 5.5.4 Flush, retry and deletion

**Flush.** `ApiClient.Flush()` runs after each match, at launch, and when the network returns. Unity has no network-change event, so while the queue is not empty the app checks `Application.internetReachability` every 5 s. Records go one at a time, oldest first; the flush stops at the first transient failure, so the order of the history is kept. NFR-14 (uploaded within 30 s of the network returning) is met by the 5 s check plus one request of at most 10 s.

**Retry with backoff.** After a transient failure the next attempt waits `min(30 s, 2^attempts s)` plus a random 0–1 s, or the server's `Retry-After` when there is one. When the network comes back, the waiting time is skipped. After 5 failed attempts in one session the flush stops until the next trigger, so a backend that stays down does not drain the battery (NFR-10).

**Deletion (FR-33, decision O-14).** The player taps DELETE ONLINE DATA in Settings and confirms. The app calls API-09 *first*; only when the server confirms does it erase `match-history.json`, clear `Backend.Session` and `Backend.ProfileDirty`, and show "Your online data was deleted." Settings, pilot name and skin stay on the phone: they never left it. If the call fails, nothing is erased on either side, because the server deletes everything in one transaction. The next sync after a deletion signs in again and creates a new, empty profile; no old record can reappear, because the local records were erased with the server data.

---

## 5.6 Row Level Security

The app reaches the database directly through PostgREST with Supabase's publishable *anon* key, so the database itself must decide what each player may read and write. Row Level Security (RLS) is enabled on every table; `auth.uid()` is the account ID inside the caller's access token.

**Table 5.10 — Access rules per table**

| Table or object | Read | Insert | Update | Delete |
| --- | --- | --- | --- | --- |
| `profiles` | Own row (`id = auth.uid()`) | Own row only | Own row only; `id` cannot change | Only through `delete_my_account` (API-09) |
| `ship_skins` | Everyone, signed in or not | Nobody (seeded by the team) | Nobody | Nobody |
| `matches` | Rows of matches the caller took part in | Nobody directly (`insert` is revoked from players); only through `submit_match_result`, which sets `created_by = auth.uid()` | Nobody | Only through `delete_my_account` (matches left with no participant) |
| `match_participants` | Own rows (`player_id = auth.uid()`) | Nobody directly (`insert` is revoked from players); only through `submit_match_result`, which sets `player_id = auth.uid()` after the rate limit and the plausibility check | Nobody: results are immutable | Only through `delete_my_account` (cascade) |
| `player_totals` (view) | Own rows (`security_invoker`) | — | — | — |
| `get_leaderboard` (function) | Everyone signed in; runs with the owner's rights but returns only rank, pilot name, skin and aggregates, never IDs of other players | — | — | — |
| `delete_my_account` (function) | — | — | — | Deletes only `auth.uid()`'s account; runs with the owner's rights because `auth.users` is not writable by players |

The *service role* key, which bypasses RLS, is used only by the team in the Supabase dashboard and never enters the app or the repository (chapter 3, section 3.6). A modified app can still submit invented statistics for itself; that is accepted for a casual game (MAS-L1, chapter 3), and the database bounds the damage: check constraints reject impossible numbers, a player can only write their own rows, at most 30 results per player per minute are accepted, and a result whose play time overlaps another result of the same player is refused (section 5.7.4).

---

## 5.7 REST API Contract

### 5.7.1 Conventions

| Item | Rule |
| --- | --- |
| Base URL | `https://<project-ref>.supabase.co`; `<project-ref>` and the anon key come from a `BackendConfig` asset that is filled at build time and not committed (project rule: no keys in the repository; the repository holds an example with empty values) |
| Transport | HTTPS only, TLS 1.2 or later (NFR-06, MASVS-NETWORK-1) |
| Headers on every call | `apikey: <anon key>`; `Content-Type: application/json`; `Accept: application/json`; `X-Client-Info: astro-clash/<app version>` |
| Authentication | `Authorization: Bearer <access_token>` on every call except API-01 and API-10. Access tokens are JWTs that expire after 1 hour; API-10 renews them |
| Data format | JSON, UTF-8. Times in ISO 8601 UTC (`2026-11-03T08:17:05Z`). IDs are UUID strings. Enumerations are the C# enum numbers (section 5.3) |
| Timeout | 10 s per request (`UnityWebRequest.timeout`, NFR-13); a timeout is handled like 503 |
| Idempotency | Every write can be repeated safely: API-03 is an upsert, API-04 is keyed by (`match_id`, player), API-09 deletes nothing the second time |
| Errors | PostgREST answers `{"code", "message", "details", "hint"}`; Supabase Auth answers `{"code", "error_code", "msg"}`. The app decides by HTTP status (section 5.8) and keeps the code for logs |
| Versioning | The contract is the database schema. A breaking change gets a new function name (for example `submit_match_result_v2`) while the old one keeps working for installed apps |
| Neutral path | Chapters 2–4 use the provider-neutral paths of the first column of Table 5.11; this chapter maps each one to Supabase (decision O-4) |

**Table 5.11 — Endpoints** (API-01 and API-10 send only the `apikey` header; every other call also sends the bearer token)

| ID | Neutral path | Supabase request | Purpose | FR, priority |
| --- | --- | --- | --- | --- |
| API-01 | `POST /auth/anonymous` | `POST /auth/v1/signup` | Anonymous sign-in, returns a session | FR-03, Must |
| API-10 | `POST /auth/refresh` | `POST /auth/v1/token` with `grant_type=refresh_token` | Renew an expired access token | FR-03, Must |
| API-02 | `GET /profiles/me` | `GET /rest/v1/profiles` filtered to the caller | Read the own profile | FR-03, Must |
| API-03 | `PUT /profiles/me` | `POST /rest/v1/profiles` as an upsert on `id` | Create or update name, skin, Unity player ID | FR-01–FR-03, Must |
| API-04 | `POST /matches` | `POST /rest/v1/rpc/submit_match_result` | Upload one result of one match | FR-25, Must |
| API-05 | `GET /matches` | `GET /rest/v1/match_participants` | Own history, 20 per page | FR-26, Must |
| API-11 | `GET /profiles/me/totals` | `GET /rest/v1/player_totals` | Own totals per mode | FR-26, Must |
| API-06 | `GET /leaderboard` | `GET /rest/v1/rpc/get_leaderboard` | Top players of a mode | FR-27, Should |
| API-09 | `DELETE /profiles/me` | `POST /rest/v1/rpc/delete_my_account` | Delete the account, profile and results | FR-33, Must |
| API-07 | `POST /auth/link-email` | `PUT /auth/v1/user` | Attach an email to the anonymous account | FR-30, Could |
| API-08 | `POST /coach/analyze` | `POST /functions/v1/coach` | AI Coach tips after a match | AI-04, Future |

All endpoints are Planned: they are built with the backend before A02 (section 5.11), except API-07 (Could) and API-08 (future direction). Each endpoint below lists its request and its success response; its errors are in section 5.8, Table 5.13.

### 5.7.2 API-01 Anonymous sign-in and API-10 refresh

| Item | API-01 | API-10 |
| --- | --- | --- |
| Request | `POST /auth/v1/signup` | `POST /auth/v1/token?grant_type=refresh_token` |
| When | First sync trigger with no `Backend.Session` (UC-01 step 6) | Access token has < 60 s left, or a call returned 401 |
| Body | `{"data": {}}` (no email, no password: anonymous) | `{"refresh_token": "<refresh token>"}` |
| Success | 200 with a session (below); the app saves it to `Backend.Session`, then calls API-03 with the local name and skin | 200 with a new session; the old refresh token is now spent |

```json
{
  "access_token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "token_type": "bearer",
  "expires_in": 3600,
  "expires_at": 1793697425,
  "refresh_token": "v1r8kq2m7xyz",
  "user": {
    "id": "0b6f4a52-91d3-4c8e-8f3a-2d7c9e1b5a44",
    "role": "authenticated",
    "is_anonymous": true,
    "created_at": "2026-11-03T08:10:25Z"
  }
}
```

Supabase limits anonymous sign-ins to 30 per hour per IP address by default. Students on one campus Wi-Fi share an IP, so the app signs in **once per install** and afterwards only refreshes; a 429 here never blocks play (Table 5.13). The team can raise the limit in the Supabase dashboard for the usability test day.

### 5.7.3 API-02 Read profile and API-03 Save profile

**API-02.** The request below, with `Accept: application/vnd.pgrst.object+json`, which asks for one object instead of an array:

```text
GET /rest/v1/profiles
    ?id=eq.<uid>
    &select=id,pilot_name,skin_index,unity_player_id,updated_at
```

Called after each sign-in or session restore: if the stored name or skin differs from the phone's, the app sends API-03 (the phone wins, Table 5.9). Response 200:

```json
{
  "id": "0b6f4a52-91d3-4c8e-8f3a-2d7c9e1b5a44",
  "pilot_name": "Minh",
  "skin_index": 2,
  "unity_player_id": "Xq3vN8bR2kLm9TzP4wYc7HdA1sEf",
  "updated_at": "2026-11-03T08:10:26Z"
}
```

No row yet: 406 with code `PGRST116`; the app treats it as "profile missing" and sends API-03.

**API-03.** The request below inserts the profile, or updates it if it exists, in one idempotent call:

```text
POST /rest/v1/profiles?on_conflict=id
Prefer: resolution=merge-duplicates,return=representation
```

Sent after sign-in, after a name or skin change, and at the next flush while `Backend.ProfileDirty` is set. `unity_player_id` is included once Unity Services have signed in (O-5), otherwise left out.

```json
{
  "id": "0b6f4a52-91d3-4c8e-8f3a-2d7c9e1b5a44",
  "pilot_name": "Minh",
  "skin_index": 2,
  "unity_player_id": "Xq3vN8bR2kLm9TzP4wYc7HdA1sEf"
}
```

Response 201 (also when an existing row was updated), the stored row as a one-element array, with `created_at` and the server's `updated_at`. The app then clears `Backend.ProfileDirty` (AC-03.1, AC-03.2).

### 5.7.4 API-04 Upload one match result

`POST /rest/v1/rpc/submit_match_result`. One call per record of the queue. The function runs in one transaction: it inserts the shared match row if it is not there yet, then inserts the caller's result; `player_id` is taken from the token, never from the body.

```json
{
  "p_match": {
    "id": "8d3f6c1e-2b7a-4f0e-9a51-6e2c4b8d7f10",
    "mode": 1,
    "connection": 1,
    "map_scene": "GameScene_AstroStation",
    "started_at": "2026-11-03T08:15:02Z",
    "duration_s": 214,
    "rounds": 6,
    "ship_count": 4,
    "human_count": 2,
    "bot_level": 1
  },
  "p_result": {
    "pilot_name": "Minh",
    "skin_index": 2,
    "result": "win",
    "place": 1,
    "score": 5,
    "kills": 5,
    "deaths": 2,
    "shots": 41,
    "hits": 14,
    "items_used": 3,
    "favourite_item": 4,
    "title": "HUNTER",
    "finished_at": "2026-11-03T08:18:36Z"
  }
}
```

Response 200:

```json
{
  "match_id": "8d3f6c1e-2b7a-4f0e-9a51-6e2c4b8d7f10",
  "player_id": "0b6f4a52-91d3-4c8e-8f3a-2d7c9e1b5a44",
  "uploaded_at": "2026-11-03T08:18:37Z"
}
```

The core of the function, as it will be created in the Supabase SQL editor (Planned):

```sql
create function submit_match_result(p_match jsonb, p_result jsonb)
returns jsonb language plpgsql security definer set search_path = public as $$
declare uid uuid := auth.uid(); stored smallint; fin timestamptz; play tstzrange;
begin
  if (select count(*) from match_participants
      where player_id = uid and uploaded_at > now() - interval '1 minute') >= 30 then
    raise sqlstate 'PGRST' using
      message = '{"code":"AC429","message":"Too many results, try later"}',
      detail = '{"status":429,"headers":{"Retry-After":"60"}}';
  end if;
  fin := (p_result->>'finished_at')::timestamptz;
  play := tstzrange(fin - make_interval(secs => (p_match->>'duration_s')::int), fin);
  if exists (select 1 from match_participants mp join matches m on m.id = mp.match_id
             where mp.player_id = uid and mp.match_id <> (p_match->>'id')::uuid
               and tstzrange(mp.finished_at - make_interval(secs => m.duration_s),
                             mp.finished_at) && play) then
    raise exception 'overlapping_match' using errcode = 'P0001';  -- answered as 400
  end if;
  insert into matches (id, mode, connection, map_scene, started_at, duration_s,
                       rounds, ship_count, human_count, bot_level, created_by)
  select (p_match->>'id')::uuid, (p_match->>'mode')::smallint, ..., uid
  on conflict (id) do nothing;
  select mode into stored from matches where id = (p_match->>'id')::uuid;
  if stored <> (p_match->>'mode')::smallint then
    raise exception 'match_mismatch' using errcode = 'P0001';   -- answered as 400
  end if;
  insert into match_participants (match_id, player_id, pilot_name, ..., finished_at)
  values ((p_match->>'id')::uuid, uid, p_result->>'pilot_name', ...);  -- 23505 -> 409
  return jsonb_build_object('match_id', p_match->>'id', 'player_id', uid,
                            'uploaded_at', now());
end $$;

revoke insert on matches, match_participants from anon, authenticated;
revoke execute on function submit_match_result from public, anon;
grant execute on function submit_match_result to authenticated;
```

**Why the function runs with the owner's rights.** Players have no `insert` right on `matches` or `match_participants`, so a modified app cannot post a result straight to `/rest/v1/match_participants` and skip the rate limit and the plausibility check below. The function runs as its owner (`security definer`) with a fixed `search_path`, so that no object created by a player can replace a table it uses, and it writes only rows whose player is `auth.uid()`. The function is therefore the only way in, and the business rules of an upload live in the database: it is the server-side domain layer of the backend (chapter 4, Table 4.15).

PostgREST turns the database errors into HTTP statuses: a check-constraint violation (`23514`) or the raised `P0001` becomes 400, a duplicate key (`23505`) becomes 409, an RLS violation (`42501`) becomes 403, and the `PGRST` error above becomes 429 with its `Retry-After` header. Because the duplicate check is the primary key, two uploads of the same result that race each other still store one row (AC-25.3).

**Plausibility check.** One player cannot fly two matches at once, so the function refuses a result whose play time, from `finished_at` minus `duration_s` seconds up to `finished_at`, overlaps another result of the same player; the answer is 400 with the message `overlapping_match`. Both ends of each span come from the uploading phone's own clock, so clock differences between phones do not matter; a retry of the same match is excluded and still answers 409. The check is what makes counting bot matches in the leaderboard acceptable (section 5.7.7): every counted win costs a real match of its full length. A plain rate limit of one result per 30 s was rejected because three results queued offline are uploaded within seconds of each other (AC-25.2).

### 5.7.5 API-05 History and API-11 totals

**API-05.** The first page is the request below (shown on several lines for reading; it is one URL). The next page adds `&finished_at=lt.` followed by the `finished_at` of the last row received (keyset paging: stable while new matches arrive, unlike an offset).

```text
GET /rest/v1/match_participants
    ?player_id=eq.<uid>
    &select=match_id,result,place,score,kills,deaths,shots,hits,title,finished_at,
            matches(mode,connection,map_scene,duration_s,ship_count)
    &order=finished_at.desc
    &limit=20
```

Response 200, an array of up to 20 rows; an empty array means no (more) matches:

```json
[
  {
    "match_id": "8d3f6c1e-2b7a-4f0e-9a51-6e2c4b8d7f10",
    "result": "win", "place": 1, "score": 5, "kills": 5, "deaths": 2,
    "shots": 41, "hits": 14, "title": "HUNTER",
    "finished_at": "2026-11-03T08:18:36Z",
    "matches": { "mode": 1, "connection": 1, "map_scene": "GameScene_AstroStation",
                 "duration_s": 214, "ship_count": 4 }
  }
]
```

**API-11.** `GET /rest/v1/player_totals`, selecting mode, matches, wins, draws, kills and deaths. Response 200, one row per mode played (a mode never played has no row and shows zeros):

```json
[
  { "mode": 0, "matches": 4, "wins": 2, "draws": 0, "kills": 9, "deaths": 5 },
  { "mode": 1, "matches": 1, "wins": 1, "draws": 0, "kills": 5, "deaths": 2 }
]
```

### 5.7.6 API-09 Delete online data (FR-33)

`POST /rest/v1/rpc/delete_my_account` with body `{}`. The function deletes the caller's row in `auth.users`; the foreign keys cascade to `profiles` and `match_participants`, and the function then deletes every match left with no participant. It is one transaction. Response 200:

```json
{ "deleted": true }
```

Calling it again after a success (for example when the first response was lost) finds nothing and still answers 200, or 401 because the account no longer exists; the app treats both as "deleted" (Table 5.13). An access token of the deleted account stays formally valid until it expires, but it can no longer read or write anything, because every row it could reach is gone; the app discards it immediately.

### 5.7.7 API-06 Leaderboard (Should)

`GET /rest/v1/rpc/get_leaderboard` with the query `p_mode=0&p_limit=50`. A read-only function, so PostgREST allows GET. It ranks profiles by wins, then kills, over every match of the mode, against players or bots, including Practice; ties share a rank. The caller's own row is added at the end when it is outside the top `p_limit`, and `is_me` marks it (AC-27.1). `p_limit` is 1–100. Response 200:

```json
[
  { "rank": 1, "pilot_name": "Lan", "skin_index": 0, "wins": 14, "kills": 61,
    "matches": 20, "is_me": false },
  { "rank": 2, "pilot_name": "Minh", "skin_index": 2, "wins": 11, "kills": 47,
    "matches": 18, "is_me": true }
]
```

An empty array means nobody has played the mode: "No scores yet for this mode." (UC-15 alternative flow 3a).

**Why bot matches count, and the risk (decision of 2026-11-04).** Most testers play Practice or LAN with bots, and with about 30 testers a ranking of player-versus-player matches only would stay nearly empty. The trade-off: the server cannot verify a match played offline against bots, so a player can farm wins against Easy bots. The team accepts this for a casual game and limits it in three ways: (1) the overlap check of section 5.7.4 makes each farmed win cost a real match of its full length, and the 30-results-per-minute limit stops floods; (2) every match stores `human_count` and `bot_level`, so each win shows whether it came against players or against Easy, Normal or Hard bots; (3) because of (2), the ranking can later be limited to matches with 2 or more humans, or to Hard bots, by changing only this function, with no data migration and no app update. API-11 totals count bot matches as well, since they are the player's own record.

### 5.7.8 API-07 Email link (Could) and API-08 AI Coach (Future)

**API-07.** `PUT /auth/v1/user` with `{"email": "minh@example.com"}`. Supabase sends a confirmation email; once the player confirms, the same account is no longer anonymous and keeps its ID, profile and history. Response 200 with the user object, `"new_email"` set until confirmation. On a second phone the player signs in with that email and the app pulls the profile once (API-02, Table 5.9). Built only if time allows (FR-30, Could).

**API-08.** `POST /functions/v1/coach` with the statistics of one result (match ID, mode, kills, deaths, shots, hits, favourite item); the Edge Function adds the LLM key, which lives only there, and answers `{"tips": ["...", "...", "..."]}`. A future direction (AI-04, Won't in this version); it is listed so that the backend design keeps the place for it (chapter 4, Figure 4.2).

---

## 5.8 Error Codes and How the App Handles Them

Two rules hold for every error: **no backend error ever blocks a menu or a match** (NFR-13; the game is fully playable without the backend, FR-03), and **no queued result is ever lost** because of an error (NFR-14). Table 5.12 is the general policy; Table 5.13 applies it to each endpoint.

**Table 5.12 — Error policy by status**

| Status | Meaning here | Class | App behaviour |
| --- | --- | --- | --- |
| No network, DNS failure, timeout after 10 s | The request did not complete | Transient | Same as 503. No dialog; the waiting screen shows its offline or error state |
| 400 Bad Request (also 422 from Supabase Auth) | The data or the request is invalid: check constraint, wrong field, mode mismatch, play time overlapping another result | Permanent | Never retried with the same data. Upload → record `Rejected`, kept locally with a "not synced" mark. Profile → the local value stays, the dirty flag is cleared until the next change. Logged with its code in development builds |
| 401 Unauthorized | Access token expired or invalid | Session | Refresh once (API-10) and repeat the request once. If the refresh fails with 400 or 401, discard the session and sign in again (API-01) at the next trigger |
| 403 Forbidden | Row Level Security refused the write (would only happen through a bug) | Permanent | As 400 |
| 404 / 406 | Row or function not found (API-02: profile missing) | Expected | API-02: create the profile with API-03; elsewhere as 400 |
| 409 Conflict | The same result is already stored | Success | API-04: mark the record `Synced`, remove it from the queue |
| 429 Too Many Requests | Rate limit: anonymous sign-ins per IP, results per player per minute, or the gateway | Transient | Wait for `Retry-After` if present, otherwise the backoff of section 5.5.4; the queue stays |
| 500 Internal Server Error | A bug or failure inside the backend | Transient | Retry with backoff, at most 5 attempts per session; the data stays queued |
| 503 Service Unavailable (and any other 5xx) | The database is unreachable, the project is paused or under maintenance | Transient | As 500, honouring `Retry-After`. A Supabase free project pauses after a week without traffic: the team checks the dashboard before every test and the A02 demo |

**Table 5.13 — Errors per endpoint and what the player sees**

| Endpoint | 400 | 401 | 429 | 500 | 503 / offline / timeout |
| --- | --- | --- | --- | --- | --- |
| API-01 sign-in | Configuration error (anonymous sign-in disabled, bad request): backend features stay off for this session; game fully playable; logged | Wrong anon key in the build: as 400 | IP limit reached: retry at the next trigger, at least 60 s later; nothing shown | Retry at the next trigger | Retry at the next trigger; nothing shown (AC-03.3) |
| API-10 refresh | Refresh token spent or revoked: discard the session, sign in again with API-01 (new empty profile) | As 400 | Keep the current session, retry after `Retry-After` | Keep the session, retry with backoff | Keep the session, retry when online |
| API-02 read profile | Bug: skip the check, send API-03 at the next change | Refresh, retry once | Skip; check again at the next sign-in | Skip; check again later | Skip; check again when online |
| API-03 save profile | Name or skin refused: local value stays, dirty flag cleared until the next change; logged | Refresh, retry once | Dirty flag stays; retry at the next flush | Dirty flag stays; retry with backoff | Dirty flag stays; retry when online (UC-01 E6a) |
| API-04 upload result | Record `Rejected`: kept in local history with a "not synced" mark, never retried | Refresh, retry once | Record stays `Pending`; wait `Retry-After` (60 s for the per-player limit) | Record stays `Pending`; backoff | Record stays `Pending`; uploaded ≤ 30 s after the network returns (NFR-14, AC-25.2) |
| API-05 history, API-11 totals | Bug: show the local list and local totals, logged | Refresh, retry once | Local list and totals with the banner "Showing matches saved on this phone" and RETRY | As 429 | As 429; loading indicator within 100 ms, then the banner (AC-26.4) |
| API-06 leaderboard | Bug: "Leaderboard is not available right now." with RETRY | Refresh, retry once | "Leaderboard is not available right now. Try again later." with RETRY | As 429 | "Leaderboard needs an Internet connection." with RETRY (AC-27.2) |
| API-09 delete | Bug: "Could not delete your online data. Nothing was deleted." | Refresh and retry once; if the refresh fails because the account is gone, the deletion already happened: erase local data and confirm | "Could not delete your online data. Try again in a minute. Nothing was deleted." | Same message with "try again later" | "Could not delete your online data. Check your connection and try again. Nothing was deleted." (AC-33.3) |

Every message above is localised in English and Vietnamese (`Loc`, NFR-15) and shown inside the screen that made the call, never as a blocking pop-up; the screens' loading, empty and error states are specified in chapter 6.

---

## 5.9 Internal Network API

During a match the phones talk through Netcode for GameObjects (NGO). These messages are the app's *internal API*: their names, parameters, direction and rate are a contract between the host and its clients, just as the REST endpoints are a contract with the backend. Every message is reliable (NGO's default for RPCs and named messages; NetworkVariables are delivered reliably at the network tick, 80 per second). The direction column uses the host-authoritative model of chapter 4, section 4.2: clients send intentions, the host sends decisions.

### 5.9.1 Remote procedure calls

A `ServerRpc` runs on the host and, by NGO's default, is accepted only from the client that owns the ship; a `ClientRpc` runs on every peer.

**Table 5.14 — RPCs** (checked in the code on 2026-11-03)

| ID | RPC | Direction | Parameters | Sent when | Checks on the receiver |
| --- | --- | --- | --- | --- | --- |
| API-24 | `ShipMovement.SetLookDirectionServerRpc` | Owner → host | `Vector2 direction` (unit vector) | Every frame while the owner's app runs the match (`ShipNetwork.HandleInput`), and by bots every frame | Ownership; the host turns the ship toward it at the ship's turn rate |
| API-24 | `ShipCombat.ShootServerRpc` | Owner → host | `Vector2 targetPosition` (world point aimed at) | FIRE pressed | Countdown over; ship not a pilot (a pilot gets thrust instead); `Ammo` > 0 |
| API-24 | `ShipCombat.ShootClientRpc` | Host → all | `Vector2 targetPosition`, `PlayerSnapshot` | After a shot is accepted | Every peer resets the ship to the snapshot, then applies the recoil (SD-2) |
| API-24 | `ShipCombat.PilotThrustClientRpc` | Host → all | `Vector2 direction`, `PlayerSnapshot` | A Classic pilot presses FIRE | As above, with thrust instead of a bullet |
| API-24 | `ProjectileBase.InitClientRpc` | Host → all | `Vector2 dir`, `ulong ownerId` | Each bullet spawned | Sets the local velocity (20 units/s) and the shooter's colour |
| API-25 | `ShipArcDash.ServerTryActivateServerRpc` | Owner → host | `ArcDashAbilityArgs { Vector2 pivot; ArcDashDirection direction }` | DASH pressed | No dash already running; countdown over; ship not a pilot; at least one stamina charge (one third of the bar) |
| API-25 | `ShipArcDash.ServerTryDeactivateServerRpc`, `SetDirectionServerRpc` | Owner → host | none; `ArcDashDirection` | DASH released; never | No effect: kept from the orbit dash for protocol compatibility (decision O-1) |
| API-25 | `ShipArcDash.ArcDashActivateClientRpc` | Host → all | `ArcDashAbilityArgs`, `PlayerSnapshot` | Dash accepted | Snapshot, then the 6-unit dash |
| API-25 | `ShipArcDash.ArcDashDeactivateClientRpc` | Host → all | `PlayerSnapshot` | Dash ended (distance done or wall hit) | Snapshot, velocity zeroed |
| API-25 | `ShipArcDash.InterruptKnockbackClientRpc` | Host → all | `Vector2 direction` | A dash is stopped by a hit | Knockback impulse of 6 |
| API-26 | `ShipPowerUpInventory.TryConsumePowerUpServerRpc` | Owner → host | none (aim comes from the look direction) | POWER pressed | A power-up is held; `ItemSystem.ServerUseItem` applies it, and the item is used up only if its effect applied (a repair kit is kept at full health) |
| API-29 | `ShipNetwork.SyncPlayerSnapshotClientRpc` | Host → all clients | `PlayerSnapshot` | A ship's velocity is changed by something other than its own input: bullet hit, Shockwave, Black Hole, laser, missile | Clients reset the ship to the host's position and velocity (the host skips it) |
| API-29 | `ShipNetwork.PlayDeathEffectsClientRpc` | Host → all | none | A ship is destroyed | Explosion, sound and vibration on every peer |

`PlayerSnapshot` is `{ Vector2 position; Vector2 velocity }` (16 bytes), the authoritative state sent with every velocity-changing event (chapter 4, section 4.2).

### 5.9.2 NetworkVariables

**Table 5.15 — NetworkVariables (API-27)**

| Variable | Type | Default | Written by | Meaning | Listened to by |
| --- | --- | --- | --- | --- | --- |
| `Health.CurrentHealth` | int | 0, set to the maximum at spawn | Server | Hull points left (3 in Quick Match, 1 in Classic) | `PlayerStatusHud`, damage flash, haptics |
| `Health.HasShield` | bool | false | Server | A shield will absorb the next hit | `ShipShieldVisual` |
| `Health.IsPilot` | bool | false | Server | Classic: the hull is destroyed and only the pilot is left | Pilot sprite, hit box, controls |
| `ShipCombat.Ammo` | int | 0, full at spawn | Server | Bullets left (5, one back every 0.8 s) | Ammo ring on FIRE |
| `ShipPowerUpInventory.heldPowerUp` | `PowerUpType` | None | Server | The power-up in the hand | POWER button icon, `MatchStats` |
| `ShipNetwork.botId` | ulong | `ulong.MaxValue` (human) | Server | Bot identity, from 1,000,000 up | Names, scoring of bots |
| `ShipNetwork.playerName` | `FixedString64Bytes` | empty | **Owner** | Pilot name shown above the ship and on the scoreboard | `ShipNameTag`, `MatchManager` |
| `ShipNetwork.skinIndex` | int | 5 | **Owner** | Skin chosen in the menu (FR-02) | Ship sprite, bullet colour |

Name and skin are written by the owning client, not the host: they are the player's own choice and change nothing in the rules. A modified client could therefore show another name or skin; that is cosmetic, and the host still decides every rule-relevant value. Everything that affects a match result is server-written.

### 5.9.3 Named messages

Named messages carry state that does not belong to one ship. They are written with `FastBufferWriter` field by field, so their layout below is exact; the host never receives its own messages and applies the state directly.

**Table 5.16 — Named messages (API-20 to API-23, API-30)**

| ID | Name | Direction | Payload, in order (bytes) | Size | Sent when |
| --- | --- | --- | --- | --- | --- |
| API-20 | `MatchState` | Host → all | phase byte (1), mode byte (1), timeLeft float (4), winnerId ulong (8), round int (4), matchOver bool (1), arenaScale float (4), countdown float (4), suddenDeath bool (1), count int (4); then per ship: playerId ulong (8), score int (4), name string (4 + 2 per character); **Planned**: matchId (16) after suddenDeath (decision O-15) | 32 + 16 per ship + the names; about 320 bytes with 8 ships and 10-letter names | Every phase change, kill and score change, and once per second while playing (keep-alive). A client drops a message with more than 64 ships |
| API-21 | `KillFeed` | Host → all | killerId ulong (8), victimId ulong (8), kind byte (1: Kill, ShipDown, Self, Crash), streak byte (1) | 18 | Each kill, Classic hull loss, suicide or crash, right after a `MatchState` |
| API-22 | `ItemState` | Host → all | Six lists, each a count byte then entries: pickups (id ushort, type byte, x, y, wait float: 15 each), missiles (id, x, y, angle: 14), mines (id, x, y, armed bool: 11), decoys (id, x, y, angle, skin byte: 15), beams (id, start x, y, end x, y: 18), black holes (id, x, y, ownerId ulong: 18) | 6 + entries; about 140 bytes with 8 pickups on the map | At most 15 times per second while something changed, and once per second as keep-alive |
| API-22 | `ItemSound` | Host → all, or host → one owner | sound byte (1), x float (4), y float (4) | 9 | An item effect or a pickup (a pickup sound goes only to the player who took it; bots get none) |
| API-23 | `AstroClash.RematchReady` | Client → host | one byte, value 1 | 1 | READY pressed on the result screen (once per client) |
| API-23 | `AstroClash.RematchCount` | Host → all | ready byte (1), total byte (1) | 2 | Each time the number of ready players or of players changes |
| API-30 | `AstroClash.LanHello` | Client → host | pilot name string (4-byte length + 2 bytes per character) | ≤ 64 | Once, when a client has connected to a LAN room; the host cleans the name as in FR-01 |
| API-30 | `AstroClash.LanRoster` | Host → all | count int (4), then each name string, bots int (4), match summary string | ≤ 4 KB | In the LAN room, on every join, leave, hello or settings change and at least every 1 s |

The mine and decoy lists of `ItemState` are always empty since Mine and Clone became Won't (decision O-2); they stay in the layout so that old and new builds can read each other.

**LAN room finder (API-31).** Before a LAN session exists, phones find each other outside NGO, with plain UDP text messages on port 47777 (`LanDiscovery`). A phone with LAN PLAY open sends `ASTRO_CLASH_FIND_1` (UTF-8, 18 bytes) every 2.5 s to every address of each of its local /24 networks (at most 3), to `127.0.0.1` and to the broadcast address where the platform allows it. A phone whose LAN room is open answers the sender with `ASTRO_CLASH_ROOM_1|<host name>|<players>|<bots>|<match summary>|<port>`; a `|` inside the name or the summary is replaced by `/`. The finder keeps one entry per address, drops a room that has not answered for 7 s, and ignores any reply with another prefix or fewer than five fields. The version number in both prefixes lets a later build change the format without confusing older ones.

### 5.9.4 Room data in Unity Lobby (API-28)

Before the match, room settings travel through Unity Lobby, not through NGO. Each value is a string; *Public* values are visible to anyone browsing rooms, *Member* values only to players in the room.

**Table 5.17 — Unity Lobby data keys** (`LobbyManager` constants)

| Key | Level | Visibility | Value | Written by | FR |
| --- | --- | --- | --- | --- | --- |
| `PlayerName` | Player | Public | Pilot name | Each member on join | FR-01, FR-09 |
| `Map` | Lobby | Public | Scene name from `MapCatalog` | Host | FR-10 |
| `Mode` | Lobby | Public | `0` Quick Match, `1` Classic | Host | FR-08, FR-10 |
| `Time` | Lobby | Public | Quick Match length in seconds: 30, 60, 90, 120 | Host | FR-10 |
| `Bots` | Lobby | Public | `0`–`7` | Host | FR-23 |
| `BotLevel` | Lobby | Public | `0` Easy, `1` Normal, `2` Hard | Host | FR-22 |
| `StartedGame` | Lobby | **Member** | `0` before the start, then the Relay join code | Host, when it presses START (SD-1) | FR-11 |

Rates: the host sends a heartbeat every 15 s so Unity keeps the room; members poll the room every 1.1 s, just under the Lobby service's limit of about one read per second per player; the room list refreshes every 5 s and, after an error, waits 15 s. A Lobby or Relay failure is reported on the room screen through `LobbyManager.Report` and the player stays in the room or the list (chapter 2, UC-05 and UC-06 error flows).

### 5.9.5 Bandwidth budget

The message sizes above allow an estimate of NFR-12 (≤ 3 MB per client for a 2-minute Quick Match with 8 ships) before it is measured. NGO adds about 12 bytes of header to each message (object, behaviour and method identifiers); the transport groups the messages of one tick into one UDP packet with 28 bytes of IP and UDP header.

**Table 5.18 — Estimated traffic of one client in a 2-minute, 8-ship Quick Match**

| Stream | Rate | Bytes per message with header | Per second | 120 s |
| --- | --- | --- | --- | --- |
| Up: `SetLookDirectionServerRpc` | 60 per second at the 60 FPS cap | about 20 | 1.2 KB | 144 KB |
| Down: ship rotation (`NetworkTransform`) | up to 8 ships × 80 ticks | about 20 | 12.8 KB | 1.5 MB |
| Down: `MatchState` keep-alive and events | about 2 per second | about 330 | 0.7 KB | 80 KB |
| Down: `ItemState` | up to 15 per second | about 150 | 2.3 KB | 270 KB |
| Down: shots, bullets, snapshots, NetworkVariables | about 20 per second in heavy fighting | about 35 | 0.7 KB | 84 KB |
| UDP and IP headers | 80 packets per second each way | 28 | 4.5 KB | 540 KB |
| **Total** | | | **about 22 KB/s** | **about 2.6 MB** |

The estimate is inside 3 MB but close to it, and about three quarters of it is ship rotation and packet headers. If the measurement of NFR-12 fails, the first two levers are therefore the network tick rate (chapter 3, section 3.8) and sending the look direction only when it changes by more than a degree, which removes most of the upstream stream when a player is not aiming.

---

## 5.10 Balance Data Model

The game's tuning values are data, not code: ScriptableObject assets that designers change in the Unity Editor and that the code reads at spawn (decision O-6, NFR-20). Table 5.19 is their schema; the values themselves are in chapter 2 (Tables 2.28 and 2.33), and every acceptance criterion that uses one names it.

**Table 5.19 — ScriptableObjects**

| Asset | Fields (type, unit) | Read by | Status |
| --- | --- | --- | --- |
| `ShipStatsSO` | `recoilForce` (float, impulse), `maxHealth` (int), `maxAmmo` (int), `reloadPerBullet` (float, s), `arcDashSpeed` (float, units/s), `arcDashDuration` (float, s), `arcDashCooldown` (float, s); Planned: `aimAssistRange` (16 units), `aimAssistAngle` (12°), `aimAssistPull` (0.75), `powerAimAssistRange` (40 units), now constants in `ShipInputHandler` | `ShipController`, `ShipCombat`, `ShipMovement`, `ShipArcDash`, `ShipInputHandler` | Built (aim assist Planned) |
| `PowerUpSO` and subclasses, `PowerUpDatabaseSO` | `Icon` (Sprite), `Color`; `Type` and `TriggerType` fixed per subclass; the database looks one up by `PowerUpType` | `ItemSystem`, `ShipPowerUpInventory`, `PowerUpGuideMenu` | Built |
| `ProjectileDatabaseSO`, `MissileStatsSO` | Prefabs `BasicBullet`, `Laser`, `Missile`; missile `rotateSpeed` (200 °/s), `targetSearchRadius` (15 units), `targetLayer` | `ShipCombat`, `ItemSystem`, `MissileBullet` | Built |
| `ShipSkinDatabaseSO` | `skins` (Sprite[6]); index = `ship_skins.id` | `ShipSkins` | Built |
| `BotProfileSO` (one asset per level) | `decisionCycle` (s), `reactionTime` (s), `aimErrorDegrees`, `leadFactor` (0–1), `dodgeChance` (0–1), `dashUse` (flags: dodge, close in, escape), `engageRange` (units), `itemDelay` (s), `oneBounceShots` (bool, FR-31) | `BotBrain` | Planned (replaces the `BotProfile` struct in `Bots.cs`) |
| `MatchRulesSO` | `quickMatchHealth` (3), `respawnSeconds` (3), `classicHull` (1), `pilotRecoverySeconds` (4), `targetScore` (5), `roundEndGraceSeconds` (1), `countdownSeconds` (3), `spawnProtectionSeconds` (0.5), `quickMatchTimes` (int[]: 30, 60, 90, 120), `defaultQuickMatchSeconds` (120) | `MatchManager`, `Health`, `PlayerSpawner`, `MatchSettingsPanel` | Planned (replaces constants in `MatchRules`, `MatchManager`, `Health`, `PlayerSpawner`) |
| `DashStatsSO` | `distance` (6 units), `speed` (25 units/s), `chargesInFullBar` (3), `refillSeconds` (2.5), `interruptKnockback` (6) | `ShipArcDash` | Planned (replaces constants in `ShipArcDash` and fields of `ShipStatsSO`) |

Seen as data, a balance change becomes a reviewable asset diff instead of a code change, and a unit test can load the assets and compare them with chapter 2 (AC-22.1). Network-relevant values (bullet speed, dash distance) are read identically on the host and on every client only if every phone runs the same build. NGO compares a hash of its network configuration, which includes `NetworkConfig.ProtocolVersion`, when a client connects and refuses a mismatch; the team therefore raises the protocol version whenever a balance value changes, so two different builds can never play together.

---

## 5.11 Gaps Between Today's Code and This Design

Each row is work committed before A02 and is listed in section 7.4.

**Table 5.20 — Data and API gaps to close before A02**

| Gap | Component | Change before A02 | Requirement |
| --- | --- | --- | --- |
| No backend project, tables, RLS policies or functions | CMP-25 | Create the Supabase project; tables of section 5.3, policies of Table 5.10, functions `submit_match_result`, `get_leaderboard`, `delete_my_account`, view `player_totals`; seed `ship_skins` | FR-03, FR-25–FR-27, FR-33 |
| No backend client | CMP-22 | `Backend/ApiClient` with the conventions of 5.7.1, the error policy of 5.8, refresh and backoff; `BackendConfig` asset kept out of the repository | FR-03, FR-25–FR-27, FR-33; NFR-06, NFR-13 |
| No local history | CMP-23 | `Backend/MatchHistoryStore` with the file rules of 5.4.2 | FR-25, FR-26; NFR-14 |
| `MatchState` carries no match ID | CMP-08 | Host creates the UUID at match start (Classic: round 1, kept in `MatchRules`), adds 16 bytes to `MatchState`, clients store it in `MatchSnapshot` | FR-25 (decision O-15) |
| No way to delete online data | CMP-02, CMP-22 | DELETE ONLINE DATA in Settings with a confirmation, calling API-09 | FR-33 (decision O-14) |
| Bot, match-rule, dash and aim-assist values are constants | CMP-18 | `BotProfileSO`, `MatchRulesSO`, `DashStatsSO`, aim-assist fields of `ShipStatsSO` | FR-22; NFR-20 (decision O-6) |
| Android Auto Backup not checked | CMP-17 | Check the merged manifest; exclude `Backend.Session` from backup if backup is on | NFR-06 |

---

## Rubric Check

**Table 5.21 — Coverage of the Excellent band of criterion 1.5**

| Excellent phrase (rubric 1.5) | Where this chapter meets it | Status |
| --- | --- | --- |
| ERD/data model | 5.2: backend ERD with PK, FK and crow's-foot cardinality (Figure 5.1), relationships and the rule behind each (Table 5.2), data model on the phone (Figure 5.2); 5.3: every field with type, constraint, source class and FR (Tables 5.3–5.6), read models, capacity; 5.10 balance data schema (Table 5.19) | Met; Figures 5.1–5.3 to export (DRW-13, DRW-14) |
| Local storage strategy | 5.1 the five stores (Table 5.1); 5.4: what, where and why (Table 5.7), every real PlayerPrefs key with default, range and class (Table 5.8), the JSON history file with an example and six safety rules; 5.5: upload states (Figure 5.3), source of truth and conflict rule per data (Table 5.9), shared match ID, flush, backoff and deletion | Met |
| API contract (endpoints) | 5.7: conventions, 11 endpoints with neutral path, Supabase mapping, auth, FR and priority (Table 5.11); request and response JSON for each; the upload function; 5.6 access rules (Table 5.10) | Met |
| Request/response | 5.7.2–5.7.8: JSON bodies and responses for API-01–API-11; internal API with exact parameters and byte layouts (Tables 5.14–5.17) | Met |
| Error codes | 5.8: policy for no network, 400, 401, 403, 404/406, 409, 429, 500, 503 (Table 5.12) and for each endpoint the handling and the message the player sees for 400, 401, 429, 500, 503 (Table 5.13) | Met |
| Consistent with the features (Unsatisfactory column: "inconsistent with the features") | Every table, field, key and endpoint names its FR; IDs match the master tables; chapters 2–4 updated for FR-33 and the shared match ID in the same change; 5.11 lists what the code still lacks | Met |

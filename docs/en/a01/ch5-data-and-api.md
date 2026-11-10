# Chapter 5 — Data and API Design

> A01 specification, criterion 1.5 (10 points). Written with `/a01-chapter 5` on 2026-11-03 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`). Every PlayerPrefs key, RPC, NetworkVariable and named message below was read from `Assets/_Project/Scripts/`; the backend is Planned (decision O-4: Supabase) and is specified here so that A02 builds exactly this.
> IDs come from the master tables in `outline.md`. New in this chapter, added to the outline in the same change: FR-33 (delete online data, Must, decision O-14), API-09 (delete), API-10 (refresh the session), API-11 (totals), API-29 (ship snapshot and death RPCs); API-20 gains a match ID (decision O-15). Chapters 2, 3 and 4 were updated for O-14 and O-15 in the same change.
> **A02 is accepted against this chapter** under criterion 2.4 (real backend, network loss handled, input validation, offline/cache). A change to a table, endpoint or error rule after submission is a design change and goes into the decision log with its reason.

This chapter answers the question chapter 4 leaves open: *what data does Astro Clash keep, where, in what shape, and through which interfaces does it move?*

**Status words.** *Built* = works on `dev`; *Partial* = exists but differs from this design; *Planned* = not in code yet; *Future* = outside this version (AI-04).

---

## 5.1 Where the Data Lives

Astro Clash keeps data in five stores: one in the build, two on the phone, one in the running match and one on the backend. Each kind of data has exactly one *source of truth*; every other copy is derived from it and can be rebuilt (chapter 4).

**Table 5.1 — The five data stores**

| Store | Technology | What it holds | Lifetime | Source of truth for | Status |
| --- | --- | --- | --- | --- | --- |
| Build | ScriptableObject assets inside the APK | Balance values (ship, power-ups, projectiles, bots, match rules, dash), ship skins, map list | One app version | Game rules and tuning | Partial (decision O-6) |
| Device: PlayerPrefs | Unity `PlayerPrefs` (Android: an app-private preferences file) | Settings, pilot name, skin, last room choices, last LAN address, control layout, onboarding flags, the backend session | Until the app is uninstalled or its data cleared | Everything the player sets on this phone (section 5.3) | Built (session Planned) |
| Device: JSON file | `match-history.json` in `Application.persistentDataPath` | Every match finished on this phone and its upload state | Until uninstall, or until the player deletes it (FR-33) | Match results before upload (section 5.3) | Planned |
| Network session | Host memory, replicated by Netcode for GameObjects | Match phase, scores, ship state, power-ups on the map | One match | The running match (section 5.7) | Built |
| Backend | Supabase Postgres behind PostgREST, with Supabase Auth | Anonymous accounts, profiles, uploaded match results; totals and leaderboard computed from them | Until the player deletes it (FR-33) | Shared data: profiles, everyone's results, the leaderboard (section 5.2) | Planned |

The split follows the three connection methods (chapter 4): Offline vs Bot and LAN use only the build, PlayerPrefs, the JSON file and the network session, so they work with no Internet (NFR-05); the backend is reached only by the upload queue and the screens that need it (history, leaderboard, settings).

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

Two read models are computed from these tables and are not stored: **player totals** (a view, one row per player and mode: matches, wins, draws, kills, deaths) and the **leaderboard** (a function that ranks players per mode). Storing them would create a second copy that could disagree with the results; computing them in the database keeps one source of truth.

**Why one row per match *and* one per participant.** A match is played by up to 8 ships, but only the humans who are signed in upload, and each phone knows only its own player's statistics (`MatchStats` counts shots, hits and items on the local phone). Splitting the shared facts (mode, map, duration, number of ships) from each player's numbers gives every player their own row to write, protected by their own key, while all players of one match still point to the same `MATCHES` row through the match ID the host generates (decision O-15). Bots are counted in `ship_count` but have no participant row: they have no profile.

### 5.2.2 Data on the phone

Figure 5.2 is the data the app keeps on the phone. PlayerPrefs entries are grouped into the entities they describe; the match history is one JSON file in which each record carries its own upload state, so the history and the upload queue can never disagree (section 5.3).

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

Each `LOCAL_MATCH_RECORD` maps one to one onto a `MATCH_PARTICIPANTS` row plus the shared fields of its `MATCHES` row; the field names are the same on both sides, so the upload is a copy, not a translation.

---

## 5.3 Local Storage Strategy

The phone stores three kinds of data in three ways, each chosen for its size and how it is read (technology comparison in chapter 4, Table 4.5: PlayerPrefs and JSON were chosen over SQLite and Realm).

**Table 5.2 — What is stored where on the phone, and why**

| Data | Where | Why this storage | Size |
| --- | --- | --- | --- |
| Settings, pilot name, skin, room choices, LAN address, control layout, onboarding flags | PlayerPrefs | Small key-value pairs, read one at a time when a screen opens; written immediately (`PlayerPrefs.Save` after the name and skin), so a force-close loses nothing (AC-01.5, AC-02.2) | < 2 KB |
| Backend session (Planned) | PlayerPrefs key `Backend.Session` | One small JSON string read at launch; PlayerPrefs live in the app's private storage, which other apps cannot read (MASVS-STORAGE-1, NFR-06) | < 2 KB |
| Match history and upload state (Planned) | One JSON file, `match-history.json` | A list read whole when the history screen opens and appended once per match; JSON is readable in a text editor for debugging and needs no native plugin | About 400 bytes per record; at most 200 records ≈ 80 KB |
| Balance values, skins, maps | ScriptableObjects in the build | Read-only data that belongs to an app version; tuned in the Editor without code changes | — |

## 5.4 Synchronisation and Conflict Rules

### 5.4.1 Life of a match record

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

A `Rejected` record stays in the local history with a "not synced" mark and is never retried, because sending the same data again would be refused again; its status code is kept in `sync.last_status` for diagnosis. `LocalOnly` exists for the instant between the server confirming a deletion and the local history being erased (section 5.4.3).

### 5.4.2 Rules per kind of data

**Table 5.3 — Source of truth, sync trigger and conflict rule for each kind of data**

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

### 5.4.3 Flush, retry and deletion

**Flush.** `ApiClient.Flush()` runs after each match, at launch and when the network returns (checked every 5 s while the queue is not empty). Records go oldest first, and the flush stops at the first transient failure (NFR-14).

**Retry.** The next attempt waits `min(30 s, 2^attempts s)` plus a random 0–1 s, or the server's `Retry-After`; after 5 failed attempts in one session the flush stops until the next trigger (NFR-10).

**Deletion (FR-33, decision O-14).** The app calls API-09 first; only when the server confirms does it erase the local history and session. If the call fails, nothing is erased on either side.

---

## 5.5 REST API Contract

### 5.5.1 Conventions

| Item | Rule |
| --- | --- |
| Base URL | `https://<project-ref>.supabase.co`; `<project-ref>` and the anon key come from a `BackendConfig` asset that is filled at build time and not committed (project rule: no keys in the repository; the repository holds an example with empty values) |
| Transport | HTTPS only, TLS 1.2 or later (NFR-06, MASVS-NETWORK-1) |
| Headers on every call | `apikey: <anon key>`; `Content-Type: application/json`; `Accept: application/json`; `X-Client-Info: astro-clash/<app version>` |
| Authentication | `Authorization: Bearer <access_token>` on every call except API-01 and API-10. Access tokens are JWTs that expire after 1 hour; API-10 renews them |
| Data format | JSON, UTF-8. Times in ISO 8601 UTC (`2026-11-03T08:17:05Z`). IDs are UUID strings. Enumerations are the C# enum numbers |
| Timeout | 10 s per request (`UnityWebRequest.timeout`, NFR-13); a timeout is handled like 503 |
| Idempotency | Every write can be repeated safely: API-03 is an upsert, API-04 is keyed by (`match_id`, player), API-09 deletes nothing the second time |
| Errors | PostgREST answers `{"code", "message", "details", "hint"}`; Supabase Auth answers `{"code", "error_code", "msg"}`. The app decides by HTTP status (section 5.6) and keeps the code for logs |
| Versioning | The contract is the database schema. A breaking change gets a new function name (for example `submit_match_result_v2`) while the old one keeps working for installed apps |
| Neutral path | Chapters 2–4 use the provider-neutral paths of the first column of Table 5.4; this chapter maps each one to Supabase (decision O-4) |

**Table 5.4 — Endpoints** (API-01 and API-10 send only the `apikey` header; every other call also sends the bearer token)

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

All endpoints are Planned: they are built with the backend before A02 (section 7.3), except API-07 (Could) and API-08 (future direction). Each endpoint below lists its request and its success response; its errors are in section 5.6, Table 5.5.

### 5.5.2 API-01 Anonymous sign-in and API-10 refresh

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

Supabase limits anonymous sign-ins to 30 per hour per IP address by default. Students on one campus Wi-Fi share an IP, so the app signs in **once per install** and afterwards only refreshes; a 429 here never blocks play (Table 5.5). The team can raise the limit in the Supabase dashboard for the usability test day.

### 5.5.3 API-02 Read profile and API-03 Save profile

**API-02.** The request below, with `Accept: application/vnd.pgrst.object+json`, which asks for one object instead of an array:

```text
GET /rest/v1/profiles
    ?id=eq.<uid>
    &select=id,pilot_name,skin_index,unity_player_id,updated_at
```

Called after each sign-in or session restore: if the stored name or skin differs from the phone's, the app sends API-03 (the phone wins, Table 5.3). Response 200:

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

### 5.5.4 API-04 Upload one match result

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

The function runs with the owner's rights and players have no `insert` right on the tables, so a modified app cannot skip its rate limit (30 results per minute, then 429) or its plausibility check (a result whose play time overlaps another result of the same player answers 400). A duplicate upload answers 409, so a retry stores one row (AC-25.3).

### 5.5.5 API-05 History and API-11 totals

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

### 5.5.6 API-09 Delete online data (FR-33)

`POST /rest/v1/rpc/delete_my_account` with body `{}`. The function deletes the caller's row in `auth.users`; the foreign keys cascade to `profiles` and `match_participants`, and the function then deletes every match left with no participant. It is one transaction. Response 200:

```json
{ "deleted": true }
```

Calling it again after a success (for example when the first response was lost) finds nothing and still answers 200, or 401 because the account no longer exists; the app treats both as "deleted" (Table 5.5). An access token of the deleted account stays formally valid until it expires, but it can no longer read or write anything, because every row it could reach is gone; the app discards it immediately.

## 5.6 Error Codes and How the App Handles Them

Two rules hold for every error: **no backend error ever blocks a menu or a match** (NFR-13; the game is fully playable without the backend, FR-03), and **no queued result is ever lost** because of an error (NFR-14). Table 5.5 gives the policy for each status.

**Table 5.5 — Error policy by status**

| Status | Meaning here | Class | App behaviour |
| --- | --- | --- | --- |
| No network, DNS failure, timeout after 10 s | The request did not complete | Transient | Same as 503. No dialog; the waiting screen shows its offline or error state |
| 400 Bad Request (also 422 from Supabase Auth) | The data or the request is invalid: check constraint, wrong field, mode mismatch, play time overlapping another result | Permanent | Never retried with the same data. Upload → record `Rejected`, kept locally with a "not synced" mark. Profile → the local value stays, the dirty flag is cleared until the next change. Logged with its code in development builds |
| 401 Unauthorized | Access token expired or invalid | Session | Refresh once (API-10) and repeat the request once. If the refresh fails with 400 or 401, discard the session and sign in again (API-01) at the next trigger |
| 403 Forbidden | Row Level Security refused the write (would only happen through a bug) | Permanent | As 400 |
| 404 / 406 | Row or function not found (API-02: profile missing) | Expected | API-02: create the profile with API-03; elsewhere as 400 |
| 409 Conflict | The same result is already stored | Success | API-04: mark the record `Synced`, remove it from the queue |
| 429 Too Many Requests | Rate limit: anonymous sign-ins per IP, results per player per minute, or the gateway | Transient | Wait for `Retry-After` if present, otherwise the backoff of section 5.4.3; the queue stays |
| 500 Internal Server Error | A bug or failure inside the backend | Transient | Retry with backoff, at most 5 attempts per session; the data stays queued |
| 503 Service Unavailable (and any other 5xx) | The database is unreachable, the project is paused or under maintenance | Transient | As 500, honouring `Retry-After`. A Supabase free project pauses after a week without traffic: the team checks the dashboard before every test and the A02 demo |

Every message above is localised in English and Vietnamese (`Loc`, NFR-15) and shown inside the screen that made the call, never as a blocking pop-up; the screens' loading, empty and error states are specified in chapter 6.

---

## 5.7 Internal Network API

During a match the phones talk through Netcode for GameObjects (NGO). These messages are the app's *internal API*: their names, parameters, direction and rate are a contract between the host and its clients, just as the REST endpoints are a contract with the backend. Every message is reliable (NGO's default for RPCs and named messages; NetworkVariables are delivered reliably at the network tick, 80 per second). The direction column uses the host-authoritative model of chapter 4, section 4.2: clients send intentions, the host sends decisions.

**Table 5.6 — Internal network API** (names checked in the code on 2026-11-03)

| ID | Mechanism and name | Direction | What it carries |
| --- | --- | --- | --- |
| API-20 | Named message `MatchState` | Host → all | Phase, mode, time left, winner, round, arena scale, countdown, sudden death, and each ship's ID, score and name; Planned: the match ID (decision O-15) |
| API-21 | Named message `KillFeed` | Host → all | Killer, victim, kind (Kill, ShipDown, Self, Crash), streak |
| API-22 | Named messages `ItemState`, `ItemSound` | Host → all | Pickups, missiles, beams and black holes on the map; a sound and its position |
| API-23 | Named messages `AstroClash.RematchReady`, `AstroClash.RematchCount` | Client → host; host → all | The READY vote; ready and total players |
| API-24 | RPCs `SetLookDirectionServerRpc`, `ShootServerRpc`, `ShootClientRpc`, `PilotThrustClientRpc`, `InitClientRpc` | Owner → host; host → all | Aim direction or target point; the host checks countdown, pilot state and ammo, then every peer applies the recoil from a `PlayerSnapshot` |
| API-25 | RPCs of `ShipArcDash` | Owner → host; host → all | Dash request, dash start and end, knockback; the host checks stamina, countdown and pilot state |
| API-26 | RPC `TryConsumePowerUpServerRpc` | Owner → host | Use the held power-up |
| API-27 | NetworkVariables | Server → all (name and skin: owner) | `CurrentHealth`, `HasShield`, `IsPilot`, `Ammo`, `heldPowerUp`, `botId`, `playerName`, `skinIndex` |
| API-28 | Unity Lobby data keys | Members ↔ Lobby service | `PlayerName`, `Map`, `Mode`, `Time`, `Bots`, `BotLevel` (public); `StartedGame`, holding the Relay join code (members only) |
| API-29 | RPCs `SyncPlayerSnapshotClientRpc`, `PlayDeathEffectsClientRpc` | Host → all | The authoritative position and velocity after an outside hit; death effects |
| API-30 | Named messages `AstroClash.LanHello`, `AstroClash.LanRoster` | Client → host; host → all | Pilot name; LAN room roster, bots and match summary |
| API-31 | UDP text messages on port 47777 (`LanDiscovery`) | Phone ↔ local network | Finding LAN rooms before a session exists, outside NGO |

`PlayerSnapshot` is `{ Vector2 position; Vector2 velocity }`, the authoritative state sent with every velocity-changing event (chapter 4, section 4.2). A `ServerRpc` is accepted only from the client that owns the ship, and everything that affects a match result is written by the server; only the cosmetic name and skin are written by the owner.

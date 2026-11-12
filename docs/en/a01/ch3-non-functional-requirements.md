# Chapter 3 — Non-Functional Requirements and Mobile Constraints

> A01 specification, criterion 1.3 (10 points). Written with `/a01-chapter 3` on 2026-11-03 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`) and the project settings in the working copy of that day.
> IDs come from the master tables in `outline.md`. NFR-01–NFR-19 keep their numbers; NFR-20–NFR-22 are new in this chapter and were added to Table 4.1 of the outline in the same change. Test devices DEV-01–DEV-05 come from `docs/en/a01/test-devices.md` (tasks COL-06, COL-10).
> Baselines measured on today's build (task COL-09) and the data types each Unity service sends (task COL-11) are `TODO(team)`; the thresholds do not wait for them.
> **A02 is accepted against this chapter as well as chapter 2.** A threshold changed after submission is a design change and goes into the decision log with its reason.

This chapter answers the question chapter 2 leaves open: *how well must Astro Clash do what it does, on a phone, and how will that be measured?*

**How to read a requirement.** Every NFR has five parts: a *metric* (what is counted), a *threshold* (the pass value), a *source* (the outside standard or the reason behind the number), a *method* (tool and procedure, section 3.3), and the *FRs* it constrains. A threshold that comes from an outside standard cites it; one that the team set says why.

---

## 3.1 Mobile Constraints

The lecture lists the characteristics that make a mobile app different from a desktop or web app (CO3043 Chapter 1, "Characteristics of mobile apps"). Table 3.1 takes each one, says what it means for a real-time multiplayer game, and names the NFRs it produced. A requirement in this chapter that cannot be traced back to a row of this table, or to a standard in section 3.2, would be generic; there is none.

**Table 3.1 — Mobile constraints and the requirements they produce**

| Constraint (lecture) | What it means for Astro Clash | Requirements |
| --- | --- | --- |
| Short, interrupted sessions | Sessions are often in a break (48.6% of respondents) and 45.7% last under 15 minutes (chapter 1, Table 1.8), so the game must start fast and a match of at most two minutes must fit a break and be easy to repeat. A phone call or a notification can send the app to the background at any moment. | NFR-02, NFR-22; FR-10 (Quick Match 30–120 s) |
| Unstable, data-limited networks | Mobile data and campus Wi-Fi drop, add delay and cost money. A PvP match must stay playable at normal delay, show a lost connection quickly, keep working with no network at all in Offline vs Bot, and use little data. | NFR-04, NFR-05, NFR-12, NFR-13, NFR-14 |
| Battery and heat | A 60 FPS game keeps the GPU busy; a hot phone throttles and the frame rate drops. The game must cap its frame rate and let the player lower it. | NFR-01, NFR-10 |
| Hardware range | Android phones range from 3 GB to 12 GB of RAM and from 60 Hz to 120 Hz screens; the game must run well on a mid-range phone, not only on the team's. | NFR-01, NFR-03, NFR-17, section 3.3 |
| OS versions and store rules | Old Android versions are still in use, while Google Play requires every new app and update to target a recent API level. | NFR-08, NFR-19 |
| Many screen sizes and notches | Phones are 16:9 to 21:9 with notches and rounded corners; tablets are 4:3. Touch controls must not fall under a notch or off the screen. | NFR-11, NFR-09 |
| Touch input, no keyboard | Every action is a thumb on glass: targets must be large enough, the layout mirrorable for left-handed players, and a shot must appear without a felt delay. | NFR-09, NFR-18 |
| Security and privacy pillar | "A beautiful UI with a data leak still fails" (lecture, three pillars of app quality). Permissions must be few and explained; personal data kept to the minimum. | NFR-06, NFR-07, NFR-16, NFR-19 |
| Diverse users | Players read English or Vietnamese, some are colour-blind, some are sensitive to flashing light. | NFR-09, NFR-15, NFR-21 |

---

## 3.2 Non-Functional Requirements

Table 3.2 is the full list, grouped by category. "Source" names the outside standard where one sets the bar; otherwise it gives the team's reason. Section 3.3 gives the reference devices and Table 7.2 the test method of each requirement.

**Table 3.2 — Non-functional requirements** (the master list; chapters 4–7 use the same IDs)

| ID | Category | Requirement: metric and threshold | Source of the threshold | FR |
| --- | --- | --- | --- | --- |
| NFR-01 | Performance | With 8 ships (players and bots) in a 2-minute match, average ≥ 55 FPS and 1% low ≥ 30 FPS on a mid-range Android phone (4 GB RAM) at the 60 FPS cap; frame budget 16.6 ms | 60 FPS is the default cap (FR-28); 30 FPS is the lowest rate at which aiming with a joystick still feels continuous; 8 ships is the code's limit (decision O-3) | FR-12–FR-17, FR-21, FR-23 |
| NFR-02 | Performance | Cold start: time to initial display (TTID) < 5 s, and the title screen accepts a tap ≤ 4 s after the icon is tapped; median of 5 runs | Android vitals counts a cold start of 5 s or more as excessive | All |
| NFR-03 | Performance (size) | Installed APK ≤ 150 MB (ARM64) | Below the 200 MB base-module limit of Google Play; a smaller download suits data-limited players | All |
| NFR-04 | Network | The match stays playable at round-trip time ≤ 150 ms with 2% packet loss: p95 of the distance between where a client draws a remote ship and where the host has it ≤ 0.5 ship lengths; a client shows the connection-lost panel ≤ 5 s after the link to the host dies | The test condition is a team choice, set worse than the team's own Wi-Fi so that play is proven on a weak network; 0.5 ship lengths keeps a correction smaller than the ship itself, so a hit still lands where it was seen; 5 s matches FR-24 | FR-05–FR-11, FR-19, FR-24 |
| NFR-05 | Offline | In airplane mode, Offline vs Bot starts, plays and finishes a match with no network request and no error message | The lecture's offline column for games; the product promise "works with no network" (chapter 1) | FR-04, FR-21, FR-22 |
| NFR-06 | Security | No secret in the app or the repository; every backend call over HTTPS (TLS 1.2+); Online traffic through Relay encrypted (DTLS); the session token kept only in app-private storage and never written to a log | OWASP MASVS v2.1: MASVS-STORAGE-1, MASVS-STORAGE-2, MASVS-NETWORK-1 | FR-03, FR-07–FR-11, FR-25–FR-27, FR-30, FR-33 |
| NFR-07 | Permissions | Android declares only normal (install-time) permissions: INTERNET, VIBRATE and the network-state permission Unity adds; no runtime (dangerous) permission. iOS asks only for Local Network, and only when LAN is first used | Android permission model (normal vs dangerous); MASVS-PLATFORM; the lecture's "transparent permissions" | FR-05, FR-06, FR-28 |
| NFR-08 | Platform | Android: minimum 8.0 (API 26), target Android 16 (API 36), ARM64. iOS (Could): minimum iOS 15.0. Landscape only | Google Play requires API 36 for new apps and updates since 2026-08-31; API 26 is decision O-9 | All |
| NFR-09 | Accessibility | Touch targets ≥ 48 dp; text contrast ≥ 4.5:1; icons, HUD, joysticks and button borders ≥ 3:1 against their background; the 6 ship tints, with the pilot name on every ship, stay distinguishable under deuteranopia and protanopia | WCAG 2.2 SC 1.4.3 and SC 1.4.11; Material Design 3 touch target size | SCR-01–SCR-19; FR-12, FR-28 |
| NFR-10 | Battery | ≤ 8% of the battery per 15 minutes of play at the 60 FPS cap, brightness fixed at 50%; a 30 FPS option exists | The team's target: a full charge must last more than 3 hours of play, longer than a typical session day | FR-12–FR-17, FR-28 |
| NFR-11 | Screens | Every screen usable from 16:9 to 21:9 phones and 4:3 tablets, with every control inside the safe area (notch, rounded corners) and no clipped text | The aspect ratios of the test devices (section 3.3) and of tablets | SCR-01–SCR-19 |
| NFR-12 | Network data | Online play uses ≤ 3 MB per client for a 2-minute Quick Match with 8 ships | The team's target: a full Quick Match costs less than 1% of a 300 MB daily mobile-data plan | FR-07–FR-11 |
| NFR-13 | Responsiveness | Backend calls p95 ≤ 800 ms, time out after 10 s, never block a menu or a match; every wait shows a loading state within 100 ms | 100 ms is the limit for a reaction to feel instant and 1 s the limit before the user's flow of thought breaks (Nielsen); p95 ≤ 800 ms keeps 19 calls in 20 under that 1 s with room for the loading state; the timeout keeps a dead network from freezing a menu | FR-03, FR-25–FR-27, FR-30, FR-33 |
| NFR-14 | Offline-first sync | A match finished offline is uploaded ≤ 30 s after the network returns; a retried upload never creates a duplicate row | Offline-first design (chapter 5); a duplicate would corrupt history and leaderboard | FR-25 |
| NFR-15 | Localisation | 100% of menu, HUD and dialog text available in English and Vietnamese; switching takes effect without a restart | The target players are Vietnamese students (chapter 1) | FR-18, FR-28, FR-29 |
| NFR-16 | Privacy | Only the pilot name, anonymous IDs, the chosen skin and match statistics are stored off the device; no real name, contacts, location or advertising ID, and no email address unless the player chooses to link one (FR-30, Could, opt-in) | MASVS-PRIVACY-1 (data minimisation) | FR-01–FR-03, FR-25–FR-27, FR-30, FR-33 |
| NFR-17 | Reliability | 10 matches in a row with no crash or ANR, and memory growth ≤ 50 MB from match 1 to match 10; release target below the Android vitals bad-behaviour thresholds (user-perceived crash rate 1.09%, ANR rate 0.47%) | Android vitals core quality thresholds; 50 MB over 10 matches (5 MB per match) is above the few megabytes the heap varies between matches, and below what a scene or texture set that is never released adds in one match, so it separates a leak from noise | All |
| NFR-18 | Input latency | Touch to visible shot ≤ 100 ms on the host; ≤ RTT + 100 ms on a client | 100 ms instant-response limit; the host-authoritative model (chapter 4) adds one round trip for clients | FR-12–FR-14 |
| NFR-19 | Store compliance | Every data type that leaves the device (Unity Authentication, Lobby and Relay; the backend) appears in the Google Play Data safety table of section 3.5.2 (Table 3.6) with its purpose, and nothing outside that table leaves the device | Google Play Data safety section (required for every app on Google Play) | FR-03, FR-05–FR-11, FR-25–FR-27, FR-30, FR-33 |
| NFR-20 | Maintainability | 100% of the balance values (marked † in chapter 2) are read from ScriptableObjects, not constants in scripts; every acceptance criterion marked "unit test" has a passing EditMode test in the Unity Test Runner | Decision O-6 and the project rule that balance numbers live in ScriptableObjects; ISO/IEC 25010 modifiability and testability | FR-12, FR-13, FR-15, FR-16, FR-21, FR-22, FR-31, FR-32 |
| NFR-21 | Safety | No effect flashes more than 3 times in any 1-second period over more than a quarter of the screen (explosions, Shockwave, Black Hole, damage flash) | WCAG 2.2 SC 2.3.1 Three Flashes or Below Threshold (photosensitive seizures) | FR-12, FR-14 |
| NFR-22 | Interruptions | When the app goes to the background (call, notification, app switch): a client back within 3 s stays in the match; after longer it sees the connection-lost panel on return and reaches the lobby without a crash; when the host is in the background for more than 5 s, every client sees the connection-lost panel ≤ 5 s later. Offline vs Bot pauses and resumes where it was | Short, interrupted sessions (Table 3.1); the 5 s limit of NFR-04 | FR-04, FR-20, FR-24 |

---

## 3.3 Test Devices and Measurement Methods

### 3.3.1 Reference devices

Measurements use the reference devices of Table 3.3; chapter 2 (test condition T-1) refers to this section. A threshold "on a mid-range Android phone" is measured on DEV-03; the others show the range above and below it.

**Table 3.3 — Reference devices** (specifications from the makers' published data; the OS version is read on the phone on the day of the test)

| ID | Device | OS | Chip, RAM | Screen | Role in testing |
| --- | --- | --- | --- | --- | --- |
| DEV-01 | Apple iPhone 17 (2025) | iOS 26 | Apple A19, 8 GB | 6.3", 2622 × 1206, up to 120 Hz | iOS checks (iOS is Could); 240 FPS slow-motion camera for NFR-18 |
| DEV-02 | Samsung Galaxy S23+ (2023) | Android 13 at launch, updated to Android 16 (One UI 8) | Snapdragon 8 Gen 2 for Galaxy, 8 GB | 6.6", 2340 × 1080, 48–120 Hz | High-end Android; LAN and Online host |
| DEV-03 | `TODO(team)`: an Android phone with about 4 GB of RAM (task COL-06) | TODO(team) | TODO(team) | TODO(team) | **Mid-range reference** for NFR-01, NFR-02, NFR-10, NFR-17 |
| DEV-04 | `TODO(team)`: a second iPhone (task COL-06) | TODO(team) | TODO(team) | TODO(team) | Second iOS device for iOS LAN/Online tests |
| DEV-05 | Android Emulator (Android Studio), x86_64 image | Android 8.0 (API 26) | 2 GB (emulator setting) | 1920 × 1080 | Oldest supported Android: install and launch only (NFR-08); never used for FPS or battery |

If DEV-03 turns out to have more than 6 GB of RAM, the team borrows a 4 GB phone or states in this section that NFR-01 was measured on a stronger device.

## 3.4 Permissions

Astro Clash needs no permission that Android shows to the player: every permission it declares is a *normal* permission, granted at install. Table 3.4 lists each one, why it is needed and when it takes effect. The game asks for no camera, microphone, location, contacts, storage or notification permission.

**Table 3.4 — Permissions** (NFR-07)

| Platform | Permission | Type | Why it is needed | When it is requested or used |
| --- | --- | --- | --- | --- |
| Android | `INTERNET` | Normal, install time | Online rooms (Lobby, Relay), backend sync, and LAN sockets | Granted at install; the player is never asked. Forced on in Player Settings |
| Android | `ACCESS_NETWORK_STATE` | Normal, install time | Checking whether a network is available before going online | Granted at install; added by Unity when the build uses it (`TODO(team)`: confirm in the merged manifest of the A02 build, task COL-10) |
| Android | `VIBRATE` | Normal, install time | Short vibrations on hit, kill and dash (FR-28, can be turned off) | Granted at install; added by Unity because the code calls `Handheld.Vibrate` as a fallback |
| iOS | Local Network (`NSLocalNetworkUsageDescription`) | User prompt | Finding and joining a host on the same Wi-Fi (LAN, FR-05, FR-06) | Shown by iOS the first time the player opens LAN PLAY (the room finder sends its first probe) or hosts a LAN room, not at launch; the text "Astro Clash uses the local network for multiplayer games" is set by the post-build script. If the player refuses, LAN shows an error and Practice and Online still work |

**Why so few.** The lecture asks for *transparent* permissions: each one explained and requested only when needed. A game that asks for nothing at install and explains its one iOS prompt at the moment of use meets that bar, and also keeps the Data safety table of section 3.5.2 short.

---

## 3.5 Security and Privacy

### 3.5.1 Threats and controls

Astro Clash holds no payment data and no real identity, so the risks are small but real: a leaked backend key would let anyone rewrite the leaderboard, a token in a log could be read by another app with log access on old Android versions, and a modified client could try to cheat. Table 3.5 maps the controls to the categories of OWASP MASVS v2.1. The game targets the baseline profile (MAS-L1); resilience against reverse engineering (MASVS-RESILIENCE) is out of scope because the game has nothing a cheater gains outside a friendly match.

**Table 3.5 — Security controls mapped to OWASP MASVS v2.1** (NFR-06, NFR-16)

| MASVS control | Requirement in Astro Clash | How it is met | Status |
| --- | --- | --- | --- |
| MASVS-STORAGE-1 (sensitive data stored securely) | The backend session token is stored only in app-private storage | Supabase session kept in the app's sandbox (the PlayerPrefs file is private to the app; other apps cannot read it on a phone that is not rooted); nothing on external storage. The token is not encrypted with the Android Keystore or the iOS Keychain, by choice: it belongs to an anonymous account with no personal data, the access token expires after one hour, and the player can revoke everything with FR-33, so the sandbox is the proportionate control (MASVS-STORAGE-1 asks for storage that fits the sensitivity of the data). Excluding it from backup is W-16 | Planned (FR-03) |
| MASVS-STORAGE-2 (no data leakage) | No token, player ID or key in release logs | Release builds log no identifiers; today `NetworkBootstrap` logs the Unity player ID at sign-in and must stop (section 7.3) | Partial |
| MASVS-CRYPTO-1 | No home-made cryptography | Encryption comes only from TLS (backend) and DTLS (Relay) | Met by design |
| MASVS-AUTH-1 | Each player can change only their own data | Anonymous sign-in; Row Level Security on every table so a user writes only rows with their own ID (chapter 5) | Planned (FR-03, FR-25) |
| MASVS-NETWORK-1 (all traffic secured) | Backend over HTTPS; Online traffic through Relay over DTLS | Supabase accepts HTTPS only; Relay set up with the DTLS endpoint (`isSecure`) | Backend Planned; Relay Partial (UDP today) |
| MASVS-PLATFORM-1 | Minimal platform interaction | No WebView, no exported component besides the launcher, no deep link | Met by design |
| MASVS-CODE-1, CODE-2 | Up-to-date platform and libraries | Target API 36 (NFR-08); Unity 6000.3 and current package versions | Met in Player Settings (minimum API 26, target API 36); the build is checked with `aapt dump badging` (Table 7.2) |
| MASVS-CODE-4 (input validation) | Everything typed or received is checked | Pilot name filtered to allowed characters (AC-01.2); room code and IP validated before use; the host validates every client input against the rules before applying it (host-authoritative, chapter 4) | Built |
| MASVS-PRIVACY-1 (data minimisation) | Only the data of NFR-16 leaves the device | Data model in chapter 5 | Planned (backend) |
| MASVS-PRIVACY-2, PRIVACY-3 | No tracking across apps; the player knows what is collected | No advertising or analytics SDK; Data safety table in section 3.5.2 | Met by design (Unity's engine diagnostics checked in W-13, section 7.3) |
| MASVS-PRIVACY-4 (user control over their data) | The player can delete what the backend stores about them | DELETE ONLINE DATA in Settings (FR-33, API-09) | Planned |

**Secrets.** The Supabase *anon* key is a publishable key, meant to be in the app: what protects the data is Row Level Security, not the key. The *service role* key, which bypasses Row Level Security, never enters the app or the repository; anything that needs more rights than a player, such as the leaderboard, is done inside the database (chapter 5), so the app never needs it. The Unity project ID in Project Settings is an identifier, not a secret.

**LAN traffic.** LAN matches run over plain UDP on the local network. They carry only game inputs, positions and pilot names, never a token, and the players are in the same room; encrypting them would add latency for no real gain. This is a stated decision, not an oversight. The same holds for the LAN room finder (API-31): a phone with LAN PLAY open sends an 18-byte probe to each of the 254 addresses of its /24 network every 2.5 s on UDP port 47777, and a hosting phone answers anyone who asks with the host's pilot name, player and bot counts and the match settings. Anyone on that Wi-Fi can therefore see that a room exists and who hosts it, which is the purpose of the finder; nothing else is exposed, and replies are parsed defensively (wrong prefix or too few fields are ignored). Unicast is used instead of broadcast because iOS allows broadcast only with a special Apple entitlement. The probes stop when the dialog closes or the phone enters a room, so they cost about 12 KB every 2.5 s only while the player is choosing a room, which does not affect NFR-10.

### 3.5.2 Google Play Data safety

Google Play requires every app to declare what data it collects and shares. Table 3.6 is the draft declaration that NFR-19 checks the build against. The rows for the app's own data come from the code and chapter 5. The rows for what Unity's SDKs send by themselves are confirmed against Unity's Data safety guidance and the network capture of NFR-06 in work item W-13 (section 7.3) before the store release.

**Table 3.6 — Google Play Data safety declaration (draft)**

| Data type (Google Play category) | What exactly | Sent to | Purpose | Optional? | Shared with a third party? |
| --- | --- | --- | --- | --- | --- |
| Personal info: Name | The pilot name (a nickname; a random `Player####` by default) | Unity Lobby (visible to players browsing or in the room), backend (profile) | App functionality | No, but any nickname is allowed | No (Unity and Supabase act as service providers) |
| Personal info: User IDs | Unity player ID (anonymous); backend user ID (anonymous) | Unity Authentication, backend | App functionality | No | No |
| App activity: Other actions | Match results: mode, score, kills, deaths, accuracy, favourite power-up | Backend | App functionality (history, leaderboard) | No | No |
| Device or other IDs | The installation ID Unity Authentication creates for anonymous sign-in; the IP address Lobby and Relay need to route packets | Unity | App functionality | No (only when Online is used; Practice and LAN send nothing to Unity after decision O-5) | No |
| App info and performance | None: Unity's hardware statistics and engine diagnostics are turned off in the Player Settings (W-13). If one cannot be turned off, this row lists it before release | — | — | — | — |

Declared for every row: data is **encrypted in transit** (once NFR-06 is met) and the player can **delete it**: DELETE ONLINE DATA in Settings removes the anonymous backend account, the profile and every uploaded result (FR-33, endpoint API-09 in chapter 5, decision O-14). The data Unity's services keep is deleted through Unity's own process, which the declaration links to. If the email link (FR-30, Could) is built, a row "Personal info: Email address" (optional, account management, deleted with the account) is added before release.

## 3.6 Offline and Network Behaviour

The three connection methods behave differently when the network is missing, poor or lost. Table 3.7 states the required behaviour for each case; the error panels are specified as screen states in chapter 6.

**Table 3.7 — Behaviour per connection method and network condition** (NFR-04, NFR-05, NFR-13, NFR-14, NFR-22)

| Condition | Offline vs Bot | LAN (same Wi-Fi) | Online (Lobby + Relay) | Backend (profile, history) |
| --- | --- | --- | --- | --- |
| No network at launch | Fully playable; no request, no error (NFR-05) | The room list stays at "Looking for rooms..."; a JOIN fails after 15 s with "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." (chapter 6, SCR-06) | ONLINE shows an offline state with a RETRY button; no endless spinner | Sign-in skipped; results queued locally |
| Weak network (RTT ≤ 150 ms, 2% loss) | Not affected | Playable (NFR-04) | Playable (NFR-04) | Calls may be slow; the loading state shows within 100 ms, timeout 10 s (NFR-13) |
| Weak network (RTT > 150 ms) | Not affected | Playable with visible delay; no guarantee | Playable with visible delay; no guarantee | As above |
| Connection lost during a match | Not affected | Clients see the connection-lost panel ≤ 5 s and return to the lobby after 6 s; the host continues with the remaining players | Same as LAN; the room is closed when the host leaves | Upload retried when the network returns (NFR-14) |
| Network returns | — | Players rejoin from the lobby | Players rejoin from the lobby or with Quick Join | Queued results uploaded ≤ 30 s, no duplicates (NFR-14) |
| App sent to the background | Match pauses; resumes where it was | Client back within 3 s stays; host away > 5 s ends the match for clients (NFR-22) | Same as LAN | No effect |

**Why 5 seconds.** Five seconds is ten missed 500 ms heartbeats: long enough to survive a short Wi-Fi hiccup, short enough not to leave the player at a frozen screen. Today the timeout is 30 s (section 7.3).

**Why 150 ms.** A client sees its own shot about one round trip late (NFR-18); above 150 ms players feel that their shots do not land where they aimed.

---

## 3.7 Meeting the Performance and Battery Targets

This section states how the design reaches NFR-01, NFR-10 and NFR-18.

- **Frame budget and battery.** The game caps its frame rate at 30, 60 or 120 FPS (FR-28); rendering fewer frames is the largest saving of battery and heat (NFR-10).
- **Fixed timestep.** Physics runs at 120 Hz regardless of the frame rate, so recoil and bullet travel are the same on every phone.
- **Network tick.** State is synchronised at 80 ticks per second; the tick rate is the first value to tune if NFR-12 fails.
- **Object pooling.** Effects come from a pool of up to 400 objects, which avoids garbage-collection pauses (NFR-01, NFR-17).
- **Sprites.** A Sprite Atlas is the first optimisation to try if NFR-01 fails on DEV-03 (section 7.3).

---

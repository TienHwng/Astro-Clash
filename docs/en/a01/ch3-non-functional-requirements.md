# Chapter 3 — Non-Functional Requirements and Mobile Constraints

> A01 specification, criterion 1.3 (10 points). Written with `/a01-chapter 3` on 2026-11-03 against the code on `feat/a01-outline` (based on `dev` at `f3f280d`) and the project settings in the working copy of that day.
> IDs come from the master tables in `outline.md`. NFR-01–NFR-19 keep their numbers; NFR-20–NFR-22 are new in this chapter and were added to Table 4.2 of the outline in the same change. Test devices DEV-01–DEV-05 come from `docs/en/a01/test-devices.md` (tasks COL-06, COL-10).
> Baselines measured on today's build (task COL-09) and the data types each Unity service sends (task COL-11) are `TODO(team)`; the thresholds do not wait for them.
> **A02 is accepted against this chapter as well as chapter 2.** A threshold changed after submission is a design change and goes into the decision log with its reason.

This chapter answers the question chapter 2 leaves open: *how well must Astro Clash do what it does, on a phone, and how will that be measured?* It starts from the constraints that make a phone different from a PC (3.1), states every non-functional requirement with a number and its source (3.2), says on which devices and with which tools each number is measured (3.3), checks that the set covers every quality characteristic of ISO/IEC 25010:2023 (3.4), and then details the four areas the rubric names: permissions (3.5), security and privacy (3.6), offline and network behaviour (3.7), and performance and battery (3.8). Section 3.9 lists where today's build does not yet meet a requirement; each gap is work committed before A02 (section 7.4).

**How to read a requirement.** Every NFR has five parts: a *metric* (what is counted), a *threshold* (the pass value), a *source* (the outside standard or the reason behind the number), a *method* (tool and procedure, section 3.3), and the *FRs* it constrains. A threshold that comes from an outside standard cites it; one that the team set says why.

---

## 3.1 Mobile Constraints

The lecture lists the characteristics that make a mobile app different from a desktop or web app (CO3043 Chapter 1, "Characteristics of mobile apps"). Table 3.1 takes each one, says what it means for a real-time multiplayer game, and names the NFRs it produced. A requirement in this chapter that cannot be traced back to a row of this table, or to a standard in section 3.2, would be generic; there is none.

**Table 3.1 — Mobile constraints and the requirements they produce**

| Constraint (lecture) | What it means for Astro Clash | Requirements |
| --- | --- | --- |
| Short, interrupted sessions | Players open the game in a break of 2–5 minutes, so the game must start fast and a match must fit the break. A phone call or a notification can send the app to the background at any moment. | NFR-02, NFR-22; FR-10 (Quick Match 30–120 s) |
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

Table 3.2 is the full list, grouped by category. "Source" names the outside standard where one sets the bar; otherwise it gives the team's reason. Section 3.3 gives the method and device for each, section 3.9 the status of today's build.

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
| NFR-19 | Store compliance | Every data type that leaves the device (Unity Authentication, Lobby and Relay; the backend) appears in the Google Play Data safety table of section 3.6 with its purpose, and nothing outside that table leaves the device | Google Play Data safety section (required for every app on Google Play) | FR-03, FR-05–FR-11, FR-25–FR-27, FR-30, FR-33 |
| NFR-20 | Maintainability | 100% of the balance values of section 2.8 (marked † in chapter 2) are read from ScriptableObjects, not constants in scripts; every acceptance criterion marked "unit test" has a passing EditMode test in the Unity Test Runner | Decision O-6 and the project rule that balance numbers live in ScriptableObjects; ISO/IEC 25010 modifiability and testability | FR-12, FR-13, FR-15, FR-16, FR-21, FR-22, FR-31, FR-32 |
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

### 3.3.2 How each requirement is measured

All measurements use the release build (ARM64, IL2CPP) unless the row says "development build". Each measured number is the median of the runs stated; a requirement passes when the median meets the threshold.

**Table 3.4 — Measurement method per requirement**

| ID | Tool | Procedure | Devices | Runs |
| --- | --- | --- | --- | --- |
| NFR-01 | Android GPU Inspector (frame profile) on the release build; Unity Profiler on a development build only to find the cause of a slow frame | 2-minute Quick Match, 1 human + 7 Normal bots on Astro Station; record frame times; average FPS = frames ÷ seconds, 1% low = FPS of the slowest 1% of frames | DEV-03, DEV-02 | 3 |
| NFR-02 | `adb shell am start -S -W com.astroclash.mobile/<launcher activity>` (TotalTime = TTID); 60 FPS screen recording for the title screen | Force-stop, launch, read TotalTime; count frames from the tap to the first frame where the title screen reacts to a tap | DEV-03, DEV-02 | 5 |
| NFR-03 | Unity build report; `adb shell pm path` + file size | Size of the installed APK | — | 1 |
| NFR-04 | Clumsy on a PC Wi-Fi hotspot (adds delay and loss); stopwatch from a 60 FPS screen recording | Online match through the hotspot with 75 ms added each way and 2% loss; for 2 minutes a development build logs, at every snapshot, the host's position of each ship and the position the client draws for it, and the p95 distance is computed; then switch the host to airplane mode and time until the client's panel shows | DEV-02 host, DEV-03 client | 3 |
| NFR-05 | Airplane mode; `adb logcat` filtered for network errors and Unity Services | Fresh launch in airplane mode → PRACTICE → finish a match | DEV-03, DEV-05 | 3 |
| NFR-06 | `gitleaks` on the repository; mitmproxy with the phone's proxy set; code review of logging | Scan the whole history; capture one session (sign-in, Online room, match upload) and check every request is TLS/DTLS; search logcat for tokens | DEV-02 | 1 |
| NFR-07 | `aapt dump permissions` on the APK; iOS `Info.plist` of the Xcode build | List declared permissions; on iOS, note when the Local Network prompt appears | DEV-02, DEV-01 | 1 |
| NFR-08 | `aapt dump badging` (`sdkVersion`, `targetSdkVersion`); install on DEV-05 | Read the values; install and start a Practice match on API 26 | DEV-05 | 1 |
| NFR-09 | WCAG 2.2 contrast formula and colour-blind simulation on the design tokens and mockups (`mockups/audit.mjs`); dp measured in the mockups at 360 dp width | Check every text/background and control/background pair; compute the smallest CIEDE2000 difference between any two ship tints under the Machado et al. (2009) deuteranopia and protanopia matrices (method of Table 6.36; the pass value is set with decision O-17) | Mockups (chapter 6) | 1 |
| NFR-10 | `adb shell dumpsys batterystats --reset`, then battery level before and after; iOS: Settings > Battery | 15 minutes of Practice at 60 FPS, brightness 50%, Wi-Fi on, no other app; repeat at 30 FPS | DEV-03, DEV-02 | 2 |
| NFR-11 | Unity Device Simulator presets (16:9, 19.5:9, 21:9, 4:3 iPad) and the real devices | Open every screen in every preset; look for clipped text and controls outside the safe area | DEV-01, DEV-02, simulator | 1 |
| NFR-12 | Android Settings > Network > Data usage per app (or `adb shell dumpsys netstats detail`) | Reset counters, play one 2-minute Online Quick Match with 8 ships, read the client's total | DEV-03 | 3 |
| NFR-13 | Request timing logged by the backend client (development build); screen recording | 50 calls per endpoint on Wi-Fi; compute p95; then cut the network and confirm the 10 s timeout and the error state | DEV-02 | 50 calls |
| NFR-14 | Airplane mode; backend table view | Finish 3 matches offline, turn the network on, time until the rows appear; force a retry (kill the app mid-upload) and count rows | DEV-02 | 3 |
| NFR-15 | String audit of the localisation table (`Loc.cs`) and a walk through every screen in Vietnamese | Every key has both languages; no English left on any screen | DEV-02 | 1 |
| NFR-16 | Data dictionary (chapter 5) compared with a mitmproxy capture | Every field sent matches the dictionary | DEV-02 | 1 |
| NFR-17 | `adb logcat` (crashes, "ANR in"); Unity Memory Profiler on a development build | 10 Practice matches in a row without restarting the app; memory snapshot after match 1 and match 10 | DEV-03 | 1 |
| NFR-18 | 240 FPS slow-motion video by DEV-01 | Film the screen and the thumb; count frames from the touch to the first frame of the bullet; repeat on a client at known RTT | DEV-02 host, DEV-03 client | 10 shots |
| NFR-19 | Unity's Data safety pages for Authentication, Lobby and Relay; the capture of NFR-06 | Compare every data type seen with the table of section 3.6 | — | 1 |
| NFR-20 | Code review against section 2.8; Unity Test Runner (EditMode) | Search the bot, match and dash scripts for literal balance numbers; run all tests | — | 1 |
| NFR-21 | 60 FPS screen recording; frame-by-frame review | Trigger each effect listed in the row; count luminance flashes per second over a quarter of the screen | DEV-02 | 1 per effect |
| NFR-22 | Stopwatch; screen recording | In an Online match, pull down the notification shade for 2 s on a client; then switch it away for 10 s; then do the same on the host | DEV-02, DEV-03 | 3 |

### 3.3.3 Baseline of today's build

The thresholds above are targets for A02. To show how far the build is from them, the team measures today's build once with the same methods (task COL-09) and records the result here; A02 repeats the measurements on the final build.

**Table 3.5 — Baseline measurements** (`TODO(team)`: task COL-09, Huy, on DEV-02 and DEV-03)

| ID | Threshold | Today's build | Device | Date |
| --- | --- | --- | --- | --- |
| NFR-01 | ≥ 55 FPS average, ≥ 30 FPS 1% low | TODO(team) | DEV-03 | |
| NFR-02 | TTID < 5 s; title usable ≤ 4 s | TODO(team) | DEV-03 | |
| NFR-03 | APK ≤ 150 MB | TODO(team) | — | |
| NFR-04 | Panel ≤ 5 s after the host drops | Expected ~30 s until the transport timeout changes (section 3.9) | DEV-02, DEV-03 | |
| NFR-10 | ≤ 8% per 15 min | TODO(team) | DEV-03 | |
| NFR-12 | ≤ 3 MB per client per 2-min match | TODO(team) | DEV-03 | |
| NFR-18 | ≤ 100 ms on the host | TODO(team) | DEV-02 | |

---

## 3.4 Coverage of ISO/IEC 25010:2023

ISO/IEC 25010:2023 describes product quality with nine characteristics. Table 3.6 shows that each is covered by at least one requirement, or says why it is covered elsewhere.

**Table 3.6 — Product quality characteristics and the requirements that cover them**

| Characteristic (ISO/IEC 25010:2023) | Sub-characteristics that matter here | Requirements |
| --- | --- | --- |
| Functional suitability | Completeness, correctness, appropriateness | FR-01–FR-33 and their acceptance criteria (chapter 2) |
| Performance efficiency | Time behaviour, resource utilisation, capacity | NFR-01, NFR-02, NFR-03, NFR-10, NFR-12, NFR-13, NFR-18 |
| Compatibility | Co-existence (other apps, calls, notifications), interoperability (Android and iOS in one room) | NFR-08, NFR-22; FR-05–FR-09 run across platforms |
| Interaction capability | Learnability, operability, user error protection, inclusivity, self-descriptiveness | NFR-09, NFR-11, NFR-15; FR-29 (tutorial); chapter 6 states and accessibility |
| Reliability | Faultlessness, availability, fault tolerance, recoverability | NFR-04, NFR-05, NFR-14, NFR-17, NFR-22 |
| Security | Confidentiality, integrity, authenticity, accountability | NFR-06, NFR-16, NFR-19; host-authoritative validation of inputs (chapter 4) |
| Maintainability | Modularity, modifiability, testability | NFR-20; layered architecture (chapter 4) |
| Flexibility | Adaptability, installability, scalability | NFR-08, NFR-11; NFR-03 (download size) |
| Safety | Risk identification, fail safe, hazard warning | NFR-21 (photosensitive flashing); NFR-10 limits heat through the frame-rate cap |

---

## 3.5 Permissions

Astro Clash needs no permission that Android shows to the player: every permission it declares is a *normal* permission, granted at install. Table 3.7 lists each one, why it is needed and when it takes effect. The game asks for no camera, microphone, location, contacts, storage or notification permission.

**Table 3.7 — Permissions** (NFR-07)

| Platform | Permission | Type | Why it is needed | When it is requested or used |
| --- | --- | --- | --- | --- |
| Android | `INTERNET` | Normal, install time | Online rooms (Lobby, Relay), backend sync, and LAN sockets | Granted at install; the player is never asked. Forced on in Player Settings |
| Android | `ACCESS_NETWORK_STATE` | Normal, install time | Checking whether a network is available before going online | Granted at install; added by Unity when the build uses it (`TODO(team)`: confirm in the merged manifest of the A02 build, task COL-10) |
| Android | `VIBRATE` | Normal, install time | Short vibrations on hit, kill and dash (FR-28, can be turned off) | Granted at install; added by Unity because the code calls `Handheld.Vibrate` as a fallback |
| iOS | Local Network (`NSLocalNetworkUsageDescription`) | User prompt | Finding and joining a host on the same Wi-Fi (LAN, FR-05, FR-06) | Shown by iOS the first time the player opens LAN PLAY (the room finder sends its first probe) or hosts a LAN room, not at launch; the text "Astro Clash uses the local network for multiplayer games" is set by the post-build script. If the player refuses, LAN shows an error and Practice and Online still work |

**Why so few.** The lecture asks for *transparent* permissions: each one explained and requested only when needed. A game that asks for nothing at install and explains its one iOS prompt at the moment of use meets that bar, and also keeps the Data safety table of section 3.6 short.

---

## 3.6 Security and Privacy

### 3.6.1 Threats and controls

Astro Clash holds no payment data and no real identity, so the risks are small but real: a leaked backend key would let anyone rewrite the leaderboard, a token in a log could be read by another app with log access on old Android versions, and a modified client could try to cheat. Table 3.8 maps the controls to the categories of OWASP MASVS v2.1. The game targets the baseline profile (MAS-L1); resilience against reverse engineering (MASVS-RESILIENCE) is out of scope because the game has nothing a cheater gains outside a friendly match.

**Table 3.8 — Security controls mapped to OWASP MASVS v2.1** (NFR-06, NFR-16)

| MASVS control | Requirement in Astro Clash | How it is met | Status |
| --- | --- | --- | --- |
| MASVS-STORAGE-1 (sensitive data stored securely) | The backend session token is stored only in app-private storage | Supabase session kept in the app's sandbox (the PlayerPrefs file is private to the app; other apps cannot read it on a phone that is not rooted); nothing on external storage. The token is not encrypted with the Android Keystore or the iOS Keychain, by choice: it belongs to an anonymous account with no personal data, the access token expires after one hour, and the player can revoke everything with FR-33, so the sandbox is the proportionate control (MASVS-STORAGE-1 asks for storage that fits the sensitivity of the data). Excluding it from backup is W-16 | Planned (FR-03) |
| MASVS-STORAGE-2 (no data leakage) | No token, player ID or key in release logs | Release builds log no identifiers; today `NetworkBootstrap` logs the Unity player ID at sign-in and must stop (section 3.9) | Partial |
| MASVS-CRYPTO-1 | No home-made cryptography | Encryption comes only from TLS (backend) and DTLS (Relay) | Met by design |
| MASVS-AUTH-1 | Each player can change only their own data | Anonymous sign-in; Row Level Security on every table so a user writes only rows with their own ID (chapter 5) | Planned (FR-03, FR-25) |
| MASVS-NETWORK-1 (all traffic secured) | Backend over HTTPS; Online traffic through Relay over DTLS | Supabase accepts HTTPS only; Relay set up with the DTLS endpoint (`isSecure`) | Backend Planned; Relay Partial (UDP today) |
| MASVS-PLATFORM-1 | Minimal platform interaction | No WebView, no exported component besides the launcher, no deep link | Met by design |
| MASVS-CODE-1, CODE-2 | Up-to-date platform and libraries | Target API 36 (NFR-08); Unity 6000.3 and current package versions | Met in Player Settings (minimum API 26, target API 36); the build is checked with `aapt dump badging` (Table 3.4) |
| MASVS-CODE-4 (input validation) | Everything typed or received is checked | Pilot name filtered to allowed characters (AC-01.2); room code and IP validated before use; the host validates every client input against the rules before applying it (host-authoritative, chapter 4) | Built |
| MASVS-PRIVACY-1 (data minimisation) | Only the data of NFR-16 leaves the device | Data dictionary in chapter 5; Table 3.9 | Planned (backend) |
| MASVS-PRIVACY-2, PRIVACY-3 | No tracking across apps; the player knows what is collected | No advertising or analytics SDK; Data safety table below | Met by design (check the Unity settings in 3.9) |
| MASVS-PRIVACY-4 (user control over their data) | The player can delete what the backend stores about them | DELETE ONLINE DATA in Settings (FR-33, API-09) | Planned |

**Secrets.** The Supabase *anon* key is a publishable key, meant to be in the app: what protects the data is Row Level Security, not the key. The *service role* key, which bypasses Row Level Security, never enters the app or the repository; anything that needs more rights than a player, such as the leaderboard, is done inside the database (chapter 5), so the app never needs it. The Unity project ID in Project Settings is an identifier, not a secret.

**LAN traffic.** LAN matches run over plain UDP on the local network. They carry only game inputs, positions and pilot names, never a token, and the players are in the same room; encrypting them would add latency for no real gain. This is a stated decision, not an oversight. The same holds for the LAN room finder (API-31): a phone with LAN PLAY open sends an 18-byte probe to each of the 254 addresses of its /24 network every 2.5 s on UDP port 47777, and a hosting phone answers anyone who asks with the host's pilot name, player and bot counts and the match settings. Anyone on that Wi-Fi can therefore see that a room exists and who hosts it, which is the purpose of the finder; nothing else is exposed, and replies are parsed defensively (wrong prefix or too few fields are ignored). Unicast is used instead of broadcast because iOS allows broadcast only with a special Apple entitlement. The probes stop when the dialog closes or the phone enters a room, so they cost about 12 KB every 2.5 s only while the player is choosing a room, which does not affect NFR-10.

### 3.6.2 Google Play Data safety

Google Play requires every app to declare what data it collects and shares. Table 3.9 is the draft declaration (NFR-19). The rows for the app's own data come from the code and chapter 5; the rows for the data Unity's SDKs collect by themselves must be copied from Unity's own Data safety pages (task COL-11) before submission.

**Table 3.9 — Google Play Data safety declaration (draft)**

| Data type (Google Play category) | What exactly | Sent to | Purpose | Optional? | Shared with a third party? |
| --- | --- | --- | --- | --- | --- |
| Personal info: Name | The pilot name (a nickname; a random `Player####` by default) | Unity Lobby (visible to players browsing or in the room), backend (profile) | App functionality | No, but any nickname is allowed | No (Unity and Supabase act as service providers) |
| Personal info: User IDs | Unity player ID (anonymous); backend user ID (anonymous) | Unity Authentication, backend | App functionality | No | No |
| App activity: Other actions | Match results: mode, score, kills, deaths, accuracy, favourite power-up | Backend | App functionality (history, leaderboard) | No | No |
| App info and performance | `TODO(team)`: crash logs, diagnostics or hardware statistics the Unity engine sends (see 3.9: "HW statistics" and engine diagnostics are on in the project settings) | Unity | `TODO(team)` (task COL-11) | | |
| Device or other IDs; approximate location from IP | `TODO(team)`: whatever Unity Authentication and Relay record (installation ID, IP address), from Unity's Data safety pages | Unity | `TODO(team)` (task COL-11) | | |

Declared for every row: data is **encrypted in transit** (once NFR-06 is met) and the player can **delete it**: DELETE ONLINE DATA in Settings removes the anonymous backend account, the profile and every uploaded result (FR-33, endpoint API-09 in chapter 5, decision O-14). The data Unity's services keep is deleted through Unity's own process, which the declaration links to (task COL-11). If the email link (FR-30, Could) is built, a row "Personal info: Email address" (optional, account management, deleted with the account) is added before release.

---

## 3.7 Offline and Network Behaviour

The three connection methods behave differently when the network is missing, poor or lost. Table 3.10 states the required behaviour for each case; the error panels are specified as screen states in chapter 6.

**Table 3.10 — Behaviour per connection method and network condition** (NFR-04, NFR-05, NFR-13, NFR-14, NFR-22)

| Condition | Offline vs Bot | LAN (same Wi-Fi) | Online (Lobby + Relay) | Backend (profile, history) |
| --- | --- | --- | --- | --- |
| No network at launch | Fully playable; no request, no error (NFR-05) | The room list stays at "Looking for rooms..."; a JOIN fails after 15 s with "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi." (chapter 6, SCR-06) | ONLINE shows an offline state with a RETRY button; no endless spinner | Sign-in skipped; results queued locally |
| Weak network (RTT ≤ 150 ms, 2% loss) | Not affected | Playable (NFR-04) | Playable (NFR-04) | Calls may be slow; the loading state shows within 100 ms, timeout 10 s (NFR-13) |
| Weak network (RTT > 150 ms) | Not affected | Playable with visible delay; no guarantee | Playable with visible delay; no guarantee | As above |
| Connection lost during a match | Not affected | Clients see the connection-lost panel ≤ 5 s and return to the lobby after 6 s; the host continues with the remaining players | Same as LAN; the room is closed when the host leaves | Upload retried when the network returns (NFR-14) |
| Network returns | — | Players rejoin from the lobby | Players rejoin from the lobby or with Quick Join | Queued results uploaded ≤ 30 s, no duplicates (NFR-14) |
| App sent to the background | Match pauses; resumes where it was | Client back within 3 s stays; host away > 5 s ends the match for clients (NFR-22) | Same as LAN | No effect |

**Why 5 seconds.** Unity Transport sends a heartbeat every 500 ms; a link is declared dead when nothing arrives for the disconnect timeout. Five seconds is ten missed heartbeats: long enough that a short Wi-Fi hiccup does not end a match, short enough that a player is not left staring at a frozen screen. Today the timeout is 30 s in every scene (section 3.9).

**Why 150 ms.** The model is host-authoritative: a client's input travels to the host, the host simulates, and the result comes back, so a client sees its own shot about one round trip late (NFR-18 allows RTT + 100 ms). At 150 ms the delay is noticeable but fair for a casual party game; above it, players start to feel that their shots do not land where they aimed.

---

## 3.8 Meeting the Performance and Battery Targets

This section explains, in game-programming terms, how the design is meant to reach NFR-01, NFR-10 and NFR-18; the measurements of section 3.3 check whether it does.

- **Frame budget.** At 60 FPS each frame has 16.6 ms for input, game logic, physics, rendering and the network. The game caps the frame rate itself (`Application.targetFrameRate`, with vSync off) at the value chosen in Settings: 30, 60 or 120 FPS (FR-28). Rendering fewer frames than the screen can show is the largest single saving of battery and heat (NFR-10); the 30 FPS option exists for weak or hot phones.
- **Fixed timestep.** Physics runs at a fixed 120 Hz step (Time settings), independent of the frame rate, so recoil, dash distance and bullet travel are the same at 30 and at 120 FPS, and the host and every client agree on them. The cost is up to four physics steps per frame at 30 FPS, which is why the frame-rate cap and the physics rate are measured together in NFR-01.
- **Network tick.** Netcode for GameObjects synchronises state at 80 ticks per second in the game scenes. A higher tick rate shortens the delay of NFR-18 but raises the data of NFR-12; both are measured, and the tick rate is the first value to tune if NFR-12 fails.
- **Object pooling.** Visual effects (sparks, explosions) are taken from a pool of up to 400 objects instead of being created and destroyed, which avoids garbage-collection pauses that show up as 1% low frames (NFR-01) and as memory growth across matches (NFR-17). If the Profiler shows bullet spawning as a cost, bullets are the next candidate for a pool.
- **Sprites and draw calls.** Pixel-art sprites are small; packing them into a Sprite Atlas lets the renderer batch them into few draw calls. No Sprite Atlas exists yet; section 3.9 lists it as the optimisation to try first if NFR-01 fails on DEV-03.

---

## 3.9 Gaps Between Today's Build and These Requirements

Each row below is a place where the code or the project settings do not yet meet a requirement of this chapter. Each one is work the team commits to before A02 and is listed in section 7.4; Must requirements of chapter 2 that depend on it stay Partial until it is done.

**Table 3.11 — Gaps to close before A02**

| ID | Gap found on 2026-11-03 | Change before A02 | Effort |
| --- | --- | --- | --- |
| NFR-04, FR-24 | Unity Transport disconnect timeout is 30 000 ms in every scene, so a silent drop shows the connection-lost panel after about 30 s, not 5 s (decision O-12) | Set the timeout to 5 000 ms on the `UnityTransport` component of each scene (or from code before connecting) | Small |
| NFR-05, FR-04 | `NetworkBootstrap` initialises Unity Services and signs in at launch, so the app makes network requests even when the player only wants Practice (decision O-5) | Start Unity Services only when the player opens the online lobby | Small |
| NFR-06 | Online traffic through Relay uses plain UDP; the transport is set up without the secure (DTLS) option | Request the DTLS endpoint and pass `isSecure: true` to the Relay server data, on host and client | Small |
| NFR-06 | `NetworkBootstrap` writes the Unity player ID to the log at sign-in | Remove the log line, or keep it in development builds only | Small |
| NFR-19 | Player Settings send hardware statistics to Unity (`submitAnalytics` on) and engine diagnostics are enabled; neither is declared yet | Task COL-11: check what each sends; turn it off where the licence allows, otherwise declare it in Table 3.9 | Small |
| NFR-20 | Bot, match-rule and dash numbers are constants in scripts; no EditMode test exists | Move the values to `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` (decision O-6); add the EditMode tests named in chapter 2 (T-6) | Medium |
| NFR-22 | The code has no handling for the app going to the background; on a host this freezes every client until the timeout | Check that Offline vs Bot resumes where it was, match timer included, and add `OnApplicationPause` handling if it does not; rely on the 5 s timeout for LAN and Online and test the return path | Small |
| NFR-01 | No Sprite Atlas | Pack the game sprites into atlases if DEV-03 misses NFR-01 | Small |
| NFR-13, NFR-14, NFR-16 | No backend client yet (FR-03, FR-25–FR-27 are Planned) | Built with the backend in A02; thresholds apply from then | Large (counted under FR-25) |

---

## Rubric Check

**Table 3.12 — Coverage of the Excellent band of criterion 1.3**

| Excellent phrase (rubric 1.3) | Where this chapter meets it | Status |
| --- | --- | --- |
| Measurable NFRs | 3.2 Table 3.2: 22 NFRs, each with a metric, a numeric threshold and its source; 3.3 Table 3.4: tool, procedure, device and number of runs for each; 3.4 coverage of the nine ISO/IEC 25010:2023 characteristics | Met; baselines in Table 3.5 are `TODO(team)` (COL-09) |
| Response time | NFR-02 (cold start, Android vitals), NFR-13 (backend p95, 100 ms loading feedback), NFR-18 (touch to shot) | Met |
| Offline behavior | NFR-05, NFR-14, NFR-22; 3.7 Table 3.10 per connection method and network condition | Met |
| Security | NFR-06, NFR-16; 3.6 Table 3.8 mapped to OWASP MASVS v2.1; secrets and LAN decisions explained | Met |
| Permissions | NFR-07; 3.5 Table 3.7 with type, reason and when each is requested | Met; `ACCESS_NETWORK_STATE` to confirm in the merged manifest |
| Platform/OS versions | NFR-08 (API 26 minimum, API 36 target, iOS 15), NFR-11; reference devices in Table 3.3 | Met; DEV-03 and DEV-04 models `TODO(team)` (COL-06) |
| Battery/network | NFR-10, NFR-12, NFR-04; 3.8 explains the frame cap, fixed timestep and tick rate behind them | Met |
| Mobile constraints (criterion name) | 3.1 Table 3.1 traces every NFR to a lecture constraint | Met |

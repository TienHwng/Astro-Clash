# Chapter 7 — Traceability and Document Quality

> A01 specification, criterion 1.7 (10 points). Written with `/a01-chapter 7` on 2026-11-04 after chapters 1–6, on branch `feat/a01-outline`.
> The LAN commit `60f1dfa` was found already merged into `dev` (PR #5, merge commit `e92f092`, 2026-11-04), so section 7.3 lists it as done; the decision log row was updated.
> The PDF built from `deliverables/a01/report/main.tex` is the assembled A01; no separate `A01-full.md` is kept, so that the report has one source.

This chapter shows that the specification holds together.

---

## 7.1 Traceability Matrix

### 7.1.1 The chain

Each requirement is traced along one chain, from where it came from to how A02 will check it:

*Finding (chapter 1)* → **FR** (chapter 2, Table 2.20) → **UC** (Tables 2.2–2.19) → **US-nn and AC-nn.y** (section 2.5) → **SCR** (chapter 6, Table 6.1) → **CMP** (chapter 4, Table 4.4) → **API** (chapter 5, Tables 5.4–5.6) → *test case TC-xx* (A02 test report, test condition T-6).

Every cell was checked against the table that owns that link, in both directions. An empty cell is a defect, fixed in its source chapter; a dash (—) means *not applicable*.

### 7.1.2 Functional requirements

**Table 7.1 — Requirement → use case → screen → component matrix** (number only in the ID columns: 05 under SCR means SCR-05; US-nn tells the story of FR-nn, so the AC column also names the story; Source codes are explained below the table)

| FR | Priority, status | Source (chapter 1) | UC | AC (count) | SCR | CMP | API |
| --- | --- | --- | --- | --- | --- | --- | --- |
| FR-01 Pilot name | Must, Built | PS-1 | 01 | 01.1–01.5 (5) | 01, 02 | 02, 03, 17 | 03 |
| FR-02 Ship skin | Must, Built | F-05 | 01 | 02.1–02.3 (3) | 07 | 02, 17, 21 | 03, 27 |
| FR-03 Anonymous sign-in, profile sync | Must, Planned | F-09, H-3, M4, PS-1 | 01 | 03.1–03.3 (3) | 01 | 22, 25 | 01, 02, 03, 10 |
| FR-04 Offline vs Bot | Must, Partial | F-10, H-4, M1, PB, PS-3 | 02 | 04.1–04.4 (4) | 01, 05, 09 | 03, 15, 19 | — |
| FR-05 Host a LAN room | Must, Built | F-01, F-02, H-2, M1, PA, PS-2 | 03 | 05.1–05.5 (5) | 06, 19 | 03, 19 | 30, 31 |
| FR-06 Join a LAN room | Must, Built | F-02, F-13, H-2, M2, PA, PS-2 | 04 | 06.1–06.4 (4) | 06, 19 | 03, 19 | 30, 31 |
| FR-07 Create an online room | Must, Built | F-01, F-13, M2, PC, PS-2 | 05 | 07.1–07.3 (3) | 02, 03, 04 | 03, 20, 24 | 28 |
| FR-08 Browse and filter rooms | Must, Built | F-13, M2, PC, PS-2 | 06 | 08.1–08.5 (5) | 02 | 03, 20, 24 | 28 |
| FR-09 Join by code, list or Quick Join | Must, Built | F-13, M2, PC, PS-2 | 06 | 09.1–09.4 (4) | 02, 04 | 03, 20, 24 | 28 |
| FR-10 Configure the match | Must, Built | F-04, H-1, PA, PC, PS-2, PS-4 | 07 | 10.1–10.6 (6) | 04, 05, 06, 08, 19 | 02, 03, 08, 16, 20, 24 | 28 |
| FR-11 Start the match for all | Must, Built | PS-1, PC | 07 | 11.1–11.2 (2) | 04, 09, 19 | 16, 19, 20, 24 | 20, 28 |
| FR-12 Aim, fire, recoil, ammo | Must, Built | H-6, PS-5 | 08 | 12.1–12.5 (5) | 10 | 05, 07, 11, 14, 21 | 24, 27, 29 |
| FR-13 Straight dash | Must, Built | PS-5 | 08 | 13.1–13.6 (6) | 10 | 05, 07, 11 | 25 |
| FR-14 Power-ups | Must, Built | PS-5 | 08 | 14.1–14.5 (5) | 10, 16 | 05, 07, 13 | 22, 26, 27, 29 |
| FR-15 Quick Match rules | Must, Built | F-04, H-1, PA, PS-4 | 09 | 15.1–15.6 (6) | 10, 12 | 04, 08, 12 | 20, 21, 27, 29 |
| FR-16 Classic rules | Must, Built | PS-4 | 10 | 16.1–16.9 (9) | 10, 12 | 04, 08, 12, 16 | 20, 21, 27, 29 |
| FR-17 Countdown, spawn protection | Must, Built | F-04, PS-1 | 09, 10 | 17.1–17.2 (2) | 10 | 04, 08, 12 | 20 |
| FR-18 Result screen | Must, Built | PS-4 | 11 | 18.1–18.4 (4) | 12 | 04, 10 | 20 |
| FR-19 Rematch votes | Must, Built | PS-4, PA | 11 | 19.1–19.2 (2) | 12 | 04, 09 | 23 |
| FR-20 Pause and leave | Must, Built | F-12, PB, PS-4 | 12 | 20.1–20.3 (3) | 11 | 02, 19 | — |
| FR-21 AI-01 bot FSM | Must, Partial | F-14, H-5, PB, PS-3 | 02, 18 | 21.1–21.9 (9) | 10 | 11, 15 | 24, 25, 26 |
| FR-22 AI-02 bot levels | Must, Partial | F-07, F-14, H-5, M3, PB, PS-3 | 02, 07, 18 | 22.1–22.4 (4) | 05 | 15, 18 | 28 |
| FR-23 AI-03 bots in rooms | Must, Built | F-14, H-5, M1, PC, PS-2 | 07 | 23.1–23.3 (3) | 04, 05, 06, 19 | 15, 20 | 28 |
| FR-24 Connection loss | Must, Partial | F-10, PS-2 | 13 | 24.1–24.3 (3) | 13 | 04, 19 | — |
| FR-25 Save and upload matches | Must, Planned | PS-6 | 14 | 25.1–25.3 (3) | 12, 17 | 08, 10, 22, 23, 25 | 04, 20 |
| FR-26 Match history, totals | Must, Planned | PS-6 | 14 | 26.1–26.4 (4) | 17 | 22, 23, 25 | 05, 11 |
| FR-27 Leaderboard | Should, Planned | M6 | 15 | 27.1–27.3 (3) | 18 | 22, 25 | 06 |
| FR-28 Settings | Must, Built | F-08, F-11, F-16, PB, PS-6 | 16 | 28.1–28.6 (6) | 14 | 02, 05, 06, 07, 17 | — |
| FR-29 Tutorial, hints, guide | Must, Built | F-07, H-6, M3 | 17 | 29.1–29.3 (3) | 15, 16 | 02, 05 | — |
| FR-30 Email link | Could, Planned | O-8 | 01 | 30.1 (1) | 14 | 22, 25 | 07 |
| FR-31 Ricochet bullets | Should, Planned | O-10 | 08, 18 | 31.1–31.2 (2) | 10 | 14, 15 | 24 |
| FR-32 Level per bot | Should, Planned | H-5, PC, O-11 | 07 | 32.1 (1) | 04, 05 | 03, 15, 20 | 28 |
| FR-33 Delete online data | Must, Planned | F-09, M4, O-14, PS-6 | 01 | 33.1–33.4 (4) | 14 | 02, 22, 23, 25 | 09 |

**Reading the Source column.** F-xx = finding of Table 1.26; H-x = hypothesis of Table 1.3; M1–M7 = strategic move of Table 1.24; PA, PB, PC = persona of Tables 1.16–1.18; PS-1–PS-4 = parts (1)–(4) of the problem statement and PS-5 and PS-6 = the product goals "core loop" and "results kept and the player in control of their data"; O-8, O-10, O-11, O-14 = the decisions behind the Could and Should items, in the decision log (Appendix B). Every FR has at least one source, so nothing in chapter 2 exists without a reason from chapter 1.

**Reading the dashes.** Five FRs have no interface because they never leave the phone: FR-04 runs a local host on `127.0.0.1` with no outside service (its in-match messages are the same API-20–API-29 as any match, counted under FR-12–FR-19); FR-20 (pause, leave) and FR-28 (settings) are local actions; FR-29 (tutorial) is local text; FR-24 detects the loss through the Unity Transport timeout, which is a transport setting, not a message.

**Status.** Of the 29 Musts, 21 are Built and 8 are Partial or Planned (FR-03, FR-04, FR-21, FR-22, FR-24, FR-25, FR-26, FR-33); each of the 8 is a row of Table 7.4. "Built" means the behaviour works on `dev`, including the LAN room finder and waiting room of FR-05, FR-06 and FR-11, which reached `dev` on 2026-11-04 (PR #5).

### 7.1.3 Non-functional requirements

**Table 7.2 — Non-functional requirement → component → test method** (devices in Table 3.3; "Gap" = not met by today's build, closed by the row of Table 7.4 named)

| NFR | Category | Applies to | Components | Test method | Device | Today |
| --- | --- | --- | --- | --- | --- | --- |
| NFR-01 | Performance | FR-12–FR-17, FR-21, FR-23 | CMP-07, CMP-15, CMP-17 | Android GPU Inspector, 2-min match, 1 human + 7 bots, 3 runs | DEV-03, DEV-02 | To measure (COL-09); Sprite Atlas if it fails (W-17) |
| NFR-02 | Performance | All | CMP-02, CMP-19 | `adb shell am start -S -W`, screen recording, median of 5 | DEV-03, DEV-02 | To measure; services start at launch (W-02) |
| NFR-03 | Size | All | Whole build (IL2CPP, ARM64, Player Settings) | Build report, installed APK size | — | To measure |
| NFR-04 | Network | FR-05–FR-11, FR-19, FR-24 | CMP-19, CMP-21 | Clumsy (75 ms each way, 2% loss); host-vs-client position log (p95); stopwatch on a recording | DEV-02, DEV-03 | Gap: 30 s timeout (W-01) |
| NFR-05 | Offline | FR-04, FR-21, FR-22 | CMP-19 (with CMP-03, CMP-15) | Airplane mode, `adb logcat` | DEV-03, DEV-05 | Gap: services at launch (W-02) |
| NFR-06 | Security | FR-03, FR-07–FR-11, FR-25–FR-27, FR-30, FR-33 | CMP-19, CMP-20, CMP-22, CMP-24, CMP-25 | `gitleaks`, mitmproxy capture, log review | DEV-02 | Gap: Relay UDP, ID logged (W-12); backup (W-16) |
| NFR-07 | Permissions | FR-05, FR-06, FR-28 | CMP-03, CMP-07, CMP-19 | `aapt dump permissions`; iOS `Info.plist` | DEV-02, DEV-01 | Met in design; confirm on the A02 APK |
| NFR-08 | Platform | All | Whole build (Player Settings, `IOSPostBuild`) | `aapt dump badging`; install on API 26 | DEV-05 | Set to API 26 / 36 (done) |
| NFR-09 | Accessibility | SCR-01–SCR-19; FR-12, FR-28 | CMP-01, CMP-05 | WCAG formula and CIEDE2000 under Machado simulation (`mockups/audit.mjs`); dp in mockups | Mockups | Gap: borders (W-19); O-16, O-17 decided, built in A02 (W-26, W-27) |
| NFR-10 | Battery | FR-12–FR-17, FR-28 | CMP-17 (frame cap) | `dumpsys batterystats`, 15 min at 60 and 30 FPS | DEV-03, DEV-02 | To measure |
| NFR-11 | Screens | SCR-01–SCR-19 | CMP-01 (with CMP-05 safe area) | Device Simulator presets + real phones | DEV-01, DEV-02 | To check on every screen |
| NFR-12 | Network data | FR-07–FR-11 | CMP-21 | Data usage per app, 2-min online match, 8 ships | DEV-03 | To measure (budget: chapter 5, Table 5.6) |
| NFR-13 | Responsiveness | FR-03, FR-25–FR-27, FR-30, FR-33 | CMP-22 | Request timing log, 50 calls per endpoint | DEV-02 | Planned with the backend (W-06) |
| NFR-14 | Offline-first sync | FR-25 | CMP-23 | Airplane mode, backend rows, forced retry | DEV-02 | Planned (W-07) |
| NFR-15 | Localisation | FR-18, FR-28, FR-29 | CMP-06 | String audit of `Loc`, walk through in Vietnamese | DEV-02 | To audit |
| NFR-16 | Privacy | FR-01–FR-03, FR-25–FR-27, FR-30, FR-33 | CMP-22, CMP-25 | Data model vs mitmproxy capture | DEV-02 | Planned with the backend |
| NFR-17 | Reliability | All | All, mainly CMP-07, CMP-19 | 10 matches in a row, `adb logcat`, Memory Profiler | DEV-03 | To measure |
| NFR-18 | Input latency | FR-12–FR-14 | CMP-05 | 240 FPS slow-motion video, 10 shots | DEV-02, DEV-03 | To measure |
| NFR-19 | Store compliance | FR-03, FR-05–FR-11, FR-25–FR-27, FR-30, FR-33 | CMP-24, CMP-25 | Unity Data safety pages vs proxy capture | — | Gap: Unity statistics (W-13) |
| NFR-20 | Maintainability | FR-12, FR-13, FR-15, FR-16, FR-21, FR-22, FR-31, FR-32 | CMP-15, CMP-18 | Code review against the † values of chapter 2; Unity Test Runner | — | Gap: constants, no tests (W-03, W-15) |
| NFR-21 | Safety | FR-12, FR-14 | CMP-07 | 60 FPS recording, frame-by-frame | DEV-02 | To check |
| NFR-22 | Interruptions | FR-04, FR-20, FR-24 | CMP-08, CMP-19 | Stopwatch and recording, 2 s and 10 s away | DEV-02, DEV-03 | Gap: no pause handling (W-14) |

### 7.1.4 Use cases, screens and diagrams

The rubric's chain ends at the architecture component; Table 7.3 adds the diagrams, so a reader can go from a use case to the flow that draws it (chapter 6) and the sequence or state diagram that implements it (chapter 4).

**Table 7.3 — Use case → screens → user flow → architecture diagram**

| UC | Screens (Table 2.2–2.19) | User flow (chapter 6) | Sequence or state diagram (chapter 4) |
| --- | --- | --- | --- |
| UC-01 Set up the pilot profile | SCR-01, SCR-02, SCR-07, SCR-14 | Figures 6.2, 6.6 | SD-4 (sign-in before upload) |
| UC-02 Play Offline vs Bot | SCR-01, SCR-05, SCR-09, SCR-10, SCR-12 | Figure 6.4 | SD-3, ST-1 (bots); ST-2 |
| UC-03 Host a LAN match | SCR-05, SCR-06, SCR-19 | Figure 6.4 | SD-6; Figure 4.2 (LAN path), Figure 4.3 |
| UC-04 Join a LAN match | SCR-06, SCR-19 | Figure 6.4 | SD-6; Figure 4.2 (LAN path), Figure 4.3 |
| UC-05 Create an online room | SCR-02, SCR-03, SCR-04 | Figure 6.3 | SD-1 |
| UC-06 Find and join an online room | SCR-02, SCR-04 | Figure 6.3 | SD-1 |
| UC-07 Configure and start the match | SCR-04, SCR-05, SCR-06, SCR-08, SCR-09, SCR-19 | Figures 6.3, 6.4 | SD-1 (start through Relay) |
| UC-08 Control the ship | SCR-10, SCR-16 | Figure 6.5 | SD-2 |
| UC-09 Play a Quick Match | SCR-10, SCR-12 | Figure 6.5 | ST-2 |
| UC-10 Play a Classic match | SCR-10, SCR-12 | Figure 6.5 | ST-2 |
| UC-11 View results and vote for a rematch | SCR-12 | Figure 6.5 | ST-2 (Ended) |
| UC-12 Pause or leave a match | SCR-11 | Figure 6.5 | ST-2 |
| UC-13 Recover from a lost connection | SCR-13 | Figure 6.5 | SD-5 |
| UC-14 Sync and view match history | SCR-12, SCR-17 | Figures 6.5, 6.6 | SD-4; Figure 5.3 (upload states) |
| UC-15 View the leaderboard | SCR-18 | Figure 6.6 | Figure 4.2 (backend path) |
| UC-16 Change settings | SCR-14 | Figure 6.6 | — (local only) |
| UC-17 Learn the controls | SCR-15, SCR-16 | Figures 6.1, 6.2 | — (local only) |
| UC-18 Bot plays a match | SCR-10 | Figure 6.5 | SD-3, ST-1 |

UC-16 and UC-17 have no sequence diagram because they involve no second party: a setting is written to PlayerPrefs and the screen redraws (chapter 4, Table 4.3).

## 7.2 Consistency Check

Every chapter was checked against the others for conflicting names, numbers and IDs, and every ID in the master tables was checked in both directions. Together with a mock grading against the CO3043 rubric, the check found 32 inconsistencies; each was fixed in its source chapter, never in a matrix. The document uses one name per concept and the same IDs and values in every chapter. Decisions O-16 (touch targets) and O-17 (colour-blind-safe ship tints) are marked where they apply and are built in A02.

## 7.3 Work Committed Before A02

Table 7.4 lists every gap between today's code and the design of chapters 3–6. A02 accepts the product against this document, so every Must row is a promise.

**Table 7.4 — Work committed before A02** (size: Small ≤ 1 day, Medium 2–4 days, Large ≥ 5 days of one member)

| # | Work | FR / NFR | Size |
| --- | --- | --- | --- |
| W-01 | Unity Transport disconnect timeout 30 s → 5 s | FR-24, NFR-04 | Small |
| W-02 | Unity Services started only when the online lobby opens (decision O-5), so Practice makes no network request (AC-04.4); the Practice setup (bot count 1–7, level, mode, START) was built on 2026-11-07 | FR-04, NFR-05, NFR-02 | Medium |
| W-03 | Bot, match-rule, dash, respawn and aim-assist values moved into `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` and `ShipStatsSO` (decision O-6) | FR-22, NFR-20 | Medium |
| W-04 | `BotBrain` rewritten as the six-state FSM of ST-1 with Evade (dodge chance per level, Table 2.28) and the state overlay; `Bots.LevelColor` and `LevelLabel` moved to the settings screen | FR-21, FR-22 | Large |
| W-05 | Supabase project: tables, Row Level Security, functions `submit_match_result`, `get_leaderboard`, `delete_my_account`, view `player_totals`, seeded `ship_skins` (decision O-4) | FR-03, FR-25–FR-27, FR-33 | Large |
| W-06 | `Backend/ApiClient`: conventions, error policy, refresh and backoff; `BackendConfig` kept out of the repository | FR-03, FR-25–FR-27, FR-33; NFR-06, NFR-13 | Large (with W-05) |
| W-07 | `Backend/MatchHistoryStore`: the history file that is also the upload queue | FR-25, FR-26; NFR-14 | Medium |
| W-08 | The host creates one match ID per match and sends it in `MatchState` (decision O-15) | FR-25 | Small |
| W-09 | Match history screen SCR-17 with its loading, empty and error states; HISTORY / LEADERBOARD row on the title screen | FR-26 | Medium |
| W-10 | DELETE ONLINE DATA in Settings with its confirmation (decision O-14) | FR-33 | Small |
| W-11 | Sync line on the result screen (saved, uploading, will upload) | FR-25 | Small |
| W-12 | Relay over DTLS (`isSecure`) on host and client; the Unity player ID no longer logged in release builds | NFR-06 | Small |
| W-13 | Check what Unity's hardware statistics and engine diagnostics send; turn them off or declare them (task COL-11) | NFR-19 | Small |
| W-14 | App in the background: Practice resumes where it was; LAN and Online return path tested | NFR-22 | Small |
| W-15 | EditMode tests for every criterion marked "unit test" | NFR-20 | Medium |
| W-16 | Android Auto Backup checked; the backend session excluded from backup if backup is on | NFR-06 | Small |
| W-17 | Sprite Atlas, only if DEV-03 misses NFR-01 | NFR-01 | Small |
| W-18 | README build instructions correct (the A02 build gate) | NFR-08 | Small |
| W-19 | Input, slider-well and joystick-base borders to 3:1 | NFR-09 | Small |
| W-20 | Offline state in the lobby after 10 s without Internet, with RETRY | FR-08, NFR-13 | Small |
| W-21 | Result window: LEAVE on the left, victory and defeat sounds | FR-18 | Small |
| W-22 | Hint in a room with only the host: share the code or add bots | FR-07, FR-23 | Small |
| W-23 | **Should:** leaderboard screen SCR-18 on API-06 | FR-27 | Medium |
| W-24 | **Should:** ricochet bullets and Hard one-bounce shots (decision O-10) | FR-31 | Medium |
| W-25 | **Should:** a level per bot (decision O-11) | FR-32 | Small |
| W-26 | **O-16:** menu touch targets ≥ 48 dp and caption sizes | NFR-09 | Medium |
| W-27 | **O-17:** 4 ship sprites and their tints recoloured | NFR-09 | Medium (art) |
| W-28 | **H-1 refuted:** the tutorial presents Classic as the mode for longer sessions | FR-29 | Small |

FR-30 (email link, Could) is built only if time remains after every row above. At least two of W-23–W-25 must pass for "most Should-have features" (criterion 2.1).

`TODO(team)`: the team assigns an owner to each row (Hưng, Huy or Khôi) at the start of A02, so that each member commits their own branches (individual factor).

Already done, kept for the record: the UI labels and the lobby button renamed to Quick Match, Classic and QUICK JOIN (2026-11-02); the loading scene removed (decision O-13, 2026-11-03); Player Settings set to minimum API 26 and target API 36 (2026-11-04); the LAN room finder and waiting room merged into `dev` (PR #5, 2026-11-04).

**After submission.** Any change to a requirement, threshold, screen, component or interface of this document is a design change: it is logged with its date, reason and author in the decision log (Appendix B) before the code changes, as the rubric's change-log rule requires.

---

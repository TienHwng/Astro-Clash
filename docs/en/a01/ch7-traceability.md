# Chapter 7 — Traceability and Document Quality

> A01 specification, criterion 1.7 (10 points). Written with `/a01-chapter 7` on 2026-11-04 after chapters 1–6, on branch `feat/a01-outline`.
> Table 7.1 is generated from the master FR table of `outline.md` (Table 4.1 there) and the acceptance-criteria tables of chapter 2, after that master table was checked in both directions against Tables 2.20, 4.10, 5.11, 6.1 and the use case specifications; every defect found was fixed in its source chapter first (section 7.2, Table 7.6). Table 7.3 comes from chapter 3 Tables 3.2 and 3.4 and chapter 4 Table 4.10.
> The LAN commit `60f1dfa` was found already merged into `dev` (PR #5, merge commit `e92f092`, 2026-11-04), so section 7.4 lists it as done; the decision log row was updated.
> The PDF built from `docs/report/a01/report.tex` is the assembled A01; no separate `A01-full.md` is kept, so that the report has one source.

This chapter shows that the specification holds together. Section 7.1 traces every functional requirement forward to the use case, user story, acceptance criteria, screen, architecture component and interface that realise it, and back to the finding of chapter 1 that produced it; it then traces every non-functional requirement to the components that carry it and the test that checks it. Section 7.2 reports the consistency check run across all chapters and the defects it fixed. Section 7.3 is the glossary. Section 7.4 lists the work the team commits to before A02, which every earlier chapter refers to.

---

## 7.1 Traceability Matrix

### 7.1.1 The chain

Each requirement is traced along one chain, from where it came from to how A02 will check it:

*Finding (chapter 1)* → **FR** (chapter 2, Table 2.20) → **UC** (Tables 2.2–2.19) → **US-nn and AC-nn.y** (section 2.5) → **SCR** (chapter 6, Tables 6.10–6.28) → **CMP** (chapter 4, Table 4.10) → **API** (chapter 5, Tables 5.11–5.17) → *test case TC-xx* (A02 test report, test condition T-6).

Two rules make the matrix trustworthy. First, it is built from the master tables, and every cell was checked against the table that owns that link in both directions: an FR that names a component must appear in that component's row of Table 4.10, and a component that names an FR must appear in that FR's row. Second, **an empty cell is a defect**, fixed in its source chapter, never in the matrix; a dash (—) means *not applicable* and is explained under the table.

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
| FR-28 Settings | Must, Built | F-08, F-11, F-16, PB, PC, PS-6 | 16 | 28.1–28.6 (6) | 14 | 02, 05, 06, 07, 17 | — |
| FR-29 Tutorial, hints, guide | Must, Built | F-07, H-6, M3 | 17 | 29.1–29.3 (3) | 15, 16 | 02, 05 | — |
| FR-30 Email link | Could, Planned | O-8 | 01 | 30.1 (1) | 14 | 22, 25 | 07 |
| FR-31 Ricochet bullets | Should, Planned | O-10 | 08, 18 | 31.1–31.2 (2) | 10 | 14, 15 | 24 |
| FR-32 Level per bot | Should, Planned | H-5, PC, O-11 | 07 | 32.1 (1) | 04, 05 | 03, 15, 20 | 28 |
| FR-33 Delete online data | Must, Planned | F-09, M4, O-14, PS-6 | 01 | 33.1–33.4 (4) | 14 | 02, 22, 23, 25 | 09 |

**Reading the Source column.** F-xx = finding of Table 1.28; H-x = hypothesis of Table 1.3; M1–M7 = strategic move of Table 1.25; PA, PB, PC = persona of Tables 1.16–1.18; PS-1–PS-4 = parts (1)–(4) of the problem statement and PS-5, PS-6 = the rows "core loop" and "results kept and the player in control of their data" of Table 1.31; O-8, O-10, O-11, O-14 = the decisions behind the Could and Should items, in the decision log (Appendix B). Every FR has at least one source, so nothing in chapter 2 exists without a reason from chapter 1.

**Reading the dashes.** Five FRs have no interface because they never leave the phone: FR-04 runs a local host on `127.0.0.1` with no outside service (its in-match messages are the same API-20–API-29 as any match, counted under FR-12–FR-19); FR-20 (pause, leave) and FR-28 (settings) are local actions; FR-29 (tutorial) is local text; FR-24 detects the loss through the Unity Transport timeout, which is a transport setting, not a message (decision O-12).

**Status.** Of the 29 Musts, 21 are Built and 8 are Partial or Planned (FR-03, FR-04, FR-21, FR-22, FR-24, FR-25, FR-26, FR-33); each of the 8 is a row of Table 7.10. "Built" means the behaviour works on `dev`, including the LAN room finder and waiting room of FR-05, FR-06 and FR-11, which reached `dev` on 2026-11-04 (PR #5).

### 7.1.3 Coverage in the other direction

A matrix read only from the requirements can hide an orphan: a screen, component or interface that no requirement needs. Table 7.2 reads it from the other side.

**Table 7.2 — Every design element traced back to a requirement**

| Element | Defined | Traced to at least one FR | Exceptions and why |
| --- | --- | --- | --- |
| Use cases | UC-01–UC-18 (Table 2.2–2.19) | 18 of 18 | — |
| User stories | US-01–US-33 (section 2.5) | 33 of 33, one per FR | — |
| Acceptance criteria | 132 (Tables 2.22–2.30) | 132 of 132, each under its US | — |
| Screens | SCR-01–SCR-19 (Table 6.1) | 19 of 19 | — |
| Components | CMP-01–CMP-26 (Table 4.10) | 25 of 26 | CMP-01 (pixel UI kit) serves every screen rather than one FR, and NFR-09 and NFR-11 trace it (Table 7.3); CMP-26 (LLM) serves AI-04, a future direction with no FR (Won't, Table 2.31) |
| REST endpoints | API-01–API-11 (Table 5.11) | 10 of 11 | API-08 (AI Coach) serves AI-04, future direction |
| In-game interfaces | API-20–API-31 (Tables 5.14–5.17) | 12 of 12 | — |
| Sequence and state diagrams | SD-1–SD-6, ST-1–ST-3 (sections 4.5, 4.6) | 9 of 9 (Table 7.4) | — |
| Non-functional requirements | NFR-01–NFR-22 (Table 3.2) | 22 of 22 (Table 7.3) | NFR-02, NFR-03, NFR-08, NFR-17 apply to every FR |

### 7.1.4 Non-functional requirements

**Table 7.3 — Non-functional requirement → component → test method** (method in full in chapter 3, Table 3.4; devices in Table 3.3; "Gap" = not met by today's build, closed by the row of Table 7.10 named)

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
| NFR-09 | Accessibility | SCR-01–SCR-19; FR-12, FR-28 | CMP-01, CMP-05 | WebAIM checker; CIEDE2000 under Machado simulation; dp in mockups | Mockups | Gap: borders (W-19); O-16, O-17 open (W-26, W-27) |
| NFR-10 | Battery | FR-12–FR-17, FR-28 | CMP-17 (frame cap) | `dumpsys batterystats`, 15 min at 60 and 30 FPS | DEV-03, DEV-02 | To measure |
| NFR-11 | Screens | SCR-01–SCR-19 | CMP-01 (with CMP-05 safe area) | Device Simulator presets + real phones | DEV-01, DEV-02 | To check on every screen |
| NFR-12 | Network data | FR-07–FR-11 | CMP-21 | Data usage per app, 2-min online match, 8 ships | DEV-03 | To measure (budget: chapter 5, Table 5.18) |
| NFR-13 | Responsiveness | FR-03, FR-25–FR-27, FR-30, FR-33 | CMP-22 | Request timing log, 50 calls per endpoint | DEV-02 | Planned with the backend (W-06) |
| NFR-14 | Offline-first sync | FR-25 | CMP-23 | Airplane mode, backend rows, forced retry | DEV-02 | Planned (W-07) |
| NFR-15 | Localisation | FR-18, FR-28, FR-29 | CMP-06 | String audit of `Loc`, walk through in Vietnamese | DEV-02 | To audit |
| NFR-16 | Privacy | FR-01–FR-03, FR-25–FR-27, FR-30, FR-33 | CMP-22, CMP-25 | Data dictionary vs mitmproxy capture | DEV-02 | Planned with the backend |
| NFR-17 | Reliability | All | All, mainly CMP-07, CMP-19 | 10 matches in a row, `adb logcat`, Memory Profiler | DEV-03 | To measure |
| NFR-18 | Input latency | FR-12–FR-14 | CMP-05 | 240 FPS slow-motion video, 10 shots | DEV-02, DEV-03 | To measure |
| NFR-19 | Store compliance | FR-03, FR-05–FR-11, FR-25–FR-27, FR-30, FR-33 | CMP-24, CMP-25 | Unity Data safety pages vs proxy capture | — | Gap: Unity statistics (W-13); rows of Table 3.9 from COL-11 |
| NFR-20 | Maintainability | FR-12, FR-13, FR-15, FR-16, FR-21, FR-22, FR-31, FR-32 | CMP-15, CMP-18 | Code review against section 2.8; Unity Test Runner | — | Gap: constants, no tests (W-03, W-15) |
| NFR-21 | Safety | FR-12, FR-14 | CMP-07 | 60 FPS recording, frame-by-frame | DEV-02 | To check |
| NFR-22 | Interruptions | FR-04, FR-20, FR-24 | CMP-08, CMP-19 | Stopwatch and recording, 2 s and 10 s away | DEV-02, DEV-03 | Gap: no pause handling (W-14) |

### 7.1.5 Use cases, screens and diagrams

The rubric's chain ends at the architecture component; Table 7.4 adds the diagrams, so a reader can go from a use case to the flow that draws it (chapter 6) and the sequence or state diagram that implements it (chapter 4).

**Table 7.4 — Use case → screens → user flow → architecture diagram**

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
| UC-09 Play a Quick Match | SCR-10, SCR-12 | Figure 6.5 | ST-2, ST-3 |
| UC-10 Play a Classic match | SCR-10, SCR-12 | Figure 6.5 | ST-2, ST-3 |
| UC-11 View results and vote for a rematch | SCR-12 | Figure 6.5 | ST-2 (Ended) |
| UC-12 Pause or leave a match | SCR-11 | Figure 6.5 | ST-2 |
| UC-13 Recover from a lost connection | SCR-13 | Figure 6.5 | SD-5 |
| UC-14 Sync and view match history | SCR-12, SCR-17 | Figures 6.5, 6.6 | SD-4; Figure 5.3 (upload states) |
| UC-15 View the leaderboard | SCR-18 | Figure 6.6 | Figure 4.2 (backend path) |
| UC-16 Change settings | SCR-14 | Figure 6.6 | — (local only, Table 4.9) |
| UC-17 Learn the controls | SCR-15, SCR-16 | Figures 6.1, 6.2 | — (local only) |
| UC-18 Bot plays a match | SCR-10 | Figure 6.5 | SD-3, ST-1 |

UC-16 and UC-17 have no sequence diagram because they involve no second party: a setting is written to PlayerPrefs and the screen redraws (chapter 4, Table 4.7).

### 7.1.6 How the acceptance criteria are verified

Every acceptance criterion is a pass/fail check that A02 maps to at least one test case (chapter 2, T-6). Table 7.5 shows how the 132 criteria split by kind of test, so that criterion 2.5 of A02 (unit tests for core logic plus manual test cases mapped to the acceptance criteria) can be planned from this document.

**Table 7.5 — Acceptance criteria by kind of test**

| Kind of test | Criteria | Count |
| --- | --- | --- |
| EditMode unit test (Unity Test Runner) | AC-12.2 (recoil), AC-22.1 (bot parameters), AC-31.1 (reflection, Should) | 3 |
| Code review | AC-21.1 (bots use only the player's server calls) | 1 |
| Development build or test scene | AC-21.5 (40-bullet Evade test), AC-21.8 (state overlay) | 2 |
| Playtest with 5 new players | AC-22.2 (Easy), AC-22.3 (Hard) | 2 |
| Manual test on the reference phones (T-1–T-3); AC-03.1, AC-03.2, AC-25.2, AC-25.3, AC-33.1 and AC-33.4 also read the backend tables | All others | 124 |
| **Total** | | **132** |

---

## 7.2 Consistency Check

### 7.2.1 What was checked

The check combined a script over the Markdown of chapters 1–6 with a reading of every table that holds an ID. Table 7.6 lists each check and its result after the fixes of Table 7.7.

**Table 7.6 — Consistency checks**

| # | Check | Scope | Result |
| --- | --- | --- | --- |
| K-1 | Every ID used is defined, and none is out of range | FR, NFR, UC, US, AC, SCR, CMP, API, DEV, SD, ST, O in chapters 1–6 | Pass: no undefined or out-of-range ID |
| K-2 | Every link is the same in both directions | FR ↔ UC (Tables 2.2–2.20), FR ↔ SCR (Table 6.1), FR ↔ CMP (Table 4.10), FR ↔ API (Tables 5.11, 5.14–5.17), NFR ↔ FR (Table 3.2) | Pass after 34 links were added (Table 7.7, D-01–D-05) |
| K-3 | Every FR has a user story and at least one acceptance criterion; every AC referenced elsewhere exists | Chapter 2 and every chapter citing an AC | Pass after D-21: 33 stories, 132 criteria |
| K-4 | Every "Table x.y" and "Figure x.y" cited exists and is the one meant | All cross-references between chapters | Pass: 17 cross-chapter references checked by caption |
| K-5 | Captions are numbered in order, one per table and figure, and the PDF numbers match the Markdown | Chapters 1–7, after the chapter 6 renumbering (Tables 6.28–6.41) and the new Figure 4.10 | Pass: all 212 captions checked in the compiled PDF |
| K-6 | Names are the same everywhere | Mode names, screen names, button labels and messages (checked against `Loc` and chapter 6) | Pass after D-10, D-11 |
| K-7 | Numbers are the same everywhere | The values of Table 7.8 in chapters 2–6 | Pass |
| K-8 | Counts are the same everywhere | 33 FR (29 Must, 3 Should, 1 Could), 22 NFR, 18 UC, 33 US, 132 AC, 19 SCR, 26 CMP, 23 API IDs, 6 SD and 3 ST, 21 of 29 Musts built | Pass after D-12, D-17, D-21, D-26 |
| K-9 | Status words mean the same everywhere | Built, Partial, Planned, Future, Proposal (chapters 2–6) | Pass |
| K-10 | Every gap found in a chapter is work in section 7.4 | Tables 3.11, 4.17, 5.20, 6.41 | Pass: every row is in Table 7.10 |
| K-11 | The report never sends the reader to a repository file | Chapters 1–7 | Pass after D-31 for the text: chapters cite sections and appendices. The orange `TODO(team)` boxes still name the files the team must produce; they are instructions to the team and leave with the data |
| K-12 | No placeholder is left except team data | `TODO(team)` in chapters 1–7 and the front matter | Pass after D-16 for the text; the rest need team data (section 7.2.4). Open: the 26 diagrams with a text source are not exported as images yet (tasks DRW-06–DRW-15, section 7.2.4), so the PDF shows a box in their place |

### 7.2.2 Defects found and fixed

**Table 7.7 — Defects found and where they were fixed** (each fixed in its source chapter; the matrix only reads the result)

| # | Defect | Fixed in |
| --- | --- | --- |
| D-01 | The master FR table missed components that chapter 4 assigns: CMP-04 for FR-15–FR-17, CMP-05 and CMP-07 for FR-28, CMP-07 for FR-12–FR-14, CMP-10 and CMP-25 for FR-25, CMP-16 for FR-10, CMP-21 for FR-12, CMP-24 for FR-08–FR-11, CMP-25 for FR-26, FR-27 | Master FR table (feeds Table 7.1) |
| D-02 | FR-33 (DELETE ONLINE DATA in Settings) was not in the row of CMP-02, which holds `SettingsPanel` | Chapter 4, Table 4.10 |
| D-03 | FR-22 named UC-18 and UC-07 but not UC-02, whose specification lists it (Practice sets the bot level) | Chapter 2, Table 2.20 |
| D-04 | SCR-19 (LAN room, added 2026-11-04) was missing from FR-10 and FR-23, although its CHANGE button configures the match and its board lists the bots | Master FR table |
| D-05 | API-24 did not list FR-31 (ricochet changes the shot), API-28 did not list FR-22 and FR-32 (the bot level is a room data key), and FR-12, FR-14–FR-16 did not list API-27 and API-29, which carry their state | Master interface table |
| D-06 | NFR-09 and NFR-11 covered SCR-01–SCR-18, leaving SCR-19 without an accessibility or screen-size requirement | Chapter 3, Table 3.2 |
| D-07 | NFR-16 forbade storing an email address off the device, while FR-30 (Could) links the profile to an email | Chapter 3, Table 3.2 (email allowed only when the player opts in to FR-30) and section 3.6.2 (Data safety row added if FR-30 is built) |
| D-08 | Eight FRs had no NFR: FR-18, FR-19, FR-23, FR-29–FR-33 | Chapter 3, Table 3.2: FR-23 in NFR-01; FR-19 in NFR-04; FR-30, FR-33 in NFR-06, NFR-13, NFR-16, NFR-19; FR-18, FR-29 in NFR-15; FR-12, FR-31, FR-32 in NFR-20 |
| D-09 | Six NFRs had no component in Table 4.10 (NFR-02, NFR-03, NFR-07, NFR-08, NFR-10, NFR-17) | Chapter 4, Table 4.10 and the note under it (NFR-03, NFR-08 belong to the whole build) |
| D-10 | Table 3.10 said the LAN dialog shows "Connect to Wi-Fi" with no network, a message that exists neither in the code nor in chapter 6 | Chapter 3, Table 3.10 now gives the real states of SCR-06 |
| D-11 | UC-02 called SCR-09 "Loading" after decision O-13 made it the launch screen | Chapter 2, Table 2.3 |
| D-12 | Chapter 6 said "each of the 18 screens"; the SCR-19 specification (Table 6.28) sat in section 6.6 instead of 6.5.2 | Chapter 6 introduction; Table 6.28 moved into 6.5.2 (its number is unchanged) |
| D-13 | Table 6.3 did not list SCR-06 and SCR-19 for UC-07 | Chapter 6, Table 6.3 |
| D-14 | Tables 4.2 and 4.15 listed the REST endpoints as API-01–API-07, missing API-09–API-11 added with chapter 5 | Chapter 4 |
| D-15 | Table 4.6 did not list `LanRoom`, `LanDiscovery` and `CopyOnTap`, which Table 4.10 names | Chapter 4, Table 4.6 |
| D-16 | A `TODO(team)` in section 3.8 marked a design gap (no Sprite Atlas), not missing team data | Chapter 3, section 3.8 (plain text; the gap stays in Table 3.11) |
| D-17 | The executive summary counted 32 requirements; the MVP table of chapter 2 was dated before FR-33 existed | Executive summary (33); chapter 2, section 2.7 |
| D-18 | The decision log said the LAN commit "must reach `dev` before A02"; it was merged the same day | Appendix B, row of 2026-11-04 |
| D-19 | The status line was "4 s" in UC-02 and UC-05 but 6 s in chapter 6 and in the code (`LobbyScreen.StatusSeconds`) | Chapter 2, Tables 2.3 and 2.6 |
| D-20 | UC-01 had alternative and error flows 7a, 7b, E7a for a main flow of 6 steps | Chapter 2, Table 2.2 (now D1, D1a, ED1) |
| D-21 | Behaviour specified in chapters 3 and 6 had no acceptance criterion: the lobby's offline state (FR-08), removing a bot (FR-10), the 25 s launch timeout (FR-11), vibration, SFX and aim assist off (FR-28); AC-13.1 said "about 0.24 s"; the AC-21.5 bands touched at 35% | Chapter 2: UC-06 E1a, UC-07 E6a, new AC-08.5, AC-10.6, AC-28.5, AC-28.6; AC-11.2, AC-13.1 and AC-21.5 reworded |
| D-22 | Use case diagram: UC-14 extended UC-11 although every finished match is saved; the Player, not the Host, was linked to UC-02, which includes the host-only UC-07; the AI Bot actor was not justified in UML terms | Chapter 2, Figure 2.1 and the notes under it |
| D-23 | FR-15 and FR-16 were rule lists, not "shall" statements; Table 2.32 put two Medium/Medium items in different quadrants with no rule | Chapter 2, Table 2.20 and section 2.7 |
| D-24 | NFR-04 was checked by "look for jumps", and its 150 ms had no source; NFR-13 (800 ms) and NFR-17 (50 MB) gave no reason | Chapter 3, Tables 3.2 and 3.4 |
| D-25 | MASVS-STORAGE-1 said the session token is stored securely without saying why the sandbox is enough | Chapter 3, Table 3.8 |
| D-26 | The LAN path, the main path of the USP, had no sequence diagram | Chapter 4, new SD-6 (Figure 4.10); state diagrams renumbered to Figures 4.11–4.13 |
| D-27 | Table 4.6 put CMP-21 in the domain layer, Figure 4.4 and Table 4.10 in the data layer; Figure 4.4 showed only arrows between layers; the static `MatchStats` and Classic scores were not explained; the backend choice did not say where its business rules run | Chapter 4, Figure 4.4, Tables 4.6, 4.9 (note) and 4.15 |
| D-28 | Table 5.10 said results are inserted only inside `submit_match_result`, but the function ran with the caller's rights, so a modified app could insert directly and skip the rate limit and the plausibility check | Chapter 5, Table 5.10 and the function (`security definer`, `insert` revoked) |
| D-29 | Figure 5.2 missed ten fields of the record that section 5.4.2 and API-04 send, and pointed to the wrong table; Table 5.1 said "four stores" and listed five; SD-4 rejected only on 400 while Figure 5.3 and Table 5.12 also reject on 403 | Chapter 5, Figure 5.2, section 5.1; chapter 4, SD-4 |
| D-30 | Table 1.3 said its pass marks were fixed "before the survey", while the survey opened a day earlier; the interview was 20 minutes in Table 1.5 and 15 in the form's invitation | Chapter 1, Tables 1.3 and 1.5, section 1.2 |
| D-31 | Text written while drafting with the AI tool stayed in the report: "the agent read", "awaiting the user"; two `TODO(team)` boxes named repository files | Chapter 1, section 1.8.3; chapter 6, sections 6.9 and 6.12; references; chapter 1, sections 1.5 and 1.6 |
| D-32 | The executive summary described the survey, interviews and timed sessions as done and the backend as running | Executive summary (the plan and the state of each are now stated) |

### 7.2.3 Names and values used everywhere

**Table 7.8 — Canonical names and values** (each checked in every chapter that uses it)

| Item | Value | Defined in |
| --- | --- | --- |
| Rule sets | Quick Match and Classic (Vietnamese UI: TRẬN NHANH, CỔ ĐIỂN; in code `MatchMode.QuickMatch`, `MatchMode.Classic`) | Chapter 2, FR-15, FR-16 |
| Connection methods | Offline vs Bot (the PRACTICE button), LAN, Online | Chapter 2, section 2.1 |
| Ships per match | 8 at most, players and bots together; Practice 1–7 bots | FR-04, FR-23; decision O-3 |
| Quick Match | 3 health, respawn 3 s, lengths 30/60/90/120 s (default 120) | Table 2.33 |
| Classic | 1 hull, pilot rebuilds after 4 s, first to 5 with a unique top score, sudden death on ties | Table 2.33 |
| Start of a match or round | 3 s countdown, 0.5 s spawn protection | FR-17 |
| Ship | 5 ammo, +1 every 0.8 s; dash 6 units, 3 charges, bar refills in 2.5 s; recoil F = 8 | Table 2.33 |
| LAN | Game port 7777; room finder on UDP 47777, probe every 2.5 s, room dropped after 7 s; join timeout 15 s | Chapter 5, section 5.9.3 |
| Practice | Local host on `127.0.0.1:7790` | Chapter 4, Table 4.3 |
| Lost connection | Detected within 5 s (today 30 s until W-01); lobby after 6 s | FR-24, NFR-04 |
| Waits in the menus | Status line 6 s; launch timeout 25 s; lobby offline state after 10 s (Planned) | Chapter 6, Table 6.7; AC-08.5, AC-11.2 |
| Timing in the engine | Physics 120 Hz, network tick 80 per second, effect pool 400 | Chapter 3, section 3.8; chapter 4, section 4.2 |
| Unity Lobby | List refresh 5 s, room poll 1.1 s, heartbeat 15 s | Chapter 2, FR-08; chapter 4, Figure 4.2 |
| Backend calls | Timeout 10 s, p95 ≤ 800 ms, loading state within 100 ms; queued results uploaded within 30 s | NFR-13, NFR-14 |
| Android | Minimum API 26 (Android 8.0), target API 36 (Android 16), ARM64 | NFR-08 |
| Counts | 33 FR (29 Must, 3 Should, 1 Could), 22 NFR, 18 UC, 33 US, 132 AC, 19 SCR, 26 CMP, 23 API IDs (11 REST, 12 in-game), 6 sequence and 3 state diagrams | This chapter |

### 7.2.4 Items left open on purpose

Four things in the document are deliberately unfinished, and a reader should not take them for contradictions:

- **Proposal O-16 (touch targets)** and **proposal O-17 (ship tints)** await the team's decision. Until then NFR-09 keeps its wording, including "the 8 player colours" although the game has 6 skins (O-17 rewords it to "the 6 ship tints, with the pilot name on every ship"); chapter 6 sections 6.9.3 and 6.9.4 show the measured values and the suggested option. Rows W-26 and W-27 of Table 7.10 depend on them.
- **Diagram images.** The 26 diagrams with a text source (Figures 1.1, 1.5, 2.1, 2.2, 4.1–4.13, 5.1–5.3, 6.1–6.6) are written in full in their chapters; Khôi checks each against the code and exports it as an image (tasks DRW-06–DRW-15). Until then the PDF shows a box in their place.
- **Team data.** Survey results, interview notes, personas confirmed by data, competitor session numbers, two reference devices, baseline measurements, the Unity data types for Data safety, mockup images, the prototype link and the usability results are marked with orange `TODO(team)` boxes where they belong. They are evidence that only the team can collect; nothing in their place is invented.
- **Thresholds to tune** (marked † in chapter 2) can change after playtesting through a dated row in the decision log (chapter 2, T-5).

### 7.2.5 Presentation rules

The document follows one set of rules so that it reads as one piece of work: one chapter per rubric criterion, in the rubric's order; IDs from the master tables only, never renumbered; every table and figure numbered by chapter with its caption above it, listed in the front matter; status words defined once and used the same way; references to sections and appendices, never to files of the repository; terms as in the glossary (section 7.3) and abbreviations as in the list in the front matter; every design change after submission logged with its reason in the decision log (Appendix B); every use of an AI tool declared in Appendix A.

---

## 7.3 Glossary

Abbreviations (FR, NGO, RTT…) are spelled out in the list of abbreviations in the front matter; this glossary explains terms whose meaning in Astro Clash is specific.

**Table 7.9 — Glossary**

| Term | Meaning in this document |
| --- | --- |
| Acceptance criterion | A pass/fail check in Given/When/Then form with a number, written AC-nn.y under user story US-nn (section 2.5) |
| Aim assist | An optional narrow cone that turns the aim toward an enemy; the host still decides every hit (FR-28) |
| Anon key | Supabase's publishable key, meant to ship in the app; data is protected by Row Level Security, not by the key (section 3.6) |
| Black Hole | Power-up thrown 7 units that pulls ships within 7 units for 3 s (AC-14.4) |
| Bot | A computer-controlled ship run on the host by the bot FSM, using the same server calls as a human (FR-21, AI-01) |
| Built, Partial, Planned, Future | Status words: works on `dev`; exists but differs from this specification; not in code yet; outside this version |
| C4 model | Architecture drawn in levels: system context, containers, components (chapter 4) |
| Classic | The round-based rule set: one hull, an ejected pilot, first to 5 points (FR-16) |
| Client | Any human player's phone in a session other than the host's |
| Cold start, TTID | Launching the app when it is not in memory; time to initial display is the first frame after the tap (NFR-02) |
| Countdown | The 3 s at the start of every match and round in which players can aim but not fire (FR-17) |
| Dash | A straight 6-unit burst using one of three stamina charges (FR-13); in code `ShipArcDash` for history (decision O-1) |
| Data safety | The Google Play form that declares what data the app collects and why (NFR-19, Table 3.9) |
| Decision cycle | How often a bot re-chooses its state: 0.3, 0.2 or 0.1 s by level (Table 2.28) |
| dp | Density-independent pixel, the Android unit for touch targets; 48 dp is the minimum target (NFR-09, section 6.4.1) |
| DTLS | TLS for UDP; encrypts online traffic through Relay (NFR-06) |
| Evade | The bot state that dodges a bullet predicted to hit within 0.5 s (AC-21.5) |
| Finite state machine (FSM) | A model with a fixed set of states and rules for moving between them; the bot has six (ST-1) |
| Host | The player whose phone runs the authoritative game and also plays it; generalises Player (Table 2.1) |
| Host-authoritative | The network model in which only the host decides rules and results, and clients send inputs (section 4.2) |
| Kill feed | The HUD list of kills and self-kills, sent as the `KillFeed` message (API-21) |
| LAN room | The waiting room of a LAN session, SCR-19: players, bots, settings, START (FR-05) |
| Launch screen | The overlay with a gameplay tip shown while a map loads, SCR-09 (decision O-13) |
| Lead targeting | Aiming at where a moving target will be: the smallest positive t of ‖P + V·t − B‖ = s·t (AC-21.4) |
| Listen server | A server that is also a player's game; the host's phone in every connection method |
| Lobby | Unity's service for online rooms, their data and member lists (CMP-24); also the screen SCR-02 |
| Match ID | One UUID per match created by the host and sent in `MatchState`, so all results of a match share it (decision O-15) |
| Named message | A custom NGO message identified by name, such as `MatchState` (API-20–API-23, API-30) |
| NAT | The address translation of home and mobile networks that blocks incoming connections; why Online needs Relay |
| NetworkVariable | A value replicated by NGO from its writer to every peer, such as `Health.CurrentHealth` (API-27) |
| Offline-first | Saving a result on the phone before any upload, so no result depends on the network (FR-25, NFR-14) |
| Pilot | In Classic, what remains of a destroyed ship; it cannot shoot and rebuilds after 4 s unless hit (FR-16) |
| PlayerPrefs | Unity's small key-value store in app-private storage, used for settings and profile (section 5.4.1) |
| PlayerSnapshot | The host's position and velocity of a ship, sent with every event that changes its velocity (section 4.2) |
| Power-up | An item picked up on the map and used with POWER: Missile, Repair, Shield, Laser, Shockwave, Spread Shot, Black Hole (FR-14) |
| Practice | The PRACTICE button's mode: Offline vs Bot (FR-04) |
| Quick Join | The lobby button that joins any open room, or creates one when none is open (FR-09) |
| Quick Match | The timed rule set: most kills when time runs out wins (FR-15) |
| Recoil | The push opposite to the aim at every shot, v′ = v − d̂·F/m; the only way a ship moves besides the dash (FR-12) |
| Relay | Unity's service that forwards packets between phones behind NAT (CMP-24) |
| Ricochet | A bullet bouncing once off a wall, r = d − 2(d·n)n (FR-31, Should) |
| Room code | The short code that joins an online room (FR-07, FR-09) |
| Room finder | The UDP probe on port 47777 that lists LAN rooms on the same Wi-Fi (API-31) |
| Row Level Security | Postgres rules that let each player read and write only their own rows (section 5.6) |
| RPC | Remote procedure call: a ServerRpc runs on the host when a client asks, a ClientRpc runs on every peer (section 5.9.1) |
| Safe area | The part of the screen clear of notches and rounded corners (NFR-11) |
| ScriptableObject | A Unity data asset; holds the balance values so they are tuned without changing code (CMP-18, NFR-20) |
| Spawn protection | The 0.5 s after a spawn or rebuild in which a ship takes no damage (FR-17) |
| Sudden death | The extra Classic round among players tied at 5 points or more (FR-16) |
| Tick | One network update; NGO sends NetworkVariables 80 times per second (section 3.8) |
| Upload queue | The match records on the phone still waiting for upload, kept in the history file itself (section 5.4.2) |

---

## 7.4 Work Committed Before A02

Every earlier chapter ends with the gaps between today's code and its design (Tables 3.11, 4.17, 5.20 and 6.41) and points here. Table 7.10 merges them into one list. A02 accepts the product against this document (criterion 2.1 needs 100% of the Musts), so every Must row is a promise; the order follows the Impact/Effort ranking of chapter 2 (Table 2.32), quick wins first. Each row is done on its own `feat/*` branch with a pull request into `dev`, and is finished when the checks in its last column pass.

**Table 7.10 — Work committed before A02** (size: Small ≤ 1 day, Medium 2–4 days, Large ≥ 5 days of one member)

| # | Work | FR / NFR | From | Size | Done when |
| --- | --- | --- | --- | --- | --- |
| W-01 | Unity Transport disconnect timeout 30 s → 5 s (decision O-12) | FR-24, NFR-04 | 3.9, 4.9 | Small | AC-24.1; NFR-04 |
| W-02 | Practice setup in the Match Settings panel (bot count 1–7, level, mode) with START; Unity Services started only when the online lobby opens (decision O-5) | FR-04, NFR-05, NFR-02 | 3.9, 4.9, 6.12 | Medium | AC-04.1–AC-04.4; NFR-05 |
| W-03 | Bot, match-rule, dash, respawn and aim-assist values moved into `BotProfileSO`, `MatchRulesSO`, `DashStatsSO` and `ShipStatsSO` (decision O-6) | FR-22, NFR-20 | 3.9, 4.9, 5.11 | Medium | AC-22.1; NFR-20 code review |
| W-04 | `BotBrain` rewritten as the six-state FSM of ST-1 with Evade and the state overlay; `Bots.LevelColor` and `LevelLabel` moved to the settings screen | FR-21, FR-22 | 4.6, 4.9 | Large | AC-21.1–AC-21.9, AC-22.2–AC-22.4 |
| W-05 | Supabase project: tables, Row Level Security, functions `submit_match_result`, `get_leaderboard`, `delete_my_account`, view `player_totals`, seeded `ship_skins` (decision O-4) | FR-03, FR-25–FR-27, FR-33 | 5.11 | Large | Tables 5.3–5.6 and 5.10 in the database |
| W-06 | `Backend/ApiClient`: conventions, error policy, refresh and backoff; `BackendConfig` kept out of the repository | FR-03, FR-25–FR-27, FR-33; NFR-06, NFR-13 | 4.9, 5.11 | Large (with W-05) | AC-03.1–AC-03.3; Table 5.13; NFR-13 |
| W-07 | `Backend/MatchHistoryStore`: the history file that is also the upload queue | FR-25, FR-26; NFR-14 | 4.9, 5.11 | Medium | AC-25.1–AC-25.3; NFR-14 |
| W-08 | The host creates one match ID per match and sends it in `MatchState` (decision O-15) | FR-25 | 4.9, 5.11 | Small | AC-25.3 |
| W-09 | Match history screen SCR-17 with its loading, empty and error states; HISTORY / LEADERBOARD row on the title screen | FR-26 | 6.12 | Medium | AC-26.1–AC-26.4; Table 6.26 |
| W-10 | DELETE ONLINE DATA in Settings with its confirmation (decision O-14) | FR-33 | 5.11, 6.12 | Small | AC-33.1–AC-33.4 |
| W-11 | Sync line on the result screen (saved, uploading, will upload) | FR-25 | 6.12 | Small | Table 6.21 |
| W-12 | Relay over DTLS (`isSecure`) on host and client; the Unity player ID no longer logged in release builds | NFR-06 | 3.9, 4.9 | Small | NFR-06 capture and log review |
| W-13 | Check what Unity's hardware statistics and engine diagnostics send; turn them off or declare them (task COL-11) | NFR-19 | 3.9 | Small | Table 3.9 complete; NFR-19 |
| W-14 | App in the background: Practice resumes where it was; LAN and Online return path tested | NFR-22 | 3.9, 4.9 | Small | NFR-22 |
| W-15 | EditMode tests for every criterion marked "unit test" | NFR-20 | 3.9 | Medium | AC-12.2, AC-22.1 (and AC-31.1 with W-24) pass in the Test Runner |
| W-16 | Android Auto Backup checked; the backend session excluded from backup if backup is on | NFR-06 | 5.11 | Small | Merged manifest reviewed |
| W-17 | Sprite Atlas, only if DEV-03 misses NFR-01 | NFR-01 | 3.9 | Small | NFR-01 |
| W-18 | README build instructions correct (the A02 build gate) | NFR-08 | Outline of A01 | Small | A clean clone builds by the README |
| W-19 | Input, slider-well and joystick-base borders to 3:1 | NFR-09 | 6.12 | Small | Table 6.34 |
| W-20 | Offline state in the lobby after 10 s without Internet, with RETRY | FR-08, NFR-13 | 6.12 | Small | AC-08.5; Table 6.11 |
| W-21 | Result window: LEAVE on the left, victory and defeat sounds | FR-18 | 6.12 | Small | Table 6.21 |
| W-22 | Hint in a room with only the host: share the code or add bots | FR-07, FR-23 | 6.12 | Small | Table 6.13 |
| W-23 | **Should:** leaderboard screen SCR-18 on API-06 | FR-27 | 6.12 | Medium | AC-27.1–AC-27.3 |
| W-24 | **Should:** ricochet bullets and Hard one-bounce shots (decision O-10) | FR-31 | 2.6 | Medium | AC-31.1, AC-31.2 |
| W-25 | **Should:** a level per bot (decision O-11) | FR-32 | 2.6 | Small | AC-32.1 |
| W-26 | **If O-16 is accepted:** menu touch targets ≥ 48 dp and caption sizes | NFR-09 | 6.12 | Medium | Table 6.35 |
| W-27 | **If O-17 is accepted:** 4 ship sprites and their tints recoloured | NFR-09 | 6.12 | Medium (art) | Table 6.36 |

FR-30 (email link, Could) is built only if time remains after every row above. At least two of W-23–W-25 must pass for "most Should-have features" (criterion 2.1).

`TODO(team)`: the team assigns an owner to each row (Hưng, Huy or Khôi) at the start of A02, so that each member commits their own branches (individual factor).

Already done, kept for the record: the UI labels and the lobby button renamed to Quick Match, Classic and QUICK JOIN (2026-11-02); the loading scene removed (decision O-13, 2026-11-03); Player Settings set to minimum API 26 and target API 36 (2026-11-04); the LAN room finder and waiting room merged into `dev` (PR #5, 2026-11-04).

**After submission.** Any change to a requirement, threshold, screen, component or interface of this document is a design change: it is logged with its date, reason and author in the decision log (Appendix B) before the code changes, as the rubric's change-log rule requires.

---

## Rubric Check

**Table 7.11 — Coverage of the Excellent band of criterion 1.7**

| Excellent phrase (rubric 1.7) | Where this chapter meets it | Status |
| --- | --- | --- |
| Requirement → Use case → Screen → Architecture component matrix | 7.1: all 33 FRs traced from their chapter 1 source to UC, US and AC, SCR, CMP and API (Table 7.1), checked in both directions; reverse coverage (Table 7.2); UC → screens → flows → diagrams (Table 7.4); NFR → component → test (Table 7.3); AC by kind of test (Table 7.5) | Met |
| Consistent presentation | 7.2: twelve checks (Table 7.6), 32 defects fixed in their source chapters (Table 7.7), canonical names and values (Table 7.8), open items stated (7.2.4) | Met; O-16, O-17 open |
| Professional presentation | 7.2.5 rules; 7.3 glossary; report with cover, team, revision history, executive summary, contents, lists of figures and tables, abbreviations, references and Appendices A–F | Met; images and team data `TODO(team)` |
| (Unsatisfactory column: "many contradictions") | 7.2: no contradiction left except those waiting on O-16 and O-17 | Met |
| (Supports A02 2.1, 2.2) | 7.4: every gap of chapters 3–6 as one ordered list with its acceptance check (Table 7.10) | Met; owners `TODO(team)` |

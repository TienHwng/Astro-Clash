# A01 Task Split: What to Draw, What to Do

> **Numbering note (2026-11-10):** the report was cut from 205 to 107 pages to focus on the CO3043 A01 criteria. Section, table and figure numbers in this file are those of the longer draft (commit `4ea1f41`), where the cut parts can still be read; the current numbers are in the chapters themselves.

> Made on 2026-11-02, after chapters 0 and 2 were written; revised the same day after checking every task against the CO3043 rubric and outside standards; re-split by kind of work on 2026-11-03. A01 deadline: **Friday 2026-11-13**.
> The team has **3 members**, split by kind of work (decided 2026-11-03, replacing the TV1/TV2/TV3 roles of `a01-plan.md`): **Huy** collects and asks (COL), **Khôi** draws (DRW), **Hưng** writes (WRT). The REP work (report build, usability test, proofreading, slides, submission) belongs to the whole team and is split later.
> Task IDs: **COL** collect and ask, **DRW** draw, **WRT** write, **REP** report, slides and submission (e.g. DRW-06). File names follow "Naming" in `deliverables/a01/report/README.md`.
> "Agent" means a Claude Code session with `/a01-chapter N`; Hưng reviews every draft against the code. Each member must still be able to present their own part in the defense: Huy the evidence (survey, interviews, measurements), Khôi the figures, mockups and prototype, Hưng the reasoning of the chapters. So whoever gave the data or figures for a chapter also reads that chapter.

**Table 1 — Who does what** (Khôi's student ID `TODO(team)`)

| Member | Student ID | Kind of work | Task IDs | Feeds chapters |
| --- | --- | --- | --- | --- |
| Phạm Ngọc Huy | 2352404 | Collect and ask (Hưng helps with package 01): lecturer, survey, interviews, competitors, measurements on the phone | COL-01–COL-11 | 1, 2, 3 |
| Phạm Lê Minh Khôi | 2352xxx `TODO(team)` | Draw: charts, personas, diagrams, Figma mockups and prototype | DRW-01–DRW-25 | 1, 2, 4, 5, 6 |
| Nguyễn Tiến Hưng | 2352441 | Write: run the agent for each chapter, check it against the code, revise | WRT-01–WRT-07 | 1–7 |
| Whole team | | Report build, usability test, proofreading, slides, submission (split later) | REP-01–REP-07 | 6.11, all |

## Task Packages

The team works from packages, not single IDs. Only work that takes time to draw, research or verify is a package of its own; each member's chores of a few minutes (a setting in the Unity Editor, a logo, a name list) sit together in one "do in one sitting" package. The shared status board uses these numbers; the ID tables below stay as the detail.

| Package | Owner | Due | Work | Task IDs |
| --- | --- | --- | --- | --- |
| 01 | Huy | 11-03 | Quick, in one sitting: ask the lecturer, Target API 36, test device list, team info | COL-01, COL-10, COL-06, COL-07 |
| 02 | Huy | 11-06 | Survey and interviews (Appendices E, F) | COL-02, COL-03 |
| 03 | Huy | 11-06 | Competitors and market figures | COL-04, COL-05 |
| 04 | Huy | 11-05 | Check the chapter 2 acceptance criteria with every member who wrote code; list of wrong numbers to Hưng | COL-08 |
| 05 | Huy | 11-06 | Measurements and Data safety table for chapter 3 | COL-09, COL-11 |
| 06 | Khôi | 11-04 | Quick, in one sitting: build screenshots, export Figures 2.1–2.2, logo | DRW-24, DRW-06, DRW-07, DRW-22 |
| 07 | Khôi | 11-05 | UI groundwork: lo-fi wireframes, user flows, design system | DRW-17, DRW-16, DRW-18 |
| 08 | Khôi | 11-07 | Chapter 1 figures: survey charts, personas, competitor screens, SWOT, USP, two Mermaid exports | DRW-01–DRW-05, DRW-25 |
| 09 | Khôi | 11-07 | Chapter 4, 5, 6 diagrams: check the agent's Mermaid against the code, export | DRW-08–DRW-15 |
| 10 | Khôi | 11-08 | Hi-fi mockups, prototype, accessibility check | DRW-19, DRW-20, DRW-21 |
| 11 | Hưng | 11-05 | Settle chapter 2 (package 04 list, INVEST) | WRT-07 |
| 12 | Hưng | 11-07 | Chapters 3, 4, 5 (draft 4 and 5 first, so Khôi has the diagram sources) | WRT-01, WRT-02, WRT-03 |
| 13 | Hưng | 11-06 | Chapter 6 screen specs | WRT-04 |
| 14 | Hưng | 11-08 | Chapter 1 | WRT-05 |
| 15 | Hưng | 11-09 | Chapter 7 and mock grading | WRT-06 |
| 16 | Team, to split | 11-09 | Usability test of the prototype | REP-02 |
| 17 | Team, to split | 11-10 | Report build, references, cross-reading, AI log names, submission | REP-01, REP-04, REP-07, REP-03, REP-06 |
| 18 | Team, to split | 11-10 | Slides and rehearsal (only if there is a presentation) | REP-05, DRW-23 |

## Critical Path

Chapters 2–5 can be written by an agent from the code today. **Chapter 1 (15 points) waits for survey and interview data, and chapter 6 (15 points) waits for Figma mockups.** These two are the only places the team can lose 30 points, so tasks COL-02–COL-04, DRW-17–DRW-20 and DRW-24 start today.

For 1.1 the lecturer must see the evidence itself, not only the questions: the raw survey results and the interview notes go into Appendices E and F (COL-02, COL-03). Without them chapter 1 reads as assumed, which the rubric grades as Satisfactory.

## Commits (individual factor)

The individual grade is the team grade × 0.8–1.2, based partly on Git contribution. Each member commits their own work on their own `feat/*` branch and opens a PR into `dev`: exported figures, mockup images, survey results, interview notes, and the fixes from reviewing their chapters. Nobody commits a teammate's files for them.

## COL: Collect and Ask (start today)

| ID | Task | Output | For | Owner | Due |
| --- | --- | --- | --- | --- | --- |
| COL-01 | Ask the lecturer: file format, page limit, deadline, whether there is a presentation, its length and date, whether a template is required. Ask also for the slides of the later chapters (use case template, architecture, API, security), since only Chapters 1–2 are summarized | Answers recorded in `course/CO3043-rubric.md` "Gaps to Verify"; slides summarized in `course/CO3043-lecture-notes.md` | Whole A01 | Huy | 11-03 |
| COL-02 | **Done 2026-11-10: 35 responses.** Send the Google Form, collect **≥ 30** responses, export CSV | `a01/survey/results.md`: collection period and n, one table per question (count and %), open answers grouped by theme; becomes Appendix E | 1.1 | Huy | 11-05 |
| COL-03 | 5 interviews with a playtest, using the script | `a01/survey/interview-notes.md`: one section per person P1–P5 (no real names) with profile, consent, answers, quotes, and each playtest task's result and time; becomes Appendix F | 1.1 (and section 6.11) | Huy | 11-06 |
| COL-04 | **Desk research done; play sessions, Google Play re-check and review counts still open.** Play Astro Party, Mini Militia, Brawl Stars and today's Astro Clash build 30 min each on the same Android phone, from a fresh install; screenshots of the first menu, room screen and HUD. Fill chapter 1 Table 1.23 (size, time and taps from icon to first match, account prompt, ads, same-room play without Internet, bots in airplane mode). Re-check every † cell of Table 1.20 on Google Play; count the themes of the 30 newest 1–3-star Google Play reviews of each competitor (Table 1.22); set the access dates of the store entries in `deliverables/a01/report/bib/references.bib` | `figures/competitors/`; Tables 1.20, 1.22, 1.23 | 1.1 | Huy | 11-06 |
| COL-05 | **Done 2026-11-11 (Hưng, AI-assisted):** all five figures checked against their sources, a Vietnam mobile gaming figure added (Gamota), access dates set. Re-check the market figures of chapter 1 Table 1.1 (DataReportal Digital 2026 Vietnam, GSMA Mobile Economy Asia Pacific 2025, Newzoo 2025 via PocketGamer.biz) against the original pages, add one figure on mobile gaming in Vietnam with its source, set the access dates in `deliverables/a01/report/bib/references.bib` | Table 1.1 checked; access dates | 1.1 | Huy | 11-06 |
| COL-06 | Test devices: model, OS version, chip, RAM, screen; at least one Android 8.x phone or emulator. Available: Hưng's iPhone 17 and three friends' phones (2 Android, 1 iOS) | `a01/test-devices.md`, table for chapter 3 | 1.3 | Huy | 11-05 |
| COL-07 | **Done 2026-11-10.** Team names, student IDs, roles, contribution % | `deliverables/a01/report/config/metadata.tex` | Cover, individual factor | Huy | 11-04 |
| COL-08 | **Done 2026-11-11 (Hwng, AI-assisted):** all 134 criteria read against the code; 4 differ: AC-19.1 text (code shows "1 of 2 players want a rematch" on the host and "You are ready. Waiting for the host..." on clients), Table 2.28 bot values (code: cycle 0.25/0.12/0.07 s, shot delay 0.8-1.3/0.4-0.8/0.28-0.5 s, Hard aim error 3 deg, Easy lead 0.2, no dodge chance), FR-04 status (Practice bot count is now 1-7), AC-23.1 needs a room for 8. Read the acceptance criteria of chapter 2 for the code you wrote; report any wrong number | List to Hưng (package 04) | 1.2, A02 | Huy | 11-05 |
| COL-09 | Measure today's build on the COL-06 phones: cold start (`adb shell am start -S -W`), FPS in a match with 4 bots, APK size, time from tap to match start, Relay round-trip time, battery drop over a 10-minute match | Table for chapter 3 (baseline next to each NFR threshold) | 1.3 | Huy | 11-06 |
| COL-10 | In the Unity Editor, check that Player Settings can set Minimum API Level 26 and Target API Level 36 (Google Play requires API 36 for new apps and updates since 2026-08-31) with Unity 6000.3 and the installed Android SDK | Yes/no and the SDK version, for NFR-08, in `a01/test-devices.md`. Khôi runs the test build | 1.3 | Huy | 11-04 |
| COL-11 | List every data type each Unity service in use (Authentication, Lobby, Relay) and the backend send off the device, from Unity's "Data safety requirements" pages; also what the Player Settings "HW statistics" option and engine diagnostics send (both on today), and whether the licence lets the team turn them off | Rows marked TODO(team) in chapter 3 Table 3.9 (NFR-19, Google Play Data safety) | 1.3 | Huy | 11-05 |

## DRW: Draw

Diagrams with a text source (PlantUML, Mermaid) are drafted by the agent inside the chapter; Khôi checks them against the code and exports the image. Export at 2× or as PDF/SVG→PDF, and save as `deliverables/a01/figures/fig-<chapter>-<n>-<slug>.png` (or `.pdf`) so the report picks it up by itself. The name is the one the source file in `figures/src/` already has (`<slug>` = the first words of the caption); for a figure with no text source, take the caption the same way, e.g. Figure 1.3 "SWOT of Astro Clash" → `fig-1-3-swot.png`.

| ID | Figure | Tool | Source | For | Owner | Due |
| --- | --- | --- | --- | --- | --- | --- |
| DRW-01 | Fig 1.2 survey charts on one board, one chart per key question (Q3, Q6, Q10, Q11, Q12, Q13, Q15), saved as `figures/fig-1-1-survey-results-key-questions.png` | Google Forms / Sheets | COL-02 | 1.1 | Khôi | 11-06 |
| DRW-02 | Fig 1.3 three persona cards PA–PC from chapter 1 Tables 1.16–1.18 once the survey confirms them (an icon, not a photo of a real person; demographics, goals, pain points, phone usage), saved as `figures/fig-1-3-persona-cards.png` | Figma or Canva | COL-02, COL-03 | 1.1 | Khôi | 11-07 |
| DRW-03 | Fig 1.4 competitor screens: first menu, room screen and HUD of each competitor next to Astro Clash's, saved as `figures/fig-1-2-competitor-screens-from-play.png` (the comparison itself is Table 1.20 in the report) | Figma / any editor | COL-04 images | 1.1 | Khôi | 11-07 |
| DRW-04 | SWOT 2×2 from chapter 1 Table 1.24, ending with move M1 of Table 1.25; slide only (the report keeps the table), saved as `figures/slide-swot.png` | Figma / draw.io | Chapter 1 | Slides | Khôi | 11-07 |
| DRW-05 | Fig 1.6 USP Venn (our strengths, players' wants, competitors' strengths) with the features of chapter 1 Table 1.26 in each zone and the winning zone highlighted, saved as `figures/fig-1-6-usp-zones.png` | Figma / draw.io | Chapter 1 | 1.1 | Khôi | 11-07 |
| DRW-06 | Fig 2.1 Use case diagram | PlantUML (source ready) | `figures/src/fig-2-1-use-case-diagram.puml` | 1.2 | Khôi | 11-04 |
| DRW-07 | Fig 2.2 Impact/Effort matrix | Mermaid (source ready) | `figures/src/fig-2-2-impact-effort-remaining-work.mmd` | 1.2 | Khôi | 11-04 |
| DRW-08 | Figs 4.1–4.2 C4 system context and container diagrams (phone app, LAN host, Unity Authentication/Lobby/Relay, Supabase, LLM dashed). Keep the short dashes (Planned) and long dashes (future) of the source | Mermaid (source ready) | `figures/src/fig-4-1-c4-system-context-diagram.mmd`, `fig-4-2-c4-container-diagram.mmd` | 1.4 | Khôi | 11-06 |
| DRW-09 | Fig 4.4 C4 component diagram: the app in three layers with CMP-01–CMP-26. Redraw in draw.io under the same file name only if the Mermaid export is hard to read | Mermaid (source ready) | `figures/src/fig-4-4-c4-component-diagram-app.mmd` | 1.4 | Khôi | 11-06 |
| DRW-10 | Fig 4.3 Host-authoritative network model (who decides what) | Mermaid (source ready) | `figures/src/fig-4-3-host-authoritative-network-model.mmd` | 1.4 | Khôi | 11-06 |
| DRW-11 | Figs 4.5–4.10 sequence diagrams SD-1–SD-6 (Relay room, one shot, bot cycle, offline sync, connection lost, LAN room) | Mermaid (source ready) | `figures/src/fig-4-5-sd-1-create-join.mmd`, `fig-4-6-sd-2-one-shot.mmd`, `fig-4-7-sd-3-bot-decision.mmd`, `fig-4-8-sd-4-match-result.mmd`, `fig-4-9-sd-5-connection-lost.mmd`, `fig-4-10-sd-6-host-join.mmd` | 1.4 | Khôi | 11-06 |
| DRW-12 | Figs 4.11–4.13 state diagrams ST-1 bot FSM, ST-2 match phases, ST-3 ship and pilot | Mermaid (source ready) | `figures/src/fig-4-11-st-1-bot-finite.mmd`, `fig-4-12-st-2-match-phases.mmd`, `fig-4-13-st-3-ship-pilot.mmd` | 1.4 | Khôi | 11-06 |
| DRW-13 | Figs 5.1–5.2 ERD of the backend database (PK, FK, crow's-foot cardinality) and data model on the phone. If the Mermaid export is hard to read, redraw in dbdiagram.io under the same file name | Mermaid (source ready) | `figures/src/fig-5-1-erd-backend-database.mmd`, `fig-5-2-data-model-phone.mmd` | 1.5 | Khôi | 11-07 |
| DRW-14 | Fig 5.3 upload states of a match record (offline-first sync) | Mermaid (source ready) | `figures/src/fig-5-3-upload-states-match-record.mmd` | 1.5 | Khôi | 11-07 |
| DRW-15 | Fig 6.1 Navigation map of SCR-01–SCR-19 | Mermaid (source ready) | `figures/src/fig-6-1-navigation-map-screens.mmd` | 1.6 | Khôi | 11-07 |
| DRW-16 | Figs 6.2–6.6 user flows: main flow from launch to the end of a match, then the online, Practice/LAN, in-match and profile/settings/history/leaderboard flows with their error branches. Export the Mermaid; redraw in Figma or draw.io under the same file names only if an export is hard to read | Mermaid (source ready) | `figures/src/fig-6-2-main-user-flow-from.mmd`, `fig-6-3-online-room-flow-error.mmd`, `fig-6-4-practice-lan-flow-error.mmd`, `fig-6-5-match-flow-from-countdown.mmd`, `fig-6-6-profile-settings-history-leaderboard.mmd` | 1.6 | Khôi | 11-05 |
| DRW-17 | Fig 6.7 lo-fi wireframes (grey boxes, drawn digitally with AI help, choices confirmed by Khôi; done 2026-11-07): SCR-17, SCR-18, Practice setup, delete confirmation, title screen with the new HISTORY / LEADERBOARD row; 2–3 variants each, the chosen one marked. Saved as `figures/fig-6-7-low-fidelity-wireframes-key.png` | HTML, exported with Chrome | Chapter 6 section 6.3 | 1.6 | Khôi | 11-04 |
| DRW-18 | Fig 6.8 design system sheet: tokens of chapter 6 Tables 6.5–6.7 (colours, type scale, spacing, sizes, motion) as Figma variables named like the tokens, and every component state of Table 6.8. Saved as `figures/fig-6-7-design-system-sheet.png` | Figma | Chapter 6 section 6.4 (values from `PixelUI.cs`) | 1.6 | Khôi | 11-05 |
| DRW-19 | **Figs 6.9–6.27 hi-fi mockups, one board per screen SCR-01–SCR-19** with every frame of chapter 6 Table 6.29 (loading, empty, error and the other states, exact messages of section 6.5). Rebuild each DRW-24 screenshot as Figma frames, then add the missing states and SCR-17/SCR-18. Saved as `figures/fig-6-8-mockup-scr-01-title.png` … `fig-6-25-mockup-scr-18-leaderboard.png` (full list in chapter 6 section 6.6) | Figma | DRW-24, DRW-18 | 1.6 | Khôi | 11-08 |
| DRW-20 | **Clickable prototype** linking the DRW-19 frames along prototype flows P-1–P-6 (chapter 6 Table 6.30). Share it as "Anyone with the link can view", open the link in a signed-out browser to check that the lecturer can see it, and paste it into chapter 6 section 6.7 | Figma prototype | DRW-19 | 1.6 | Khôi | 11-08 |
| DRW-21 | Accessibility and Material/HIG evidence: re-check on the DRW-19 frames the ratios chapter 6 computed (Tables 6.33–6.34, text ≥ 4.5:1, non-text ≥ 3:1), the six ship tints in a colour-blind simulator (Table 6.36), touch targets ≥ 48 dp (144 reference units, Table 6.35) and the left-handed layout. Fix failures in the frames, or list them as deviations with a reason in chapter 6 | WebAIM contrast checker, Figma plugin | DRW-18, DRW-19 | 1.6 | Khôi | 11-08 |
| DRW-22 | HCMUT logo for the cover, saved as `figures/logo-hcmut.png` | PNG | — | Cover | Khôi | 11-04 |
| DRW-23 | Slide visuals: 3–4 gameplay screenshots, saved as `figures/slide-gameplay.png` and the mockup slides' files | From DRW-24 | Build | Slides | Khôi | 11-09 |
| DRW-24 | Screenshots of every screen that exists in the build, on a phone in landscape, plus 3–4 gameplay moments | Phone screenshots | Build | 1.6, slides | Khôi | 11-04 |
| DRW-25 | Figs 1.1 and 1.5: elicitation process and core loop | Mermaid (source ready) | `figures/src/fig-1-1-elicitation-process-from-sources.mmd`, `fig-1-5-core-loop-shoot-move.mmd` | 1.1 | Khôi | 11-07 |

Count: about 30 figures plus 18+ mockup frames. DRW-08–DRW-16 come from the agent as Mermaid text; Khôi's job is to check them against the code and export the images. Chapter 6 (written 2026-11-04) holds the file name of every DRW-15–DRW-19 image, and the slides already point at Figures 6.2, 6.10, 6.18 and 6.20.

## WRT: Write (agent drafts, Hưng reviews)

| ID | Chapter | Command | Waits for | Owner | Due |
| --- | --- | --- | --- | --- | --- |
| WRT-01 | 3 Non-functional requirements, with the outside standards (Android vitals, Google Play target API, WCAG 2.2, OWASP MASVS, ISO/IEC 25010) | `/a01-chapter 3` | COL-06, COL-09, COL-10, COL-11 (numbers can come later) | Hưng | 11-04 |
| WRT-02 | 4 Architecture | `/a01-chapter 4` | — | Hưng | 11-05 |
| WRT-03 | 5 Data and API | `/a01-chapter 5` | — | Hưng | 11-06 |
| WRT-04 | 6 UI/UX text and screen specs | `/a01-chapter 6` | DRW-16 (images can come later) | Hưng | 11-06 |
| WRT-05 | 1 Problem analysis: drafted 2026-11-04 with every data slot marked; fill sections 1.5–1.7, Tables 1.1, 1.3, 1.20–1.23, 1.29 from the data | `/a01-chapter 1` | COL-02–COL-05 | Hưng | 11-08 |
| WRT-06 | 7 Traceability, consistency check, mock grading: drafted 2026-11-04 (matrices, 18 defects fixed in their chapters, glossary, work list for A02, executive summary); re-run after the team data arrives so the matrices, Table 7.6 and the summary pick up the survey, interview and usability results | `/a01-chapter 7` | All chapters, REP-02 results in section 6.11 | Hưng | 11-09 |
| WRT-07 | Revise chapter 2: apply the COL-08 comments and check every user story against INVEST (Independent, Negotiable, Valuable, Estimable, Small, Testable); an acceptance criterion that cannot be measured is rewritten | `/a01-chapter 2` (review mode) | COL-08 | Hưng | 11-05 |

REP-02 and WRT-06 fall on the same day: run the usability test in the morning of 11-09 at the latest, so chapter 6 is final before chapter 7 assembles the report. If the prototype is late, write section 6.11 from the COL-03 playtests and add the prototype test afterwards.

## REP: Report, Slides, Submission

| ID | Task | Owner | Due |
| --- | --- | --- | --- |
| REP-01 | After each chapter: `node deliverables/a01/report/tools/build.mjs`, then compile `main.tex` and `slides.tex` with pdfLaTeX (TeX Live) | Team, to split | ongoing |
| REP-02 | Usability test of the prototype with 5 people: completion rate, time per task, misclicks, Nielsen heuristics pass/fail. Huy is the natural choice, having moderated the COL-03 sessions; not Khôi, since a designer should not test their own design | Team, to split | 11-09 |
| REP-03 | Every member fills "Checked and understood by" in `ai-usage-log.md` for the rows they reviewed (no `pending` left) | All | 11-09 |
| REP-04 | Check every reference in `deliverables/a01/report/bib/references.bib` (year, URL), including the standards cited in chapter 3 | Team, to split | 11-09 |
| REP-05 | Slides: each member fills and presents the slides of their own chapters (one member puts them together); rehearse once with a timer. Only if COL-01 confirms that A01 has a presentation | Team, to split | 11-10 |
| REP-06 | Final PDF, submit, tag the commit | Team, to split | 11-10 |
| REP-07 | A person (not the agent) proofreads the English of the whole PDF: spelling, the same term everywhere (glossary in 7.3), every figure and table referenced in the text. Crossed: each member reads parts they did not write; who reads what is set when REP is split | Team, to split | 11-10 |

## Per Member, by Day

Each member's tasks in the order they fall due. The REP tasks are listed once at the end until they are split.

**Huy — collect and ask (COL)**

| Due | Tasks |
| --- | --- |
| 11-03 (today) | COL-01 ask the lecturer; send the Google Form (COL-02) and book the 5 interviews (COL-03); COL-10 Target API 36; COL-06 test devices; COL-07 team info |
| 11-05 | COL-02 ≥ 30 responses, CSV to Khôi, `results.md`; COL-08 wrong numbers collected from every member, list to Hưng |
| 11-06 | COL-03 5 interviews and `interview-notes.md`; COL-04 competitors and COL-05 market figures (to Khôi and Hưng); COL-09 measurements; COL-11 Data safety table (to Hưng) |

**Khôi — draw (DRW)**

| Due | Tasks |
| --- | --- |
| 11-04 | DRW-24 build screenshots; DRW-17 lo-fi wireframes; DRW-06, DRW-07 export; DRW-22 logo |
| 11-05 | DRW-16 user flows; DRW-18 design system (Hưng needs both for chapter 6) |
| 11-06 | DRW-01 survey charts; DRW-08–DRW-12 check and export from Hưng's chapter 4 draft |
| 11-07 | DRW-02 personas, DRW-03 competitor screens, DRW-04 SWOT slide, DRW-05 USP; DRW-13, DRW-14, DRW-15, DRW-25 export |
| 11-08 | DRW-19 hi-fi mockups with all states; DRW-20 clickable prototype (shared link checked); DRW-21 accessibility and Material/HIG check |
| 11-09 | DRW-23 slide visuals, only if there is a presentation |

**Hưng — write (WRT)**

| Due | Tasks |
| --- | --- |
| 11-04 | WRT-01 chapter 3 draft (numbers later); start WRT-02 so Khôi gets the diagram sources early |
| 11-05 | WRT-02 chapter 4; WRT-07 revise chapter 2 with Huy's list |
| 11-06 | WRT-03 chapter 5; WRT-04 chapter 6 text and screen specs |
| 11-07 | WRT-01 numbers filled in from COL-09 and COL-11 |
| 11-08 | WRT-05 chapter 1 |
| 11-09 | WRT-06 chapter 7 and mock grading |

**Whole team — REP (to split later)**

| Due | Tasks |
| --- | --- |
| ongoing | REP-01 rebuild and compile after each chapter |
| 11-09 | REP-02 usability test (morning; not run by Khôi, since a designer should not test their own design); REP-03 every member's AI log names; REP-04 references |
| 11-10 | REP-07 cross-reading; REP-05 if there is a presentation; REP-06 final PDF and submission |

Biggest risks: for Huy, fewer than 30 survey responses (send the form today and share it in several groups); for Khôi, the load, the largest of the three: 25 DRW IDs including 18 mockups with their states, while the chapter 1 figures and the chapter 4–6 exports fall on 11-06 and 11-07 (if Khôi falls behind, the Mermaid exports DRW-08–DRW-15 are the easiest to hand to whoever is free); for Hưng, chapters 1, 6 and 7 wait on Huy's data and Khôi's figures, so chapters 3–5 come first. Everyone commits their own work (see "Commits").

# A01 Task Split: What to Draw, What to Do

> Made on 2026-11-02, after chapters 0 and 2 were written; revised the same day after checking every task against the CO3043 rubric and outside standards. Deadline assumed **2026-11-10** (not confirmed; task COL-01 confirms it).
> The team has **3 members**, with the roles of `a01-plan.md`: **TV1** requirements, **TV2** architecture and data, **TV3** UI/UX. The shared work is split so the three loads are close: TV3 does only the Figma work and chapter 6, the largest single workload; TV1 talks to the lecturer, runs every session with real people (survey, interviews, usability test) and writes chapter 7; TV2 reviews the agent-drafted chapters 3–5, takes the build screenshots, and owns the LaTeX report, team info, references, slides and submission. Put names next to the roles in Table 1 before sharing.
> Task IDs: **COL** collect and ask, **DRW** draw, **WRT** write, **REP** report, slides and submission (e.g. DRW-06). File names follow "Naming" in `latex/README.md`.
> "Agent" means a Claude Code session with `/a01-chapter N`; the member named as owner reviews the result and is the one who presents it.

**Table 1 — Who is who** (`TODO(team)`)

| Role | Member | Student ID | Owns chapters | Shared work |
| --- | --- | --- | --- | --- |
| TV1 | | | 1, 7 (and checks 2) | Contact with the lecturer, survey, interviews, usability test |
| TV2 | | | 3, 4, 5 | Build screenshots, LaTeX report, team info, references, slides, submission |
| TV3 | | | 6 | Figma: design system, mockups, prototype |

## Critical Path

Chapters 2–5 can be written by an agent from the code today. **Chapter 1 (15 points) waits for survey and interview data, and chapter 6 (15 points) waits for Figma mockups.** These two are the only places the team can lose 30 points, so tasks COL-02–COL-04, DRW-17–DRW-20 and DRW-24 start today.

For 1.1 the lecturer must see the evidence itself, not only the questions: the raw survey results and the interview notes go into Appendices E and F (COL-02, COL-03). Without them chapter 1 reads as assumed, which the rubric grades as Satisfactory.

## Commits (individual factor)

The individual grade is the team grade × 0.8–1.2, based partly on Git contribution. Each member commits their own work on their own `feat/*` branch and opens a PR into `dev`: exported figures, mockup images, survey results, interview notes, and the fixes from reviewing their chapters. Nobody commits a teammate's files for them.

## COL: Collect and Ask (start today)

| ID | Task | Output | For | Owner | Due |
| --- | --- | --- | --- | --- | --- |
| COL-01 | Ask the lecturer: file format, page limit, deadline, whether there is a presentation, its length and date, whether a template is required. Ask also for the slides of the later chapters (use case template, architecture, API, security), since only Chapters 1–2 are summarized | Answers recorded in `course/CO3043-rubric.md` "Gaps to Verify"; slides summarized in `course/CO3043-lecture-notes.md` | Whole A01 | TV1 | 11-03 |
| COL-02 | Send the Google Form, collect **≥ 30** responses, export CSV | `a01/survey/results.md`: collection period and n, one table per question (count and %), open answers grouped by theme; becomes Appendix E | 1.1 | TV1 | 11-05 |
| COL-03 | 5 interviews with a playtest, using the script | `a01/survey/interview-notes.md`: one section per person P1–P5 (no real names) with profile, consent, answers, quotes, and each playtest task's result and time; becomes Appendix F | 1.1 (and section 6.11) | TV1 | 11-06 |
| COL-04 | Play Astro Party, Mini Militia, Brawl Stars 30 min each; screenshots of menus, lobby, HUD | `figures/competitors/` | 1.1 | TV1 | 11-06 |
| COL-05 | Market figures with sources (GSMA Mobile Economy, DataReportal Digital 2025 Vietnam) | Numbers + URLs | 1.1 | TV1 | 11-06 |
| COL-06 | Test devices: model, Android version, RAM; at least one Android 8.x phone or emulator | Table for chapter 3 | 1.3 | TV2 | 11-05 |
| COL-07 | Team names, student IDs, roles, contribution % | `latex/frontmatter/team.tex`, `latex/frontmatter/cover.tex` | Cover, individual factor | TV2 | 11-04 |
| COL-08 | Read the acceptance criteria of chapter 2 for the code you wrote; report any wrong number | Comments to TV1 | 1.2, A02 | All | 11-05 |
| COL-09 | Measure today's build on the COL-06 phones: cold start (`adb shell am start -S -W`), FPS in a match with 4 bots, APK size, time from tap to match start, Relay round-trip time, battery drop over a 10-minute match | Table for chapter 3 (baseline next to each NFR threshold) | 1.3 | TV2 | 11-06 |
| COL-10 | In the Unity Editor, check that Player Settings can set Minimum API Level 26 and Target API Level 36 (Google Play requires API 36 for new apps and updates since 2026-08-31) with Unity 6000.3 and the installed Android SDK | Yes/no and the SDK version, for NFR-08 | 1.3 | TV2 | 11-04 |
| COL-11 | List every data type each Unity service in use (Authentication, Lobby, Relay) and the backend send off the device, from Unity's "Data safety requirements" pages | Table for chapter 3 (NFR-19, Google Play Data safety) | 1.3 | TV2 | 11-05 |

## DRW: Draw

Diagrams with a text source (PlantUML, Mermaid) are drafted by the agent inside the chapter; the owner checks them against the code and exports the image. Export at 2× or as PDF/SVG→PDF, and save as `docs/en/a01/latex/figures/fig-<chapter>-<n>-<slug>.png` (or `.pdf`) so the report picks it up by itself. The name is the one the source file in `figures/src/` already has (`<slug>` = the first words of the caption); for a figure with no text source, take the caption the same way, e.g. Figure 1.3 "SWOT of Astro Clash" → `fig-1-3-swot.png`.

| ID | Figure | Tool | Source | For | Owner | Due |
| --- | --- | --- | --- | --- | --- | --- |
| DRW-01 | Survey charts, one per key question (8–10) | Google Forms / Sheets | COL-02 | 1.1 | TV1 | 11-06 |
| DRW-02 | 2–3 persona cards (photo icon, demographics, goals, pain points, phone usage) | Figma or Canva | COL-02, COL-03 | 1.1 | TV1 | 11-07 |
| DRW-03 | Competitor comparison table with screenshots | Table in the report + COL-04 images | COL-04 | 1.1 | TV1 | 11-07 |
| DRW-04 | SWOT 2×2, ending with a strategic move | Figma / draw.io | Chapter 1 | 1.1 | TV1 | 11-07 |
| DRW-05 | USP Venn (our strengths, players' wants, competitors' strengths; winning zone) | Figma / draw.io | Chapter 1 | 1.1 | TV1 | 11-07 |
| DRW-06 | Fig 2.1 Use case diagram | PlantUML (source ready) | `figures/src/fig-2-1-use-case-diagram.puml` | 1.2 | TV2 | 11-04 |
| DRW-07 | Fig 2.2 Impact/Effort matrix | Mermaid (source ready) | `figures/src/fig-2-2-impact-effort-remaining-work.mmd` | 1.2 | TV2 | 11-04 |
| DRW-08 | Overall architecture as C4 levels: system context, then containers (phone app, Unity Lobby/Relay, LAN host, Supabase, LLM dashed) | draw.io or Mermaid | Chapter 4 | 1.4 | TV2 | 11-06 |
| DRW-09 | In-app three-layer architecture mapped to real folders (CMP-01–CMP-23), the C4 component level of the app | draw.io | Chapter 4 | 1.4 | TV2 | 11-06 |
| DRW-10 | Host-authoritative network model (who decides what) | Mermaid | Chapter 4 | 1.4 | TV2 | 11-06 |
| DRW-11 | 5 sequence diagrams SD-1–SD-5 (Relay room, one shot, bot cycle, offline sync, connection lost) | Mermaid | Chapter 4 | 1.4 | TV2 | 11-06 |
| DRW-12 | 3 state diagrams ST-1 bot FSM, ST-2 match phases, ST-3 ship → pilot | Mermaid | Chapter 4 | 1.4 | TV2 | 11-06 |
| DRW-13 | ERD with keys and cardinality | Mermaid / dbdiagram.io | Chapter 5 | 1.5 | TV2 | 11-07 |
| DRW-14 | Offline-first sync flow of a match record | Mermaid | Chapter 5 | 1.5 | TV2 | 11-07 |
| DRW-15 | Navigation map of SCR-01–SCR-18 | Mermaid (drafted in chapter 6) | Chapter 6 | 1.6 | TV2 | 11-07 |
| DRW-16 | User flows: launch → name → Practice/LAN/Online → room → match → result, with error branches | Figma / draw.io | Chapter 6 outline | 1.6 | TV3 | 11-05 |
| DRW-17 | Lo-fi wireframes on paper, photographed | Paper | — | 1.6 | TV3 | 11-04 |
| DRW-18 | Design system sheet: palette, VT323 type scale, 8-unit grid, button states (default, pressed, disabled, error, empty) | Figma | Colours from `PixelUI.cs` | 1.6 | TV3 | 11-05 |
| DRW-19 | **Hi-fi mockups of SCR-01–SCR-18**, plus loading, empty and error states. Rebuild each DRW-24 screenshot as Figma frames, then add the missing states and SCR-17/SCR-18 | Figma | DRW-24 | 1.6 | TV3 | 11-08 |
| DRW-20 | **Clickable prototype** linking the DRW-19 frames along the DRW-16 flows. Share it as "Anyone with the link can view" and open the link in a signed-out browser to check that the lecturer can see it | Figma prototype | DRW-19 | 1.6 | TV3 | 11-08 |
| DRW-21 | Accessibility and Material/HIG evidence: text contrast ≥ 4.5:1 and non-text contrast ≥ 3:1 (icons, HUD, joysticks, button borders; WCAG 2.2), colour-blind simulation of the 8 player colours, and a check of the DRW-19 frames for touch targets ≥ 48 dp and the left-handed layout. Fix failures in the frames, or list them as deviations with a reason in chapter 6 | WebAIM contrast checker, Figma plugin | DRW-18, DRW-19 | 1.6 | TV3 | 11-08 |
| DRW-22 | HCMUT logo for the cover, saved as `figures/logo-hcmut.png` | PNG | — | Cover | TV2 | 11-04 |
| DRW-23 | Slide visuals: 3–4 gameplay screenshots, saved as `figures/slide-gameplay.png` and the mockup slides' files | From DRW-24 | Build | Slides | TV2 | 11-09 |
| DRW-24 | Screenshots of every screen that exists in the build, on a phone in landscape, plus 3–4 gameplay moments | Phone screenshots | Build | 1.6, slides | TV2 | 11-04 |

Count: about 30 figures plus 18+ mockup frames. DRW-08–DRW-15 come from the agent as Mermaid text; the owner's job is to check them against the code and export the images.

## WRT: Write (agent drafts, owner reviews)

| ID | Chapter | Command | Waits for | Owner | Due |
| --- | --- | --- | --- | --- | --- |
| WRT-01 | 3 Non-functional requirements, with the outside standards (Android vitals, Google Play target API, WCAG 2.2, OWASP MASVS, ISO/IEC 25010) | `/a01-chapter 3` | COL-06, COL-09, COL-10, COL-11 (numbers can come later) | TV2 | 11-04 |
| WRT-02 | 4 Architecture | `/a01-chapter 4` | — | TV2 | 11-05 |
| WRT-03 | 5 Data and API | `/a01-chapter 5` | — | TV2 | 11-06 |
| WRT-04 | 6 UI/UX text and screen specs | `/a01-chapter 6` | DRW-16 (images can come later) | TV3 | 11-06 |
| WRT-05 | 1 Problem analysis | `/a01-chapter 1` | COL-02–COL-05 | TV1 | 11-07 |
| WRT-06 | 7 Traceability, consistency check, mock grading | `/a01-chapter 7` | All chapters, REP-02 results in section 6.11 | TV1 | 11-09 |
| WRT-07 | Revise chapter 2: apply the COL-08 comments and check every user story against INVEST (Independent, Negotiable, Valuable, Estimable, Small, Testable); an acceptance criterion that cannot be measured is rewritten | `/a01-chapter 2` (review mode) | COL-08 | TV1 | 11-05 |

REP-02 and WRT-06 fall on the same day: run the usability test in the morning of 11-09 at the latest, so chapter 6 is final before chapter 7 assembles the report. If the prototype is late, write section 6.11 from the COL-03 playtests and add the prototype test afterwards.

## REP: Report, Slides, Submission

| ID | Task | Owner | Due |
| --- | --- | --- | --- |
| REP-01 | After each chapter: `node docs/en/a01/latex/tools/build.mjs`, then compile `report.tex` and `slides.tex` with pdfLaTeX (TeX Live) | TV2 | ongoing |
| REP-02 | Usability test of the prototype with 5 people: completion rate, time per task, misclicks, Nielsen heuristics pass/fail. TV1 runs it because TV1 already moderates the COL-03 sessions, and a designer should not test their own design | TV1 | 11-09 |
| REP-03 | Every member fills "Checked and understood by" in `ai-usage-log.md` for the rows they reviewed (no `pending` left) | All | 11-09 |
| REP-04 | Check every reference in `latex/references.bib` (year, URL), including the standards cited in chapter 3 | TV2 | 11-09 |
| REP-05 | Slides: each member fills and presents the slides of their own chapters (TV2 puts them together); rehearse once with a timer. Only if COL-01 confirms that A01 has a presentation | All | 11-10 |
| REP-06 | Final PDF, submit, tag the commit | TV2 | 11-10 |
| REP-07 | A person (not the agent) proofreads the English of the whole PDF: spelling, the same term everywhere (glossary in 7.3), every figure and table referenced in the text. Crossed: TV1 reads chapters 3–6, TV2 reads 1, 2 and 7, TV3 reads the front matter and appendices | All | 11-10 |

## Per Member, by Day

Each member's tasks in the order they fall due. "All" tasks appear in every list.

**TV1 — requirements (chapters 1, 7; checks 2)**

| Due | Tasks |
| --- | --- |
| 11-02 (today) | Send the Google Form (COL-02), book the 5 interviews (COL-03) |
| 11-03 | COL-01 ask the lecturer |
| 11-05 | COL-02 ≥ 30 responses and `results.md`; COL-08; WRT-07 revise chapter 2 |
| 11-06 | COL-03 5 interviews and `interview-notes.md`; COL-04 competitors; COL-05 market figures; DRW-01 survey charts |
| 11-07 | DRW-02 personas, DRW-03 competitor table, DRW-04 SWOT, DRW-05 USP; WRT-05 chapter 1 |
| 11-09 | REP-02 usability test (morning); WRT-06 chapter 7 and mock grading; REP-03 |
| 11-10 | REP-07 read chapters 3–6; REP-05 if there is a presentation |

**TV2 — architecture and data (chapters 3, 4, 5), report and submission**

| Due | Tasks |
| --- | --- |
| 11-04 | DRW-24 build screenshots (TV3 needs them for DRW-19); COL-07 team info; COL-10 API levels; DRW-06, DRW-07 export; DRW-22 logo; WRT-01 chapter 3 |
| 11-05 | COL-06 test devices; COL-11 data safety table; COL-08; WRT-02 chapter 4 |
| 11-06 | COL-09 baseline measurements; WRT-03 chapter 5; DRW-08–DRW-12 export |
| 11-07 | DRW-13, DRW-14, DRW-15 export |
| 11-09 | DRW-23 slide visuals; REP-04 references; REP-03 |
| 11-10 | REP-07 read chapters 1, 2, 7; REP-05 if there is a presentation; REP-06 final PDF and submission |
| ongoing | REP-01 rebuild and compile after each chapter |

**TV3 — UI/UX (chapter 6)**

| Due | Tasks |
| --- | --- |
| 11-04 | DRW-17 paper wireframes |
| 11-05 | DRW-16 user flows; DRW-18 design system; COL-08 |
| 11-06 | WRT-04 chapter 6 text and screen specs |
| 11-08 | DRW-19 hi-fi mockups with all states; DRW-20 clickable prototype (shared link checked); DRW-21 accessibility and Material/HIG check |
| 11-09 | REP-03 |
| 11-10 | REP-07 read front matter and appendices; REP-05 if there is a presentation |

Biggest risks: for TV1, fewer than 30 survey responses (send the form today and share it in several groups); for TV3, the 18 mockups with their states (DRW-24 screenshots on 11-04 save most of the drawing). Everyone commits their own work (see "Commits").

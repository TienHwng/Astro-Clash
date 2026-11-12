---
name: a01-chapter
description: Write one part of the A01 specification document (CO3043) to the Excellent band of its rubric criterion. Takes a chapter number - 0 builds the outline and master ID table, 1-6 write the chapter for criteria 1.1-1.6, 7 writes the traceability chapter, assembles the whole document and runs a mock grading pass. Use when the user runs /a01-chapter N or asks to write, redo or review an A01 chapter.
---

# A01 Chapter: Write One Part of the Specification

A01 is one document with one chapter per CO3043 criterion (`docs/en/a01-plan.md`). Goal: Excellent (90–100%) on every criterion. A02 is graded against this document, so everything written here becomes an acceptance standard.

## 1. Pick the Part

The argument is the chapter number `0`–`7`. If it is missing or unclear, ask which one. Do one chapter per session; tell the user to open a new session for the next one.

| N | Part | Criterion | Points | File |
| --- | --- | --- | --- | --- |
| 0 | Outline, master ID table, survey tools | all | — | `docs/en/a01/outline.md`, `docs/en/a01/survey/` |
| 1 | Problem analysis, requirements elicitation | 1.1 | 15 | `docs/en/a01/ch1-problem-analysis.md` |
| 2 | Functional requirements | 1.2 | 20 | `docs/en/a01/ch2-functional-requirements.md` |
| 3 | Non-functional requirements, mobile constraints | 1.3 | 10 | `docs/en/a01/ch3-non-functional-requirements.md` |
| 4 | System architecture | 1.4 | 20 | `docs/en/a01/ch4-architecture.md` |
| 5 | Data and API | 1.5 | 10 | `docs/en/a01/ch5-data-and-api.md` |
| 6 | UI/UX and mockups | 1.6 | 15 | `docs/en/a01/ch6-ui-ux.md` |
| 7 | Traceability, document quality, assembly | 1.7 | 10 | `docs/en/a01/ch7-traceability.md`, `docs/en/a01/A01-full.md` |

Suggested order: 0 → 2 → 3 → 4 → 5 → 6 → 1 (once survey data is in) → 7.

## 2. Read Before Writing

- Always: `docs/en/course/CO3043-rubric.md` (the row for this criterion, word for word), `docs/en/a01-plan.md` (this chapter's checklist and "Traps That Lose Points"), `docs/en/course/CO3043-lecture-notes.md` (use the lecturer's terms), `docs/en/decisions.md`.
- Chapters 1–7: `docs/en/a01/outline.md`. If it does not exist, stop and tell the user to run `/a01-chapter 0` first.
- Then only what the chapter needs: `ai-features.md` and `game-design.md` (2, 3), `current-state.md` and the real code in `Assets/Scripts/` (2, 4, 5), `art-direction.md` (6), the survey results in `docs/en/a01/survey/` (1), every `docs/en/a01/*.md` (7).
- `docs/en/course/CO3045-game-knowledge.md`, section "Weaving Game Knowledge into CO3043", for the depth this chapter may add.

## 3. Rules for Every Chapter

- **Cover every phrase of the Excellent column** for this criterion. Do not stop at Satisfactory-level content.
- **Use the IDs from the master table** in `outline.md` (FR, NFR, UC, US, SCR, CMP, API). A new item gets a new ID added to that table in the same change; never renumber existing IDs.
- **Never invent evidence.** Survey numbers, interview quotes, measured FPS or APK size, Figma links and screenshots come from the team. Where they are missing, write `TODO(team): <what is needed, who, how>` and list it in the report.
- **Match the real code.** Components, classes and flows must exist in `Assets/Scripts/` or be clearly marked as planned. Where the code and the spec disagree (see "Still Missing Compared to the Plan" in `current-state.md`), list the gap in the report and ask the user which side changes. Do not paper over it.
- **Do not decide open proposals.** If the chapter depends on an item in "Proposals Awaiting Confirmation" in `decisions.md`, offer one option with a reason and ask. Record the answer as a row in `decisions.md` and its copy in `docs/vi/`.
- **Must is a promise.** Only mark Must what will certainly pass its acceptance criteria in A02.
- **Game knowledge (CO3045)** goes inside this chapter, after the criterion is fully met, never as its own chapter.
- **Diagrams as code:** PlantUML for use case diagrams (Mermaid has none); Mermaid for sequence, state, flow, ER and architecture diagrams. Number every figure and table (`Figure 4.2`, `Table 2.1`).
- **Language:** the one recorded in `outline.md`. If none is recorded yet, ask the user before writing.
- **Write for the reader of the submitted report**, who has no repo: refer to chapters, sections and appendices (decision log = Appendix B, AI usage = Appendix A, work before A02 = section 7.4), never to files such as `decisions.md` or `outline.md`. Authoring notes go in a blockquote before the first `##` heading; the LaTeX build drops it.
- **Captions** go on their own line right before the table or diagram: `**Table 4.2 — Title** (optional note)`, `**Figure 4.1 — Title**`. The LaTeX converter (`deliverables/a01/report/tools/md2tex.mjs`) turns them into numbered captions and writes each PlantUML/Mermaid block to `deliverables/a01/figures/src/fig-<chapter>-<n>-<slug>`.

## 4. What Each Chapter Must Contain

- **0 — Outline.** Read all documents and the code. List every docs-vs-code conflict and every open proposal, each with a suggested option, and ask the user. Propose MoSCoW, checking each Must against the code and the work left before A02. Build the master ID table, with each CMP tied to a real class or folder. Write the outline of chapters 1–7 and the appendix, noting for each section which Excellent phrase it serves and which need real data from the team. Write a Google Form (about 15 questions) and a 5-person interview script into `docs/en/a01/survey/` so the team can start collecting data. Record the document language and format once the user gives them.
- **1 — Problem.** Verifiable problem statement; stakeholders; 2–3 personas (demographics, goals, pain points, mobile usage); real survey and interview results with figures and quotes, each traceable to the raw results in Appendix E and the session notes in Appendix F; competitor table and SWOT; USP derived from them; how each finding leads to an FR or NFR.
- **2 — Functional.** Use case diagram; for each UC: actors, preconditions, main flow, alternative flows, error flows, postconditions; user stories ("As a…, I want…, so that…") that pass INVEST; Given/When/Then acceptance criteria with concrete numbers; full MoSCoW table including Won't and the future directions (AI-04, AI-05).
- **3 — Non-functional.** Each NFR has a metric, threshold, measurement method and tool, test device, and the FRs it applies to. Cover performance, network and latency, offline behavior, battery, security, permissions (with when each is requested), OS versions, screen sizes, accessibility. Where an outside standard sets the bar, cite it in the threshold: Android vitals (cold start ≥ 5 s is excessive; crash rate 1.09%, ANR rate 0.47%), the Google Play target API rule, WCAG 2.2 (4.5:1 text, 3:1 non-text), OWASP MASVS v2.1 for security and privacy. Group the NFRs by the nine ISO/IEC 25010:2023 characteristics, and include the Google Play Data safety table (NFR-19).
- **4 — Architecture.** Overall diagram (app ↔ Lobby/Relay ↔ host, LAN, backend, future LLM dashed), drawn as C4 levels (context, containers, then the app's components); in-app layered architecture mapped to the real Unity folders and classes; at least 3 sequence diagrams (room via Relay, one shot synchronized through the host, bot decision loop) plus backend sync; state diagrams for the bot and the match; technology choice table with rejected options and reasons.
- **5 — Data and API.** ERD with keys and cardinality; local storage strategy (what, where, why, sync and conflict rules); API contract per endpoint (method, URL, auth, request and response JSON, error codes 400/401/429/500/503 and how the app handles each); in-game network messages (RPC, NetworkVariable) as the internal API.
- **6 — UI/UX.** Full user flow from launch to the end of a match; screen list with SCR IDs, each with its loading, empty and error states; how the design follows Material/HIG; design tokens; accessibility checklist (text contrast ≥ 4.5:1, non-text contrast ≥ 3:1, touch targets ≥ 48 dp, colorblind-safe player colors, left-handed layout; font scaling and TalkBack stated as known limits with the reason). Mockups and the clickable prototype are made by the team in Figma: write each screen's spec and leave `TODO(team)` slots for the images and the prototype link.
- **7 — Traceability and assembly.** Matrix FR → UC → US → SCR → CMP → API, plus NFR → component and test method; an empty cell is a defect to fix in its source chapter, not in the matrix. Check every chapter against the others for conflicting names, numbers and IDs. Add the glossary and section 7.4 (work committed before A02). The report is assembled by `deliverables/a01/report/main.tex` (front matter, table of contents, lists of figures and tables, appendices A–F generated from the AI usage log, decision log, survey form, interview script, survey results and interview notes); fill the executive summary in `deliverables/a01/report/frontmatter/summary.tex`, run `node deliverables/a01/report/tools/build.mjs`, and check that no `TODO(team)` box is left. Then spawn one subagent acting as a strict lecturer who grades 1.1–1.7 from the rubric only and lists every lost point; fix what it finds and grade again until nothing material is left. Export to DOCX or PDF if the format is known.

## 5. Finish

1. End the chapter file with a **Rubric check** table: each Excellent phrase → the section that meets it → status (met / `TODO(team)`).
2. Self-grade the chapter (Excellent / Good / Satisfactory / Unsatisfactory) with the reasons, and list the open TODOs and the questions for the user.
3. Run `node deliverables/a01/report/tools/build.mjs` so the LaTeX report gets the chapter and its diagram sources; add any new figure to `docs/en/a01/task-split.md` (and its `docs/vi/` copy) if a member must export it, as a `DRW-nn` task with its `fig-<chapter>-<n>-<slug>` file name; where `deliverables/a01/report/slides.tex` holds a `slide-…` placeholder for one of this chapter's figures, replace it with the figure's `fig-…` name. File and task names follow "Naming" in `deliverables/a01/report/README.md`.
4. Add a row to `docs/en/ai-usage-log.md` and its copy in `docs/vi/`, with "Checked and understood by" set to `pending`.
5. Run `/handoff` so teammates' agents know the chapter's state.
6. Do not commit or push unless the user asks.

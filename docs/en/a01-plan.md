# A01 Writing Plan (specification document, CO3043)

> Goal: 100/100 (part of the full-marks goal for A01 and A02), due around 2026-11-10 (exact date not yet confirmed).
> Collaborative checklist that can be ticked: https://claude.ai/artifact/GX2gzHyvQJ195FQunpmaV5
> Original criteria: `course/CO3043-rubric.md`.
> In Claude Code, write each chapter with `/a01-chapter N` (0 = outline and ID table, 1–7 = chapters; one chapter per session). Output goes to `docs/en/a01/`.

A01 is **one single document**. Each chapter matches exactly one criterion so the lecturer can find each item where it is graded. Every item has its own code from the start: FR-xx, NFR-xx, UC-xx, US-xx, SCR-xx, CMP-xx, API-xx.

## Chapter 1 — Problem Analysis and Requirements (1.1, 15 points)

- [ ] Concrete, verifiable problem statement
- [ ] Stakeholders: casual players, players who play with friends, room hosts, development team, service providers (Unity Gaming Services, backend)
- [ ] 2–3 personas with all 4 parts: demographics, goals, pain points, mobile usage behavior
- [ ] Real survey: Google Form with ≥ 30 people, 5 short interviews; figures and quotes in the document, form link in the appendix
- [ ] Competitor analysis: Astro Party, Brawl Stars, plus one more mobile PvP game; comparison table, SWOT
- [ ] USP derived from the winning zone

## Chapter 2 — Functional Requirements (1.2, 20 points)

- [ ] Use case diagram (actors: Player, Host, AI Bot, Backend, Unity Relay)
- [ ] Use case specification: preconditions, main flow, alternative flows, error flows, postconditions
- [ ] User stories in the "As a…, I want…, so that…" format
- [ ] Given/When/Then acceptance criteria with concrete numbers
- [ ] Complete MoSCoW table, including Won't; AI-04 AI Coach and AI-05 ML bot listed as future directions

## Chapter 3 — Non-Functional Requirements (1.3, 10 points)

- [ ] Performance (FPS, startup time, APK size)
- [ ] Network (tolerable latency, time to detect connection loss)
- [ ] Offline (Offline vs Bot needs no network)
- [ ] Battery, security, permissions, Android/iOS versions
- [ ] Every NFR has a measurement method

## Chapter 4 — System Architecture (1.4, 20 points)

- [ ] Overall diagram: App ↔ Unity Lobby/Relay ↔ Host; App ↔ LAN; App ↔ Backend (LLM shown dashed as a future direction)
- [ ] In-app architecture in 3 layers (Presentation, Domain, Data) applied to Unity
- [ ] Sequence diagrams: create/join a room via Relay; one shot synchronized through the host; the bot's decision loop
- [ ] State diagrams for the bot and the match
- [ ] Technology choice table with rejected options and reasons

## Chapter 5 — Data and API (1.5, 10 points)

- [ ] ERD: Player, PlayerSettings, Match, MatchParticipant, ShipSkin
- [ ] Local storage strategy: PlayerPrefs (settings, button layout), JSON (match history, sync queue)
- [ ] API contract: method, URL, request, sample response, error codes 400/401/429/500/503 and how the app handles each
- [ ] In-game network messages (RPC, NetworkVariable) as "internal API"

## Chapter 6 — UI/UX and Mockups (1.6, 15 points)

- [ ] Complete user flow from opening the app to the end of a match
- [ ] Hi-fi Figma mockups of every screen, pixel art but following Material principles
- [ ] Every screen has loading, empty and error states
- [ ] Clickable Figma prototype, link included in the document
- [ ] Accessibility: contrast, colorblind-safe colors, button positions adjustable for left-handed players
- [ ] Design tokens

## Chapter 7 — Traceability and Quality (1.7, 10 points)

- [ ] Matrix FR → UC → SCR → CMP, with no empty rows
- [ ] Glossary, numbered figures and tables
- [ ] Appendix: AI usage declaration, change log, survey results

## Game Knowledge Woven In

See `course/CO3045-game-knowledge.md`, section "Weaving Game Knowledge into CO3043". Game knowledge goes inside the chapter of the criterion it supports, after that criterion is fully met; it is never a separate chapter.

## 2-Week Schedule

> Superseded on 2026-11-03: the team now splits A01 by kind of work (Huy collects, Khôi draws, Hưng writes, the whole team reports); the dated tasks are in `a01/task-split.md`. The table below is the first plan, kept for the record.

| Date | TV1 (requirements) | TV2 (architecture, data) | TV3 (UI/UX) |
| --- | --- | --- | --- |
| 28/10 – 29/10 | Write and distribute Google Form | Overall diagram, technology choice table | User flow, lo-fi wireframe |
| 30/10 – 1/11 | Interviews, competitor analysis, SWOT, personas | In-app architecture, state diagram | Design tokens, palette, mood board |
| 2/11 – 4/11 | Use case diagram, use case specs, user stories, MoSCoW | Sequence diagrams, ERD | Hi-fi mockups |
| 5/11 – 7/11 | Acceptance criteria, NFRs | API contract, local storage | Error states, prototype, accessibility |
| 8/11 – 9/11 | Traceability matrix (whole team) | Cross-review | Page layout |
| 10/11 | Test-grade against the rubric, export PDF, submit | | |

## Traps That Lose Points

- Writing too many Musts (A02 criterion 2.1 requires 100% of Musts to pass).
- Fake surveys or assumed user data.
- Generic NFRs without numbers.
- Architecture with only technology names, lacking reasons and a sequence diagram.
- Mockups without error states.
- Chapters that cannot be traced to each other.
- Not declaring AI usage.

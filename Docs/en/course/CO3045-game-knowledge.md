# CO3045 Game Programming — Reference Knowledge (NOT a grading criterion)

> **Read carefully:** Astro Clash is submitted only for the **CO3043 Mobile App** course (see `AGENTS.md` and `PROJECT_BRIEF.md`). This file summarizes the materials of the Game Programming course (same lecturer) only to **weave game knowledge into A01/A02 to impress**. Do not use that course's rubric or GDD structure as the frame for the CO3043 submission.
> Checked on 2026-10-31 against: the BK-LMS page "Proposal and Grading Rubric" (last modified 2026-10-07), the Game Design Document template, Chapter 1 "Introduction" slides and Chapter 1* "Game Design Document and How to Implement the Game" slides. The original PDFs lie outside the repo (project files `course/game-dev/`).

## The Game Course at a Glance

**Course grade:** final exam 40% (multiple choice and written answers, 60 minutes) + major assignment 60%. No graded midterm or lab work.

**Learning outcomes:**
- L.O.1: apply basic knowledge, math and physics to game programming.
- L.O.2: implement a game with AI and a network mode.
- L.O.3: implement a 3D game.

**Project constraints** (otherwise free): physics implementation, an AI module, networking, a modern game engine.

**Books:** textbook Sanjay Madhav, *Game Programming Algorithms and Techniques* (2014). References: Al Sweigart, *Making Games with Python & Pygame*; Mat Buckland, *Programming Game AI By Example*; Paul V. Craven, *Program Arcade Games With Python and Pygame*; Michael Sellers, *Advanced Game Design* (Vietnamese translation, 2024).

Astro Clash already covers physics (recoil, ricochet), the AI module (host-side bots), networking (Netcode, LAN, Relay) and Unity 6. It is 2D, so it does not cover L.O.3.

## CO3045 Project Rubric (for reference only)

> Recorded so the team knows what this lecturer values in a game. Astro Clash is **not** the team's CO3045 project (decision 2026-10-31 in `Docs/en/decisions.md`), so nothing here is a requirement for this repo.

- Project grade = **60% A01 (Game Design Document)** + **40% A02 (game implementation)**; each out of 100, converted to a 10-point scale. A02 is accepted against the team's own GDD.
- Same grade bands as CO3043: Excellent 90–100%, Good 75–89%, Satisfactory 60–74%, Unsatisfactory 0–59%.

**A01 — Game Design Document (100 points)**, a single GDD from concept to production plan:

| # | Criterion | Points | Excellent | Satisfactory | Unsatisfactory |
| --- | --- | --- | --- | --- | --- |
| 1.1 | Concept and vision | 15 | Clear high concept; genre, platform, target players, USP; reference games with analysis of why | Concept and genre present, target players or USP vague | Vague idea; unclear who the game is for |
| 1.2 | Core gameplay and mechanics | 20 | Core loop diagrammed; rules, controls, player actions, win/lose conditions clear and verifiable | Gameplay described, core loop or rules lack detail | Feature list only |
| 1.3 | Game systems and balance | 15 | Progression, economy/resources, difficulty curve; balance tables (health, damage, speed...) with formulas | Systems described, numbers or formulas missing | No systems, no numbers |
| 1.4 | Level and content design | 15 | Level maps/sketches, pacing, mechanics introduced gradually; content list (levels, enemies, items) | Level list, no sketches or pacing | Levels not described |
| 1.5 | Narrative, characters and world | 10 | Setting, characters and story tied to gameplay; in-game storytelling approach defined | Story disconnected from gameplay | Missing or inconsistent |
| 1.6 | Art, audio and UI/UX direction | 10 | Mood board, style guide, palette; HUD/menu mockups and screen flow; list of sound effects and music | References present, UI mockups or audio plan missing | No visual or audio direction |
| 1.7 | Technical plan and production scope | 10 | Engine and rationale; main architecture/components; asset list; clear MVP scope; milestones and roles | Scope too broad or roles missing | No technical plan |
| 1.8 | GDD quality and consistency | 5 | Clear structure, consistent terms, illustrations, no contradictions | A few contradictions | Fragmented, hard to follow |

**A02 — Game implementation (100 points)**, accepted against the core loop, MVP scope and technical plan in the GDD:

| # | Criterion | Points | Excellent | Satisfactory | Unsatisfactory |
| --- | --- | --- | --- | --- | --- |
| 2.1 | GDD fidelity and completeness | 20 | Core loop fully playable; the whole MVP scope implemented | Core loop playable, some MVP features missing | A full gameplay loop cannot be completed |
| 2.2 | Gameplay and game feel | 20 | Responsive controls, clear feedback (effects, sound, screen shake), clear goals; players want to keep playing | Controls or feedback feel stiff | Frustrating controls; players do not know what to do |
| 2.3 | Levels and balance | 10 | Sensible difficulty curve, tutorial/onboarding, content as in the GDD, balance tuned through playtesting | Uneven difficulty | Too easy or too hard, very little content |
| 2.4 | Art, audio and UI | 10 | Visual style consistent with the GDD; music and sound effects; complete HUD, menus, win/lose screens | Basic art and UI, thin audio | Basic UI missing, no audio |
| 2.5 | Technical implementation and code quality | 15 | Clear architecture (components, state machines, scene management); correct math and physics (vectors, collisions, motion); clean code; steady Git history | Code concentrated in a few large scripts | Tangled or copied code; commits dumped at the end |
| 2.6 | Stability and performance | 10 | No crashes or soft-locks; stable frame rate on target hardware | Minor bugs that do not block play | Crashes or game-breaking bugs |
| 2.7 | Build and documentation | 5 | Runnable build (PC/WebGL/mobile); README; credits and licenses for all external assets | Instructions or asset credits missing | No runnable build |
| 2.8 | Playtest, demo and oral defense | 10 | Playtest report with players outside the team and the changes made; smooth demo; every member explains their own work | Internal playtest only; hesitant answers | No playtesting; cannot explain the code |

**Additional rules:** change log against the GDD (unexplained changes penalized under 2.1); gate: no playable build from the README caps A02 at 40/100; free/licensed external assets allowed but must be credited, and bought or downloaded assets do not count as the team's work (infringing assets are referred for misconduct); individual factor ×0.8–1.2 from peer review, Git contribution and the oral defense; AI use, **including AI-generated assets**, must be declared; late submission proposed 10% per day, max 3 days; an ungraded mid-term playtest where teams bring a core-loop prototype.

## GDD Template (from the course)

Header: game name, genre, game elements (what the player does for fun), number of players. Technical specs: 2D or 3D, camera view, platform, language, device. Gameplay: a vivid paragraph using concrete names ("the Lazarus Fighter has more armor than the Apollo Fighter", not "enemy_1 has more HP"), then an outline (opening the app, options, story synopsis, modes, game elements, levels, controls, winning, losing, end, why it is fun) and key features. Design document (the mechanics): design guidelines, game design definitions (win, lose, level transitions, main focus), a game flowchart (menu → synopsis → gameplay → player control → game over) whose objects, properties and actions are numbered and referenced from the mechanics; player definition (health, weapons, actions), player properties (each change has feedback), player rewards (power-ups and pick-ups); UI: map device controls to game actions and check that the worst layout is still playable.

## Knowledge to Show in Documents

### Chapter 1 — Introduction

**History:** 1970s arcade logic circuits (Pong, Space Invaders) → 1980s 8/16-bit CPUs and sprite chips (NES, SNES) → 1990s 3D accelerators, OpenGL, DirectX (Doom, Quake) → 2000s+ engines (Unity, Unreal, Godot) with high-level languages. Early games fought tiny memory and hardware dependence; modern engines abstract rendering, physics, sound and threading and build for many platforms.

**Modern trends:** Entity Component System instead of deep inheritance; a C++ core with C#/Python scripting; shader and GPU programming.

**Game loop:** Process Input (keyboard, mouse, gamepad, touch) → Update game state (positions, collisions, AI, timers, win/lose) → Render (clear and redraw the frame with double buffering). All three steps must fit in the frame budget: 30 FPS minimum = 33.3 ms, 60 FPS (2D standard) = 16.6 ms, ~120 FPS (smooth) = 8 ms, 144 FPS (esports) = 6.9 ms. Use **deltaTime** = current time − last time, so speed does not depend on FPS.

**Sprites:** a sprite is a 2D image for an object (character, item, bullet) with an image and a bounding rectangle. A sprite sheet packs animation frames in a grid to cut disk loads and texture switches.

**Collision:** AABB (unrotated boxes overlap only when they overlap on both axes: `Amin.x ≤ Bmax.x ∧ Amax.x ≥ Bmin.x ∧ Amin.y ≤ Bmax.y ∧ Amax.y ≥ Bmin.y`); rotated boxes are tested by projecting onto separating axes (the slide diagram); circle collision compares the distance between centers with the sum of the radii; pixel-perfect uses masks, accurate but expensive.

**Pygame:** the chapter's example framework (Sprite with `image` and `rect`, Group `update()`/`draw()`, Clock for FPS, `groupcollide`, mixer). Astro Clash uses Unity, so only the concepts carry over.

### Chapter 1* — GDD and How to Implement the Game

**GDD purpose:** one shared reference that aligns design, code, art and audio, reduces ambiguity, and supports scope, priorities and test criteria. Example: "Player defeats enemy: +10 score, screen shake, coin drop" tells the developer, artist and audio designer what to build. Four pillars: high concept (genre, platform, target player, USP); core loop, rules, controls, progression, balance; world, story, characters, levels, content; art/audio, technical requirements, scope, testing plan.

**From design to code:** nouns → entities, components, assets, data; verbs → behaviors, events, algorithms, state machines; parameters → editable configuration separate from logic (ScriptableObject); constraints → CPU/GPU, memory, network, device budgets. Example: "player collects a coin" → Coin prefab with collider, `OnTriggerEnter2D`, a `coinValue` field, at most 100 coins on screen.

**Living document:** an owner and last-updated date per section; record the reason, impact and decision behind each important change; link the backlog, mockups, builds and Definition of Done instead of copying them. Example: a playtest shows the double jump feels late, the jump buffer goes to 0.15 s, and the Movement section gets a dated entry.

**2D:** orthographic camera (size does not shrink with distance); X-Y plane, Z only for sorting or 2.5D; plan for resolution, aspect ratio and pixel density. Sorting Layers by role (Background, World, Character, FX, UI) with Order in Layer (example 0 / 10 / 20 / 30 / 100); parallax for depth. Rigidbody2D gives motion, Collider2D gives shape (Box, Circle, Capsule, Polygon, Edge); triggers detect overlap without a physical response; detection finds contact, resolution fixes velocity and position; use a fixed timestep and layer masks. Animation: frame-by-frame sprite sheets (pixel-friendly, more texture memory) or skeletal (smooth, reusable, needs rigging); an Animator state machine handles Idle/Run/Attack transitions. Optimization: Sprite Atlas (50 icons → about one draw call), texture compression per GPU, control overdraw and material count, **object pooling** for projectiles and particles.

**3D (L.O.3, not used by Astro Clash):** Transform, vectors and 4×4 matrices; local, world, view and clip spaces; render pipeline (vertex shader → rasterization → fragment shader → depth test and blending); colliders and raycasts with layer masks and **non-allocating queries when many checks run per frame**; rigging, skinning, blend trees, IK; baked vs realtime lighting and post-processing budgets; occlusion culling and LOD; profile before optimizing.

**Mockup and demo:** each prototype tests one explicit hypothesis with cheap assets; paper storyboards before the editor. Greyboxing tests scale, routes, sightlines and pacing with labeled blocks. A **vertical slice** is a small portion at near-final quality across gameplay, art, audio, UI and code, used to prove the pipeline and estimate the remaining cost; it is not a rough prototype. Demo format follows the audience: WebGL on itch.io for reach, a native build for real performance; include controls, scope, version and a feedback channel. **Playtests observe behavior before asking opinions:** give realistic tasks without explaining how, record pauses, errors, routes and time, ask neutral questions ("what did you expect to happen next?"), prioritize issues by impact and frequency, then update the GDD and backlog.

**Summary:** documentation, implementation and validation run as one loop.

## Weaving Game Knowledge into CO3043

**Rules:**
- The CO3043 rubric decides the structure, chapter order and terms of every document and report. First meet each CO3043 criterion in full; then add game knowledge as extra depth inside that criterion's section.
- Never add a chapter that exists only in a GDD (story, characters, level design) and never cite CO3045 criteria numbers. Game content goes where CO3043 already has a place for it: rules into use cases and acceptance criteria, balance numbers into acceptance criteria and NFRs, game loop and FSM into architecture.
- Use the lecturer's terms when they help ("game loop", "delta time", "finite state machine", "object pooling"), so the depth is visible during the defense.

**A01 (specification document):**

| CO3043 criterion | What CO3043 requires first | Game knowledge that adds depth |
| --- | --- | --- |
| 1.1 Problem, elicitation | Problem statement, stakeholders, personas, real surveys and interviews, competitor analysis | Reference games with an analysis of why they work (Astro Party, Brawl Stars); the core loop as part of the value proposition |
| 1.2 Functional requirements | Use case diagram and specs, user stories, testable acceptance criteria, MoSCoW | Win/lose and scoring rules as acceptance criteria with numbers; recoil, ricochet and straight-dash formulas as verifiable values; bot behavior per difficulty as acceptance criteria |
| 1.3 NFRs, mobile constraints | Measurable response time, offline behavior, security, permissions, OS versions, battery and network | Frame budget (60 FPS = 16.6 ms per frame), fixed timestep, object pooling and Sprite Atlas as the means to meet FPS and battery targets; tolerable network latency for netcode |
| 1.4 Architecture | Overall and in-app architecture, sequence diagrams for main flows, justified technology choices | Game loop (Input → Update → Render) placed in the three layers; bot and match state machines; host-authoritative sequence (input → host → clients); Unity justified against Flutter/React Native with the criteria of the lecture's comparison slide |
| 1.5 Data and API | ERD, local storage strategy, API contract with error codes | Balance parameters as ScriptableObject data separated from logic (nouns/verbs/parameters/constraints); match statistics as the data model for history and leaderboard |
| 1.6 UI/UX and mockups | User flows, hi-fi mockups (Material/HIG), loading/empty/error states, clickable prototype, accessibility | HUD and touch-control mockups mapped to game actions; game feel (hit feedback, haptics, screen shake) as micro-interactions; paper storyboard or greybox as the low-fidelity stage |
| 1.7 Traceability, quality | Requirement → use case → screen → component matrix; consistent presentation | Each game rule traced to the component and ScriptableObject field that implements it; dated design changes in `Docs/en/decisions.md` (the design as a living document) |

**A02 (implementation and defense):**

| CO3043 criterion | What CO3043 requires first | Game knowledge that adds depth |
| --- | --- | --- |
| 2.1 Completeness | Every Must and most Shoulds pass the A01 acceptance criteria | The core loop playable end to end in every connection method |
| 2.2 Architecture, code quality | Follows the designed architecture, clear layering, state management, clean code, branches/PRs | Components and state machines instead of large scripts; balance values in ScriptableObjects |
| 2.3 Implemented UI/UX | Matches mockups, loading/empty/error states, many screen sizes | Responsive controls, clear feedback (effects, sound, haptics), onboarding hints |
| 2.4 Data, integration, errors | Real backend, network loss handled, input validation, offline/cache | A clean match end when the host leaves; bots keep Offline mode playable without a network |
| 2.5 Testing | Unit tests for core logic, manual test cases mapped to acceptance criteria, results report | Unit tests for game math (lead targeting, reflection, recoil); a playtest by observation with players outside the team, written up inside the test report |
| 2.6 Security, performance | Secure keys, permissions at the right time, smooth interaction | Measured frame time on a real phone; non-allocating physics queries; pooling for bullets and effects |
| 2.7 Build, documentation | Installable APK, README with run instructions | Credits and licenses for external assets and fonts |
| 2.8 Demo, oral defense | Scripted demo; every member explains their own code | Explain the game loop, the bot FSM and the formulas in the lecturer's terms |

## Gaps to Verify (not yet summarized)

> Only Chapter 1 and Chapter 1* are summarized above. Agents: do not invent lecture content; ask the user for the slides when a topic below is needed.

- Game AI as taught: FSM details, steering behaviors, pathfinding (A*), decision or behavior trees. Needed to describe the bot (AI-01, AI-02) in the lecturer's terms.
- Networking as taught: client-server vs peer-to-peer, authority, latency, interpolation, client-side prediction. Needed for the host-authoritative design and NFR-04.
- Game physics and math as taught beyond AABB and circles: vectors, integration, reflection, impulse. Needed for recoil, ricochet and dash formulas.

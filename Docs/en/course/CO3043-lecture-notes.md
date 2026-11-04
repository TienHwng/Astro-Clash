# CO3043 Mobile App Development — Lecture Notes

> Summary of Chapter 1 and Chapter 2 of the course (lecturer Phan Trần Minh Khuê), checked against the slide PDFs on 2026-10-30, including the slides that are only images. This is the **graded course**.
> Use this file to write A01 in the language and theoretical framework the lecturer teaches. The original PDFs lie outside the repo (project files `course/app-dev/`).

## Chapter 1 — Introduction to Mobile App Development

**Learning outcomes:** the scope of mobile development, real use cases, native vs cross-platform, the three-layer architecture, and the MVP product lifecycle.

**Why mobile is a key platform:** a personal, always-on device; rich hardware (GPS, camera, sensors) enables new services; mobile is the main channel for reaching customers (App Store and Google Play since 2008).

**Mobile app vs web app vs website** (slide table, source designli.co):

| | Mobile app | Web app | Website |
| --- | --- | --- | --- |
| Access | Installed from App Store / Google Play | Runs in a browser | Runs in a browser |
| Device features | Full access (camera, GPS, motion sensors) | Limited | Mostly static content |
| Internet | Can work offline | Needed, some content cached | Required |
| Experience | Built for the OS, fast loading, gestures | App-like, behind a login | Information and brand presence |
| Ideal use | Consumer, interactive or location-based apps | SaaS, productivity, dashboards | Marketing, blogs, SEO content |

**Characteristics of mobile apps** (used as the basis for NFRs and design):
- **Short sessions, focused purpose:** frequent but brief interactions; an app should solve one clear problem or one tightly connected group of features.
- **Immediate feedback:** always give visual feedback (a loading indicator) instead of freezing.
- **Unstable networks:** 3G/4G/5G can be patchy or data-limited; payloads, caching and fast loading must be optimized.
- **Battery and resource limits:** manage CPU, RAM, GPS and sensors to avoid overheating and battery drain.

**Native and cross-platform:** Android (open ecosystem, many devices, Kotlin/Java, Google Play), iOS (closed ecosystem, Apple controls hardware and software, Swift/Objective-C, App Store). Cross-platform means one codebase for both: Flutter (Google, Dart), React Native (Meta, JavaScript/TypeScript), Kotlin Multiplatform (shared business logic). A comparison slide rates Ionic, React Native, Xamarin and Flutter on language, performance, UI, community, supported platforms and code reuse. Astro Clash uses Unity, a cross-platform engine the slides do not cover; A01 must justify that choice with the same kind of criteria.

**Three-Layer Architecture:** separates responsibilities so each layer is easier to maintain and test. The slide diagram is a generic three-tier example (Presentation tier → Business tier → Data tier → database).
- **Presentation (UI):** screens and components (Jetpack Compose/XML, SwiftUI, React Native components).
- **Business Logic (Domain):** authentication and authorization, form validation, app state management.
- **Data:** local storage (SQLite, Room, Realm) and remote sources (REST API, GraphQL, Firebase, PostgreSQL).

**Product strategy and MVP:** target the right users and their pain points; validate the hypothesis before investing heavily. An MVP is the smallest version with enough core features for early users to give feedback. Lifecycle: Idea → Prototype → MVP → User feedback → Improvement and refinement → Production release.

**Extra materials listed:** a video on how free games are designed to make money (useful for the Business Goals pillar of a game), the GSMA Mobile Economy report and the Digital 2025 overview report (sources for market figures in 1.1).

## Chapter 2 — Mobile App Design Process

**Three pillars for judging app quality:** User Experience (easy to use, intuitive UI, stable performance, real value); Security & Privacy (data protection, transparent permissions, privacy compliance); Business Goals (product vision, marketing strategy, sustainable financial plan). A weak pillar drags the whole product down: "a beautiful UI with a data leak still fails".

**Product development lifecycle** (a loop): Concept and design → Development → Production and launch → Service and support → Retirement. Design work does not stop at launch; it loops back each time a new feature is proposed.

**Idea initiation** (every answer must be concrete and testable, not "we want to help people"):
- Problem statement, target users, app category (Social, Utility, On-Demand, E-commerce, FinTech...), USP.
- Sample FreshCart: "Young urban professionals have no time to go shopping, and existing apps deliver in 2+ hours" → USP "delivery under 30 minutes, or the fee is refunded".
- **USP zones** (Venn of what our brand does well, what the consumer wants, what the competitor does well):
  - **Winning zone:** we do it well, consumers want it, competitors cannot match it. Make it bigger; this is the USP.
  - **Losing zone:** consumers want it and the competitor does it better.
  - **Risky:** all three overlap; a competitive battleground won by emotion, innovation or execution.
  - **Who cares:** we and the competitor fight over something consumers do not care about.

**User and market research:** surveys and interviews (quantitative + qualitative); direct and indirect competitors (for FreshCart, the indirect one is walking to the corner store); SWOT. The sample uses a survey of n = 150 and 10 interviews and turns one insight (speed is the main pain) into the USP.

**SWOT:** Strengths and Weaknesses are internal (features, performance, brand / battery use, complex onboarding, poor UI); Opportunities and Threats are external (new tech such as AI/5G, untapped users / new competitors, strict store policies). The sample ends with a strategic move that uses a strength to take an opportunity before a threat lands.

**Feature prioritization — Impact/Effort matrix:** Quick wins (high impact, low effort: build first), Major projects (high/high: schedule later), Fill-ins (low/low: only if time remains), Thankless tasks (low impact, high effort: avoid). Rule of thumb: clear the Quick Wins before touching Major Projects. The slide lists each feature with an Impact and an Effort rating.

**MVP and user stories:** define the core features that cannot be missing and drop the rest from the first launch (FreshCart v1 ships only Login, Browse, Cart, Checkout, Track). User story template: *As a [type of user], I want [action/goal], so that [benefit].* The format never changes.

**User flow:** the sequential path a user takes to complete a task. Every arrow is a place where the user may get confused or leave, which is what usability testing checks.

**Wireframe, Mockup, Prototype:**
- Wireframe (lo-fi): structure, layout, content hierarchy; no color, no font.
- Mockup (hi-fi): static image with color, text, icons and real branding; tapping does nothing.
- Prototype: simulates the interaction flow; clickable, but no real backend.
- Same screen, three purposes: structure → look → feel.

**Lo-fi vs hi-fi wireframes:** lo-fi (paper or basic outlines) is for fast, cheap iteration on layout logic; hi-fi (exact grid and proportions) is for handoff and stakeholder alignment. The sample compares three lo-fi checkout layouts in 15 minutes instead of three days of hi-fi work, then builds only the winner in Figma.

**User persona:** a semi-fictional user based on real research. Demographics; goals and motivations; pain points; mobile usage behavior (iOS/Android, screen time, context such as on the go or indoors). The sample has a name, age and tagline, and every design decision is tested with "would this work for her, one-handed, on a moving train?"

**Information Architecture:** hierarchical structure (tab → list → detail); bottom navigation with 3–5 items for primary views; navigation drawer for secondary utilities; modal sheets for temporary sub-tasks; search/filter for content-heavy apps; key actions persistently visible (the cart icon on every screen).

**Design system and UI kit:** design tokens (palette with hex values, a fixed type scale such as 24/16/12 sp, spacing on an 8pt grid); component library (buttons, inputs, modals, chips, bottom sheets); follow Material Design (FAB, elevation, ripple) or Human Interface Guidelines (tab bars, translucent navigation, flat depth).

**Accessibility:**
- Minimum touch target 48 × 48 dp (Android) / 44 × 44 pt (iOS).
- Minimum text contrast 4.5:1 (WCAG AA).
- Support system font scaling without breaking the layout.
- Labels for TalkBack / VoiceOver that describe the action, not just "button".
- The sample shows a before/after with measured results (mis-tap rate 22% → 3%).

**Micro-interaction:** Trigger → Rules → Feedback (visual, haptic) → Loops & Modes. Purpose: guide users, confirm actions, reduce fatigue. Under ~400 ms: fast enough to feel instant, slow enough to notice.

**Usability testing:** test the prototype before writing production code. Moderated (a facilitator observes and asks "what did you expect here?"; qualitative) and unmoderated (Maze, Useberry; quantitative: task completion rate, time on task, heatmaps, misclick rate). The sample: 8 moderated users and 40 remote users, 82% completion, 54 s average, 18% misclicks on two icons that were redesigned before coding.

**Heuristic evaluation (Nielsen's 10, mobile focus):** visibility of system status (progress bars, skeleton loaders); consistency and standards (Back and primary actions in the same place); error prevention and recovery (confirm destructive actions); flexibility and efficiency (gestures for experienced users). Each heuristic is marked pass or fail, and each failure becomes a ticket for the next design sprint.

**Design-to-engineering handoff:** spec sheet (padding, margin, font sizes, colors in dp); assets exported as vectors and at several densities (@1x/@2x/@3x, mdpi/hdpi/xhdpi); component states (Default, Hover/Pressed, Disabled, Error, Empty); design documentation (flowcharts, edge cases, offline handling, for example "if the network drops mid-checkout, show a retry banner and keep the cart").

**Extra materials listed:** a Design Thinking process video and OpenUP (a lightweight iterative development process).

## Applying This to Astro Clash's A01

| Lecture knowledge | Used for criterion |
| --- | --- |
| Problem statement, persona, survey and interviews, competitor analysis, SWOT, USP zones, market reports | 1.1 |
| User stories, MVP scope, Impact/Effort matrix (MoSCoW itself is not in Chapters 1–2) | 1.2 |
| Mobile characteristics (network, battery, short sessions, immediate feedback), Security & Privacy pillar | 1.3 |
| Three-layer architecture, native vs cross-platform comparison (to justify Unity) | 1.4 |
| Data layer (local + remote) | 1.5 |
| User flow, lo-fi/hi-fi, wireframe/mockup/prototype, IA, design tokens, accessibility, micro-interactions, component states, usability testing, heuristic evaluation | 1.6 |
| Handoff documentation, consistent terminology, links between sections | 1.7 |
| Business Goals pillar, free-to-play monetization video | 1.1 (product vision) |

## Gaps to Verify (chapters not yet summarized)

> Only Chapters 1 and 2 are summarized above. The rubric asks for several things these chapters do not teach. Agents: do not invent the lecturer's framework for the topics below; ask the user for the slides, then summarize them here.

| Topic needed | For criterion | What we need from the course |
| --- | --- | --- |
| Use case diagram, use case specification and acceptance criteria | 1.2, 2.1, 2.5 | The use case template the lecturer uses; acceptance criteria format (e.g. Given/When/Then) |
| MoSCoW prioritization | 1.2 | Whether the lecturer expects MoSCoW alongside the Impact/Effort matrix taught in Chapter 2 |
| In-app architecture (MVVM, MVI, Clean) and state management | 1.4, 2.2 | Which patterns are taught and how a game engine fits them |
| Sequence and component diagrams | 1.4 | Expected notation and level of detail |
| Data layer, ERD, local storage, offline-first, caching | 1.5, 2.4 | Recommended local storage, sync and conflict strategy |
| REST API design, error codes, authentication | 1.5, 2.4, 2.6 | API contract format, token handling |
| Security, privacy and permissions | 1.3, 2.6 | Permission timing, secure storage, secrets handling |
| Performance, battery and network constraints | 1.3, 2.6 | Metrics and how to measure them on a device |
| Testing (unit, UI, manual test cases, test report) | 2.5 | Expected tools and report format |
| Build, release and deployment (APK, signing, CI) | 2.7 | What "installable build" must include |
| Traceability matrix | 1.7 | Expected columns |

# CO3043 Mobile App Development — Assignment and Grading Criteria

> Source: the BK-LMS page "Grading Rubric — Mobile Development Course Project" by Phan Trần Minh Khuê (posted 2026-09-29, last modified 2026-10-09), checked against the PDF on 2026-10-30. This is the only grading criterion for the Astro Clash project.
> The Game course (CO3045) is **not** a grading criterion for this project.

## Assignment

The BK-LMS page "Proposal" (last modified 2026-10-09) is the whole written brief. Teams pick one of three ideas:

1. An entertainment app offering services such as video streaming, music, gaming.
2. **A mobile game.** Astro Clash takes this option.
3. An app for autistic children containing some AI modules.

- **A game must integrate AI.** The written page lists AI only under option 3, but the lecturer requires every game, in this course and in CO3045, to integrate AI. Game AI such as **bots is enough**; deeper AI (an LLM coach, machine learning) is allowed but not required. Astro Clash meets the requirement with its bots (AI-01 to AI-03 in `docs/en/ai-features.md`) and keeps deeper AI as a future direction. Every AI feature marked Must in A01 is accepted in A02 like any other Must.
- The brief does not state team size, 2D/3D, deadlines or a document format. "Team of 3" and "2D or 3D allowed" come from the lecturer, not from a written page.
- The brief says nothing about AI tools, and the rubric allows them "to the extent stated in the assignment brief", so no written limit exists; declaring every use in `docs/en/ai-usage-log.md` is still required.

## Scoring

- Project score = **50% A01** (specification document) + **50% A02** (product). Each is graded on a 100-point scale, converted to a 10-point scale.
- **A02 is graded against the team's own A01**, so A01 must be specific enough to serve as the acceptance standard.

| Level | Share of the criterion's points | Meaning |
| --- | --- | --- |
| Excellent | 90–100% | Complete, justified, at a professional document/product standard |
| Good | 75–89% | All main components present, minor gaps |
| Satisfactory | 60–74% | Basic components present but thin or unjustified |
| Unsatisfactory | 0–59% | Key components missing or seriously flawed |

The rubric describes only Excellent, Satisfactory and Unsatisfactory for each criterion. Good has no per-criterion text; use the general meaning above.

## A01 — Comprehensive Specification Document (100 points)

A single consolidated document, from requirements elicitation through system architecture and UI mockups.

| # | Criterion | Points | Excellent (90–100%) | Satisfactory (60–74%) | Unsatisfactory (<60%) |
| --- | --- | --- | --- | --- | --- |
| 1.1 | Problem analysis, requirements elicitation | 15 | Clear problem statement; stakeholders and personas; evidence of real elicitation (interviews, surveys, competitor app analysis) | Problem and users described, but mostly assumed | Vague problem; unclear who the users are or why the app is needed |
| 1.2 | Functional requirements specification | 20 | Use case diagram + use case specs / user stories with testable acceptance criteria; MoSCoW prioritization | Use cases and feature list present, but acceptance criteria or priorities missing | Disconnected features that cannot be verified |
| 1.3 | Non-functional requirements, mobile constraints | 10 | Measurable NFRs: response time, offline behavior, security, permissions, platform/OS versions, battery/network | Generic NFRs ("the app must be fast") | Missing or not mobile-relevant |
| 1.4 | System architecture design | 20 | Overall architecture (app ↔ backend ↔ external services) and in-app architecture (MVVM/Clean...); sequence diagrams for main flows; justified technology choices | Architecture diagram present but lacks justification or in-app detail | Technology names only, no design |
| 1.5 | Data and API design | 10 | ERD/data model, local storage strategy, API contract (endpoints, request/response, error codes) | Data model present, API only sketched | Missing or inconsistent with the features |
| 1.6 | UI/UX and mockups | 15 | Complete user flows; consistent hi-fi mockups following Material/HIG; loading/empty/error states; clickable prototype; accessibility considered | Main screens covered, some inconsistency or missing secondary states | Rough wireframes, key screens missing |
| 1.7 | Traceability, document quality | 10 | Requirement → Use case → Screen → Architecture component matrix; consistent, professional presentation | Reasonable structure but sections cannot be traced to each other | Fragmented, many contradictions |

## A02 — Application Implementation (100 points)

The application is accepted against the acceptance criteria and architecture the team wrote in A01.

| # | Criterion | Points | Excellent (90–100%) | Satisfactory (60–74%) | Unsatisfactory (<60%) |
| --- | --- | --- | --- | --- | --- |
| 2.1 | Completeness against the spec | 25 | 100% of Must-have and most Should-have features pass the A01 acceptance criteria | Most Must-have features done; some incomplete | Many core features missing |
| 2.2 | Architecture compliance, code quality | 20 | Follows the designed architecture, clear layering, sound state management; clean code; steady Git history with branches/PRs | Minor deviation from the design; works but has duplication | Code lumped together, ignores the design; commits dumped at the end |
| 2.3 | Implemented UI/UX | 15 | Matches the mockups; handles loading/empty/error states; works well across screen sizes | Main screens resemble the mockups, minor display bugs | Deviates heavily from the mockups, broken layouts |
| 2.4 | Data, integration, error handling | 10 | Real backend/API integration; handles network loss, input validation, cache/offline where specified | Integrated, but error handling is thin | Hard-coded data, crashes on network errors |
| 2.5 | Testing | 10 | Unit tests for core logic + manual test cases mapped to acceptance criteria, with a results report | Some tests, not mapped to the spec | No testing |
| 2.6 | Security, performance | 5 | Tokens/keys stored securely, permissions requested at the right time, no secrets in the repo; smooth interaction | Basic precautions | Exposed API keys, excessive permissions |
| 2.7 | Build, deployment, documentation | 5 | Installable build (APK/TestFlight/Expo); clear README with run instructions | Runs, but configuration must be fixed manually | Cannot be built from the repo |
| 2.8 | Demo, oral defense | 10 | Smooth scripted demo; every member can explain the code they wrote | Demo works, answers are hesitant | Team cannot explain its own code |

## Additional Rules

| Rule | Consequence |
| --- | --- |
| Change log against the spec: every design change in A02 must be logged with its rationale | Unexplained changes are penalized under 2.1 and 2.2 |
| **Gate:** the app must build and run from the repo following the README | If it does not build, A02 is capped at 40/100 |
| Individual factor based on peer review, Git contribution and the oral defense | Individual grade = team grade × 0.8–1.2 |
| AI tools are permitted to the extent stated in the assignment brief, and must be declared | Undeclared use, or inability to explain the code, is considered under 2.8 and the individual factor |
| Late submission | Proposed deduction of 10% per day, maximum 3 days |
| A02 mid-term review: teams present progress and a preliminary build | Not graded; used for early feedback |

## Consequences for People and Agents Working in the Repo

- Only write **Must** for things that are certainly going to be finished; every Must will be accepted in A02.
- Every feature must be traceable: FR → Use case → Screen → Architecture component.
- Never put an API key or secret into the app or the repo.
- Commit small and often, through branches and PRs; each person commits their own part. Commits dumped at the end are named under 2.2 Unsatisfactory.
- Keep the Android build instructions in the README always correct.
- Every design change after A01 (for example the straight dash replacing the ArcDash orbit) goes into `docs/en/decisions.md` with its reason; that file is the change log the rubric asks for.

## Gaps to Verify (not yet in the course materials we have)

> Agents: do not fill these in from general knowledge. Ask the user for the official document, then update this file and remove the item.

- A01 format: file type, page or word limit, language (English or Vietnamese), required template or chapter order, where to submit.
- A01 deadline: **Friday 2026-11-13** (given by Hưng on 2026-11-11).
- Exact dates: A02 mid-term review, A02 deadline, demo and oral defense.
- A02 submission contents: APK, source link, demo video, test report format.
- How peer review works for the individual factor.
- Whether the late-submission deduction (10% per day) is final or still a proposal.

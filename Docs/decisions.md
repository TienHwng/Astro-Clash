# Decision Log

> Every important decision is recorded here with its date, reason and decider. After A01 is submitted, every change to the spec is also recorded here (the CO3043 rubric requires a change log with reasons).
> Newest at the top.

| Date | Decision | Reason | Decided by |
| --- | --- | --- | --- |
| 2026-10-31 | Goal: **full marks for the whole project**, A01 100/100 and A02 100/100 (extends the A01-only goal of 2026-10-27) | The team aims for the Excellent band on every CO3043 criterion | Hwng |
| 2026-10-31 | **AI requirement:** a game must integrate AI (lecturer's rule for both CO3043 and CO3045), and bots are enough. Bots (AI-01, AI-02, AI-03) are the AI scope now; AI Coach (AI-04) and the machine-learning bot (AI-05) are **future directions**, not built now | The written brief lists AI only under option 3, but the lecturer requires it for games; bots already exist in code, while the AI Coach needs an LLM, backend endpoint and API fees | Hwng (lecturer's requirement) |
| 2026-10-31 | Astro Clash is **not** the team's CO3045 project; it is used only for CO3043. The CO3045 rubric and GDD template stay reference material | Reconfirmed by Hwng after reading the CO3045 rubric | Hwng |
| 2026-10-27 | Have an **own backend** (Supabase proposed, provider not yet final) | Store profiles, match history, leaderboard; keep the LLM API key for the AI Coach; rubric 1.5 requires an ERD + API, 2.4 requires a real backend, 2.6 forbids exposing keys | Team (Hwng) |
| 2026-10-27 | **3 connection methods:** Offline vs Bot, LAN, Online via Unity Lobby + Relay; the host can add bots to LAN/Online rooms | Offline meets the no-network NFR; LAN already exists on `feature/ios-port`; Relay enables playing over the Internet with a room code | Team (Hwng) |
| 2026-10-27 | **2 rule sets:** Quick Match (`feature/ios-port` rules) and Classic (GDD rules on `dev`). Mode names are proposals | Keep the version that already runs on mobile and the in-depth design of the GDD | Team (Hwng) |
| 2026-10-27 | Graphics: **pixel art, indie style** | The team's visual identity | Team (Hwng) |
| 2026-10-27 | Goal for this phase: **A01 scores 100/100**, due around 2026-11-10 | New project | Hwng |
| 2026-10-27 | 2D game (the lecturer allows 2D or 3D) | The existing code is 2D | Lecturer |
| 2026-10-27 | Astro Clash **is submitted only for the CO3043 Mobile App course**; knowledge from the Game course is used only to impress | Confirmed by Hwng | Hwng |
| Before 2026-10 | Host-authoritative network model with Netcode for GameObjects | Original design in GDD 1.0 | Team |

## Proposals Awaiting Confirmation

| Proposal | Status |
| --- | --- |
| Quick Match is Must, Classic is Should (because every Must is accepted in A02) | Awaiting team approval |
| Bot AI (AI-01, AI-02) is Must | Awaiting team approval (AI-04 and AI-05 settled as future directions on 2026-10-31) |
| AI-03 (bots in online rooms) as Must or Should | Awaiting difficulty estimate |
| Backend provider (the LLM provider only if the AI Coach is built later) | Not decided |
| Official names of the two modes | Not decided |
| When `feature/ios-port` is merged into `dev` | Not decided |

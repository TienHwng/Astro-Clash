# Chapter 1 — Problem Analysis and Requirements Elicitation

> A01 specification, criterion 1.1 (15 points). Written with `/a01-chapter 1` on 2026-11-04, after chapters 2–6, on branch `feat/a01-outline`.
> IDs come from the master tables in `outline.md`; this chapter adds no FR, NFR, UC, SCR, CMP or API. Its own local IDs are H-1–H-8 (hypotheses), F-01–F-16 (findings from desk and competitor research), S-01–S-08 and I-01–I-05 (survey and interview findings, filled from the data) and PA–PC (personas).
> **Data state on 2026-11-10:** the survey (COL-02) is in: 35 responses, results in Appendix E, figures copied into section 1.5 and Tables 1.3 and 1.29. The competitor desk research of COL-04 is in. The interviews (COL-03), the 30-minute competitor sessions and the Google Play re-check (rest of COL-04) and the market re-check (COL-05) have not arrived; every number or quote they must supply stays a `TODO(team)` slot. **No response, quote or persona number in this chapter is invented**; the personas stay hypotheses until the interviews check their remaining lines.
> Store-page facts in section 1.8 were read by the agent from the US App Store on 2026-11-04 (the Google Play pages could not be read by the tool). Huy re-opens each page on an Android phone during COL-04, corrects any cell that differs on Google Play and sets the access date in the references.
> Competitors are described only by their public features and store facts, never by copying their content, art or levels.

This chapter answers the first question a specification must answer: *what problem does Astro Clash solve, for whom, and how do we know?* Section 1.1 gives the market context, 1.2 states the problem in a form that can be checked and lists the hypotheses behind it, and 1.3 names everyone with a stake in the product. Section 1.4 explains how the requirements were elicited; 1.5 and 1.6 hold the survey and interview evidence, and 1.7 turns it into personas. Sections 1.8–1.10 analyse the competitors, the SWOT and the unique selling proposition, 1.11 traces every finding to the requirement it produced in chapters 2 and 3, and 1.12 closes with the product vision and the MVP.

---

## 1.1 Context

Phones are the main computer of the players this game is for. Table 1.1 gives the figures that matter for a multiplayer game on Android in Vietnam, with what each means for the design. They come from the reports the lecture lists as sources for market figures (DataReportal's *Digital* reports and the GSMA *Mobile Economy*) and from Newzoo's games market report; all are in the References.

**Table 1.1 — Market figures and what they mean for Astro Clash**

| Fact | Figure | Source | What it means for the design |
| --- | --- | --- | --- |
| Internet users in Vietnam | 85.6 million, 84.2% of the population (October 2025) | DataReportal, *Digital 2026: Vietnam* | Most target players are online most of the time, so an online room code (FR-07–FR-09) reaches friends who are not in the same place |
| Cellular mobile connections in Vietnam | 137 million, 134% of the population (late 2025; many people hold more than one SIM) | DataReportal, *Digital 2026: Vietnam* | The phone is the device everyone already carries; a game that needs a PC or a console leaves most of them out |
| Median mobile download speed in Vietnam | 152.17 Mbps on cellular networks (Ookla, end of 2025) | DataReportal, *Digital 2026: Vietnam* | Bandwidth is not the obstacle; coverage gaps, drops and data cost are (lecture: "unstable networks"), so the game must stay usable when the network is weak or absent (NFR-04, NFR-05, NFR-12) |
| Global games revenue 2025 | US$201.6 billion, of which mobile US$113.3 billion (about 56%) | Newzoo, reported by PocketGamer.biz | Mobile is the largest games platform, so the genre competes with large, well-funded titles (section 1.8) and must win on something they do not do |
| Mobile in the Asia Pacific economy | Mobile technologies and services contributed about US$950 billion to the region's GDP in 2024 | GSMA, *The Mobile Economy Asia Pacific 2025* | The region is mobile-first; Android is the realistic first platform (NFR-08) |

`TODO(team)`: Huy (task COL-05) re-opens the three sources, checks every figure above against the original page (the Newzoo figure is quoted from a trade article; replace it with Newzoo's own page if it is public), sets the access dates in the References, and adds one figure on mobile gaming in Vietnam (players or share of mobile users who play) with its source as a sixth row, or writes "no public figure found".

**Why a short PvP game on a phone.** The lecture names four characteristics of mobile use (CO3043 Chapter 1): short sessions, immediate feedback, unstable networks, and battery and resource limits. A real-time player-versus-player game is affected by all four at once: it must start fast and finish inside a break, react to a thumb within a frame or two, survive the network dropping, and keep a phone cool for several matches. Chapter 3 turns each characteristic into a measurable requirement (Table 3.1); this chapter shows that players actually meet these limits and that today's games leave a gap.

**Course frame.** Astro Clash is option 2 of the CO3043 brief, a mobile game, which must integrate AI; bots are enough (rubric, Assignment). The team of three builds on an existing Unity prototype (recoil movement, LAN and online rooms, bots), so this chapter also had a working artefact to observe and test with players, not only an idea (section 1.4).

---

## 1.2 Problem Statement

The lecture asks for a problem statement that is concrete and testable, "not 'we want to help people'", followed by the target users and the USP (CO3043 Chapter 2, idea initiation). Following that template:

> **Problem statement.** Vietnamese students who want to play a quick player-versus-player game with their friends, sitting together or apart, have no mobile game that (1) puts them in a match **less than one minute after opening the app**, **without creating an account**; (2) lets **every friend play on their own phone**, over **the same Wi-Fi** or **with a room code online**; (3) still gives a **full match with no network**, against bots; and (4) **offers matches of at most two minutes**, short enough for a break and easy to repeat in a longer session. The games they can choose from either put every player on one device, play only online with long downloads and progress to grind, or have split local play off into a separate app (section 1.8).
>
> **Target users:** students aged about 18–25 with an Android phone, who play mobile games regularly and play with friends at least sometimes (personas, section 1.7).
>
> **App category:** game (casual competitive multiplayer).
>
> **USP (derived in section 1.10):** *every shot is also your move* — and you and your friends are fighting on your own phones in under a minute, on the same Wi-Fi, online with a code, or alone against bots; no account, no ads, no pay-to-win.

Table 1.2 splits the statement into claims and says how each one is checked, so that the statement can be proved wrong. The "Evidence" column points to the section where the result is reported.

**Table 1.2 — The problem statement as checkable claims**

| Claim | How it is checked | Evidence |
| --- | --- | --- |
| C-1 The target players play in short breaks | Survey Q5–Q7: frequency, session length, when they play | Section 1.5, H-1 (refuted; part (4) of the statement reworded) |
| C-2 They play with friends, often in the same place | Survey Q10; interview questions 2 and 4 | Sections 1.5, 1.6, H-2 |
| C-3 Accounts, matchmaking, weak networks and large downloads put them off | Survey Q11, Q15; interview questions 4–6 | Sections 1.5, 1.6, H-3, H-7 |
| C-4 Playing with no network and with bots matters to them | Survey Q12 (rows "no network", "bots"); interview questions 6–7 | Sections 1.5, 1.6, H-4 (refuted), H-5 (confirmed) |
| C-5 No competitor meets (1)–(4) together | Feature comparison and timed sessions on each competitor | Section 1.8, Tables 1.20 and 1.23 |
| C-6 Astro Clash meets (1)–(4) | Playtest tasks T1–T2 and T7 (interviews); usability task U-1 (chapter 6, section 6.11); NFR-02, NFR-05 tests in A02 | Section 1.6; chapter 6 |

Before the data arrived, the team wrote down what it expects and what it will change if it is wrong (Table 1.3), and accepted the table on 2026-11-04, while the survey was still open and before any answer was read (decision log, Appendix B). Fixing the pass mark and the consequence in advance keeps the survey honest: a result cannot be read to fit the design afterwards. Any change a refuted hypothesis causes is logged with its reason in the decision log (Appendix B).

**Table 1.3 — Hypotheses, pass marks fixed before the results were read, and what a refutation changes**

| ID | Hypothesis | Survey item and pass mark | Requirements it supports | If refuted | Result |
| --- | --- | --- | --- | --- | --- |
| H-1 | Most sessions are short | Q6: ≥ 50% answer "under 5 min" or "5–15 min" | FR-10 (Quick Match 30–120 s), FR-15, NFR-02 | Part (4) of the problem statement is reworded; Quick Match keeps its longest option (120 s) as the default and Classic, the longer mode, is promoted in the tutorial | 45.7% (16 of 35): **refuted** |
| H-2 | Playing together in the same place is common | Q10: ≥ 40% answer "same place" or "both" | FR-05, FR-06 (LAN) | LAN stays Must (built and cheap to keep), but the online room becomes the main path in the title screen order and the tutorial | 45.7% (16 of 35): confirmed |
| H-3 | Friction, not interest, stops group play | Q11: ≥ 50% tick at least one of "account", "slow matchmaking", "lag", "heavy download" | FR-03 (anonymous sign-in), NFR-02, NFR-03, NFR-04 | The problem statement is reworded around the reason that ranks first in Q11 | 82.9% (29 of 35): confirmed |
| H-4 | Play with no network matters | Q12 row "no network": ≥ 50% rate 4–5 | FR-04, NFR-05 | FR-04 stays Must (the lecture's offline column and the AI requirement depend on it), but it leaves the USP sentence | 42.9% (15 of 35): **refuted** |
| H-5 | Bots are welcome when friends are missing | Q12 row "bots": ≥ 50% rate 4–5; interview question 7 | FR-21–FR-23 | Bots stay (course AI requirement), but FR-32 (level per bot) drops from Should to Could | 60.0% (21 of 35): confirmed |
| H-6 | Recoil-only movement is attractive, not off-putting | Q13: mean ≥ 3.5 of 5 | FR-12, FR-29, USP | The USP leads with instant play instead of recoil, and the tutorial (FR-29) is tested first in REP-02 | Mean 3.71: confirmed |
| H-7 | A download up to 150 MB is acceptable | Q15: ≥ 70% accept "50–150 MB" or more | NFR-03 | NFR-03 is lowered to the size the majority accepts | 91.4% (32 of 35): confirmed |
| H-8 | Android is the main platform of the target players | Q3: ≥ 60% Android | NFR-08; iOS is Could | iOS on a real device rises from Could to Should, and an iPhone joins the test devices | 68.6% (24 of 35): confirmed |

Six hypotheses were confirmed and two refuted, with n = 35. The "If refuted" column was applied as written and logged in Appendix B:

- **H-1 (sessions).** Only 45.7% of sessions last under 15 minutes, so part (4) of the problem statement no longer promises a 2–5-minute break. It now promises matches of at most two minutes, which also fit the 54.3% of sessions that last 15 minutes or more. Quick Match already defaults to its longest option, 120 s (AC-10.1). Promoting Classic in the tutorial is added to the work before A02 (section 7.4, W-28).
- **H-4 (no network).** Only 42.9% rate play with no network 4 or 5, so it leaves the USP sentence. FR-04 stays Must, because the lecture's offline column and the course AI requirement depend on it, and part (3) of the problem statement keeps it as a fact about the product.

---

## 1.3 Stakeholders

A stakeholder is anyone who uses, builds, pays for, grades or constrains the product. Table 1.4 lists them with their interest, their influence on the project, what they need from it, and where that need became a requirement. The last column places each one on the power/interest grid (Mendelow), which the lecture does not cover but which tells the team how closely to involve each stakeholder: *manage closely* (high power, high interest), *keep satisfied* (high power, low interest), *keep informed* (low power, high interest), *monitor*.

**Table 1.4 — Stakeholders**

| Stakeholder | Type | Interest in the product | Needs | Requirements | Power / interest |
| --- | --- | --- | --- | --- | --- |
| Casual player (break-time) | Primary user | A fun match that fits a short break | Start fast, short matches, clear controls | FR-04, FR-10, FR-15, FR-29, NFR-02 | Keep informed (survey and playtests speak for them) |
| Player with friends in the same room | Primary user | Play together without one shared screen | Each on their own phone, same Wi-Fi, no typing of addresses | FR-05, FR-06, FR-19 | Keep informed |
| Player with friends elsewhere | Primary user | Play together from different places | Room code, room list, quick join | FR-07–FR-09, NFR-04 | Keep informed |
| Room host | Primary user (a player with more control) | Organise the match | Choose mode, map and length, add bots, remove players, start for everyone | FR-10, FR-11, FR-23, FR-32 | Keep informed |
| Solo or offline player | Primary user | Play with no friends or no network | Bots at three levels, airplane mode works | FR-04, FR-21, FR-22, NFR-05 | Keep informed |
| Left-handed or colour-blind player, Vietnamese-only reader | Primary user with specific needs | Play on equal terms | Mirrored controls, distinguishable ship colours, Vietnamese text | FR-28, NFR-09, NFR-15 | Keep informed |
| Development team (Hưng, Huy, Khôi) | Builder | A product that earns full marks and that each member can explain | Achievable Musts, clean architecture, data from real players | Chapter 2 MoSCoW, chapter 4, section 7.4 | Manage closely |
| Lecturer (Phan Trần Minh Khuê) | Grader, customer | A specification A02 can be accepted against; real elicitation; integrated AI | Testable criteria, traceability, declared AI use | All chapters; Appendix A | Manage closely |
| Survey respondents and interviewees | Information source | Anonymity, short time cost | Consent, no names stored | Appendices C–F; NFR-16 | Monitor |
| Unity Gaming Services (Authentication, Lobby, Relay) | External service provider | Fair use of its services | Use within its limits and terms; declared data use | CMP-24, NFR-19 | Keep satisfied |
| Backend provider (Supabase) | External service provider | Use within its terms and free tier | No secrets in the app; row-level security | CMP-25, NFR-06 | Keep satisfied |
| Google Play (and Apple App Store, Could) | Platform and regulator | Policy compliance | Target API level, Data safety form, permissions | NFR-07, NFR-08, NFR-19 | Keep satisfied |

The player rows were split by situation, not by age or gender, because the problem is about *where and with whom* people play; the personas in section 1.7 combine these situations into three people.

---

## 1.4 Elicitation Method

No single method can show both *what* players do and *why*, so the team combined five, each covering the others' blind spots (triangulation). Table 1.5 gives each method, why it was chosen, its sample and its output.

**Table 1.5 — Elicitation methods**

| Method | Why | Sample and period | Instrument | Output |
| --- | --- | --- | --- | --- |
| Online survey (quantitative) | Measures how common a habit or a pain point is; tests H-1–H-8 with numbers | 35 respondents, answers received 2026-11-04 to 2026-11-05 (channels in Table 1.6) | Google Form, 18 questions in Vietnamese (Appendix C) | Appendix E; section 1.5 |
| Semi-structured interviews with a playtest (qualitative) | Explains *why*; shows real behaviour with the build instead of opinions about an idea | 5 people outside the team, about 20 minutes each (8 of the 20 minutes for the playtest; the invitation in Q18 of the form says 15 minutes, so the consent line states the real length), by 2026-11-06; at least one iOS user, one rare player, one daily PvP player | Interview and playtest script with 7 timed tasks (Appendix D) | Appendix F; section 1.6 |
| Competitor play sessions (observation) | Measures what competitors really make a new player do: taps, time, prompts, ads | 30 minutes per competitor on an Android test phone, by 2026-11-06 | Session checklist in section 1.8 (Table 1.23) | Tables 1.20–1.23, screenshots (Figure 1.4) |
| Store-page and review analysis (desk research) | Public, checkable facts (size, platforms, monetisation, privacy labels) and recurring complaints of real players | Store pages of three competitors; the newest 1–3-star reviews | Section 1.8 | Tables 1.20 and 1.22 |
| Document and artefact analysis | Grounds the requirements in the course, outside standards and the prototype that already runs | CO3043 lectures and rubric; Android, WCAG, OWASP standards (chapter 3); the existing code | — | Chapters 2–6 |

**Figure 1.1 — Elicitation process from sources to requirements**

```mermaid
flowchart TD
    subgraph Sources
        L[Lecture and rubric]
        D[Market reports]
        C[Competitor store pages and reviews]
        S[Survey n ≥ 30]
        I[5 interviews with playtest]
        P[Running prototype]
    end
    subgraph Analysis
        H[Hypotheses H-1–H-8]
        F[Findings F, S, I]
        PE[Personas PA–PC]
        SW[SWOT and USP]
    end
    subgraph Requirements
        FR[FR-01–FR-33, chapter 2]
        NFR[NFR-01–NFR-22, chapter 3]
        MO[MoSCoW and MVP]
    end
    L --> H
    D --> H
    C --> F
    S --> F
    I --> F
    P --> I
    H --> S
    F --> PE
    F --> SW
    PE --> FR
    SW --> MO
    F --> FR
    F --> NFR
    FR --> MO
```

**Ethics and data protection.** The survey is anonymous and collects no email address; the only contact field (Q18, for interview recruiting) is optional and is not part of the stored export, which holds no name, email address or phone number. Interviewees are coded P1–P5, give consent before the session, and may stop at any time; screen recording happens only with consent. Only counts and anonymous quotes enter this document (Appendices E and F).

**Limits of the method, and what reduces them.**

| Limit | Effect | Mitigation |
| --- | --- | --- |
| Convenience sample | Is not limited to the target group: 54.3% are students, 37.1% work, 54.3% are aged 18–22 (Table 1.7) | Q1–Q2 show the real mix; percentages use all 35 respondents, and pass marks are not re-read for subgroups |
| Section D of the survey describes the game | Respondents may be polite about an idea | Q13 is read against the playtest (T3), where behaviour, not opinion, is observed |
| The interviewer belongs to the team | Participants may hold back criticism | The script says "we are testing the game, not you"; the note-taker records hesitations, not only answers |
| Store facts read from the US App Store | A value may differ on Google Play in Vietnam | Every cell is re-checked on an Android phone during COL-04 |
| Small n (35 surveys, 5 interviews) | Percentages have wide margins | Hypotheses use coarse pass marks (≥ 40%, ≥ 50%), and results near the mark are reported as "indicative" |

---

## 1.5 Survey Results

The form closed with 35 responses, above the target of 30. Appendix E has one table per question. Percentages below use all 35 responses, including for optional questions, and have one decimal.

**Table 1.6 — Survey collection**

| Item | Value |
| --- | --- |
| Responses (n) | 35 |
| Collection period | First answer 2026-11-04 19:18, last answer 2026-11-05 10:01 |
| Channels and date shared | `TODO(team)`: Huy adds one line per group or chat |
| Responses removed and why | 0 removed |

**Table 1.7 — Respondent profile (Q1–Q4)**

| Question | Option | n | % |
| --- | --- | --- | --- |
| Q1 Age | Under 18 | 3 | 8.6% |
| Q1 Age | 18–22 | 19 | 54.3% |
| Q1 Age | 23–27 | 9 | 25.7% |
| Q1 Age | 28 or more | 4 | 11.4% |
| Q2 Occupation | Pupil | 3 | 8.6% |
| Q2 Occupation | Student | 19 | 54.3% |
| Q2 Occupation | Working | 13 | 37.1% |
| Q2 Occupation | Other | 0 | 0.0% |
| Q3 Main phone OS | Android | 24 | 68.6% |
| Q3 Main phone OS | iOS | 7 | 20.0% |
| Q3 Main phone OS | Both | 4 | 11.4% |
| Q4 Phone price | Under 5 million VND | 10 | 28.6% |
| Q4 Phone price | 5–10 million VND | 11 | 31.4% |
| Q4 Phone price | 10–20 million VND | 5 | 14.3% |
| Q4 Phone price | Over 20 million VND | 3 | 8.6% |
| Q4 Phone price | Do not remember | 6 | 17.1% |

**Table 1.8 — Play habits (Q5–Q8)**

| Question | Option | n | % |
| --- | --- | --- | --- |
| Q5 How often | Daily | 14 | 40.0% |
| Q5 How often | Several times a week | 11 | 31.4% |
| Q5 How often | Once a week | 5 | 14.3% |
| Q5 How often | Rarely | 4 | 11.4% |
| Q5 How often | Never | 1 | 2.9% |
| Q6 Session length | Under 5 minutes | 2 | 5.7% |
| Q6 Session length | 5–15 minutes | 14 | 40.0% |
| Q6 Session length | 15–30 minutes | 8 | 22.9% |
| Q6 Session length | Over 30 minutes | 11 | 31.4% |
| Q7 When (several allowed) | At home | 29 | 82.9% |
| Q7 When (several allowed) | Breaks at school or work | 17 | 48.6% |
| Q7 When (several allowed) | Commuting | 16 | 45.7% |
| Q7 When (several allowed) | Sitting with friends | 15 | 42.9% |
| Q7 When (several allowed) | No answer | 3 | 8.6% |
| Q8 Genres (several allowed) | MOBA | 17 | 48.6% |
| Q8 Genres (several allowed) | Shooter | 13 | 37.1% |
| Q8 Genres (several allowed) | Multiplayer party game | 11 | 31.4% |
| Q8 Genres (several allowed) | Puzzle, casual | 9 | 25.7% |
| Q8 Genres (several allowed) | Battle royale | 8 | 22.9% |
| Q8 Genres (several allowed) | No answer | 4 | 11.4% |

**Table 1.9 — Playing with friends and its pain points (Q10–Q11)**, pain points ranked by share

| Item | n | % |
| --- | --- | --- |
| Q10 Online, each in a different place | 15 | 42.9% |
| Q10 Both | 12 | 34.3% |
| Q10 Sitting in the same place | 4 | 11.4% |
| Q10 Do not play with friends | 4 | 11.4% |
| Q11 Lag, weak network | 23 | 65.7% |
| Q11 Must pay to be strong | 16 | 45.7% |
| Q11 Account and login | 13 | 37.1% |
| Q11 Slow matchmaking | 13 | 37.1% |
| Q11 Heavy game, long download | 13 | 37.1% |
| Q11 Not enough players | 10 | 28.6% |
| Q11 Matches too long | 9 | 25.7% |
| Q11 Friends on another OS | 5 | 14.3% |
| Q11 No answer | 3 | 8.6% |

**Table 1.10 — Importance of candidate features (Q12, 1 = not important, 5 = very important)**, ranked by mean

| Feature (row of Q12) | Mean | % rating 4–5 | Requirement |
| --- | --- | --- | --- |
| Join a room with a code | 4.31 | 88.6% | FR-07, FR-09 |
| Playable without logging in | 3.94 | 74.3% | FR-03 |
| Vietnamese language | 3.74 | 62.9% | NFR-15 |
| Short matches of about 2 minutes | 3.71 | 57.1% | FR-10, FR-15 |
| Play together over the same Wi-Fi | 3.63 | 54.3% | FR-05, FR-06 |
| Bots when people are missing | 3.63 | 60.0% | FR-21–FR-23 |
| Playable with no network | 3.40 | 42.9% | FR-04, NFR-05 |
| Move and resize the buttons | 2.94 | 28.6% | FR-28 |

**Table 1.11 — Reaction to the game idea (Q13–Q16)**

| Question | Result | Requirement |
| --- | --- | --- |
| Q13 Interest in recoil-only movement (1–5) | Mean 3.71; scores 1–5: 0, 4, 12, 9, 10 | FR-12, USP |
| Q14 Preferred controls; share left-handed | Virtual joystick and buttons 21 (60.0%), touching the screen 7 (20.0%), external controller 4 (11.4%), tilting the phone 3 (8.6%); left-handed 2 (5.7%) | FR-12, FR-28, NFR-09 |
| Q15 Largest acceptable download | Under 50 MB 3 (8.6%), 50–150 MB 13 (37.1%), 150–300 MB 11 (31.4%), any size 8 (22.9%) | NFR-03 |
| Q16 Quit a game because of heat or battery | Yes 21 (60.0%), no 10 (28.6%), no answer 4 (11.4%) | NFR-01, NFR-10 |

**Table 1.12 — Open answers grouped by theme (Q9, Q11 "other", Q17)** (quotes translated from Vietnamese)

| Theme | Answers (n) | Example quote (translated, anonymous) | Requirement or decision |
| --- | --- | --- | --- |
| Games played most with friends (Q9) | 17 answered; Liên Quân 3, Free Fire 2, others 1 each | — | No game is named by 20% of respondents, so no substitute is added to Table 1.19 |
| Friction beyond the listed options (Q11 "other") | 2 | "A friend must update before everyone can join" | No requirement added |
| Inviting friends directly into a room (Q17) | 3 | "Send the room code over Zalo and your friend is in straight away." | Confirms FR-07, FR-09; invitation links and QR codes are not added to this release |
| Weak network or no mobile data needed (Q17) | 2 | "Doesn't need a strong network; the school network keeps dropping." | Confirms FR-05, NFR-04 |
| Simple for new players (Q17) | 2 | "A short guide when you first start." | Confirms FR-29 |
| No login (Q17) | 1 | "Don't force a login." | Confirms FR-03 |
| Light and quick to download (Q17) | 1 | "Light on the phone, quick to download." | Confirms NFR-03 |
| Short matches (Q17) | 1 | "Just a short match, so we can play 2–3 in a break." | Confirms FR-10, FR-15 |
| Bots while waiting (Q17) | 1 | "Bots to play with while waiting for friends to join." | Confirms FR-23 |
| Playable on iPhone (Q17) | 1 | "Playable on iPhone too." | iOS stays Could (H-8 confirmed) |
| Ship colours (Q17) | 1 | "Let us change the ship colour so we can tell each other apart." | Confirms FR-02 |
| Reward for inviting (Q17) | 1 | "A small reward for inviting a new friend." | Not adopted: outside the vision of section 1.12 |

**Figure 1.2 — Survey results for the key questions**

![Survey charts from the COL-02 export, one per key question (Q3, Q6, Q10, Q11, Q12, Q13, Q15), task DRW-01](../../report/a01/figures/fig-1-2-survey-results-key-questions.png)

**Findings from the survey.** Table 1.29 traces each finding to its requirements.

- **S-01.** Sessions are longer than assumed: 45.7% last under 15 minutes and 54.3% last 15 minutes or more (Table 1.8), which refutes H-1.
- **S-02.** Joining with a code is the most valued feature, with a mean of 4.31 (Table 1.10), and 77.1% play online apart or both ways (Table 1.9).
- **S-03.** Lag and weak networks are the top pain point, at 65.7% (Table 1.9).
- **S-04.** Playing with no network is rated 4–5 by only 42.9% (Table 1.10), which refutes H-4.
- **S-05.** Not having to log in matters to 74.3%, and 37.1% name accounts as a pain point (Tables 1.9, 1.10).
- **S-06.** 91.4% accept a download of 50–150 MB or more (Table 1.11), which confirms NFR-03.
- **S-07.** Recoil-only movement interests respondents, with a mean of 3.71 (Table 1.11), which confirms H-6.
- **S-08.** Moving and resizing the buttons is the least valued feature, at 28.6%, and 5.7% are left-handed (Tables 1.10, 1.11).

Pass marks were fixed for the whole sample, so the verdicts stand as reported. Among the 19 students alone, 52.6% have sessions under 15 minutes and 52.6% rate play with no network 4 or 5, which is above the pass marks. Interviews should test whether the two refuted results differ for students.

---

## 1.6 Interviews and Playtest

`TODO(team)`: **this section waits for task COL-03 (Huy, due 2026-11-06).** Huy runs five sessions with the script of Appendix D and writes the interview notes (Appendix F): one section per participant P1–P5 with the profile, consent, answers, exact quotes, and the time and result of each playtest task. Quotes used here are translated into English and keep the participant code. Hưng copies the summary below and adds the findings to Table 1.29.

**Table 1.13 — Interview participants**

| Code | Age group | Phone and OS | Plays PvP | Plays with friends | Left-handed |
| --- | --- | --- | --- | --- | --- |
| P1 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| P2 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| P3 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| P4 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| P5 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |

The participant mix must include at least one iOS user, one person who rarely plays and one daily PvP player (Appendix D); if it does not, say so here.

**Table 1.14 — Playtest tasks** (success = without help; time in seconds, median of the participants who succeeded)

| Task | Requirement | Success (of 5) | With help | Median time (s) | Main problem observed |
| --- | --- | --- | --- | --- | --- |
| T1 Choose a pilot name | FR-01 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T2 Start a practice match | FR-04 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T3 Cross the arena with recoil or dash | FR-12, FR-13 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T4 Pick up and use a power-up | FR-14 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T5 Read the result | FR-18 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T6 Bigger buttons, other language | FR-28 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| T7 Join a friend on the same Wi-Fi (optional) | FR-05, FR-06 | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |

T2 is the test of claim C-6: a new player must reach a match in well under one minute. Chapter 6 (task U-1) sets the target at ≤ 30 s.

**Table 1.15 — Interview findings**

| ID | Finding | Supporting quote (participant) | Affects |
| --- | --- | --- | --- |
| I-01 | `TODO(team)` | `TODO(team)` | `TODO(team)` (FR, NFR or SCR) |
| I-02 | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| I-03 | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| I-04 | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| I-05 | `TODO(team)` | `TODO(team)` | `TODO(team)` |

Score for interview question 11 ("how likely are you to play this again with friends", 1–5): median `TODO(team)`.

---

## 1.7 Personas

The lecture defines a persona as "a semi-fictional user based on real research" with four parts: demographics, goals and motivations, pain points, and mobile usage behaviour. The three personas below were drafted **as hypotheses** from the stakeholder situations (Table 1.4), the competitor reviews (section 1.8) and the lecture's mobile characteristics. Each line is now checked against the survey (n = 35); lines the survey refuted were rewritten. **They remain hypotheses until the interviews check the lines the survey cannot.**

Each persona must match at least 15% of respondents. Because the stakeholders are split by situation, not by age (section 1.3), the match uses the situation that defines each persona: PA ticks "breaks" in Q7 and answers "same place" or "both" in Q10, 8 respondents (22.9%), or 5 (14.3%) when also limited to students or ages 18–22; PB ticks "commuting" in Q7 and rates no network or bots 4–5 in Q12, 13 (37.1%); PC plays daily (Q5) and answers "online" or "both" in Q10, 13 (37.1%).

`TODO(team)`: after the interviews (COL-03), Hưng checks the lines marked "interviews pending" and removes the word "hypothesis" from the titles when every line has evidence. Khôi then draws the cards (task DRW-02, Figure 1.3) with an icon, not a photo of a real person.

**Table 1.16 — Persona PA "Minh, the break-time player"** (hypothesis; survey checked, interviews pending)

| Part | Content | Evidence |
| --- | --- | --- |
| Tagline | "One match before the next class." | — |
| Demographics | 20, second-year engineering student in Ho Chi Minh City; Android phone of 5–10 million VND; lives in a dormitory | Q1 18–22 54.3%; Q2 student 54.3%; Q3 Android 68.6%; Q4 5–10 million VND 31.4%, the most common price; dormitory: interviews pending |
| Goals and motivations | A quick, fun duel with the classmates around the same table; bragging rights until the next break | Q7 breaks 48.6%; Q10 same place or both 45.7% |
| Pain points | Big games take a whole break to load and update; matchmaking takes longer than the match; one friend always has to make an account first | Q11 heavy game 37.1%, slow matchmaking 37.1%, account 37.1% |
| Mobile usage | Daily, sessions of 5–15 minutes; landscape with two thumbs; on campus Wi-Fi that is busy at noon; battery often below 50% by the afternoon | Q5 daily 40.0%; Q6 5–15 minutes 40.0%, the most common length; Q16 quit over heat or battery 60.0%; Wi-Fi and battery level: interviews pending |
| Design test | *Can Minh and three classmates be fighting each other within one minute, on the canteen Wi-Fi, without anyone signing up?* | Tasks T2, T7; U-1, U-4 |
| Requirements | FR-05, FR-06, FR-10, FR-15, FR-19, NFR-02, NFR-03 | |

**Table 1.17 — Persona PB "Lan, the offline commuter"** (hypothesis; survey checked, interviews pending)

| Part | Content | Evidence |
| --- | --- | --- |
| Tagline | "Bad signal on the bus, still want a fight." | — |
| Demographics | 22, final-year student with a part-time job; mid-range Android phone; commutes 40 minutes by bus | Q1 18–22 54.3%; Q2 student 54.3%, working 37.1%; Q4 under 10 million VND 60.0%; length of commute: interviews pending |
| Goals and motivations | Pass the time alone with a game that feels like playing people, not a puzzle; get better before playing friends | Q7 commuting 45.7%; Q12 bots 60.0% rate 4–5, no network 42.9% |
| Pain points | Weak networks on the way; games that drain the battery and heat the phone; ads between every round | Q11 lag 65.7%; Q16 quit over heat or battery 60.0%; ads: no survey item, interviews pending |
| Mobile usage | Several times a week, one hand on a rail, sessions of 5–15 minutes, often interrupted by a stop or a call; a weak signal more often than none | Q5 several times a week 31.4%; Q6 under 5 minutes is only 5.7%, so "a few minutes" was rewritten to the most common length; interruptions: interviews pending |
| Design test | *Does a full match against bots start and finish in airplane mode, and does the game survive Lan switching to a message app mid-match?* | NFR-05, NFR-22; T2 |
| Requirements | FR-04, FR-20, FR-21, FR-22, FR-28 (30 FPS cap), NFR-05, NFR-10, NFR-22 | |

**Table 1.18 — Persona PC "Khang, the room host"** (hypothesis; survey checked, interviews pending)

| Part | Content | Evidence |
| --- | --- | --- |
| Tagline | "I set it up, you just join." | — |
| Demographics | 21, third-year student, plays PvP every day (a MOBA with friends); recent Android phone | Q1 18–22 54.3%; Q5 daily 40.0%; Q8 MOBA 48.6%; left-handed was removed from this persona because only 5.7% are (Q14) |
| Goals and motivations | Organise game nights in the dorm and online with friends from other campuses; fair matches decided by skill | Q10 both 34.3%, online 42.9%; Q11 pay to be strong 45.7% |
| Pain points | Never enough players for a full room; pay-to-win and cheaters ruin matches; friends on iPhone cannot join some games | Q11 pay to be strong 45.7%, not enough players 28.6%, another OS 14.3%; cheaters: interviews pending |
| Mobile usage | Daily, sessions over 15 minutes when hosting; uses both the dorm Wi-Fi and 4G; keeps a few game apps installed and deletes those that grow too large | Q5 daily 40.0%; Q6 15 minutes or more 54.3%; Q15 under 150 MB 45.7%; network use and deleting apps: interviews pending |
| Design test | *Can Khang fill a room of 8 with friends and bots, set the mode and length, and start it for everyone?* | U-3, U-5; T7 |
| Requirements | FR-07–FR-11, FR-23, FR-32, NFR-04 | |

**Figure 1.3 — Persona cards**

![Three persona cards PA, PB, PC with an icon, demographics, goals, pain points and phone usage, drawn from Tables 1.16–1.18 after the survey confirms them (task DRW-02)](../../report/a01/figures/fig-1-3-persona-cards.png)

**Who the game is not for.** Players who want long ranked seasons, deep character collections or a story campaign are not target users; the game does not compete for them (section 1.10, "losing zone").

---

## 1.8 Competitor Analysis

The lecture distinguishes direct competitors (same need, same kind of product) from indirect ones (the same need met another way). Table 1.19 gives the three chosen and why. Each was picked because it covers a different part of the problem statement: same-room play, local network play, and short online matches. Survey Q9 added no substitute: the game named most, Liên Quân, reached 3 of 35 respondents (8.6%), below the 20% rule (Table 1.12).

**Table 1.19 — Competitors analysed**

| Competitor | Developer | Kind | Why it was chosen |
| --- | --- | --- | --- |
| Astro Party | Rusty Moyher (Wild Rooster) | Direct | Party space shooter for up to four players; the closest in genre and in the "play together in the same room" situation |
| Mini Militia – Doodle Army 2 (and Mini Militia Classic) | Appsomniacs, published by Miniclip | Direct | 2D shooter on phones, long known among students for local network matches with friends |
| Brawl Stars | Supercell | Indirect | The leading short-match PvP game on phones; competes for the same break time and the same friends |

### 1.8.1 Feature comparison

Table 1.20 compares the four products on the points of the problem statement, then on download size, monetisation and data collection. Store facts come from the App Store listings read on 2026-11-04 (see References); cells marked † are re-checked on Google Play and in play during COL-04, because the Android version may differ.

**Table 1.20 — Feature comparison**

| Criterion | Astro Clash | Astro Party | Mini Militia | Brawl Stars |
| --- | --- | --- | --- | --- |
| Each player on their own phone | Yes | No: up to four players on one device | Yes | Yes |
| Same-room play without Internet (local Wi-Fi) | Yes: LAN rooms found automatically (FR-05, FR-06) | Partly: on one shared device only | Partly: in the separate Mini Militia Classic app (12 players, LAN); main app † | No: online only † |
| Online with friends elsewhere | Yes: room code, room list, quick join | No: not mentioned in the listing | Yes: up to 6 players online | Yes: online with friends |
| Full match with no network, against bots | Yes (FR-04, NFR-05) | No (no bots mentioned; needs 2+ players) | Partly: offline survival mode | No † |
| Bots fill missing players in a room | Yes (FR-23) | No | No (not mentioned) † | Yes: in friendly rooms † |
| Account needed to start | No: anonymous, automatic (FR-03) | No | Partly: guest, or Facebook/Apple sign-in † | Partly: guest; Supercell ID for friends † |
| Match length | 30–120 s (Quick Match); a few minutes (Classic) | short rounds † | † | under 3 minutes (listing) |
| Players in one match | Up to 8 ships, players and bots | Up to 4 | Online up to 6; local Wi-Fi up to 12 (Wikipedia) † | Team modes † |
| Download size (iOS listing) | target ≤ 150 MB (NFR-03); measured `TODO(team)` (COL-09) | 111.1 MB | 72.2 MB (Classic 87.5 MB) | 2.2 GB |
| Monetisation | Free, no ads, no purchases | Free; ads; one purchase (US$3.99) unlocks a ship and removes ads | Free; ads with rewards; purchases including random items and a battle pass | Free; gems, passes and bundles; random loot boxes removed on 2022-12-12 |
| Vietnamese interface | Yes (NFR-15) | † | No: English only (listing) | † |
| Data linked to the user (privacy label) | Pilot name, anonymous ID, match statistics (NFR-16) | † | Purchases, coarse location, contact info, identifiers, usage, diagnostics; some used for tracking | Purchases, coarse location, email, user content, identifiers, usage, diagnostics; usage data used for tracking |
| Movement model | Recoil from shooting plus dash; no movement buttons | Two-button controls † | Free movement with a jetpack | Free movement with a joystick |
| Store rating (US App Store) | — | 4.6 (about 15 thousand ratings) | 4.5 (about 37 thousand) | 4.7 (about 3.1 million) |

The desk research of task COL-04 agrees with the store facts above and adds the player counts and the loot-box change (see References). Its table leaves bots, accounts, offline play, controls and match length unverified, so the † cells stay open until the play sessions. No competitor has a "Yes" on all of the first four rows; Astro Clash is designed to. That gap is the opening the USP takes (section 1.10). The comparison also shows where Astro Clash is weaker: it has far less content than Brawl Stars and no player base yet (SWOT, section 1.9).

### 1.8.2 Why each competitor works

The CO3045 view of game design adds one question to the comparison: *why are these games fun, and what does Astro Clash learn from each?* Table 1.21 answers it at the level of design principles, without copying any content.

**Table 1.21 — What each competitor does well, and the lesson for Astro Clash**

| Competitor | Why it works | What Astro Clash takes | What Astro Clash avoids |
| --- | --- | --- | --- |
| Astro Party | Minimal controls anyone learns in seconds; very short rounds; the fun is social, the players are side by side | Few buttons (aim, FIRE, DASH, POWER); matches of 30–120 s; rematch in one tap (FR-19) | Sharing one small screen: every player gets their own phone (FR-05–FR-09) |
| Mini Militia | Local network play made it the game friends played together in one room; 2D physics movement gives a high skill ceiling | LAN as a first-class method, found automatically instead of typed (FR-05, FR-06); physics-driven movement (recoil) | Pay-to-win items and random rewards; local play moved to a separate app |
| Brawl Stars | Matches under three minutes fit a break; constant feedback (kills, score, rematch); bots keep friendly rooms playable | Short timed mode with clear scoring (FR-15); bots in rooms (FR-23); result screen and rematch (FR-18, FR-19) | 2.2 GB download; characters to unlock and upgrade before matches feel even; online only |

### 1.8.3 What players complain about

Store reviews show the problems real players meet. The reviews shown on each competitor's US App Store page were read on 2026-11-04; this is a small first sample and is not counted. Huy extends this to the 30 newest 1–3-star Google Play reviews of each competitor during COL-04 and counts the themes. Themes are summarised, never quoted at length.

**Table 1.22 — Recurring complaints in public reviews**

| Theme | Seen in | Count in 30 Google Play reviews | Requirement it informs |
| --- | --- | --- | --- |
| Paying for power (random items, upgrades) feels unfair | Mini Militia | `TODO(team)` | Product vision: free, no ads, no pay-to-win (1.12); skins are cosmetic only (FR-02) |
| Cheaters and modified clients | Mini Militia | `TODO(team)` | Host-authoritative model: the host decides every hit and score (chapter 4, section 4.2) |
| No tutorial; new players thrown into unbalanced lobbies | Mini Militia | `TODO(team)` | FR-29 tutorial and hints; FR-22 Easy bots to practise against |
| An update removed playing together without Internet | Mini Militia | `TODO(team)` | FR-05, FR-06 LAN as a Must; FR-04 offline |
| Several people crowded on one phone | Astro Party | `TODO(team)` | Each player on their own phone |
| `TODO(team)`: Brawl Stars themes | Brawl Stars | `TODO(team)` | `TODO(team)` |

### 1.8.4 Timed play sessions

`TODO(team)`: the desk research of COL-04 is done, but its document states that the play sessions are not. Huy plays each competitor and today's Astro Clash build for 30 minutes on the same Android test phone (task COL-04), starting from a fresh install, and fills Table 1.23. Time is measured with a stopwatch from the tap on the app icon to the first moment the player controls a character in a match. Reference screenshots from the COL-04 document are in `docs/report/a01/figures/competitors/`; Huy confirms where each came from or replaces it with one from the session, and they go into Figure 1.4. If a competitor is not on Google Play in Vietnam (Astro Party had no current listing found on 2026-11-04), play the iOS version and say so.

**Table 1.23 — First-session benchmark** (fresh install, same Android phone)

| Measure | Astro Clash | Astro Party | Mini Militia | Brawl Stars |
| --- | --- | --- | --- | --- |
| Installed size after first launch (MB) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Extra download at first launch (MB) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Time from icon to first match (s) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Taps from icon to first match | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Account or sign-in prompt before playing (yes/no) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Ads seen in 30 minutes | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| A friend in the same room can join with no Internet (yes/no) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |
| Match against bots in airplane mode (yes/no) | `TODO(team)` | `TODO(team)` | `TODO(team)` | `TODO(team)` |

**Figure 1.4 — Competitor screens from the play sessions**

![Screenshots of each competitor's first menu, room screen and in-match HUD, with Astro Clash's for comparison, from the COL-04 sessions (tasks COL-04, DRW-03)](../../report/a01/figures/fig-1-4-competitor-screens-from-play.png)

---

## 1.9 SWOT

The lecture's SWOT separates what the team controls (strengths, weaknesses) from what it does not (opportunities, threats), and ends with a strategic move. Table 1.24 is the SWOT of Astro Clash; Table 1.25 crosses its quadrants into moves (the TOWS form of SWOT), each tied to a requirement.

**Table 1.24 — SWOT of Astro Clash**

| | Helpful | Harmful |
| --- | --- | --- |
| **Internal** | **Strengths.** S1 Recoil-only movement, unique among the competitors (Table 1.20). S2 Three connection methods with the same rules, already working: offline, LAN with rooms found automatically, online with a code. S3 Bots in every method, so a match never waits for people. S4 No account, no ads, no purchases. S5 Small download target (≤ 150 MB). S6 English and Vietnamese. S7 Host-authoritative networking already built, so hits and scores are decided in one place. | **Weaknesses.** W1 Little content: one ship (with skins), a few maps, two modes. W2 A team of three with a deadline of weeks and no art or marketing budget. W3 Unusual controls must be learned. W4 No player base yet, so leaderboards start empty. W5 iOS is untested on a real device. W6 Backend features are not built yet (section 7.4). |
| **External** | **Opportunities.** O1 Very high phone and Internet use in Vietnam (Table 1.1). O2 Mobile is the largest games platform (Table 1.1), yet the leaders are large online-only downloads. O3 Same-room play on separate phones is underserved: one competitor shares a device, another moved LAN play to a separate app. O4 Students meet daily in classes and dormitories with shared Wi-Fi. O5 Players increasingly notice data collection (privacy labels in Table 1.20). | **Threats.** T1 Large free-to-play games already own players' break time and friend groups. T2 Campus and public Wi-Fi often block device-to-device traffic (client isolation), which breaks LAN discovery. T3 Store rules change every year (target API level, Data safety). T4 Free tiers of Unity Gaming Services and Supabase may change. T5 Players may reject controls they have never seen. |

**Table 1.25 — Strategic moves from the SWOT**

| Move | Quadrants | Action | Requirements |
| --- | --- | --- | --- |
| **M1 (main strategic move)** | S2, S3, S4 + O3, O4 against T1 | Win the same-room moment the big games ignore: a free game with no account where friends on the same Wi-Fi find each other's rooms and fight within a minute, with bots filling empty seats; it does not try to replace their main game, it fills the break | FR-04–FR-06, FR-23, NFR-02, NFR-03 |
| M2 | S2 against T2 | When the Wi-Fi isolates devices, the same room is reachable by its online code; joining by address stays as a manual fallback | FR-06, FR-07–FR-09, AC-06.x |
| M3 | S1 + W3 against T5 | Teach recoil in the first minute: tutorial pages, on-screen hints, Easy bots that forgive mistakes; test it with real players | FR-29, FR-22; T3 in the playtest; U-1 |
| M4 | S4 + O5 | Collect only what play needs and say so in the store listing | FR-03, FR-33, NFR-16, NFR-19 |
| M5 | W1, W2 | Depth over breadth: two modes and seven power-ups balanced well instead of more ships; extra content is Could or Won't | Chapter 2, MoSCoW |
| M6 | W4 | Count matches against bots on the leaderboard so it has content from the first day | FR-27 (decision of 2026-11-04, Appendix B) |
| M7 | T3, T4 | Track the target API rule and service limits as NFRs with sources, and keep the backend replaceable behind an API client | NFR-08, NFR-19, CMP-22 |

DRW-04 draws Table 1.24 as a 2 × 2 graphic for the slides.

---

## 1.10 Unique Selling Proposition

The lecture derives the USP from three overlapping circles: what our product does well, what players want, and what competitors do well. Table 1.26 places each candidate feature in its zone, using the competitor comparison (Table 1.20) for the third circle and the survey (Table 1.10) for the second.

**Table 1.26 — USP zones**

| Zone (lecture) | Meaning | Astro Clash features in it | Evidence |
| --- | --- | --- | --- |
| **Winning zone** | We do it well, players want it, competitors do not match it | Every friend on their own phone in the same room, found automatically, no Internet needed; no account; recoil-only movement | Table 1.20 rows 1–3 and "movement model"; players' wish: Q10 same place or both 45.7%, Q12 same Wi-Fi 54.3% and no login 74.3%, Q13 mean 3.71 |
| Risky zone | All three overlap: a battleground won on execution | Short matches; free to play; online play with friends | Brawl Stars (under 3 minutes, online), Mini Militia (online); Q12 short matches 57.1%, room code 88.6% |
| Losing zone | Players want it and a competitor does it better | Many characters, maps and modes; polished art; large online player base; global matchmaking | Brawl Stars (Table 1.20, 1.21) |
| "Who cares" zone | We and competitors fight over something players do not care about | Hypothesis: ranked seasons and long progression for a game played in breaks | None of the 14 answers to Q17 asks for ranked seasons or progression. `TODO(team)`: confirm with the interviews; if players do care, FR-27 (leaderboard) rises |

A full match against bots with no network is something competitors do not match, but only 42.9% of respondents rate it 4–5 (H-4 refuted), so it is not in the winning zone or the USP. It stays in the product as FR-04.

**The USP**, from the winning zone:

> **Every shot is also your move.** Open Astro Clash and you and your friends are fighting on your own phones in under a minute — on the same Wi-Fi, online with a code, or alone against bots. No account, no ads, no pay-to-win.

Table 1.27 shows that each claim in the USP is a requirement with an acceptance test, so the USP is a promise A02 can check rather than a slogan.

**Table 1.27 — USP claims and how A02 checks them**

| Claim | Requirement | Acceptance check |
| --- | --- | --- |
| Every shot is also your move | FR-12 | AC-12.2: each shot pushes the ship opposite to the aim |
| In under a minute | NFR-02, FR-04, FR-11 | Cold start < 5 s; U-1 practice match ≤ 30 s (chapter 6) |
| On your own phones, same Wi-Fi | FR-05, FR-06 | AC-05.x, AC-06.x: room found and joined with one tap |
| Online with a code | FR-07, FR-09 | AC-07.x, AC-09.x |
| Alone against bots | FR-04, FR-21, NFR-05 | Full match in airplane mode |
| No account | FR-03 | Anonymous sign-in in the background; the game stays playable if it fails |
| No ads, no pay-to-win | Product vision (1.12) | Code review: no advertising or purchase SDK in the build; skins change only the look (FR-02) |

### 1.10.1 The core loop as the value proposition

The CO3045 view of a game adds the *core loop*: the short cycle of actions a player repeats every few seconds. In Astro Clash the loop is one decision repeated: **a shot is an attack, it costs ammunition and it moves the ship** (design pillar "every shot is a commitment"). Figure 1.5 shows the loop; because one cycle takes about a second and a match 30–120 seconds, the loop fits matches that a break can hold and a longer session can repeat, and because the movement comes from shooting, two players with the same few buttons still play very differently, which keeps short matches varied.

**Figure 1.5 — Core loop of Astro Clash: shoot, move, dodge, score**

```mermaid
flowchart TD
    A[Read the arena: enemies, bullets, power-ups] --> B[Aim with the joystick]
    B --> C[FIRE: bullet out, ship pushed backwards]
    C --> D{Hit?}
    D -- yes --> E[Damage or kill, score +1]
    D -- no --> F[New position, maybe closer to danger]
    E --> G[Manage resources: ammo reloads, dash charges, power-up]
    F --> G
    G --> H[DASH or power-up to dodge or reposition]
    H --> A
```

**Figure 1.6 — USP zones of Astro Clash**

![USP Venn diagram: our strengths, what players want, what competitors do well, with the winning zone highlighted and the features of Table 1.26 placed in each zone (task DRW-05)](../../report/a01/figures/fig-1-6-usp-zones.png)

---

## 1.11 Findings → Requirements

Every requirement in chapters 2 and 3 must come from somewhere. Table 1.28 traces the findings that do not depend on the survey, from desk research, competitor analysis and the lecture, to the requirements they produced or shaped. Table 1.29 holds the survey findings, and the interview findings once they exist. Chapter 7 adds the FR → UC → SCR → CMP chain after these sources.

**Table 1.28 — Findings from desk research, competitors and the lecture**

| ID | Finding | Source | Requirements produced or shaped |
| --- | --- | --- | --- |
| F-01 | The closest party shooter puts every player on one device | Astro Party listing (Table 1.20) | Each player on their own phone: FR-05–FR-09 are Must |
| F-02 | Local network play was moved to a separate app, and players complained when they could no longer play together without Internet | Mini Militia listings and reviews (Tables 1.20, 1.22) | FR-05, FR-06 Must, with rooms found automatically; NFR-07 (no extra permission for LAN on Android) |
| F-03 | The leading short-match PvP game is a 2.2 GB download | Brawl Stars listing | NFR-03 (APK ≤ 150 MB) |
| F-04 | Battles under three minutes are a proven format on phones | Brawl Stars listing | FR-10 (Quick Match 30–120 s), FR-15, FR-17 (3 s countdown) |
| F-05 | Paying for power and random items is a top complaint | Mini Militia reviews | Vision: free, no ads, no pay-to-win; FR-02 skins are cosmetic only |
| F-06 | Cheaters with modified clients spoil matches | Mini Militia reviews | Host-authoritative model (chapter 4, section 4.2): clients send inputs (API-24–API-26), the host decides hits and scores |
| F-07 | New players get no tutorial and lose to experienced ones | Mini Militia reviews | FR-29 (tutorial, hints, power-up guide), FR-22 (Easy bots) |
| F-08 | A competitor is English only, while the target players are Vietnamese | Mini Militia listing; target users (1.2) | NFR-15 (English and Vietnamese), FR-28 (language setting) |
| F-09 | Competitors link location, contact data and identifiers to the user and use some for tracking | Privacy labels (Table 1.20) | FR-03 anonymous sign-in, NFR-16 (minimal data), NFR-19 (Data safety), FR-33 (delete online data) |
| F-10 | Mobile networks are unstable and data-limited | Lecture, Chapter 1; Table 1.1 | FR-04, FR-24 (lost connection ≤ 5 s), NFR-04, NFR-05, NFR-12, NFR-14 |
| F-11 | Battery and heat limit play on phones | Lecture, Chapter 1 | NFR-10, FR-28 (30/60/120 FPS cap) |
| F-12 | Sessions are short and interrupted | Lecture, Chapter 1 | NFR-02 (cold start), NFR-22 (back from background), FR-20 (pause and leave) |
| F-13 | Shared Wi-Fi may block device-to-device traffic | SWOT T2 | FR-07–FR-09 online fallback; FR-06 join by address |
| F-14 | A game for this course must integrate AI, and bots are enough | Rubric, Assignment | FR-21, FR-22, FR-23 Must; AI-04, AI-05 future directions |
| F-15 | Phones and Internet are near-universal and Android-first in the target market | Table 1.1 | NFR-08 (Android 8.0 to 16), iOS Could |
| F-16 | Players differ in handedness and colour vision | Accessibility (lecture, Chapter 2) | FR-28 (left-handed layout, button size), NFR-09 |

**Table 1.29 — Findings from the survey and interviews**

| ID | Finding (with its figure or quote) | Source | Requirements confirmed, changed or added |
| --- | --- | --- | --- |
| S-01 | 54.3% of sessions last 15 minutes or more; 45.7% are under 15 minutes (H-1 refuted) | Q6, Table 1.8 | Changes part (4) of the problem statement; FR-10 default of 120 s confirmed; adds W-28 under FR-29 (section 7.4) |
| S-02 | Joining with a code is the most valued feature (mean 4.31, 88.6% rate 4–5); 77.1% play online apart or both ways | Q10, Q12; Tables 1.9, 1.10 | Confirms FR-07, FR-09 |
| S-03 | Lag and weak networks are the top pain point (65.7%) | Q11, Table 1.9 | Confirms NFR-04, FR-24 |
| S-04 | Only 42.9% rate play with no network 4–5 (H-4 refuted) | Q12, Table 1.10 | Removes no network from the USP; FR-04 and NFR-05 stay Must |
| S-05 | 74.3% rate playing without login 4–5; 37.1% name accounts as a pain point | Q11, Q12; Tables 1.9, 1.10 | Confirms FR-03 |
| S-06 | 91.4% accept a download of 50–150 MB or more | Q15, Table 1.11 | Confirms NFR-03 |
| S-07 | Interest in recoil-only movement has a mean of 3.71 (H-6 confirmed); bots are rated 4–5 by 60.0% (H-5 confirmed) | Q12, Q13; Tables 1.10, 1.11 | Confirms FR-12, USP, FR-21–FR-23; FR-32 stays Should |
| S-08 | Moving and resizing buttons is the least valued feature (28.6% rate 4–5); 5.7% are left-handed | Q12, Q14; Tables 1.10, 1.11 | FR-28 stays for accessibility (F-16), not because of demand |
| I-01 | `TODO(team)` (from Table 1.15) | Section 1.6, P… | `TODO(team)` |
| I-02 | `TODO(team)` | | |

`TODO(team)`: Hưng fills the interview rows of Table 1.29 from section 1.6 (at least three findings). A finding that changes a requirement updates chapter 2 or 3 in the same change and gets a row in Appendix B.

---

## 1.12 Product Vision and MVP

**Vision statement** (Moore's template: for … who …, the product is … that …; unlike …, it …):

> For **students who want a quick fight with friends between classes**, who are put off by accounts, long downloads and games that need the Internet, **Astro Clash** is a **2D space-duel game for Android** that gets everyone playing on their own phone in under a minute, on the same Wi-Fi, online or alone against bots. **Unlike** party games that share one screen and big PvP games that are online-only and grind-heavy, **Astro Clash** turns every shot into movement and works anywhere, with no account, no ads and no pay-to-win.

The lecture judges an app on three pillars; a weak pillar drags the whole product down. Table 1.30 states the goal of each pillar for Astro Clash and how it is measured.

**Table 1.30 — The three pillars of the product and their measures**

| Pillar (lecture) | Goal for Astro Clash | Measure | Where specified |
| --- | --- | --- | --- |
| User experience | A new player is in a match in well under a minute and understands recoil in the first match | U-1 ≤ 30 s; T3 crossed the arena by 4 of 5 playtesters `TODO(team)`; NFR-02 | Chapter 6, section 6.11; section 1.6 |
| Security and privacy | Store only what play needs; no secret in the app; the player can delete their online data | NFR-06, NFR-16, NFR-19, FR-33 | Chapter 3, sections 3.5–3.6 |
| Business goals | Free, no ads, no purchases; running costs zero by staying within the free tiers of Unity Gaming Services and Supabase; success for this release is 100% of Musts accepted in A02 and players asking to play again (interview question 11, median ≥ 4 of 5 `TODO(team)`) | Rubric 2.1; Table 1.15 | Chapter 2, section 2.6; chapter 4, section 4.7 |

**Business model.** The lecture's material on free-to-play games shows how they earn money: advertising, purchases of power or time, and passes. Astro Clash deliberately uses none of them in this version, because the reviews (Table 1.22) show that paying for power is what players resent most and because the product is a course project; the free tiers of the services cover a class-sized player base. If the game were released more widely, the only model consistent with the vision would be cosmetic purchases (ship skins, FR-02), never power.

**MVP.** The lecture's lifecycle runs Idea → Prototype → MVP → User feedback → Improvement → Production release. The prototype already exists (recoil movement, LAN, online rooms, bots). The MVP is exactly the 29 Must requirements of chapter 2, section 2.7: the smallest product that solves every part of the problem statement. Table 1.31 shows that each part of the statement has at least one Must behind it, and that nothing in the MVP is there without a reason from this chapter.

**Table 1.31 — The problem statement covered by the MVP**

| Part of the problem statement | MVP requirements (Must) | Finding behind it |
| --- | --- | --- |
| (1) In a match less than one minute after opening the app | FR-04, FR-11, FR-17, NFR-02 | F-12, H-1 |
| (1) Without creating an account | FR-01, FR-03 | F-09, H-3 |
| (2) Every friend on their own phone, same Wi-Fi | FR-05, FR-06, FR-10, FR-23 | F-01, F-02, H-2 |
| (2) Online with a room code | FR-07, FR-08, FR-09, FR-24 | F-10, F-13 |
| (3) Full match with no network, against bots | FR-04, FR-21, FR-22, NFR-05 | F-10, F-14, H-4, H-5 |
| (4) Matches of at most two minutes | FR-10, FR-15, FR-16, FR-18, FR-19, FR-20 | F-04, F-12, H-1 |
| The core loop itself | FR-12, FR-13, FR-14, FR-29 | F-07, H-6 |
| Results kept and the player in control of their data | FR-25, FR-26, FR-28, FR-33 | F-09, F-16 |

The Should items (FR-27 leaderboard, FR-31 ricochet, FR-32 level per bot) are the *improvement after feedback* stage: the survey and playtests decide which comes first (H-5, Table 1.26). Everything else, including AI-04 (AI Coach) and AI-05 (machine-learning bot), is a future direction (chapter 2, Table 2.31).

---

## Rubric Check

**Table 1.32 — Coverage of the Excellent band of criterion 1.1**

| Excellent phrase (rubric 1.1) | Where this chapter meets it | Status |
| --- | --- | --- |
| Clear problem statement | 1.1 context with sourced figures (Table 1.1); 1.2 statement in the lecture's template, split into six checkable claims (Table 1.2) and eight hypotheses with pass marks fixed before the results were read (Table 1.3); 1.12 vision statement and the MVP mapped to each part of the statement (Table 1.31) | Met; hypothesis results filled from the survey (two refuted and applied); figures re-checked by Huy `TODO(team)` (COL-05) |
| Stakeholders | 1.3, Table 1.4: twelve stakeholders with type, interest, needs, the requirements serving them and their place on the power/interest grid | Met |
| Personas | 1.7, Tables 1.16–1.18: three personas with all four parts of the lecture's definition, a design test and the requirements each drives; Figure 1.3 | Structure met and checked against the survey; **hypotheses until** the interviews check the remaining lines `TODO(team)` (COL-03, DRW-02) |
| Evidence of real elicitation: surveys | 1.4 method (Table 1.5, Figure 1.1, ethics, limits); 1.5 result tables 1.6–1.12 and Figure 1.2; Appendices C and E | Met with n = 35 (Appendix E); channels and Figure 1.2 `TODO(team)` (COL-02, DRW-01) |
| Evidence of real elicitation: interviews | 1.6, Tables 1.13–1.15 with playtest tasks tied to FRs; Appendices D and F | Method met; **results `TODO(team)`** (COL-03) |
| Evidence of real elicitation: competitor app analysis | 1.8: three competitors (Table 1.19), feature comparison from store pages (Table 1.20), why each works (Table 1.21), review themes (Table 1.22), timed session benchmark (Table 1.23), screenshots (Figure 1.4); 1.9 SWOT and strategic moves (Tables 1.24, 1.25); 1.10 USP zones and claims (Tables 1.26, 1.27, Figures 1.5, 1.6) | Met from public sources; session numbers, Google Play re-check and screenshots `TODO(team)` (COL-04, DRW-03, DRW-05) |
| (Supports 1.7) findings traced to requirements | 1.11, Table 1.28 (16 findings → FR/NFR) and Table 1.29 for the survey and interviews | Met for desk research and the survey; interview rows `TODO(team)` |

### Self-grade

**Good today, Excellent once COL-03–COL-05 are in.** The survey now gives real evidence: 35 responses, eight hypotheses judged against pass marks set in advance, two of them refuted and applied, and personas checked and partly rewritten. What still holds the chapter below Excellent is the rest of what the rubric's word *real* asks for: the interviews and the competitor play sessions. With those filled into their slots (and Appendix F present), nothing structural is left to add.

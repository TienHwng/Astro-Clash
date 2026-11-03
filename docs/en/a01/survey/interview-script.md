# Interview and Playtest Script

> Elicitation tool for A01 chapter 1 (criterion 1.1) and the usability evaluation in chapter 6 (section 6.11). Owner: Huy, with another member as note-taker when possible.
> Target: **5 sessions by 2026-11-06**, about 20 minutes each, with people outside the team. Pick at least one iOS user, one person who rarely plays games, and one who plays PvP games every day.
> Run the sessions in Vietnamese; write the notes in English or Vietnamese, but translate the quotes used in A01 into English.

## Before the Session

- An Android phone with the latest APK installed and charged; a second phone for the LAN task if possible.
- A stopwatch (or screen recording, only with permission) and one copy of the note sheet below per participant.
- Give each participant a code, P1–P5. Never write their full name in the repo.

## 1. Introduction and Consent (2 minutes)

Say, in your own words:

> "Thanks for helping. We are designing a mobile game for a course assignment. We are testing the game, not you, so there are no wrong answers. Please think out loud while you play. The session takes about 20 minutes. Your answers are anonymous and only used for the assignment. May I take notes [and record the screen]?"

Record the answer to the consent question on the note sheet. Stop if the answer is no.

## 2. Warm-up: Habits (4 minutes)

1. Which games do you play on your phone now? How long is a usual session, and where are you when you play?
2. Tell me about the last time you played a game together with friends. How did you start it, and what went wrong?
3. What makes you stop playing a mobile game after a few days?

## 3. Pain Points with Multiplayer (4 minutes)

4. When you want to play with friends sitting next to you, what do you do today? What is annoying about it?
5. How do you feel about creating an account or logging in before you can play?
6. Have you ever wanted to play without internet (bus, weak Wi-Fi)? What did you do?
7. When there are not enough friends to play, would you play against bots? What would make bots fun or boring?

## 4. Playtest Tasks (8 minutes)

Give one task at a time and do not help unless the participant is stuck for 60 seconds. Record time, success (yes / with help / no) and what they said or did wrong.

| Task | Instruction to read | Screens | Success means | Requirement |
| --- | --- | --- | --- | --- |
| T1 | "Choose a name for your pilot." | SCR-01 | Name saved | FR-01 |
| T2 | "Start a practice match against bots." | SCR-01, SCR-09 | Match starts | FR-04 |
| T3 | "Play for one minute. Try to move to the other side of the arena." | SCR-10 | Reaches the other side using recoil or dash | FR-12, FR-13 |
| T4 | "Pick up a power-up and use it." | SCR-10 | Power-up used | FR-14 |
| T5 | "Finish the match and tell me who won." | SCR-12 | Reads the result correctly | FR-18 |
| T6 | "Make the buttons bigger and switch the language." | SCR-14 | Both settings changed | FR-28 |
| T7 (optional, two phones) | "Your friend is on the same Wi-Fi. Join their game." | SCR-06 | Joins the LAN match | FR-05, FR-06 |

## 5. Follow-up Questions (2 minutes)

8. What was the hardest part of controlling the ship? What did you expect to happen when you pressed DASH?
9. Was there a moment when you did not know what was happening on screen?
10. If you could change one thing before inviting your friends, what would it be?
11. On a scale of 1–5, how likely are you to play this again with friends? Why?

## 6. Close (1 minute)

Thank them. Do not promise features.

## Note Sheet (one per participant)

```
Participant: P_   Date:            Interviewer:          Note-taker:
Consent: yes / no    Screen recording: yes / no
Age group:      Occupation:      Phone and OS:        Plays PvP: daily / weekly / rarely

Q1–Q3 habits:
Q4–Q7 pain points:

| Task | Time (s) | Success (Y / help / N) | Errors and quotes |
| T1 | | | |
| T2 | | | |
| T3 | | | |
| T4 | | | |
| T5 | | | |
| T6 | | | |
| T7 | | | |

Q8–Q11 follow-up (Q11 score: _/5):
Best quote (exact words):
Observed problems (screen, what happened, severity 1–3):
```

## After All Sessions

Summarise in `survey/interview-notes.md` (Huy; it becomes Appendix F):

- A table of the 5 participants (code, age group, OS, play frequency).
- Task completion rate and average time for T1–T7, and the observed problems with their severity: these feed A01 section 6.11 and any change to the screens.
- Five to eight findings, each with one supporting quote and the FR, NFR or SCR it affects.

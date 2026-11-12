# AI Feature Specification — Draft

> The lecturer requires a game to integrate AI, and bots are enough. The bots (AI-01 to AI-03) meet that requirement; AI-04 and AI-05 are future directions that are not built now. This file describes the planned AI features as input for A01 (use cases, acceptance criteria, architecture, API). All numbers are proposed values and must be adjusted after playtesting.
> MoSCoW here is a proposal awaiting team confirmation (see `decisions.md`).

| Code | Feature | Proposed MoSCoW |
| --- | --- | --- |
| AI-01 | Opponent bot | Must |
| AI-02 | 3 difficulty levels | Must |
| AI-03 | Add bots to LAN/Online rooms | Must (decided 2026-11-02) |
| AI-04 | AI Coach after a match (LLM via backend) | Won't (this version; future direction) |
| AI-05 | Machine-learning bot (ML-Agents) | Won't (this version) |

## AI-01 — Opponent Bot

The bot controls one ship like a player: same recoil rules, ArcDash, limited ammo, power-ups. The bot **does not cheat**: it only uses information that the player can also see, and it goes through the same input path as a human (aiming, firing, dashing, using power-ups).

**Finite State Machine (FSM):** Must, including Evade (decided 2026-11-02). The current `BotBrain.Think()` uses a priority list without Evade and is rewritten to these states before A02.

| State | When it enters | What it does |
| --- | --- | --- |
| Roam | No target within range | Fires lightly to move toward an empty area or a power-up |
| Chase | A target is outside effective firing range | Fires opposite the target's direction so recoil pushes the ship closer |
| Attack | A target is within range and has a direct firing line (via 1 ricochet on Hard: Should, FR-31) | Aims with prediction, then fires |
| Evade | A bullet is about to hit (collision predicted within T seconds) | ArcDash or fire to dodge |
| Collect | A power-up is closer than the target | Moves to pick it up |
| Reload | Out of ammo | Keeps distance, dodges, waits for ammo to recharge |

The bot makes decisions on a cycle (e.g., every 0.1–0.3 seconds depending on difficulty), not every frame, to save CPU on the phone.

**Lead targeting (predictive aiming):** for a target at position P with velocity V, and a bullet of speed s fired from position B, find the smallest positive time t satisfying |P + V·t − B| = s·t, then aim at P + V·t. Add a random angular error according to difficulty.

**Recoil to move:** to move in direction D, fire in direction −D. Velocity after firing: v' = v + (−d̂ · reactionForce / mass).

**Ricochet reflection:** the direction after a collision is r = d − 2(d·n)n, where n is the wall normal. The bot can pre-calculate one bounce to shoot around corners. Bullets do not bounce in the current code (they are removed on first contact), so ricochet bullets and these shots are a **Should** (FR-31, decision 2026-11-02).

## AI-02 — Difficulty Levels

Values of the running build (`Bots.Profile()` in `Bots.cs`), the same as chapter 2, Table 2.28 (decision 2026-11-12).

| Parameter | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Decision cycle | 0.25 s | 0.12 s | 0.07 s |
| Aim error | ±15° | ±7° | ±3° |
| Lead factor (predictive aiming) | 0.2 | 0.7 | 0.95 |
| Delay between shots | 0.8–1.3 s | 0.4–0.8 s | 0.28–0.5 s |
| Engage range | 16 units | 22 units | 26 units |
| Chance per decision to dash at an enemy within 7 units | 8% | 25% | 40% |
| Wait between items | 3 s | 1.2 s | 0.6 s |
| Chance to dodge a bullet predicted to hit within 0.5 s (Evade state, **Planned**, W-04) | 20% | 50% | 85% |
| Fires via ricochet (Should, FR-31, not built) | No | No | Yes |

Today these values are written in `Bots.cs`; W-03 moves them unchanged into a ScriptableObject (`BotProfileSO`) so they can be tuned without changing code. Measurable acceptance criterion example: in 20 test matches on Easy, a new player wins at least 70%.

## AI-03 — Bots in LAN/Online Rooms

- The host adds or removes bots in the lobby and chooses one difficulty for all bots in the match (Must, FR-22). A difficulty for each bot is a Should (FR-32, decision 2026-11-02).
- Bots run on the host's device (host-authoritative) and are synchronized to clients like normal players.
- A bot takes one slot within the limit of 8 ships per match (decided 2026-11-02).
- If the host leaves the room, the bots disappear with the match.

## AI-04 — AI Coach After a Match (future direction, not built now)

> Kept as a design for later. A01 can present it as a future direction; it is not part of the A02 acceptance scope.

**Flow:** match ends → the app collects match statistics → sends them to the backend → the backend calls the LLM with a fixed prompt → returns 3 short tips → the app displays them on the result screen.

**Data sent (no personal information):** mode, duration, number of shots, hit rate, kills, deaths, suicides, number of ArcDashes, power-ups used, most common cause of death.

**Proposed API:**
- `POST /coach/analyze` — body is the match statistics; returns `{ "tips": ["...", "...", "..."] }`.
- Errors: 400 (invalid data), 401 (not logged in), 429 (daily call limit exceeded), 503 (LLM not responding).
- App handling: 429, 503 or no network → show pre-written tips based on simple rules (e.g., hit rate < 20% → suggest predictive aiming), without blocking the player.

**Security:** the LLM API key lives only on the backend. The app calls the backend over HTTPS with the user's login token. A per-user daily call limit controls cost.

## AI-05 — Machine-Learning Bot (Won't)

Unity ML-Agents (reinforcement learning) was considered. It was excluded from this version because it requires time-consuming training in Python, is hard to combine with Netcode, and is hard to explain during the oral defense. It is listed under Won't so A01 shows it was considered and why it was rejected.

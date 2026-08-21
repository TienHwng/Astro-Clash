# Astro Clash — Core Game Design Document

> **Status:** Vertical Slice Baseline 1.0  
> **Updated:** 2026-08-22  
> **Purpose:** Concise source of truth for confirmed player-facing rules.  
> `TBD` marks ideas that still require a design decision or playtest.

## 1. Game Identity

Astro Clash is a competitive Free-for-All PvP space-arena game for 2–6 players. Team mode is reserved for future discussion.

Ships do not use WASD or arrow-key movement. Players primarily move by firing: every shot pushes the ship in the direction opposite to the projectile. Attacking, moving, evading, and managing ammunition are therefore part of the same decision.

The second movement option is ArcDash, an orbital dash around the mouse position. Together with asymmetric ships, ricochet weapons, explosions, power-ups, destructible objects, and nebula concealment, the game focuses on prediction, positioning, deception, and mechanical mastery.

### Core pillars

- **Every shot is a commitment:** firing attacks, consumes ammo, and changes position.
- **Movement through mastery:** recoil and ArcDash replace conventional directional movement.
- **Readable counterplay:** powerful attacks remain avoidable through prediction and reaction.
- **Asymmetric ships:** ships change mechanics, not only numeric stats.
- **Dynamic arenas:** geometry, asteroids, explosions, and nebulae affect combat.
- **Pre-match builds:** limited upgrade points create different strategies.

### Vertical slice scope

- Online multiplayer with host-created rooms and solo practice support.
- Built with Unity for Windows and Linux.
- Uses a host-authoritative listen-server model: the hosting player's process runs the authoritative match simulation and also participates as a client.
- Uses custom client-side prediction, server reconciliation, and remote-entity interpolation for responsive online movement.
- One playable ship: Striker.
- Five power-ups: Shield, Armor Repair, Mine, Laser, and Missile.
- Core recoil movement, ArcDash, Armor/Hull, pilot recovery, scoring, multi-round matches, asteroids, breakable blocks, nebulae, and random maps.
- The Twin, Spectre, Nova, Clone, Team mode, map hazards, player-placed blocks, and between-round build changes are post-slice work.

## 2. Match and Round Rules

### 2.1 Match flow

1. Players join a lobby.
2. A 30-second selection phase begins. Each player selects a ship and allocates its upgrade points.
3. Players lock in their selection, but may unlock and edit it before the match starts.
4. After every player has locked in, all selected ships and builds are revealed.
5. The host starts the match; ships and builds are then locked for the full match.
6. The room loads a random map from the host-selected map pool and assigns balanced spawn points defined by that map.
7. Players fight until only one player remains alive.
8. Scores are updated and a completely new round begins on a randomly selected map.
9. The match ends after a round when one player has a unique winning score at or above the Target Score.

Maps are selected independently and may repeat. Every new round resets the map, asteroids, mines, power-ups, destroyed objects, placed objects, and other round state.

At the start of each round, ships receive full Hull, full Armor allowed by their build, and full ammunition.

### 2.2 Room settings

| Setting | Default/Rule |
| --- | --- |
| Maximum players | 6 |
| Start requirement | The host may start with any number of players, including only the host |
| Target Score | 5 |
| Pilot recovery time | 4 seconds by default; configurable |
| Map pool | Selected by the host |
| Ship and build selection | 30 seconds |

- Players select and configure their ships simultaneously.
- Ship choices remain hidden until every player has locked in.
- A player may unlock and revise a locked selection before the host starts the match.
- When the 30-second timer expires, every unlocked player is automatically locked with their current ship and build.
- Once every player is locked in, all selected ships and builds are revealed and the host may start the match.
- Duplicate ship selections are allowed without limit.
- The Twin occupies one player slot despite controlling two ship entities.
- A host who starts alone enters a practice match with scoring disabled.

### 2.3 Disconnection

- A player who disconnects during a match is eliminated from the current round.
- Disconnecting does not award or subtract points.
- A player who reconnects spectates for the remainder of the current round and rejoins play at the start of the next round.
- The disconnected player's slot is reserved until the match ends.
- Choosing Leave Match follows the same rule as disconnecting: the player is eliminated from the current round and their slot remains reserved until the match ends.
- In the vertical slice, losing the host ends the match and returns connected clients to the lobby flow.
- Automatic host migration remains a post-slice feature; its future host candidate may be selected randomly.
- There is no dedicated spectator role or spectator seat.
- Spectating is only a temporary state for an eliminated player or a returning disconnected player waiting for the next round.
- New players cannot enter an active match to spectate.
- If a disconnection leaves only one player alive, the round ends immediately without the normal 1-second grace period.
- If only one player remains connected between rounds, the match ends immediately and that connected player wins.

When a match ends normally or through disconnection, the room remains open and all connected players return to its lobby.

### 2.4 Scoring

- Destroying a ship does not award a point.
- Killing a pilot awards 1 point to the killer.
- Self-killing a pilot subtracts 1 point from that player.
- Map hazards are outside the MVP. If introduced later, a pilot killed by one loses 1 point.
- Scores cannot fall below 0.
- Self-damage includes any damage source owned by that player, including ricochets, mines, and explosions.
- If remaining players eliminate one another simultaneously, no one receives a point.
- The last survivor receives no survival bonus.
- Reaching Target Score does not stop the current round; the round is always completed first.

### 2.5 Round start and end

- A round begins with a 3-second countdown.
- Players may aim during the countdown but cannot move, shoot, ArcDash, use a skill, or activate a power-up.
- Ships receive 0.5 seconds of protection when control is enabled.
- Projectiles pass through protected ships without being destroyed.
- When only one player remains alive, the survivor and score are locked.
- Gameplay continues for a 1-second grace period, but kills and penalties during it do not change score or survivor status.
- The result screen then appears for 5 seconds and shows current scores, round kills, round penalties, and current builds.

### 2.6 Sudden death

If multiple players reach the winning score after the round, only the tied highest-scoring players participate in sudden death. Other players spectate.


## 3. Core Controls and Movement

### 3.1 Default controls

| Input | Ship | Pilot |
| --- | --- | --- |
| Left mouse button | Fire selected weapon | Accelerate toward cursor while held |
| Right mouse button | Hold ArcDash; release to end early | Phase Blink |
| Mouse wheel up/down | Select ArcDash direction | — |
| E | Equip/unequip stored weapon power-up | — |
| Q | Ship-specific ability, when available | — |
| Space | Switch The Twin's active entity | — |
| Arrow keys while spectating | Cycle followed player | — |

Control remapping is deferred; the MVP uses the fixed default bindings above.

### 3.2 Recoil movement

- Primary fire uses the left mouse button.
- Every normal or weapon-power-up shot creates recoil opposite to its firing direction.
- Recoil combines with the ship's current momentum.
- Reaction Force controls recoil strength.
- Mine, Laser, Missile, and Nova projectiles all create recoil.
- Ammunition is restored one bullet at a time; the prototype interval is 1 second per bullet.
- Firing does not reset or pause the reload timer.

### 3.3 ArcDash

- Holding the right mouse button makes the ship orbit the mouse position captured when ArcDash begins.
- The orbit center remains fixed until ArcDash ends; later mouse movement does not move it.
- The ship remains at a constant radius from the selected center.
- There is no minimum radius; ArcDash remains valid when the center is extremely close to the ship.
- ArcDash lasts until released or until its maximum duration of approximately 1.2 seconds.
- Its prototype cooldown is 3 seconds and begins when the dash ends.
- A cancelled or interrupted ArcDash always begins its full cooldown normally.
- Starting ArcDash clears all previous momentum.
- Firing during ArcDash still creates a projectile, but recoil does not move the ship.
- Mouse-wheel up and down select clockwise or counterclockwise travel.
- Direction may be changed while ArcDash is active.
- The selected direction persists until changed or until the ship is destroyed; entering pilot state resets it.
- The ship stops completely when ArcDash ends.
- Hitting a wall or block ends ArcDash.

ArcDash is also an attack:

- Hitting a non-dashing enemy deals 1 damage to the enemy.
- The attacker does not receive collision damage from that hit.
- The attacker's ArcDash ends and the ship is knocked away.
- Two dashing ships that collide each receive 1 damage; both dashes end and both ships are knocked away.
- One ArcDash can damage the same target only once because the dash ends on contact.
- ArcDash provides no invulnerability; the ship can be hit at any point on the path or destination.
- Taking a valid hit ends ArcDash and knocks the surviving ship away from the impact.
- Hitting an asteroid or breakable block deals 1 damage to that object, ends ArcDash, and knocks the ship away.

Two ships colliding without ArcDash deal no damage and physically bounce apart.

## 4. Damage, Armor, and Pilot State

### 4.1 Hull and Armor

- Every ship has 1 Hull.
- Each Armor upgrade point provides 1 additional Armor.
- Damage removes Armor before Hull.
- Every valid attack currently deals exactly 1 damage.
- Hull reaching 0 destroys the ship.
- Armor is represented by a visible blue energy layer around the ship.
- A ship with no Armor appears in its normal visual state.
- Opponents can tell whether Armor remains, but not its exact amount.

### 4.2 Pilot state

Destroying a ship creates a vulnerable pilot rather than immediately eliminating the player.

- The pilot accelerates toward the cursor while the left mouse button is held.
- Pilot movement has inertia.
- A pilot slides along walls and blocks instead of bouncing or stopping.
- The pilot has one Phase Blink per pilot state.
- Phase Blink teleports a short distance toward the cursor and may pass through thin obstacles.
- The destination must be a valid empty position.
- A pilot is killed by any valid damage source or by collision with a ship.
- If the pilot survives the configured recovery time, the ship is rebuilt at the pilot's current position.
- Opponents do not see an exact recovery timer, but a short warning effect appears shortly before rebuilding.
- The pilot also receives only this warning effect; no exact recovery timer or progress bar is shown.
- Rebuilding uses an approximately 0.5-second stationary animation.
- The rebuilt ship is protected for approximately 0.7 seconds from the start of that animation.
- The final approximately 0.2 seconds of protection remain after control returns.
- A rebuilt ship returns with 1 Hull, 0 Armor, full ammunition, and no power-ups.

This creates a pursuit reversal: an attacker may spend ammunition chasing the pilot, while a successful recovery gives the rebuilt ship a full magazine.

### 4.3 Pilot Shield

A pilot may pick up Shield but cannot pick up other power-ups.

- Pilot Shield blocks one instance of any damage.
- No current attack bypasses it.
- It does not reflect projectiles.
- It disappears after blocking one hit or when the ship is rebuilt.
- The pilot passes through power-ups it cannot use, leaving them on the map.

### 4.4 Elimination and spectator mode

- A player is eliminated from the round only when their pilot dies.
- An eliminated player enters spectator mode.
- Arrow keys cycle the camera through players still alive.
- The MVP spectator camera only follows living players and has no free-camera mode.

## 5. Weapons and Explosions

### 5.1 Standard ricochet projectile

- A Basic ship has 3 bullet bounces by default.
- It has no time-based lifetime.
- The projectile can damage its owner immediately after being fired.
- A valid hit deals 1 damage and destroys the projectile.
- When no bounces remain, the next wall impact destroys the projectile.
- Two projectiles that collide destroy each other.
- Ricochet Owner Protection makes eligible projectiles pass through their owner without damage or collision response.
- The protection also applies after an opponent's Shield reflects the projectile because reflection does not change ownership.

### 5.2 Explosion rules

Mine, Missile, Nova projectiles, and future explosion attacks use common rules:

- Each explosion deals 1 damage per affected target unless explicitly overridden.
- Separate explosions in a chain can each deal damage to the same target.
- Explosion damage passes through walls and blocks.
- Shield does not block explosion damage.
- Shield pieces inside the blast area are destroyed.
- Explosions apply force to ships, pilots, asteroids, map power-ups, and breakable blocks.
- Explosion force is strongest at the center and decreases toward the edge of the AoE; the exact falloff curve is balance data.
- Forces from simultaneous explosions combine as vectors.
- Walls and blocks stop explosion force even though they do not stop damage.
- Explosions do not push projectiles.
- Explosions can trigger nearby mines and Nova projectiles.
- A mine triggered by a chain reaction still waits 1 second before exploding.
- Ownership is retained through chain reactions for scoring and self-kill rules.

## 6. Playable Ships

### 6.1 Striker

**Status:** Core reference ship  
**Role:** Generalist / ricochet specialist

- Uses standard recoil movement and ArcDash.
- Fires ricocheting projectiles.
- Has access to Bullet Bounces and Ricochet Owner Protection upgrades.
- Establishes the baseline used to balance other ships.

### 6.2 The Twin

**Status:** Designed; complex implementation  
**Role:** Multi-entity control specialist

- One player controls two ships.
- Space switches the active ship and camera.
- The inactive ship continues moving with its current momentum but performs no new actions.
- Each ship has separate Hull, Armor, ammunition, Shield, and weapon power-up charges.
- Both ships use standard ricochet projectiles.
- Both have access to Bullet Bounces and Ricochet Owner Protection through the shared build.
- One shared upgrade build applies equally to both ships.
- Destroying either ship destroys both and creates one pilot at each ship position.
- Space also switches the active pilot.
- An inactive pilot continues toward its last cursor target and stops on arrival.
- Pilot recovery timers run independently.
- Each recovered pilot rebuilds its own ship independently.
- If a rebuilt ship is destroyed while the other entity is still a pilot, it creates a new pilot and restarts only that pilot's recovery timer.
- Killing either pilot kills both pilots, eliminates the player, and awards only 1 point.

### 6.3 Spectre

**Status:** Designed; requires networking and readability tests  
**Role:** Illusion and deception specialist

- Its real primary weapon uses the standard ricochet projectile.
- It has access to Bullet Bounces and Ricochet Owner Protection.

#### ArcDash illusion

- ArcDash creates an identical visual ship travelling along the opposite arc.
- Opponents see both ships without an identifying marker.
- The Spectre player sees a private marker on the illusion.
- The illusion exists only while ArcDash is active.
- Attacks pass through it without destroying it.
- It deals no damage and has no gameplay hitbox.
- It disappears if it touches a wall or block.
- It does not trigger mines or attract missiles.
- Nebulae conceal it in the same way as a real ship.

#### Illusion Shot

- Q fires an illusion projectile toward the cursor.
- It consumes no ammunition and uses a separate cooldown.
- It bounces like a real projectile but passes through ships and Shield without damage.
- It also passes through real projectiles without interacting with them.
- Illusion Shot creates two independent presentation effects: a false ship and temporary invisibility for the real ship.
- The false ship appears to recoil for 0.5 seconds. It stops at a wall but remains visible there until its timer ends.
- The real ship is hidden from opponents for up to 0.5 seconds, but its hitbox and gameplay position remain active.
- The Spectre player always sees the true position.
- Spectre may fire its real weapon and use ArcDash normally during the effect.
- Firing a real projectile reveals the real ship immediately without removing the false ship.
- Taking damage reveals the real ship immediately without removing the false ship.
- Starting ArcDash also reveals the real ship immediately without removing the false ship.
- Starting ArcDash does not remove the false ship. Opponents can therefore see up to three ship images: the Illusion Shot false ship and both ArcDash paths.
- After 0.5 seconds, the Illusion Shot presentation returns to Spectre's current true position rather than its position at activation.
- If the Illusion Shot timer ends during ArcDash, only its false ship disappears; ArcDash and its opposite-path illusion continue normally.
- Destroying Spectre does not remove the false ship early; it remains until its own 0.5-second timer ends.

### 6.4 Nova

**Status:** Ship concept — requires further design and playtesting  
**Role:** Artillery, area control, pilot hunting, and terrain/asteroid destruction

Current direction:

- Primary projectiles travel to any selected position currently visible on screen.
- A projectile explodes on reaching the target or hitting a wall/block first.
- Direct hit plus explosion deals at most 1 damage to the same target.
- Opponents see the projectile but not its target point or blast radius.
- Nova explosions can damage Nova by default.
- Explosion force pushes Nova and may be used for blast movement.
- Q searches the full map and remotely detonates the owned Nova primary projectile nearest to the cursor.
- Nova cannot remotely detonate a projectile owned by another ship or player.
- Remote Detonation has no cooldown beyond the available projectiles.
- Contact with a standard projectile or Laser detonates a Nova projectile instead of silently destroying it.
- Two Nova projectiles that collide both detonate, producing two separate explosions.
- Recoil uses the Reaction Force stat and does not depend on target distance.

Candidate Nova upgrades:

- Explosion Radius.
- Explosion Owner Protection, which removes self-damage from Nova's own primary projectile but normally not its self-knockback. While Nova is ArcDashing, the upgrade also ignores force from Nova's own primary explosion so ArcDash continues. It does not protect Nova from owned Mine, Missile, or other explosion sources.

Nova remains outside the locked core scope until its complete kit and balance are approved.

## 7. Lobby Upgrade System

Striker, The Twin, and Spectre each receive 3 upgrade points. Players allocate them in the lobby, and the build is locked for the full match. Upgrade availability remains ship-specific. Nova's budget is TBD.

| Upgrade | Baseline | Max points | Rule |
| --- | --- | ---: | --- |
| Armor | 0 Armor + 1 Hull | 3 | Adds 1 Armor per point |
| Reaction Force | Ship-specific | 3 | Increases recoil movement per shot |
| Projectile Velocity | Ship-specific | 2 | Increases primary projectile speed |
| Maximum Ammo | 3 bullets | 2 | Adds 1 bullet per point |
| ArcDash Cooldown | 3 seconds | 3 | Reduces cooldown by 10% per point |
| Bullet Bounces | 3 bounces | 3 | Adds 1 bounce per point; Basic ricochet ships only |
| Ricochet Owner Protection | Self-damage enabled | 1 | Basic ricochet ships only |
| Explosion Radius | Nova-specific | TBD | Candidate Nova upgrade |
| Explosion Owner Protection | Self-damage enabled | 1 | Candidate Nova upgrade |

Armor Repair is an instant map power-up that restores 1 Armor without exceeding the Armor capacity purchased by the build. It is consumed on contact even if the ship is already at capacity or has no Armor capacity.

Reaction Force and Projectile Velocity scaling will be selected through playtesting. Exact tuning values belong in balance data rather than this document.

## 8. Power-Ups

### 8.1 Slots and controls

- Shield is an independent defensive effect.
- Armor Repair is applied immediately and occupies no slot.
- Mine, Laser, and Missile are stored weapon power-ups with 2 charges.
- E equips or unequips the stored weapon power-up.
- While equipped, left mouse consumes one charge and fires the special attack without consuming normal ammunition.
- An equipped weapon power-up may fire while the normal magazine is empty.
- Using or equipping a weapon power-up does not pause or reset normal ammunition reload.
- Opponents see an icon identifying the weapon power-up currently equipped by a ship.
- Unequipping preserves remaining charges and returns to the primary weapon.
- Reaching zero charges automatically returns to the primary weapon.
- Picking up a new weapon power-up replaces the old type and all remaining charges.
- Picking up the same weapon power-up also replaces its remaining charges with the full 2 charges; charges do not stack above 2.
- The Twin stores weapon charges independently for each ship.
- Destroying a ship removes its Shield, stored weapon power-up, and charges.
- A dropped power-up remains on the map until collected or until the round ends.
- Map power-ups cannot be destroyed by attacks.

### 8.2 Shield

- Picking up Shield creates 3 pieces rotating around the ship.
- A piece reflects one standard projectile and is then destroyed.
- Reflected projectiles retain their original owner.
- Picking up Shield again restores the set to 3 pieces.
- Shield is consumed on contact even when all 3 pieces are already present.
- Shield can coexist with a stored weapon power-up.
- ArcDash, Laser, and explosion AoE bypass Shield.
- Missile impact detonates at the Shield; its AoE damages targets and destroys Shield pieces in range.
- Shield lasts until all pieces are destroyed, the ship is destroyed, or the round ends.

### 8.3 Mine

- Provides 2 charges.
- A fired charge launches a mine toward the cursor and creates normal recoil.
- The mine stops at its first collision point and becomes active immediately.
- It does not attach to a moving target.
- Enemy ships and pilots activate it by entering its detection zone.
- Its owner cannot activate it by proximity.
- Enemy standard projectiles and enemy Laser can activate it; the owner's standard projectiles and Laser pass without activating it.
- AoE and chain reactions can also activate it regardless of owner.
- Every activation method starts the same 1-second detonation timer.
- The active countdown warning is visible to every player.
- Additional hits do not reset or shorten the timer.
- It cannot be directly destroyed.
- It remains until it explodes or the round ends.
- The explosion can damage its owner.
- A mine can be hidden inside a nebula.

### 8.4 Laser

- Provides 2 charges.
- Activation locks the beam's direction and world-space origin.
- Recoil occurs immediately when the 0.7-second charge begins.
- The charge requires a visible animation.
- After charging, the beam exists for approximately 1 second at the locked origin and direction.
- It passes through walls, blocks, ships, pilots, and Shield.
- It destroys standard projectiles and Shield pieces along its path.
- It activates mines and detonates missiles on contact.
- A target remaining continuously inside one beam receives 1 damage; leaving and re-entering allows another hit.

### 8.5 Missile

- Provides 2 charges.
- A missile fires immediately in the cursor direction and creates normal recoil.
- It initially locks the nearest enemy ship or pilot inside its detection radius.
- It retains that target until the target leaves the radius.
- It then locks the next nearest valid target; without one, it continues straight.
- Reaching its lifetime limit without a collision causes it to explode.
- It ignores Spectre illusions but can target entities hidden in a nebula.
- Contact with a wall, block, Shield, target, or standard projectile detonates it.
- Impact creates explosion damage and force.

### 8.6 Clone

**Status:** Concept only.

Clone is an independent effect that may coexist with Shield. Its behavior must remain distinct from Spectre's built-in illusions. Exact rules are TBD.

The only confirmed interaction is that a Clone has a hitbox, blocks one attack, and then disappears.

## 9. Maps and Interactive Objects

### 9.1 Map rules

- Maps use an outer-space theme.
- Each map defines balanced spawn points.
- MVP maps may contain unbreakable blocks, breakable blocks, asteroids, and nebulae. Map hazards are deferred.
- A new map instance is loaded every round.
- Maps may be larger than one player's viewport; the camera follows the controlled entity.
- Outer boundaries combine physical wall segments with open wrap passages.
- Ships bounce physically from wall segments.
- Ships, pilots, standard projectiles, missiles, flying mines, asteroids, and displaced map power-ups preserve direction and speed when travelling through a wrap passage.
- ArcDash ends when its ship crosses a wrap passage.

### 9.2 Asteroids

- Asteroids may exist at round start and may spawn at random positions during play after a visible warning.
- The warning duration is a balance value to be selected through playtesting.
- An asteroid still spawns if a ship or pilot occupies the warned area; the spawn displaces nearby physical entities but deals no damage.
- Physical contact causes collision response but no damage.
- Standard projectiles, ArcDash, Mine, other AoE, Laser, and Missile can damage asteroids.
- Destroying an asteroid may split it into smaller asteroid types. Exactly one random power-up drops when the final fragment in that split chain is destroyed.
- Split depth depends on asteroid type.
- Pilot can collect only Shield; other power-ups remain available for ships.

### 9.3 Breakable blocks

- Breakable-block durability is defined by block type rather than using one shared hit-point value.
- Any attack that can damage an asteroid can also damage a breakable block: standard projectiles, ArcDash, Mine and other AoE, Laser, and Missile.
- Destroying a breakable block does not drop a power-up; asteroid split chains are the only current environmental source of power-up drops.
- A destroyed breakable block remains absent until the round ends.

### 9.4 Nebulae

Nebulae provide visual concealment by rendering their sprite above gameplay objects.

While inside a nebula, opponents cannot see:

- Ships.
- Pilots.
- Mines.
- Shield pieces.
- Projectiles until they leave the nebula.
- Spectre ArcDash illusions.

Firing effects, hit effects, and explosions remain visible and may reveal approximate activity. Missile targeting and damage logic are unaffected by concealment.

Power-ups and asteroids remain visible.

### 9.5 Block placement

**Status:** Deferred / not in the current scope.

If revisited, the current concept uses player-placed breakable blocks with a cooldown. Ship eligibility and detailed placement rules are TBD.

## 10. Combat Readability and HUD

- Every ship displays its current normal ammunition as orbiting bullet icons: one visible icon per loaded bullet.
- This ammunition display is visible to opponents, allowing them to estimate when a ship is vulnerable.
- Equipping a stored weapon power-up replaces the orbiting bullet icons with icons for its remaining charges.
- Normal ammunition continues reloading while hidden behind the equipped charge display and becomes visible again when the power-up is unequipped or depleted.
- The Twin displays ammunition or charges separately around each ship.
- The local player sees their exact remaining Armor on the HUD.
- Other players see only whether Armor remains, through the presence or absence of the blue energy layer.
- ArcDash cooldown has no HUD timer, progress indicator, or opponent-facing readiness display.
- Spectre illusions copy the ship's visible Armor state, Shield pieces, orbiting ammunition, and equipped weapon-charge visuals.
- Scores are not shown during active combat; all player scores appear between rounds on the result screen.

## 11. Remaining Design Work

The following are intentionally not final and should not block documenting confirmed rules:

- Final tuning for reload, ArcDash, pilot recovery, and ability cooldown values.
- Upgrade budgets for each ship and numeric scaling beyond confirmed values.
- Nova's final complete kit and balance.
- Clone behavior.
- Block placement ownership and rules.
- Optional upgrade reallocation between rounds.
- Team mode, team assignment, team scoring, and friendly-fire rules.
- Map hazards and detailed asteroid variants.
- Network architecture and authority model, which belong in the technical design document.

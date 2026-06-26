# Neon Survivor — Full Game Design Document
**Platform:** Unity3D (2D mode) → iOS & Android
**Genre:** Top-down bullet-hell survivor (Vampire Survivors / Soul Knight style)
**Build tool:** Cursor
**Target build time:** 5–8 hours

---

## 1. Core Gameplay Loop

1. Player drops into an open arena.
2. Enemies spawn continuously from off-screen edges and close in.
3. Player auto-fires at the nearest/closest enemies (no manual aiming — keeps mobile controls simple).
4. Player kills enemies → enemies drop XP orbs → player levels up → picks 1 of 3 random upgrades (weapon or passive).
5. Difficulty escalates automatically over time (more enemies, tougher enemies, faster spawns).
6. Run ends when player HP hits 0. Final score = survival time + kill count.
7. Loop resets — player tries to beat their best time/score (this is the "competitive" hook: global leaderboard).

This is a **session-based infinite game** — there's no fixed "end," only how long you survive. That's what makes it buildable in one scene with no level design.

---

## 2. Player Mechanics

### Movement
- **Virtual joystick** (left thumb, fixed or floating position) controls 8-directional movement.
- Movement uses `Rigidbody2D.velocity` set from joystick input vector, normalized.
- No acceleration curve needed for v1 — instant velocity is fine and feels responsive on mobile.

### Aiming / Shooting
- **Fully automatic.** Player never aims manually — this is critical for mobile UX and also cuts dev time roughly in half (no need for a second analog stick or tap-to-aim system).
- Weapon auto-targets the nearest enemy (or fires in last-moved direction if no enemies in range, for weapons like orbiting blades).
- This is the same control scheme as Vampire Survivors / Brotato — proven to work great on touchscreens.

### Dodge / Ability Button
- Single button, bottom-right of screen.
- Default ability: **Dash** — short burst of speed + 0.3s invincibility, on a cooldown (starts ~3s, can be upgraded to reduce cooldown).
- This is the only "skill-based" input besides movement, which keeps the control surface minimal but still gives competitive players something to master (dodging bullet patterns).

### Health & Death
- HP bar at top of screen.
- Player takes contact damage from enemies and gets hit by enemy projectiles.
- Brief invincibility frames (~0.5s) after taking damage so players aren't melted instantly in a crowd.
- Death triggers Game Over screen with stats + "watch ad to revive" option (see monetization).

---

## 3. Weapon System

Player starts with **one weapon** and unlocks more through level-up choices. Each weapon levels up independently (Lv1–5), and reaching max level on certain combos can "evolve" into a stronger version (this is optional polish — can be cut if time is tight).

| Weapon | Behavior | Visual identity |
|---|---|---|
| **Pulse Pistol** (starter) | Single shot at nearest enemy, fast fire rate | Cyan bullet, small muzzle flash |
| **Shotgun Blast** | 5-pellet spread, short range, high damage | Orange spread, big knockback |
| **SMG Spray** | Very fast fire rate, low damage per hit | Yellow tracer bullets |
| **Orbit Blades** | 2–4 blades rotate continuously around player, damage on contact | Purple spinning glow blades |
| **Homing Missiles** | Slow fire rate, missiles curve toward enemies | Red trail + small explosion on impact |
| **Chain Lightning** | Bolt jumps between up to 3 enemies | Bright white/blue arc, screen-flash on chain |
| **Laser Beam** | Continuous beam that pierces through enemies in a line | Bloom-heavy red/green beam |

**Build scope note:** For the 5–8 hour version, ship with **3 weapons** (Pulse Pistol, Shotgun, Orbit Blades) — these three demonstrate three distinct visual/behavioral patterns (single-target, spread, area-around-player) and are the cheapest to implement. Add the rest post-launch as "new weapon" content drops (this also feeds your subscription model — see Section 8).

---

## 4. Abilities & Passives

On level-up, player picks 1 of 3 randomly offered upgrades from this pool:

**Passives (stat boosts, stack across the run):**
- Movement Speed +10%
- Fire Rate +15%
- Damage +15%
- Max HP +20
- Armor (flat damage reduction)
- Pickup Radius (XP orb magnet range)
- Projectile Count +1 (where applicable)
- Crit Chance +5%

**Active abilities (unlocked, usable via the ability button or passive trigger):**
- **Dash** (default, always available)
- **Freeze Nova** — periodic AoE pulse that slows nearby enemies
- **Drone Companion** — small orbiting bot that auto-fires independently
- **Shield Bubble** — absorbs next N hits, recharges over time

**Build scope note:** Ship with passives + Dash only for v1. Freeze Nova / Drone / Shield are great "Week 2/3 content update" hooks for the subscription model.

---

## 5. Enemy Types & Wave Design

| Enemy | Behavior | Role |
|---|---|---|
| **Chaser** | Walks straight toward player, melee contact damage | Filler/fodder, appears constantly |
| **Shooter** | Stops at range, fires slow projectile at player | Forces player to keep moving |
| **Swarmling** | Very fast, low HP, spawns in groups of 4–6 | Creates "swarm panic" moments |
| **Tank** | Slow, high HP, high contact damage | Threat that punishes standing still |
| **Splitter** | On death, splits into 2 smaller weaker Splitlings | Rewards/punishes AoE weapon choice |
| **Elite** (every ~90s) | Larger version of a base enemy, glowing outline, drops guaranteed weapon-tier XP | Mini-boss checkpoint, visual "event" |

### Wave/Spawn System
Rather than hand-designed waves, use a **time-based spawn director** (the standard survivor-genre pattern):

- A spawner script runs on a timer, spawning enemies just off-screen at random points around the player.
- Spawn rate and enemy pool composition shift based on elapsed survival time.
- Example timeline:
  - **0:00–1:00** — Chasers only, slow spawn rate
  - **1:00–2:00** — Chasers + Shooters introduced
  - **2:00–3:00** — Swarmlings introduced, spawn rate increases
  - **3:00–4:00** — Tanks introduced
  - **4:00+** — Splitters introduced, all types mixed, spawn rate near max
  - **Every 90s** — one Elite spawns regardless of timeline

This is just a single script with a `List<WaveStage>` (time threshold, enemy weights, spawn interval) — very Cursor-friendly since it's a clean data-driven pattern.

---

## 6. Infinite Difficulty Scaling

Since the game has no fixed end, difficulty must scale smoothly forever. Use **continuous scalar curves** layered on top of the wave system above:

- **Enemy HP multiplier** = `1 + (timeElapsed / 60) * 0.15` (15% more HP per minute survived)
- **Enemy damage multiplier** = `1 + (timeElapsed / 60) * 0.10`
- **Spawn interval** = decreases asymptotically (e.g. `Mathf.Max(0.3f, baseInterval - timeElapsed * 0.01f)`) so it gets faster but never spawns instantly/unfairly
- **Max concurrent enemies on screen** increases in steps (e.g. cap of 15 → 30 → 50 → 80) at fixed time thresholds, mainly for performance management on mobile (object pooling matters here — see build guide)

This means the game is **never "complete"** — it just keeps getting harder, which is exactly the right shape for a leaderboard-driven competitive score-chase game.

---

## 7. Visuals & Effects (the "high graphics" layer)

The trick to making a simple 2D shooter look premium on a phone screen is VFX layering, not artwork complexity:

- **URP (Universal Render Pipeline)** with Bloom post-processing on — this alone makes bright sprites/particles glow and look far more expensive than they are.
- **Particle bursts** on every kill (small), every Elite kill (large, screen-filling), and every level-up (full-screen radial flash).
- **Screen shake** on player hit and on Elite death (short, sharp — don't overdo duration).
- **Hit-flash** — enemy sprite flashes white for 1 frame on taking damage (classic, cheap, very effective feedback).
- **Trail renderers** on bullets/missiles for motion clarity.
- **Haptics** — `Handheld.Vibrate()` (or a free vibration plugin) on player-hit and level-up events. This is your replacement for the "impact" music normally provides.
- **Color-coded enemy glow outlines** for Elites — makes them instantly readable as a "bigger threat" without needing custom art.

---

## 8. Free Assets to Use

| Need | Asset | Source |
|---|---|---|
| Player/enemy sprites | Kenney "Top-Down Shooter" pack | kenney.nl (CC0, free) |
| Particle effects (explosions, sparks, glow) | Kenney "Particle Pack" | kenney.nl (CC0, free) |
| Richer VFX (muzzle flash, magic bursts, hit effects) | Cartoon FX Remaster Free | Unity Asset Store (free) |
| UI (joystick, buttons, HUD panels) | Kenney "UI Pack" | kenney.nl (CC0, free) |
| Virtual joystick script | Joystick Pack by Fenerax Studios | Unity Asset Store (free) |
| Fonts | Kenney fonts or Google Fonts | free |
| SFX (gunfire, hit, level-up chime, UI clicks) | Kenney "Sci-Fi Sounds" / freesound.org CC0 | free |
| Optional halal background audio | Royalty-free nasheed/instrumental-free tracks, toggle-able in settings | source separately, off by default |
| Haptics | Unity `Handheld.Vibrate()`, or "Nice Vibrations" (MoreMountains, free tier) | built-in / Asset Store |

No custom art is needed anywhere in this plan — sprite tinting (changing a material color) is enough to differentiate enemy types without new art.

---

## 9. Monetization — Subscription + IAP Design

Given this is a session-based arcade survivor, the structure that actually converts is a **content/cosmetic subscription**, not a paywall on core gameplay (gating the core loop behind a sub kills retention and reviews). Here's the breakdown:

### Free tier (core game, fully playable)
- All 3 launch weapons, all passives, Dash ability — full core loop playable forever for free.
- Ads: interstitial between runs (skippable), rewarded video for **one revive per run**.
- Leaderboard access (drives competitive replay — keep this free, it's your retention engine).

### "Survivor Pass" subscription — $2.99–$3.99/month
- New weapon drops on a schedule (e.g. one new weapon every 1–2 weeks: Laser Beam, Chain Lightning, Homing Missiles)
- New abilities (Freeze Nova, Drone Companion, Shield Bubble) unlocked exclusively for subscribers
- Exclusive character skins + bullet/trail color palettes
- 2x XP gain (faster leveling within a run — purely a convenience/progression perk, not pay-to-win since the game has no permanent progression to begin with)
- No ads
- Daily login bonus (small in-game currency for cosmetics)

### One-time IAP (for non-subscribers or extra spend)
- "Remove Ads Forever" — $1.99
- Character skin packs — $0.99–$1.99 each
- Currency packs (if you add a soft currency for unlocking individual skins/weapons à la carte instead of subscribing)

### Why this structure works better than gating gameplay
- The core "10-minute arcade run" needs to stay free and fully fun, or you'll get bad reviews and churn fast — bullet-hell survivor fans expect Vampire-Survivors-style generosity.
- The subscription's value is **content cadence** (new weapons/skins regularly) — this also gives you a built-in marketing hook ("new weapon this week") for re-engagement notifications.
- Rewarded-ad revives + leaderboard chasing are what typically drive session count and retention in this genre; subscription revenue rides on top of an already-engaged free player base, not instead of one.

**Honest caveat:** even with this structure, expect subscription conversion in the low single-digit percentages, as is typical for hyper-casual/arcade mobile games. Budget for ad revenue + one-time IAP as your primary income, with the subscription as a smaller but higher-margin secondary stream from your most engaged players.

---

## 10. Hour-by-Hour Build Guide (Cursor)

This assumes Unity 2D project already created with URP. Times are approximate — compress by cutting the optional items marked *(stretch)*.

### Hour 1 — Project & Player Foundation
- Set up URP, import Kenney Top-Down Shooter pack + UI pack + Particle Pack.
- Create arena scene (simple tiled background, camera follows player).
- Build player prefab: sprite, Rigidbody2D, CircleCollider2D, HP variable.
- Implement virtual joystick (Fenerax Joystick Pack) and movement script.

### Hour 2 — Shooting & Bullet System
- Build object-pooled bullet system (critical for mobile performance — never `Instantiate`/`Destroy` per shot).
- Implement auto-target-nearest-enemy logic.
- Build Pulse Pistol (starter weapon) firing on a timer.
- Add muzzle flash particle + bullet trail.

### Hour 3 — Enemies & Spawner
- Build base Enemy script (HP, move-toward-player, contact damage, hit-flash on damage).
- Implement Chaser and Shooter enemy types.
- Build time-based spawn director script (spawns at screen edges, scales rate over time).
- Object-pool enemies too.

### Hour 4 — XP, Leveling, Upgrade Choices
- XP orb drop on enemy death, magnet-toward-player pickup logic.
- Level-up trigger + pause game + show "choose 1 of 3" upgrade UI.
- Wire up passive stat system (speed, fire rate, damage, HP, etc. as multipliers on a stats object).
- Add second weapon (Shotgun) and third (Orbit Blades) as unlockable picks.

### Hour 5 — VFX, Polish, Feedback
- Add Bloom post-processing volume.
- Add kill particle burst, level-up screen flash, screen shake on player-hit.
- Wire up haptics on hit/level-up.
- Add HP bar UI, survival timer UI, kill counter UI.

### Hour 6 — Difficulty Curve, Elites, Remaining Enemy Types
- Implement HP/damage scalar curves tied to survival time.
- Add Swarmling, Tank, Splitter enemy types.
- Add Elite spawn every 90s with glow outline + bigger death VFX.
- Tune numbers via playtesting (this is where the genre lives or dies — expect to spend real time here).

### Hour 7 — UI Flow & Monetization Hooks
- Main menu, Game Over screen (stats + revive-via-ad button + retry button).
- Leaderboard screen (local-only is fine for v1; Play Games/Game Center later).
- Stub in Unity IAP / RevenueCat for the subscription + remove-ads purchase (actual store listing config happens outside this build window).
- Ad SDK stub (AdMob rewarded + interstitial placement points, even if test ads only).

### Hour 8 — Mobile Build & Bug Pass *(stretch / if time allows)*
- Configure iOS/Android build settings, app icon, splash.
- Test on a real device — touch input and frame rate are the two things that always need a pass.
- Object pool sanity check (no instantiate/destroy spikes), fix any obvious frame drops with too many particles/enemies on screen.
- Final polish pass: sound effect volumes, UI button feel, ad placement timing.

**If you only have 5–6 hours:** cut Hour 8 entirely (do it in a second session) and trim Hour 6 to just 2 enemy types + simpler difficulty curve. The non-negotiable hours for a playable, fun build are 1–5.

---

## Summary of what makes this scope realistic
- Single scene, no level design — difficulty comes from a spawn director + scalar curves, not hand-placed content.
- Auto-aim removes an entire control scheme's worth of complexity.
- Object pooling (bullets + enemies) is the one technical detail that *must* be done right for mobile performance — flag this to Cursor explicitly when prompting.
- All visual "wow" comes from URP Bloom + particles + screen shake + haptics — zero custom art required.

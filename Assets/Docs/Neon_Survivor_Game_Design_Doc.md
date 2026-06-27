# Neon Survivor — Full Game Design Document (v2)
**Platform:** Unity3D (2D mode) → iOS & Android
**Genre:** Top-down bullet-hell survivor (Vampire Survivors / Soul Knight style)
**Build tool:** Cursor
**Status:** Core loop implemented and playable. This version reflects the original vision PLUS the post-MVP polish pass (abilities, enemy variety, juice, weapon depth, retention hooks).

> Status tags used throughout: ✅ Implemented | 🔜 Planned (next build pass) | 💤 Backlog (later content drop)

---

## 1. Core Gameplay Loop ✅

1. Player drops into an open arena.
2. Enemies spawn continuously from off-screen edges and close in.
3. Player auto-fires at the nearest/closest enemies (no manual aiming — keeps mobile controls simple).
4. Player kills enemies → enemies drop XP orbs → player levels up → picks 1 of 3 random upgrades.
5. Difficulty escalates automatically over time (more enemies, tougher enemies, faster spawns, periodic swarm events).
6. Run ends when player HP hits 0. Final score = survival time + kill count, compared against stored best run.
7. Loop resets — player tries to beat their best time/score (competitive hook: local high score, leaderboard later).

Session-based, infinite, one arena, no level design — difficulty comes from data-driven spawn logic, not hand-built content.

---

## 2. Player Mechanics

### Movement ✅
- Virtual joystick (left thumb), 8-directional, `Rigidbody2D.linearVelocity`, no acceleration curve.
- Keyboard fallback (WASD/arrows) for editor testing.
- `LastFacingDirection` tracked as fallback aim direction when no enemies in range.

### Aiming / Shooting ✅
- Fully automatic — weapons target nearest enemy within range, or fire in last-moved direction if no target.

### Active Abilities — Player Skill Expression
| Ability | Status | Behavior |
|---|---|---|
| **Dash** | 🔜 | Speed burst + 0.3s invincibility, 3s cooldown, bottom-right button, trail VFX on activation |
| **Shield Bubble** | 🔜 | Absorbs next 2 hits, 8s recharge, visible shield sprite/particle while charged |
| **Freeze Nova** | 💤 | Periodic AoE pulse that slows nearby enemies — backlog content-drop ability |
| **Drone Companion** | 💤 | Small orbiting bot that auto-fires independently — backlog content-drop ability |

Two active abilities (Dash + Shield) give the player real moment-to-moment decisions beyond movement, without overloading the touch UI (one ability button area, two cooldown icons).

### Health & Damage ✅ (Armor 🔜)
- Max HP: 100. Damage from enemy contact + enemy projectiles.
- Invincibility frames ~0.5s after taking damage.
- 🔜 **Armor passive** ("Iron Skin" upgrade card): flat damage reduction, applied before HP subtraction.
- On death: pauses game, shows Game Over UI.
- Revive: one per run at 50% HP via rewarded ad hook (SDK not wired yet).

---

## 3. Weapon System

Weapons inherit from abstract `Weapon` base class. Cooldown-based firing, stats modified by `PlayerStats` (fire rate, damage, crit chance multipliers).

| Weapon | Status | Behavior | Notes |
|---|---|---|---|
| **Pulse Gun** (starter) | ✅ → 🔜 range fix | 2.5 shots/sec, 10 dmg, range ~8-9 (was 20), single cyan bullet | Always active. 🔜 shrink range to stay inside camera viewport (~10-unit half-height) so every kill is visibly on-screen, not happening off-screen edge |
| **Shotgun** | ✅ → 🔜 leveling + range fix | 1.1 shots/sec, 7 dmg/pellet, 5 pellets, 35° spread, range ~5-6 (was 12) | 🔜 convert from binary unlock to Lv1–3. 🔜 shrink range — close-range is the archetype's identity, also differentiates it from Pulse Gun |
| **Orbit Blades** | ✅ → 🔜 leveling | 9 dmg, 2 blades, radius 1.2, 180°/s, 0.35s hit cooldown/enemy | 🔜 Lv1–3 (more blades/damage per level) |
| **Homing Missiles** | 🔜 | ~0.6 shots/sec, range ~10-11 (slight reach beyond visible edge — curve/travel time keeps it readable), missile curves toward nearest enemy each frame, AoE explosion on impact | New — high "wow factor" for screenshots. Only weapon allowed to reach slightly past the viewport — "reach" is its identity |
| **Chain Lightning** | 🔜 | ~range 7-8, hits nearest enemy, arcs to up to 2 more within radius, LineRenderer flash fade ~0.15s | New — most visually distinct weapon. Kept close-range so the player sees the full chain on screen |
| SMG Spray | 💤 | Very fast fire rate, low damage per hit | Backlog content drop |
| Laser Beam | 💤 | Continuous piercing beam, bloom-heavy | Backlog content drop |
| Weapon evolution (max-level combo upgrades) | 💤 | Stretch goal, not in current build pass | Backlog |

**Weapon Manager:** Pulse Gun always active; others unlock via level-up cards, then level up further on repeat picks once the leveling system (🔜) is in.

**🔜 Range/targeting audit:** Current ranges (Pulse Gun 20, Shotgun 12) extend well beyond the camera's visible area (~10-unit half-height), so kills can happen off-screen with no visible cause — breaks the hit/kill feedback loop. Fix: shrink ranges to stay inside or just at the viewport edge (see updated values above), AND audit `Weapon`'s nearest-enemy targeting logic to confirm it actually **holds fire when nothing is within range**, rather than firing at the nearest enemy regardless of distance. Tightening range values alone won't help if the range check isn't enforced before firing.

---

## 4. Progression & Upgrades

### XP & Leveling ✅
- XP orbs drop on enemy death, magnet toward player within pickup radius (base 1.5, upgradeable).
- XP to next level: `10 + (level-1) × 5`.
- Level-up pauses game, shows 3 random upgrade cards.

### Upgrade Cards
| Card | Effect | Status |
|---|---|---|
| Swift Stride | Move Speed +10% | ✅ |
| Rapid Pulse | Fire Rate +15% | ✅ |
| Overcharge | Damage +15% | ✅ |
| Reinforced Core | Max HP +20 | ✅ |
| Magnet Field | Pickup Radius +0.75 | ✅ |
| Lucky Shot | Crit Chance +5% | ✅ |
| Shotgun Blast | Unlock/level up Shotgun | ✅ unlock, 🔜 leveling |
| Orbit Blades | Unlock/level up Orbit Blades | ✅ unlock, 🔜 leveling |
| **Iron Skin** (Armor) | Flat damage reduction | 🔜 new |
| **Homing Missiles** | Unlock weapon | 🔜 new |
| **Chain Lightning** | Unlock weapon | 🔜 new |

All passives stack additively across a run.

---

## 5. Enemy Types & Wave Design

| Enemy | Status | Behavior | Role |
|---|---|---|---|
| **Chaser** | ✅ | HP 30, speed 2.8, contact dmg 10. Moves straight toward player | Filler/fodder |
| **Shooter** | ✅ | HP 22, speed 2.2, stops at range 6, fires projectile every 2.2s | Forces movement, punishes standing still |
| **Swarmling** | 🔜 | HP ~12, speed ~4.2, dmg ~5, spawns in clusters of 4–6 | Creates swarm-panic moments |
| **Tank** | 🔜 | HP ~120, speed ~1.4, dmg ~18, scale ×1.3 | Punishes standing still / poor positioning |
| **Splitter** | 🔜 | HP ~25, splits into 2 weaker `Splitling` copies on death | Rewards/punishes AoE weapon choice (esp. Orbit Blades) |
| **Elite** (modifier, every 90s) | ✅ | HP×2.5, dmg×1.5, xp×2, scale×1.45, brighter tint, stronger kill VFX | Mini-boss checkpoint |
| **Swarm Event** | 🔜 | Every 45s, force-spawns 8–10 Swarmlings in one burst regardless of normal weights | Periodic spike moment, makes difficulty feel eventful, not just linear |

### Spawn Director ✅
- Spawns just off-screen around player (camera-based ring + padding).
- Object-pooled per type (prewarm 24 enemies, 64 XP orbs, 32 projectiles).
- Max concurrent enemies: 80, backs off spawn timer at cap.
- Time-based wave stages (data-driven `List<WaveStage>`), Elite timer independent (90s).
- 🔜 Swarm Event timer layered on top (45s) for spike-style difficulty.

---

## 6. Infinite Difficulty Scaling ✅ (tuning 🔜)

- Enemy HP multiplier: `1 + (timeElapsed/60) × 0.15` (+15%/min)
- Enemy damage multiplier: `1 + (timeElapsed/60) × 0.10` (+10%/min)
- Spawn interval decreases asymptotically, capped enemy count steps up at thresholds.
- 🔜 Layer in Swarm Events (Section 5) so difficulty feels spiky/eventful, not purely a smooth linear ramp — smooth scaling alone tends to feel monotonous past the 3-minute mark.

---

## 7. Game Feel & Audio (biggest gap from MVP → publishable)

| Feature | Status | Notes |
|---|---|---|
| Kill particle burst | ✅ | Cyan, 8–12 particles |
| Elite kill burst | ✅ | Larger, gold/orange, longer lifetime |
| Muzzle flash | ✅ | Pulse Gun / Shotgun fire point |
| Bullet trails | ✅ | TrailRenderer, cyan fade |
| Enemy hit-flash | ✅ | White tint, 0.08s |
| Screen shake | ✅ | Player hit (default), Elite kill (stronger) |
| Level-up screen flash | ✅ | Full-screen radial cyan flash |
| Haptics | ✅ | `Handheld.Vibrate()` on hit/level-up |
| Bloom | ✅ | URP post-processing, always on |
| **SFX (gunfire, hit, death, level-up, dash, UI clicks, low-HP warning)** | 🔜 | **Currently zero sound in the project — highest priority single fix for "feels real"** |
| **Damage numbers** | 🔜 | Floating pooled text on hit, color-coded (white normal / yellow crit), fades ~0.6s |
| **Hit-stop** | 🔜 | Brief `Time.timeScale` dip (~0.05 for 2–3 frames) on crits/Elite kills for punch |
| **Camera punch/zoom** | 🔜 | Brief FOV/ortho-size pulse on level-up + Elite kill, layered on existing screen shake |
| Music | 💤 | No conventional music per project constraint; optional toggle-able halal/nasheed background track, off by default |
| **Clustered Minimap** | 🔜 | Circular minimap, top-right corner, covers 20-unit radius around player. Enemies binned into a spatial grid (cell size ~3 units) rather than plotted 1:1 — each occupied cell renders a small fixed-max cluster of dots (1/2/3 dots for low/medium/high density) instead of one dot per enemy. Dot color = highest threat score in that cell (lethality gradient, green→yellow→orange→red), so a buried Elite still reads red even inside a crowd. Dot size/brightness also scales with density tier for redundant readability. Update throttled to ~10Hz. Full spec in Section 7a below. |

### 7a. Minimap Detailed Spec

**Coverage:** ~20 world-unit radius — roughly 2× the camera's visible range, giving 2.5–3s of lead time on the fastest enemy (Swarmling, ~4.2 units/sec) without showing irrelevant far-off clutter.

**Clustering (the core efficiency + readability trick):**
- Grid cell size: 3 world units.
- Bin every enemy within the 20-unit radius into a cell via `floor(position / cellSize)` — cheap integer math, no per-enemy distance/threat sorting needed beyond the bin itself.
- Each occupied cell renders a **capped** number of dots regardless of actual enemy count in that cell:
  - 1 enemy → 1 dot
  - 2–4 enemies → 2 dots, slightly offset
  - 5+ enemies → 3 dots, more offset/overlapping (ceiling — never more than 3, even at 30+ enemies in one cell)
- Dot position = average position of enemies in the cell (slightly better than cell-center, negligible extra cost).
- This bounds minimap render cost to **grid-cell count**, not enemy count — cost stays flat even during Swarm Events (8–10+ enemies in one tight area).

**Lethality color coding (dynamic, not static per-type):**
```
threatScore = enemy.currentDamage × enemy.currentMaxHP   // post-scaling, so it shifts as a run progresses
normalized = clamp(threatScore / referenceMax, 0, 1)
color = gradient(normalized)   // green → yellow → orange → red
```
- Cluster color = **highest** threatScore among enemies in that cell, not an average — an Elite buried in a Swarmling cluster must still read red, not get diluted to yellow-green.
- Elite dots additionally get a pulsing glow ring (reuse the pulse pattern from kill VFX) so "most lethal" reads even before the player parses color.

**Visual:** ~130px circular panel, top-right corner (top-left = title/level/timer, bottom = joystick + ability buttons, so top-right is the only open HUD corner). Semi-transparent dark background, thin cyan border to match the neon aesthetic. Player = fixed white/cyan dot, dead-center, no rotation (no manual aim to track).

**Performance:**
- Update throttled to ~10Hz (every 0.1s), not per-frame — imperceptible to players, meaningfully cheaper.
- Pool the dot UI elements (same pooling pattern as bullets/enemies/orbs elsewhere in the project).
- Tie cluster dot cap and update interval to the existing VFX Quality (Low/High) toggle — Low drops the per-cluster cap to 2 max and update interval to 0.15s for lower-end Android devices.
- Cost is bounded by (coverage area ÷ cell size²) grid cells, not by live enemy count — stays flat even if max concurrent enemies is raised later.

### Art Assets
- Kenney Top-Down Shooter pack (sprites), Kenney Particle Pack (`spark_02`, `star_03`), Kenney UI Pack.
- Enemy differentiation via sprite tinting — no unique art per type required, including new Swarmling/Tank/Splitter types.
- 🔜 SFX source: Kenney's free SFX pack / freesound.org CC0.

---

## 8. UI System

### Main Menu ✅ (🔜 additions)
- Title, subtitle, Play button, Subscribe button (stub).
- 🔜 Display "Best Time" / "Best Kills" from local high-score storage.
- 🔜 Settings button → new Settings panel.

### In-Game HUD ✅ (🔜 additions)
- Level, XP bar, HP bar, survival timer, kill counter — all implemented.
- 🔜 Two ability buttons (Dash, Shield) bottom-right with radial cooldown fill, min touch target ~100×100px at 1080×1920 reference resolution.
- 🔜 Damage numbers layer.
- 🔜 **Weapon loadout display** — small horizontal row of icons, bottom-left (least crowded open HUD area: top-left has title/level/timer, bottom-center has joystick, bottom-right has ability buttons). Shows all currently-equipped weapons (not a single "active weapon" — every unlocked weapon fires simultaneously, so this is a loadout view, not a weapon-switch indicator). Icon per weapon uses its existing color identity (cyan Pulse Gun, orange Shotgun, purple Orbit Blades, etc.) with small level-pip dots underneath once leveling lands (●●○ = Lv2/3). Icons appear only once unlocked — row grows over a run rather than showing greyed-out locked slots. No cooldown ticks or interactivity — purely informational, brief pop-in scale animation on first unlock/level-up only.

### Level-Up Panel ✅
- Pauses game, 3 random upgrade cards, already-owned weapons filtered (🔜 update so weapon cards reappear for leveling instead of being filtered out entirely).

### Game Over Panel ✅ (🔜 additions)
- Survival time, kill count, Retry, Revive (Watch Ad, stub).
- 🔜 "New Best!" highlight if current run beats stored high score.

### 🔜 Settings Panel (new)
- SFX volume slider, vibration on/off toggle, VFX Quality toggle (Low/High — scales particle counts down for lower-end Android devices).

### 🔜 High Score / Local Leaderboard (new)
- `PlayerPrefs`-based best survival time + best kill count, no backend required for this pass. Global leaderboard remains 💤 backlog (needs backend).

---

## 9. Monetization — Subscription + IAP Design (unchanged from v1, stubs in place)

### Free tier (core game, fully playable)
- All weapons/passives/abilities playable forever for free.
- Ads: interstitial between runs (skippable), rewarded video for one revive per run.
- High scores stay free — this is the retention engine, never gate it.

### "Survivor Pass" subscription — $2.99–$3.99/month
- New weapon drops on schedule (SMG, Laser Beam, evolutions as backlog content lands).
- New abilities (Freeze Nova, Drone Companion) exclusive to subscribers.
- Exclusive character/bullet skins, 2× XP gain, no ads, daily login bonus.

### One-time IAP
- "Remove Ads Forever" — $1.99
- Character skin packs — $0.99–$1.99 each

### Current implementation status
| Feature | Status |
|---|---|
| Rewarded ad revive | Stub (`OnWatchAdRevive` → `CompleteAdRevive`) |
| Subscription | Stub (`OnSubscribeButtonPressed`) |
| Interstitial ads | 💤 Not implemented |
| Local high score | 🔜 (this pass) |
| Global leaderboard | 💤 Backlog |
| Remove ads IAP | 💤 Backlog |

**Honest note:** real ad/IAP SDK integration (AdMob, RevenueCat/Unity IAP) needs store account setup and device testing time beyond a quick build pass — keep stubs until that's scheduled separately.

---

## 10. Architecture (current)

```
Assets/Scripts/
├── Core/        ArenaBootstrap, GameManager, SurvivalTimer, ObjectPool, HapticsManager
│               🔜 AudioManager, 🔜 HighScoreManager
├── Player/       PlayerMovement, PlayerHealth
│               🔜 DashAbility, 🔜 ShieldBubbleAbility
├── Combat/       Weapon (base), PulseGun, Shotgun, OrbitBlades, OrbitBlade, Bullet, MuzzleFlash
│               🔜 HomingMissile, 🔜 ChainLightning
├── Enemies/      Enemy, EnemyBehavior, ChaserBehavior, ShooterBehavior, SpawnDirector,
│                 SpawnConfig, EnemyTypeConfig, EnemyManager, EnemyProjectile
│               🔜 SwarmlingBehavior, 🔜 TankBehavior, 🔜 SplitterBehavior, 🔜 SwarmEvent
├── Progression/  PlayerStats, PlayerWeaponManager, UpgradeCard, UpgradeEffectType, LevelUpUI, GameHud
├── UI/           MainMenuUI, GameOverUI, ScreenFlash
│               🔜 SettingsUI, 🔜 DamageNumber
├── VFX/          VfxManager, KillParticleBurst
│               🔜 hit-stop coroutine, 🔜 camera punch-zoom
├── Camera/       CameraFollow, ScreenShake
└── Pickups/      XpOrb
```

**Patterns:** Singleton managers, object pooling everywhere (bullets, enemies, orbs, projectiles, VFX, 🔜 damage numbers), ScriptableObject configs, data-driven waves, event-driven UI. Namespace: `NeonSurvivor`.

---

## 11. Tuning Numbers (current defaults — update as new enemy/weapon types land)

```
Player:
  moveSpeed = 5
  maxHealth = 100
  invincibilityDuration = 0.5s
  basePickupRadius = 1.5
  baseXpToLevel = 10, xpGrowthPerLevel = 5
  Dash: cooldown=3s, invincibility=0.3s            [new]
  Shield Bubble: absorbs 2 hits, recharge=8s        [new]

Pulse Gun: fireRate=2.5, damage=10, range=8-9 (was 20)            [updated]
Shotgun: fireRate=1.1, damage=7/pellet, 5 pellets, 35° spread, range=5-6 (was 12)   [updated]
Orbit Blades: damage=9, 2 blades, radius=1.2, 180°/s, hitCooldown=0.35s
Homing Missiles: fireRate≈0.6, range=10-11, AoE on impact              [new]
Chain Lightning: range=7-8, arcs to up to 2 additional enemies within radius      [new]

Chaser: HP=30, dmg=10, speed=2.8, xp=1
Shooter: HP=22, dmg=6 contact / 12 projectile, speed=2.2, stopRange=6, shootInterval=2.2s, xp=2
Swarmling: HP≈12, dmg≈5, speed≈4.2, spawns in clusters of 4–6          [new]
Tank: HP≈120, dmg≈18, speed≈1.4, scale×1.3                            [new]
Splitter: HP≈25, splits into 2 half-stat Splitlings on death           [new]
Elite: HP×2.5, dmg×1.5, xp×2, scale×1.45

Spawn: maxEnemies=80, padding=1.5, eliteInterval=90s, swarmEventInterval=45s [new]
Scaling: +15% HP/min, +10% dmg/min
```

---

## 12. Build Priority Order (for next Cursor session)

1. Player abilities (Dash, Shield Bubble, Armor) — biggest gameplay-feel gap
2. Enemy variety (Swarmling, Tank, Splitter, Swarm Event) — biggest challenge/variety gap
3. Audio + damage numbers + hit-stop + camera punch — biggest "feels real" gap (currently silent)
4. Weapon leveling + Homing Missiles + Chain Lightning — build depth/variety
5. Settings panel, local high score, touch target audit — ties it together for real device play

Items marked 💤 (backlog) — Freeze Nova, Drone Companion, SMG, Laser Beam, weapon evolutions, global leaderboard, real ad/IAP SDK wiring — are intentionally deferred past this pass; treat them as post-launch content drops, which also doubles as subscription-tier content per Section 9.

---

*This document reflects design intent + current implementation status as of the latest build pass. Cross-check against `summary_neon_survivor_shooter.md` (auto-generated from the actual codebase) before making critical decisions, since that file reflects ground truth on what's actually shipped vs. planned.*

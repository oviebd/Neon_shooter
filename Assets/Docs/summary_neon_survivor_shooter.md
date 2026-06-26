# Neon Survivor — Project Summary for LLM Context

> **Purpose:** This document describes the *current implemented state* of the Neon Survivor Unity project, plus the broader game vision from the design doc. Use it to understand what exists today, what is planned, and where to suggest improvements.

---

## 1. High-Level Game Concept

**Neon Survivor** is a **top-down, auto-shooting bullet-hell survivor** game in the style of *Vampire Survivors* / *Brotato* / *Soul Knight*.

| Attribute | Value |
|-----------|-------|
| **Engine** | Unity 2D with **URP** (Universal Render Pipeline) + Bloom |
| **Target platforms** | iOS & Android (mobile-first) |
| **Genre** | Session-based infinite arena survival |
| **Core hook** | Survive as long as possible, level up mid-run, chase high scores |
| **Scenes** | `MainMenu` → `Arena` (single arena, no level design) |

The game is intentionally **one-scene, data-driven, and object-pooled** so difficulty scales via spawn logic rather than hand-crafted levels.

---

## 2. Core Gameplay Loop (Implemented)

```
Main Menu → Start Run → Arena
    ↓
Move with joystick while weapons auto-fire
    ↓
Enemies spawn off-screen and attack
    ↓
Kill enemies → XP orbs drop → collect orbs → level up
    ↓
Level-up pauses game → pick 1 of 3 random upgrades
    ↓
Difficulty escalates over time (more/faster/tougher enemies)
    ↓
Player HP reaches 0 → Game Over (survival time + kill count shown)
    ↓
Retry run OR revive once via rewarded ad (stub) → back to menu
```

**Session model:** There is no fixed win condition. The run ends only when the player dies. Score is driven by **survival time** and **kill count**.

---

## 3. Player Mechanics (Implemented)

### Movement
- **Virtual joystick** (Joystick Pack — Fixed/Dynamic/Floating) on the left side of the screen.
- **8-directional movement** via `Rigidbody2D.linearVelocity`.
- Input is normalized; no acceleration curve (instant, responsive feel).
- **Keyboard fallback** (WASD / arrow keys) for editor testing.
- `PlayerMovement.LastFacingDirection` is tracked and used as a fallback aim direction when no enemies are in range.

### Health & Damage
- Default **max HP: 100** (`PlayerHealth`).
- Damage sources: **enemy contact** (trigger collision) and **enemy projectiles**.
- **Invincibility frames: ~0.5s** after taking damage.
- On death: `GameManager.TriggerGameOver()` pauses time (`Time.timeScale = 0`) and shows Game Over UI.
- **Revive:** One revive per run at 50% HP via rewarded ad hook (`GameManager.CompleteAdRevive()` — SDK not wired yet).

### Aiming / Shooting
- **Fully automatic.** Player never manually aims.
- Ranged weapons target the **nearest enemy within range** via `EnemyManager.GetNearest()`.
- If no target exists, weapons fire in **last movement direction**.

### NOT Yet Implemented (Design Doc Only)
- **Dash ability** (speed burst + brief invincibility, cooldown button bottom-right)
- **Armor** (flat damage reduction passive)
- Active abilities: Freeze Nova, Drone Companion, Shield Bubble

---

## 4. Weapon System (Implemented)

Weapons inherit from abstract `Weapon` base class. All share:
- Cooldown-based firing (`fireRate` shots/sec)
- Stats modified by `PlayerStats`: fire rate multiplier, damage multiplier, crit chance (2× damage on crit)

### Starter Weapon — Pulse Gun (`PulseGun`)
| Stat | Value |
|------|-------|
| Fire rate | 2.5 shots/sec |
| Damage | 10 per bullet |
| Targeting range | 20 units |
| Behavior | Single cyan bullet at nearest enemy |
| VFX | Muzzle flash particle at fire point |
| Bullets | Pooled `Bullet` with cyan trail renderer |

### Unlockable — Shotgun (`Shotgun`)
| Stat | Value |
|------|-------|
| Fire rate | 1.1 shots/sec |
| Damage | 7 per pellet |
| Pellets | 5 in a 35° spread |
| Targeting range | 12 units |
| Unlock | Level-up card "Shotgun Blast" |
| Starts disabled | Enabled via `PlayerWeaponManager.UnlockShotgun()` |

### Unlockable — Orbit Blades (`OrbitBlades`)
| Stat | Value |
|------|-------|
| Damage | 9 per hit |
| Blade count | 2 (configurable 2–4) |
| Orbit radius | 1.2 units |
| Rotation speed | 180°/sec |
| Hit cooldown | 0.35s per enemy per blade |
| Color | Purple (`0.75, 0.35, 1.0`) |
| Behavior | Continuous passive AoE — blades rotate around player, damage on contact |
| Does NOT use fire cooldown | Overrides `TryFire()` to return false |

### Weapon Manager (`PlayerWeaponManager`)
- Pulse Gun always active.
- Shotgun and Orbit Blades start **disabled** until unlocked via upgrades.
- `RefreshWeaponStats()` propagates player stat multipliers to all enabled weapons.

### Planned Weapons (Design Doc, Not Implemented)
SMG Spray, Homing Missiles, Chain Lightning, Laser Beam, weapon evolution at max level.

---

## 5. Progression & Upgrades (Implemented)

### XP & Leveling (`PlayerStats`)
- Enemies drop **XP orbs** on death (pooled `XpOrb` prefab).
- Orbs **magnet toward player** when within pickup radius.
- Base pickup radius: **1.5** (upgradeable).
- XP to next level: `10 + (level - 1) × 5` (grows each level).
- Multiple level-ups queue: `LevelUpUI` handles `_pendingLevelUps` sequentially.

### Level-Up UI (`LevelUpUI`)
- Pauses game (`Time.timeScale = 0`).
- Shows **3 random upgrade cards** from the pool.
- Cards already owned (weapons) are filtered out via `UpgradeCard.IsAvailable()`.
- Selecting a card applies the upgrade and resumes gameplay.

### Upgrade Cards (ScriptableObjects in `Assets/Config/Upgrades/`)

| Card | Effect Type | Value |
|------|-------------|-------|
| Swift Stride | MoveSpeed | +10% |
| Rapid Pulse | FireRate | +15% |
| Overcharge | Damage | +15% |
| Reinforced Core | MaxHealth | +20 HP |
| Magnet Field | PickupRadius | +0.75 |
| Lucky Shot | CritChance | +5% |
| Shotgun Blast | UnlockShotgun | — |
| Orbit Blades | UnlockOrbitBlades | — |

All passive upgrades **stack** across the run (additive multipliers/bonuses).

---

## 6. Enemy System (Implemented)

### Enemy Types

Only **2 base types** are implemented (enum `EnemyType`):

#### Chaser (`ChaserBehavior`)
| Stat (base) | Value |
|-------------|-------|
| HP | 30 |
| Contact damage | 10 |
| Move speed | 2.8 |
| XP drop | 1 |
| Sprite tint | Red-orange `(1, 0.45, 0.4)` |
| Behavior | Moves directly toward player at constant velocity |

#### Shooter (`ShooterBehavior`)
| Stat (base) | Value |
|-------------|-------|
| HP | 22 |
| Contact damage | 6 |
| Move speed | 2.2 |
| Stop range | 6 units |
| Shoot interval | 2.2s |
| Projectile speed | 3.5 |
| Projectile damage | 12 |
| XP drop | 2 |
| Sprite tint | Blue `(0.55, 0.65, 1)` |
| Behavior | Approaches until within stop range, then stops and fires pooled `EnemyProjectile` at player |

#### Elite Variant (Modifier, Not Separate Type)
- Spawns every **90 seconds** via `SpawnDirector.TickEliteSpawn()`.
- Applied on top of a randomly picked enemy type:
  - **HP × 2.5**
  - **Contact damage × 1.5**
  - **XP × 2**
  - **Scale × 1.45**
  - **Brighter sprite tint** (×1.35 color multiplier)
- Triggers stronger kill VFX and screen shake on death.

### Enemy Core (`Enemy`)
- `Rigidbody2D` + trigger `CircleCollider2D`.
- Contact damage on player trigger enter.
- **Hit flash:** sprite turns white for 0.08s on damage.
- On death: kill VFX → register kill → drop XP orb → return to pool.
- Behavior pattern via `EnemyBehavior` abstract class; one behavior enabled per type.

### Planned Enemy Types (Design Doc, Not Implemented)
Swarmling (fast groups), Tank (slow/high HP), Splitter (splits on death).

---

## 7. Spawn & Difficulty System (Implemented)

### Spawn Director (`SpawnDirector`)
- Spawns enemies **just off-screen** around the player (camera-based ring + padding).
- Uses **object pools** per enemy type (prewarm: 24 enemies, 64 XP orbs, 32 projectiles).
- Respects **max concurrent enemies: 80**; backs off spawn timer when at cap.
- Elite spawn timer runs independently every 90s.

### Wave Stages (`SpawnConfig` — `DefaultSpawnConfig.asset`)

| Time | Spawn Interval | Enemy Mix |
|------|----------------|-----------|
| 0:00+ | 2.5s | 100% Chaser |
| 1:00+ | 2.0s | 70% Chaser / 30% Shooter |
| 2:00+ | 1.5s (decays −0.005/s, min 0.5s) | 50% Chaser / 50% Shooter |

### Continuous Difficulty Scaling
Applied to all enemies via `SpawnConfig` formulas:
- **HP multiplier:** `1 + (elapsedSeconds / 60) × 0.15` → +15% HP per minute
- **Damage multiplier:** `1 + (elapsedSeconds / 60) × 0.10` → +10% damage per minute

### Enemy Tracking (`EnemyManager`)
- Registers active enemy transforms for efficient nearest-enemy queries (used by weapons).

---

## 8. Visual Effects & Feedback (Implemented)

| Effect | Trigger | Implementation |
|--------|---------|----------------|
| **Kill particle burst** | Enemy death | `VfxManager` → pooled `KillParticleBurst` (cyan, 8–12 particles) |
| **Elite kill burst** | Elite death | Larger burst (18–24 particles, gold/orange, longer lifetime) |
| **Muzzle flash** | Pulse Gun / Shotgun fire | `MuzzleFlash` particle at fire point |
| **Bullet trails** | Bullet spawn | `TrailRenderer` on bullets (cyan fade) |
| **Enemy hit flash** | Enemy takes damage | Sprite color → white for 0.08s |
| **Screen shake** | Player hit (default), Elite kill (stronger) | `ScreenShake` offset applied in `CameraFollow` |
| **Level-up flash** | Player levels up | Full-screen radial cyan flash (`ScreenFlash`) |
| **Haptics** | Player hit, level up | `HapticsManager` → `Handheld.Vibrate()` on iOS/Android |
| **Bloom** | Always on | URP post-processing (`NeonSurvivorBloomProfile`) |

### Art Assets
- Kenney Top-Down Shooter pack (sprites)
- Kenney Particle Pack (kill burst textures: `spark_02`, `star_03`)
- Enemy differentiation via **sprite tinting** (no unique art per type)

---

## 9. UI System (Implemented)

All UI is **programmatically built at runtime** (no prefab-heavy UI setup required).

### Main Menu (`MainMenuUI` — `MainMenu` scene)
- Title: "Neon Survivor" (cyan)
- Subtitle: "Survive. Level up. Repeat."
- **Play** button → loads `Arena` scene
- **Subscribe** button → stub (`GameManager.OnSubscribeButtonPressed()`)
- Dark navy background, 1080×1920 reference resolution

### In-Game HUD (`GameHud`)
- **Level** display (`Lv N`)
- **XP bar** with current/required XP text
- **Health bar** with current/max HP
- **Survival timer** (MM:SS format)
- **Kill counter**

### Level-Up Panel (`LevelUpUI`)
- Full-screen dark overlay
- Header: "Level Up — Choose One"
- 3 horizontal upgrade cards (icon, title, description)
- Pauses gameplay until selection

### Game Over Panel (`GameOverUI`)
- "Game Over" header
- Survival time stat
- Kill count stat
- **Retry** button → reload Arena
- **Revive (Watch Ad)** button → one per run, stubbed ad SDK hook
- Hint text: "One revive per run via rewarded ad"

### Controls Layout (Arena)
- Virtual joystick (left side) for movement
- No ability/dash button yet

---

## 10. Architecture & Key Scripts

```
Assets/Scripts/
├── Core/
│   ├── ArenaBootstrap.cs      # Scene setup: wires all systems at runtime
│   ├── GameManager.cs         # Run state, kills, game over, revive, scene flow
│   ├── SurvivalTimer.cs       # Elapsed time tracking
│   ├── ObjectPool.cs          # Generic object pooling (bullets, enemies, orbs)
│   └── HapticsManager.cs
├── Player/
│   ├── PlayerMovement.cs
│   └── PlayerHealth.cs
├── Combat/
│   ├── Weapon.cs              # Abstract base
│   ├── PulseGun.cs, Shotgun.cs, OrbitBlades.cs, OrbitBlade.cs
│   ├── Bullet.cs
│   └── MuzzleFlash.cs
├── Enemies/
│   ├── Enemy.cs, EnemyBehavior.cs
│   ├── ChaserBehavior.cs, ShooterBehavior.cs
│   ├── SpawnDirector.cs, SpawnConfig.cs
│   ├── EnemyTypeConfig.cs, EnemyManager.cs
│   └── EnemyProjectile.cs
├── Progression/
│   ├── PlayerStats.cs, PlayerWeaponManager.cs
│   ├── UpgradeCard.cs, UpgradeEffectType.cs
│   ├── LevelUpUI.cs, GameHud.cs
├── UI/
│   ├── MainMenuUI.cs, GameOverUI.cs, ScreenFlash.cs
├── VFX/
│   ├── VfxManager.cs, KillParticleBurst.cs
├── Camera/
│   ├── CameraFollow.cs, ScreenShake.cs
└── Pickups/
    └── XpOrb.cs
```

### Design Patterns
- **Singleton managers:** `GameManager`, `PlayerStats`, `EnemyManager`, `VfxManager`, etc.
- **Object pooling everywhere:** bullets, enemies, XP orbs, enemy projectiles, kill VFX
- **ScriptableObject configs:** spawn waves, enemy types, upgrade cards
- **Data-driven waves:** `List<WaveStage>` with time thresholds and enemy weight tables
- **Event-driven UI:** `OnLevelUp`, `OnKillCountChanged`, `OnGameOver`, `OnDamaged`

### Namespace
All game code is in `NeonSurvivor` namespace.

---

## 11. Monetization (Stubbed / Planned)

Hooks exist but **no SDK integration yet**:

| Feature | Status | Entry Point |
|---------|--------|-------------|
| Rewarded ad revive | Stub | `GameManager.OnWatchAdRevive()` → `CompleteAdRevive()` |
| Subscription | Stub | `GameManager.OnSubscribeButtonPressed()` |
| Interstitial ads | Not implemented | Design doc: between runs |
| Leaderboard | Not implemented | Design doc: local/global high scores |
| Remove ads IAP | Not implemented | Design doc: $1.99 one-time |

**Planned model (design doc):** Free core loop + ads + optional "Survivor Pass" subscription ($2.99–3.99/mo) for new weapons, abilities, skins, 2× XP, no ads.

---

## 12. Implemented vs. Planned — Quick Reference

| Feature | Status |
|---------|--------|
| Joystick movement | ✅ Implemented |
| Auto-aim shooting | ✅ Implemented |
| Pulse Gun (starter) | ✅ Implemented |
| Shotgun (unlock) | ✅ Implemented |
| Orbit Blades (unlock) | ✅ Implemented |
| XP orbs + magnet pickup | ✅ Implemented |
| Level-up choice UI (3 cards) | ✅ Implemented |
| 6 passive upgrades | ✅ Implemented |
| Chaser enemy | ✅ Implemented |
| Shooter enemy | ✅ Implemented |
| Elite spawns (90s) | ✅ Implemented |
| Time-based wave stages | ✅ Implemented |
| HP/damage scaling over time | ✅ Implemented |
| Object pooling | ✅ Implemented |
| Kill VFX, screen shake, level-up flash | ✅ Implemented |
| Haptics | ✅ Implemented |
| Main menu + game over UI | ✅ Implemented |
| URP Bloom | ✅ Implemented |
| Dash ability | ❌ Not implemented |
| SMG, Missiles, Lightning, Laser | ❌ Not implemented |
| Swarmling, Tank, Splitter enemies | ❌ Not implemented |
| Weapon evolution system | ❌ Not implemented |
| Leaderboard | ❌ Not implemented |
| Ad SDK / IAP integration | ❌ Stub only |
| Sound effects / music | ❌ Not observed in codebase |
| Armor passive | ❌ Not implemented |

---

## 13. Tuning Numbers (Current Defaults)

Use these when suggesting balance changes:

```
Player:
  moveSpeed = 5
  maxHealth = 100
  invincibilityDuration = 0.5s
  basePickupRadius = 1.5
  baseXpToLevel = 10, xpGrowthPerLevel = 5

Pulse Gun: fireRate=2.5, damage=10, range=20
Shotgun: fireRate=1.1, damage=7/pellet, 5 pellets, 35° spread, range=12
Orbit Blades: damage=9, 2 blades, radius=1.2, 180°/s, hitCooldown=0.35s

Chaser: HP=30, dmg=10, speed=2.8, xp=1
Shooter: HP=22, dmg=6 contact / 12 projectile, speed=2.2, stopRange=6, shootInterval=2.2s, xp=2
Elite: HP×2.5, dmg×1.5, xp×2, scale×1.45

Spawn: maxEnemies=80, padding=1.5, eliteInterval=90s
Scaling: +15% HP/min, +10% dmg/min
```

---

## 14. Suggestion Areas for LLMs

When asked to improve this project, consider these high-impact areas:

1. **Gameplay gaps:** Dash ability, more enemy types, more weapons, weapon leveling/evolution
2. **Balance:** Spawn curves, upgrade values, enemy HP/damage scaling, elite frequency
3. **Juice:** Sound effects, music, more particle variety, damage numbers, combo feedback
4. **Mobile UX:** Floating joystick, dash button placement, touch target sizes, performance on device
5. **Retention:** Leaderboards, daily challenges, meta-progression (permanent unlocks), run statistics
6. **Monetization wiring:** AdMob rewarded/interstitial, Unity IAP / RevenueCat for subscription
7. **Performance:** Pool sizes, max concurrent enemies, particle limits, batching for mobile
8. **Code quality:** Extract magic numbers to ScriptableObjects, add dash/ability system architecture
9. **Content pipeline:** ScriptableObject-driven weapon/enemy definitions for easier content drops

---

## 15. Related Files

| File | Description |
|------|-------------|
| `Assets/Docs/Neon_Survivor_Game_Design_Doc.md` | Full original design vision (includes unbuilt features) |
| `Assets/Config/DefaultSpawnConfig.asset` | Wave stage data |
| `Assets/Config/ChaserEnemyConfig.asset` | Chaser stats |
| `Assets/Config/ShooterEnemyConfig.asset` | Shooter stats |
| `Assets/Config/Upgrades/*.asset` | Upgrade card definitions |
| `Assets/Scenes/MainMenu.unity` | Entry scene |
| `Assets/Scenes/Arena.unity` | Gameplay scene |

---

*Last generated from codebase analysis. Reflects implementation state as of project snapshot — verify against source if making critical decisions.*

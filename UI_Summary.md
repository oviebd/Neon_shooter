# Neon Survivor — UI & Visual Design Summary

> **Purpose:** This document describes the **current implemented UI, HUD, controls, and in-game visual assets** for *Neon Survivor*. It is written so any LLM can understand the existing look, layout, sizes, and behavior — and propose a coherent UI/visual redesign without reading the codebase.
>
> **Engine:** Unity 2D + URP (Bloom post-processing) · **Platform:** Mobile-first (portrait) · **Reference resolution:** 1080 × 1920 px

---

## 1. Visual Identity (Current State)

### 1.1 Aesthetic Keywords

| Attribute | Current implementation |
|-----------|---------------------|
| **Genre feel** | Top-down bullet-hell survivor (Vampire Survivors–like) |
| **Art style** | Kenney Top-Down Shooter sprites + heavy **color tinting** (not unique art per enemy type) |
| **Mood** | Dark navy arena, **neon cyan** accents, bloom glow, high contrast HUD |
| **UI construction** | Almost entirely **programmatic** (built in C# at runtime) — no designer-authored UI prefabs |
| **Typography** | Unity built-in `LegacyRuntime.ttf` everywhere — no custom font |

### 1.2 Core Color Palette

All colors below are taken from source. RGB values are 0–255; hex is approximate.

| Token name | Unity RGBA (0–1) | Hex | Usage |
|------------|------------------|-----|-------|
| `bg-deep-navy` | (0.04, 0.06, 0.12, 1) | `#0A0F1F` | Main menu background |
| `bg-overlay-dark` | (0.03, 0.05, 0.10, 0.92) | `#080D1A` | Game Over overlay |
| `bg-overlay-levelup` | (0.04, 0.06, 0.12, 0.88) | `#0A0F1F` | Level-up overlay |
| `hud-panel` | (0.05, 0.08, 0.14, 0.78) | `#0D1424` | In-game HUD strip background |
| `bar-track` | (0.08, 0.10, 0.16, 0.92) | `#141A29` | HP / XP bar backgrounds |
| `neon-cyan` | (0.40, 0.95, 1.00, 1) | `#66F2FF` | Title, minimap border, accents |
| `neon-cyan-bright` | (0.20, 1.00, 1.00, 1) | `#33FFFF` | Bullets, Pulse Gun, SFX slider fill |
| `xp-green` | (0.20, 0.95, 0.65, 1) | `#33F2A6` | XP bar fill |
| `hp-red` | (0.95, 0.28, 0.35, 1) | `#F24759` | HP bar fill |
| `weapon-orange` | (1.00, 0.55, 0.15, 1) | `#FF8C26` | Shotgun, Homing Missiles loadout icons |
| `blade-purple` | (0.75, 0.35, 1.00, 1) | `#BF59FF` | Orbit Blades |
| `lightning-blue` | (0.55, 0.85, 1.00, 1) | `#8CD9FF` | Chain Lightning |
| `button-normal` | (0.12, 0.18, 0.32, 0.98) | `#1F2E52` | All primary buttons |
| `button-highlight` | (0.20, 0.28, 0.45, 1) | `#334773` | Button hover |
| `button-pressed` | (0.28, 0.38, 0.58, 1) | `#476194` | Button press |
| `text-primary` | (1, 1, 1, 1) | `#FFFFFF` | Headers, button labels |
| `text-secondary` | (0.75, 0.90, 1.00, 1) | `#BFE6FF` | XP label, settings labels |
| `text-muted` | (0.65, 0.75, 0.90, 1) | `#A6BFE6` | Subtitle, hints |
| `new-best-gold` | (1.00, 0.85, 0.25, 1) | `#FFD940` | New high score highlight |
| `toggle-on` | (0.40, 0.95, 0.75, 1) | `#66F2BF` | Settings toggle checkmark |

### 1.3 Typography Scale (Canvas px @ 1080×1920)

| Element | Font size | Weight | Color |
|---------|-----------|--------|-------|
| Main menu title | 72 | Normal | `neon-cyan` |
| Main menu subtitle | 28 | Normal | `text-muted` |
| Main menu button | 36 | Normal | White |
| Main menu stats | 30 | Normal | Light blue-white |
| Settings header | 60 | Normal | White |
| Game Over header | 64 | Normal | White |
| Game Over stats | 36 | Normal | Light blue / gold if new best |
| Level-up header | 42 | Normal | White |
| Upgrade card title | 30 | Normal | White |
| Upgrade card body | 22 | Normal | `text-secondary` |
| HUD timer | 30 | Normal | White |
| HUD kills / level | 28 | Normal | White |
| HUD HP label | 22 | Normal | White |
| HUD XP label | 22 | Normal | `text-secondary` |
| Ability button label | 20 | Normal | Cyan tint |
| Damage numbers (world) | 48 (TextMesh) | Bold | White / yellow crit |

---

## 2. Global UI Architecture

### 2.1 Canvas & Scaling

```
┌─────────────────────────────────────┐
│  Canvas (Screen Space Overlay)      │
│  CanvasScaler: Scale With Screen    │
│  Reference: 1080 × 1920 (portrait)  │
│  Match: default (width/height)      │
└─────────────────────────────────────┘
```

- **Scenes:** `MainMenu` → `Arena` (gameplay)
- **Event system:** Shared `EventSystemUtility` for touch/click routing
- **UI build pattern:** Scripts call `EnsureUiBuilt()` / `Build()` in `Awake`/`Start` — UI is recreated if missing
- **Sorting:** Level-up, Game Over, Settings panels call `SetAsLastSibling()` when shown (always on top)

### 2.2 Scene Flow

```mermaid
flowchart TD
    A[Main Menu] -->|Play| B[Arena - Gameplay]
    B -->|Player dies| C[Game Over Panel]
    C -->|Retry| B
    C -->|Revive via ad stub| B
    A -->|Settings| D[Settings Overlay]
    D -->|Close| A
    B -->|Level up| E[Level Up Overlay]
    E -->|Pick 1 of 3 cards| B
```

---

## 3. Screen-by-Screen UI Documentation

---

### 3.1 Main Menu (`MainMenuUI` · Scene: `MainMenu`)

**Function:** Entry point. Shows branding, high scores, play/subscribe actions, and settings access.

#### Wireframe (1080 × 1920 reference)

```
┌──────────────────────────────────────────┐  ← top
│                          [ Settings ]    │  160×72, top-right (-32,-32)
│                                          │
│                                          │
│            Neon Survivor                 │  72px, cyan, y=+420 from center
│       Survive. Level up. Repeat.         │  28px, y=+280
│                                          │
│         Best Time: 03:42                 │  30px, y=+200
│         Best Kills: 128                  │  30px, y=+150
│                                          │
│         ┌────────────────────┐           │
│         │       Play         │           │  560×96, y=+80
│         └────────────────────┘           │
│         ┌────────────────────┐           │
│         │    Subscribe       │           │  560×96, y=-60
│         └────────────────────┘           │
│                                          │
└──────────────────────────────────────────┘  ← bottom
```

#### Element table

| Element | Size (px) | Position | Interaction |
|---------|-----------|----------|-------------|
| Full-screen panel | Fill | Anchor stretch | Background only |
| Title "Neon Survivor" | 900 × 120 | Center, y +420 | Display |
| Subtitle | 900 × 60 | Center, y +280 | Display |
| Best Time stat | 800 × 48 | Center, y +200 | Reads `HighScoreManager` |
| Best Kills stat | 800 × 48 | Center, y +150 | Reads `HighScoreManager` |
| Play button | 560 × 96 | Center, y +80 | Loads Arena / `GameManager.StartNewRun()` |
| Subscribe button | 560 × 96 | Center, y −60 | Stub — `GameManager.OnSubscribeButtonPressed()` |
| Settings button | 160 × 72 | Top-right (−32, −32) | Opens `SettingsUI` |

**Audio:** All buttons play `AudioManager.PlayUiClick()`.

---

### 3.2 Settings Overlay (`SettingsUI` · Shared: Main Menu + can exist on Arena canvas)

**Function:** Modal overlay for SFX volume, vibration, and VFX quality. Not a separate scene.

#### Wireframe

```
┌──────────────────────────────────────────┐
│  ░░░░░░░░░ semi-transparent ░░░░░░░░░░░  │  rgba(8,13,26,0.94)
│                                          │
│              Settings                    │  60px header, y=+360
│                                          │
│   SFX Volume    [━━━━━━━━━━○━━]          │  slider 480×40, y=+220
│   Vibration     [■ toggle ]              │  toggle 96×48, y=+100
│   VFX Quality   [■ toggle ]  High/Low      │  toggle + label, y=−20
│                                          │
│         ┌──────────────┐                 │
│         │    Close     │                 │  480×88, y=−280
│         └──────────────┘                 │
└──────────────────────────────────────────┘
```

| Control | Function |
|---------|----------|
| SFX Volume slider | 0–1 → `AudioManager.SetSfxVolume()` |
| Vibration toggle | On/off → `HapticsManager.SetEnabled()` |
| VFX Quality toggle | High/Low → `VfxManager.SetQuality()` (affects particles, minimap dot cap) |
| Close | Hides panel |

**Row size:** 760 × 96 px each. Slider fill: cyan `(0.35, 0.85, 1)`.

---

### 3.3 In-Game HUD (`GameHud` · Scene: `Arena`)

**Function:** Persistent top strip showing survival stats during gameplay. Updates every frame.

#### Full Arena HUD Layout Map

```
┌──────────────────────────────────────────┐ 1080px
│ ┌──────────────────────────────────────┐ │ ← HUD strip (full width, 200px tall)
│ │ [HP BAR ████████░░░░]  72/100        │ │ HP bar: 48px tall, y=0 from top
│ │ 00:00      Kills 0           Lv 3    │ │ Stats row, y=−88
│ │ [XP BAR ████░░░░░░░░]    XP 4/15     │ │ XP bar: 36px tall, y=−132
│ └──────────────────────────────────────┘ │
│                              ┌─────────┐ │
│                              │ MINIMAP │ │ 195×195 circle, top-right (−20,−20)
│                              │  ●  ○○  │ │
│                              └─────────┘ │
│                                          │
│              (gameplay arena)            │
│                                          │
│ ○ ○ ○                                    │ ← Weapon loadout icons (56px)
│ ●●●                                      │   bottom-left (24, 24)
│                                          │
│ ┌────────┐                               │ ← Joystick 256×256
│ │  ◎     │                               │   bottom-left (~206, 296)
│ └────────┘                               │
│                    [SHIELD] [DASH]       │ ← Ability buttons 100×100
│                                          │   bottom-right (−24, 24)
└──────────────────────────────────────────┘
```

#### HUD element details

| Element | Size | Anchor / offset | Data source | Format |
|---------|------|-----------------|-------------|--------|
| HUD background | Full width × 200px | Top stretch, margins −32px sides | — | Semi-transparent navy |
| HP bar track | Full width × 48px | Top, y=0 | — | Dark track |
| HP bar fill | Inside track | Horizontal fill | `PlayerHealth` | Red, 0–1 fill |
| HP text | 500 × 40 | Center-top, y=−24 | `PlayerHealth` | `"72/100"` |
| Timer | 220 × 40 | Left, (24, −88) | `SurvivalTimer` | `"MM:SS"` |
| Kills | 220 × 40 | Center, (0, −88) | `GameManager.KillCount` | `"Kills N"` |
| Level | 220 × 40 | Right, (−24, −88) | `PlayerStats.Level` | `"Lv N"` |
| XP bar track | Full width × 36px | Top, y=−132 | — | Dark track |
| XP bar fill | Inside track | Horizontal fill | `PlayerStats` | Green, 0–1 fill |
| XP text | 320 × 32 | Right, (−24, −132) | `PlayerStats` | `"XP 4/15"` |

**Note:** An older/simpler HUD layout exists in `ArenaSceneUiSetup` editor tool (72px strip, level left / XP right only). **Runtime `ArenaBootstrap.EnsureGameHud()` is authoritative** and builds the fuller 200px HUD described above.

---

### 3.4 Minimap (`MinimapUI` + `MinimapGrid`)

**Function:** Top-right circular radar showing clustered enemy threat. Does **not** show 1 dot per enemy — uses spatial binning for performance.

#### Visual spec

```
        ┌───────────────┐
       ╱   ○  ●    ○    ╲     ← enemy cluster dots (8px)
      │        ⊙         │    ← player dot (10px, center, cyan-white)
       ╲   ●○      ○    ╱     ← elite clusters get pulsing gold ring (16px)
        └───────────────┘
         cyan ring border
```

| Property | Value |
|----------|-------|
| Panel diameter | **195 px** |
| Position | Top-right anchor, offset **(−20, −20)** |
| Background | Disc sprite, `(0.05, 0.08, 0.14, 0.72)` |
| Border ring | Cyan `(0.35, 0.95, 1, 0.9)` |
| Player dot | **10 × 10 px**, cyan-white |
| Enemy dots | **8 × 8 px** per dot |
| Elite glow ring | **16 × 16 px**, gold pulse |
| World coverage radius | **30 world units** (configurable on `MinimapGrid`) |
| Grid cell size | **3 world units** |
| Update rate | 10 Hz (High VFX) / ~6.7 Hz (Low VFX) |
| Dot count per cluster | 1 enemy → 1 dot; 2–4 → 2 dots; 5+ → 3 dots (max) |

#### Threat color gradient (by lethality score)

```
threatScore = enemy.currentDamage × enemy.currentMaxHP
normalized = clamp(threatScore / 1200, 0, 1)

Green ──► Yellow ──► Orange ──► Red
(0.35,0.95,0.45)  (0.95,0.92,0.25)  (1,0.62,0.2)  (0.95,0.28,0.32)
```

Cluster color = **highest** threat in cell (Elite buried in swarm still reads red).

---

### 3.5 Weapon Loadout Bar (`WeaponLoadoutUI`)

**Function:** Bottom-left row of equipped weapons with level pips. Animates pop-in when weapons unlock or level up.

| Property | Value |
|----------|-------|
| Position | Bottom-left, margin **24 px** |
| Icon size | **56 × 56 px** |
| Icon spacing | **12 px** |
| Level pips | **8 × 8 px** dots, max **3** per weapon (`Weapon.MaxLevel`) |
| Icon shape | Procedurally generated white circle (32px texture) tinted per weapon |
| Pop animation | 0.28s scale 0.2 → 1.0 |

#### Weapon icon colors

| Weapon | Loadout color | Hex |
|--------|---------------|-----|
| Pulse Gun | (0.2, 1, 1) | `#33FFFF` |
| Shotgun | (1, 0.55, 0.15) | `#FF8C26` |
| Homing Missiles | (1, 0.55, 0.15) | `#FF8C26` |
| Orbit Blades | (0.75, 0.35, 1) | `#BF59FF` |
| Chain Lightning | (0.55, 0.85, 1) | `#8CD9FF` |

---

### 3.6 Ability Buttons (`AbilityHud`)

**Function:** Bottom-right touch targets for Dash (active) and Shield (placeholder UI, disabled).

```
                    ┌──────────┐ ┌──────────┐
                    │  SHIELD  │ │   DASH   │
                    │  (dim)   │ │  (ready) │
                    └──────────┘ └──────────┘
                     100×100px    100×100px
                     spacing 16px, margin 24px from edges
```

| Button | Size | State visuals | Function |
|--------|------|---------------|----------|
| **DASH** | 100 × 100 | Radial cooldown fill (dark overlay); cyan press flash; brighter bg when ready | Calls `DashAbility.TryActivate()` — 3s cooldown, 0.2s dash |
| **SHIELD** | 100 × 100 | Same widget; **interactable = false** (visual only for now) | Shows charge count / recharge from `ShieldBubbleAbility` |

**Dash cooldown UI:** Radial 360° fill, counter-clockwise from top. Charge text badge: 36 × 28 px, top-right of button.

**Touch target minimum:** Enforced at 100 × 100 px (mobile-friendly).

---

### 3.7 Virtual Joystick (Joystick Pack · `Fixed Joystick`)

**Function:** Left-thumb movement control. 8-directional, normalized input.

| Property | Value |
|----------|-------|
| Type | Fixed Joystick (Fenerax Joystick Pack) |
| Size | **256 × 256 px** |
| Position (Arena scene) | Bottom-left anchor, position **(206, 296)** |
| Background sprite | `AllAxis_Outline.png` (Joystick Pack) |
| Handle sprite | `Handle_Outline_Arrows.png` |
| Handle range | 1.0 (full radius) |
| Dead zone | 0 |
| Keyboard fallback | WASD / arrows (editor testing) |

---

### 3.8 Level-Up Overlay (`LevelUpUI`)

**Function:** Pauses game (`Time.timeScale = 0`), presents 3 random upgrade cards. Queues multiple level-ups sequentially.

#### Wireframe

```
┌──────────────────────────────────────────┐
│ ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░ │ 88% opacity navy overlay
│                                          │
│        Level Up — Choose One             │  42px header, y=−48 from top
│                                          │
│  ┌────────┐  ┌────────┐  ┌────────┐     │
│  │  [icon]│  │  [icon]│  │  [icon]│     │  Cards: ~300×380 each
│  │ Title  │  │ Title  │  │ Title  │     │  Row: 980×420, spacing 24
│  │ desc.. │  │ desc.. │  │ desc.. │     │
│  └────────┘  └────────┘  └────────┘     │
│                                          │
└──────────────────────────────────────────┘
```

| Card part | Size | Notes |
|-----------|------|-------|
| Card container | 300 × 380 (min 280 × 360) | Dark blue `(0.12, 0.16, 0.28, 0.95)` |
| Icon area | 96 × 96 | Top center, optional `UpgradeCard.Icon` sprite |
| Title | 30px | Upper 36% of card |
| Description | 22px | Lower 32%, word-wrapped |

**Triggers:** `ScreenFlash.PlayLevelUpFlash()` + haptics on level up.

#### Upgrade card pool (current)

| Card | Effect |
|------|--------|
| Swift Stride | Move speed +10% |
| Rapid Pulse | Fire rate +15% |
| Overcharge | Damage +15% |
| Reinforced Core | Max HP +20 |
| Magnet Field | Pickup radius +0.75 |
| Lucky Shot | Crit chance +5% |
| Iron Skin | Flat damage reduction +5 |
| Shotgun Blast | Unlock / level up Shotgun |
| Orbit Blades | Unlock / level up Orbit Blades |
| Homing Missiles | Unlock / level up Homing Missiles |
| Chain Lightning | Unlock / level up Chain Lightning |

**Icons:** Currently Unity built-in placeholder (`Knob` sprite) on all cards — **redesign opportunity**.

---

### 3.9 Game Over Overlay (`GameOverUI`)

**Function:** Shown on player death. Displays run stats, records high scores, offers retry and one revive.

#### Wireframe

```
┌──────────────────────────────────────────┐
│ ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░ │
│                                          │
│              Game Over                   │  64px, y=+120
│         Survived: 02:34                  │  36px, y=+60 (gold if new best)
│            Kills: 47                     │  36px, y=0
│       Best Time: 03:42                   │  36px, y=−60
│       Best Kills: 128                    │  36px, y=−120
│                                          │
│         ┌──────────────────┐             │
│         │      Retry       │             │  520×88, y=−200
│         └──────────────────┘             │
│         ┌──────────────────┐             │
│         │ Revive (Watch Ad)│             │  520×88, y=−320
│         └──────────────────┘             │
│   One revive per run via rewarded ad     │  22px hint, y=−400
└──────────────────────────────────────────┘
```

| Button | Function |
|--------|----------|
| Retry | Reload Arena scene |
| Revive (Watch Ad) | Stub rewarded ad → 50% HP revive (once per run); disabled after use |

---

### 3.10 Transient / Full-Screen FX Overlays

| Effect | Type | Visual | Trigger |
|--------|------|--------|---------|
| **Level-up flash** | UI radial image 2200×2200 | Cyan `(0.4, 0.9, 1, 0.55)`, scales 0.2→2.5, 0.28s | Player levels up |
| **Damage numbers** | World TextMesh | White normal / yellow `(1, 0.92, 0.2)` crit; floats 0.55 units up, 0.6s fade | Enemy hit |
| **Screen shake** | Camera offset | Default on player hit; stronger on Elite kill | Combat events |
| **Camera punch** | Ortho size pulse | Brief zoom on level-up / Elite kill | Juice |
| **Hit-stop** | Time scale dip | ~0.05 for 2–3 frames on crits | Combat |
| **Bloom** | URP post-process | Always on (`NeonSurvivorBloomProfile`) | Global |

---

## 4. In-Game World Assets & Sizes

> **Coordinate system:** 2D top-down, 1 Unity unit ≈ 1 meter in game logic.  
> **Camera:** Orthographic size **6** → visible area ≈ **12 units tall** × **6.75 units wide** (at 9:16 portrait).  
> **Sprite PPU:** Kenney sprites imported at **100 pixels per unit**.

### 4.1 Size Reference Diagram (World Units)

```
                    ~6.75 units visible width
    ┌─────────────────────────────────────────┐
    │                                         │  ↑
    │     [Tank]        ~0.46 × 0.56 u        │  │
    │      ████         (1.3× scale)          │  12 units
    │                                         │  visible
    │  [Enemy]  ~0.35 × 0.43 u               │  height
    │    ███                                  │  │
    │              [Player]  ~0.35 × 0.43 u   │  │
    │                ███                      │  ↓
    │         · bullet ·  ~0.02 u dia         │
    │              ○ xp orb ~0.05 u dia       │
    └─────────────────────────────────────────┘
```

---

### 4.2 Player

| Property | Value |
|----------|-------|
| **Sprite** | `Assets/Art/kenney_top-down-shooter/PNG/Survivor 1/survivor1_stand.png` |
| **Source pixels** | 35 × 43 px |
| **World size** | **0.35 × 0.43 units** (at scale 1) |
| **Transform scale** | (1, 1, 1) |
| **Collider** | `CircleCollider2D`, radius **0.2** (solid, not trigger) |
| **Tint** | White (1, 1, 1) — no tint |
| **Sorting order** | 0 |
| **Fire point** | Child at local (0, **0.25**, 0) |
| **Abilities** | Dash (cyan trail particles), Shield bubble (optional visual) |

#### Shield bubble visual (when active)

| Property | Value |
|----------|-------|
| Sprite | `kenney_particle-pack/.../circle_05.png` |
| Color | `(0.35, 0.9, 1, 0.5)` cyan, semi-transparent |
| Diameter | **1.35 world units** |
| Animation | Gentle pulse (±8% scale) |

---

### 4.3 Enemies

All enemies share the **same base sprite** (`robot1_hold.png`) and are differentiated by **color tint only**.

| Property | Shared value |
|----------|--------------|
| **Sprite** | `Assets/Art/kenney_top-down-shooter/PNG/Robot 1/robot1_hold.png` |
| **Source pixels** | 35 × 43 px |
| **Base world size** | **0.35 × 0.43 units** |
| **Collider** | `CircleCollider2D` trigger, radius **0.18** |
| **Sorting order** | 2 |
| **Hit flash** | Sprite → white for **0.08s** on damage |
| **Elite modifier** | Scale **×1.45**, tint brightened ×1.35, stronger kill VFX |

#### Enemy type visual differentiation

| Type | Tint RGB | Hex | Config scale | Effective size (W×H) | Notes |
|------|----------|-----|--------------|----------------------|-------|
| **Chaser** | (1, 0.45, 0.4) | `#FF7366` | 1.0 | 0.35 × 0.43 | Red-orange, rushes player |
| **Shooter** | (0.55, 0.65, 1) | `#8CA6FF` | 1.0 | 0.35 × 0.43 | Blue, stops and fires |
| **Swarmling** | (0.85, 1, 0.35) | `#D9FF59` | 1.0 | 0.35 × 0.43 | Yellow-green, fast, spawns in clusters |
| **Tank** | (0.35, 0.25, 0.45) | `#594073` | **1.3** | **0.46 × 0.56** | Dark purple, large, slow |
| **Splitter** | (0.65, 0.95, 0.55) | `#A6F28C` | 1.0 | 0.35 × 0.43 | Green, splits on death |
| **Splitling** | (0.65, 0.95, 0.55) | `#A6F28C` | **0.5** | **0.18 × 0.22** | Mini splitter child |
| **Elite** (any type) | Base × 1.35 brightness | — | Base × **1.45** | ~1.45× base | Gold kill burst, pulsing minimap ring |

---

### 4.4 Weapons & Projectiles

#### Player weapons summary

| Weapon | Visual | World size / notes | Color |
|--------|--------|-------------------|-------|
| **Pulse Gun** | `circle_01.png` bullet + trail | Bullet scale **0.15**; collider r=0.12; trail cyan fade | Bullet: `(0.2, 1, 1)` |
| **Shotgun** | 5 pellet bullets, 35° spread | Same bullet prefab | Orange icon tint |
| **Orbit Blades** | Procedural blade sprites orbiting player | Blade scale **0.22**; orbit radius **1.2 u**; 2–4 blades; collider r=0.2 | Purple `(0.75, 0.35, 1)` |
| **Homing Missile** | `circle_01.png` scaled | Scale **(0.2, 0.28)**; collider r=0.14 | Orange |
| **Chain Lightning** | Arc line renderer between targets | Pool prefab `ChainLightningArc` | Blue `(0.55, 0.85, 1)` |
| **Muzzle flash** | Particle burst at fire point | Short-lived particles | Cyan burst |

#### Bullet / projectile size table

| Prefab | Sprite | Transform scale | Collider radius | Color | Speed |
|--------|--------|-----------------|-----------------|-------|-------|
| `Bullet` | `circle_01.png` | 0.15 | 0.12 | Cyan (0.2, 1, 1) | 14 u/s |
| `HomingMissile` | `circle_01.png` | (0.2, 0.28) | 0.14 | Orange tones | Homing |
| `EnemyProjectile` | `circle_01.png` | 0.2 | 0.12 | Red (1, 0.35, 0.35) | 3.5 u/s |
| `XpOrb` | Unity default circle | 0.25 | 0.2 | Green (0.2, 1, 0.55) | Magnet pickup |

**Bullet trail:** `TrailRenderer` — start width 0.08, end 0.01, 0.12s lifetime, cyan fade.

---

### 4.5 Pickups & VFX

#### XP Orb

| Property | Value |
|----------|-------|
| Scale | 0.25 |
| Approx visible diameter | **~0.05–0.08 world units** |
| Color | Bright green `(0.2, 1, 0.55)` |
| Behavior | Magnet toward player within pickup radius (base 1.5 u) |

#### Kill particle burst

| Variant | Particle color | Count | Size | Texture |
|---------|----------------|-------|------|---------|
| Normal kill | Cyan `(0.5, 0.95, 1)` | 8–12 | 0.25 | `spark_02.png` |
| Elite kill | Gold `(1, 0.75, 0.2)` | 18–24 | 0.45 | `star_03.png` |

---

## 5. Asset Source Catalog

| Category | Package / path | Notes |
|----------|----------------|-------|
| Characters | `Assets/Art/kenney_top-down-shooter/` | Survivor + Robot sprites |
| Particles | `Assets/Art/kenney_particle-pack/PNG (Transparent)/` | Bullets, bursts, shield |
| Joystick | `Assets/Joystick Pack/` | Fixed joystick prefab + sprites |
| UI icons | **None custom** — procedural circles + Unity built-in knob | Major redesign gap |
| Fonts | `LegacyRuntime.ttf` (built-in) | No brand typography |
| Post-processing | `Assets/Settings/NeonSurvivorBloomProfile.asset` | Neon glow on bright colors |

---

## 6. Z-Order / Layering (Gameplay)

```
Sorting order (low → high):
  0  — Player sprite
  1  — XP orbs
  2  — Enemies
  5  — Bullets, trails
  6  — Orbit blades
  8  — Kill particles
  20 — Damage numbers (TextMesh)
```

UI canvas renders in screen space above all world sprites.

---

## 7. Interaction & Safe Zones (Mobile)

```mermaid
graph TB
    subgraph top [Top Zone - HUD + Minimap]
        HUD[GameHud 200px strip]
        MM[Minimap 195px circle]
    end
    subgraph middle [Middle - Gameplay only]
        PLAY[Arena / combat]
    end
    subgraph bottom [Bottom Zone - Touch controls]
        WL[Weapon loadout ~80px tall]
        JOY[Joystick 256px]
        ABIL[Ability buttons 100px]
    end
```

| Zone | Approx height (1080×1920) | Content |
|------|---------------------------|---------|
| Top | ~200 px + minimap overlap | Stats, bars — avoid placing gameplay-critical info under minimap |
| Middle | ~1200 px | Combat readability priority |
| Bottom | ~350 px | Joystick + abilities + weapon row — keep clear of enemy spawn UI |

**Recommended minimum touch target:** 100 × 100 px (abilities already meet this; upgrade cards and buttons exceed it).

---

## 8. Current Visual Gaps (Useful for Redesign Briefs)

When prompting an LLM to redesign, these are the **weakest visual areas today**:

1. **No custom UI art** — flat colored rectangles, built-in font, placeholder upgrade icons
2. **Enemy variety is tint-only** — same robot silhouette for all types
3. **Weapon loadout uses generic circles** — color is the only differentiator
4. **Shield ability button is non-interactive** — UI exists but ability isn't player-triggered
5. **No main-menu illustration / character showcase** — text-only branding
6. **No in-run pause menu** — only level-up and game-over pause gameplay
7. **Subscribe / Revive buttons** — functional stubs without polished ad/IAP UI
8. **No cohesive design tokens file** — colors are magic numbers scattered in C# (candidates for a central theme ScriptableObject)

---

## 9. Redesign Prompt Template (Copy for LLMs)

Use this block when asking another model to propose a new UI:

```
Game: Neon Survivor — mobile portrait top-down auto-shooter.
Reference doc: UI_Summary.md

Constraints:
- Portrait 1080×1920, thumb reach (joystick bottom-left, abilities bottom-right)
- Screens: Main Menu, Settings, Arena HUD, Level-Up (3 cards), Game Over
- HUD must show: HP, XP, level, timer, kills, minimap, weapon loadout, dash button
- Aesthetic: neon sci-fi survivor, dark navy base, cyan accents, bloom-friendly brights
- Enemy differentiation: currently tint-only on shared robot sprite
- Keep touch targets ≥ 100px for action buttons

Deliver:
1. Revised color palette + typography pairing
2. Wireframes per screen (ASCII or described layout)
3. Icon style guide for weapons/upgrades
4. Enemy silhouette differentiation proposal (even if keeping Kenney base)
5. Asset size recommendations (world units + UI px)
```

---

## 10. Key Source Files (for engineers)

| Area | Primary scripts |
|------|-----------------|
| Main Menu | `Assets/Scripts/UI/MainMenuUI.cs` |
| Settings | `Assets/Scripts/UI/SettingsUI.cs` |
| HUD | `Assets/Scripts/Progression/GameHud.cs`, `Assets/Scripts/Core/ArenaBootstrap.cs` |
| Level Up | `Assets/Scripts/Progression/LevelUpUI.cs` |
| Game Over | `Assets/Scripts/UI/GameOverUI.cs` |
| Minimap | `Assets/Scripts/UI/MinimapUI.cs`, `MinimapGrid.cs`, `MinimapDot.cs` |
| Loadout | `Assets/Scripts/UI/WeaponLoadoutUI.cs` |
| Abilities | `Assets/Scripts/UI/AbilityHud.cs` |
| Screen FX | `Assets/Scripts/UI/ScreenFlash.cs` |
| Prefabs | `Assets/Prefabs/Player.prefab`, `*Enemy.prefab`, `Bullet.prefab` |
| Configs | `Assets/Config/*EnemyConfig.asset`, `Assets/Config/Upgrades/*.asset` |

---

*Generated from codebase analysis. Reflects implementation as of project snapshot — verify against source before production art handoff.*

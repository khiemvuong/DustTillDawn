# Dragon Nightmare - Visual Setup Diagram

## 📊 Component Structure

```
DragonNightmare_Boss (GameObject)
│
├── 🎬 Animator
│   └── Controller: NightmareCTRL
│       ├── Parameters:
│       │   ├── IsMoving (Bool)
│       │   ├── IsAttacking (Bool)
│       │   ├── Speed (Float)
│       │   ├── Death (Trigger)
│       │   ├── TakeDamage (Trigger)
│       │   └── UseSkill (Trigger)
│       └── States:
│           ├── Idle → Walk → Run
│           ├── Basic Attack / Claw / Horn
│           ├── Scream (Fire Breath)
│           ├── Get Hit / Defend
│           └── Die
│
├── 📜 DragonNightmare.cs
│   ├── Stats:
│   │   ├── HP: 500
│   │   ├── Speed: 3
│   │   ├── Damage: 30
│   │   └── Attack Range: 1.5
│   └── Abilities:
│       └── Fire Breath (25 dmg, 5 range, 5s CD)
│
├── ❤️ HealthSystem.cs
│   ├── Max Health: 500
│   └── Current Health: 500
│
├── ⚙️ Rigidbody2D
│   ├── Dynamic
│   ├── Gravity: 0 ← IMPORTANT!
│   └── Freeze Rotation Z ✓
│
├── 📦 Capsule Collider 2D (Solid)
│   └── Body collision
│
├── 📦 Capsule Collider 2D (Trigger)
│   └── Attack range detection
│
└── 🖼️ HealthBarCanvas (World Space)
    ├── Scale: 0.01
    ├── Position Y: 3
    └── 📊 HealthBarController
        ├── Background (Black)
        └── FillBar (Red → Yellow → Green)
```

---

## 🎮 Animation Flow

```
                    ┌─────────┐
                    │  Entry  │
                    └────┬────┘
                         │
                         ▼
    ┌─────────────── [ Idle ] ◄──────────────┐
    │                    ▲                    │
    │ IsMoving=true      │ IsMoving=false     │
    ▼                    │                    │
 [ Walk ] ──Speed>2──► [ Run ]               │
    │                    │                    │
    │                    │                    │
    │         IsAttacking=true                │
    └──────────────────┬─────────────────────┘
                       │
                       ▼
         ┌────────────────────────┐
         │   Attack Cycle         │
         ├────────────────────────┤
         │ Basic Attack           │
         │ Claw Attack            │
         │ Horn Attack            │
         └────────────────────────┘
                       │
         ┌─────────────┴─────────────┐
         │                           │
    UseSkill                    TakeDamage
         │                           │
         ▼                           ▼
    [ Scream ]                  [ Get Hit ]
    (Fire Breath)                    │
         │                           │
         └───────────┬───────────────┘
                     │
               Death Trigger
                     │
                     ▼
                  [ Die ]
                     │
                  Destroy
                  after 2s
```

---

## 🔥 Fire Breath Ability Visualization

```
        🐲 Dragon Nightmare
            \    |    /
             \   |   /
              \  |  /
               \ | /
                \|/
                 ⚡
               / | \
              /  |  \
             /   |   \
         🗼  🗼  🗼  🗼
        Tower Tower Tower

Range: 5 units (circle)
Damage: 25 per hit
Cooldown: 5 seconds
Targets: All towers in range
```

---

## 📍 Boss Movement Pattern

```
Spawn Point                                  Player Base
    🐲 ──────────────────────────────────────► 🏰
    │                                          │
    │   moveSpeed = 3                         │
    │   Rigidbody2D velocity                  │
    │                                          │
    │   ◄───── Attack Range (1.5) ────►       │
    │                                          │
    └──────────── Stop & Attack ──────────────┘
                  💥 30 damage
```

---

## 🎨 Health Bar Structure

```
         ┌────────────────────────────┐
         │   HealthBarCanvas          │  ← World Space
         │   Scale: 0.01              │
         │   Position Y: 3 (above)    │
         │                            │
         │   ┌──────────────────┐     │
         │   │   Background     │     │  ← Black
         │   │  ┌────────────┐  │     │
         │   │  │  FillBar   │  │     │  ← Red/Yellow/Green
         │   │  │ ██████████ │  │     │  ← Filled Horizontal
         │   │  └────────────┘  │     │
         │   └──────────────────┘     │
         └────────────────────────────┘
                    ▲
                    │
                Follows Boss
```

Health Bar Colors:

- 🟢 **Green**: 100% - 60% HP
- 🟡 **Yellow**: 60% - 30% HP
- 🔴 **Red**: 30% - 0% HP

---

## 🏷️ Tags & Layers Setup

```
GameObject: DragonNightmare_Boss
├── Tag: Enemy
└── Layer: Enemy (Layer 8)

GameObject: PlayerBase
├── Tag: PlayerBase ← Boss target này!
└── Layer: Default

Layer Collision Matrix:
┌────────────┬───────┬───────┬──────┐
│            │ Tower │ Hero  │ Enemy│
├────────────┼───────┼───────┼──────┤
│ Enemy      │   ✓   │   ✓   │  ✗   │
└────────────┴───────┴───────┴──────┘
```

---

## 🧪 Test Flow

```
1. Play Scene
   │
   ▼
2. Boss Spawns
   │
   ▼
3. FindGameObjectWithTag("PlayerBase")
   │
   ├─ Found? ──► Move towards base
   │              │
   │              ▼
   │          Distance check
   │              │
   │         ┌────┴────┐
   │         │         │
   │    > 1.5 units   ≤ 1.5 units
   │         │         │
   │    Keep moving   Stop & Attack
   │                   │
   │                   ▼
   │             Every 5 seconds
   │                   │
   │              Fire Breath!
   │                   │
   └─ Not found? ──► Stay idle (ERROR!)
```

---

## 💾 Prefab Structure (Final)

```
📁 Assets/_Project/Prefabs/Bosses/
   │
   └─ 🐲 DragonNightmare_Boss.prefab
       ├─ Model (from FourEvilDragonsHP)
       ├─ Scripts & Components (configured)
       ├─ Health Bar UI (World Space)
       └─ Ready to spawn!

Usage:
GameObject boss = Instantiate(
    dragonNightmarePrefab,
    spawnPosition,
    Quaternion.identity
);
```

---

## 🎯 Attack Range Visualization

```
        Attack Range (1.5)    Fire Breath Range (5)
              ╱───╲                  ╱────╲
           ╱         ╲            ╱          ╲
         ╱             ╲        ╱              ╲
       │                 │    │                  │
       │       🐲        │    │        🐲        │
       │    (Melee)      │    │   (Fire Breath)  │
         ╲             ╱        ╲              ╱
           ╲         ╱            ╲          ╱
              ╲───╱                  ╲────╱

Gizmos Colors:
- 🔴 Red: Attack Range (1.5)
- 🟡 Yellow: Fire Breath Range (5)
- 🟢 Green: Line to PlayerBase target
```

---

## ⚙️ Inspector Layout

```
╔══════════════════════════════════════╗
║  DragonNightmare_Boss (GameObject)   ║
╠══════════════════════════════════════╣
║  Tag: Enemy       Layer: Enemy       ║
╠══════════════════════════════════════╣
║  📍 Transform                         ║
║  ├─ Position: (0, 0, 0)              ║
║  ├─ Rotation: (0, 0, 0)              ║
║  └─ Scale: (1, 1, 1)                 ║
╠══════════════════════════════════════╣
║  🎬 Animator                          ║
║  └─ Controller: NightmareCTRL        ║
╠══════════════════════════════════════╣
║  📜 Dragon Nightmare (Script)        ║
║  ├─ Enemy Info                       ║
║  │  ├─ Enemy Name: Dragon Nightmare  ║
║  │  └─ Is Boss: ☑                   ║
║  ├─ Stats                            ║
║  │  ├─ Max Health: 500               ║
║  │  ├─ Move Speed: 3                 ║
║  │  ├─ Attack Damage: 30             ║
║  │  ├─ Attack Range: 1.5             ║
║  │  └─ Attack Rate: 1                ║
║  ├─ Rewards                          ║
║  │  ├─ Gold Reward: 100              ║
║  │  └─ Mana Reward: 50               ║
║  ├─ Nightmare Abilities              ║
║  │  ├─ Fire Breath Damage: 25        ║
║  │  ├─ Fire Breath Range: 5          ║
║  │  ├─ Fire Breath Cooldown: 5       ║
║  │  └─ Fire Breath Prefab: [VFX]     ║
║  └─ References                       ║
║     ├─ Animator: [Animator]          ║
║     └─ Rb: [Rigidbody2D]             ║
╠══════════════════════════════════════╣
║  ❤️ Health System                     ║
║  ├─ Max Health: 500                  ║
║  ├─ Current Health: 500              ║
║  ├─ Show Health Bar: ☑              ║
║  └─ Health Bar Transform: [Canvas]  ║
╠══════════════════════════════════════╣
║  ⚙️ Rigidbody 2D                     ║
║  ├─ Body Type: Dynamic               ║
║  ├─ Mass: 5                          ║
║  ├─ Gravity Scale: 0 ⚠️             ║
║  └─ Constraints:                     ║
║     └─ Freeze Rotation Z: ☑         ║
╠══════════════════════════════════════╣
║  📦 Capsule Collider 2D              ║
║  ├─ Is Trigger: ☐                   ║
║  └─ Size: (Auto)                     ║
╠══════════════════════════════════════╣
║  📦 Capsule Collider 2D              ║
║  ├─ Is Trigger: ☑                   ║
║  └─ Size: (2, 2)                     ║
╚══════════════════════════════════════╝
```

---

## 🎮 Test Controls (with DragonNightmareTest.cs)

```
┌──────────────────────────────────┐
│  Dragon Nightmare Test Controls  │
├──────────────────────────────────┤
│  Health: 100%                    │
│  Is Dead: False                  │
├──────────────────────────────────┤
│  SPACE - Damage (50)             │
│  H     - Heal to Full            │
│  K     - Instant Kill            │
│  F     - Force Fire Breath       │
│  I     - Show Info (Console)     │
└──────────────────────────────────┘
```

---

## 🎯 Success Criteria

✅ **Boss hoàn chỉnh khi:**

1. ✓ Spawn và di chuyển về PlayerBase
2. ✓ Dừng lại khi đến attack range (1.5)
3. ✓ Tấn công base mỗi giây (30 damage)
4. ✓ Fire Breath mỗi 5 giây (25 damage AoE)
5. ✓ Health bar cập nhật real-time
6. ✓ Get Hit animation khi bị damage
7. ✓ Die animation + destroy khi chết
8. ✓ Cho 50 mana + 100 gold reward

---

**Visual guides giúp bạn setup nhanh hơn!** 📊🐲

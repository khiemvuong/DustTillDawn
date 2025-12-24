# Dragon Boss Setup Guide

## Tổng quan 4 con Rồng Boss

Asset **FourEvilDragonsHP** bao gồm 4 con rồng boss với đặc điểm riêng:

### 1. **Dragon Nightmare** (Rồng Ác Mộng) 🔥

- **HP**: 500
- **Đặc điểm**: Tấn công nhanh, bay cao
- **Skill đặc biệt**: Fire Breath - Phun lửa AoE gây 25 damage trong phạm vi 5 units
- **Cooldown**: 5 giây
- **Phù hợp**: Boss đầu game hoặc mid-game
- **Tính cách**: Aggressive, tấn công liên tục

### 2. **Dragon Soul Eater** (Rồng Nuốt Linh Hồn) 💀

- **HP**: 600 (+ có hồi máu)
- **Đặc điểm**: Hút máu, tanky
- **Skill đặc biệt**: Life Drain - Hút 15 HP từ tất cả units trong tầm 4 units, hồi 50% cho bản thân
- **Passive**: Soul Resurrection - Hồi 50 HP khi sắp chết
- **Cooldown**: 7 giây
- **Phù hợp**: Boss khó giết, late-game
- **Tính cách**: Tanky sustain fighter

### 3. **Dragon Terror Bringer** (Rồng Mang Kinh Hoàng) ⚡

- **HP**: 700
- **Đặc điểm**: Gây slow, càng đánh càng mạnh
- **Skill đặc biệt**: Terror Wave - AoE 20 damage + slow 50% trong 3 giây (range 6 units)
- **Passive**: Rage - Mỗi lần bị đánh tăng 10% damage
- **Cooldown**: 8 giây
- **Phù hợp**: Boss control, disable towers
- **Tính cách**: Berserker style

### 4. **Dragon Usurper** (Rồng Cướp Đoạt) 👑

- **HP**: 800
- **Đặc điểm**: Triệu hồi minions, armor cao
- **Skill đặc biệt**:
  - Summon 3 minions mỗi 10 giây
  - Command Aura - Buff 20% damage cho minions trong 8 units
  - Armor 30% - Giảm damage nhận vào
- **Cooldown**: 10 giây
- **Phù hợp**: Final boss hoặc boss waves với nhiều enemies
- **Tính cách**: Commander/Summoner

---

## Setup từng Boss trong Unity

### **Bước 1: Tạo Prefab cho từng Boss**

#### A. Dragon Nightmare Setup

1. **Kéo Prefab vào Scene**:

   - Vào `Assets/FourEvilDragonsHP/Prefab/DragonNightmare/`
   - Kéo prefab vào Scene

2. **Add Components**:

   ```
   DragonNightmare (Root)
   ├── Add Component: DragonNightmare.cs
   ├── Add Component: HealthSystem
   ├── Add Component: Rigidbody2D
   │   ├── Body Type: Dynamic
   │   ├── Gravity Scale: 0
   │   └── Constraints: Freeze Rotation Z
   ├── Add Component: Capsule Collider 2D
   │   └── Is Trigger: false
   └── Layer: Enemy
   ```

3. **Configure DragonNightmare Script**:

   ```
   Dragon Nightmare (Script)
   ├── Enemy Info
   │   ├── Enemy Name: "Dragon Nightmare"
   │   └── Is Boss: ✓
   ├── Stats
   │   ├── Max Health: 500
   │   ├── Move Speed: 3
   │   ├── Attack Damage: 30
   │   ├── Attack Range: 1.5
   │   └── Attack Rate: 1
   ├── Rewards
   │   ├── Gold Reward: 100
   │   └── Mana Reward: 50
   ├── Nightmare Abilities
   │   ├── Fire Breath Damage: 25
   │   ├── Fire Breath Range: 5
   │   ├── Fire Breath Cooldown: 5
   │   └── Fire Breath Prefab: (Tạo VFX sau)
   └── References
       ├── Animator: (Auto-assign)
       └── Rigidbody2D: (Auto-assign)
   ```

4. **Setup Health System**:
   ```
   Health System
   ├── Max Health: 500
   ├── Current Health: 500
   ├── Show Health Bar: ✓
   └── Health Bar Transform: (Tạo Canvas sau)
   ```

#### B. Dragon Soul Eater Setup

Tương tự Dragon Nightmare nhưng:

- Add Component: `DragonSoulEater.cs`
- Layer: Enemy
- Configure stats theo script

```
Dragon Soul Eater (Script)
├── Max Health: 600
├── Move Speed: 2.5
├── Attack Damage: 25
├── Life Drain Amount: 15
├── Life Drain Range: 4
├── Life Drain Cooldown: 7
└── Soul Heal Amount: 50
```

#### C. Dragon Terror Bringer Setup

- Add Component: `DragonTerrorBringer.cs`
- Stats cao hơn, chậm hơn

```
Dragon Terror Bringer (Script)
├── Max Health: 700
├── Move Speed: 2
├── Attack Damage: 35
├── Terror Wave Damage: 20
├── Terror Wave Range: 6
├── Terror Wave Cooldown: 8
├── Slow Effect: 0.5 (50%)
├── Slow Duration: 3
└── Rage Multiplier: 0.1 (10%)
```

#### D. Dragon Usurper Setup

- Add Component: `DragonUsurper.cs`
- Cần minion prefab

```
Dragon Usurper (Script)
├── Max Health: 800
├── Move Speed: 1.5
├── Attack Damage: 40
├── Minion Prefab: (Tạo enemy nhỏ)
├── Minions Per Summon: 3
├── Summon Cooldown: 10
├── Armor Reduction: 0.3 (30%)
├── Command Aura Damage: 1.2 (20% buff)
└── Command Aura Range: 8
```

---

### **Bước 2: Tạo Health Bar cho Boss**

1. **Tạo Canvas con**:

   ```
   DragonNightmare
   └── Canvas (World Space)
       └── HealthBarUI
           ├── Background (Image - black)
           └── FillBar (Image - red)
   ```

2. **Configure Canvas**:

   ```
   Canvas
   ├── Render Mode: World Space
   ├── Width: 200
   ├── Height: 30
   ├── Scale: 0.01, 0.01, 0.01
   └── Position Y: +2 (trên đầu boss)
   ```

3. **Add HealthBarController**:
   - Attach `HealthBarController.cs` vào Canvas
   - Kéo FillBar vào Fill Image
   - Kéo HealthSystem vào Health System field

---

### **Bước 3: Setup Animations**

Mỗi boss cần animations:

- Idle
- Walk/Fly
- Attack
- TakeDamage
- Death

**Setup Animator**:

```
Create → Animator Controller → DragonNightmare_Controller
```

**Animation States**:

```
Animator
├── Idle (default)
├── Walk
│   └── Transition: IsMoving == true
├── Attack
│   └── Transition: IsAttacking == true
└── Death
    └── Trigger: Death
```

**Parameters**:

- Bool: IsMoving
- Bool: IsAttacking
- Trigger: Death

---

### **Bước 4: Tạo Wave System với Bosses**

Update `WaveManager.cs` để spawn bosses:

```csharp
[System.Serializable]
public class Wave
{
    public string waveName;
    public GameObject[] enemyPrefabs; // Array of enemies
    public int[] enemyCount; // Số lượng mỗi loại
    public float spawnInterval = 2f;
    public bool isBossWave = false;
    public GameObject bossPrefab; // Boss prefab
}
```

**Ví dụ Wave Configuration**:

- Wave 5: Dragon Nightmare Boss
- Wave 10: Dragon Soul Eater Boss
- Wave 15: Dragon Terror Bringer Boss
- Wave 20: Dragon Usurper Final Boss (+ minions)

---

## Testing Checklist

### Test từng Boss:

- [ ] **Dragon Nightmare**

  - [ ] Di chuyển về base đúng
  - [ ] Fire Breath skill hoạt động (5s cooldown)
  - [ ] Fire Breath gây damage cho towers trong tầm 5 units
  - [ ] Health bar hiển thị đúng
  - [ ] Chết khi hết HP, cho mana reward

- [ ] **Dragon Soul Eater**

  - [ ] Life Drain hút máu từ towers (7s cooldown)
  - [ ] Boss hồi máu 50% damage dealt
  - [ ] Soul Resurrection kích hoạt khi sắp chết
  - [ ] Tanky hơn các boss khác

- [ ] **Dragon Terror Bringer**

  - [ ] Terror Wave gây damage + slow (8s cooldown)
  - [ ] Rage system: damage tăng dần khi bị đánh
  - [ ] Slow effect áp dụng đúng

- [ ] **Dragon Usurper**
  - [ ] Summon 3 minions mỗi 10s
  - [ ] Minions spawn đúng vị trí
  - [ ] Command Aura buff minions
  - [ ] Armor giảm 30% damage
  - [ ] Khó giết nhất

---

## Kết hợp với Game của bạn

### 1. **Tag và Layer Setup**

Thêm vào Tags & Layers:

```
Tags:
- Enemy
- Boss
- PlayerBase

Layers:
- Enemy (Layer 8)
- Tower (Layer 9)
- Hero (Layer 10)
```

### 2. **PlayerBase Setup**

Tạo object để bosses tấn công:

```
PlayerBase
├── Tag: PlayerBase
├── Position: (cuối map)
└── Collider 2D (để detect khi boss đến)
```

### 3. **Spawn Points**

Tạo spawn points cho bosses:

```
BossSpawnPoint
├── Position: (đầu map)
└── Gizmo để visualize
```

### 4. **Integration với GameLoop**

Bosses đã tích hợp với `GameLoop.cs`:

- `DamageBase()` - Gây damage cho base
- `AddMana()` - Cho mana khi chết

---

## Tips & Best Practices

### Balancing:

1. **Early game**: Nightmare (500 HP)
2. **Mid game**: Soul Eater (600 HP) hoặc Terror Bringer (700 HP)
3. **Late game**: Usurper (800 HP)

### Difficulty scaling:

- Wave 5-10: 1 boss
- Wave 15-20: Boss + normal enemies
- Wave 20+: Multiple bosses hoặc buffed boss

### Boss rewards:

- Nightmare: 100 gold, 50 mana
- Soul Eater: 120 gold, 60 mana
- Terror Bringer: 150 gold, 70 mana
- Usurper: 200 gold, 100 mana

---

## Next Steps

1. ✅ Scripts đã tạo xong
2. ⬜ Setup prefabs trong Unity
3. ⬜ Tạo animations
4. ⬜ Tạo VFX cho skills
5. ⬜ Setup wave manager
6. ⬜ Test từng boss
7. ⬜ Balance stats

---

## Troubleshooting

**Boss không di chuyển?**

- Check Rigidbody2D có đúng settings không
- Check target base có tag "PlayerBase" không

**Skill không hoạt động?**

- Check cooldown timer
- Check layer mask cho targets
- Debug.Log để xem skill có trigger không

**Boss chết quá nhanh/chậm?**

- Adjust Max Health
- Adjust Armor Reduction (Usurper)
- Check tower damage

**Animation không chạy?**

- Check Animator Controller có assign không
- Check animation parameters đúng tên không

---

## Conclusion

Bạn đã có system hoàn chỉnh cho 4 dragon bosses! Mỗi boss có mechanics độc đáo:

- 🔥 **Nightmare**: Burst damage dealer
- 💀 **Soul Eater**: Sustain tank
- ⚡ **Terror Bringer**: Control/debuffer
- 👑 **Usurper**: Summoner/commander

Giờ bạn có thể:

1. Setup prefabs trong Unity
2. Tích hợp vào Wave Manager
3. Test và balance
4. Add VFX/SFX cho mỗi boss

Good luck với Tower Defense game! 🎮

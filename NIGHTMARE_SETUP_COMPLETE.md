# Dragon Nightmare - Setup Guide Chi Tiết

## 📋 Checklist Tổng Quan

- [ ] **Bước 1**: Tạo Prefab từ model có sẵn
- [ ] **Bước 2**: Setup Animator Controller
- [ ] **Bước 3**: Add Components (Script, Health, Physics)
- [ ] **Bước 4**: Configure DragonNightmare Script
- [ ] **Bước 5**: Tạo Health Bar UI
- [ ] **Bước 6**: Setup Layer và Tag
- [ ] **Bước 7**: Tạo Fire Breath Effect
- [ ] **Bước 8**: Test và Debug

---

## 🎯 Bước 1: Tạo Boss Prefab

### 1.1. Kéo Model vào Scene

1. Mở Scene của bạn (test scene hoặc game scene)
2. Navigate: `Assets/FourEvilDragonsHP/Prefab/DragonNightmare/`
3. Bạn có 4 color variants:

   - **Albino** (trắng) - Recommended cho boss
   - Blue (xanh)
   - DarkBlue (xanh đậm)
   - Green (xanh lá)

4. **Kéo `Albino` prefab** vào Scene
5. Đặt tên GameObject: `DragonNightmare_Boss`

### 1.2. Vị Trí Ban Đầu

```
Transform:
├── Position: (0, 0, 0) hoặc spawn point của bạn
├── Rotation: (0, 0, 0)
└── Scale: (1, 1, 1) - Có thể scale to hơn nếu muốn boss lớn
```

**Tip**: Scale 1.5-2.0 để boss trông imposing hơn!

---

## 🎬 Bước 2: Setup Animator Controller

### 2.1. Animator đã có sẵn

Bạn đã có **NightmareCTRL** Animator Controller với các states:

- Entry → Idle
- Walk, Run, Walk Left, Walk Right, Walk Back
- Basic Attack, Claw Attack, Horn Attack
- Get Hit, Defend
- Die, Sleep, Jump, Scream

### 2.2. Configure Animator Component

1. Select `DragonNightmare_Boss` trong Scene
2. Trong Inspector, tìm **Animator** component (đã có sẵn)
3. Check settings:

```
Animator:
├── Controller: NightmareCTRL
├── Avatar: (auto-assigned)
├── Apply Root Motion: ✓ (bật nếu muốn animation di chuyển object)
├── Update Mode: Normal
└── Culling Mode: Always Animate
```

### 2.3. Setup Animation Parameters

Mở **NightmareCTRL** (double-click):

1. Chọn tab **Parameters** (bên trái)
2. Click **+** để add parameters:

```
Parameters cần có:
├── IsMoving (Bool) - Khi rồng đang di chuyển
├── IsAttacking (Bool) - Khi rồng đang tấn công
├── Speed (Float) - Tốc độ di chuyển (0-3)
├── AttackType (Int) - Loại attack (0=Basic, 1=Claw, 2=Horn)
├── TakeDamage (Trigger) - Khi bị đánh
├── Death (Trigger) - Khi chết
└── UseSkill (Trigger) - Fire Breath skill
```

**Cách tạo Parameter**:

- Click **+** → Chọn type (Bool/Float/Int/Trigger)
- Đặt tên chính xác như trên
- Set default values: Bool = false, Float = 0, Int = 0

### 2.4. Setup Animation Transitions

#### Idle → Walk Transition

```
Conditions:
- IsMoving == true
- Speed > 0.1

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.2s
```

#### Walk → Idle Transition

```
Conditions:
- IsMoving == false
- Speed < 0.1

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.2s
```

#### Any State → Basic Attack

```
Conditions:
- IsAttacking == true
- AttackType == 0

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.1s
```

#### Any State → Get Hit

```
Conditions:
- TakeDamage (Trigger)

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.05s
- Can Transition To Self: ✓
```

#### Any State → Die

```
Conditions:
- Death (Trigger)

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.2s
- Priority: 0 (highest)
```

#### Any State → Scream (Fire Breath)

```
Conditions:
- UseSkill (Trigger)

Settings:
- Has Exit Time: ✗
- Transition Duration: 0.15s
```

**Pro Tip**: Use **Any State** cho các actions quan trọng như Death, TakeDamage để chúng có thể trigger từ bất kỳ state nào.

---

## 🔧 Bước 3: Add Components

### 3.1. Add DragonNightmare Script

1. Select `DragonNightmare_Boss`
2. Click **Add Component** → Search "Dragon"
3. Select **DragonNightmare**

Hoặc:

- Drag script từ `Assets/_Project/Scripts/Enemies/DragonNightmare.cs` vào Inspector

### 3.2. Add HealthSystem Component

1. Click **Add Component**
2. Search: "Health"
3. Select **HealthSystem**

### 3.3. Add Rigidbody2D

1. Click **Add Component** → **Physics 2D** → **Rigidbody 2D**

```
Rigidbody 2D Settings:
├── Body Type: Dynamic
├── Material: None
├── Simulated: ✓
├── Use Auto Mass: ✗
├── Mass: 5.0 (boss nặng hơn)
├── Linear Drag: 1
├── Angular Drag: 1
├── Gravity Scale: 0 (rồng bay nên ko bị trọng lực)
├── Collision Detection: Continuous
└── Constraints:
    └── Freeze Rotation Z: ✓ (quan trọng!)
```

### 3.4. Add Collider

1. Click **Add Component** → **Physics 2D** → **Capsule Collider 2D**

```
Capsule Collider 2D:
├── Is Trigger: ✗ (solid collision)
├── Used By Effector: ✗
├── Offset: (0, 0) - Adjust to fit model
├── Size: Auto (hoặc adjust manually)
└── Direction: Vertical
```

**Adjustment Tip**:

- Click **Edit Collider** trong Scene view
- Kéo handles để fit collider với model
- Collider nên bao phủ body nhưng không quá lớn

### 3.5. Add Box Collider 2D (Trigger - cho damage detection)

1. Click **Add Component** → **Capsule Collider 2D** (thêm collider thứ 2)
2. Settings:

```
Capsule Collider 2D #2:
├── Is Trigger: ✓ (để detect towers/heroes)
├── Offset: (0.5, 0) - Phía trước rồng
├── Size: (2, 2) - Attack range
└── Tag: Enemy
```

---

## ⚙️ Bước 4: Configure DragonNightmare Script

Select `DragonNightmare_Boss` → Xem **Inspector**

### 4.1. Enemy Info

```
Enemy Name: "Dragon Nightmare"
Is Boss: ✓
```

### 4.2. Stats

```
Max Health: 500
Current Health: 500 (auto-fill)
Move Speed: 3
Attack Damage: 30
Attack Range: 1.5
Attack Rate: 1 (1 attack/second)
```

### 4.3. Rewards

```
Gold Reward: 100
Mana Reward: 50
```

### 4.4. References

```
Animator: Kéo Animator component vào (hoặc auto-assign)
Rigidbody2D: Kéo Rigidbody2D vào (hoặc auto-assign)
```

### 4.5. Nightmare Abilities

```
Fire Breath Damage: 25
Fire Breath Range: 5
Fire Breath Cooldown: 5
Fire Breath Prefab: (Tạo ở bước 7)
```

**Screenshot của config này:**

```
DragonNightmare (Script)
├─ Enemy Info
│  ├─ Enemy Name: Dragon Nightmare
│  └─ Is Boss: [✓]
├─ Stats
│  ├─ Max Health: 500
│  ├─ Current Health: 500
│  ├─ Move Speed: 3
│  ├─ Attack Damage: 30
│  ├─ Attack Range: 1.5
│  └─ Attack Rate: 1
├─ Rewards
│  ├─ Gold Reward: 100
│  └─ Mana Reward: 50
├─ Nightmare Abilities
│  ├─ Fire Breath Damage: 25
│  ├─ Fire Breath Range: 5
│  ├─ Fire Breath Cooldown: 5
│  └─ Fire Breath Prefab: [None]
└─ References
   ├─ Animator: [Animator]
   └─ Rb: [Rigidbody2D]
```

---

## 🎨 Bước 5: Tạo Health Bar UI

### 5.1. Tạo Canvas con

1. Right-click `DragonNightmare_Boss` → **UI** → **Canvas**
2. Rename: `HealthBarCanvas`

### 5.2. Configure Canvas

Select `HealthBarCanvas`:

```
Canvas:
├── Render Mode: World Space ← Quan trọng!
├── Sort Order: 10
└── Additional Shader Channels: Everything (if needed)

Rect Transform:
├── Pos X: 0
├── Pos Y: 3 (trên đầu rồng)
├── Pos Z: 0
├── Width: 200
├── Height: 30
├── Scale: 0.01, 0.01, 0.01 ← Quan trọng để nhỏ lại!
```

### 5.3. Tạo Background

1. Right-click `HealthBarCanvas` → **UI** → **Image**
2. Rename: `Background`

```
Background (Image):
├── Color: Black (0, 0, 0, 200)
├── Rect Transform:
│   ├── Anchor: Stretch/Stretch
│   ├── Left: 0, Right: 0
│   ├── Top: 0, Bottom: 0
│   └── Scale: 1, 1, 1
```

### 5.4. Tạo Fill Bar

1. Right-click `Background` → **UI** → **Image**
2. Rename: `FillBar`

```
FillBar (Image):
├── Color: Red (255, 0, 0, 255)
├── Image Type: Filled
├── Fill Method: Horizontal
├── Fill Origin: Left
├── Fill Amount: 1 (full)
├── Rect Transform:
│   ├── Anchor: Stretch/Stretch
│   ├── Left: 2, Right: 2
│   ├── Top: 2, Bottom: 2
│   └── Scale: 1, 1, 1
```

### 5.5. Add HealthBarController

1. Select `HealthBarCanvas`
2. **Add Component** → **HealthBarController**

```
HealthBarController:
├── Fill Image: Kéo FillBar vào
├── Health System: Kéo HealthSystem của boss vào
├── Colors:
│   ├── Full Health Color: Green (0, 255, 0)
│   ├── Mid Health Color: Yellow (255, 255, 0)
│   └── Low Health Color: Red (255, 0, 0)
├── Thresholds:
│   ├── Mid Health Threshold: 0.6
│   └── Low Health Threshold: 0.3
└── Settings:
    ├── Hide When Full: ✗ (luôn show cho boss)
    └── Always Face Camera: ✓
```

### 5.6. Canvas Structure Final

```
DragonNightmare_Boss
└── HealthBarCanvas (Canvas - World Space)
    └── Background (Image - Black)
        └── FillBar (Image - Red, Filled)
```

---

## 🏷️ Bước 6: Setup Layer và Tag

### 6.1. Set Layer

1. Select `DragonNightmare_Boss`
2. Top of Inspector → **Layer** dropdown
3. Chọn **Enemy** (nếu chưa có, tạo mới)

**Tạo Enemy Layer**:

- Edit → Project Settings → Tags and Layers
- Layers → Tìm slot trống (vd: Layer 8)
- Đặt tên: `Enemy`

### 6.2. Set Tag

1. Select `DragonNightmare_Boss`
2. **Tag** dropdown → **Enemy**

Nếu chưa có tag Enemy:

- Tags dropdown → **Add Tag...**
- Click **+** → Đặt tên: `Enemy`
- Quay lại GameObject → Set tag

### 6.3. Layer Collision Matrix

**Quan trọng** - Setup collision giữa layers:

1. Edit → Project Settings → Physics 2D
2. Scroll xuống **Layer Collision Matrix**
3. Check các ô:
   - ✓ Enemy vs Tower (boss va chạm với tower)
   - ✓ Enemy vs Hero (boss va chạm với hero)
   - ✗ Enemy vs Enemy (boss không va chạm với enemy khác)
   - ✓ Enemy vs Default (va chạm với ground, walls)

---

## 🔥 Bước 7: Tạo Fire Breath Effect (VFX)

### 7.1. Tạo Simple Particle System (Tạm thời)

1. GameObject → **Effects** → **Particle System**
2. Rename: `FireBreathVFX`
3. Settings:

```
Particle System:
├── Duration: 1
├── Looping: ✗
├── Start Lifetime: 0.5
├── Start Speed: 5
├── Start Size: 1
├── Start Color: Orange/Red gradient
├── Gravity Modifier: 0
├── Simulation Space: World
└── Max Particles: 50

Emission:
├── Rate over Time: 50

Shape:
├── Shape: Cone
├── Angle: 30
├── Radius: 0.5

Color over Lifetime:
├── Alpha: 1 → 0 (fade out)

Size over Lifetime:
├── Size: 1 → 0.2
```

### 7.2. Tạo Prefab

1. Drag `FireBreathVFX` từ Hierarchy vào `Assets/_Project/Prefabs/VFX/`
2. Tạo prefab: `FireBreathVFX.prefab`
3. Delete `FireBreathVFX` từ Scene

### 7.3. Assign vào Script

1. Select `DragonNightmare_Boss`
2. Tìm **Fire Breath Prefab** field
3. Kéo `FireBreathVFX.prefab` vào

---

## 🎮 Bước 8: Setup PlayerBase Target

Boss cần target để tấn công!

### 8.1. Tạo PlayerBase GameObject

1. GameObject → **Create Empty**
2. Rename: `PlayerBase`
3. Position: Cuối map (nơi bạn muốn protect)

```
PlayerBase:
├── Tag: PlayerBase ← Tạo tag mới!
├── Position: (-10, 0, 0) - Hoặc vị trí của bạn
└── Add Sprite Renderer (optional - để nhìn thấy)
```

### 8.2. Add BoxCollider2D (để boss detect)

```
Box Collider 2D:
├── Is Trigger: ✗
├── Size: (2, 2)
```

---

## 🧪 Bước 9: Test Boss

### 9.1. Tạo Test Scene

1. Tạo scene mới: `TestDragonNightmare`
2. Add `DragonNightmare_Boss` prefab
3. Add `PlayerBase`
4. Add Camera

### 9.2. Test Movement

1. Play scene
2. **Expected**: Boss di chuyển về phía PlayerBase
3. Check Console logs:
   - "Dragon Nightmare attacked base for 30 damage!"

### 9.3. Test Fire Breath

Wait 5 giây → Boss sẽ dùng Fire Breath skill

**Expected logs**:

```
Dragon Nightmare uses Fire Breath!
Fire Breath hit TowerName for 25 damage!
```

### 9.4. Test Take Damage

Tạo test button hoặc script:

```csharp
// Test script
void Update() {
    if (Input.GetKeyDown(KeyCode.Space)) {
        boss.TakeDamage(50);
    }
}
```

**Expected**:

- Health bar giảm
- Boss chạy Get Hit animation
- Console: "Dragon Nightmare took 50 damage..."

### 9.5. Test Death

Damage boss cho đến khi HP = 0

**Expected**:

- Die animation chạy
- Console: "Dragon Nightmare died!"
- Reward mana: 50
- Boss destroy sau 2 giây

---

## ✅ Checklist Hoàn Thành

- [ ] Boss model trong scene
- [ ] Animator Controller assigned với đủ parameters
- [ ] DragonNightmare script attached và configured
- [ ] HealthSystem component setup
- [ ] Rigidbody2D configured (Gravity = 0, Freeze Rotation Z)
- [ ] Colliders setup (1 solid + 1 trigger)
- [ ] Health Bar UI hiển thị đúng
- [ ] Layer = Enemy, Tag = Enemy
- [ ] Fire Breath VFX prefab created và assigned
- [ ] PlayerBase target tạo với Tag = PlayerBase
- [ ] Test movement ✓
- [ ] Test Fire Breath skill ✓
- [ ] Test take damage ✓
- [ ] Test death ✓

---

## 🐛 Troubleshooting

### Boss không di chuyển?

**Fix**:

- Check Rigidbody2D Body Type = Dynamic
- Check Gravity Scale = 0
- Check PlayerBase có tag "PlayerBase"
- Check script enabled

### Fire Breath không hoạt động?

**Fix**:

- Check cooldown (wait 5 seconds)
- Check layer mask trong code (Layer "Tower")
- Check Fire Breath Prefab assigned
- Check Console logs

### Health Bar không hiển thị?

**Fix**:

- Canvas Render Mode = World Space
- Canvas Scale = 0.01, 0.01, 0.01
- HealthBarController có references đầy đủ
- Canvas Position Y > 0 (trên đầu boss)

### Animation không chạy?

**Fix**:

- Check Animator Controller assigned
- Check Parameters tạo đúng tên
- Check Transitions có Conditions
- Check Has Exit Time settings

### Boss bay lên trời hoặc rơi xuống?

**Fix**:

- Rigidbody2D Gravity Scale = 0
- Constraints Freeze Position Z = ✓

---

## 🎯 Kết Quả Mong Đợi

Sau khi setup xong:

1. **Boss spawn** và di chuyển về PlayerBase
2. **Attack base** khi đến gần (1.5 units)
3. **Fire Breath** mỗi 5 giây, gây 25 damage AoE
4. **Health bar** hiển thị và đổi màu theo HP
5. **Animations** chạy mượt mà:
   - Walk khi di chuyển
   - Attack khi đánh base
   - Scream khi Fire Breath
   - Get Hit khi bị damage
   - Die khi hết HP
6. **Reward** 50 mana + 100 gold khi chết

---

## 📸 Visual Checklist

**Inspector phải có các components này (theo thứ tự)**:

```
DragonNightmare_Boss
├── Transform
├── Animator ← NightmareCTRL
├── DragonNightmare (Script) ← Configured
├── HealthSystem ← Max Health 500
├── Rigidbody2D ← Dynamic, Gravity 0
├── Capsule Collider 2D ← Solid
├── Capsule Collider 2D ← Trigger (attack range)
└── [Child] HealthBarCanvas
    └── HealthBarController
```

---

## 🚀 Next Steps

1. Save prefab: Drag `DragonNightmare_Boss` vào `Assets/_Project/Prefabs/Bosses/`
2. Test trong game scene thật
3. Adjust stats nếu quá mạnh/yếu
4. Add sound effects
5. Polish VFX
6. Setup 3 boss còn lại (Soul Eater, Terror Bringer, Usurper)

---

**Chúc bạn setup thành công! 🐲🔥**

Nếu gặp lỗi, check lại từng bước theo checklist ở trên.

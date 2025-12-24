# 🐲 Dragon Nightmare - Quick Setup Checklist

## ⚡ Thiết lập nhanh 15 phút

### 1️⃣ Kéo Prefab vào Scene (1 phút)

- [ ] Vào `FourEvilDragonsHP/Prefab/DragonNightmare/`
- [ ] Kéo **Albino** vào Scene
- [ ] Đổi tên: `DragonNightmare_Boss`

### 2️⃣ Add Scripts & Components (3 phút)

- [ ] Add Component: **DragonNightmare.cs**
- [ ] Add Component: **HealthSystem**
- [ ] Add Component: **Rigidbody2D**
  - Body Type: Dynamic
  - Gravity Scale: **0**
  - Freeze Rotation Z: **✓**
- [ ] Add Component: **Capsule Collider 2D** x2
  - #1: Is Trigger = ✗ (solid)
  - #2: Is Trigger = ✓ (attack range)

### 3️⃣ Set Layer & Tag (1 phút)

- [ ] Layer: **Enemy**
- [ ] Tag: **Enemy**

### 4️⃣ Configure DragonNightmare Script (2 phút)

```
Stats:
├── Max Health: 500
├── Move Speed: 3
├── Attack Damage: 30
├── Attack Range: 1.5
└── Attack Rate: 1

Abilities:
├── Fire Breath Damage: 25
├── Fire Breath Range: 5
└── Fire Breath Cooldown: 5
```

### 5️⃣ Setup Animator (2 phút)

- [ ] Animator Controller: **NightmareCTRL** (đã có)
- [ ] Add Parameters:
  - **IsMoving** (Bool)
  - **IsAttacking** (Bool)
  - **Speed** (Float)
  - **Death** (Trigger)
  - **TakeDamage** (Trigger)
  - **UseSkill** (Trigger)

### 6️⃣ Tạo Health Bar (3 phút)

- [ ] Right-click boss → UI → **Canvas**
  - Render Mode: **World Space**
  - Position Y: **3**
  - Scale: **0.01, 0.01, 0.01**
- [ ] Add child: **Image** (Background - màu đen)
- [ ] Add child của Background: **Image** (FillBar - màu đỏ)
  - Image Type: **Filled**
  - Fill Method: **Horizontal**
- [ ] Add **HealthBarController** vào Canvas
  - Fill Image: FillBar
  - Health System: Boss's HealthSystem

### 7️⃣ Tạo PlayerBase (1 phút)

- [ ] Create Empty: **PlayerBase**
- [ ] Tag: **PlayerBase** (tạo mới nếu chưa có)
- [ ] Position: Cuối map

### 8️⃣ Test (2 phút)

- [ ] Play Scene
- [ ] Boss di chuyển về PlayerBase? ✓
- [ ] Thêm **DragonNightmareTest.cs** để test
- [ ] Press **SPACE** để damage
- [ ] Press **H** để heal
- [ ] Press **K** để kill

---

## 🎯 Quick Config Values

Copy-paste values này:

**Rigidbody2D:**

```
Body Type: Dynamic
Gravity Scale: 0
Linear Drag: 1
Angular Drag: 1
Freeze Rotation Z: ✓
```

**DragonNightmare:**

```
Max Health: 500
Move Speed: 3
Attack Damage: 30
Attack Range: 1.5
Fire Breath Damage: 25
Fire Breath Range: 5
Gold Reward: 100
Mana Reward: 50
```

**Canvas:**

```
Render Mode: World Space
Position: (0, 3, 0)
Scale: (0.01, 0.01, 0.01)
Width: 200
Height: 30
```

---

## 🐛 Common Issues

| Issue                 | Fix                       |
| --------------------- | ------------------------- |
| Boss không di chuyển  | Check Gravity Scale = 0   |
| Boss xoay tròn        | Freeze Rotation Z ✓       |
| Health bar không thấy | Canvas Scale = 0.01       |
| Boss không tấn công   | Check PlayerBase tag      |
| Animation không chạy  | Check Animator parameters |

---

## 🔥 Animation States cần có

Trong **NightmareCTRL**:

- ✅ Idle → Walk (IsMoving = true)
- ✅ Walk → Idle (IsMoving = false)
- ✅ Any State → Basic Attack (IsAttacking)
- ✅ Any State → Scream/Fire Breath (UseSkill)
- ✅ Any State → Get Hit (TakeDamage)
- ✅ Any State → Die (Death)

---

## ✅ Final Check

Boss hoàn chỉnh phải có:

- ✓ Di chuyển về PlayerBase
- ✓ Attack base khi đến gần
- ✓ Fire Breath mỗi 5 giây
- ✓ Health bar đổi màu
- ✓ Animations hoạt động
- ✓ Cho reward khi chết

---

**Thời gian: ~15 phút**  
**Đọc guide chi tiết:** [NIGHTMARE_SETUP_COMPLETE.md](NIGHTMARE_SETUP_COMPLETE.md)

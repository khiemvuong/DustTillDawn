# Quick Start - Tower Setup

## Checklist nhanh để tạo 1 tower hoàn chỉnh

### ✅ Phần 1: Prefab Tower (10 phút)

1. **Tạo GameObject:**

   - Hierarchy → Create Empty → Đặt tên "CaitlynTower"

2. **Add Sprite:**

   - Add Component → Sprite Renderer
   - Chọn sprite Caitlyn của bạn

3. **Add Collider:**

   - Add Component → Circle Collider 2D
   - ✓ Is Trigger

4. **Add Scripts:**

   - Add Component → CaitlynTower (hoặc NPCBase script khác)
   - Add Component → Health System

5. **Tạo Fire Point:**
   - Right-click CaitlynTower → Create Empty → "FirePoint"
   - Đặt position (0.5, 0, 0) - điểm bắn đạn

---

### ✅ Phần 2: Health Bar (5 phút)

1. **Tạo Canvas:**

   - Right-click CaitlynTower → UI → Canvas
   - Render Mode: World Space
   - Width: 100, Height: 20
   - Position: (0, 1, 0)
   - Scale: (0.01, 0.01, 0.01)

2. **Tạo Background:**

   - Right-click Canvas → UI → Image → "Background"
   - Color: Dark red/black
   - Anchors: Stretch

3. **Tạo Fill Bar:**

   - Right-click Background → UI → Image → "FillBar"
   - Color: Green
   - Image Type: Filled
   - Fill Method: Horizontal
   - Fill Amount: 1

4. **Add Controller:**
   - Add Component → HealthBarController vào CaitlynTower
   - Kéo FillBar và HealthSystem vào các field

---

### ✅ Phần 3: Projectile (5 phút)

1. **Tạo Bullet:**

   - Hierarchy → 2D Object → Sprite → "CaitlynBullet"
   - Chọn sprite đạn

2. **Add Components:**

   - Rigidbody2D (Gravity Scale: 0)
   - Circle Collider 2D (Is Trigger: ✓)
   - Projectile script

3. **Tạo Prefab:**

   - Kéo vào `_Project/Prefabs/Projectiles/`
   - Delete khỏi Hierarchy

4. **Link vào Tower:**
   - Mở CaitlynTower prefab
   - Kéo CaitlynBullet prefab vào field "Projectile Prefab"
   - Kéo FirePoint vào field "Fire Point"

---

### ✅ Phần 4: UI Shop Button (5 phút)

1. **Trong TowerShopPanel:**

   - Duplicate button có sẵn hoặc:
   - Right-click Panel → UI → Button → "CaitlynButton"

2. **Cấu trúc button:**

   ```
   CaitlynButton
   ├── Icon (Image) - Sprite Caitlyn
   ├── CostText (Text) - "150"
   └── NameText (Text) - "Caitlyn"
   ```

3. **Setup TowerShopManager:**
   - Select TowerShopPanel
   - Tower Buttons → Add element
   - Cấu hình:
     - Tower Name: "Caitlyn"
     - Tower Prefab: Kéo CaitlynTower prefab
     - Cost: 150
     - Button: Kéo CaitlynButton
     - Cost Text: Kéo CostText
     - Icon Image: Kéo Icon

---

### ✅ Phần 5: Finalize & Test (5 phút)

1. **Tạo Tower Prefab:**

   - Kéo CaitlynTower từ Hierarchy vào `_Project/Prefabs/NPCs/`
   - Delete khỏi Hierarchy

2. **Setup Layers:**

   - CaitlynTower → Layer: Tower
   - CaitlynBullet → Layer: Projectile
   - (Enemy prefabs → Layer: Enemy)

3. **Test trong Scene:**
   - Click button Caitlyn
   - Preview tower màu xanh/đỏ
   - Click đặt tower
   - Kiểm tra HP bar hiển thị

---

## Troubleshooting nhanh

| Vấn đề                  | Giải pháp                                         |
| ----------------------- | ------------------------------------------------- |
| Button không click được | Check có EventSystem trong scene                  |
| Tower không bắn         | Check Target Layers và enemy có đúng layer        |
| Preview không hiện      | Check InputSystemHandler có reference shopManager |
| Đạn không bay           | Check Projectile có Rigidbody2D                   |
| HP bar không update     | Check HealthBarController có reference đúng       |

---

## Files cần thiết

✅ Scripts đã có:

- `NPCBase.cs` - Base class tower
- `CaitlynTower.cs` - Logic Caitlyn
- `HealthSystem.cs` - HP management
- `HealthBarController.cs` - UI health bar
- `Projectile.cs` - Bullet logic
- `TowerShopManager.cs` - UI shop
- `InputSystemHandler.cs` - Placement system
- `GridManager.cs` - Grid system
- `GameLoop.cs` - Mana management

---

## Scene Setup (Lần đầu)

Nếu bạn setup scene mới, cần có:

1. **Empty GameObjects với scripts:**

   - GridManager
   - GameLoop
   - InputSystemHandler (reference TowerShopPanel)

2. **UI Canvas với:**

   - TowerShopPanel (có TowerShopManager)
   - EventSystem (tự động tạo)

3. **Camera:**
   - Main Camera
   - Tag: MainCamera

---

## Workflow khi thêm tower mới

1. ✅ Duplicate prefab Caitlyn
2. ✅ Đổi sprite
3. ✅ Đổi stats (damage, range, cost...)
4. ✅ Duplicate button trong UI
5. ✅ Thêm vào TowerShopManager array
6. ✅ Test!

**Thời gian:** ~5 phút/tower sau khi setup xong tower đầu tiên.

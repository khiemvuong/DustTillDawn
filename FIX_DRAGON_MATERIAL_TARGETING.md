# 🔧 Fix Dragon Nightmare - Material & Hero Targeting

## ✅ Đã Fix

### 1. **Hero Targeting System** 🎯

Boss giờ sẽ:

- ✅ Tìm và đuổi theo **Hero** trong phạm vi 8 units
- ✅ Ưu tiên tấn công Hero nếu có
- ✅ Nếu không có Hero → đi về PlayerBase
- ✅ Có thể damage cả Hero và Base

### 2. **Code Changes**

- Added `currentTarget` - target hiện tại (hero hoặc base)
- Added `heroDetectionRange` - phạm vi phát hiện hero (8 units)
- Added `FindTarget()` - method tìm hero gần nhất
- Updated `Attack()` - có thể đánh cả hero và base

---

## 🎨 Fix Material (Visual) - Unity Editor

### **Issue**: Rồng không có màu/texture hiển thị

### **Cách Fix:**

#### **Option 1: Assign Material từ Asset** (Recommended)

1. **Select Dragon** trong Scene/Hierarchy
2. **Expand** GameObject để thấy child objects (mesh parts)
3. Với mỗi mesh part:
   - Tìm **Mesh Renderer** component trong Inspector
   - Trong **Materials** section → Click dropdown
   - Chọn material từ `FourEvilDragonsHP/Materials/DragonNightmare/`

**Materials có sẵn:**

```
FourEvilDragonsHP/Materials/DragonNightmare/
├── AlbinoHP (trắng/bạch tạng) ⭐
├── BlueHP (xanh dương)
├── DarkBlueHP (xanh đậm)
└── GreenHP (xanh lá)
```

**Recommended**: Dùng **AlbinoHP** cho boss (trắng, intimidating!)

#### **Option 2: Auto-Assign bằng Script**

Attach script này vào Dragon để tự động assign materials:

```csharp
using UnityEngine;

public class DragonMaterialFixer : MonoBehaviour
{
    [SerializeField] private Material dragonMaterial; // Kéo AlbinoHP vào đây

    void Awake()
    {
        if (dragonMaterial == null)
        {
            Debug.LogWarning("Dragon Material not assigned!");
            return;
        }

        // Assign material cho tất cả Mesh Renderers
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer renderer in renderers)
        {
            renderer.material = dragonMaterial;
        }

        Debug.Log($"Assigned material to {renderers.Length} mesh renderers");
    }
}
```

#### **Option 3: Check Shader**

Nếu material đã assign nhưng vẫn không thấy:

1. Select material (AlbinoHP)
2. Check **Shader** trong Inspector
3. Phải là: **Universal Render Pipeline/Lit** hoặc **URP/Unlit**
4. Nếu là **Standard** → Đổi sang URP shader:
   - Shader dropdown → Universal Render Pipeline → Lit

---

## 🎮 Setup Hero Targeting

### **Bước 1: Setup Hero Layer**

1. **Edit** → **Project Settings** → **Tags and Layers**
2. Tìm Layer trống (vd: Layer 10)
3. Đặt tên: **Hero**

### **Bước 2: Set Hero GameObject Layer**

1. Select Hero của bạn (Yasuo, hoặc hero nào đó)
2. Top of Inspector → **Layer** dropdown
3. Chọn **Hero**
4. Nếu hỏi "Change children?" → Click **Yes, change children**

### **Bước 3: Configure Boss Script**

Select `DragonNightmare_Boss`:

```
Dragon Nightmare (Script)
├── ...existing settings...
└── Targeting
    ├── Hero Detection Range: 8 (phạm vi tìm hero)
    ├── Hero Layer: Hero (chọn layer Hero)
    └── Prioritize Heroes: ✓ (ưu tiên đuổi hero)
```

**Settings giải thích:**

- **Hero Detection Range**: 8 = Boss sẽ phát hiện hero trong 8 units
- **Hero Layer**: Chọn layer "Hero" để detect đúng
- **Prioritize Heroes**: ✓ = Đuổi hero trước, không có hero mới đi base

---

## 🧪 Testing

### **Test Hero Targeting:**

1. **Play** scene
2. **Spawn** cả Boss và Hero
3. Boss phải:
   - ✅ Quay sang hero khi hero đến gần (< 8 units)
   - ✅ Đuổi theo hero
   - ✅ Attack hero khi đủ gần (< 1.5 units)
   - ✅ Nếu hero chạy xa → Boss quay về base

### **Test với Console Logs:**

```
// Hero trong tầm
Dragon Nightmare attacked Yasuo for 30 damage!

// Hero ngoài tầm
Dragon Nightmare attacked base for 30 damage!
```

### **Visual Debug - Gizmos:**

Khi select Boss trong Scene view:

- 🔴 **Red circle**: Attack range (1.5)
- 🔵 **Cyan circle**: Hero detection range (8)
- 🟡 **Yellow line**: Line tới target hiện tại

---

## ⚙️ Advanced Settings

### **Disable Hero Targeting** (Boss chỉ đi base)

```
Prioritize Heroes: ✗
```

### **Increase Detection Range** (Boss detect xa hơn)

```
Hero Detection Range: 15
```

### **Boss chỉ đánh Hero, không đánh Base**

Sửa trong `EnemyBase.cs` → `Attack()`:

```csharp
if (currentTarget == targetBase)
{
    return; // Không đánh base
}
```

---

## 🐛 Troubleshooting

### Issue: Boss vẫn không thấy màu

**Check:**

- [ ] Materials folder có files không?
- [ ] Mesh Renderer components có material assigned?
- [ ] Shader là URP/Lit hoặc URP/Unlit?
- [ ] Lighting trong scene có đủ sáng?

**Quick Fix:**

- Select all mesh renderers
- Assign AlbinoHP material manually

### Issue: Boss không đuổi Hero

**Check:**

- [ ] Hero có Layer = "Hero"?
- [ ] Boss script có "Prioritize Heroes" = ✓?
- [ ] Hero Layer field có được assign?
- [ ] Hero trong phạm vi 8 units?

**Debug:**

```csharp
// Thêm vào FindTarget() để debug
Debug.Log($"Found {heroes.Length} heroes nearby");
```

### Issue: Boss đuổi Hero nhưng không đánh

**Check:**

- [ ] Hero có HealthSystem component?
- [ ] Hero có HeroBase component?
- [ ] Attack range đủ gần? (1.5 units)

---

## 📊 Final Inspector Setup

```
DragonNightmare_Boss
├── Layer: Enemy
├── Tag: Enemy
├─ Dragon Nightmare (Script)
│  ├─ Stats: (như cũ)
│  └─ Targeting ⭐ NEW
│     ├─ Hero Detection Range: 8
│     ├─ Hero Layer: Hero
│     └─ Prioritize Heroes: ✓
├─ Rigidbody 2D
└─ Colliders
```

**Mesh Renderers (children):**

```
└── Body_01 (or similar)
    └── Mesh Renderer
        └── Materials:
            └── Element 0: AlbinoHP ⭐
```

---

## ✅ Success Criteria

**Boss hoàn chỉnh khi:**

✅ **Visual:**

- Có màu sắc/texture hiển thị rõ ràng
- Materials render đúng với URP

✅ **Behavior:**

- Boss spawn và đứng yên nếu không có target
- Khi Hero đến gần (< 8 units) → Boss quay sang đuổi
- Boss đuổi theo Hero liên tục
- Boss attack Hero khi đủ gần (< 1.5 units)
- Khi Hero chết/xa → Boss quay về base
- Boss attack base nếu không có Hero

✅ **Debug Info:**

- Console logs show "attacked Yasuo" khi đánh hero
- Gizmos show cyan circle (detection range)
- Yellow line point to current target

---

## 🎯 Quick Checklist

Material Fix:

- [ ] Open `FourEvilDragonsHP/Materials/DragonNightmare/`
- [ ] Drag AlbinoHP onto dragon mesh
- [ ] Check shader = URP/Lit

Hero Targeting:

- [ ] Create "Hero" layer
- [ ] Set Hero GameObject layer = Hero
- [ ] Boss script: Hero Detection Range = 8
- [ ] Boss script: Hero Layer = Hero
- [ ] Boss script: Prioritize Heroes = ✓

Test:

- [ ] Play scene with Hero
- [ ] Boss chases hero when nearby
- [ ] Boss attacks hero
- [ ] Boss returns to base when hero gone

---

**Thời gian fix: ~5 phút** ⚡

Giờ boss sẽ đuổi theo và đánh Hero! 🐲⚔️👤

# Hướng dẫn chi tiết tạo Tower System

## Tổng quan

Hướng dẫn này sẽ giúp bạn setup hoàn chỉnh hệ thống tower với:

- ✅ Sprite tower đã có
- ✅ UI mua tower
- ✅ Health bar trên tower
- ✅ Chọn và đặt tower vào grid

---

## Bước 1: Chuẩn bị Sprite Tower

### 1.1. Import và cấu hình Sprite

1. **Di chuyển ảnh tower vào đúng thư mục:**

   ```
   Assets/_Project/Art/Characters/
   ├── caitlyn.png
   ├── braum.png
   ├── ashe.png
   └── ziggs.png
   ```

2. **Cấu hình Sprite trong Unity:**
   - Click vào sprite trong Project window
   - Inspector Settings:
     - **Texture Type**: Sprite (2D and UI)
     - **Sprite Mode**: Single
     - **Pixels Per Unit**: 100 (hoặc phù hợp với art style)
     - **Filter Mode**: Point (no filter) cho pixel art, hoặc Bilinear
     - **Compression**: None hoặc High Quality
   - Click **Apply**

### 1.2. Tạo Sprite Atlas (Optional - tối ưu hiệu năng)

1. Right-click trong `_Project/Art/` → Create → 2D → Sprite Atlas
2. Đặt tên: "TowersAtlas"
3. Kéo tất cả tower sprites vào Atlas
4. Settings:
   - **Include in Build**: ✓
   - **Allow Rotation**: ✗
   - **Tight Packing**: ✗

---

## Bước 2: Tạo Prefab Tower cơ bản

### 2.1. Tạo GameObject Tower

1. **Hierarchy** → Right-click → Create Empty
2. Đặt tên: "CaitlynTower"
3. Transform:
   - Position: (0, 0, 0)
   - Rotation: (0, 0, 0)
   - Scale: (1, 1, 1)

### 2.2. Add Components cơ bản

**A. Sprite Renderer:**

1. Add Component → Rendering → Sprite Renderer
2. Settings:
   - **Sprite**: Chọn sprite Caitlyn
   - **Sorting Layer**: Default (hoặc tạo layer "Units")
   - **Order in Layer**: 10

**B. Collider2D (cho detection):**

1. Add Component → Physics 2D → Circle Collider 2D
2. Settings:
   - **Is Trigger**: ✓ (checked)
   - **Radius**: 0.5 (điều chỉnh theo sprite size)

**C. Script CaitlynTower:**

1. Add Component → Scripts → CaitlynTower
2. Cấu hình trong Inspector:

```
CaitlynTower (Script)
├── NPC Stats
│   ├── Npc Name: "Caitlyn"
│   ├── Max Health: 200
│   ├── Attack Damage: 25
│   ├── Attack Range: 5
│   ├── Attack Rate: 1.5
│   └── Cost: 150
├── Detection
│   ├── Target Layers: Enemy (chọn layer Enemy)
│   └── Detection Range: 8
└── Caitlyn Specific
    ├── Projectile Prefab: (sẽ tạo ở bước sau)
    ├── Fire Point: (tạo child object ở bước tiếp)
    └── Projectile Speed: 10
```

### 2.3. Tạo Fire Point (điểm bắn đạn)

1. Right-click CaitlynTower trong Hierarchy → Create Empty
2. Đặt tên: "FirePoint"
3. Position: (0.5, 0, 0) - Điều chỉnh để đạn xuất hiện từ súng
4. Gizmo: Add Component → **Empty GameObject với transform gizmo**
5. Kéo FirePoint vào field "Fire Point" trong CaitlynTower script

---

## Bước 3: Tạo Health Bar cho Tower

### 3.1. Tạo Canvas cho Health Bar

1. Right-click CaitlynTower → UI → Canvas
2. Đặt tên: "HealthBarCanvas"
3. Canvas Settings:
   - **Render Mode**: World Space
   - **Width**: 100
   - **Height**: 20
4. Transform:
   - Position: (0, 1, 0) - Phía trên tower
   - Scale: (0.01, 0.01, 0.01)

### 3.2. Tạo Background Bar

1. Right-click HealthBarCanvas → UI → Image
2. Đặt tên: "Background"
3. Rect Transform:
   - **Anchors**: Stretch (left: 0, right: 1, top: 0, bottom: 1)
   - **Width/Height**: 100x20
4. Image Component:
   - **Color**: Dark Red hoặc Black (80% opacity)
   - **Sprite**: UI/Skin/Background (hoặc sprite bar của bạn)

### 3.3. Tạo Fill Bar (thanh máu)

1. Right-click Background → UI → Image
2. Đặt tên: "FillBar"
3. Rect Transform:
   - **Anchors**: Left-Middle (0, 0.5, 0, 0.5)
   - **Pivot**: (0, 0.5)
   - **Position**: (0, 0, 0)
   - **Width/Height**: 100x20
4. Image Component:
   - **Color**: Green hoặc Red
   - **Image Type**: Filled
   - **Fill Method**: Horizontal
   - **Fill Origin**: Left
   - **Fill Amount**: 1 (100%)

### 3.4. Add Health System Script

1. Select CaitlynTower (root object)
2. Add Component → Scripts → Health System
3. Cấu hình:
   ```
   Health System
   ├── Max Health: 200
   ├── Current Health: 200 (auto set)
   ├── Show Health Bar: ✓
   └── Health Bar Transform: Kéo FillBar vào đây
   ```

### 3.5. Tạo HealthBarController script

Tạo script mới để update health bar:

**File**: `Assets/_Project/Scripts/UI/HealthBarController.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private HealthSystem healthSystem;

    void Update()
    {
        if (healthSystem != null && fillImage != null)
        {
            fillImage.fillAmount = healthSystem.GetHealthPercent();

            // Đổi màu theo % máu
            if (fillImage.fillAmount > 0.6f)
                fillImage.color = Color.green;
            else if (fillImage.fillAmount > 0.3f)
                fillImage.color = Color.yellow;
            else
                fillImage.color = Color.red;
        }
    }
}
```

4. Add script này vào CaitlynTower
5. Kéo FillBar Image và HealthSystem vào các field tương ứng

---

## Bước 4: Tạo Projectile (Đạn)

### 4.1. Tạo GameObject Bullet

1. Hierarchy → Create → 2D Object → Sprite
2. Đặt tên: "CaitlynBullet"
3. Sprite Renderer:
   - **Sprite**: Chọn sprite đạn (hoặc dùng circle/square tạm)
   - **Color**: Yellow/White
   - **Sorting Layer**: Projectiles (tạo layer mới)
   - **Order in Layer**: 50

### 4.2. Add Components

**A. Rigidbody2D:**

- **Body Type**: Dynamic
- **Gravity Scale**: 0
- **Linear Drag**: 0
- **Collision Detection**: Continuous

**B. Circle Collider 2D:**

- **Is Trigger**: ✓
- **Radius**: 0.1

**C. Projectile Script:**

- Đã có sẵn trong `_Project/Scripts/Systems/Projectile.cs`
- Add vào bullet
- Settings:
  ```
  Projectile
  ├── Lifetime: 5
  └── Hit Effect Prefab: (optional - VFX khi trúng)
  ```

### 4.3. Tạo Prefab

1. Kéo CaitlynBullet từ Hierarchy vào `_Project/Prefabs/Projectiles/`
2. Delete khỏi Hierarchy
3. Kéo prefab CaitlynBullet vào field "Projectile Prefab" của CaitlynTower

---

## Bước 5: Tạo UI Shop Panel (Mua Tower)

### 5.1. Tạo Canvas chính

Nếu chưa có Canvas UI:

1. Hierarchy → Right-click → UI → Canvas
2. Đặt tên: "GameCanvas"
3. Canvas Scaler:
   - **UI Scale Mode**: Scale With Screen Size
   - **Reference Resolution**: 1920x1080
   - **Match**: 0.5 (Width/Height)

### 5.2. Tạo Shop Panel

1. Right-click GameCanvas → UI → Panel
2. Đặt tên: "TowerShopPanel"
3. Rect Transform:
   - **Anchors**: Bottom-Center
   - **Position**: (0, 100, 0)
   - **Width**: 600
   - **Height**: 150

### 5.3. Tạo Tower Button (Mẫu)

1. Right-click TowerShopPanel → UI → Button
2. Đặt tên: "CaitlynButton"
3. Rect Transform:
   - Position: (-200, 0, 0)
   - Width: 100
   - Height: 100

**Cấu trúc Button:**

```
CaitlynButton (Button)
├── Icon (Image)          # Sprite của Caitlyn
├── CostText (Text)       # "150 Mana"
└── NameText (Text)       # "Caitlyn"
```

### 5.4. Setup Button Image

**Icon Image:**

1. Right-click Button → UI → Image
2. Đặt tên: "Icon"
3. Rect Transform: Stretch to fill
4. Image: Chọn sprite Caitlyn
5. Preserve Aspect: ✓

**Cost Text:**

1. Right-click Button → UI → Text (TMP nếu có TextMeshPro)
2. Đặt tên: "CostText"
3. Position: Bottom of button
4. Text: "150"
5. Font Size: 24
6. Alignment: Center-Bottom
7. Color: Yellow/Gold

### 5.5. Duplicate buttons cho các tower khác

1. Duplicate CaitlynButton (Ctrl+D)
2. Đặt tên: BraumButton, AsheButton, ZiggsButton
3. Đổi position X: -100, 0, 100
4. Đổi icon và cost text cho từng tower

---

## Bước 6: Tạo TowerShopManager Script

### 6.1. Tạo Script

**File**: `Assets/_Project/Scripts/UI/TowerShopManager.cs`

```csharp
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu dùng TextMeshPro

public class TowerShopManager : MonoBehaviour
{
    [System.Serializable]
    public class TowerButton
    {
        public string towerName;
        public GameObject towerPrefab;
        public int cost;
        public Button button;
        public TextMeshProUGUI costText; // hoặc Text
        public Image iconImage;
    }

    [Header("Tower Buttons")]
    [SerializeField] private TowerButton[] towerButtons;

    [Header("Selection")]
    [SerializeField] private GameObject selectionIndicator; // Visual feedback
    private TowerButton selectedTower;

    void Start()
    {
        // Setup button listeners
        foreach (var towerBtn in towerButtons)
        {
            TowerButton btn = towerBtn; // Capture for closure
            towerBtn.button.onClick.AddListener(() => SelectTower(btn));

            // Update cost text
            if (towerBtn.costText != null)
            {
                towerBtn.costText.text = towerBtn.cost.ToString();
            }
        }

        // Disable selection indicator
        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);
    }

    void Update()
    {
        // Update button states dựa vào mana
        UpdateButtonStates();

        // Cancel selection với ESC hoặc right-click
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelSelection();
        }
    }

    public void SelectTower(TowerButton tower)
    {
        // Check if enough mana
        if (GameLoop.Instance != null)
        {
            if (GameLoop.Instance.CurrentMana < tower.cost)
            {
                Debug.LogWarning("Not enough mana!");
                // TODO: Show feedback UI
                return;
            }
        }

        selectedTower = tower;
        Debug.Log($"Selected {tower.towerName} for placement");

        // Visual feedback
        if (selectionIndicator != null)
        {
            selectionIndicator.SetActive(true);
            selectionIndicator.transform.SetParent(tower.button.transform);
            selectionIndicator.transform.localPosition = Vector3.zero;
        }

        // Notify InputSystemHandler
        if (InputSystemHandler.Instance != null)
        {
            InputSystemHandler.Instance.SetSelectedPrefab(tower.towerPrefab);
        }
    }

    public void CancelSelection()
    {
        selectedTower = null;

        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);

        if (InputSystemHandler.Instance != null)
        {
            InputSystemHandler.Instance.SetSelectedPrefab(null);
        }

        Debug.Log("Selection cancelled");
    }

    private void UpdateButtonStates()
    {
        if (GameLoop.Instance == null) return;

        int currentMana = GameLoop.Instance.CurrentMana;

        foreach (var towerBtn in towerButtons)
        {
            // Disable button if not enough mana
            bool canAfford = currentMana >= towerBtn.cost;
            towerBtn.button.interactable = canAfford;

            // Visual feedback
            if (towerBtn.iconImage != null)
            {
                Color color = canAfford ? Color.white : new Color(0.5f, 0.5f, 0.5f);
                towerBtn.iconImage.color = color;
            }
        }
    }

    public TowerButton GetSelectedTower()
    {
        return selectedTower;
    }
}
```

### 6.2. Setup Script trong Unity

1. Select TowerShopPanel
2. Add Component → TowerShopManager
3. Cấu hình trong Inspector:

```
Tower Shop Manager
├── Tower Buttons (Size: 4)
│   ├── Element 0 (Caitlyn)
│   │   ├── Tower Name: "Caitlyn"
│   │   ├── Tower Prefab: CaitlynTower prefab
│   │   ├── Cost: 150
│   │   ├── Button: CaitlynButton
│   │   ├── Cost Text: CaitlynButton/CostText
│   │   └── Icon Image: CaitlynButton/Icon
│   ├── Element 1 (Braum)
│   │   ├── Tower Name: "Braum"
│   │   ├── Tower Prefab: BraumTower prefab
│   │   ├── Cost: 200
│   │   └── ... (tương tự)
│   └── ... (Ashe, Ziggs)
└── Selection Indicator: (tạo UI Image để highlight)
```

---

## Bước 7: Cập nhật InputSystemHandler

### 7.1. Thêm Tower Placement Logic

Mở file `InputSystemHandler.cs` và cập nhật:

```csharp
// Thêm vào đầu class
[Header("Tower Placement")]
[SerializeField] private TowerShopManager shopManager;
[SerializeField] private GameObject placementPreview; // Ghost preview
[SerializeField] private Color validPlacementColor = new Color(0, 1, 0, 0.5f);
[SerializeField] private Color invalidPlacementColor = new Color(1, 0, 0, 0.5f);

private GameObject currentPreview;

// Thêm trong Update()
void Update()
{
    HandleMouseInput();
    HandleKeyboardInput();

    // NEW: Update placement preview
    UpdatePlacementPreview();
}

private void UpdatePlacementPreview()
{
    if (selectedPrefab == null)
    {
        if (currentPreview != null)
        {
            Destroy(currentPreview);
        }
        return;
    }

    // Create preview if not exists
    if (currentPreview == null)
    {
        currentPreview = Instantiate(selectedPrefab);

        // Make semi-transparent
        SpriteRenderer[] sprites = currentPreview.GetComponentsInChildren<SpriteRenderer>();
        foreach (var sprite in sprites)
        {
            sprite.color = new Color(1, 1, 1, 0.5f);
        }

        // Disable scripts
        MonoBehaviour[] scripts = currentPreview.GetComponents<MonoBehaviour>();
        foreach (var script in scripts)
        {
            script.enabled = false;
        }

        // Disable colliders
        Collider2D[] colliders = currentPreview.GetComponents<Collider2D>();
        foreach (var col in colliders)
        {
            col.enabled = false;
        }
    }

    // Update preview position to follow mouse
    Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

    if (GridManager.Instance != null)
    {
        Vector2Int gridPos = GridManager.Instance.GetGridPosition(mouseWorldPos);
        Vector2 snapPosition = GridManager.Instance.GetWorldPosition(gridPos.x, gridPos.y);
        currentPreview.transform.position = snapPosition;

        // Change color based on validity
        bool isValid = GridManager.Instance.IsCellEmpty(gridPos.x, gridPos.y);
        Color previewColor = isValid ? validPlacementColor : invalidPlacementColor;

        SpriteRenderer[] sprites = currentPreview.GetComponentsInChildren<SpriteRenderer>();
        foreach (var sprite in sprites)
        {
            sprite.color = previewColor;
        }
    }
    else
    {
        currentPreview.transform.position = mouseWorldPos;
    }
}

// Update TryPlaceObject method
private void TryPlaceObject(Vector2 worldPosition)
{
    if (GridManager.Instance == null || selectedPrefab == null) return;

    Vector2Int gridPos = GridManager.Instance.GetGridPosition(worldPosition);

    if (!GridManager.Instance.IsCellEmpty(gridPos.x, gridPos.y))
    {
        Debug.LogWarning("Cell is occupied!");
        return;
    }

    // Get tower cost
    NPCBase npcBase = selectedPrefab.GetComponent<NPCBase>();
    if (npcBase == null) return;

    // Get cost from NPCBase or ShopManager
    int cost = 150; // Default
    if (shopManager != null)
    {
        var selectedTower = shopManager.GetSelectedTower();
        if (selectedTower != null)
        {
            cost = selectedTower.cost;
        }
    }

    // Check if player has enough mana
    if (GameLoop.Instance != null && !GameLoop.Instance.SpendMana(cost))
    {
        Debug.LogWarning("Not enough mana!");
        return;
    }

    // Place tower
    GameObject obj = Instantiate(selectedPrefab);
    if (GridManager.Instance.PlaceObject(obj, gridPos.x, gridPos.y))
    {
        Debug.Log($"Placed tower at grid position ({gridPos.x}, {gridPos.y})");

        // Cancel selection after placing
        if (shopManager != null)
        {
            shopManager.CancelSelection();
        }
    }
    else
    {
        // Refund if placement failed
        if (GameLoop.Instance != null)
        {
            GameLoop.Instance.AddMana(cost);
        }
        Destroy(obj);
    }
}
```

---

## Bước 8: Tạo Prefab Tower hoàn chỉnh

### 8.1. Finalize CaitlynTower Prefab

1. Đảm bảo tất cả components đã setup đúng
2. Kéo CaitlynTower từ Hierarchy vào `_Project/Prefabs/NPCs/`
3. Delete khỏi scene

### 8.2. Duplicate cho các tower khác

1. Duplicate CaitlynTower prefab
2. Đổi tên: BraumTower, AsheTower, ZiggsTower
3. Đổi sprite, stats, và script tương ứng

---

## Bước 9: Setup Layers và Tags

### 9.1. Tạo Layers

Edit → Project Settings → Tags and Layers

**Layers:**

- 8: Enemy
- 9: Tower
- 10: Projectile

### 9.2. Assign Layers

- CaitlynTower prefab → Layer: Tower
- Enemy prefabs → Layer: Enemy
- CaitlynBullet prefab → Layer: Projectile

### 9.3. Cấu hình Collision Matrix

Edit → Project Settings → Physics 2D

Scroll down đến "Layer Collision Matrix":

- ✓ Projectile vs Enemy (đạn va chạm địch)
- ✗ Projectile vs Tower (đạn không va chạm tower)
- ✗ Projectile vs Projectile (đạn không va chạm nhau)

---

## Bước 10: Test và Debug

### 10.1. Test Scene Setup

1. Tạo scene test: `_Project/Scenes/TowerTest.unity`
2. Add vào scene:
   - GridManager (Empty GameObject)
   - GameLoop (Empty GameObject)
   - InputSystemHandler (Empty GameObject)
   - Main Camera
   - GameCanvas với TowerShopPanel
   - EventSystem (tự động tạo với Canvas)

### 10.2. Checklist Test

- [ ] Grid hiển thị đúng (9x5)
- [ ] Click button chọn tower
- [ ] Preview tower theo chuột
- [ ] Preview màu xanh khi ô trống, đỏ khi bị chiếm
- [ ] Click đặt tower, trừ mana
- [ ] Tower có health bar
- [ ] Tower tự động tìm và bắn enemy
- [ ] Projectile bay và destroy khi trúng
- [ ] Không thể đặt tower khi không đủ mana
- [ ] Right-click hoặc ESC để cancel selection

### 10.3. Common Issues

**Problem: Button không click được**

- Solution: Đảm bảo có EventSystem trong scene
- Check Canvas Raycast Target enabled

**Problem: Tower không bắn**

- Solution: Check Target Layers đúng chưa
- Check enemy có Collider2D và đúng layer

**Problem: Đạn không bay**

- Solution: Check Projectile có Rigidbody2D
- Check Initialize() được gọi trong CaitlynTower

**Problem: Preview không theo chuột**

- Solution: Check UpdatePlacementPreview() được gọi trong Update()
- Check Camera reference

---

## Bước 11: Nâng cao (Optional)

### 11.1. Thêm Hover Effect

Tạo script `TowerButtonHover.cs`:

```csharp
using UnityEngine;
using UnityEngine.EventSystems;

public class TowerButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1.1f);

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = hoverScale;
        if (tooltipPanel != null)
            tooltipPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }
}
```

### 11.2. Thêm Sell Tower

Cập nhật InputSystemHandler để xử lý right-click trên tower đã đặt:

```csharp
private void TrySelectObject(Vector2 worldPosition)
{
    RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero, 0f, LayerMask.GetMask("Tower"));

    if (hit.collider != null)
    {
        NPCBase tower = hit.collider.GetComponent<NPCBase>();
        if (tower != null)
        {
            ShowTowerMenu(tower);
        }
    }
}

private void ShowTowerMenu(NPCBase tower)
{
    // TODO: Show UI menu với options: Upgrade, Sell
    Debug.Log($"Selected tower: {tower.name}");
}
```

### 11.3. Thêm Animation

Add Animator component vào tower prefab:

- Idle animation
- Attack animation
- Death animation

---

## Tổng kết

Bạn đã hoàn thành:

- ✅ Setup tower prefab với sprite
- ✅ Health bar hiển thị trên tower
- ✅ UI shop để mua tower
- ✅ Hệ thống chọn và đặt tower vào grid
- ✅ Preview tower khi chọn
- ✅ Mana cost system
- ✅ Tower tự động tìm và attack enemy

### Next Steps:

1. Tạo thêm 3 tower còn lại (Braum, Ashe, Ziggs)
2. Tạo enemy prefabs để test
3. Setup Wave Manager để spawn enemies
4. Thêm upgrade system
5. Thêm VFX và SFX
6. Polish UI/UX

### Files quan trọng cần kiểm tra:

- `GridManager.cs` - Grid system
- `GameLoop.cs` - Mana management
- `InputSystemHandler.cs` - Placement logic
- `TowerShopManager.cs` - UI shop
- `NPCBase.cs` / `CaitlynTower.cs` - Tower logic
- `HealthSystem.cs` - Health bar
- `Projectile.cs` - Bullet logic

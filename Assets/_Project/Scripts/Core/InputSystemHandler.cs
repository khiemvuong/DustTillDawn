using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Input System Handler - Xử lý input từ người chơi
/// Touch/Click detection, Hero selection và placement
/// </summary>
public class InputSystemHandler : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("Selection")]
    [SerializeField] private GameObject selectedPrefab;
    [SerializeField] private LayerMask placementLayer;

    [Header("Tower Placement")]
    [SerializeField] private TowerShopManager shopManager;
    [SerializeField] private Color validPlacementColor = new Color(0, 1, 0, 0.5f);
    [SerializeField] private Color invalidPlacementColor = new Color(1, 0, 0, 0.5f);

    private PlayerInput playerInput;
    private Vector2 pointerPosition;
    private GameObject currentPreview;

    private static InputSystemHandler _instance;
    public static InputSystemHandler Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<InputSystemHandler>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        playerInput = GetComponent<PlayerInput>();
    }

    void OnEnable()
    {
        // Subscribe to input events if using new Input System
    }

    void OnDisable()
    {
        // Unsubscribe from input events
    }

    void Update()
    {
        // Legacy Input System
        HandleMouseInput();
        HandleKeyboardInput();

        // Update tower placement preview
        UpdatePlacementPreview();
    }

    private void HandleMouseInput()
    {
        pointerPosition = Input.mousePosition;

        // Left click - Place object
        if (Input.GetMouseButtonDown(0))
        {
            OnPointerClick(pointerPosition);
        }

        // Right click - Cancel selection
        if (Input.GetMouseButtonDown(1))
        {
            CancelSelection();
        }
    }

    private void HandleKeyboardInput()
    {
        // ESC - Cancel/Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // Number keys - Select hero/tower
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectUnit(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectUnit(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectUnit(2);
        }
        // Add more number keys as needed
    }

    private void OnPointerClick(Vector2 screenPosition)
    {
        Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        if (selectedPrefab != null)
        {
            TryPlaceObject(worldPosition);
        }
        else
        {
            TrySelectObject(worldPosition);
        }
    }

    private void TryPlaceObject(Vector2 worldPosition)
    {
        if (GridManager.Instance == null || selectedPrefab == null) return;

        Vector2Int gridPos = GridManager.Instance.GetGridPosition(worldPosition);

        // Check if position is valid and empty
        if (!GridManager.Instance.IsValidPosition(gridPos.x, gridPos.y))
        {
            Debug.LogWarning("Invalid grid position!");
            return;
        }

        if (!GridManager.Instance.IsCellEmpty(gridPos.x, gridPos.y))
        {
            Debug.LogWarning("Cell is occupied!");
            return;
        }

        // Get tower cost from shop manager
        int cost = 0;
        if (shopManager != null)
        {
            var selectedTower = shopManager.GetSelectedTower();
            if (selectedTower != null)
            {
                cost = selectedTower.cost;
            }
        }
        else
        {
            // Fallback: try to get from NPCBase
            NPCBase npcBase = selectedPrefab.GetComponent<NPCBase>();
            if (npcBase != null)
            {
                // cost = npcBase.Cost; // Nếu NPCBase có property Cost public
                cost = 100; // Default cost
            }
        }

        // Check if player has enough mana
        if (GameLoop.Instance != null)
        {
            if (!GameLoop.Instance.SpendMana(cost))
            {
                Debug.LogWarning($"Not enough mana! Need {cost}, have {GameLoop.Instance.CurrentMana}");
                return;
            }
        }

        // Place tower
        GameObject obj = Instantiate(selectedPrefab);
        if (GridManager.Instance.PlaceObject(obj, gridPos.x, gridPos.y))
        {
            Debug.Log($"Placed tower at grid position ({gridPos.x}, {gridPos.y}). Cost: {cost} mana");

            // Cancel selection after successful placement
            if (shopManager != null)
            {
                shopManager.CancelSelection();
            }
            else
            {
                SetSelectedPrefab(null);
            }
        }
        else
        {
            // Placement failed, refund mana
            if (GameLoop.Instance != null)
            {
                GameLoop.Instance.AddMana(cost);
            }
            Destroy(obj);
            Debug.LogWarning("Failed to place tower!");
        }
    }

    private void TrySelectObject(Vector2 worldPosition)
    {
        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

        if (hit.collider != null)
        {
            Debug.Log($"Selected: {hit.collider.name}");
            // TODO: Show object info, upgrade options
        }
    }

    private void SelectUnit(int index)
    {
        Debug.Log($"Selected unit slot {index}");
        // TODO: Load prefab from unit library
        // selectedPrefab = UnitLibrary.GetUnitPrefab(index);
    }

    private void CancelSelection()
    {
        selectedPrefab = null;
        Debug.Log("Selection cancelled");
    }

    private void TogglePause()
    {
        if (GameLoop.Instance == null) return;

        if (GameLoop.Instance.CurrentState == GameLoop.GameState.Playing)
        {
            GameLoop.Instance.ChangeState(GameLoop.GameState.Paused);
            Time.timeScale = 0f;
        }
        else if (GameLoop.Instance.CurrentState == GameLoop.GameState.Paused)
        {
            GameLoop.Instance.ChangeState(GameLoop.GameState.Playing);
            Time.timeScale = 1f;
        }
    }

    public void SetSelectedPrefab(GameObject prefab)
    {
        selectedPrefab = prefab;

        // Destroy old preview if exists
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }
    }

    private void UpdatePlacementPreview()
    {
        // No prefab selected, destroy preview if exists
        if (selectedPrefab == null)
        {
            if (currentPreview != null)
            {
                Destroy(currentPreview);
                currentPreview = null;
            }
            return;
        }

        // Create preview if not exists
        if (currentPreview == null)
        {
            CreatePreview();
        }

        // Update preview position and color
        UpdatePreviewTransform();
    }

    private void CreatePreview()
    {
        currentPreview = Instantiate(selectedPrefab);
        currentPreview.name = "PlacementPreview";

        // Make all sprites semi-transparent
        SpriteRenderer[] sprites = currentPreview.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sprite in sprites)
        {
            Color color = sprite.color;
            color.a = 0.5f;
            sprite.color = color;
        }

        // Disable all scripts to prevent logic from running
        MonoBehaviour[] scripts = currentPreview.GetComponents<MonoBehaviour>();
        foreach (var script in scripts)
        {
            if (script != null)
                script.enabled = false;
        }

        // Disable all colliders
        Collider2D[] colliders = currentPreview.GetComponentsInChildren<Collider2D>(true);
        foreach (var col in colliders)
        {
            col.enabled = false;
        }

        // Hide health bar canvas if exists
        Canvas[] canvases = currentPreview.GetComponentsInChildren<Canvas>(true);
        foreach (var canvas in canvases)
        {
            canvas.gameObject.SetActive(false);
        }
    }

    private void UpdatePreviewTransform()
    {
        if (currentPreview == null) return;

        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        if (GridManager.Instance != null)
        {
            // Snap to grid
            Vector2Int gridPos = GridManager.Instance.GetGridPosition(mouseWorldPos);
            Vector2 snapPosition = GridManager.Instance.GetWorldPosition(gridPos.x, gridPos.y);
            currentPreview.transform.position = snapPosition;

            // Update color based on validity
            bool isValid = GridManager.Instance.IsCellEmpty(gridPos.x, gridPos.y) &&
                           GridManager.Instance.IsValidPosition(gridPos.x, gridPos.y);

            Color previewColor = isValid ? validPlacementColor : invalidPlacementColor;

            SpriteRenderer[] sprites = currentPreview.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sprite in sprites)
            {
                Color color = sprite.color;
                color.r = previewColor.r;
                color.g = previewColor.g;
                color.b = previewColor.b;
                color.a = previewColor.a;
                sprite.color = color;
            }
        }
        else
        {
            // Free placement without grid
            currentPreview.transform.position = mouseWorldPos;
        }
    }
}


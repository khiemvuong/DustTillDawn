using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Quản lý UI Shop để mua và đặt towers
/// </summary>
public class TowerShopManager : MonoBehaviour
{
    [System.Serializable]
    public class TowerButton
    {
        public string towerName;
        public GameObject towerPrefab;
        public int cost;
        public Button button;
        public TextMeshProUGUI costText; // Hoặc Text nếu không dùng TMP
        public Image iconImage;
        [TextArea(2, 4)]
        public string description; // Mô tả tower
    }

    [Header("Tower Buttons")]
    [SerializeField] private TowerButton[] towerButtons;

    [Header("Selection Visual")]
    [SerializeField] private GameObject selectionIndicator; // Highlight button đang chọn
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;

    [Header("Tooltip (Optional)")]
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TextMeshProUGUI tooltipNameText;
    [SerializeField] private TextMeshProUGUI tooltipDescText;
    [SerializeField] private TextMeshProUGUI tooltipCostText;

    private TowerButton selectedTower;
    private Image[] buttonBackgrounds; // Cache button images

    private static TowerShopManager _instance;
    public static TowerShopManager Instance => _instance;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    void Start()
    {
        InitializeButtons();

        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);

        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    void Update()
    {
        UpdateButtonStates();

        // Cancel selection
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelSelection();
        }
    }

    private void InitializeButtons()
    {
        buttonBackgrounds = new Image[towerButtons.Length];

        for (int i = 0; i < towerButtons.Length; i++)
        {
            TowerButton towerBtn = towerButtons[i];
            int index = i; // Capture for closure

            if (towerBtn.button != null)
            {
                // Add click listener
                towerBtn.button.onClick.AddListener(() => SelectTower(towerBtn));

                // Cache background image
                buttonBackgrounds[index] = towerBtn.button.GetComponent<Image>();

                // Update cost text
                if (towerBtn.costText != null)
                {
                    towerBtn.costText.text = towerBtn.cost.ToString();
                }

                // Add hover events for tooltip
                AddHoverEvents(towerBtn, index);
            }
        }
    }

    private void AddHoverEvents(TowerButton tower, int index)
    {
        if (tooltipPanel == null) return;

        // Add EventTrigger component if not exists
        UnityEngine.EventSystems.EventTrigger trigger = tower.button.gameObject.GetComponent<UnityEngine.EventSystems.EventTrigger>();
        if (trigger == null)
        {
            trigger = tower.button.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        }

        // Pointer Enter
        var entryEnter = new UnityEngine.EventSystems.EventTrigger.Entry
        {
            eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter
        };
        entryEnter.callback.AddListener((data) => ShowTooltip(tower));
        trigger.triggers.Add(entryEnter);

        // Pointer Exit
        var entryExit = new UnityEngine.EventSystems.EventTrigger.Entry
        {
            eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit
        };
        entryExit.callback.AddListener((data) => HideTooltip());
        trigger.triggers.Add(entryExit);
    }

    public void SelectTower(TowerButton tower)
    {
        if (tower == null || tower.towerPrefab == null) return;

        // Check if enough mana
        if (GameLoop.Instance != null)
        {
            if (GameLoop.Instance.CurrentMana < tower.cost)
            {
                Debug.LogWarning($"Not enough mana! Need {tower.cost}, have {GameLoop.Instance.CurrentMana}");
                // TODO: Show "Not enough mana" feedback
                PlayErrorSound();
                return;
            }
        }

        // If selecting same tower again, deselect
        if (selectedTower == tower)
        {
            CancelSelection();
            return;
        }

        selectedTower = tower;
        Debug.Log($"Selected {tower.towerName} for placement (Cost: {tower.cost})");

        // Update selection visual
        UpdateSelectionVisual();

        // Notify InputSystemHandler
        if (InputSystemHandler.Instance != null)
        {
            InputSystemHandler.Instance.SetSelectedPrefab(tower.towerPrefab);
        }

        PlaySelectSound();
    }

    public void CancelSelection()
    {
        if (selectedTower == null) return;

        selectedTower = null;

        // Hide selection indicator
        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);

        // Reset button colors
        UpdateSelectionVisual();

        // Notify InputSystemHandler
        if (InputSystemHandler.Instance != null)
        {
            InputSystemHandler.Instance.SetSelectedPrefab(null);
        }

        Debug.Log("Tower selection cancelled");
    }

    private void UpdateSelectionVisual()
    {
        // Update button backgrounds
        for (int i = 0; i < towerButtons.Length; i++)
        {
            if (buttonBackgrounds[i] != null)
            {
                bool isSelected = towerButtons[i] == selectedTower;
                buttonBackgrounds[i].color = isSelected ? selectedColor : normalColor;
            }
        }

        // Update selection indicator
        if (selectionIndicator != null && selectedTower != null)
        {
            selectionIndicator.SetActive(true);
            selectionIndicator.transform.SetParent(selectedTower.button.transform, false);
            selectionIndicator.transform.SetAsFirstSibling(); // Behind button
        }
        else if (selectionIndicator != null)
        {
            selectionIndicator.SetActive(false);
        }
    }

    private void UpdateButtonStates()
    {
        if (GameLoop.Instance == null) return;

        int currentMana = GameLoop.Instance.CurrentMana;

        foreach (var towerBtn in towerButtons)
        {
            if (towerBtn.button == null) continue;

            bool canAfford = currentMana >= towerBtn.cost;
            towerBtn.button.interactable = canAfford;

            // Visual feedback - làm mờ icon nếu không đủ tiền
            if (towerBtn.iconImage != null)
            {
                Color iconColor = canAfford ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.5f);
                towerBtn.iconImage.color = iconColor;
            }

            // Update cost text color
            if (towerBtn.costText != null)
            {
                towerBtn.costText.color = canAfford ? Color.white : Color.red;
            }
        }
    }

    private void ShowTooltip(TowerButton tower)
    {
        if (tooltipPanel == null) return;

        tooltipPanel.SetActive(true);

        if (tooltipNameText != null)
            tooltipNameText.text = tower.towerName;

        if (tooltipDescText != null)
            tooltipDescText.text = tower.description;

        if (tooltipCostText != null)
            tooltipCostText.text = $"Cost: {tower.cost} Mana";

        // Position tooltip near button
        RectTransform tooltipRect = tooltipPanel.GetComponent<RectTransform>();
        if (tooltipRect != null && tower.button != null)
        {
            tooltipRect.position = tower.button.transform.position + Vector3.up * 100f;
        }
    }

    private void HideTooltip()
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    private void PlaySelectSound()
    {
        // TODO: Implement sound
        // AudioManager.Instance?.PlaySound("TowerSelect");
    }

    private void PlayErrorSound()
    {
        // TODO: Implement sound
        // AudioManager.Instance?.PlaySound("Error");
    }

    #region Public Getters

    public TowerButton GetSelectedTower()
    {
        return selectedTower;
    }

    public int GetTowerCost(GameObject towerPrefab)
    {
        foreach (var tower in towerButtons)
        {
            if (tower.towerPrefab == towerPrefab)
                return tower.cost;
        }
        return 0;
    }

    public bool HasTowerSelected()
    {
        return selectedTower != null;
    }

    #endregion
}

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controller cho Health Bar hiển thị trên units
/// Tự động update khi HP thay đổi
/// </summary>
public class HealthBarController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private HealthSystem healthSystem;

    [Header("Colors")]
    [SerializeField] private Color fullHealthColor = Color.green;
    [SerializeField] private Color midHealthColor = Color.yellow;
    [SerializeField] private Color lowHealthColor = Color.red;

    [Header("Thresholds")]
    [SerializeField] private float midHealthThreshold = 0.6f;
    [SerializeField] private float lowHealthThreshold = 0.3f;

    [Header("Settings")]
    [SerializeField] private bool hideWhenFull = false;
    [SerializeField] private bool alwaysFaceCamera = true;

    private Camera mainCamera;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        mainCamera = Camera.main;

        // Get or add CanvasGroup for fading
        canvasGroup = GetComponentInParent<CanvasGroup>();
        if (canvasGroup == null && hideWhenFull)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvasGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            }
        }

        // Auto-find components if not assigned
        if (fillImage == null)
        {
            fillImage = GetComponent<Image>();
        }

        if (healthSystem == null)
        {
            healthSystem = GetComponentInParent<HealthSystem>();
        }
    }

    void Update()
    {
        UpdateHealthBar();

        // if (alwaysFaceCamera && mainCamera != null)
        // {
        //     FaceCamera();
        // }
    }

    private void UpdateHealthBar()
    {
        if (healthSystem == null || fillImage == null) return;

        float healthPercent = healthSystem.GetHealthPercent();

        // Update fill amount
        fillImage.fillAmount = healthPercent;

        // Update color based on health percentage
        if (healthPercent > midHealthThreshold)
        {
            fillImage.color = fullHealthColor;
        }
        else if (healthPercent > lowHealthThreshold)
        {
            // Lerp between full and mid
            float t = (healthPercent - lowHealthThreshold) / (midHealthThreshold - lowHealthThreshold);
            fillImage.color = Color.Lerp(midHealthColor, fullHealthColor, t);
        }
        else
        {
            // Lerp between low and mid
            float t = healthPercent / lowHealthThreshold;
            fillImage.color = Color.Lerp(lowHealthColor, midHealthColor, t);
        }

        // Hide when full health
        if (hideWhenFull && canvasGroup != null)
        {
            canvasGroup.alpha = healthPercent >= 1f ? 0f : 1f;
        }
    }

    private void FaceCamera()
    {
        Transform canvasTransform = GetComponentInParent<Canvas>().transform;
        if (canvasTransform != null && mainCamera != null)
        {
            canvasTransform.rotation = Quaternion.LookRotation(
                canvasTransform.position - mainCamera.transform.position
            );
        }
    }

    /// <summary>
    /// Manually set fill amount (useful for testing)
    /// </summary>
    public void SetFillAmount(float amount)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Clamp01(amount);
        }
    }

    /// <summary>
    /// Set health bar visibility
    /// </summary>
    public void SetVisible(bool visible)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
        }
        else
        {
            gameObject.SetActive(visible);
        }
    }

    #region Editor Helper
    private void OnValidate()
    {
        // Auto-find components in editor
        if (fillImage == null)
        {
            fillImage = GetComponent<Image>();
        }

        if (healthSystem == null)
        {
            healthSystem = GetComponentInParent<HealthSystem>();
        }
    }
    #endregion
}

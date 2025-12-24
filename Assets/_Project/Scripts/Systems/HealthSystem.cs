using UnityEngine;

/// <summary>
/// Health System - Quản lý HP, damage, healing
/// </summary>
public class HealthSystem : MonoBehaviour, IHealth
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("UI")]
    [SerializeField] private bool showHealthBar = true;
    [SerializeField] private Transform healthBarTransform;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // Hàm khởi tạo để đồng bộ chỉ số từ EnemyBase/HeroBase
    public void Initialize(float maxHp, float currentHp)
    {
        maxHealth = maxHp;
        currentHealth = currentHp;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log($"{gameObject.name} healed {amount}. Health: {currentHealth}/{maxHealth}");

        UpdateHealthBar();
    }

    public void Die()
    {
        Debug.Log($"{gameObject.name} died!");

        // Trigger death events
        // TODO: Play death animation
        // TODO: Drop loot/resources

        Destroy(gameObject);
    }

    private void UpdateHealthBar()
    {
        if (!showHealthBar || healthBarTransform == null) return;

        // Update health bar scale/fill
        float healthPercent = currentHealth / maxHealth;
        // healthBarTransform.localScale = new Vector3(healthPercent, 1f, 1f);
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }
}

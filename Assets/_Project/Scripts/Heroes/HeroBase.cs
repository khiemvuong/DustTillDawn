using UnityEngine;

/// <summary>
/// Base class cho tất cả Heroes trong game
/// Các hero cụ thể sẽ kế thừa từ class này
/// </summary>
public abstract class HeroBase : MonoBehaviour
{
    [Header("Hero Stats")]
    [SerializeField] protected string heroName;
    [SerializeField] protected float maxHealth = 500f;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected float attackDamage = 20f;
    [SerializeField] protected float attackRange = 1f;
    [SerializeField] protected float attackRate = 1f;

    [Header("Components")]
    protected Rigidbody2D rb;
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;

    [Header("Combat")]
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask enemyLayers;
    protected float nextAttackTime = 0f;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }

        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        HandleInput();
        UpdateAnimations();
    }

    protected virtual void FixedUpdate()
    {
        Move();
    }

    #region Abstract Methods - Phải được implement bởi các hero cụ thể

    /// <summary>
    /// Kỹ năng đặc biệt của hero
    /// </summary>
    public abstract void UseSpecialAbility();

    /// <summary>
    /// Xử lý input riêng của hero
    /// </summary>
    protected abstract void HandleInput();

    #endregion

    #region Virtual Methods - Có thể override nếu cần

    protected virtual void Move()
    {
        // Logic di chuyển cơ bản
    }

    protected virtual void Attack()
    {
        if (Time.time < nextAttackTime) return;
        if (attackPoint == null) return;

        // Phát hiện kẻ địch trong phạm vi
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayers
        );

        // Gây sát thương
        foreach (Collider2D enemy in hitEnemies)
        {
            // Try to get EnemyBase component to deal damage
            EnemyBase enemyScript = enemy.GetComponent<EnemyBase>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(attackDamage);
                Debug.Log($"⚔️ {heroName} hit {enemy.name} for {attackDamage} damage!");
            }
        }

        nextAttackTime = Time.time + 1f / attackRate;
    }

    protected virtual void UpdateAnimations()
    {
        // Override trong class con để update animations
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"{heroName} took {damage} damage. Health: {currentHealth}/{maxHealth}");
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{heroName} died!");
        // TODO: Implement death logic
        gameObject.SetActive(false);
    }

    #endregion

    #region Gizmos
    protected virtual void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
    #endregion
}

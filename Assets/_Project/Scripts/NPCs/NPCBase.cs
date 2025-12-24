using UnityEngine;

/// <summary>
/// Base class cho tất cả NPCs/Towers trong game
/// </summary>
public abstract class NPCBase : MonoBehaviour
{
    [Header("NPC Stats")]
    [SerializeField] protected string npcName;
    [SerializeField] protected float maxHealth = 200f;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float attackDamage = 15f;
    [SerializeField] protected float attackRange = 5f;
    [SerializeField] protected float attackRate = 1f;
    [SerializeField] protected int cost = 100;

    [Header("Detection")]
    [SerializeField] protected LayerMask targetLayers;
    [SerializeField] protected float detectionRange = 8f;

    [Header("Components")]
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;

    protected Transform currentTarget;
    protected float nextAttackTime = 0f;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        if (currentTarget == null || !IsTargetInRange(currentTarget))
        {
            FindTarget();
        }

        if (currentTarget != null && IsTargetInRange(currentTarget))
        {
            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    #region Target Management

    protected virtual void FindTarget()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, detectionRange, targetLayers);

        if (targets.Length > 0)
        {
            // Tìm target gần nhất
            float minDistance = float.MaxValue;
            Transform nearestTarget = null;

            foreach (Collider2D target in targets)
            {
                float distance = Vector2.Distance(transform.position, target.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestTarget = target.transform;
                }
            }

            currentTarget = nearestTarget;
        }
        else
        {
            currentTarget = null;
        }
    }

    protected bool IsTargetInRange(Transform target)
    {
        if (target == null) return false;
        float distance = Vector2.Distance(transform.position, target.position);
        return distance <= attackRange;
    }

    #endregion

    #region Combat

    protected abstract void Attack();

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{npcName} destroyed!");
        // TODO: Drop resources, play death animation
        Destroy(gameObject);
    }

    #endregion

    #region Upgrade System

    public virtual void Upgrade()
    {
        // TODO: Implement upgrade logic
        attackDamage *= 1.5f;
        attackRate *= 1.2f;
        Debug.Log($"{npcName} upgraded!");
    }

    #endregion

    #region Gizmos

    protected virtual void OnDrawGizmosSelected()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    #endregion
}

using UnityEngine;

/// <summary>
/// Dragon Nightmare Boss - Rồng ác mộng
/// Đặc điểm: Tấn công nhanh, có khả năng bay và tấn công từ xa
/// Phase system: Normal → Enraged (dưới 50% HP)
/// </summary>
public class DragonNightmare : EnemyBase
{
    [Header("Nightmare Abilities")]
    [SerializeField] private float fireBreathDamage = 25f;
    [SerializeField] private float fireBreathRange = 5f;
    [SerializeField] private float fireBreathCooldown = 5f;
    [SerializeField] private GameObject fireBreathPrefab;

    [Header("Boss Phases")]
    [SerializeField] private float enrageHealthPercent = 0.5f; // 50% HP
    [SerializeField] private float enrageSpeedMultiplier = 1.5f;
    [SerializeField] private float enrageDamageMultiplier = 1.3f;

    [Header("Attack Combo")]
    [SerializeField] private int attacksBeforeSpecial = 3; // Sau 3 đòn thường → special

    [Header("Fire Breath Position")]
    [SerializeField] private Vector2 fireBreathOffset = new Vector2(-1.5f, 1f); 
    [SerializeField] private float fireBreathAngle = 60f; // Góc phun (cone)

    private float nextFireBreathTime;
    private int consecutiveAttacks = 0;
    private bool isEnraged = false;
    private float baseSpeed;
    private float baseDamage;

    protected override void Awake()
    {
        base.Awake();

        // Boss stats
        enemyName = "Dragon Nightmare";
        isBoss = true;
        maxHealth = 500f;
        currentHealth = maxHealth;
        attackDamage = 30f;
        moveSpeed = 3f;
        attackRange = 3.5f; // Boss có tầm đánh xa hơn lính thường
        goldReward = 100;
        manaReward = 50;

        // Save base stats for enrage
        baseSpeed = moveSpeed;
        baseDamage = attackDamage;
    }

    protected override void Update()
    {
        base.Update();

        if (isDead) return;

        // Check enrage state
        CheckEnragePhase();

        // Fire Breath - chỉ dùng khi:
        // 1. Đang attacking
        // 2. Cooldown ready
        // 3. Có targets trong tầm
        if (currentState == EnemyState.Attacking && Time.time >= nextFireBreathTime)
        {
            TryUseFireBreath();
        }
    }

    #region Phase System
    private void CheckEnragePhase()
    {
        float healthPercent = currentHealth / maxHealth;

        if (!isEnraged && healthPercent <= enrageHealthPercent)
        {
            EnterEnragePhase();
        }
    }

    private void EnterEnragePhase()
    {
        isEnraged = true;

        // Tăng stats
        moveSpeed = baseSpeed * enrageSpeedMultiplier;
        attackDamage = baseDamage * enrageDamageMultiplier;

        // Visual effects
        if (animator != null)
        {
            animator.SetTrigger("scream"); // Theo yêu cầu
        }

        Debug.Log($"<color=red>💢 [{enemyName}] ENRAGED! Speed x{enrageSpeedMultiplier}, Damage x{enrageDamageMultiplier}!</color>");
    }
    #endregion

    #region Fire Breath
    private void TryUseFireBreath()
    {
        // Vị trí miệng rồng (bên trái sprite)
        bool facingLeft = transform.localScale.x < 0;
        Vector2 breathOffset = new Vector2(
            facingLeft ? -fireBreathOffset.x : fireBreathOffset.x,
            fireBreathOffset.y
        );
        Vector2 breathPosition = (Vector2)transform.position + breathOffset;

        // Hướng phun lửa (về phía đang nhìn)
        Vector2 breathDirection = facingLeft ? Vector2.left : Vector2.right;

        // Check targets trong cone phía trước
        Collider2D[] allTargets = Physics2D.OverlapCircleAll(
            breathPosition,
            fireBreathRange,
            LayerMask.GetMask("Tower", "Hero")
        );

        // Lọc chỉ lấy targets ở PHÍA TRƯỚC (trong cone)
        System.Collections.Generic.List<Collider2D> targetsInCone = new System.Collections.Generic.List<Collider2D>();
        foreach (Collider2D target in allTargets)
        {
            Vector2 dirToTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(breathDirection, dirToTarget); // Góc đầy đủ giữa 2 vector

            // Chỉ tấn công targets trong góc cone (ví dụ 60 độ)
            if (angle < fireBreathAngle / 2.0f) // Phải chia 2 vì Angle trả về góc tổng
            {
                targetsInCone.Add(target);
            }
        }

        if (targetsInCone.Count == 0)
        {
            // Không có ai ở phía trước → không waste cooldown
            return;
        }

        UseFireBreath(targetsInCone.ToArray(), breathPosition);
    }

    private void UseFireBreath(Collider2D[] targets, Vector2 breathPosition)
    {
        Debug.Log($"<color=orange>[{enemyName}] 🔥🔥🔥 FIRE BREATH!</color>");

        // Trigger SCREAM animation cho Fire Breath
        if (animator != null)
        {
            animator.SetTrigger("scream"); // Theo yêu cầu: scream ra hiệu ứng lửa
        }

        Debug.Log($"<color=orange>[{enemyName}] Fire Breath hits {targets.Length} targets!</color>");

        foreach (Collider2D target in targets)
        {
            HealthSystem targetHealth = target.GetComponent<HealthSystem>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(fireBreathDamage);
                Debug.Log($"<color=orange>  💥 {target.name} takes {fireBreathDamage} fire damage!</color>");
            }
        }

        // Spawn fire breath VFX tại vị trí miệng rồng
        if (fireBreathPrefab != null)
        {
            bool facingLeft = transform.localScale.x < 0;
            Quaternion rotation = Quaternion.Euler(0, 0, facingLeft ? 180 : 0);
            Instantiate(fireBreathPrefab, breathPosition, rotation);
        }

        nextFireBreathTime = Time.time + fireBreathCooldown;
        consecutiveAttacks = 0; // Reset combo

        Debug.Log($"<color=cyan>[{enemyName}] Fire Breath cooldown: {fireBreathCooldown}s</color>");
    }
    #endregion

    #region Combat
    protected override void PlayAttackAnimation()
    {
        if (animator == null) return;

        consecutiveAttacks++;

        // Sau một số đòn thường → Force fire breath nếu có thể
        if (consecutiveAttacks >= attacksBeforeSpecial && Time.time >= nextFireBreathTime)
        {
            TryUseFireBreath();
            return;
        }

        // Attack combo: Basic → Claw → Horn → Basic...
        // Rotate thay vì random để predictable hơn
        currentAttackType = consecutiveAttacks % 3;

        animator.SetInteger("AttackType", currentAttackType);
        animator.SetTrigger("Attack");

        string[] attackNames = { "Basic Attack", "Claw Attack", "Horn Attack" };
        string attackName = attackNames[currentAttackType];

        Debug.Log($"<color=red>[{enemyName}] 🗡️ {attackName} (Combo: {consecutiveAttacks})</color>");
    }

    public override void TakeDamage(float damage)
    {
        if (isDead) return;

        // Enraged boss takes slightly less damage (armor buff)
        float finalDamage = isEnraged ? damage * 0.9f : damage;

        base.TakeDamage(finalDamage);

        // Boss reaction to damage
        if (!isDead && animator != null)
        {
            // Random chance để defend thay vì getHit
            if (Random.value > 0.7f)
            {
                animator.SetTrigger("defend");
                Debug.Log($"<color=yellow>[{enemyName}] 🛡️ Defended!</color>");
            }
        }

        if (isEnraged && finalDamage != damage)
        {
            Debug.Log($"<color=purple>[{enemyName}] Reduced {damage - finalDamage:F0} damage (Enraged Armor)</color>");
        }
    }
    #endregion

    #region Animations
    protected override void UpdateAnimations()
    {
        // Logic animation cơ bản (Sleep, walk) đã được xử lý ở lớp cha EnemyBase.
        // Chúng ta chỉ cần gọi nó để áp dụng logic di chuyển và ngủ mới.
        base.UpdateAnimations();

        // Khi tấn công, đảm bảo animation 'walk' bị tắt.
        // Logic này đã được xử lý trong HandleAttackingState của EnemyBase
        // bằng cách set linearVelocity = 0, nên base.UpdateAnimations() sẽ tự động tắt 'walk'.
        if (currentState == EnemyState.Attacking)
        {
            // Có thể thêm logic đặc biệt cho Dragon khi tấn công ở đây nếu cần.
        }
    }
    #endregion

    #region Death
    protected override void Die()
    {
        if (isDead) return;

        Debug.Log($"<color=purple>💀☠️ [{enemyName}] BOSS DEFEATED! ☠️💀</color>");

        // Stop everything
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // Epic death animation
        if (animator != null)
        {
            animator.SetTrigger("Death");
        }

        isDead = true;

        // Boss rewards
        GameLoop gameLoop = FindFirstObjectByType<GameLoop>();
        if (gameLoop != null)
        {
            gameLoop.AddMana(manaReward);
            Debug.Log($"<color=green>💰 Victory! +{manaReward} Mana, +{goldReward} Gold!</color>");
        }

        // Longer destroy time for boss
        Destroy(gameObject, 3f);
    }
    #endregion

    #region Gizmos
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        // Fire breath position và direction
        bool facingLeft = transform.localScale.x < 0;
        Vector2 breathOffset = new Vector2(
            facingLeft ? -fireBreathOffset.x : fireBreathOffset.x,
            fireBreathOffset.y
        );
        Vector3 breathPosition = transform.position + (Vector3)breathOffset;
        Vector3 breathDirection = facingLeft ? Vector3.left : Vector3.right;

        // Draw fire breath origin
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(breathPosition, 0.3f);

        // Draw fire breath cone
        Gizmos.color = isEnraged ? Color.red : new Color(1f, 0.5f, 0f, 0.3f);
        UnityEditor.Handles.color = Gizmos.color;

        // Tính các vector cho cạnh của hình nón
        Vector3 coneEdge1 = Quaternion.Euler(0, 0, fireBreathAngle / 2) * breathDirection;
        Vector3 coneEdge2 = Quaternion.Euler(0, 0, -fireBreathAngle / 2) * breathDirection;

        UnityEditor.Handles.DrawSolidArc(
            breathPosition,
            Vector3.forward,
            coneEdge2,
            fireBreathAngle,
            fireBreathRange
        );

        // Draw center line of cone
        Gizmos.color = Color.red;
        Gizmos.DrawRay(breathPosition, breathDirection * fireBreathRange);

        // Draw combo counter
        if (Application.isPlaying && !isDead)
        {
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * 2f,
                $"Combo: {consecutiveAttacks}/{attacksBeforeSpecial}\n" +
                $"{(isEnraged ? "⚡ ENRAGED" : "")}\n" +
                $"Facing: {(facingLeft ? "←" : "→")}"
            );
        }
    }
    #endregion
}

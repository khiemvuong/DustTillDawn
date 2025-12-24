using UnityEngine;

/// <summary>
/// Dragon Soul Eater Boss - Rồng nuốt linh hồn
/// Đặc điểm: Hút máu từ địch, tăng HP khi giết đơn vị
/// </summary>
public class DragonSoulEater : EnemyBase
{
    [Header("Soul Eater Abilities")]
    [SerializeField] private float lifeDrainAmount = 15f;
    [SerializeField] private float lifeDrainRange = 4f;
    [SerializeField] private float lifeDrainCooldown = 7f;
    [SerializeField] private float soulHealAmount = 50f; // Heal khi giết địch

    private float nextLifeDrainTime;

    protected override void Awake()
    {
        base.Awake();

        // Boss stats
        enemyName = "Dragon Soul Eater";
        isBoss = true;
        maxHealth = 600f;
        currentHealth = maxHealth;
        attackDamage = 25f;
        moveSpeed = 2.5f;
        goldReward = 120;
        manaReward = 60;
    }

    protected override void Update()
    {
        base.Update();

        if (isDead) return;

        // Special ability - Life Drain
        if (Time.time >= nextLifeDrainTime)
        {
            UseLifeDrain();
        }
    }

    private void UseLifeDrain()
    {
        Debug.Log($"{enemyName} uses Life Drain!");

        // Tìm tất cả units trong tầm để hút máu
        Collider2D[] targets = Physics2D.OverlapCircleAll(
            transform.position,
            lifeDrainRange,
            LayerMask.GetMask("Tower", "Hero")
        );

        float totalDrained = 0f;

        foreach (Collider2D target in targets)
        {
            HealthSystem targetHealth = target.GetComponent<HealthSystem>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(lifeDrainAmount);
                totalDrained += lifeDrainAmount;
                Debug.Log($"Life Drain hit {target.name} for {lifeDrainAmount} damage!");
            }
        }

        // Heal based on drained health
        if (totalDrained > 0)
        {
            HealSelf(totalDrained * 0.5f); // Heal 50% of drained health
        }

        nextLifeDrainTime = Time.time + lifeDrainCooldown;
    }

    private void HealSelf(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        if (healthSystem != null)
        {
            healthSystem.Heal(amount);
        }

        Debug.Log($"{enemyName} healed {amount}. Health: {currentHealth}/{maxHealth}");
    }

    protected override void Die()
    {
        // Soul Eater không chết dễ - heal một lần cuối
        if (currentHealth <= 0 && !isDead)
        {
            Debug.Log($"{enemyName} activates Soul Resurrection!");
            HealSelf(soulHealAmount);

            // Nếu vẫn chết thì mới thực sự chết
            if (currentHealth <= 0)
            {
                base.Die();
            }
        }
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        // Life drain range
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, lifeDrainRange);
    }
}

using UnityEngine;

/// <summary>
/// Dragon Terror Bringer Boss - Rồng mang kinh hoàng
/// Đặc điểm: Gây slow cho towers, tăng damage theo thời gian
/// </summary>
public class DragonTerrorBringer : EnemyBase
{
    [Header("Terror Abilities")]
    [SerializeField] private float terrorWaveDamage = 20f;
    [SerializeField] private float terrorWaveRange = 6f;
    [SerializeField] private float terrorWaveCooldown = 8f;
    [SerializeField] private float slowEffect = 0.5f; // Slow 50%
    [SerializeField] private float slowDuration = 3f;
    [SerializeField] private float rageMultiplier = 0.1f; // Tăng 10% damage mỗi lần bị đánh
    
    private float nextTerrorWaveTime;
    private int timesHit = 0;
    
    protected override void Awake()
    {
        base.Awake();
        
        // Boss stats
        enemyName = "Dragon Terror Bringer";
        isBoss = true;
        maxHealth = 700f;
        currentHealth = maxHealth;
        attackDamage = 35f;
        moveSpeed = 2f;
        goldReward = 150;
        manaReward = 70;
    }
    
    protected override void Update()
    {
        base.Update();
        
        if (isDead) return;
        
        // Special ability - Terror Wave
        if (Time.time >= nextTerrorWaveTime)
        {
            UseTerrorWave();
        }
    }
    
    private void UseTerrorWave()
    {
        Debug.Log($"{enemyName} unleashes Terror Wave!");
        
        // Gây damage và slow cho tất cả towers/heroes trong tầm
        Collider2D[] targets = Physics2D.OverlapCircleAll(
            transform.position, 
            terrorWaveRange, 
            LayerMask.GetMask("Tower", "Hero")
        );
        
        foreach (Collider2D target in targets)
        {
            // Damage
            HealthSystem targetHealth = target.GetComponent<HealthSystem>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(terrorWaveDamage);
                Debug.Log($"Terror Wave hit {target.name} for {terrorWaveDamage} damage!");
            }
            
            // TODO: Apply slow effect
            // SlowEffect slowEffect = target.GetComponent<SlowEffect>();
            // if (slowEffect != null)
            // {
            //     slowEffect.ApplySlow(slowEffect, slowDuration);
            // }
        }
        
        // TODO: Spawn terror wave VFX
        
        nextTerrorWaveTime = Time.time + terrorWaveCooldown;
    }
    
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        
        // Tăng sức mạnh khi bị đánh (rage system)
        timesHit++;
        float damageBoost = 1 + (timesHit * rageMultiplier);
        attackDamage = 35f * damageBoost;
        
        Debug.Log($"{enemyName} enraged! Damage increased to {attackDamage}");
    }
    
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Terror wave range
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, terrorWaveRange);
    }
}

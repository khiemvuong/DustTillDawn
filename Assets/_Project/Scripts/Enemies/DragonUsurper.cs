using UnityEngine;

/// <summary>
/// Dragon Usurper Boss - Rồng cướp đoạt
/// Đặc điểm: Triệu hồi minions, có armor cao
/// </summary>
public class DragonUsurper : EnemyBase
{
    [Header("Usurper Abilities")]
    [SerializeField] private GameObject minionPrefab;
    [SerializeField] private int minionsPerSummon = 3;
    [SerializeField] private float summonCooldown = 10f;
    [SerializeField] private float armorReduction = 0.3f; // Giảm 30% damage nhận vào
    [SerializeField] private float commandAuraDamage = 1.2f; // Tăng 20% damage cho minions
    [SerializeField] private float commandAuraRange = 8f;
    
    private float nextSummonTime;
    
    protected override void Awake()
    {
        base.Awake();
        
        // Boss stats
        enemyName = "Dragon Usurper";
        isBoss = true;
        maxHealth = 800f;
        currentHealth = maxHealth;
        attackDamage = 40f;
        moveSpeed = 1.5f;
        goldReward = 200;
        manaReward = 100;
    }
    
    protected override void Update()
    {
        base.Update();
        
        if (isDead) return;
        
        // Special ability - Summon Minions
        if (Time.time >= nextSummonTime)
        {
            SummonMinions();
        }
        
        // Buff nearby minions
        ApplyCommandAura();
    }
    
    private void SummonMinions()
    {
        if (minionPrefab == null)
        {
            Debug.LogWarning($"{enemyName} missing minion prefab!");
            return;
        }
        
        Debug.Log($"{enemyName} summons {minionsPerSummon} minions!");
        
        for (int i = 0; i < minionsPerSummon; i++)
        {
            // Spawn minions xung quanh boss
            Vector2 spawnOffset = Random.insideUnitCircle * 2f;
            Vector3 spawnPosition = transform.position + new Vector3(spawnOffset.x, spawnOffset.y, 0);
            
            GameObject minion = Instantiate(minionPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"Minion spawned at {spawnPosition}");
        }
        
        nextSummonTime = Time.time + summonCooldown;
    }
    
    private void ApplyCommandAura()
    {
        // Buff tất cả minions trong tầm
        Collider2D[] minions = Physics2D.OverlapCircleAll(
            transform.position, 
            commandAuraRange, 
            LayerMask.GetMask("Enemy")
        );
        
        foreach (Collider2D minion in minions)
        {
            if (minion.gameObject == gameObject) continue; // Skip self
            
            EnemyBase enemy = minion.GetComponent<EnemyBase>();
            if (enemy != null && !enemy.IsBoss())
            {
                // TODO: Apply damage buff
                // enemy.SetDamageMutiplier(commandAuraDamage);
            }
        }
    }
    
    public override void TakeDamage(float damage)
    {
        // Giảm damage nhận vào nhờ armor
        float reducedDamage = damage * (1 - armorReduction);
        base.TakeDamage(reducedDamage);
        
        Debug.Log($"{enemyName} armor reduced damage from {damage} to {reducedDamage}");
    }
    
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Command aura range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, commandAuraRange);
    }
}

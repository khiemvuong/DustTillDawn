using UnityEngine;

/// <summary>
/// Braum Tower - Tanker phòng thủ với khả năng shield
/// Attack type: Melee
/// </summary>
public class BraumTower : NPCBase
{
    [Header("Braum Specific")]
    [SerializeField] private float shieldDuration = 3f;
    [SerializeField] private float shieldCooldown = 10f;
    [SerializeField] private float damageReduction = 0.5f; // 50% giảm damage khi shield active

    private bool isShieldActive = false;
    private float shieldTimer = 0f;
    private float nextShieldTime = 0f;

    protected override void Update()
    {
        base.Update();

        // Shield management
        if (isShieldActive)
        {
            shieldTimer += Time.deltaTime;
            if (shieldTimer >= shieldDuration)
            {
                DeactivateShield();
            }
        }
        else if (currentHealth < maxHealth * 0.5f && Time.time >= nextShieldTime)
        {
            ActivateShield();
        }
    }

    protected override void Attack()
    {
        if (currentTarget == null) return;

        // Melee attack
        float distance = Vector2.Distance(transform.position, currentTarget.position);
        if (distance <= attackRange)
        {
            Debug.Log($"Braum attacked {currentTarget.name} with {attackDamage} damage");
            // TODO: Apply damage to target
            // currentTarget.GetComponent<IHealth>()?.TakeDamage(attackDamage);
        }
    }

    public override void TakeDamage(float damage)
    {
        float finalDamage = isShieldActive ? damage * (1 - damageReduction) : damage;
        base.TakeDamage(finalDamage);
        Debug.Log($"Braum took {finalDamage} damage (Shield: {isShieldActive})");
    }

    private void ActivateShield()
    {
        isShieldActive = true;
        shieldTimer = 0f;
        Debug.Log("Braum activated shield!");
        // TODO: Play shield animation/VFX
    }

    private void DeactivateShield()
    {
        isShieldActive = false;
        nextShieldTime = Time.time + shieldCooldown;
        Debug.Log("Braum's shield deactivated");
    }
}

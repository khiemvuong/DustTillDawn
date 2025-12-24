using UnityEngine;

/// <summary>
/// Controller cho Yasuo - Kiếm sĩ gió
/// Kỹ năng: Dash nhanh, gây sát thương AoE
/// </summary>
public class YasuoController : HeroBase
{
    [Header("Yasuo Specific")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private float dashCooldown = 0.5f;
    [SerializeField] private float windSlashDamage = 50f;
    [SerializeField] private float windSlashRange = 3f;

    private Vector2 movement;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float nextDashTime = 0f;

    protected override void HandleInput()
    {
        if (!isDashing)
        {
            // Di chuyển thông thường
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
        }

        // Tấn công thông thường
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }

        // Dash (E)
        if (Input.GetKeyDown(KeyCode.E) && Time.time >= nextDashTime && !isDashing)
        {
            StartDash();
        }

        // Wind Slash - Kỹ năng đặc biệt (Q)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UseSpecialAbility();
        }
    }

    protected override void Move()
    {
        if (rb == null) return;

        if (isDashing)
        {
            // Dash movement
            dashTimer += Time.fixedDeltaTime;
            if (dashTimer >= dashDuration)
            {
                isDashing = false;
                dashTimer = 0f;
            }
        }
        else
        {
            // Normal movement
            rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
        }
    }

    private void StartDash()
    {
        if (movement.magnitude < 0.1f) return; // Không dash nếu không có hướng

        isDashing = true;
        dashTimer = 0f;
        nextDashTime = Time.time + dashCooldown;

        // Dash về hướng di chuyển
        Vector2 dashDirection = movement.normalized;
        rb.linearVelocity = dashDirection * dashSpeed;

        Debug.Log("Yasuo dashed!");
    }

    public override void UseSpecialAbility()
    {
        // Wind Slash - AoE damage phía trước
        Vector2 direction = movement.magnitude > 0.1f ? movement.normalized : Vector2.right;
        Vector2 slashPosition = (Vector2)transform.position + direction * windSlashRange * 0.5f;

        // Tìm tất cả địch trong phạm vi
        Collider2D[] hits = Physics2D.OverlapCircleAll(slashPosition, windSlashRange, enemyLayers);

        foreach (Collider2D hit in hits)
        {
            Debug.Log($"Yasuo's Wind Slash hit {hit.name} for {windSlashDamage} damage!");

            EnemyBase enemy = hit.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(windSlashDamage);
            }
        }

        // TODO: Play animation and VFX
    }

    protected override void UpdateAnimations()
    {
        if (animator == null) return;

        // TODO: Update animator parameters
        // animator.SetFloat("Speed", movement.magnitude);
        // animator.SetBool("IsDashing", isDashing);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        // Vẽ phạm vi Wind Slash
        Gizmos.color = Color.cyan;
        Vector2 direction = movement.magnitude > 0.1f ? movement.normalized : Vector2.right;
        Vector2 slashPosition = (Vector2)transform.position + direction * windSlashRange * 0.5f;
        Gizmos.DrawWireSphere(slashPosition, windSlashRange);
    }
}

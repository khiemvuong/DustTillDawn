using UnityEngine;

/// <summary>
/// Base class cho tất cả enemies
/// Kế thừa để tạo các loại enemy khác nhau
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy Info")]
    [SerializeField] protected string enemyName = "Enemy";
    [SerializeField] protected bool isBoss = false;

    [Header("Stats")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 1.5f; // Bán kính của vùng tấn công từ attackPoint
    [SerializeField] protected float attackRate = 1f; // Attacks per second

    // Enemy states
    protected enum EnemyState { Sleeping, Idle, Chasing, Attacking }
    protected EnemyState currentState = EnemyState.Sleeping;
    protected int currentAttackType = 0; // 0=Basic, 1=Claw, 2=Horn

    [Header("Rewards")]
    [SerializeField] protected int goldReward = 10;
    [SerializeField] protected int manaReward = 5;

    [Header("References")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected Rigidbody2D rb;

    // State
    protected Transform targetBase; // Base cần tấn công
    protected Transform currentTarget; // Target hiện tại (hero hoặc base)
    protected Vector3 targetOffset = Vector3.zero; // Offset để target vào giữa
    protected float nextAttackTime;
    protected bool isAttacking = false;
    protected bool isDead = false;
    protected float lastStateChangeTime;

    [Header("Targeting")]
    [SerializeField] protected float heroDetectionRange = 15f; // Tăng tầm phát hiện hero
    [SerializeField] protected LayerMask heroLayer; // Layer của heroes
    [SerializeField] protected bool prioritizeHeroes = true; // Ưu tiên đuổi hero

    [Header("Combat")]
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask targetLayers; // Layer của mục tiêu (Hero, PlayerBase)

    // Components
    protected HealthSystem healthSystem;

    #region Unity Lifecycle
    protected virtual void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError($"{gameObject.name} missing Rigidbody2D component!");
        }

        // Setup health system
        healthSystem = GetComponent<HealthSystem>();
        if (healthSystem == null)
        {
            healthSystem = gameObject.AddComponent<HealthSystem>();
        }

        currentHealth = maxHealth;

        // Đồng bộ máu sang HealthSystem để Tower/Projectile đọc đúng số liệu
        healthSystem.Initialize(maxHealth, currentHealth);
    }

    protected virtual void Start()
    {
        // Tìm base của người chơi
        GameObject playerBase = GameObject.FindGameObjectWithTag("PlayerBase");
        if (playerBase != null)
        {
            targetBase = playerBase.transform;
        }

        // Setup hero layer nếu chưa có
        if (heroLayer == 0)
        {
            heroLayer = LayerMask.GetMask("Hero");
        }

        // Setup target layers nếu chưa có
        if (targetLayers == 0)
        {
            targetLayers = LayerMask.GetMask("Hero", "PlayerBase");
        }

        // Start in Idle state (Entry -> Idle)
        ChangeState(EnemyState.Idle);
        lastStateChangeTime = Time.time;

        // --- Kiểm tra lỗi cấu hình AttackPoint ---
        if (attackPoint != null)
        {
            Collider2D col = attackPoint.GetComponent<Collider2D>();
            if (col != null && !col.isTrigger)
            {
                Debug.LogWarning($"⚠️ CẢNH BÁO: {enemyName} có Collider cứng trên AttackPoint! Đây là lý do Hero bị chặn. Hãy xóa Collider trên AttackPoint hoặc tick chọn 'Is Trigger'.");
            }
        }
    }
    protected virtual void Update()
    {
        if (isDead) return;

        // Tìm target và update state
        FindTargetAndUpdateState();

        // Execute current state behavior
        switch (currentState)
        {
            case EnemyState.Sleeping:
                HandleSleepState();
                break;

            case EnemyState.Idle:
                HandleIdleState();
                break;

            case EnemyState.Chasing:
                HandleChasingState();
                break;

            case EnemyState.Attacking:
                HandleAttackingState();
                break;
        }

        UpdateAnimations();
    }
    #endregion

    #region Targeting & State Management
    protected virtual void FindTargetAndUpdateState()
    {
        Transform previousTarget = currentTarget;
        currentTarget = null;
        targetOffset = Vector3.zero;

        if (prioritizeHeroes)
        {
            // Tìm hero gần nhất trong phạm vi
            Collider2D[] heroes = Physics2D.OverlapCircleAll(transform.position, heroDetectionRange, heroLayer);

            if (heroes.Length > 0)
            {
                Transform closestHero = null;
                float closestDistance = Mathf.Infinity;

                foreach (Collider2D hero in heroes)
                {
                    float distance = Vector2.Distance(transform.position, hero.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestHero = hero.transform;
                    }
                }

                if (closestHero != null)
                {
                    currentTarget = closestHero;
                    // Target vào giữa người (offset Y lên một chút)
                    targetOffset = new Vector3(0, 0.5f, 0);

                    if (previousTarget != closestHero)
                    {
                        Debug.Log($"<color=cyan>[{enemyName}] Detected hero: {closestHero.name} at {closestDistance:F1} units</color>");
                    }
                }
            }
        }

        // Không có hero → target base
        if (currentTarget == null)
        {
            currentTarget = targetBase;
            targetOffset = Vector3.zero;
        }

        // Update state based on target
        UpdateStateBasedOnTarget();
    }

    protected virtual void UpdateStateBasedOnTarget()
    {
        if (currentTarget == null)
        {
            if (currentState != EnemyState.Sleeping)
            {
                ChangeState(EnemyState.Sleeping);
            }
            return;
        }

        float distanceToTarget = Vector2.Distance(transform.position, GetTargetPosition());

        // Logic chuyển state với vùng đệm (hysteresis) để tránh giật
        if (currentState == EnemyState.Chasing || currentState == EnemyState.Idle)
        {
            // Nếu đang đuổi và vào tầm đánh -> Tấn công
            if (distanceToTarget <= attackRange)
            {
                ChangeState(EnemyState.Attacking);
            }
        }
        else if (currentState == EnemyState.Attacking)
        {
            // Nếu đang tấn công và mục tiêu chạy ra xa khỏi tầm đánh (cộng thêm vùng đệm) -> Đuổi theo
            if (distanceToTarget > attackRange * 1.1f)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else if (currentState == EnemyState.Sleeping && currentTarget != null)
        {
            // Nếu đang ngủ và có mục tiêu -> Thức dậy (Idle)
            {
                ChangeState(EnemyState.Idle);
            }
        }
    }

    protected virtual void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;

        EnemyState oldState = currentState;
        currentState = newState;
        lastStateChangeTime = Time.time;

        // Log state changes
        string stateColor = newState switch
        {
            EnemyState.Sleeping => "gray",
            EnemyState.Idle => "white",
            EnemyState.Chasing => "yellow",
            EnemyState.Attacking => "red",
            _ => "white"
        };

        Debug.Log($"<color={stateColor}>[{enemyName}] State: {oldState} → {newState}</color>");

        // State enter logic
        OnStateEnter(newState);
    }

    protected virtual void OnStateEnter(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Sleeping:
                if (rb != null) rb.linearVelocity = Vector2.zero;
                isAttacking = false;
                Debug.Log($"<color=gray>[{enemyName}] 💤 No targets in range, going to sleep...</color>");
                break;

            case EnemyState.Idle:
                if (rb != null) rb.linearVelocity = Vector2.zero;
                isAttacking = false;
                break;

            case EnemyState.Chasing:
                isAttacking = false;
                if (currentTarget != null)
                {
                    string targetName = currentTarget == targetBase ? "Base" : currentTarget.name;
                    Debug.Log($"<color=yellow>[{enemyName}] 🏃 Chasing {targetName}!</color>");
                }
                break;

            case EnemyState.Attacking:
                if (rb != null) rb.linearVelocity = Vector2.zero;
                isAttacking = true;
                if (currentTarget != null)
                {
                    string targetName = currentTarget == targetBase ? "Base" : currentTarget.name;
                    Debug.Log($"<color=red>[{enemyName}] ⚔️ Engaging {targetName} in combat!</color>");
                }
                break;
        }
    }

    protected Vector3 GetTargetPosition()
    {
        if (currentTarget == null) return transform.position;
        return currentTarget.position + targetOffset;
    }
    #endregion

    #region State Handlers
    protected virtual void HandleSleepState()
    {
        // Just sleep, waiting for targets
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    protected virtual void HandleIdleState()
    {
        // Brief idle before chasing
        if (Time.time - lastStateChangeTime > 0.5f)
        {
            if (currentTarget != null)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
    }

    protected virtual void HandleChasingState()
    {
        if (currentTarget == null)
        {
            ChangeState(EnemyState.Sleeping);
            return;
        }

        MoveTowardsTarget();
    }

    protected virtual void HandleAttackingState()
    {
        if (currentTarget == null)
        {
            ChangeState(EnemyState.Sleeping);
            return;
        }

        // Stop moving
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // Face target
        FaceTarget();

        // Attack
        Attack();
    }
    #endregion

    #region Movement
    protected virtual void MoveTowardsTarget()
    {
        if (currentTarget == null || rb == null) return;
        
        // --- Refactor: Di chuyển theo phương X về phía mục tiêu ---
        Vector3 targetPos = GetTargetPosition();
        float xDirection = targetPos.x - transform.position.x;

        // Chỉ di chuyển khi khoảng cách đủ lớn để tránh rung lắc tại chỗ
        if (Mathf.Abs(xDirection) > 0.5f) // 0.5f là một ngưỡng nhỏ
        {
            Vector2 moveDirection = new Vector2(Mathf.Sign(xDirection), 0);
            rb.linearVelocity = moveDirection * moveSpeed;
            FaceDirection(moveDirection);
        }
    }

    protected virtual void FaceTarget()
    {
        if (currentTarget == null) return;

        Vector3 targetPos = GetTargetPosition();
        Vector2 direction = (targetPos - transform.position).normalized;
        FaceDirection(direction);
    }

    protected virtual void FaceDirection(Vector2 direction)
    {
        // Flip sprite based on direction
        if (direction.x < -0.1f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x > 0.1f)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    #endregion

    #region Combat
    protected virtual void Attack()
    {
        if (Time.time < nextAttackTime) return;

        // Dừng di chuyển khi đánh
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Trigger attack animation
        PlayAttackAnimation();

        // Apply damage
        DealDamageInAttackArea();

        nextAttackTime = Time.time + 1f / attackRate;
    }

    /// <summary>
    /// Gây sát thương cho tất cả mục tiêu trong một vùng hình tròn phía trước.
    /// Tương tự như cách HeroBase hoạt động.
    /// </summary>
    protected virtual void DealDamageInAttackArea()
    {
        if (attackPoint == null)
        {
            Debug.LogError($"AttackPoint chưa được gán cho {enemyName}!", gameObject);
            return;
        }

        Collider2D[] hitTargets = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, targetLayers);

        if (hitTargets.Length > 0)
            Debug.Log($"[{enemyName}] Attack hit {hitTargets.Length} targets.");

        foreach (Collider2D target in hitTargets)
        {
            // Ưu tiên xử lý damage qua IHealth interface (dành cho Hero, Tower có HealthSystem)
            IHealth healthComponent = target.GetComponent<IHealth>();
            if (healthComponent != null)
            {
                healthComponent.TakeDamage(attackDamage);
                Debug.Log($"<color=red>[{enemyName}] 💥 Hit {target.name} for {attackDamage} damage!</color>");
            }
            // Fallback: Nếu không có IHealth, kiểm tra tag PlayerBase để gây damage cho nhà chính
            else if (target.CompareTag("PlayerBase"))
            {
                GameLoop gameLoop = FindFirstObjectByType<GameLoop>();
                if (gameLoop != null)
                {
                    gameLoop.DamageBase((int)attackDamage);
                    Debug.Log($"<color=red>[{enemyName}] 💥 Hit Base for {attackDamage} damage!</color>");
                }
            }
        }
    }

    protected virtual void PlayAttackAnimation()
    {
        if (animator != null)
        {
            // Cycle attack types: Basic → Claw → Horn
            currentAttackType = (currentAttackType + 1) % 3;
            animator.SetInteger("AttackType", currentAttackType);
            animator.SetTrigger("Attack");

            string[] attackNames = { "Basic", "Claw", "Horn" };
            Debug.Log($"<color=orange>[{enemyName}] {attackNames[currentAttackType]} Attack</color>");
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        if (healthSystem != null)
        {
            healthSystem.TakeDamage(damage);
        }

        // Trigger hurt animation
        if (animator != null)
        {
            animator.SetTrigger("getHit"); // Theo yêu cầu
        }

        // Health feedback
        float healthPercent = (currentHealth / maxHealth) * 100f;
        string healthColor = healthPercent > 50f ? "yellow" : "red";
        Debug.Log($"<color={healthColor}>[{enemyName}] 💔 Took {damage} damage! HP: {currentHealth:F0}/{maxHealth} ({healthPercent:F0}%)</color>");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"<color=gray>[{enemyName}] ☠️ Defeated!</color>");

        // Stop movement
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Thưởng gold và mana
        GameLoop gameLoop = FindFirstObjectByType<GameLoop>();
        if (gameLoop != null)
        {
            gameLoop.AddMana(manaReward);
            Debug.Log($"<color=green>[Rewards] +{manaReward} Mana, +{goldReward} Gold</color>");
        }

        // Play death animation
        if (animator != null)
        {
            // Reset các parameter di chuyển để đảm bảo chuyển sang Death ngay
            animator.SetBool("walk", false);
            animator.SetBool("Sleep", false);
            animator.SetTrigger("Death");
        }

        // Destroy sau một chút để animation chạy
        float destroyDelay = isBoss ? 3f : 2f;
        Destroy(gameObject, destroyDelay);
    }
    #endregion

    #region Animations
    protected virtual void UpdateAnimations()
    {
        if (animator == null) return;

        // Set animation parameters based on state
        bool isSleeping = currentState == EnemyState.Sleeping;

        animator.SetBool("Sleep", isSleeping);

        if (rb != null)
        {
            animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        }
    }
    #endregion

    #region Gizmos
    protected virtual void OnDrawGizmosSelected()
    {
        // Attack range
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }

        // Hero detection range
        if (prioritizeHeroes)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, heroDetectionRange);
        }

        // Line to current target
        if (currentTarget != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }
    }
    #endregion

    #region Getters
    public bool IsBoss() => isBoss;
    public float GetHealthPercent() => currentHealth / maxHealth;
    public bool IsDead() => isDead;
    #endregion
}

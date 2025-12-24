using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb; // Để private để tránh nhầm lẫn trong Inspector
    private Vector2 movement;

    [Header("Combat Settings")]
    public Transform attackPoint; // Điểm tâm của vòng tròn tấn công
    public float attackRange = 0.5f; // Bán kính tấn công
    public LayerMask enemyLayers; // Layer của kẻ địch để lọc va chạm
    public int attackDamage = 20;
    public float attackRate = 2f; // Số lần tấn công mỗi giây
    private float nextAttackTime = 0f;

    void Awake()
    {
        // Tự động lấy Rigidbody2D trên cùng đối tượng
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Tự động chỉnh trọng lực về 0 và khóa xoay bằng code cho chắc chắn
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }
        else
        {
            Debug.LogError("Bạn chưa thêm Rigidbody2D vào đối tượng " + gameObject.name);
        }
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Xử lý tấn công (Giới hạn tốc độ đánh)
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(KeyCode.Space)) // Nhấn Space để tấn công
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
        }
    }

    void Attack()
    {
        if (attackPoint == null) return;

        // 1. Tạo hoạt ảnh tấn công (nếu có Animator)
        // animator.SetTrigger("Attack");

        // 2. Phát hiện kẻ địch trong phạm vi tấn công
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // 3. Gây sát thương cho từng kẻ địch trúng đòn
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Đã đánh trúng: " + enemy.name);
            // Ví dụ gọi hàm nhận sát thương bên script Enemy:
            // enemy.GetComponent<EnemyHealth>().TakeDamage(attackDamage);
        }
    }

    // Vẽ vòng tròn tấn công trong Editor để dễ căn chỉnh
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
using UnityEngine;

/// <summary>
/// Caitlyn Tower - Xạ thủ tầm xa
/// Attack type: Projectile
/// </summary>
public class CaitlynTower : NPCBase
{
    [Header("Caitlyn Specific")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject piercingProjectilePrefab; // Prefab cho đạn xuyên thấu
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 10f;

    private int _attackCounter = 0; // Bộ đếm số lần tấn công

    protected override void Attack()
    {
        if (currentTarget == null || firePoint == null) return;

        _attackCounter++; // Tăng bộ đếm

        // Chọn loại đạn để bắn
        GameObject prefabToSpawn = projectilePrefab;
        if (_attackCounter % 6 == 0)
        {
            if (piercingProjectilePrefab != null)
            {
                prefabToSpawn = piercingProjectilePrefab;
                Debug.Log("Caitlyn: Bắn viên đạn xuyên thấu!");
            }
            else
            {
                Debug.LogWarning("Caitlyn: Chưa gán prefab đạn xuyên thấu, sẽ bắn đạn thường.");
            }
        }

        // Tạo projectile
        if (prefabToSpawn != null)
        {
            // Tính toán hướng và góc xoay để đạn luôn hướng về mục tiêu
            Vector2 direction = (currentTarget.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            GameObject projectile = Instantiate(prefabToSpawn, firePoint.position, rotation);

            // Set direction

            // Add rigidbody movement
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * projectileSpeed;
            }

            // Set damage
            Projectile projScript = projectile.GetComponent<Projectile>();
            if (projScript != null)
            {
                projScript.Initialize(attackDamage, targetLayers);
            }

            Debug.Log($"Caitlyn fired at {currentTarget.name}");
        }
    }
}

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Projectile script cho đạn (Caitlyn bullets, Ziggs bombs, etc.)
/// </summary>
public class Projectile : MonoBehaviour
{
    private float damage;
    private LayerMask targetLayers;
    private bool isInitialized = false;

    [Header("Projectile Settings")]
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] public bool isPiercing = false;
    [SerializeField][Range(0f, 1f)] private float piercingDamageFalloff = 0.7f; // 70% damage cho mục tiêu thứ 2 trở đi

    private List<GameObject> _hitObjects;

    private void Awake()
    {
        _hitObjects = new List<GameObject>();
        // Auto destroy sau một thời gian
        Destroy(gameObject, lifetime);
    }

    public void Initialize(float damage, LayerMask targetLayers)
    {
        this.damage = damage;
        this.targetLayers = targetLayers;
        this.isInitialized = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isInitialized) return;

        // Check if hit target is in target layers
        if (((1 << collision.gameObject.layer) & targetLayers) != 0)
        {
            // Tìm component nhận damage trên đối tượng hoặc cha của nó (để xử lý hitbox con như AttackPoint)
            // Thứ tự ưu tiên: EnemyBase -> HeroBase -> NPCBase -> IHealth

            GameObject targetObject = null;
            bool damageDealt = false;
            float currentDamage = damage;

            // Tính toán damage giảm dần nếu là đạn xuyên thấu và đã trúng mục tiêu trước đó
            if (isPiercing && _hitObjects.Count > 0)
            {
                currentDamage *= piercingDamageFalloff;
            }

            // 1. Check EnemyBase (Boss, Enemies)
            EnemyBase enemy = collision.GetComponent<EnemyBase>() ?? collision.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                targetObject = enemy.gameObject;
                if (!_hitObjects.Contains(targetObject))
                {
                    enemy.TakeDamage(currentDamage);
                    Debug.Log($"<color=orange>💥 Projectile hit Enemy {enemy.name} for {currentDamage}</color>");
                    damageDealt = true;
                }
            }
            // 2. Check HeroBase (Heroes)
            else
            {
                HeroBase hero = collision.GetComponent<HeroBase>() ?? collision.GetComponentInParent<HeroBase>();
                if (hero != null)
                {
                    targetObject = hero.gameObject;
                    if (!_hitObjects.Contains(targetObject))
                    {
                        hero.TakeDamage(currentDamage);
                        Debug.Log($"<color=blue>💥 Projectile hit Hero {hero.name} for {currentDamage}</color>");
                        damageDealt = true;
                    }
                }
                // 3. Check NPCBase (Towers)
                else
                {
                    NPCBase npc = collision.GetComponent<NPCBase>() ?? collision.GetComponentInParent<NPCBase>();
                    if (npc != null)
                    {
                        targetObject = npc.gameObject;
                        if (!_hitObjects.Contains(targetObject))
                        {
                            npc.TakeDamage(currentDamage);
                            Debug.Log($"<color=green>💥 Projectile hit Tower {npc.name} for {currentDamage}</color>");
                            damageDealt = true;
                        }
                    }
                    // 4. Fallback IHealth (Generic)
                    else
                    {
                        IHealth health = collision.GetComponent<IHealth>() ?? collision.GetComponentInParent<IHealth>();
                        if (health != null)
                        {
                            MonoBehaviour mono = health as MonoBehaviour;
                            if (mono != null)
                            {
                                targetObject = mono.gameObject;
                                if (!_hitObjects.Contains(targetObject))
                                {
                                    health.TakeDamage(currentDamage);
                                    Debug.Log($"<color=white>💥 Projectile hit Generic {mono.name} for {currentDamage}</color>");
                                    damageDealt = true;
                                }
                            }
                        }
                    }
                }
            }

            // Nếu không gây được damage (do không tìm thấy component hoặc đã hit rồi)
            if (!damageDealt)
            {
                // Bỏ qua, để đạn bay tiếp (xuyên qua trigger vô hình)
                return;
            }

            // Ghi nhận đã hit object này
            if (targetObject != null)
            {
                _hitObjects.Add(targetObject);
            }

            // Spawn hit effect
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            // Chỉ phá hủy viên đạn nếu nó không phải là đạn xuyên thấu
            if (!isPiercing)
            {
                Destroy(gameObject);
            }
        }
    }
}

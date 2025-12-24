using UnityEngine;

/// <summary>
/// Test script cho Dragon Nightmare Boss
/// Attach vào boss để test các chức năng
/// </summary>
public class DragonNightmareTest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DragonNightmare boss;

    [Header("Test Settings")]
    [SerializeField] private float testDamageAmount = 50f;
    [SerializeField] private bool showDebugGizmos = true;

    void Awake()
    {
        if (boss == null)
        {
            boss = GetComponent<DragonNightmare>();
        }
    }

    void Update()
    {
        // Test Controls
        TestControls();
    }

    private void TestControls()
    {
        // Press SPACE to damage boss
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TestDamage();
        }

        // Press K to kill boss instantly
        if (Input.GetKeyDown(KeyCode.K))
        {
            TestInstantKill();
        }

        // Press H to heal boss
        if (Input.GetKeyDown(KeyCode.H))
        {
            TestHeal();
        }

        // Press F to force Fire Breath
        if (Input.GetKeyDown(KeyCode.F))
        {
            TestFireBreath();
        }

        // Press I to show boss info
        if (Input.GetKeyDown(KeyCode.I))
        {
            ShowBossInfo();
        }
    }

    private void TestDamage()
    {
        if (boss != null)
        {
            Debug.Log($"<color=yellow>[TEST] Damaging boss for {testDamageAmount}</color>");
            boss.TakeDamage(testDamageAmount);
        }
    }

    private void TestInstantKill()
    {
        if (boss != null)
        {
            Debug.Log("<color=red>[TEST] Instantly killing boss!</color>");
            boss.TakeDamage(999999f);
        }
    }

    private void TestHeal()
    {
        if (boss != null)
        {
            HealthSystem health = boss.GetComponent<HealthSystem>();
            if (health != null)
            {
                Debug.Log("<color=green>[TEST] Healing boss to full HP</color>");
                health.Heal(health.MaxHealth);
            }
        }
    }

    private void TestFireBreath()
    {
        Debug.Log("<color=orange>[TEST] Forcing Fire Breath skill</color>");
        // Reflection để gọi private method (chỉ dùng cho test)
        var method = boss.GetType().GetMethod("UseFireBreath",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if (method != null)
        {
            method.Invoke(boss, null);
        }
        else
        {
            Debug.LogWarning("[TEST] Could not find UseFireBreath method");
        }
    }

    private void ShowBossInfo()
    {
        if (boss != null)
        {
            float healthPercent = boss.GetHealthPercent() * 100f;
            bool isDead = boss.IsDead();

            Debug.Log($"<color=cyan>=== Dragon Nightmare Info ===</color>");
            Debug.Log($"<color=cyan>Health: {healthPercent:F1}%</color>");
            Debug.Log($"<color=cyan>Is Dead: {isDead}</color>");
            Debug.Log($"<color=cyan>Is Boss: {boss.IsBoss()}</color>");
            Debug.Log($"<color=cyan>Position: {boss.transform.position}</color>");

            HealthSystem health = boss.GetComponent<HealthSystem>();
            if (health != null)
            {
                Debug.Log($"<color=cyan>HP: {health.CurrentHealth}/{health.MaxHealth}</color>");
            }
        }
    }

    void OnDrawGizmos()
    {
        if (!showDebugGizmos || boss == null) return;

        // Draw attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1.5f); // Attack range

        // Draw fire breath range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 5f); // Fire breath range

        // Draw direction to target
        GameObject playerBase = GameObject.FindGameObjectWithTag("PlayerBase");
        if (playerBase != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, playerBase.transform.position);
        }
    }

    void OnGUI()
    {
        if (boss == null) return;

        // Draw test controls on screen
        GUILayout.BeginArea(new Rect(10, 10, 300, 300));
        GUILayout.Box("=== Dragon Nightmare Test Controls ===");
        GUILayout.Label($"Health: {boss.GetHealthPercent() * 100:F1}%");
        GUILayout.Label($"Is Dead: {boss.IsDead()}");
        GUILayout.Space(10);
        GUILayout.Label("SPACE - Damage (50)");
        GUILayout.Label("H - Heal to Full");
        GUILayout.Label("K - Instant Kill");
        GUILayout.Label("F - Force Fire Breath");
        GUILayout.Label("I - Show Info (Console)");
        GUILayout.EndArea();
    }
}

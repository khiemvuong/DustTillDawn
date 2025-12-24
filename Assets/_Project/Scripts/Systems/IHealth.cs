using UnityEngine;

/// <summary>
/// Interface cho hệ thống Health
/// Implement interface này cho tất cả objects có thể nhận damage
/// </summary>
public interface IHealth
{
    float CurrentHealth { get; }
    float MaxHealth { get; }
    void TakeDamage(float damage);
    void Heal(float amount);
    void Die();
}

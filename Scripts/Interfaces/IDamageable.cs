using UnityEngine;
using UnityEngine.Rendering;

public interface IDamageable
{
    void TakeDamage(float damageAmount);

    void Die();

    float MaxHealth { get; set; }

    float CurrentHealth { get; set; }
}

using System.Collections.Generic;
using UnityEngine;

public class EnemyWeaponDamage : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f; 
    [SerializeField] private EnemyController enemy;

    // Список тих, кого ми вже вдарили за цей один помах, щоб не зносити ХП двічі за кадр
    private List<GameObject> hitTargets = new List<GameObject>();

    // Update is called once per frame
    void Update()
    {
        // Якщо скелет перестав атакувати, очищаємо список
        if (!enemy.IsAttacking)
        {
            hitTargets.Clear();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enemy.IsAttacking) return;

        if (hitTargets.Contains(other.gameObject)) return;

        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null && player.CurrentHealth > 0)
            {
                player.TakeDamage(damageAmount); // Завдаємо урон
                hitTargets.Add(other.gameObject); // Записуємо що вже вдарили
                Debug.Log("Скелет вдарив гравця!");
            }
        }
    }
}

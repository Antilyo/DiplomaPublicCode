using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [Header("Лівий верхній кут")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI energyText;

    [Header("Правий верхній кут")]
    public TextMeshProUGUI runestonesText;
    public TextMeshProUGUI levelText;

    private PlayerController player;

    private void Update()
    {
        // Якщо гравця ще не знайдено
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.GetComponent<PlayerController>();
            }
        }

        // оновлення здоров'я та витривалості гравця
        if (player != null)
        {
            healthText.text = $"Здоров'я: {Mathf.RoundToInt(player.CurrentHealth)} / {Mathf.RoundToInt(player.MaxHealth)}";
            staminaText.text = $"Витривалість: {Mathf.RoundToInt(player.CurrentStamina)} / {Mathf.RoundToInt(player.MaxStamina)}";
        }

        // оновлення енергії
        if (GameManager.Instance != null)
        {
            if (LevelGenerator.Instance != null)
            {
                // знаходимось на рівні - показуємо поточну енергію рівня
                energyText.text = $"Енергія: {GameManager.Instance.levelCurrency}";
            }
            else
            {
                // в магазині - загальну суму
                energyText.text = $"Енергія загальна: {GameManager.Instance.currency}";
            }
        }

        // оновлення рун 
        if (LevelGenerator.Instance != null)
        {
            runestonesText.text = $"Руни: {LevelGenerator.Instance.activatedRunestones} / {LevelGenerator.Instance.totalRunestones}";
        }
        else
        {
            runestonesText.text = "Руни: - / -"; // в магазині
        }

        if (GameManager.Instance != null) levelText.text = $"Рівень: {GameManager.Instance.currentLevel}"; // оновлення рівня
    }
}

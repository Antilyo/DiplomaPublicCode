using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [Header("Лівий верхній кут")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI energyText;
    public GameObject strengthGroup;
    public TextMeshProUGUI strengthText;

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
            healthText.text = $"{Mathf.RoundToInt(player.CurrentHealth)} / {Mathf.RoundToInt(player.MaxHealth)}";
            staminaText.text = $"{Mathf.RoundToInt(player.CurrentStamina)} / {Mathf.RoundToInt(player.MaxStamina)}";
        }

        // оновлення енергії, сили, рун, рівня
        if (GameManager.Instance != null)
        {
            if (LevelGenerator.Instance != null)
            {
                // знаходимось на рівні
                energyText.text = $"{GameManager.Instance.levelCurrency}";

                if (runestonesText != null)
                {
                    runestonesText.gameObject.SetActive(true);
                    runestonesText.text = $"Руни: {LevelGenerator.Instance.activatedRunestones} / {LevelGenerator.Instance.totalRunestones}";
                }

                if (strengthGroup != null) strengthGroup.SetActive(false);
            }
            else
            {
                energyText.text = $"{GameManager.Instance.currency}";

                if (runestonesText != null) runestonesText.gameObject.SetActive(false);

                if (strengthGroup != null)
                {
                    strengthGroup.SetActive(true);
                    if (player != null) strengthText.text = $"{Mathf.RoundToInt(player.Strength)}";
                }
            }

            levelText.text = $"Рівень: {GameManager.Instance.currentLevel}";
        }
    }
}

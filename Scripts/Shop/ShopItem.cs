using TMPro;
using UnityEngine;

public class ShopItem : MonoBehaviour
{
    public enum ItemType
    {
        Heal,
        UpgradeMaxHealth,
        UpgradeStrength,
        UpgradeStamina
    }

    [Header("Налаштування товару")]
    public ItemType typeOfItem;
    public float effectValue;

    [Header("Ціна")]
    public int price;

    [Header("UI")]
    public TextMeshPro priceText;

    private void Start()
    {
        if (priceText != null)
        {
            priceText.text = price.ToString() + " енергії";
        }
    }

    public void TryBuy(PlayerController player)
    {
        if (GameManager.Instance == null) return;

        // чи вистачає грошей
        if (GameManager.Instance.currency >= price)
        {
            GameManager.Instance.currency -= price;
            Debug.Log($"Куплено за {price} монет! Залишок: {GameManager.Instance.currency}");
            ApplyEffect(player);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"Не вистачає грошей! Треба {price}, є {GameManager.Instance.currency}");
        }
    }

    private void ApplyEffect(PlayerController player)
    {
        switch (typeOfItem)
        {
            case ItemType.Heal:
                player.CurrentHealth += effectValue;
                if (player.CurrentHealth > player.MaxHealth) player.CurrentHealth = player.MaxHealth;
                break;
            case ItemType.UpgradeMaxHealth:
                player.MaxHealth += effectValue;
                player.CurrentHealth += effectValue;
                break;
            case ItemType.UpgradeStrength:
                player.Strength += effectValue;
                break;
            case ItemType.UpgradeStamina:
                player.MaxStamina += effectValue;
                player.CurrentStamina = player.MaxStamina;
                break;
        }
    }
}

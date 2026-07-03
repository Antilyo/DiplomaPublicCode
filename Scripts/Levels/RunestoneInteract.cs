using TMPro;
using UnityEngine;

public class RunestoneInteract : MonoBehaviour
{
    public bool isActivated = false;
    public int activationCost;

    [Header("UI")]
    public TextMeshPro priceText;

    private Runestone_Controller visualController;

    private void Start()
    {
        visualController = GetComponent<Runestone_Controller>();

        // Реєструємо камінь на генераторі рівня
        if (LevelGenerator.Instance != null)
        {
            LevelGenerator.Instance.RegisterRunestone();
        }

        CalculateCost();

        // Виводимо ціну при старті
        if (priceText != null)
        {
            priceText.text = activationCost.ToString() + " енергії";
        }
    }

    private void CalculateCost()
    {
        int currentLevel = 1;
        if (GameManager.Instance != null) currentLevel = GameManager.Instance.currentLevel;

        if (currentLevel <= 5)
        {
            activationCost = Random.Range(5, 11); 
        }
        else if (currentLevel <= 10)
        {
            activationCost = Random.Range(12, 26);
        }
        else
        {
            activationCost = Random.Range(30, 51);
        }
    }

    public void TryActivate()
    {
        if (isActivated) return;

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.levelCurrency >= activationCost)
            {
                // віднімаємо валюту
                GameManager.Instance.levelCurrency -= activationCost;
                isActivated = true;

                // запускаємо анімацію
                if (visualController != null) visualController.ToggleRuneStone(true);
                Debug.Log($"Камінь активовано за {activationCost} енергії! Залишилось: {GameManager.Instance.levelCurrency}");

                // повідомляємо генератор, що ще один камінь запрацював
                if (LevelGenerator.Instance != null) LevelGenerator.Instance.RunestoneActivated();

                // ховаємо текст після активації каменя
                if (priceText != null) priceText.gameObject.SetActive(false);
            }
            else
            {
                Debug.Log($"Не вистачає енергії! Потрібно {activationCost}, а є {GameManager.Instance.levelCurrency}");
            }
        }
    }
}

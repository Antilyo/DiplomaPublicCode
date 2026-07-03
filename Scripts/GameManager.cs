using UnityEngine;
using System.IO;

// Цей клас зберігає "зліпок" даних для запису в JSON
[System.Serializable]
public class SaveData
{
    public float currentHealth, maxHealth, maxStamina, strength;
    public int currentLevel, currency;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Дані Гравця")]
    public float currentHealth;
    public float maxHealth = 100f;
    public float maxStamina = 100f;
    public float strength = 10f;

    [Header("Прогрес")]
    public int currentLevel = 1;

    [Header("Валюта")]
    public int currency = 0;
    public int levelCurrency = 0;

    private string saveFilePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            saveFilePath = Application.persistentDataPath + "/savegame.json";
            Debug.Log("Шлях до збереження: " + saveFilePath);
            if (currentHealth == 0) currentHealth = maxHealth;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // оновлення даних з гравця в менеджер
    public void UpdateData(float hp, float maxHp, float maxStam, float str)
    {
        currentHealth = hp;
        maxHealth = maxHp;
        maxStamina = maxStam;
        strength = str;
    }

    // система збереження JSON

    public void SaveToFile()
    {
        SaveData data = new SaveData
        {
            currentHealth = this.currentHealth,
            maxHealth = this.maxHealth,
            maxStamina = this.maxStamina,
            strength = this.strength,
            currentLevel = this.currentLevel,
            currency = this.currency
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        Debug.Log("Гра збережена у файл: " + saveFilePath);
    }

    public bool LoadFromFile()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            this.currentHealth = data.currentHealth;
            this.maxHealth = data.maxHealth;
            this.maxStamina = data.maxStamina;
            this.strength = data.strength;
            this.currentLevel = data.currentLevel;
            this.currency = data.currency;

            Debug.Log("Гра завантажена успішно!");
            return true;
        }
        Debug.LogWarning("Файл збереження не знайдено.");
        return false;
    }

    public void ResetDataToDefault()
    {
        currentHealth = 100f;
        maxHealth = 100f;
        maxStamina = 100f;
        strength = 10f;
        currentLevel = 1;
        currency = 0;
    }
}

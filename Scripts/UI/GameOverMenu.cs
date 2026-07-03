using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public static bool IsGameOver = false; // Глобальний прапорець, щоб інші скрипти знали про смерть

    [Header("UI Елементи")]
    public GameObject gameOverUI;
    public GameObject playerUI;

    private void Start()
    {
        IsGameOver = false;
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (playerUI != null) playerUI.SetActive(true);
    }

    public void ShowGameOver()
    {
        IsGameOver = true;
        if (gameOverUI != null) gameOverUI.SetActive(true);
        if (playerUI != null) playerUI.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetDataToDefault();
            GameManager.Instance.SaveToFile();
        }
    }

    public void LoadMainMenu()
    {
        IsGameOver = false;
        SceneManager.LoadScene("MenuScene");
    }
}

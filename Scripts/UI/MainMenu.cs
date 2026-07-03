using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Назви сцен")]
    public string firstLevelScene = "LevelScene"; // Назва сцени з генератором

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void NewGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetDataToDefault();
            GameManager.Instance.SaveToFile();
        }

        SceneManager.LoadScene(firstLevelScene);
    }

    public void ContinueGame()
    {
        if (GameManager.Instance != null)
        {
            bool success = GameManager.Instance.LoadFromFile();
            if (success)
            {
                SceneManager.LoadScene(firstLevelScene);
            }
            else
            {
                Debug.LogWarning("Збереження не знайдено! Починаємо нову гру.");
                NewGame();
            }
        }
    }

    public void ExitGame()
    {
        Debug.Log("Вихід з гри");
        Application.Quit();
    }
}

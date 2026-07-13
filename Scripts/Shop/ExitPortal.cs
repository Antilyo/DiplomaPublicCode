using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExitPortal : MonoBehaviour
{
    [Header("Налаштування переходу")]
    public string nextSceneName = "LevelScene";
    public float fadeDuration = 1.5f;

    [Header("Логіка порталу")]
    public bool isPortalToShop = false;
    public bool isLocked = false;

    [Header("Анімація")]
    public PortalGate_Controller portalController;

    [Header("UI Затемнення")]
    public Image fadeImage;
    private bool isTransitioning = false;

    private void Start()
    {
        if (fadeImage == null)
        {
            GameObject fadeObj = GameObject.Find("FadeImage");
            if (fadeObj != null)
            {
                fadeImage = fadeObj.GetComponent<Image>();
            }
        }

        if (isPortalToShop)
        {
            isLocked = true; // блокуємо перехід в магазин
            if (LevelGenerator.Instance != null) LevelGenerator.Instance.mainExitPortal = this;
        }
        else
        {
            if (portalController != null) portalController.F_TogglePortalGate(true); // якщо на рівень - вмикаємо
        }
    }

    public void UnlockPortal()
    {
        isLocked = false;
        // вмикаємо анімацію порталу
        if (portalController != null)
        {
            portalController.F_TogglePortalGate(true);
        }
        Debug.Log("портал відкрито!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isLocked) return; // Якщо заблоковано - ігноруємо гравця

        if (other.CompareTag("Player") && !isTransitioning) // Перевіряємо, чи в портал зайшов гравець, і чи ще не почали перехід
        {
            PlayerController pc = other.GetComponent<PlayerController>(); // скинути дані в GameManager перед виходом
            if (pc != null) pc.SaveDataToManager();

            // Якщо йдемо з рівня в магазин то рівень пройдено, збільшуємо складність
            if (isPortalToShop && GameManager.Instance != null)
            {
                GameManager.Instance.currentLevel++;
                GameManager.Instance.currency += GameManager.Instance.levelCurrency;
                Debug.Log($"Рівень пройдено! Додано {GameManager.Instance.levelCurrency} енергії. Загалом: {GameManager.Instance.currency}");

                GameManager.Instance.levelCurrency = 0;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SaveToFile();
            }

            isTransitioning = true; // блокуємо повторні торкання
            StartCoroutine(FadeAndLoadScene());
        }
    }

    private IEnumerator FadeAndLoadScene()
    {
        Color fadeColor = fadeImage.color;
        float timer = 0f;

        while (timer < fadeDuration) // Плавно збільшуємо непрозорість від 0 до 1
        {
            timer += Time.deltaTime;
            fadeColor.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeImage.color = fadeColor;
            yield return null;
        }

        fadeColor.a = 1f; // повне затемнення в кінці
        fadeImage.color = fadeColor;
    
        SceneManager.LoadScene(nextSceneName);
    }
}

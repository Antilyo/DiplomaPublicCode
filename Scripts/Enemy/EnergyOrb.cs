using UnityEngine;
using System.Collections;

public class EnergyOrb : MonoBehaviour
{
    [Header("Налаштування Енергії")]
    public int energyValue = 10;

    private Transform targetCamera;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) targetCamera = pc.playerCamera.transform;
        }

        StartCoroutine(OrbSequence());
    }

    private IEnumerator OrbSequence()
    {
        // виліт сфери
        Vector3 startPos = transform.position;

        // напрямок вильоту
        Vector3 popDirection = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(1f, 2.5f), Random.Range(-1.5f, 1.5f));
        Vector3 targetPopPos = startPos + popDirection;

        transform.localScale = Vector3.zero; // Починаємо повністю невидимими (розмір 0)

        float timer = 0f;
        float popDuration = 1f; // Час появи та вильоту

        while (timer < popDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / popDuration;

            // Плавний рух по дузі та плавне збільшення розміру
            transform.position = Vector3.Lerp(startPos, targetPopPos, progress);
            transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, progress);

            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // приліт до гравця
        if (targetCamera != null)
        {
            float flySpeed = 2f;

            while (true)
            {
                Vector3 magnetTarget = targetCamera.position + targetCamera.forward * 0.8f + targetCamera.right * 0.5f - targetCamera.up * 1f;

                transform.position = Vector3.MoveTowards(transform.position, magnetTarget, flySpeed * Time.deltaTime); // рух до цілі
                flySpeed += Time.deltaTime * 15f; // прискорення

                // Якщо підлетіли
                if (Vector3.Distance(transform.position, magnetTarget) < 0.2f)
                {
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.levelCurrency += energyValue;
                        Debug.Log($"+{energyValue} енергії! зібрано: {GameManager.Instance.levelCurrency}");
                    }

                    Destroy(gameObject);
                    yield break;
                }

                yield return null;
            }
        }
        else
        {
            // Якщо гравець помер - знищуємо через 5 секунд
            Destroy(gameObject, 5f);
        }
    }
}

using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Характеристики")]
    public float MaxHealth = 100f;
    public float CurrentHealth;
    public float MaxStamina = 100f;
    public float CurrentStamina;
    public float Strength = 10f;

    [Header("Налаштування руху")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float gravity = -19.62f;
    public float jumpHeight = 2f;

    [Header("Взаємодія")]
    public Camera playerCamera;
    public float interactDistance = 3f;
    public float pushForce = 5f; // сила з якою гравець штовхає двері

    [Header("Зброя")]
    public Animator swordAnimator;
    public float attackCooldown = 0.5f;
    public float damageDelay = 0.2f; // через скільки секунд після кліку наноситься урон
    private bool isAttacking = false;

    private CharacterController controller;
    private Vector3 velocity; // Для розрахунку гравітації
    public float staminaDrainRate = 15f; // Скільки витривалості витрачається за секунду бігу
    public float staminaRegenRate = 10f; // Скільки відновлюється за секунду відпочинку

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        LoadDataFromManager(); // Завантажуємо дані при старті
    }

    public void LoadDataFromManager()
    {
        if (GameManager.Instance != null)
        {
            MaxHealth = GameManager.Instance.maxHealth;
            CurrentHealth = GameManager.Instance.currentHealth;
            MaxStamina = GameManager.Instance.maxStamina;
            CurrentStamina = MaxStamina;
            Strength = GameManager.Instance.strength;

            Debug.Log($"Дані завантажено! HP: {CurrentHealth}/{MaxHealth}");
        }
    }

    public void SaveDataToManager()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateData(CurrentHealth, MaxHealth, MaxStamina, Strength);
        }
    }

    private void Update()
    {
        if (PauseMenu.GameIsPaused) return;

        HandleMovement();

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteractOrAttack();
        }
    }

    private void HandleMovement()
    {
        // чи стоїмо на землі
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            // Розраховуємо необхідну швидкість для досягнення заданої висоти стрибка
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        float currentSpeed = walkSpeed;

        bool isMoving = move.magnitude > 0.1f;
        bool isTryingToRun = isMoving && Input.GetKey(KeyCode.LeftShift);

        // біг
        if (isTryingToRun && CurrentStamina > 0)
        {
            currentSpeed = runSpeed;
            CurrentStamina -= staminaDrainRate * Time.deltaTime;
        }
        else
        {
            currentSpeed = walkSpeed;
            if (!Input.GetKey(KeyCode.LeftShift) && CurrentStamina < MaxStamina)
            {
                CurrentStamina += staminaRegenRate * Time.deltaTime;
            }
        }

        CurrentStamina = Mathf.Clamp(CurrentStamina, 0, MaxStamina);

        // Додаємо гравітацію
        velocity.y += gravity * Time.deltaTime;
        // Об'єднуємо рух по землі та рух по вертикалі
        Vector3 finalMove = (move * currentSpeed) + velocity;

        controller.Move(finalMove * Time.deltaTime);
    }

    // штовханн дверей
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return;

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.linearVelocity = pushDir * pushForce;
    }

    private void TryInteractOrAttack()
    {
        // чи дивиться на предмет
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactDistance))
        {
            ShopItem item = hit.collider.GetComponent<ShopItem>();
            if (item != null)
            {
                item.TryBuy(this); // купуємо
                return;
            }

            // Перевірка на рунний камінь
            RunestoneInteract runestone = hit.collider.GetComponent<RunestoneInteract>();
            if (runestone != null)
            {
                runestone.TryActivate();
                return; // Натиснули на камінь - мечем не махаємо
            }
        }

        if (!isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        if (swordAnimator != null)
        {
            swordAnimator.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(damageDelay);

        // чи влучив
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactDistance))
        {
            EnemyController enemy = hit.collider.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(Strength);
                Debug.Log($"Влучили у {hit.collider.name}! Завдано {Strength} урону.");
            }
        }

        float remainingTime = attackCooldown - damageDelay;
        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        isAttacking = false; // можна знову атакувати
    }

    public void TakeDamage(float damage)
    {
        // Якщо вже мертві - ігноруємо подальші удари
        if (CurrentHealth <= 0) return;

        CurrentHealth -= damage;
        Debug.Log($"Гравець отримав {damage} урону. Залишилось ХП: {CurrentHealth}");

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Гравець помер!");
        CurrentHealth = 0;
        if (controller != null) controller.enabled = false; // Вимикаємо фізику щоб вороги проходили крізь гравця
        gameObject.tag = "Untagged"; // зміна тегу щоб загубили вороги
        this.enabled = false; // вимикаємо сам скрипт гравця, щоб не можна було ходити чи бити мечем
        FindAnyObjectByType<GameOverMenu>().ShowGameOver();
    }
}

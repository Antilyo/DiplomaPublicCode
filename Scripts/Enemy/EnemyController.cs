using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Components")]
    public NavMeshAgent Agent;
    public Animator Animator;
    public Transform Player;
    public Transform EyeSensor;

    [Header("Targeting & Layers")]
    public LayerMask ObstacleMask;
    public float playerHeightOffset = 1f;

    [Header("Vision Settings")]
    public float sightRadius = 15f;
    public float viewAngle = 90f;
    public float chaseRadius = 12f;
    public float attackRadius = 2f;

    // сама State Machine
    public EnemyStateMachine StateMachine { get; private set; }
    // екземпляри станів
    public EnemyPatrolState PatrolState { get; private set; }
    public EnemyChaseState ChaseState { get; private set; }
    public EnemyAttackState AttackState { get; private set; }
    public EnemyAlertState AlertState { get; private set; }

    public float MaxHealth { get; set; } = 100f;
    public float CurrentHealth { get; set; }

    public bool IsAttacking { get; set; }
    private bool isDead = false;

    private bool isReady = false; // Прапорець готовності для початку патрулювання

    [Header("Energy Drops (Валюта)")]
    public GameObject blueEnergyPrefab;
    public GameObject greenEnergyPrefab;
    public GameObject redEnergyPrefab;

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();
        CurrentHealth = MaxHealth;

        StateMachine = new EnemyStateMachine(); // для зміни станів та збереження поточного

        // Створення станів
        PatrolState = new EnemyPatrolState(this, StateMachine);
        ChaseState = new EnemyChaseState(this, StateMachine);
        AttackState = new EnemyAttackState(this, StateMachine);
        AlertState = new EnemyAlertState(this, StateMachine);
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) Player = playerObj.transform;
    }

    public void InitializeEnemy()
    {
        // Примусово "примагнічуємо" агента до NavMesh, щоб уникнути помилок висоти
        Agent.Warp(transform.position);

        StateMachine.Initialize(PatrolState); // Починаємо патрулювання
        isReady = true;
    }

    private void Update()
    {
        // НОВЕ: Якщо ворог мертвий АБО ще не ініціалізований генератором - нічого не робимо
        if (isDead || !isReady) return;
        StateMachine.CurrentEnemyState.FrameUpdate();
    }

    // --- МИТТЄВА ЛОГІКА ЗОРУ ---
    public bool CheckPlayerInSight()
    {
        if (Player == null) return false;

        PlayerController playerScript = Player.GetComponent<PlayerController>();
        if (playerScript != null && playerScript.CurrentHealth <= 0)
        {
            return false; // Не бачимо мертвого гравця
        }

        Vector3 targetPos = Player.position + Vector3.up * playerHeightOffset;
        Vector3 directionToPlayer = targetPos - EyeSensor.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > sightRadius) return false; // Перевірка дистанції
        if (Vector3.Angle(EyeSensor.forward, directionToPlayer) > viewAngle / 2) return false; // Перевірка кута
        if (Physics.Raycast(EyeSensor.position, directionToPlayer.normalized, out RaycastHit hit, distanceToPlayer, ObstacleMask)) return false;  // Перевірка перешкод 
        
        return true; // Перешкод немає, гравець в конусі
    }

    public void TakeDamage(float damageAmount)
    {
        CurrentHealth -= damageAmount;

        IsAttacking = false; // якщо був вданений, атака скасовується

        Debug.Log($"Ворог отримав {damageAmount} урону. Залишилось ХП: {CurrentHealth}");

        if (CurrentHealth <= 0)
        {
            Die();
        }
        else
        {
            Animator.SetTrigger("TakeDamage");

            // викликаємо OnDamage() для поточному стану
            if (StateMachine.CurrentEnemyState != null) 
            {
                StateMachine.CurrentEnemyState.OnDamage(); 
            }
        }
    }

    public void Die()
    {
        Debug.Log("Ворог знищений!");
        if (isDead) return;
        isDead = true;

        SpawnEnergyOrbs();

        Animator.SetBool("Die", true);
        Agent.isStopped = true;
        Destroy(gameObject, 3f);
    }

    private void SpawnEnergyOrbs()
    {
        int dropCount = Random.Range(1, 4);

        for (int i = 0; i < dropCount; i++)
        {
            GameObject orbToSpawn = blueEnergyPrefab;

            int randomChance = Random.Range(0, 100);

            if (randomChance < 60) orbToSpawn = blueEnergyPrefab;
            else if (randomChance < 90) orbToSpawn = greenEnergyPrefab;
            else orbToSpawn = redEnergyPrefab;

            if (orbToSpawn != null)
            {
                Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
                Instantiate(orbToSpawn, spawnPos, Quaternion.identity);
            }
        }
    }

    // Малювання радіусів у редакторі
    private void OnDrawGizmosSelected()
    {
        if (EyeSensor == null) return;

        // Малюємо межі зору (тепер у 3D просторі, відносно повороту очей)
        Gizmos.color = Color.green;

        // Обчислюємо кути повороту вектора "вперед" (вліво, вправо, вгору, вниз)
        Vector3 viewAngleLeft = Quaternion.AngleAxis(-viewAngle / 2, EyeSensor.up) * EyeSensor.forward;
        Vector3 viewAngleRight = Quaternion.AngleAxis(viewAngle / 2, EyeSensor.up) * EyeSensor.forward;
        Vector3 viewAngleUp = Quaternion.AngleAxis(-viewAngle / 2, EyeSensor.right) * EyeSensor.forward;
        Vector3 viewAngleDown = Quaternion.AngleAxis(viewAngle / 2, EyeSensor.right) * EyeSensor.forward;

        // Малюємо конус один раз (лише максимальний радіус)
        Gizmos.DrawLine(EyeSensor.position, EyeSensor.position + viewAngleLeft * sightRadius);
        Gizmos.DrawLine(EyeSensor.position, EyeSensor.position + viewAngleRight * sightRadius);

        // Малюємо вертикальні межі для візуалізації об'ємного 3D-конуса
        Gizmos.DrawLine(EyeSensor.position, EyeSensor.position + viewAngleUp * sightRadius);
        Gizmos.DrawLine(EyeSensor.position, EyeSensor.position + viewAngleDown * sightRadius);

        // Зони переслідування та атаки
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}

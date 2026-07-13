using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public enum RoomType { None, Normal, DeadEnd, Extraction }

    public class Tile
    {
        public int x, y;
        public bool active;
        public RoomType type = RoomType.None;
    }

    [Header("Налаштування сітки")]
    public int levelWidth = 20;
    public int levelHeight = 20;
    public int moduleAmount;
    public int maxExtractions;
    public int maxDeadEnds;
    public float roomSize = 15f;

    [Header("Префаби кімнат")]
    public GameObject startRoomPrefab;
    public List<GameObject> normalRooms;
    public List<GameObject> deadEndRooms;
    public List<GameObject> extractionRooms;

    [Header("Батьківський об'єкт")]
    public Transform levelParent;

    [Header("Навігація")]
    public NavMeshSurface navMeshSurface;

    [Header("Двері між кімнатами")]
    public GameObject doorPrefab;

    [Header("Спавн")]
    public GameObject playerCameraPrefab;
    public List<GameObject> enemyPrefabs;
    public int enemyCount = 3;

    // списки для зберігання точок
    [HideInInspector] public List<Transform> allPatrolPoints = new List<Transform>();
    private Transform startRoomSpawnPoint;

    private Tile[,] grid;

    public static LevelGenerator Instance { get; private set; }

    // руни та портал
    [HideInInspector] public int totalRunestones = 0;
    [HideInInspector] public int activatedRunestones = 0;
    [HideInInspector] public ExitPortal mainExitPortal; 

    public void RegisterRunestone()
    {
        totalRunestones++;
    }

    public void RunestoneActivated()
    {
        activatedRunestones++;
        Debug.Log($"Активовано рун: {activatedRunestones} / {totalRunestones}");

        // якщо всі руни активовані - відкриваємо портал
        if (activatedRunestones >= totalRunestones && totalRunestones > 0)
        {
            if (mainExitPortal != null)
            {
                mainExitPortal.UnlockPortal();
            }
        }
    }

    // Singleton
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        CalculateLevelParameters();
        GenerateMap();
        BakeNavMesh();
        SpawnDoors();
        SpawnEntities();
    }

    private void CalculateLevelParameters()
    {
        int currentLevel = 1;
        if (GameManager.Instance != null)
        {
            currentLevel = GameManager.Instance.currentLevel;
        }

        // Кількість пройдених рівнів
        int levelsCompleted = currentLevel - 1;

        // розрахунок кількості кімнат
        int baseRooms = Mathf.Min(5 + levelsCompleted, 10);
        int extraRooms = 0;

        // З 11-го рівня (10 пройдених) додаються ще кімнати
        if (levelsCompleted >= 10)
        {
            extraRooms = Mathf.Min(levelsCompleted - 9, 5); // максмум 5
        }

        moduleAmount = baseRooms + extraRooms;

        // розрахунок тупиків
        maxDeadEnds = Mathf.CeilToInt((float)moduleAmount / 3f);

        // розрахунок цільових кімнат
        if (moduleAmount <= 5) maxExtractions = 1;
        else if (moduleAmount >= 6 && moduleAmount <= 9) maxExtractions = 2;
        else if (moduleAmount >= 10 && moduleAmount <= 14) maxExtractions = 3;
        else maxExtractions = 4; // 15+

        // кількість ворогів
        enemyCount = 4 + Mathf.Min(currentLevel - 1, 9);

        Debug.Log($"[Генератор] Рівень: {currentLevel} | Кімнат: {moduleAmount} | Тупиків: {maxDeadEnds} | Екстракцій: {maxExtractions}");
    }

    private void GenerateMap()
    {
        // Ініціалізація абстрактної сітки
        grid = new Tile[levelWidth, levelHeight];
        for (int x = 0; x < levelWidth; x++)
        {
            for (int y = 0; y < levelHeight; y++)
            {
                grid[x, y] = new Tile { x = x, y = y, active = false };
            }
        }

        // Алгоритм "випадкового блукання"
        int startX = levelWidth / 2;
        int startY = 0;

        // Починаємо відразу зі звичайної кімнати в самій сітці
        grid[startX, startY].active = true;
        grid[startX, startY].type = RoomType.Normal;

        int roomsToPlace = moduleAmount - 1;
        int currX = startX;
        int currY = startY;

        while (roomsToPlace > 0)
        {
            int dirX = 0, dirY = 0;

            while (true)
            {
                dirX = 0; dirY = 0;
                int randomDir = Random.Range(0, 4);

                if (currY == 1) randomDir = Random.Range(0, 3); // щоб рідше йти назад на старті

                if (randomDir == 0) dirX = -1; // Ліво
                else if (randomDir == 1) dirX = 1; // Право
                else if (randomDir == 2) dirY = 1; // Верх
                else if (randomDir == 3) dirY = -1; // Низ

                if (currX + dirX >= 0 && currX + dirX < levelWidth && currY + dirY >= 0 && currY + dirY < levelHeight)
                {
                    break;
                }
            }

            currX += dirX;
            currY += dirY;

            if (!grid[currX, currY].active)
            {
                grid[currX, currY].active = true;
                grid[currX, currY].type = RoomType.Normal;
                roomsToPlace--;
            }
        }

        // Знаходимо пусті клітинки з рівно 1 сусідом для тупиків/цільових
        List<Tile> possibleEnds = new List<Tile>();
        for (int x = 0; x < levelWidth; x++)
        {
            for (int y = 0; y < levelHeight; y++)
            {
                if (!grid[x, y].active)
                {
                    int neighbors = 0;
                    if (IsActive(x, y + 1)) neighbors++;
                    if (IsActive(x + 1, y)) neighbors++;
                    if (IsActive(x, y - 1)) neighbors++;
                    if (IsActive(x - 1, y)) neighbors++;

                    if (neighbors == 1) possibleEnds.Add(grid[x, y]);
                }
            }
        }

        // Алгоритм Maximin для цільових точок
        List<Tile> extractions = new List<Tile>();
        Tile virtualStart = new Tile { x = startX, y = -1 }; // Враховуємо стартову кімнату при розрахунку дистанції
        extractions.Add(virtualStart);

        int extractionsToPlace = Mathf.Min(maxExtractions, possibleEnds.Count);
        for (int i = 0; i < extractionsToPlace; i++)
        {
            if (possibleEnds.Count == 0) break;

            Tile bestTile = null;
            float maxDistance = -1f;

            foreach (Tile candidate in possibleEnds)
            {
                float minToAnyExtraction = 9999f;
                foreach (Tile ext in extractions)
                {
                    float dist = Vector2.Distance(new Vector2(candidate.x, candidate.y), new Vector2(ext.x, ext.y));
                    if (dist < minToAnyExtraction) minToAnyExtraction = dist;
                }

                if (minToAnyExtraction > maxDistance)
                {
                    maxDistance = minToAnyExtraction;
                    bestTile = candidate;
                }
            }

            if (bestTile != null) SetSpecialRoom(RoomType.Extraction, bestTile, extractions, possibleEnds);
        }

        // Розстановка тупиків
        int deadEndsToPlace = Mathf.Min(maxDeadEnds, possibleEnds.Count);
        for (int i = 0; i < deadEndsToPlace; i++)
        {
            if (possibleEnds.Count == 0) break;

            Tile randomCandidate = possibleEnds[Random.Range(0, possibleEnds.Count)];
            SetSpecialRoom(RoomType.DeadEnd, randomCandidate, null, possibleEnds);
        }

        // Фізичне створення кімнат
        SpawnRooms();
    }

    private void SetSpecialRoom(RoomType type, Tile tile, List<Tile> extractionsList, List<Tile> possibleEnds)
    {
        tile.type = type;
        tile.active = true;
        if (extractionsList != null) extractionsList.Add(tile);
        possibleEnds.Remove(tile);

        possibleEnds.RemoveAll(p =>
            (p.x == tile.x && p.y == tile.y - 1) ||
            (p.x == tile.x + 1 && p.y == tile.y) ||
            (p.x == tile.x && p.y == tile.y + 1) ||
            (p.x == tile.x - 1 && p.y == tile.y)
        );
    }

    private bool IsActive(int x, int y)
    {
        if (x >= 0 && x < levelWidth && y >= 0 && y < levelHeight)
            return grid[x, y].active;
        return false;
    }

    private void SpawnRooms()
    {
        float[] standardRotations = { 0f, 90f, 180f, 270f };

        // Спавнимо стартову кімнату окремо (умовно у = -1 у масиві)
        if (startRoomPrefab != null)
        {
            GameObject startRoomObj = Instantiate(startRoomPrefab, Vector3.zero, Quaternion.identity, levelParent);

            // Шукаємо точку спавну в стартовій кімнаті
            Transform[] startPoints = startRoomObj.GetComponentsInChildren<Transform>();
            foreach (Transform t in startPoints)
            {
                if (t.name.Contains("Level Point"))
                {
                    startRoomSpawnPoint = t;
                    break;
                }
            }
        }

        for (int x = 0; x < levelWidth; x++)
        {
            for (int y = 0; y < levelHeight; y++)
            {
                if (!grid[x, y].active) continue;

                Vector3 position = new Vector3((x - levelWidth / 2) * roomSize, 0, (y + 1) * roomSize);
                Quaternion rotation = Quaternion.identity;
                GameObject prefabToSpawn = null;
                Tile tile = grid[x, y];

                // Перевірка сусідів (з урахуванням стартової кімнати для тих, що на у=0)
                bool neighborTop = IsActive(x, y + 1);
                bool neighborBottom = IsActive(x, y - 1) || (x == levelWidth / 2 && y == 0);
                bool neighborLeft = IsActive(x - 1, y);
                bool neighborRight = IsActive(x + 1, y);

                if (tile.type == RoomType.Normal)
                {
                    prefabToSpawn = normalRooms[Random.Range(0, normalRooms.Count)];
                    rotation = Quaternion.Euler(0, standardRotations[Random.Range(0, standardRotations.Length)], 0);
                }
                else if (tile.type == RoomType.Extraction || tile.type == RoomType.DeadEnd)
                {
                    // логіка повороту для кімнат з 1 проходом
                    if (neighborBottom) rotation = Quaternion.Euler(0, 0, 0); // Сусід знизу - повертаємо двері вниз
                    else if (neighborLeft) rotation = Quaternion.Euler(0, 90, 0); // зліва -> ліворуч
                    else if (neighborTop) rotation = Quaternion.Euler(0, 180, 0); // зверху -> вгору
                    else if (neighborRight) rotation = Quaternion.Euler(0, 270, 0); // справа -> праворуч

                    if (tile.type == RoomType.Extraction)
                        prefabToSpawn = extractionRooms[Random.Range(0, extractionRooms.Count)];
                    else
                        prefabToSpawn = deadEndRooms[Random.Range(0, deadEndRooms.Count)];
                }

                if (prefabToSpawn != null)
                {
                    GameObject roomObj = Instantiate(prefabToSpawn, position, rotation, levelParent);
                    RoomRotation wallHandler = roomObj.GetComponent<RoomRotation>();

                    // Якщо це звичайна кімната і скрипт є — налаштовуємо стіни
                    if (wallHandler != null)
                    {
                        wallHandler.SetupWalls(neighborTop, neighborBottom, neighborLeft, neighborRight, rotation.eulerAngles.y);
                    }

                    // Збираємо всі Level Points з цієї кімнати
                    Transform[] pointsInRoom = roomObj.GetComponentsInChildren<Transform>();
                    foreach (Transform t in pointsInRoom)
                    {
                        if (t.name.Contains("Level Point"))
                        {
                            allPatrolPoints.Add(t);
                        }
                    }
                }
            }
        }
    }

    private void BakeNavMesh()
    {
        if (navMeshSurface != null)
        {
            // будуємо навігаційну сітку поверх створених префабів
            navMeshSurface.BuildNavMesh();
            Debug.Log("NavMesh успішно запечено! Вороги можуть рухатися.");
        }
    }

    private void SpawnDoors()
    {
        if (doorPrefab == null) return;

        // Ставимо двері між стартовою кімнатою та першою кімнатою лабіринту
        Vector3 startRoomPos = Vector3.zero;
        Vector3 firstRoomPos = new Vector3(0, 0, roomSize); // Позиція кімнати [levelWidth / 2, 0]
        Vector3 startDoorPos = (startRoomPos + firstRoomPos) / 2f;

        Instantiate(doorPrefab, startDoorPos, Quaternion.Euler(0, 0, 0), levelParent);

        // Ставимо двері між усіма іншими кімнатами
        for (int x = 0; x < levelWidth; x++)
        {
            for (int y = 0; y < levelHeight; y++)
            {
                if (!grid[x, y].active) continue;

                // Визначаємо фізичну позицію поточної кімнати у світі
                Vector3 currentRoomPos = new Vector3((x - levelWidth / 2) * roomSize, 0.05f, (y + 1) * roomSize);

                // Перевіряємо, чи є кімната праворуч. якщо так - ставимо двері між ними.
                if (IsActive(x + 1, y))
                {
                    Vector3 rightRoomPos = new Vector3(((x + 1) - levelWidth / 2) * roomSize, 0.05f, (y + 1) * roomSize);
                    Vector3 doorPos = (currentRoomPos + rightRoomPos) / 2f; // знаходимо середину

                    Instantiate(doorPrefab, doorPos, Quaternion.Euler(0, 90, 0), levelParent);
                }

                // Перевіряємо, чи є кімната зверху. Якщо так - ставимо двері між ними.
                if (IsActive(x, y + 1))
                {
                    Vector3 topRoomPos = new Vector3((x - levelWidth / 2) * roomSize, 0.05f, ((y + 1) + 1) * roomSize);
                    Vector3 doorPos = (currentRoomPos + topRoomPos) / 2f;

                    Instantiate(doorPrefab, doorPos, Quaternion.Euler(0, 0, 0), levelParent);
                }
            }
        }
    }

    private void SpawnEntities()
    {
        // Спавн гравця
        if (playerCameraPrefab != null && startRoomSpawnPoint != null)
        {
            Vector3 spawnOffset = new Vector3(0, 1.1f, -3f);
            Vector3 finalPosition = startRoomSpawnPoint.position + spawnOffset;
            Instantiate(playerCameraPrefab, finalPosition, startRoomSpawnPoint.rotation);
        }
        else
        {
            Debug.LogWarning("Немає префабу гравця або точки спавну в стартовій кімнаті!");
        }

        // Спавн ворогів
        if (enemyPrefabs != null && enemyPrefabs.Count > 0 && allPatrolPoints.Count > 0)
        {
            // Створюємо копію списку точок, щоб не спавнити двох ворогів в одній точці
            List<Transform> availableSpawnPoints = new List<Transform>(allPatrolPoints);

            for (int i = 0; i < enemyCount; i++)
            {
                if (availableSpawnPoints.Count == 0) break;

                int randomPointIndex = Random.Range(0, availableSpawnPoints.Count);
                Transform spawnPoint = availableSpawnPoints[randomPointIndex];

                int randomEnemyIndex = Random.Range(0, enemyPrefabs.Count);
                GameObject selectedEnemyPrefab = enemyPrefabs[randomEnemyIndex];

                // Створюємо ворога і зберігаємо посилання на нього
                GameObject enemyObj = Instantiate(selectedEnemyPrefab, spawnPoint.position, spawnPoint.rotation, levelParent);

                // Шукаємо скрипт на створеному ворогу і даємо команду на старт
                EnemyController enemyScript = enemyObj.GetComponent<EnemyController>();
                if (enemyScript != null)
                {
                    enemyScript.InitializeEnemy();
                }

                availableSpawnPoints.RemoveAt(randomPointIndex); // Видаляємо точку зі списку доступних для спавну
            }
        }
    }
}

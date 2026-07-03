using System.Collections.Generic;
using UnityEngine;

public class ShopSpawner : MonoBehaviour
{
    [Header("Префаби зіль здоров'я")]
    public List<GameObject> potionHpPrefabs;

    [Header("Префаби апгрейдів")]
    public List<GameObject> upgradePrefabs;

    [Header("Точки спавну")]
    public List<Transform> hpSpawnPoints;
    public List<Transform> upgradeSpawnPoints;

    private void Start()
    {
        SpawnItemsOnTable(potionHpPrefabs, hpSpawnPoints);
        SpawnItemsOnTable(upgradePrefabs, upgradeSpawnPoints);
    }

    private void SpawnItemsOnTable(List<GameObject> itemsToPickFrom, List<Transform> spawnPoints)
    {
        if (itemsToPickFrom.Count == 0 || spawnPoints.Count == 0) return;

        foreach (Transform point in spawnPoints)
        {
            int randomIndex = Random.Range(0, itemsToPickFrom.Count);
            GameObject selectedPrefab = itemsToPickFrom[randomIndex];
            Instantiate(selectedPrefab, point.position, point.rotation, point);
        }
    }
}

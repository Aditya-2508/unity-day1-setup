using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinCount = 5;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-7.5f, -4f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(7.5f, 4f);

    void Start()
    {
        SpawnCoins();
    }

    void SpawnCoins()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("Coin Prefab is not assigned in the Inspector!");
            return;
        }

        for (int i = 0; i < coinCount; i++)
        {
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
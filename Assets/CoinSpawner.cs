using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinCount = 5;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-7.5f, -4f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(7.5f, 4f);
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private int maxAttemptsPerCoin = 20;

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
            Vector3 validPosition;
            if (TryGetFreePosition(out validPosition))
            {
                Instantiate(coinPrefab, validPosition, Quaternion.identity);
            }
        }
    }

    bool TryGetFreePosition(out Vector3 spawnPosition)
    {
        for (int attempt = 0; attempt < maxAttemptsPerCoin; attempt++)
        {
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector2 candidate = new Vector2(randomX, randomY);

            // Returns null only if no solid or trigger collider overlaps the circle
            if (Physics2D.OverlapCircle(candidate, checkRadius) == null)
            {
                spawnPosition = new Vector3(candidate.x, candidate.y, 0f);
                return true;
            }
        }

        spawnPosition = Vector3.zero;
        return false;
    }
}
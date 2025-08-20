using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public static CoinSpawner Instance;
    [SerializeField] private CoinType spawnType = CoinType.Gold;
    [SerializeField] private int coinsToSpawn = 5;
    public float spawnInterval = 0.1f;

    private Collider2D col;

    void Awake()
    {
        Instance = this;
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        // StartCoroutine(SpawnWave());
    }

    public void SpawnWave()
    {
        StartCoroutine(SpawnWaveCoroutine());
    }

    IEnumerator SpawnWaveCoroutine()
    {
        for (int i = 0; i < coinsToSpawn; i++)
        {
            float randomX = Random.Range(col.bounds.min.x, col.bounds.max.x);
            Vector3 spawnPos = new Vector3(randomX, col.bounds.max.y, 0f);
            CoinManager.Instance.SpawnCoin(spawnPos, spawnType, this);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public float GetGroundY()
    {
        return col.bounds.min.y;
    }

}

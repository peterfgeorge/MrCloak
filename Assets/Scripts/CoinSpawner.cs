using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public static CoinSpawner Instance;

    [Header("Chest Type")]
    public bool isPowerUpChest = false;   // Toggle in inspector

    [Header("Coin Chest Settings")]
    [SerializeField] public CoinType spawnType = CoinType.Gold;
    [SerializeField] public int coinsToSpawn = 5;
    public float spawnInterval = 0.1f;

    [Header("PowerUp Chest Settings")]
    [SerializeField] public PowerUpType powerUpType = PowerUpType.Blowhorn;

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

    public void SpawnPowerUp()
    {
        if (PowerUpManager.Instance == null) Debug.LogError("PowerUpManager.Instance is null!");
        if (PowerUpManager.Instance.uiTarget == null) Debug.LogError("UI target is null!");
        if (powerUpType == null) Debug.LogError("PowerUpType is null!");
        if (this == null) Debug.LogError("CoinSpawner (this) is null!");

        Debug.Log($"Spawning PowerUp of type: {powerUpType} at {col.bounds.center}");
        Vector3 spawnPos = new Vector3(col.bounds.center.x, col.bounds.max.y, 0f);
        PowerUpManager.Instance.SpawnPowerUp(spawnPos, powerUpType);
    }

    public float GetGroundY()
    {
        return col.bounds.min.y;
    }

}

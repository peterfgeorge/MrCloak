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
    public GameObject powerUpItem; // Shows only if isPowerUpChest == true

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
        if (powerUpItem != null)
        {
            Debug.Log("Spawning PowerUp Item");
            Vector3 spawnPos = new Vector3(col.bounds.center.x, col.bounds.max.y, 0f);
            PowerUpPickup newItem = Instantiate(powerUpItem, spawnPos, Quaternion.identity).GetComponent<PowerUpPickup>();
            PowerUpPickup p = Instantiate(powerUpItem, spawnPos, Quaternion.identity).GetComponent<PowerUpPickup>();
            p.Initialize(Vector3.zero); // Target pos will be set in Initialize
            // newItem.Initialize(Player.Instance.transform.position);
        }
        else
        {
            Debug.LogWarning("PowerUp Item not assigned in CoinSpawner.");
        }
    }

    public float GetGroundY()
    {
        return col.bounds.min.y;
    }

}

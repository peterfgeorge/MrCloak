using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public static CoinSpawner Instance;

    [Header("Chest Type")]
    public bool isPowerUpChest = false;
    public bool isVerticalChest = false;

    [Header("Coin Chest Settings")]
    [SerializeField] public CoinType spawnType = CoinType.Gold;
    public int coinsToSpawn = 5;
    public float spawnInterval = 0.1f;

    [Header("PowerUp Chest Settings")]
    [SerializeField] public PowerUpType powerUpType = PowerUpType.Blowhorn;

    private Collider2D col;
    private float minX, maxX, minY, maxY;
    bool facingLeft = true;

    void Awake()
    {
        Instance = this;
        col = GetComponent<BoxCollider2D>();
        if(col)
        {
            minX = col.bounds.min.x;
            maxX = col.bounds.max.x;
            minY = col.bounds.min.y;
            maxY = col.bounds.max.y;
            if(transform.parent)
            {
                float parentYRotation = transform.parent.eulerAngles.y;
                if (Mathf.Abs(parentYRotation - 180f) < 0.01f)
                {
                    facingLeft = false;
                }
            }
        }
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
            if (!isVerticalChest)
            {
                float randomX = Random.Range(minX, maxX);
                Vector3 spawnPos = new Vector3(randomX, maxY, 0f);
                CoinManager.Instance.SpawnCoin(spawnPos, spawnType, this);
            }
            else
            {
                float width = maxX - minX;
                float randomX = Random.Range(minX + width / 3, maxX - width / 3);
                float randomY = Random.Range(minY, maxY);
                Vector3 spawnPos = new Vector3(randomX, randomY, 0f);
                CoinManager.Instance.SpawnCoin(spawnPos, spawnType, this, isVerticalChest, facingLeft);
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void SpawnPowerUp()
    {
        if (PowerUpManager.Instance == null) Debug.LogError("PowerUpManager.Instance is null!");
        if (PowerUpManager.Instance.uiTarget == null) Debug.LogError("UI target is null!");
        if (powerUpType == null) Debug.LogError("PowerUpType is null!");
        if (this == null) Debug.LogError("CoinSpawner (this) is null!");

        //Debug.Log($"Spawning PowerUp of type: {powerUpType} at {col.bounds.center}");
        Vector3 spawnPos = new Vector3(col.bounds.center.x, col.bounds.max.y, 0f);
        PowerUpManager.Instance.SpawnPowerUp(spawnPos, powerUpType);
    }

    public float GetGroundY()
    {
        return minY;
    }

    public float GetGroundYVertical(float coinY)
    {
        return minY  + (coinY - minY) / 2f;
    }

}

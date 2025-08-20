using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class CoinManager : MonoBehaviour
{
    private Camera mainCam;
    public static CoinManager Instance;

    [Header("Coin Prefabs")]
    public GameObject goldCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject bronzeCoinPrefab;
    
    private Dictionary<CoinType, Queue<Coin>> coinPools = new Dictionary<CoinType, Queue<Coin>>();
    private Dictionary<CoinType, GameObject> prefabMap = new Dictionary<CoinType, GameObject>();

    [Header("Pooling")]
    public int poolSize = 50;

    [Header("UI Target")]
    public RectTransform uiTarget;
    private Transform uiWorldAnchor;     // world-space anchor for coins
    private Vector3 uiWorldPos;

    private Queue<Coin> pool = new Queue<Coin>();
    private List<Coin> activeCoins = new List<Coin>();

    void Awake()
    {
        if (Instance == null) Instance = this;

        // Map prefabs
        prefabMap[CoinType.Gold] = goldCoinPrefab;
        prefabMap[CoinType.Silver] = silverCoinPrefab;
        prefabMap[CoinType.Bronze] = bronzeCoinPrefab;

        // Create pool for each type
        foreach (var type in System.Enum.GetValues(typeof(CoinType)))
        {
            CoinType coinType = (CoinType)type;
            coinPools[coinType] = new Queue<Coin>();

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(prefabMap[coinType], transform);
                Coin coin = obj.GetComponent<Coin>();
                coin.coinType = coinType;
                obj.SetActive(false);
                coinPools[coinType].Enqueue(coin);
            }
        }
    }

    void Start()
    {
        mainCam = GameObject.Find("Cinemachine Brain").GetComponent<Camera>();
        CacheUIWorldPos();
    }

    void Update()
    {
        // Update UI world pos only if screen resized
        // if (Screen.width != lastWidth || Screen.height != lastHeight)
        CacheUIWorldPos();

        // Update all active coins
        for (int i = 0; i < activeCoins.Count; i++)
            activeCoins[i].ManagedUpdate(uiWorldPos);
    }

    private int lastWidth, lastHeight;
    private void CacheUIWorldPos()
    {
        // Get the screen position of the UI element
        Vector3 uiScreenPos = uiTarget.position;

        // Convert screen position to world position at Z = 0 (your coin plane)
        uiWorldPos = mainCam.ScreenToWorldPoint(new Vector3(uiScreenPos.x, uiScreenPos.y, 0f));

        // Cache screen size for detecting resize
        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }

    public Coin SpawnCoin(Vector3 position, CoinType type, CoinSpawner spawner)
    {
        if (!coinPools.ContainsKey(type) || coinPools[type].Count == 0) return null;

        Coin coin = coinPools[type].Dequeue();
        coin.gameObject.SetActive(true);
        coin.transform.position = position;
        coin.Initialize(spawner);
        activeCoins.Add(coin);
        return coin;
    }

    public void DespawnCoin(Coin coin)
    {
        activeCoins.Remove(coin);
        coin.gameObject.SetActive(false);
        pool.Enqueue(coin);
    }
}
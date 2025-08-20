using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class CoinManager : MonoBehaviour
{
    private Camera mainCam;
    public static CoinManager Instance;

    [Header("Pooling")]
    public GameObject coinPrefab;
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

        // Prewarm pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(coinPrefab, transform);
            Coin coin = obj.GetComponent<Coin>();
            obj.SetActive(false);
            pool.Enqueue(coin);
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

    public Coin SpawnCoin(Vector3 position)
    {
        if (pool.Count == 0) return null;

        Coin coin = pool.Dequeue();
        coin.gameObject.SetActive(true);
        coin.transform.position = position;
        coin.Initialize();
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

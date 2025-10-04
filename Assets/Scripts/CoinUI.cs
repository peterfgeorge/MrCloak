using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using MrCloak.Saving;

public class CoinUI : MonoBehaviour
{
    public static CoinUI Instance;

    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private Image coinImage;      // assign your UI Image in inspector
    [SerializeField] private float bounceAmount = 1.2f; // scale multiplier
    [SerializeField] private float bounceDuration = 0.15f;

    private float baseScale;

    public int coinCount;

    void Awake()
    {
        Instance = this;
        coinCount = 0;
        baseScale = coinImage.transform.localScale.x;
    }

    void Start()
    {
        // coinCount = SaveData.Active.data.currentMoneyAmount; This is now controlled by Level data
        // coinText.text = coinCount.ToString();
    }

    public void AddCoins(int amount)
    {
        coinCount += amount;
        CoinBounce();
        UpdateUI();
    }

    public void CoinBounce()
    {
        if (coinImage == null) return;

        // Always tween back to base scale after the bounce
        float targetScale = baseScale * bounceAmount;

        // Kill existing tweens (optional, ensures no weird stacking)
        coinImage.transform.DOKill();
        coinImage.transform.localScale = Vector3.one * baseScale;

        // Tween to target scale, then back to base
        coinImage.transform
            .DOScale(targetScale, bounceDuration)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(Ease.OutQuad);
    }

    private void UpdateUI()
    {
        coinText.text = coinCount.ToString();
    }

}

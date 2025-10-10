using UnityEngine;
using UnityEngine.UI;

public class ShovelUI : MonoBehaviour
{
    [SerializeField] Image shovelImage;
    private GameObject player;
    private RectTransform rt;
    private Vector3 originalScale;
    void Start()
    {
        rt = GetComponent<RectTransform>();
        originalScale = rt.localScale;
    }

    public void ShovelAcquired()
    {
        Color brighterShovel = shovelImage.color;
        brighterShovel.a = .9f;
        shovelImage.color = brighterShovel;
        StartCoroutine(GetComponent<PowerUpUI>().Bounce(rt, originalScale, 1.2f, 0.2f));
    }

    public void ShovelUsed()
    {
        Color darkerShovel = shovelImage.color;
        darkerShovel.a = .08f;
        shovelImage.color = darkerShovel;
    }
}

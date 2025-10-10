using UnityEngine;
using UnityEngine.UI;

public class KeyUI : MonoBehaviour
{
    [SerializeField] Image keyImage;
    private RectTransform rt;
    private Vector3 originalScale;
    void Start()
    {
        rt = GetComponent<RectTransform>();
        originalScale = rt.localScale;
    }
    public void KeyFound()
    {
        Color brighterKey = keyImage.color;
        brighterKey.a = .9f;
        keyImage.color = brighterKey;
        StartCoroutine(GetComponent<PowerUpUI>().Bounce(rt, originalScale, 1.2f, 0.2f));
    }
}

using UnityEngine;
using UnityEngine.UI;

public class KeyUI : MonoBehaviour
{
    [SerializeField] Image keyImage;
    public void KeyFound()
    {
        Color brighterKey = keyImage.color;
        brighterKey.a = .9f;
        keyImage.color = brighterKey;
    }
}

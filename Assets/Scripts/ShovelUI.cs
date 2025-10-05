using UnityEngine;
using UnityEngine.UI;

public class ShovelUI : MonoBehaviour
{
    [SerializeField] Image shovelImage;
    private GameObject player;

    public void ShovelAcquired()
    {
        Color brighterShovel = shovelImage.color;
        brighterShovel.a = .9f;
        shovelImage.color = brighterShovel;
    }

    public void ShovelUsed()
    {
        Color darkerShovel = shovelImage.color;
        darkerShovel.a = .08f;
        shovelImage.color = darkerShovel;
    }
}

using MrCloak.Player;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpUI : MonoBehaviour
{
    [SerializeField] public Image emptyImage;
    [SerializeField] public Image fullImage;

    private GameObject player;
    private bool isRolling;
    private float rollCooldown;
    private float percentageFilled;
    private float percentageDifference;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        emptyImage.type = Image.Type.Filled;
        fullImage.type = Image.Type.Filled;

        emptyImage.fillMethod = Image.FillMethod.Vertical;
        fullImage.fillMethod = Image.FillMethod.Vertical;

        emptyImage.fillOrigin = (int)Image.OriginVertical.Top;
        fullImage.fillOrigin = (int)Image.OriginVertical.Bottom;

        emptyImage.fillAmount = 0f;
        fullImage.fillAmount = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        rollCooldown = player.GetComponent<PlayerController>().rollCooldown;
        isRolling = player.GetComponent<PlayerController>().isRolling;

        if (isRolling)
        {
            fullImage.fillAmount = 0f;
            emptyImage.fillAmount = 1f;
        }
        else
        {
            percentageFilled = rollCooldown / 1.5f;
            percentageDifference = 1 - percentageFilled;

            fullImage.fillAmount = percentageFilled;
            emptyImage.fillAmount = percentageDifference;
        }        
    }
}

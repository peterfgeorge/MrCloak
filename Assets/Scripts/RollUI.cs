using MrCloak.Player;
using UnityEngine;
using UnityEngine.UI;

public class RollUI : MonoBehaviour
{
    [SerializeField] public Image rollEmpty;
    [SerializeField] public Image rollFull;

    private GameObject player;
    private bool isRolling;
    private float rollCooldown;
    private float percentageFilled;
    private float percentageDifference;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rollEmpty.type = Image.Type.Filled;
        rollFull.type = Image.Type.Filled;

        rollEmpty.fillMethod = Image.FillMethod.Vertical;
        rollFull.fillMethod = Image.FillMethod.Vertical;

        rollEmpty.fillOrigin = (int)Image.OriginVertical.Top;
        rollFull.fillOrigin = (int)Image.OriginVertical.Bottom;

        rollEmpty.fillAmount = 0f;
        rollFull.fillAmount = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        rollCooldown = player.GetComponent<PlayerController>().rollCooldown;
        isRolling = player.GetComponent<PlayerController>().isRolling;

        if (isRolling)
        {
            rollFull.fillAmount = 0f;
            rollEmpty.fillAmount = 1f;
        }
        else
        {
            percentageFilled = rollCooldown / 1.5f;
            percentageDifference = 1 - percentageFilled;

            rollFull.fillAmount = percentageFilled;
            rollEmpty.fillAmount = percentageDifference;
        }        
    }
}

using UnityEngine;
using MrCloak.Player;

public class DialogueTrigger : MonoBehaviour
{
    public TextAsset inkJSON;
    public Animator animator;
    public bool triggerOnce = true;
    private collectiblePickup collectiblePickup;
    public int itemCost = 0;
    public enum TriggerType
    {
        Light,
        BoxCollider,
        Interaction,
        PurchaseInteraction
    }
    [SerializeField] private TriggerType triggerType;
    GameObject player;
    PlayerController playerController;
    private bool wasAlerted = false;

    void Start()
    {
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (triggerType == TriggerType.Light)
        {
            if (!wasAlerted && playerController.guardsHaveBeenAlerted)
            {
                TriggerDialogue();
            }

            wasAlerted = playerController.guardsHaveBeenAlerted;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerType == TriggerType.BoxCollider && other.CompareTag("Player"))
        {
            TriggerDialogue();
        }
    }


    public void TriggerFromLight()
    {
        if (triggerType == TriggerType.Light)
        {
            TriggerDialogue();
        }
    }

    public void TriggerFromInteraction()
    {
        if (triggerType == TriggerType.Interaction)
        {
            collectiblePickup = GetComponent<collectiblePickup>();
            collectiblePickup.InstantHidePrompt();
            TriggerDialogue();
        }
    }
    public void TriggerFromPurchaseInteraction()
    {
        if (triggerType == TriggerType.PurchaseInteraction)
        {
            collectiblePickup = GetComponent<collectiblePickup>();
            collectiblePickup.InstantHidePrompt();
            DialogueManager.Instance.powerupSpawner = GetComponent<CoinSpawner>();
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
    {
        playerController.CantMove();
        DialogueManager.Instance.animator = animator;
        DialogueManager.Instance.itemCost = itemCost;
        DialogueManager.Instance.StartDialogue(inkJSON);

        if (triggerOnce)
        {
            Destroy(gameObject);
        }
    }

}

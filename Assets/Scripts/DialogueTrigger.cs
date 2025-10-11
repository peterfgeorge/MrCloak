using UnityEngine;
using MrCloak.Player;
using MrCloak.Saving;

public class DialogueTrigger : MonoBehaviour
{
    public TextAsset inkJSON;
    public Animator animator;
    public bool triggerOnce = true;
    public bool deleteUponPurchase = true;
    private collectiblePickup collectiblePickup;
    public int itemCost = 0;
    public enum TriggerType
    {
        Light,
        BoxCollider,
        Interaction,
        PurchaseInteraction,
        PermanentPurchaseInteraction,
        ExitNotInDemo
    }
    [SerializeField] private TriggerType triggerType;
    public TextAsset secondaryInkJSON;
    GameObject player;
    PlayerController playerController;
    private bool wasAlerted = false;

    void Start()
    {
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();

        if (deleteUponPurchase && triggerType == TriggerType.PermanentPurchaseInteraction)
        {
            if (SaveData.Active.data.permanentCollectedItems.Contains(gameObject.name))
            {
                Destroy(gameObject);
            }
        }
        else if (deleteUponPurchase && triggerType == TriggerType.BoxCollider)
        {
            if (SaveData.Active.data.oneTimeDialogues.Contains(gameObject.name))
            {
                Destroy(gameObject);
            }
        }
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
            if (deleteUponPurchase)
            {
                DialogueManager.Instance.permanentItemName = gameObject.name;
                DialogueManager.Instance.deleteUponPurchase = deleteUponPurchase;
                DialogueManager.Instance.triggerType = triggerType;
            }
            TriggerDialogue();
        }
        else if(triggerType == TriggerType.ExitNotInDemo && other.CompareTag("Player") && playerController.foundKey)
        {
            Debug.Log("Exit not in Demo Dialogue Triggered!");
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

    public void TriggerFromPermanentPurchaseInteraction()
    {
        if (triggerType == TriggerType.PermanentPurchaseInteraction)
        {
            collectiblePickup = GetComponent<collectiblePickup>();
            collectiblePickup.InstantHidePrompt();
            DialogueManager.Instance.powerupSpawner = GetComponent<CoinSpawner>();
            DialogueManager.Instance.permanentItemName = gameObject.name;
            DialogueManager.Instance.spriteRenderer = GetComponent<SpriteRenderer>();
            DialogueManager.Instance.triggerType = triggerType;
            DialogueManager.Instance.deleteUponPurchase = deleteUponPurchase;

            if (SaveData.Active.data.permanentCollectedItems.Contains(gameObject.name))
            {
                TriggerSecondaryDialogue();
            }
            else
            {
                TriggerDialogue();
            }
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

    public void TriggerSecondaryDialogue()
    {
        playerController.CantMove();
        DialogueManager.Instance.animator = animator;
        DialogueManager.Instance.itemCost = itemCost;
        DialogueManager.Instance.StartDialogue(secondaryInkJSON);

        if (triggerOnce)
        {
            Destroy(gameObject);
        }
    }

}

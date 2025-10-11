using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;
using MrCloak.Player;
using MrCloak.Saving;
using System;
using UnityEngine.Analytics;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public TextAsset inkFile;
    public Animator animator;
    public GameObject textbox;
    public GameObject choicePrefab;   // prefab with a TextMeshProUGUI
    public GameObject cursorPrefab;   // prefab with a TextMeshProUGUI ">"
    public bool isTalking = false;
    public bool isTyping = false;

    static Story story;
    TMP_Text nametag;
    TMP_Text message;
    List<string> tags;
    static Choice choiceSelected;
    RectTransform textBoxRect; // assign in inspector
    List<TextMeshProUGUI> choiceTexts;
    private float choiceWidth;
    private float totalWidth;
    float startX;
    private bool showingChoices = false;
    private bool canSelectInput = true;
    private bool dialogueActive = false;

    int currentChoiceIndex = 0;
    GameObject cursor;
    RectTransform cursorRT;

    GameObject player;
    PlayerController playerController;

    public TMP_Text moneyText;
    private int moneyAmount;
    public int itemCost;
    public DialogueTrigger.TriggerType triggerType;
    public CoinSpawner powerupSpawner;
    public string permanentItemName; // Name of the permanent item to add to SaveData
    public SpriteRenderer spriteRenderer;
    public bool deleteUponPurchase = true;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // ensure only one exists
    }
    void Start()
    {
        //story = new Story(inkFile.text);
        //nametag = textbox.transform.GetChild(0).GetComponent<TMP_Text>();
        message = textbox.transform.GetChild(0).GetComponent<TMP_Text>();
        tags = new List<string>();
        choiceSelected = null;

        textBoxRect = textbox.GetComponent<RectTransform>();
        totalWidth = textBoxRect.rect.width;

        cursor = Instantiate(cursorPrefab, textBoxRect);
        cursorRT = cursor.GetComponent<RectTransform>();
        cursor.GetComponent<TextMeshProUGUI>().color = Color.yellow;

        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (dialogueActive)
        {
            if (showingChoices)
            {
                if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                {
                    // Debug.Log("Right arrow pressed");
                    currentChoiceIndex = (currentChoiceIndex + 1) % choiceTexts.Count;
                    UpdateCursorPosition();
                }
                else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                {
                    // Debug.Log("Left arrow pressed");
                    currentChoiceIndex = (currentChoiceIndex - 1 + choiceTexts.Count) % choiceTexts.Count;
                    UpdateCursorPosition();
                }

                if (canSelectInput && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
                {
                    // Debug.Log("Confirm selection");
                    canSelectInput = false;
                    // Debug.Log("Choice selected text: " + story.currentChoices[currentChoiceIndex].text);
                    story.ChooseChoiceIndex(currentChoiceIndex);
                    AdvanceFromDecision();
                }
            }

            if (Input.GetKeyDown(KeyCode.Space) && canSelectInput && !isTyping)
            {
                canSelectInput = false;

                //is there more to the story
                // Debug.Log("can continue " + story.canContinue);
                // Debug.Log("current text " + story.currentText);
                if (story.canContinue)
                {
                    Debug.Log("Continuing story");
                    //nametag.text = "Gerald";
                    StartCoroutine(AdvanceDialogue());
                }
                else if (story.currentChoices.Count > 0)
                {
                    Debug.Log("Showing choices");
                    StartCoroutine(ShowChoices());
                }
                else
                {
                    Debug.Log("End of story reached");
                    FinishDialogue();
                }
            }

            if (Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.Space))
            {
                // Debug.Log("Input released");
                canSelectInput = true;
                // Debug.Log("can select input" + canSelectInput);
            }
        }
    }

    IEnumerator AdvanceDialogue()
    {
        isTyping = true;
        string currentSentence = story.Continue();
        Debug.Log("current sentence " + currentSentence);
        yield return ParseTags();
        // StopAllCoroutines();
        Debug.Log("Typing sentence");
        if (currentSentence != "")
        {
            StartCoroutine(TypeSentence(currentSentence));
        }
        else
        {
            if (story.canContinue)
            {
                currentSentence = story.Continue();
                Debug.Log("next current sentence " + currentSentence);
                StartCoroutine(TypeSentence(currentSentence));
            } else
            {
                Debug.Log("End of story reached");
                FinishDialogue();
            }
        }
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;

        int totalChars = sentence.Length;

        for (int i = 0; i <= totalChars; i++)
        {
            // Visible portion
            string visible = sentence.Substring(0, i);

            // Hidden portion (make it invisible but still take up space)
            string hidden = "";
            if (i < totalChars)
                hidden = "<color=#00000000>" + sentence.Substring(i) + "</color>";

            message.text = visible + hidden;

            yield return new WaitForSeconds(0f); // adjust typing speed
        }

        Debug.Log("Finished typing sentence");
        isTyping = false;
    }

    /*** Tag Parser ***/
    /// In Inky, you can use tags which can be used to cue stuff in a game.
    /// This is just one way of doing it. Not the only method on how to trigger events.
    IEnumerator ParseTags()
    {
        tags = story.currentTags;
        foreach (string t in tags)
        {
            string[] parts = t.Split(' ');

            string prefix = parts[0];
            string param = parts.Length > 1 ? parts[1] : null;

            switch (prefix.ToLower())
            {
                case "anim":
                    yield return PlayAnimationAndWait(param);
                    break;
                case "purchase":
                    CanPurchase();
                    break;
                case "color":
                    SetTextColor(param);
                    break;
                case "givecoins":
                    GiveCoins(param);
                    break;
            }
        }
    }

    // void SetAnimation(string _name)
    // {
    //     if (animator != null)
    //     {
    //         animator.Play(_name);
    //     }
    // }

    IEnumerator PlayAnimationAndWait(string animName)
    {
        textbox.SetActive(false);

        if (animator != null)
        {
            // Debug.Log("Playing animation: " + animName);
            animator.Play(animName, 0, 0f);
            // ✅ Wait one frame so Animator updates into the new state
            yield return null;

            // Get the new state info
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            // ✅ First wait until the animator is actually in the right state
            while (!stateInfo.IsName(animName))
            {
                yield return null;
                stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            }

            // ✅ Now wait until the state has fully played through once
            while (stateInfo.normalizedTime < 1f)
            {
                yield return null;
                stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            }

            // Debug.Log("Animation finished: " + animName);
            textbox.SetActive(true);
        }
    }

    void SetTextColor(string _color)
    {
        switch (_color)
        {
            case "red":
                message.color = Color.red;
                break;
            case "blue":
                message.color = Color.cyan;
                break;
            case "green":
                message.color = Color.green;
                break;
            case "white":
                message.color = Color.white;
                break;
            default:
                // Debug.Log($"{_color} is not available as a text color");
                break;
        }
    }

    IEnumerator ShowChoices()
    {
        isTyping = true;
        showingChoices = true;
        // Debug.Log("Showing choices");
        choiceTexts = new List<TextMeshProUGUI>();
        choiceWidth = totalWidth / story.currentChoices.Count;
        cursor.SetActive(true);
        cursorRT.sizeDelta = new Vector2(choiceWidth, cursorRT.sizeDelta.y);
        int lineCount = message.textInfo.lineCount;
        Debug.Log("Line count: " + lineCount);
        float textHeight = message.textInfo.textComponent.preferredHeight;
        Debug.Log("text height: " + textHeight);
        float offsetHeight = (textHeight / lineCount) * (lineCount - 1);




        startX = -totalWidth / 2 + choiceWidth / 2;

        for (int i = 0; i < story.currentChoices.Count; i++)
        {
            GameObject temp = Instantiate(choicePrefab, textBoxRect);
            RectTransform rt = temp.GetComponent<RectTransform>();

            // Set width
            rt.sizeDelta = new Vector2(choiceWidth, rt.sizeDelta.y);

            // Set position: evenly spaced, starting from the left edge
            rt.anchoredPosition = new Vector2(startX + i * choiceWidth, -offsetHeight);

            TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
            tmp.text = story.currentChoices[i].text;

            choiceTexts.Add(tmp);
        }

        UpdateCursorPosition();


        yield return new WaitUntil(() => { return choiceSelected != null; });
    }

    void UpdateCursorPosition()
    {
        RectTransform target = choiceTexts[currentChoiceIndex].GetComponent<RectTransform>();

        // Shift cursor to the left edge of the choice box
        // float leftEdgeX = target.anchoredPosition.x - target.rect.width / 2;

        cursorRT.anchoredPosition = new Vector2(startX + currentChoiceIndex * choiceWidth, target.anchoredPosition.y - 1f);
        // -10f is optional padding between cursor and text

        UpdateHighlight();
    }

    void UpdateHighlight()
    {
        for (int i = 0; i < choiceTexts.Count; i++)
        {
            choiceTexts[i].color = (i == currentChoiceIndex) ? Color.yellow : Color.white;
        }
    }

    // Tells the story which branch to go to
    public static void SetDecision(object element)
    {
        choiceSelected = (Choice)element;
        story.ChooseChoiceIndex(choiceSelected.index);
    }

    // After a choice was made, turn off the panel and advance from that choice
    void AdvanceFromDecision()
    {
        showingChoices = false;
        cursor.SetActive(false);
        // optionPanel.SetActive(false);
        for (int i = 0; i < choiceTexts.Count; i++)
        {
            Destroy(choiceTexts[i].gameObject);
        }
        choiceSelected = null;
        StartCoroutine(AdvanceDialogue());
    }

    public void StartDialogue(TextAsset inkJSON)
    {
        dialogueActive = true;
        story = new Story(inkJSON.text);
        isTalking = true;
        textbox.SetActive(true);
        StartCoroutine(AdvanceDialogue());
    }

    void FinishDialogue()
    {
        isTyping = false;
        isTalking = false;
        canSelectInput = true;
        textbox.SetActive(false);
        dialogueActive = false;
        playerController.CanMove();
        if (triggerType == DialogueTrigger.TriggerType.PermanentPurchaseInteraction && deleteUponPurchase)
        {
            Destroy(spriteRenderer.gameObject);
        }
        // this makes it so you can't retrigger specific box collider dialogues
        // the deleteUponPurchase bool is being reused here for convenience
        else if (triggerType == DialogueTrigger.TriggerType.BoxCollider && deleteUponPurchase)
        {
            if (!SaveData.Active.data.oneTimeDialogues.Contains(permanentItemName))
            {
                SaveData.Active.data.oneTimeDialogues.Add(permanentItemName);
            }
        }
        triggerType = DialogueTrigger.TriggerType.Interaction;
    }
    void CanPurchase()
    {
        moneyAmount = int.Parse(moneyText.text);
        // Debug.Log("Current money: " + moneyAmount + ", Item cost: " + itemCost);
        if (moneyAmount >= itemCost)
        {
            moneyAmount -= itemCost;
            moneyText.text = moneyAmount.ToString();
            story.ChoosePathString("Purchased");
            // Debug.Log("Item purchased");
            if (triggerType == DialogueTrigger.TriggerType.PurchaseInteraction)
            {
                powerupSpawner.SpawnPowerUp();
                Destroy(powerupSpawner.gameObject);
            }
            else if (triggerType == DialogueTrigger.TriggerType.PermanentPurchaseInteraction)
            {
                spriteRenderer.enabled = false; // hide the item in the scene
                if (!SaveData.Active.data.permanentCollectedItems.Contains(permanentItemName))
                {
                    Debug.Log("saving dis shit");
                    SaveData.Active.data.permanentCollectedItems.Add(permanentItemName);
                    // Debug.Log("Added " + permanentItemName + " to permanent collected items.");
                }
                else
                {
                    Debug.Log("Item " + permanentItemName + " already in permanent collected items.");
                }
            }
        }
        else
        {
            story.ChoosePathString("NotEnoughMoney");
            // Debug.Log("Not enough money to purchase item");
        }
        Debug.Log("Continuing story after purchase decision");
        AdvanceDialogue();
    }
    void GiveCoins(string coinAmount)
    {
        Debug.Log("giving coins for discovery" + coinAmount);
        CoinSpawner coinSpawner = GetComponent<CoinSpawner>();
        coinSpawner.coinsToSpawn = int.Parse(coinAmount);
        coinSpawner.SpawnWave();
        AdvanceDialogue();
    }
}

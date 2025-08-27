using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public TextAsset inkFile;
    public GameObject textbox;
    public GameObject choicePrefab;   // prefab with a TextMeshProUGUI
    public GameObject cursorPrefab;   // prefab with a TextMeshProUGUI ">"
    public bool isTalking = false;

    static Story story;
    TMP_Text nametag;
    TMP_Text message;
    List<string> tags;
    static Choice choiceSelected;
    RectTransform textBoxRect; // assign in inspector
    List<TextMeshProUGUI> choiceTexts;
    private float choiceWidth;

    int currentChoiceIndex = 0;
    GameObject cursor;
    RectTransform cursorRT;
    void Start()
    {
        story = new Story(inkFile.text);
        //nametag = textbox.transform.GetChild(0).GetComponent<TMP_Text>();
        message = textbox.transform.GetChild(0).GetComponent<TMP_Text>();
        tags = new List<string>();
        choiceSelected = null;

        textBoxRect = textbox.GetComponent<RectTransform>();
        float totalWidth = textBoxRect.rect.width;
        choiceWidth = totalWidth / story.currentChoices.Count;

        cursor = Instantiate(cursorPrefab, textBoxRect);
        cursorRT = cursor.GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //is there more to the story
            if (story.canContinue)
            {
                //nametag.text = "Gerald";
                AdvanceDialogue();

                //Are there any choices?
                if (story.currentChoices.Count > 0)
                {
                    StartCoroutine(ShowChoices());
                }
                else
                {
                    FinishDialogue();
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            currentChoiceIndex = (currentChoiceIndex + 1) % choiceTexts.Count;
            UpdateCursorPosition();
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            currentChoiceIndex = (currentChoiceIndex - 1 + choiceTexts.Count) % choiceTexts.Count;
            UpdateCursorPosition();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            // confirm selection
            var selected = story.currentChoices[currentChoiceIndex];
            story.ChooseChoiceIndex(currentChoiceIndex);
            AdvanceFromDecision();
        }
    }

    void FinishDialogue()
    {
        // isTalking = false;
        // textbox.SetActive(false);
    }

    void AdvanceDialogue()
    {
        string currentSentence = story.Continue();
        ParseTags();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentSentence));
    }

    IEnumerator TypeSentence(string sentence)
    { Debug.Log(sentence);
        message.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            message.text += letter;
            yield return null;
        }
        // CharacterScript tempSpeaker = GameObject.FindObjectOfType<CharacterScript>();
        // if (tempSpeaker.isTalking)
        // {
        //     SetAnimation("Idle");
        // }
        yield return null;
    }

    /*** Tag Parser ***/
    /// In Inky, you can use tags which can be used to cue stuff in a game.
    /// This is just one way of doing it. Not the only method on how to trigger events.
    void ParseTags()
    {
        tags = story.currentTags;
        foreach (string t in tags)
        {
            string prefix = t.Split(' ')[0];
            string param = t.Split(' ')[1];

            switch (prefix.ToLower())
            {
                case "anim":
                    SetAnimation(param);
                    break;
                case "color":
                    SetTextColor(param);
                    break;
            }
        }
    }

    void SetAnimation(string _name)
    {
        CharacterScript cs = GameObject.FindObjectOfType<CharacterScript>();
        cs.PlayAnimation(_name);
    }
    void SetTextColor(string _color)
    {
        switch(_color)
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
                Debug.Log($"{_color} is not available as a text color");
                break;
        }
    }

    IEnumerator ShowChoices()
    {
        Debug.Log("Showing choices");
        choiceTexts = new List<TextMeshProUGUI>();

        for (int i = 0; i < story.currentChoices.Count; i++)
        {
            GameObject temp = Instantiate(choicePrefab, textBoxRect);
            RectTransform rt = temp.GetComponent<RectTransform>();

            rt.sizeDelta = new Vector2(choiceWidth, rt.sizeDelta.y);
            rt.anchoredPosition = new Vector2(i * choiceWidth, 0);

            TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
            tmp.text = story.currentChoices[i].text;

            choiceTexts.Add(tmp);
        }

        yield return new WaitUntil(() => { return choiceSelected != null; });

        AdvanceFromDecision();
    }

    void UpdateCursorPosition()
    {
        RectTransform target = choiceTexts[currentChoiceIndex].GetComponent<RectTransform>();
        cursorRT.anchoredPosition = target.anchoredPosition + new Vector2(-20f, 0); // shift left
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
        // optionPanel.SetActive(false);
        for (int i = 0; i < choiceTexts.Count; i++)
        {
            Destroy(choiceTexts[i].gameObject);
        }
        choiceSelected = null;
        AdvanceDialogue();
    }    
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class DialogueLine
{
    [TextArea(2, 5)] public string text;
    public bool typeOut = true;
    public int fontSize = 24;
    public TextAlignment alignment = TextAlignment.Left;
    public float duration = 3f;
}

[Serializable]
public class CutsceneImage
{
    [Header("Visuals")]
    public Sprite sprite;
    public bool transitionToBlack;

    [Header("Audio")]
    public AudioClip sfx;

    [Header("Dialogue/Text")]
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    [Header("Timing")]
    public float duration = 3f;

    [Header("Animation")]
    public CutsceneAnim animation = CutsceneAnim.None;
}

public enum TextAlignment
{
    Left,
    Center,
    Right,
    MiddleCenter
}

public enum CutsceneAnim
{
    None,
    Fall
}
public class IntroCutsceneManager : MonoBehaviour
{
    [Header("Cutscene Frames")]
    public List<CutsceneImage> cutsceneImages = new List<CutsceneImage>();

    private GameObject currentImageObject;
    private GameObject nextImageObject;
    private TMP_Text message;
    private AudioSource audioSource;
    private int currentImageIndex = 0;
    private int currentDialogueIndex = 0;

    void Start()
    {
        currentImageObject = transform.GetChild(0).gameObject;
        nextImageObject = transform.GetChild(1).gameObject;
        message = transform.GetChild(2).GetComponent<TMP_Text>();

        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
        Debug.Log(audioSource.clip.name);

        nextImageObject.GetComponent<UnityEngine.UI.Image>().sprite = cutsceneImages[0].sprite;
        StartCoroutine(FadeInImage(nextImageObject, 1f));
    }

    void Update()
    {

    }

    private IEnumerator FadeInImage(GameObject imageObject, float duration)
    {
        Image img = imageObject.GetComponent<Image>();
        if (img == null) yield break;

        Color startColor = img.color;
        startColor.a = 0f;
        img.color = startColor;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            Color c = img.color;
            c.a = Mathf.Lerp(0f, 1f, t);
            img.color = c;
            yield return null;
        }

        // Ensure it ends at full alpha
        Color finalColor = img.color;
        finalColor.a = 1f;
        img.color = finalColor;

        StartCoroutine(SwapImagesAndWait());
        yield return null;
    }

    private IEnumerator SwapImagesAndWait()
    {
        float duration = cutsceneImages[currentImageIndex].duration;
        bool transitionToBlack = cutsceneImages[currentImageIndex].transitionToBlack;

        currentImageObject.GetComponent<Image>().sprite = nextImageObject.GetComponent<Image>().sprite;
        currentImageObject.GetComponent<Image>().color = nextImageObject.GetComponent<Image>().color;
        nextImageObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

        string tempMessage = cutsceneImages[currentImageIndex].dialogueLines[currentDialogueIndex].text;
        int fontSize = cutsceneImages[currentImageIndex].dialogueLines[currentDialogueIndex].fontSize;
        TextAlignment alignment = cutsceneImages[currentImageIndex].dialogueLines[currentDialogueIndex].alignment;
        int curImageIndex = currentImageIndex;

        if (currentImageIndex + 1 < cutsceneImages.Count)
        {
            nextImageObject.GetComponent<Image>().sprite = cutsceneImages[currentImageIndex + 1].sprite;
            currentImageIndex++;
        }

        StartCoroutine(PlayDialogue(curImageIndex));

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }

        currentDialogueIndex = 0;
        if (transitionToBlack)
        {
            StartCoroutine(FadeOutImage(currentImageObject, 1f));
        }
        else
        {
            StartCoroutine(FadeInImage(nextImageObject, 1f));
        }


        yield return null;
    }

    private IEnumerator FadeOutImage(GameObject imageObject, float duration)
    {
        Image img = imageObject.GetComponent<Image>();
        if (img == null) yield break;

        Color startColor = img.color;
        startColor.a = 1f;
        img.color = startColor;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            Color c = img.color;
            c.a = Mathf.Lerp(1f, 0f, t);
            img.color = c;
            yield return null;
        }

        // Ensure it ends at full transparency
        Color finalColor = img.color;
        finalColor.a = 0f;
        img.color = finalColor;

        StartCoroutine(FadeInImage(nextImageObject, 1f));
        yield return null;
    }

    IEnumerator PlayDialogue(int curImageIndex)
    {
        currentDialogueIndex = 0;

        while (currentDialogueIndex < cutsceneImages[curImageIndex].dialogueLines.Count)
        {
            Debug.Log("Starting dialogue line: " +
                cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].text);

            // Wait until TypeSentence finishes before continuing
            yield return StartCoroutine(TypeSentence(curImageIndex));

            currentDialogueIndex++;
        }

        Debug.Log("All dialogue finished for image " + curImageIndex);
    }

    IEnumerator TypeSentence(int curImageIndex = 0)
    {
        string sentence = cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].text;
        int totalChars = cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].text.Length;
        float time = 0f;
        float duration = cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].duration;
        int fontSize = cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].fontSize;
        TextAlignment alignment = cutsceneImages[curImageIndex].dialogueLines[currentDialogueIndex].alignment;

        if (fontSize != 0)
            message.fontSize = fontSize;

        if (alignment == TextAlignment.Center)
            message.alignment = TextAlignmentOptions.Center;
        else if (alignment == TextAlignment.Right)
            message.alignment = TextAlignmentOptions.Right;
        else if (alignment == TextAlignment.Left)
            message.alignment = TextAlignmentOptions.Left;

        for (int i = 0; i <= totalChars; i++)
        {
            // Visible portion
            string visible = sentence.Substring(0, i);

            // Hidden portion (make it invisible but still take up space)
            string hidden = "";
            if (i < totalChars)
                hidden = "<color=#00000000>" + sentence.Substring(i) + "</color>";

            message.text = visible + hidden;

            if (i > 0)
            {
                if (sentence[i - 1] == ',' || sentence[i - 1] == '.' && !visible.Contains("Mr"))
                {
                    yield return new WaitForSeconds(0.5f);
                }
                else
                {
                    yield return new WaitForSeconds(0.05f); // adjust typing speed
                }
            }
        }

        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }

        Debug.Log("Finished typing sentence");
        yield return null;
    }
}

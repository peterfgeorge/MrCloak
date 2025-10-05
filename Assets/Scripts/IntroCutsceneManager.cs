using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using MrCloak.Utilities.Extensions;
using MrCloak.UI;
using MrCloak;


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

    [Header("Image Duration")]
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
    private GameObject mrCloakFalling;
    private GameObject messageObject;
    private GameObject skipMessageObject;
    private TMP_Text skipMessage;
    private TMP_Text message;
    private GameObject mrCloakTitleText;
    private AudioSource audioSource;
    private int currentImageIndex = 0;
    private int currentDialogueIndex = 0;
    public string introCutscene = "Scenes/Cutscenes/IntroCutscene";

    void Start()
    {
        currentImageObject = transform.GetChild(0).gameObject;
        nextImageObject = transform.GetChild(1).gameObject;
        messageObject = transform.GetChild(2).gameObject;
        message = messageObject.GetComponent<TMP_Text>();
        mrCloakFalling = transform.GetChild(3).gameObject;
        mrCloakTitleText = transform.GetChild(4).gameObject;
        skipMessageObject = transform.GetChild(5).gameObject;
        skipMessage = skipMessageObject.GetComponent<TMP_Text>();
        mrCloakFalling.SetActive(false);

        skipMessage.maxVisibleCharacters = skipMessage.text.Length;
        SetAllAlpha(0f);

        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
        Debug.Log(audioSource.clip.name);

        nextImageObject.GetComponent<UnityEngine.UI.Image>().sprite = cutsceneImages[0].sprite;
        StartCoroutine(FadeInImage(nextImageObject, 1f));
    }

    [SerializeField] private float fadeTime = 0.5f;         // fade to baseAlpha
    [SerializeField] private float baseAlpha = 0.15f;       // faint alpha for full text
    [SerializeField] private float holdLetterInterval = 0.1f; // time between lighting characters
    [SerializeField] private float holdExtraTime = 0.3f;      // extra time after all letters lit

    private Coroutine inputRoutine;
    private bool isHolding;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isHolding = true;
            if (inputRoutine == null)
                inputRoutine = StartCoroutine(HandleSpaceInput());
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isHolding = false;

            if (inputRoutine != null)
            {
                StopCoroutine(inputRoutine);
                inputRoutine = null;
            }

            StartCoroutine(FadeOutSkip());
        }
    }

    IEnumerator HandleSpaceInput()
    {
        // Fade entire message to baseAlpha over fadeTime
        float t = 0f;
        while (t < fadeTime && isHolding)
        {
            t += Time.deltaTime;
            SetAllAlpha(Mathf.Lerp(0f, baseAlpha, t / fadeTime));
            yield return null;
        }
        SetAllAlpha(baseAlpha);

        // Start lighting letters one by one to full alpha
        int total = skipMessage.text.Length;
        for (int i = 0; i < total && isHolding; i++)
        {
            SetCharAlpha(i, 1f);
            yield return new WaitForSeconds(holdLetterInterval);
        }

        // Wait extra time after all letters lit
        float holdTime = 0f;
        while (holdTime < holdExtraTime && isHolding)
        {
            holdTime += Time.deltaTime;
            yield return null;
        }

        // If still holding, trigger skip
        if (isHolding)
        {
            StopAllCoroutines();
            StartCoroutine(TitleText());
        }
    }

    IEnumerator FadeOutSkip()
    {
        skipMessage.ForceMeshUpdate();
        var textInfo = skipMessage.textInfo;
        float[] startAlphas = new float[textInfo.characterCount];

        // Capture current alpha, but clamp anything above baseAlpha to baseAlpha
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            int meshIndex = textInfo.characterInfo[i].materialReferenceIndex;
            int vertexIndex = textInfo.characterInfo[i].vertexIndex;
            Color32[] vertexColors = textInfo.meshInfo[meshIndex].colors32;
            float charAlpha = vertexColors[vertexIndex].a / 255f;

            // If alpha > baseAlpha, treat it as baseAlpha
            startAlphas[i] = charAlpha > baseAlpha ? baseAlpha : charAlpha;
        }

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float ratio = t / fadeTime;

            for (int i = 0; i < textInfo.characterCount; i++)
            {
                float alpha = Mathf.Lerp(startAlphas[i], 0f, ratio);
                SetCharAlpha(i, alpha);
            }

            yield return null;
        }

        // Ensure all fully faded out
        SetAllAlpha(0f);
    }
    void SetAllAlpha(float alpha)
    {
        skipMessage.ForceMeshUpdate();
        var textInfo = skipMessage.textInfo;
        for (int i = 0; i < textInfo.characterCount; i++)
            SetCharAlpha(i, alpha);
    }

    void SetCharAlpha(int index, float alpha)
    {
        var textInfo = skipMessage.textInfo;
        if (index >= textInfo.characterCount) return;

        int meshIndex = textInfo.characterInfo[index].materialReferenceIndex;
        int vertexIndex = textInfo.characterInfo[index].vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[meshIndex].colors32;

        for (int j = 0; j < 4; j++)
            vertexColors[vertexIndex + j].a = (byte)(alpha * 255);

        skipMessage.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }




    private IEnumerator FadeInImage(GameObject imageObject, float duration)
    {
        if (cutsceneImages[currentImageIndex].animation == CutsceneAnim.Fall) // For readability this code is doing the same thing as the else block but also starts the fall animation
        {
            Image img = imageObject.GetComponent<Image>();
            if (img == null) yield break;

            Color startColor = img.color;
            startColor.a = 0f;
            img.color = startColor;

            // Start fall animation 8 to 5.5 in scale over 2 seconds
            mrCloakFalling.SetActive(true);
            mrCloakFalling.transform.localScale = new Vector3(8f, 8f, 8f);
            Vector3 startScale = new Vector3(8f, 8f, 8f);
            Vector3 endScale = new Vector3(5.5f, 5.5f, 5.5f);
            float animDuration = 2f;
            float time = 0f;

            while (time < animDuration)
            {
                float t = time / animDuration;
                mrCloakFalling.transform.localScale = Vector3.Lerp(startScale, endScale, t);

                Color c = img.color;
                c.a = Mathf.Lerp(0f, 1f, t);
                img.color = c;

                if (mrCloakFalling.transform.localScale.x < 5.6)
                {
                    mrCloakFalling.transform.localScale = endScale;
                    break;
                }

                time += Time.deltaTime;
                yield return null;
            }
            Color finalColor = img.color;
            finalColor.a = 0f;
            img.color = finalColor;
            mrCloakFalling.transform.localScale = endScale;
            mrCloakFalling.SetActive(false);
            StartCoroutine(SwapImagesAndWait());
        }
        else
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

    }

    private IEnumerator SwapImagesAndWait()
    {
        float duration = cutsceneImages[currentImageIndex].duration;
        bool transitionToBlack = cutsceneImages[currentImageIndex].transitionToBlack;

        currentImageObject.GetComponent<Image>().sprite = nextImageObject.GetComponent<Image>().sprite;
        currentImageObject.GetComponent<Image>().color = nextImageObject.GetComponent<Image>().color;
        nextImageObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

        int curImageIndex = currentImageIndex;

        if (currentImageIndex + 1 < cutsceneImages.Count)
        {
            nextImageObject.GetComponent<Image>().sprite = cutsceneImages[currentImageIndex + 1].sprite;
            currentImageIndex++;
        }

        if (cutsceneImages[curImageIndex].dialogueLines.Count > 0)
        {
            yield return StartCoroutine(PlayDialogue(curImageIndex));
        }


        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }

        currentDialogueIndex = 0;
        if (transitionToBlack)
        {
            StartCoroutine(FadeOutImage(currentImageObject, .5f));
        }
        else
        {
            StartCoroutine(FadeInImage(nextImageObject, .5f));
        }
        //}



        yield return null;
    }

    private IEnumerator FadeOutImage(GameObject imageObject, float duration)
    {
        message.text = "";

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

        if (currentImageIndex + 1 >= cutsceneImages.Count)
        {
            StartCoroutine(EndSequence());
            yield break;
        }

        Debug.Log("All dialogue finished for image " + curImageIndex);
    }

    IEnumerator TypeSentence(int curImageIndex = 0)
    {
        message.text = "";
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
                    yield return new WaitForSeconds(0.3f);
                }
                else
                {
                    yield return new WaitForSeconds(0.04f); // adjust typing speed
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

    private IEnumerator EndSequence()
    {
        float time = 0f;
        float duration = 2f;
        float startAlpha = message.alpha;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            message.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        message.alpha = 0f;

        yield return new WaitForSeconds(2f);

        yield return StartCoroutine(TitleText());
    }

    private IEnumerator TitleText()
    {
        messageObject.SetActive(false);
        skipMessageObject.SetActive(false);
        currentImageObject.SetActive(false);
        nextImageObject.SetActive(false);
        mrCloakFalling.SetActive(false);

        mrCloakTitleText.GetComponent<TMP_Text>().alpha = 1f;
        yield return new WaitForSeconds(3f);
        TransitionController.LoadWithTransition(gameObject.scene, introCutscene, "Intro Transition").DontAwait();

        yield return null;
    }
}

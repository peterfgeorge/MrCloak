using System;
using System.Collections;
using System.Collections.Generic;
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
    private AudioSource audioSource;
    private int currentImageIndex = 0;

    void Start()
    {
        currentImageObject = transform.GetChild(0).gameObject;
        nextImageObject = transform.GetChild(1).gameObject;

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
        if (currentImageIndex + 1 < cutsceneImages.Count)
        {
            nextImageObject.GetComponent<Image>().sprite = cutsceneImages[currentImageIndex + 1].sprite;
            currentImageIndex++;
        }

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            yield return null;
        }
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
}

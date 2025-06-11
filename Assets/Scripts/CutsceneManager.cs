using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public Image blackFadeImage;
    public Image whiteFlashImage;
    public Image cutsceneImage;

    public Sprite frame1;
    public Sprite frame2;

    public void TriggerCutscene(System.Action gameOverCallback)
    {
        StartCoroutine(PlayCutscene(gameOverCallback));
    }

    private IEnumerator PlayCutscene(System.Action gameOverCallback)
    {
        Time.timeScale = 0f; // Pause game time
        cutsceneImage.gameObject.SetActive(true);
        blackFadeImage.gameObject.SetActive(true);
        whiteFlashImage.gameObject.SetActive(true);

        // Set everything to black first
        SetAlpha(blackFadeImage, 1f);
        SetAlpha(cutsceneImage, 0f);
        SetAlpha(whiteFlashImage, 0f);

        // yield return WaitRealtime(0.5f); // Hold black screen

        // Fade in first frame over 1 second
        cutsceneImage.sprite = frame1;
        yield return FadeImage(cutsceneImage, 0f, 1f, 1f);

        // yield return WaitRealtime(.25f); // Hold frame

        // Flash white
        yield return FadeImage(whiteFlashImage, 0f, 1f, 0.25f);
        cutsceneImage.sprite = frame2;
        yield return FadeImage(whiteFlashImage, 1f, 0f, 0.25f);

        // Fade to black
        yield return FadeOutImage(cutsceneImage, 1f, 0f, .75f);

        // yield return WaitRealtime(0.5f); // Hold black

        // Clean up
        // blackFadeImage.gameObject.SetActive(false);
        whiteFlashImage.gameObject.SetActive(false);
        cutsceneImage.gameObject.SetActive(false);
        
        gameOverCallback?.Invoke(); // Call the game over callback
    }

    private IEnumerator FadeImage(Image img, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // Easing function: ease-in (slow start, fast end)
            float easedT = t * t; // Quadratic ease-in
            // Optional: float easedT = t * t * t; // Cubic for even slower start

            SetAlpha(img, Mathf.Lerp(startAlpha, endAlpha, easedT));
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }
        SetAlpha(img, endAlpha);
    }

    private IEnumerator FadeOutImage(Image img, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;

            // Easing function: ease-out (fast start, slow end)
            float easedT = 1f - (1f - t) * (1f - t); // Quadratic
            // Optional: float easedT = 1f - Mathf.Pow(1f - t, 3); // Cubic

            SetAlpha(img, Mathf.Lerp(startAlpha, endAlpha, easedT));
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }
        SetAlpha(img, endAlpha);
    }

    private void SetAlpha(Image img, float alpha)
    {
        var color = img.color;
        color.a = alpha;
        img.color = color;
    }

    private IEnumerator WaitRealtime(float seconds)
    {
        float endTime = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < endTime)
        {
            yield return null;
        }
    }
}

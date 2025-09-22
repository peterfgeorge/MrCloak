using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.Systems
{
    public class CutsceneManager : MonoBehaviour
    {
        public Image blackFadeImage;
        public Image whiteFlashImage;
        public Image gameOverCutsceneImage;
        public Image gameOverCutsceneImageInverted;
        public Image exitCutsceneImage;

        public Sprite frame1;
        public Sprite frame2;
        public Sprite[] deathCutsceneFrames;

        public Sprite[] cutsceneFrames6;
        public Sprite[] henchmanDeathFrames;
        public Sprite[] flashlightGuyDeathFrames;
        public Sprite[] wizardDeathFrames;
        public Sprite[] fireballDeathFrames;
        public Sprite[] spiderDeathFrames;
        void Start()
        {
            deathCutsceneFrames = henchmanDeathFrames;
            frame1 = deathCutsceneFrames[0];
            frame2 = deathCutsceneFrames[1];
        }
        public async Awaitable PlayGameOverCutscene()
        {
            frame1 = deathCutsceneFrames[0];
            frame2 = deathCutsceneFrames[1];
            
            Time.timeScale = 0f; // Pause game time
            gameOverCutsceneImage.gameObject.SetActive(true);
            gameOverCutsceneImageInverted.gameObject.SetActive(true);
            blackFadeImage.gameObject.SetActive(true);
            whiteFlashImage.gameObject.SetActive(true);

            // Set everything to black first
            SetAlpha(blackFadeImage, 1f);
            SetAlpha(gameOverCutsceneImage, 1f);
            SetAlpha(gameOverCutsceneImageInverted, 0f);
            SetAlpha(whiteFlashImage, 0f);

            // yield return WaitRealtime(0.5f); // Hold black screen

            // Fade in first frame over 1 second
            gameOverCutsceneImage.sprite = frame1;
            // yield return FadeImage(cutsceneImage, 0f, 1f, 1f);

            await WaitRealtime(.75f); // Hold frame

            // Flash white
            await FadeImage(whiteFlashImage, 0f, 1f, 0.25f);
            gameOverCutsceneImage.sprite = frame2;
            SetAlpha(gameOverCutsceneImage, 0f);
            SetAlpha(gameOverCutsceneImageInverted, 1f);
            gameOverCutsceneImageInverted.sprite = frame2;
            await WaitRealtime(.25f);
            SetAlpha(gameOverCutsceneImageInverted, 0f);
            SetAlpha(gameOverCutsceneImage, 1f);

            await FadeImage(whiteFlashImage, 1f, 0f, 0.25f);

            // Fade to black
            await FadeOutImage(gameOverCutsceneImage, 1f, 0f, .5f);

            // yield return WaitRealtime(0.5f); // Hold black

            // Clean up
            // blackFadeImage.gameObject.SetActive(false);
            whiteFlashImage.gameObject.SetActive(false);
            gameOverCutsceneImage.gameObject.SetActive(false);
            gameOverCutsceneImageInverted.gameObject.SetActive(false);
        }

        public async Awaitable PlayExitCutscene()
        {
            Time.timeScale = 0f;

            blackFadeImage.gameObject.SetActive(true);
            SetAlpha(blackFadeImage, 0f); // Start transparent
        

            // Fade screen to black over 1.5 seconds
            await FadeImage(blackFadeImage, 0f, 1f, 1.5f);

            // Immediately show the first cutscene frame after fade is complete
            exitCutsceneImage.sprite = cutsceneFrames6[0];
            exitCutsceneImage.gameObject.SetActive(true);
            SetAlpha(exitCutsceneImage, 1f); // Fully visible, no fade-in

            // Start fading black to transparent over 1.75s — but don't wait
            StartCoroutine(FadeImage(blackFadeImage, 1f, 0f, 1.75f));

            // Immediately begin playing cutscene frames
            for (int i = 1; i < 7; i++)
            {
                await WaitRealtime(0.5f);
                exitCutsceneImage.sprite = cutsceneFrames6[i];

                // Start fading back to black when 6th frame starts (i == 5)
                if (i == 5)
                {
                    StartCoroutine(FadeOutImage(blackFadeImage, 0f, 1f, 1f));
                }
            }


            // Wait 1 second to let final fade complete
            await WaitRealtime(.5f);

            // Clean up
            // exitCutsceneImage.gameObject.SetActive(false);
            // blackFadeImage.gameObject.SetActive(false);

            // Time.timeScale = 1f;
        }

        private async Awaitable FadeImage(Image img, float startAlpha, float endAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float t = elapsed / duration;

                // Easing function: ease-in (slow start, fast end)
                float easedT = t * t; // Quadratic ease-in
                // Optional: float easedT = t * t * t; // Cubic for even slower start

                SetAlpha(img, Mathf.Lerp(startAlpha, endAlpha, easedT));
                await Awaitable.NextFrameAsync();
                elapsed += Time.unscaledDeltaTime;
            }
            SetAlpha(img, endAlpha);
        }

        private async Awaitable FadeOutImage(Image img, float startAlpha, float endAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float t = elapsed / duration;

                // Easing function: ease-out (fast start, slow end)
                float easedT = 1f - (1f - t) * (1f - t); // Quadratic
                // Optional: float easedT = 1f - Mathf.Pow(1f - t, 3); // Cubic

                SetAlpha(img, Mathf.Lerp(startAlpha, endAlpha, easedT));
                await Awaitable.NextFrameAsync();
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

        private async Awaitable WaitRealtime(float seconds)
        {
            float endTime = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < endTime)
            {
                await Awaitable.NextFrameAsync();
            }
        }
    }
}

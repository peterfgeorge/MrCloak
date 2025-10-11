using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MrCloak
{
    public class UICredits : MonoBehaviour
    {
        [Header("References")]
        public CanvasGroup canvasGroup;              // Credits UI
        public GameObject ArtAssets;                 // Non-UI visuals to fade
        public CanvasGroup otherCanvasGroup;         // UI to fade OUT when credits fade IN

        [Header("Settings")]
        public float fadeDuration = 1f;

        private SpriteRenderer[] spriteRenderers;
        private Coroutine fadeRoutine;

        void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (ArtAssets != null)
                spriteRenderers = ArtAssets.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
        }

        public void FadeInCredits()
        {
            Debug.Log("In credits code");
            canvasGroup.gameObject.SetActive(true);

            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);

            fadeRoutine = StartCoroutine(Fade(1f, fadeOutOthers: true));
        }

        public void FadeOutCredits()
        {
            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);

            fadeRoutine = StartCoroutine(Fade(0f, fadeOutOthers: false, () =>
            {
                gameObject.SetActive(false); // deactivate after fade finishes
            }));
        }

        private IEnumerator Fade(float targetAlpha, bool fadeOutOthers = false, System.Action onComplete = null)
        {
            float startAlpha = canvasGroup.alpha;
            float t = 0f;

            // Record starting sprite alpha values (in case they differ)
            float[] startSpriteAlphas = new float[spriteRenderers.Length];
            for (int i = 0; i < spriteRenderers.Length; i++)
                startSpriteAlphas[i] = spriteRenderers[i].color.a;

            // Determine otherCanvasGroup fade
            float otherStartAlpha = otherCanvasGroup ? otherCanvasGroup.alpha : 0f;
            float otherTargetAlpha = 0f;
            
            if (otherCanvasGroup)
            {
                if (fadeOutOthers)
                {
                    // Fade out when credits fade in
                    otherTargetAlpha = 0f;
                }
                else
                {
                    // Fade in when credits fade out
                    otherCanvasGroup.gameObject.SetActive(true); // make sure it's active
                    otherTargetAlpha = 1f;
                }
            }

            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float lerp = Mathf.Clamp01(t / fadeDuration);

                // Fade this UI
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, lerp);

                // Fade this UI’s sprite visuals
                for (int i = 0; i < spriteRenderers.Length; i++)
                {
                    var color = spriteRenderers[i].color;
                    color.a = Mathf.Lerp(startSpriteAlphas[i], targetAlpha, lerp);
                    spriteRenderers[i].color = color;
                }

                // Fade the other UI
                if (otherCanvasGroup)
                    otherCanvasGroup.alpha = Mathf.Lerp(otherStartAlpha, otherTargetAlpha, lerp);

                yield return null;
            }

            // Snap to final state
            canvasGroup.alpha = targetAlpha;
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                var color = spriteRenderers[i].color;
                color.a = targetAlpha;
                spriteRenderers[i].color = color;
            }

            if (otherCanvasGroup)
                otherCanvasGroup.alpha = otherTargetAlpha;

            // Optional: toggle interactability
            canvasGroup.interactable = targetAlpha > 0.9f;
            canvasGroup.blocksRaycasts = targetAlpha > 0.9f;

            // If fading out, deactivate the credits; if fading in, deactivate the other canvas group at the end
            if (fadeOutOthers && Mathf.Approximately(otherTargetAlpha, 0f))
                otherCanvasGroup.gameObject.SetActive(false);

            if (Mathf.Approximately(targetAlpha, 0f))
                canvasGroup.gameObject.SetActive(false);

            onComplete?.Invoke();
        }

    }
}

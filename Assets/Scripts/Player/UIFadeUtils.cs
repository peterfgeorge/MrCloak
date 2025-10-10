using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MrCloak.Player
{
    public static class UIFadeUtils
    {
        // Keeps track of currently active fades for each CanvasGroup
        private static readonly Dictionary<CanvasGroup, Coroutine> activeFades = new();

        public static void Fade(MonoBehaviour caller, CanvasGroup cg, float to, float duration)
        {
            // If there's already a fade running on this cg, stop it first
            if (activeFades.TryGetValue(cg, out var running))
            {
                caller.StopCoroutine(running);
                activeFades.Remove(cg);
            }

            // Start a new one
            Coroutine routine = caller.StartCoroutine(FadeRoutine(cg, to, duration));
            activeFades[cg] = routine;
        }

        private static IEnumerator FadeRoutine(CanvasGroup cg, float to, float duration)
        {
            cg.gameObject.SetActive(true);
            float startAlpha = cg.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                cg.alpha = Mathf.Lerp(startAlpha, to, elapsed / duration);
                yield return null;
            }

            cg.alpha = to;

            if (to == 0f)
                cg.gameObject.SetActive(false);

            activeFades.Remove(cg);
        }

        public static void InstantHide(CanvasGroup cg)
        {
            cg.alpha = 0f;
            cg.gameObject.SetActive(false);
            activeFades.Remove(cg);
        }
    }
}

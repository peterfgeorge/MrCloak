using System.Collections;
using UnityEngine;

namespace MrCloak.Player
{
    public static class UIFadeUtils
    {
        public static IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
        {
            float elapsed = 0f;
            cg.alpha = from;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                cg.alpha = Mathf.Lerp(from, to, elapsed / duration);
                yield return null;
            }

            cg.alpha = to;

            if (to == 0f)
            {
                cg.gameObject.SetActive(false);
            }
        }

        public static void InstantHide(CanvasGroup cg)
        {
            cg.alpha = 0f;
            cg.gameObject.SetActive(false);
        }
    }
}

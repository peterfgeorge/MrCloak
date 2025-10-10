using UnityEngine;
using TMPro;
using System.Collections;

namespace MrCloak
{
    public class SaveIndicator : MonoBehaviour
    {
        private TMP_Text progressSavedText;
        private Coroutine fadeRoutine;

        void Awake()
        {
            progressSavedText = GetComponent<TMP_Text>();
            if (progressSavedText == null)
                Debug.LogError("SaveIndicator doesnt have a tmp text component attached");
            
            Color c = progressSavedText.color;
            c.a = 0;
            progressSavedText.color = c;
        }

        public void PlaySaveIndicator()
        {
            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);

            fadeRoutine = StartCoroutine(FadeSequence());
        }

        private IEnumerator FadeSequence()
        {
            yield return FadeAlpha(0f, 1f, 0.5f);
            yield return new WaitForSeconds(2f);
            yield return FadeAlpha(1f, 0f, 0.5f);
        }

        private IEnumerator FadeAlpha(float start, float end, float duration)
        {
            float elapsed = 0f;
            Color c = progressSavedText.color;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                c.a = Mathf.Lerp(start, end, t);
                progressSavedText.color = c;
                yield return null;
            }

            c.a = end;
            progressSavedText.color = c;
        }
    }
}

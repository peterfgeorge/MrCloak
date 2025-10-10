using System.Collections;
using MrCloak.Player;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class AlertUI : MonoBehaviour
    {
        [Required]
        public PlayerController player;
        public Image fill;
        public Animator alert;

        private void OnValidate()
        {
            player ??= FindFirstObjectByType<PlayerController>();
        }

        private Coroutine flashRoutine;
        private bool isFlashing;

        void Update()
        {
            var lightTimer = player.lightTimer;
            float progress = Mathf.Clamp01(lightTimer / 0.75f);

            fill.fillAmount = progress;

            // If bar is 100% full → start flashing
            if (Mathf.Approximately(progress, 1f))
            {
                if (!isFlashing)
                {
                    flashRoutine = StartCoroutine(FlashFullBar());
                    isFlashing = true;
                }
                return; // skip normal color logic while flashing
            }

            // If not full → stop flashing and restore normal color
            if (isFlashing)
            {
                StopCoroutine(flashRoutine);
                isFlashing = false;
            }

            // ---- Normal saturation coloring ----
            Color.RGBToHSV(fill.color, out float h, out float s, out float v);

            float startThreshold = 0.65f;
            float endThreshold = 1f;

            if (progress >= startThreshold)
            {
                float t = Mathf.InverseLerp(startThreshold, endThreshold, progress);
                s = Mathf.Lerp(0f, 0.75f, t);
            }
            else
            {
                s = 0f;
            }

            fill.color = Color.HSVToRGB(h, s, v);
        }

        private IEnumerator FlashFullBar()
        {
            while (true)
            {
                fill.color = Color.red;
                yield return new WaitForSeconds(0.2f);

                fill.color = Color.white;
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}

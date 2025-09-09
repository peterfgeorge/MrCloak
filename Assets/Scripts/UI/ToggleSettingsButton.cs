using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using MrCloak.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class ToggleSettingsButton : ButtonBehaviour
    {
        public bool isSettings; // true = go back from settings, false = go into settings
        public CanvasGroup settingsMenu;
        [SerializeField] private Image pauseMenu; // Used when exiting settings

        public override void ClickHandler()
        {
            ToggleSettings().DontAwait();
        }

        private async Awaitable ToggleSettings()
        {
            if (isSettings)
            {
                // ✅ Closing settings — fade out settings, fade in children of pauseMenu

                var children = pauseMenu.GetComponentsInChildren<Graphic>(includeInactive: true)
                    .Where(g => g.gameObject != pauseMenu.gameObject)
                    .ToList();

                // Set alpha of all children to 0 before fade-in
                foreach (var g in children)
                {
                    var color = g.color;
                    g.color = new Color(color.r, color.g, color.b, 0f);
                    g.gameObject.SetActive(true); // Make sure they’re visible to fade in
                }

                var fadeOutSettings = settingsMenu.DOFade(0, 0.3f).AsyncWaitForCompletion();

                pauseMenu.gameObject.SetActive(true); // Keep root active

                var fadeInChildren = children
                    .Select(g => g.DOFade(1f, 0.3f).AsyncWaitForCompletion())
                    .ToList();

                fadeInChildren.Add(fadeOutSettings);
                await Task.WhenAll(fadeInChildren);

                settingsMenu.gameObject.SetActive(false);
                EventSystem.current.SetSelectedGameObject(pauseMenu.GetComponentInChildren<Selectable>()?.gameObject);
            }
            else
            {
                // ✅ Opening settings — fade out only children of pauseMenu, then deactivate them

                var children = pauseMenu.GetComponentsInChildren<Graphic>(includeInactive: true)
                    .Where(g => g.gameObject != pauseMenu.gameObject)
                    .ToList();

                var fadeOutChildren = children
                    .Select(g => g.DOFade(0f, 0.3f).AsyncWaitForCompletion())
                    .ToList();

                settingsMenu.gameObject.SetActive(true);
                settingsMenu.alpha = 0f;
                var fadeInSettings = settingsMenu.DOFade(1f, 0.3f).AsyncWaitForCompletion();

                fadeOutChildren.Add(fadeInSettings);
                await Task.WhenAll(fadeOutChildren);

                // Deactivate only children
                foreach (var g in children)
                    g.gameObject.SetActive(false);

                EventSystem.current.SetSelectedGameObject(settingsMenu.GetComponentInChildren<Selectable>()?.gameObject);
            }
        }


    }
}

using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using MrCloak.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace MrCloak.UI
{
    public class PauseMenu : MonoBehaviour
    {
        public static PauseMenu Instance;

        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private CanvasGroup pauseMenu;
        [SerializeField] private CanvasGroup settingsMenu;
        [SerializeField] private Image pauseMenuImage; // Used when exiting settings

        [SerializeField] private CanvasGroup fadeOutCanvasGroup;

        private SemaphoreSlim _semaphore;

        private void OnEnable()
        {
            Instance = this;
            pauseAction.action.Enable();
            pauseAction.action.performed += Pause;
            _semaphore = new SemaphoreSlim(1, 1);
        }

        private void OnDisable()
        {
            Resume().DontAwait();
            pauseAction.action.performed -= Pause;
            _semaphore.Dispose();
        }

        private void Pause(InputAction.CallbackContext _)
        {
            Toggle().DontAwait();
        }

        public async Awaitable Toggle()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (pauseMenu.gameObject.activeSelf)
                {
                    Resume().DontAwait();
                }
                else
                {
                    Time.timeScale = 0f;

                    // Prepare pause menu
                    pauseMenu.alpha = 0f;
                    pauseMenu.gameObject.SetActive(true);
                    EventSystem.current.SetSelectedGameObject(pauseMenu.GetComponentInChildren<Selectable>()?.gameObject);

                    // Start both fade-in and fade-out tweens in parallel
                    var fadeInPause = pauseMenu.DOFade(1f, 0.3f).AsyncWaitForCompletion();
                    var fadeOutOther = fadeOutCanvasGroup != null
                        ? fadeOutCanvasGroup.DOFade(0f, 0.3f).AsyncWaitForCompletion()
                        : Task.CompletedTask;

                    await Task.WhenAll(fadeInPause, fadeOutOther);

                    if (fadeOutCanvasGroup != null)
                        fadeOutCanvasGroup.gameObject.SetActive(false);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public void OnPauseButtonPressed()
        {
            Toggle().DontAwait();
        }

        public void OnResumeButtonPressed()
        {
            Resume().DontAwait();
        }

        public async Awaitable Resume()
        {
            Time.timeScale = 1f;
            await _semaphore.WaitAsync();
            try
            {
                var fadeOutPause = pauseMenu.DOFade(0f, 0.3f).AsyncWaitForCompletion();
                var fadeOutSettings = (settingsMenu != null && settingsMenu.gameObject.activeSelf)
                    ? settingsMenu.DOFade(0f, 0.3f).AsyncWaitForCompletion()
                    : Task.CompletedTask;

                var fadeInOther = fadeOutCanvasGroup != null
                    ? fadeOutCanvasGroup.DOFade(1f, 0.3f).AsyncWaitForCompletion()
                    : Task.CompletedTask;

                if (fadeOutCanvasGroup != null)
                    fadeOutCanvasGroup.gameObject.SetActive(true);

                await Task.WhenAll(fadeOutPause, fadeOutSettings, fadeInOther);

                pauseMenu.gameObject.SetActive(false);

                if (settingsMenu != null)
                {
                    settingsMenu.gameObject.SetActive(false);
                    SetActiveAndAlphaRecursively(pauseMenu.transform);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        void SetActiveAndAlphaRecursively(Transform parent)
        {
            foreach (Transform child in parent)
            {
                // Activate the GameObject
                child.gameObject.SetActive(true);

                // Set alpha for UI components
                if (child.TryGetComponent<Graphic>(out var graphic))
                {
                    var color = graphic.color;
                    graphic.color = new Color(color.r, color.g, color.b, 1f);
                }

                // Handle TextMeshProUGUI separately if you're using it
                if (child.TryGetComponent<TMP_Text>(out var tmpText))
                {
                    var color = tmpText.color;
                    tmpText.color = new Color(color.r, color.g, color.b, 1f);
                }

                // Recursively apply to all descendants
                SetActiveAndAlphaRecursively(child);
            }
        }

    }
}

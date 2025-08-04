using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using MrCloak.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class PauseMenu : MonoBehaviour
    {
        public static PauseMenu Instance;

        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private CanvasGroup pauseMenu;
        [SerializeField] private CanvasGroup fadeOutCanvasGroup;

        private SemaphoreSlim _semaphore;

        private void OnEnable()
        {
            Instance = this;
            pauseAction.action.performed += Pause;
            _semaphore = new SemaphoreSlim(1, 1);
        }

        private void OnDisable()
        {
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
                    Time.timeScale = 1f;

                    // Start both fade-out and fade-in tweens in parallel
                    var fadeOutPause = pauseMenu.DOFade(0f, 0.3f).AsyncWaitForCompletion();
                    pauseMenu.gameObject.SetActive(false); // Optional: defer until after fade
                    var fadeInOther = fadeOutCanvasGroup != null
                        ? fadeOutCanvasGroup.DOFade(1f, 0.3f).AsyncWaitForCompletion()
                        : Task.CompletedTask;

                    if (fadeOutCanvasGroup != null)
                        fadeOutCanvasGroup.gameObject.SetActive(true);

                    await Task.WhenAll(fadeOutPause, fadeInOther);
                    pauseMenu.gameObject.SetActive(false); // safer here after fade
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
            await _semaphore.WaitAsync();
            try
            {
                Time.timeScale = 1f;

                // Fade out the pause menu and fade in other UI (e.g. HUD) simultaneously
                var fadeOutPause = pauseMenu.DOFade(0f, 0.3f).AsyncWaitForCompletion();
                var fadeInOther = fadeOutCanvasGroup != null
                    ? fadeOutCanvasGroup.DOFade(1f, 0.3f).AsyncWaitForCompletion()
                    : Task.CompletedTask;

                if (fadeOutCanvasGroup != null)
                    fadeOutCanvasGroup.gameObject.SetActive(true);

                await Task.WhenAll(fadeOutPause, fadeInOther);

                pauseMenu.gameObject.SetActive(false);
            }
            finally
            {
                _semaphore.Release();
            }
        }

    }
}

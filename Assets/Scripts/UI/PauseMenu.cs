using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class PauseMenu : MonoBehaviour
    {
        public static PauseMenu Instance;
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private CanvasGroup pauseMenu;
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
            Toggle().Forget();
        }

        public async UniTaskVoid Toggle()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (pauseMenu.gameObject.activeSelf)
                {
                    Time.timeScale = 1f;
                    await pauseMenu.DOFade(0f, 0.3f);
                    pauseMenu.gameObject.SetActive(false);
                }
                else
                {
                    Time.timeScale = 0f;
                    pauseMenu.gameObject.SetActive(true);
                    pauseMenu.alpha = 0f;
                    EventSystem.current.SetSelectedGameObject(pauseMenu.GetComponentInChildren<Selectable>().gameObject);
                    await pauseMenu.DOFade(1f, 0.3f);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
using System;
using System.Linq;
using System.Threading;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Utilities;

namespace DefaultNamespace
{
    public class TransitionController : MonoBehaviour
    {
        public static TransitionController Instance;
        public MMF_Player feedback;
        public new Camera camera;
        public Material targetMaterial;
        public Image progressBar;
        public CanvasGroup group;
        public float duration = 1;
        public float speed = 4;
        public float progress;
        public float fadeProgress;
        private float _animatedProgress;
        private static SemaphoreSlim _semaphore;
        
        private void OnEnable()
        {
            if (Instance != null) throw new Exception("There should never be 2 Transition Controllers");
            Instance = this;
            _semaphore = new(1, 1);
        }

        private void OnDisable()
        {
            Instance = null;
            _semaphore?.Dispose();
        }

        private void Update()
        {
            _animatedProgress = Mathf.Lerp(_animatedProgress, progress, Time.unscaledDeltaTime * speed);
            progressBar.fillAmount = _animatedProgress;
        }

        private async Awaitable ShowTransition()
        {
            _animatedProgress = 0;
            if(feedback != null)
                feedback.PlayFeedbacks();
            group.DOFade(1f, 0.2f);
            while (fadeProgress <= 1)
            {
                fadeProgress += Time.unscaledDeltaTime / duration;
                targetMaterial.SetFloat("_Progress", 1f - fadeProgress);
                await Awaitable.NextFrameAsync();
            }
        }
        
        private async Awaitable HideTransition()
        {
            ReportProgress(1);
            await AwaitableExtensions.Delay(250);
            while (fadeProgress >= 0)
            {
                fadeProgress -= Time.unscaledDeltaTime / duration;
                targetMaterial.SetFloat("_Progress", 1f - fadeProgress);
                await Awaitable.NextFrameAsync();
            }
            await group.DOFade(0f, 0.2f);
        }

        public void ReportProgress(float progress) => this.progress = progress;

        public static async Awaitable LoadWithTransition(string currentScene, string nextScene)
        {
            //Load transition scene if not loaded
            if(Instance == null)
                await SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            //Wait for Transition Controller to be valid
            await AwaitableExtensions.WaitUntil(() => Instance != null, cancellationToken: new CancellationTokenSource(1000).Token);
            //Wait for any existing transitions
            await _semaphore.WaitAsync();
            Debug.Log($"Loading {nextScene}");
            await Instance.ShowTransition();
            //Unload previous scene
            await SceneManager.UnloadSceneAsync(currentScene);
            //Enable transition camera, to prevent any artifacts
            Instance.camera.gameObject.SetActive(true);
            //Arbitrary delay
            await AwaitableExtensions.Delay(50);
            
            var loadOperation = SceneManager.LoadSceneAsync(nextScene, LoadSceneMode.Additive);
            Awaitable.BackgroundThreadAsync().OnCompleted(WatchProgress(loadOperation).AsAction());
            await loadOperation;

            var scene = SceneManager.GetSceneByName(nextScene);
            
            await AwaitableExtensions.WhenAll(scene.GetRootGameObjects()
                .SelectMany(go => go.GetComponents<IExtendTransition>())
                .Where(t => t != null)
                .Select(t => t.OnInitialize())
                .ToArray()
            );
            
            Instance.camera.gameObject.SetActive(false);
            await Instance.HideTransition();
            SceneManager.SetActiveScene(scene);
            //Release so other transitions can happen
            _semaphore.Release();
        }

        private static async Awaitable WatchProgress(AsyncOperation loadOperation)
        {
            while(Instance != null && !loadOperation.isDone)
                Instance.ReportProgress(loadOperation.progress);
        }
    }
}
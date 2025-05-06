using System;
using System.Linq;
using System.Threading;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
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
            group.DOFade(1f, 0.2f).SetUpdate(true);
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

        public static Awaitable LoadWithTransition(string currentScene, string nextScene)
        {
            return LoadWithTransition(currentScene, nextScene, SceneManager.UnloadSceneAsync, DefaultLoadFunction, GetAwaiterFromAsyncOperation, GetAwaiterFromAsyncOperation, a => a.progress, a => a.isDone);
        }

        private static async Awaitable GetAwaiterFromAsyncOperation(AsyncOperation op)
        {
            await op;
        }

        private static AsyncOperation DefaultLoadFunction(string sceneName)
        {
            return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        public static async Awaitable LoadWithTransition<Tunloaded, Tloaded, Ttask, Ttask2>(Tunloaded currentScene, 
            Tloaded nextScene, 
            Func<Tunloaded, Ttask2> unloadFunction, 
            Func<Tloaded, Ttask> loadFunction, 
            Func<Ttask, Awaitable> awaitFunc, 
            Func<Ttask2, Awaitable> awaitFunc2, 
            Func<Ttask, float> progressGetter, 
            Func<Ttask, bool> doneGetter)
        {
            //Load transition scene if not loaded
            if(Instance == null)
                await SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            //Wait for Transition Controller to be valid
            await AwaitableExtensions.WaitUntil(() => Instance != null, cancellationToken: new CancellationTokenSource(1000).Token);
            //Wait for any existing transitions
            await Awaitable.BackgroundThreadAsync();
            await _semaphore.WaitAsync();
            
            await Awaitable.MainThreadAsync();
            await Instance.ShowTransition();
            await awaitFunc2(unloadFunction(currentScene));
            Instance.camera.gameObject.SetActive(true);
            await AwaitableExtensions.Delay(50);
            var loadOperation = loadFunction(nextScene);
            Awaitable.BackgroundThreadAsync().OnCompleted(WatchProgress(progressGetter, doneGetter, loadOperation).AsAction());
            await Awaitable.MainThreadAsync();
            await awaitFunc(loadOperation);
            Scene scene = default;
            switch (nextScene)
            {
                case string str:
                    scene = SceneManager.GetSceneByName(str);
                    break;
                case Scene scene2:
                    scene = scene2;
                    break;
                case AssetReferenceScene:
                    if (loadOperation is AsyncOperationHandle<SceneInstance> handle)
                        scene = handle.Result.Scene;
                    break;
                default:
                    Debug.LogError($"Couldn't deduce scene type ({nextScene.GetType()}), this will fail to make scene active.");
                    break;
            }

            if (scene != default)
            {
                try
                {
                    await AwaitableExtensions.WhenAll(new CancellationTokenSource(10000).Token,
                        scene.GetRootGameObjects().SelectMany(go => go.GetComponents<IExtendTransition>()).Where(t => t != null).Select(t => t.OnInitialize()).ToArray());
                    SceneManager.SetActiveScene(scene);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            Instance.camera.gameObject.SetActive(false);
            await Instance.HideTransition();
            _semaphore.Release();
        }

        private static async Awaitable WatchProgress<T3>(Func<T3, float> progressGetter, Func<T3, bool> doneGetter, T3 loadOperation)
        {
            var progress = 0f;
            while (Instance != null && !doneGetter(loadOperation))
            {
                progress = progressGetter(loadOperation);
                Instance.ReportProgress(progress);
                await Awaitable.NextFrameAsync();
            }
        }

        public static Awaitable LoadWithTransition(Scene currentScene, AssetReferenceScene nextScene)
        {
            return LoadWithTransition(currentScene, nextScene, SceneManager.UnloadSceneAsync, AddressablesLoadFunction, AwaitFunc, GetAwaiterFromAsyncOperation, a => a.PercentComplete, a => a.IsDone);
        }

        private static async Awaitable AwaitFunc(AsyncOperationHandle<SceneInstance> a) { await a.Task; }

        private static AsyncOperationHandle<SceneInstance> AddressablesLoadFunction(AssetReferenceScene asset)
        {
            return Addressables.LoadSceneAsync(asset, LoadSceneMode.Additive);
        }
    }
}
using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DefaultNamespace
{
    public class TransitionController : MonoBehaviour
    {
        public static TransitionController Instance;
        public new Camera camera;
        public Material targetMaterial;
        public Image progressBar;
        public float duration = 1;
        public float progress;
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
            _animatedProgress = Mathf.Lerp(_animatedProgress, progress, Time.deltaTime);
            progressBar.fillAmount = _animatedProgress;
        }

        private async UniTask ShowTransition()
        {
            // targetAnimator.Play("ShowTransition");
            // await UniTask.Delay((int)(targetAnimator.GetCurrentAnimatorStateInfo(0).length * 1000), DelayType.UnscaledDeltaTime);
            while (progress <= 1)
            {
                progress += Time.unscaledDeltaTime / duration;
                targetMaterial.SetFloat("_Progress", 1f - progress);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
        }
        
        private async UniTask HideTransition()
        {
            // targetAnimator.Play("HideTransition");
            // await UniTask.Delay((int)(targetAnimator.GetCurrentAnimatorStateInfo(0).length * 1000), DelayType.UnscaledDeltaTime);
            while (progress >= 0)
            {
                progress -= Time.unscaledDeltaTime / duration;
                targetMaterial.SetFloat("_Progress", 1f - progress);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
        }

        public void ReportProgress(float progress) => this.progress = progress;

        public static async UniTask LoadWithTransition(string currentScene, string nextScene)
        {
            //Load transition scene if not loaded
            if(Instance == null)
                await SceneManager.LoadSceneAsync("Transition", LoadSceneMode.Additive);
            //Wait for Transition Controller to be valid
            await UniTask.WaitUntil(() => Instance != null, cancellationToken: UniTask.Delay(1000, DelayType.Realtime).ToCancellationToken());
            //Wait for any existing transitions
            await _semaphore.WaitAsync();
            await Instance.ShowTransition();
            //Unload previous scene
            await SceneManager.UnloadSceneAsync(currentScene);
            //Enable transition camera, to prevent any artifacts
            Instance.camera.gameObject.SetActive(true);
            //Arbitrary delay
            await UniTask.Delay(50);
            
            var loadOperation = SceneManager.LoadSceneAsync(nextScene, LoadSceneMode.Additive);
            var progressWatcher = Observable.EveryUpdate(UnityFrameProvider.Update).Subscribe(x => Instance.ReportProgress(loadOperation.progress));
            await loadOperation;
            
            progressWatcher.Dispose();
            
            Instance.camera.gameObject.SetActive(false);
            await Instance.HideTransition();
            //Release so other transitions can happen
            _semaphore.Release();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using DG.Tweening;
using Febucci.UI;
using MoreMountains.Feedbacks;
using MrCloak.Systems;
using MrCloak.Utilities.Extensions;
using MrCloak.Utilities.Types;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MrCloak.Saving;

namespace MrCloak
{
    public class TransitionController : MonoBehaviour
    {
        public static readonly Dictionary<string, TransitionController> Instances = new ();
        public MMF_Player feedback;
        public new Camera camera;
        public Image targetForMaterial;
        public Material targetMaterial;
        public Image progressBar;
        public Image progressBarDecor;
        public CanvasGroup group;
        public TypewriterByCharacter levelNameTypewriter;
        public float duration = 1;
        public float speed = 4;
        public float progress;
        public float fadeProgress;
        private float _animatedProgress;
        private static bool _disable;
        private static SemaphoreSlim _semaphore;
        private Material _materialCopy;
        
        public static string levelName;

        private bool newScene = false;
        
        public static void Reset()
        {
            _disable = false;
            _semaphore?.Dispose();
        }

        private void OnEnable()
        {
            if (_semaphore == null)
                _disable = false;
            Instances.Add(gameObject.scene.name, this);
            _semaphore = new(1, 1);
            CheckMaterial();
        }

        private void OnDisable()
        {
            Instances.Remove(gameObject.scene.name);
            _semaphore?.Dispose();
        }

        private void Update()
        {
            _animatedProgress = Mathf.MoveTowards(_animatedProgress, progress, Time.unscaledDeltaTime * speed);
            if(progressBar != null)
                progressBar.fillAmount = _animatedProgress;
            if (progressBarDecor != null)
            {
                var rectTransform = progressBarDecor.rectTransform;

                rectTransform.anchorMin = new Vector2(_animatedProgress, 0);
                rectTransform.anchorMax = new Vector2(_animatedProgress, 0);
                rectTransform.anchoredPosition = new Vector2(8, 0);
            }
            if (newScene)
            {
                Debug.Log("Group alpha: " + group.alpha);
            }
        }

        private async Awaitable ShowTransition()
        {
            if (feedback != null)
                feedback.PlayFeedbacks();

            // Fallback: if no material assigned, do simple fade-to-black
            if (targetMaterial == null)
            {
                await group.DOFade(1f, duration).SetUpdate(true).AsyncWaitForCompletion();
                return;
            }

            // --- normal material transition ---
            CheckMaterial();
            _animatedProgress = 0;
            group.DOFade(1f, 0.2f).SetUpdate(true);

            while (fadeProgress <= 1)
            {
                fadeProgress += Time.unscaledDeltaTime / duration;
                _materialCopy.SetFloat("_Progress", 1f - fadeProgress);
                await Awaitable.NextFrameAsync();
            }

            if (levelNameTypewriter != null)
            {
                levelNameTypewriter.ShowText(levelName);
                await AwaitableExtensions.Delay(2200);
            }
        }

        private void CheckMaterial()
        {
            if (_materialCopy == null)
            {
                _materialCopy = Instantiate(targetMaterial);
                targetForMaterial.material = _materialCopy;
            }
        }

        private async Awaitable HideTransition()
        {
            // Fallback: if no material assigned, fade back from black
            if (targetMaterial == null)
            {
                group.DOKill();
                group.alpha = 1;
                await AwaitableExtensions.Delay(1000);
                await group.DOFade(0f, duration).SetUpdate(true).AsyncWaitForCompletion();
                return;
            }

            // --- normal material transition ---
            CheckMaterial();
            await AwaitableExtensions.Delay(150);
            ReportProgress(1);

            await AwaitableExtensions.WaitUntil(() => _animatedProgress >= 1, CancellationToken.None);

            while (fadeProgress >= 0)
            {
                fadeProgress -= Time.unscaledDeltaTime / duration;
                _materialCopy.SetFloat("_Progress", 1f - fadeProgress);
                await Awaitable.NextFrameAsync();
            }

            if (levelNameTypewriter != null)
            {
                levelNameTypewriter.StartDisappearingText();
                await AwaitableExtensions.Delay(500);
            }

            ReportProgress(1);
            await group.DOFade(0f, 0.2f).SetUpdate(true).AsyncWaitForCompletion();
        }
        public void ReportProgress(float progress) => this.progress = Mathf.Max(progress, this.progress);

        public static async Awaitable LoadWithTransition(LoadedScene currentScene, SceneReference nextScene, string transitionKey = "Transition")
        {
            if(_disable) return;
            _disable = true;
            //Load transition scene if not loaded
            if(!Instances.ContainsKey(transitionKey))
                await SceneManager.LoadSceneAsync(transitionKey, LoadSceneMode.Additive);
            var instance = Instances[transitionKey];
            //Wait for Transition Controller to be valid
            await AwaitableExtensions.WaitUntil(() => instance != null, cancellationToken: new CancellationTokenSource(1000).Token);
            //Wait for any existing transitions
            
            await instance.ShowTransition();
            await currentScene.Unload();
            instance.camera.gameObject.SetActive(true);
            await AwaitableExtensions.Delay(50);
            var loadOperation = nextScene.Load();
            
            Awaitable.BackgroundThreadAsync().OnCompleted(WatchProgress(instance, nextScene.GetProgress, nextScene.IsDone).AsAction());
            
            await Awaitable.MainThreadAsync();
            await loadOperation;

            if (nextScene.loadedScene != default)
            {
                try
                {
                    await AwaitableExtensions.WhenAll(new CancellationTokenSource(10000).Token, nextScene.loadedScene.GetRootGameObjects().SelectMany(go => go.GetComponents<IExtendTransition>()).Where(t => t != null).Select(t => t.OnInitialize()).ToArray());
                    SceneManager.SetActiveScene(nextScene.loadedScene);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            if (instance.targetMaterial == null)
                instance.group.alpha = 1f;

            await instance.HideTransition();
            instance.camera.gameObject.SetActive(false);
            _disable = false;
        }

        private static async Awaitable WatchProgress(TransitionController instance, Func<float> progressGetter, Func<bool> doneGetter)
        {
            var progress = 0f;
            while (instance != null && !doneGetter())
            {
                progress = progressGetter();
                instance.ReportProgress(progress);
                await Awaitable.NextFrameAsync();
            }
        }
    }
}
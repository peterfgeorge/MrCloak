using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Utilities
{
    public class SceneReference
    {
        private AssetReferenceScene _assetReference;
        private Scene _scene;
        private string _path;
        private SceneReferenceMode _mode;

        public Func<float> GetProgress;
        public Func<bool> IsDone;

        public Scene loadedScene;
        public static Dictionary<Scene, SceneInstance> addressableScenes = new();
        public static Dictionary<Scene, Func<AsyncOperationHandle<SceneInstance>>> addressableScenesReloading = new();

        [RuntimeInitializeOnLoadMethod]
        public static void ClearRefs()
        {
            addressableScenes.Clear();
            addressableScenesReloading.Clear();
        }
        
        public async Awaitable Load()
        {
            switch (_mode)
            {
                case SceneReferenceMode.None:
                    throw new Exception("You can't load empty scene reference");
                case SceneReferenceMode.AssetReference:
                    var handleAssetRef = _assetReference.LoadSceneAsync(LoadSceneMode.Additive);
                    IsDone = () => handleAssetRef.IsDone;
                    GetProgress = () => handleAssetRef.PercentComplete;
                    handleAssetRef.Completed += op =>
                    {
                        loadedScene = op.Result.Scene;
                        addressableScenes.TryAdd(loadedScene, op.Result);
                        addressableScenesReloading.TryAdd(loadedScene, () => _assetReference.LoadSceneAsync(LoadSceneMode.Additive));
                    };
                    break;
                case SceneReferenceMode.Scene:
                    if (addressableScenesReloading.TryGetValue(_scene, out var reloadFunc))
                    {
                        var handleAddressable = reloadFunc();
                        IsDone = () => handleAddressable.IsDone;
                        GetProgress = () => handleAddressable.PercentComplete;
                        handleAddressable.Completed += op =>
                        {
                            loadedScene = op.Result.Scene;
                            addressableScenes.TryAdd(loadedScene, op.Result);
                            addressableScenesReloading.TryAdd(loadedScene, reloadFunc);
                        };
                    } else {
                        var handleScene = SceneManager.LoadSceneAsync(_path, LoadSceneMode.Additive);
                        IsDone = () => handleScene.isDone;
                        GetProgress = () => handleScene.progress;
                        handleScene.completed += _ => loadedScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
                    }

                    break;
                case SceneReferenceMode.Path:
                    var handlePath = SceneManager.LoadSceneAsync(_path, LoadSceneMode.Additive);
                    IsDone = () => handlePath.isDone;
                    GetProgress = () => handlePath.progress;
                    handlePath.completed += _ => loadedScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        public static implicit operator SceneReference(AssetReferenceScene scene)
        {
            return new SceneReference() { _mode = SceneReferenceMode.AssetReference, _assetReference = scene};
        }
        public static implicit operator SceneReference(Scene scene)
        {
            return new SceneReference() { _mode = SceneReferenceMode.Scene, _scene = scene, _path = scene.path};
        }
        public static implicit operator SceneReference(string path)
        {
            return new SceneReference() { _mode = SceneReferenceMode.Path, _path = path};
        }
    }

    internal enum SceneReferenceMode
    {
        None,
        AssetReference,
        Scene,
        Path
    }
}

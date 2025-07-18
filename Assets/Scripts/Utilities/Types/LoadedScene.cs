using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace MrCloak.Utilities.Types
{
    public struct LoadedScene
    {
        public Scene Scene;
        public SceneInstance? SceneInstance;

        public bool IsAddressable => SceneInstance.HasValue;

        public static implicit operator LoadedScene(Scene scene)
        {
            return new LoadedScene() { Scene = scene };
        }
        
        public static implicit operator LoadedScene(SceneInstance sceneInstance)
        {
            return new LoadedScene() { Scene = sceneInstance.Scene, SceneInstance = sceneInstance};
        }

        public async Awaitable Unload()
        {
            if (SceneInstance.HasValue)
            {
                await Addressables.UnloadSceneAsync(SceneInstance.Value).Task;
                SceneReference.addressableScenes.Remove(Scene);
                SceneReference.addressableScenesReloading.Remove(Scene);
            }
            else
            {
                await SceneManager.UnloadSceneAsync(Scene);
            }
        }

        public static Awaitable Unload(LoadedScene loadedScene) => loadedScene.Unload();
    }
}

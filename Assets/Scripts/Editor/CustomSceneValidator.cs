#if UNITY_EDITOR
using System.Linq;
using Sirenix.OdinInspector.Editor.Validation;
using UnityEngine;
using UnityEditor;

[assembly: RegisterValidator(typeof(CustomSceneValidator))]

public class CustomSceneValidator : SceneValidator
{
    protected override void Validate(ValidationResult result)
    {
        // Scene Validators have many useful methods for querying the scene:

        var theScene = this.ValidatedScene;
        var camera = this.FindComponentInSceneOfType<Camera>();
        var cameras = this.FindAllComponentsInSceneOfType<Camera>();
        var allGameObjects = this.GetAllGameObjectsInScene();
        var rootGameObjects = this.GetSceneRoots();
        var gameObjectAtPath = this.GetGameObjectAtPath("Managers/Spawner");
        
        var unityAudioListeners = this.FindAllComponentsInSceneOfType<AudioListener>(includeInactive: true).ToList();
        var unityAudioListenersCount = unityAudioListeners.Count();
        // var unityAudioListeners = this.FindAllComponentsInSceneOfType<FMOD>(includeInactive: true).ToList();

        if (unityAudioListenersCount > 0)
        {
            ref var error = ref result.AddError($"There are active *Unity's* audio listeners in the scene.").WithFix(() => unityAudioListeners.ForEach(Object.DestroyImmediate));
        }
    }
}
#endif
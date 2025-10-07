using Eflatun.SceneReference;
using UnityEngine.SceneManagement;

namespace MrCloak.Utilities.Extensions
{
    public static class SceneExtensions
    {
        public static string FilteredPath(string path)
        {
            var assetsTrimmed = path.StartsWith("Assets/") ? path[7..] : path;
            var extTrimmed = path.EndsWith(".unity") ? assetsTrimmed[..^6] : assetsTrimmed;
            return extTrimmed;
        }
        public static string FilteredPath(this Scene scene)
        {
            return FilteredPath(scene.path);
        }
        public static string FilteredPath(this SceneReference scene)
        {
            if (scene.State == SceneReferenceState.Unsafe) return "";
            return FilteredPath(scene.Path);
        }
    }
}
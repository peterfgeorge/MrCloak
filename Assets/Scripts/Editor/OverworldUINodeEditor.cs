using System;
using Overworld;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MrCloakEditor
{
    [CustomEditor(typeof(OverworldUINode))]
    public class OverworldUINodeEditor : Editor
    {
        public static bool EnableButtons;
        private const string EnableOverworldButtonsKey = "EnableOverworldButtons";
        
        [InitializeOnLoadMethod]
        public static void RegisterEvents()
        {
            SceneView.duringSceneGui -= DuringSceneGUI;
            SceneView.duringSceneGui += DuringSceneGUI;
            EnableButtons = EditorPrefs.GetBool(EnableOverworldButtonsKey, true);
        }

        [MenuItem("Custom/Toggle Overworld Buttons")]
        public static void ToggleOverworldButtons()
        {
            EnableButtons = !EnableButtons;
            EditorPrefs.SetBool(EnableOverworldButtonsKey, EnableButtons);
            SceneView.RepaintAll();
        }

        private static void DuringSceneGUI(SceneView view)
        {
            if (!EnableButtons) return;
            Handles.BeginGUI();
            foreach (var targetNode in OverworldUINode.allNodes)
            {
                // var targetGameObject = targetNode.gameObject;
                var point = HandleUtility.WorldToGUIPoint(targetNode.transform.position);
            
                GUILayout.BeginArea(new Rect(point, new Vector2(200, 60)));
                GUILayout.Label(targetNode.node?.title ?? "(Unassigned node)");
                if (GUILayout.Button(targetNode.scene?.editorAsset?.name ?? "(None)"))
                {
                    var path = AssetDatabase.GetAssetPath(targetNode.scene.editorAsset);
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        if (EditorUtility.DisplayDialog("Load level", $"Are you sure you want to open {path}?", "Yes", "No"))
                        {
                            EditorSceneManager.SaveOpenScenes();
                            EditorSceneManager.OpenScene(path);
                        }
                    }
                }
                GUILayout.EndArea();
            }
            
            Handles.EndGUI();
        }
    }
}

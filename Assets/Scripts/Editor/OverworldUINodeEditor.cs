using System;
using MrCloak.Overworld;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MrCloak.Editor
{
    [CustomEditor(typeof(OverworldUINodeDebug))]
    public class OverworldUINodeEditor : UnityEditor.Editor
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
                if(targetNode == null || targetNode.node == null) continue;
                // var targetGameObject = targetNode.gameObject;
                var point = HandleUtility.WorldToGUIPoint(targetNode.transform.position);
            
                GUILayout.BeginArea(new Rect(point, new Vector2(200, 60)));
                GUILayout.Label(targetNode.node?.title ?? "(Unassigned node)");
                if (GUILayout.Button(string.IsNullOrWhiteSpace(targetNode.node?.scene.Path) ? "(None)" : targetNode.node?.scene.Path))
                {
                    // var path = AssetDatabase.GetAssetPath(targetNode.scene);
                    if (!string.IsNullOrWhiteSpace(targetNode.node?.scene.Path))
                    {
                        if (EditorUtility.DisplayDialog("Load level", $"Are you sure you want to open {targetNode.node.scene.Path}?", "Yes", "No"))
                        {
                            EditorSceneManager.SaveOpenScenes();
                            EditorSceneManager.OpenScene(targetNode.node.scene.Path);
                        }
                    }
                }
                GUILayout.EndArea();
            }
            
            Handles.EndGUI();
        }
    }
}

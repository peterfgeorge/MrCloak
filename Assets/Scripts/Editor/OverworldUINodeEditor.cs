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
                if (targetNode == null || targetNode.node == null) 
                    continue;

                var node = targetNode.node;

                // Safely get the scene path only if it exists and is valid
                string scenePath = "(None)";
                if (node.scene != null)
                {
                    try
                    {
                        // Eflatun.SceneReference provides an IsValid() check
                        if (targetNode.node.scene != null && !string.IsNullOrWhiteSpace(targetNode.node.scene.Path))
                            scenePath = node.scene.Path;
                    }
                    catch (Exception)
                    {
                        // fallback if accessing Path throws
                        scenePath = "(Invalid SceneReference)";
                    }
                }

                var point = HandleUtility.WorldToGUIPoint(targetNode.transform.position);

                GUILayout.BeginArea(new Rect(point, new Vector2(200, 60)));
                GUILayout.Label(node.title ?? "(Unassigned node)");

                if (GUILayout.Button(scenePath))
                {
                    if (targetNode.node.scene != null && !string.IsNullOrWhiteSpace(targetNode.node.scene.Path))
                    {
                        if (EditorUtility.DisplayDialog(
                                "Load level",
                                $"Are you sure you want to open {node.scene.Path}?",
                                "Yes",
                                "No"))
                        {
                            EditorSceneManager.SaveOpenScenes();
                            EditorSceneManager.OpenScene(node.scene.Path);
                        }
                    }
                }

                GUILayout.EndArea();
            }

            Handles.EndGUI();
        }

    }
}

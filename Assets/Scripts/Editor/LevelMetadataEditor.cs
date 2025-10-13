using System.Linq;
using Eflatun.SceneReference;
using MrCloak.Elements;
using MrCloak.Overworld;
using MrCloak.Utilities.Extensions;
using MrCloak.Validation;
using Sirenix.OdinValidator.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace MrCloak.Editor
{
    public class LevelMetadataEditor : EditorWindow
    {
        [MenuItem("Window/MrCloak/Level Metadata Editor")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelMetadataEditor>();
            window.titleContent = new GUIContent("Level Metadata Editor");
            window.minSize      = new Vector2(400, 300);
        }

        private VisualElement _root;

        private void OnEnable()
        {
            // Register for scene change events
            EditorSceneManager.sceneOpened -= OnSceneChanged;
            EditorSceneManager.sceneOpened += OnSceneChanged;
        }

        private void OnDisable()
        {
            // Unregister scene change events when window is closed
            EditorSceneManager.sceneOpened -= OnSceneChanged;
        }

        private void OnSceneChanged(Scene scene, OpenSceneMode mode)
        {
            // Refresh the UI when scene changes
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (_root == null) return;

            // Clear existing elements
            _root.Clear();

            // Recreate the UI
            CreateGUI();
        }

        private void CreateGUI()
        {
            var scene = SceneManager.GetActiveScene();
            var node = OverworldNode.GetNodeForActiveScene();
            //Debug.Log("Scene: " + scene.name + "    node: " + node.name);

            // Create a new root element
            _root = rootVisualElement;

            // Add styles to the root
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Scripts/Editor/LevelMetadataEditor.uss");
            if (styleSheet != null)
            {
                _root.styleSheets.Add(styleSheet);
            }

            // Create header section with refresh button
            var headerSection = new VisualElement();
            headerSection.AddToClassList("header-section");

            // Create a horizontal layout for the header
            var headerLayout = new VisualElement();
            headerLayout.AddToClassList("header-layout");
            headerSection.Add(headerLayout);

            // Add title label
            var titleLabel = new Label(node != null ? node.title : "No metadata found.");
            titleLabel.AddToClassList("header-title");
            headerLayout.Add(titleLabel);

            // Add refresh button
            var refreshButton = new Button(() => RefreshUI())
            {
                text = "Refresh"
            };
            refreshButton.AddToClassList("refresh-button");
            headerLayout.Add(refreshButton);

            _root.Add(headerSection);

            // Create main content container
            var contentContainer = new VisualElement();
            contentContainer.AddToClassList("content-container");
            _root.Add(contentContainer);

            if (node == null)
            {
                var placeholderLabel = new Button(() =>
                {
                    var guid     = AssetDatabase.AssetPathToGUID(scene.path);
                    var metadata = CreateInstance<OverworldNode>();
                    metadata.title = scene.name;
                    metadata.scene = new SceneReference(guid);
                    AssetDatabase.CreateAsset(metadata, $"Assets/Content/Overworld/{scene.name}.asset");
                }){text = "Create metadata."};
                contentContainer.Add(placeholderLabel);
            } else
            {
                var inspector = new InspectorElement(node);
                contentContainer.Add(inspector);
                
                var syncExits = new Button(() =>
                                {
                                    var scene = SceneManager.GetActiveScene();
                                    var exits = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Exit>(true));
                                    var node = OverworldNode.GetNodeFor(scene.FilteredPath());
                                    if (node != null)
                                    {
                                        var exitData = exits
                                            .Where(exit => exit != null) // skip null exits
                                            .Select(exit => new ExitData()
                                            {
                                                targetScene = exit.node != null ? exit.node.scene : null,
                                                exitId = string.IsNullOrEmpty(exit.id) ? "0" : exit.id
                                            })
                                            .ToList();

                                        node.leadsTo = exitData;
                                        EditorUtility.SetDirty(node);
                                        AssetDatabase.SaveAssets();
                                    }

                                })
                                {
                                    text = "Sync exits"
                                };
                syncExits.AddToClassList("refresh-button");
                contentContainer.Add(syncExits);
            }

            // Create footer with buttons
            var footerSection = new VisualElement();
            footerSection.AddToClassList("footer-section");
            
            _root.Add(footerSection);
        }
    }
}
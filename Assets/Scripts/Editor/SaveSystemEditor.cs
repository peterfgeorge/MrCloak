using MrCloak.Saving;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace MrCloak.Editor
{
    [CustomEditor(typeof(SaveSystem))]
    public class SaveSystemEditor : UnityEditor.Editor
    {
        private SerializedObject _runtimeDataSerializedObject;
        private PropertyField _runtimeData;

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            
            root.Add(new PropertyField(serializedObject.FindProperty("defaultModel")));
            _runtimeData = new PropertyField(){dataSourceType = typeof(SaveData.Data), label = "Runtime data"};
            root.Add(_runtimeData);
            root.schedule.Execute(() =>
            {
                if (SaveData.Active == null) return;
                if (_runtimeDataSerializedObject == null || _runtimeDataSerializedObject.targetObject != SaveData.Active)
                {
                    _runtimeDataSerializedObject = new SerializedObject(SaveData.Active);
                    if (_runtimeData != null)
                    {
                        _runtimeData.BindProperty(_runtimeDataSerializedObject.FindProperty("data"));
                    }
                }
            }).Every(200);
            return root;
        }
    }
}

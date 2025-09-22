using System;
using System.Collections.Generic;
using System.Linq;
using Febucci.UI;
using MrCloak.Saving;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace MrCloak.Overworld
{
    [ExecuteAlways]
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;

        public GameObject selectedGraphic;

        public  TMP_Text              label;
        private TypewriterByCharacter _typewriter;
        
        public static List<OverworldUINode> allNodes = new ();

        private void Awake()
        {
            _typewriter = label.GetComponent<TypewriterByCharacter>();
        }

        #if UNITY_EDITOR
        private void OnValidate()
        {
            label.SetText(node.GetLevelLabel());
        }
#endif
        
        private void OnEnable()
        {
            label.SetText(node.GetLevelLabel());
            allNodes.Add(this);
            if(Application.isPlaying)
                label.SetText("");
        }

        private void OnDisable()
        {
            allNodes.Remove(this);
        }

        public void Select()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(true);
            _typewriter.ShowText(node.GetLevelLabel());
        }
        
        public void Blur()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(false);
            _typewriter.ShowText("");
        }
    }
}

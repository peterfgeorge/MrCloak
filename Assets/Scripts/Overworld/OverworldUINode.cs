using System;
using System.Collections.Generic;
using System.Linq;
using Febucci.UI;
using MrCloak.Saving;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TMPro;
using UnityEngine;

namespace MrCloak.Overworld
{
    [ExecuteAlways, RequireComponent(typeof(OverworldUINodeDebug))]
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;

        public GameObject selectedGraphic;

        public bool discovered;
        
        [Tooltip("To show exit unlock %")]
        public SpriteRenderer nodeGraphicsTarget;
        public List<Sprite>   nodeGraphics = new(); 
        
        public  TMP_Text                    label;
        public  GameObject                  campfire;
        public  GameObject                  offCampfire;
        public  List<ActivationInstruction> lights = new();
        private TypewriterByCharacter       _typewriter;
        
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
            if (Application.isPlaying)
            {
                label.SetText("");
            }
        }

        private void OnDisable()
        {
            allNodes.Remove(this);
        }

        public void Select()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(true);
            _typewriter.ShowText(discovered ? node.GetLevelLabel() : "???");
        }
        
        public void Blur()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(false);
            _typewriter.ShowText("");
        }

        public void UpdateDiscovered(bool lightsOn = true)
        {
            if(campfire != null)
                campfire.SetActive(discovered);
            if(offCampfire != null)
                offCampfire.SetActive(!discovered);
            foreach (var instruction in lights)
            {
                instruction.light.SetActive(lightsOn);
            }

            int progress = 0;

            if (node.PlayerFoundAllExits()) progress        = 3;
            else if (node.PlayerFoundAnyExit()) progress    = 2;
            else if (node.PlayerPlayedThisLevel()) progress = 1;
            
            nodeGraphicsTarget.sprite = nodeGraphics[progress];
        }
    }

    [Serializable]
    public class ActivationInstruction
    {
        [HorizontalGroup]
        public GameObject light;
        [HorizontalGroup]
        public float      time;
    }
}
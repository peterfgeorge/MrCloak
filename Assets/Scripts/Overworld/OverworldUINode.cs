using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Febucci.UI;
using FMOD;
using MrCloak.Saving;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Overworld
{
    [ExecuteAlways, RequireComponent(typeof(OverworldUINodeDebug))]
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;

        public GameObject selectedGraphic;
        public Light2D light2D;
        private Coroutine lightRoutine;

        public bool discovered;
        
        [Tooltip("To show exit unlock %")]
        public SpriteRenderer nodeGraphicsTarget;
        public List<Sprite>   nodeGraphics = new(); 
        
        public  TMP_Text                    label;
        public  GameObject                  campfire;
        public GameObject offCampfire;
        public GameObject blockingCollider;
        public GameObject completionTotemSprite;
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

            if (lightRoutine != null) StopCoroutine(lightRoutine);
            lightRoutine = StartCoroutine(FadeLight(light2D, 0f, 2f, .5f));
        }

        public void Blur()
        {
            if (!Application.isPlaying) return;

            _typewriter.ShowText("");

            if (lightRoutine != null) StopCoroutine(lightRoutine);
            lightRoutine = StartCoroutine(FadeOutAndDisable(light2D, selectedGraphic, .5f));
        }

        private IEnumerator FadeLight(Light2D light, float from, float to, float duration)
        {
            float t = 0f;
            light.intensity = from;

            while (t < duration)
            {
                t += Time.deltaTime;
                light.intensity = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }

            light.intensity = to;
        }

        private IEnumerator FadeOutAndDisable(Light2D light, GameObject obj, float duration)
        {
            float startIntensity = light.intensity;
            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                light.intensity = Mathf.Lerp(startIntensity, 0f, t / duration);
                yield return null;
            }

            light.intensity = 0f;
            obj.SetActive(false);
        }

        public void UpdateDiscovered(bool lightsOn = true)
        {
            if(campfire != null)
                campfire.SetActive(discovered);
            if (offCampfire != null)
                offCampfire.SetActive(!discovered);
            foreach (var instruction in lights)
            { // if get bool on is equal to true then return
                instruction.light.GetComponent<Animator>().SetBool("On", lightsOn);
            }

            int progress = node.GetDiscoveredCount();
            int totalExits = node.leadsTo.Count;

            if (progress == totalExits)
            {
                progress = 3;

                if (completionTotemSprite != null)
                {
                    completionTotemSprite.SetActive(discovered);
                    UnityEngine.Debug.Log("set totem sprite to active!");
                }
            }
            else if (progress > 1) progress = 2;
            else if (progress > 0) progress = 1;

            // UnityEngine.Debug.Log("Leads to Count for: " + node.title + " count " + node.leadsTo.Count);

            // if (node.PlayerFoundAllExits()) This is old code commented out, this new way is more uniform I think, but I dont want to get rid of this yet
            // {
            //     progress = 3;

            //     if (completionTotemSprite != null)
            //     {
            //         completionTotemSprite.SetActive(discovered);
            //         UnityEngine.Debug.Log("set totem sprite to active!");
            //     }
            // }
            // else if (node.PlayerFoundAnyExit()) progress = 2;
            // else if (node.PlayerPlayedThisLevel()) progress = 1;
            
            if (progress > 0 && blockingCollider != null)
            {
                blockingCollider.SetActive(!discovered);
            }
            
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
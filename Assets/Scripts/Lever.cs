using UnityEngine;
using System.Collections.Generic;
using MrCloak.Light;


namespace MrCloak
{
    public class Lever : MonoBehaviour
    {
        public bool leverActivated = false;
        public Sprite[] sprites;
        private SpriteRenderer spriteRenderer;
        public List<GameObject> puzzleDoors = new List<GameObject>();
        public List<GameObject> lights = new List<GameObject>();
        private List<GameObject> collisions = new List<GameObject>();
        public Animator animator;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void ActivateLever()
        {
            if (leverActivated)
            {
                LeverOff();
            }
            else
            {
                LeverOn();
            }
        }

        public void LeverOn()
        {
            leverActivated = true;
            spriteRenderer.sprite = sprites[1];

            foreach (GameObject door in puzzleDoors)
            {
                door.GetComponent<puzzleDoors>().LeverDoor();
            }
            foreach (GameObject light in lights)
            {
                light.GetComponent<OnOffTorch>().TurnOffLight();
            }
        }
        
        public void LeverOff()
        {
            leverActivated = false;
            spriteRenderer.sprite = sprites[0];
            Debug.Log("LeverOff");
            // Debug.Log("Button Released");
            foreach (GameObject door in puzzleDoors)
            {
                door.GetComponent<puzzleDoors>().LeverDoor();
            }
            foreach (GameObject light in lights)
            {
                light.GetComponent<OnOffTorch>().TurnOnLight();
            }
        }
    }
}

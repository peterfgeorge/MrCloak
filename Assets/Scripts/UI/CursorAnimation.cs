using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    [RequireComponent(typeof(Image))]
    public class CursorAnimation : MonoBehaviour
    {
        public GameObject focusTarget;
        public Image image;
        [SerializeField] private float frameTime = 0.15f;
        [SerializeField] private Sprite[] frames = Array.Empty<Sprite>();
        private int _frameIndex;
        private float _timer;
        
        private void Awake()
        {
            image = GetComponent<Image>();
        }

        private void Update()
        {
            image.enabled = EventSystem.current.currentSelectedGameObject == focusTarget;
            if (!image.enabled) return;
            _timer += Time.deltaTime;
            if (_timer > frameTime)
            {
                _timer -= frameTime; 
                _frameIndex = (_frameIndex + 1) % frames.Length;
                image.sprite = frames[_frameIndex];
            }
        }
    }
}
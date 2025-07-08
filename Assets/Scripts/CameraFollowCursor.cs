using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class CameraFollowCursor : MonoBehaviour
    {
        public float strength = 0.1f;
        public float weight = 0.01f;
        public InputActionReference pointerReference;
        private Vector3 root;

        private void Awake()
        {
            root = transform.position;
        }

        private void Update()
        {
            var pointerDirection = (pointerReference.action.ReadValue<Vector2>() / Mathf.Max(Screen.width, Screen.height));
            var pointer = (pointerDirection - new Vector2(0.5f, 0.5f)).normalized * strength;
            transform.position = Vector3.Lerp(transform.position, root + new Vector3(pointer.x, pointer.y, 0), weight * Time.deltaTime);
        }
    }
}
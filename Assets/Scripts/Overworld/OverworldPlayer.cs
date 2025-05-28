using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;

namespace Overworld
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class OverworldPlayer : MonoBehaviour
    {
        public float speed = 0.5f;
        public InputActionReference move;
        public InputActionReference confirm;

        public CinemachineVirtualCameraBase camera;
        public CinemachineVirtualCameraBase focusCamera;
        public CinemachineVirtualCameraBase zoomedCamera;
        
        private Rigidbody2D _rigidbody2D;

        private OverworldUINode _node;
        private Animator _animator;
        
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
            focusCamera.gameObject.SetActive(true);
            zoomedCamera.gameObject.SetActive(true);
            camera.Prioritize();
        }

        private void Update()
        {
            if (confirm.action.WasPerformedThisFrame() && _node != null)
            {
                StartCoroutine(Transition());
            }
        }

        private IEnumerator Transition()
        {
            focusCamera.Follow = _node.transform;
            focusCamera.Prioritize();
            yield return new WaitForSeconds(0.5f);
            zoomedCamera.Follow = _node.transform;
            zoomedCamera.Prioritize();
            TransitionController.levelName = _node.node.title;
            TransitionController.LoadWithTransition(gameObject.scene, _node.scene, "Overworld Transition").DontAwait();
        }

        private void FixedUpdate()
        {
            var moveVector = move.action.ReadValue<Vector2>();

            _rigidbody2D.linearVelocity = moveVector * speed;
            if (Mathf.Abs(moveVector.x) > 0.05f)
                _animator.Play("SideRun");
            else if (Mathf.Abs(moveVector.y) > 0.05f)
                _animator.Play("Run");
            else
                _animator.Play("Idle");
            
        }

        public void SetNode(OverworldUINode node)
        {
            if(_node != null)
                _node.Blur();
            
            _node = node;
            
            if(_node != null)
                _node.Select();
        }
    }
}

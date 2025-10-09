using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Saving;
using MrCloak.Utilities.Extensions;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using MrCloak.Saving;
using UnityEngine.SceneManagement;
//ousing log4net.Core;

namespace MrCloak.Overworld
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class OverworldPlayer : MonoBehaviour
    {
        public SpriteRenderer       sprite;
        public float                radius = 3;
        public ContactFilter2D      mask;
        public float                speed = 0.5f;
        public InputActionReference move;
        public InputActionReference confirm;

        public new CinemachineVirtualCameraBase camera;
        public     CinemachineVirtualCameraBase focusCamera;
        public     CinemachineVirtualCameraBase zoomedCamera;

        private readonly List<Collider2D> _results = new ();
        private          Rigidbody2D      _rigidbody2D;

        private OverworldUINode _node;
        private Animator        _animator;
        
        private void Awake()
        {
            _animator    = GetComponent<Animator>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
            focusCamera.gameObject.SetActive(true);
            zoomedCamera.gameObject.SetActive(true);
            camera.Prioritize();
            EventBinding<SaveDataLoadedEvent>.Create(OnLoaded).Bind(this);
            if(SaveData.Active != null)
                OnLoaded();
        }

        private void OnLoaded()
        {
            var lastVisitedNode = SaveData.Active?.data?.lastVisitedNode;
            if (!string.IsNullOrWhiteSpace(lastVisitedNode))
            {
                var node = OverworldUINode.allNodes.Find(node => node.node.id == lastVisitedNode);
                if(node != null)
                    transform.position = node.transform.position;
            }
        }

        private void OnEnable()
        {
            move.action.Enable();
            confirm.action.Enable();
        }

        private void Update()
        {
            if (confirm.action.WasPerformedThisFrame() && _node != null && _node.discovered)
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
            SaveData.Active.data.lastVisitedNode = _node.node.id;
            SaveData.Active.data.playCount.TryAdd(_node.node.id, 0);
            SaveData.Active.data.playCount[_node.node.id]++;
            TransitionController.levelName = _node.node.title;

            // Clears lever to its original state on load - INTENDED
            Debug.Log("Node name: " + _node.node.title); 
            string levelName = GetLastPathSegment(_node.node.scene.Path);
            Debug.Log("Level Name: " + levelName);
            var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelName);
            if(currentLevel != null)
               currentLevel.UpdateOnLevelEntry(currentLevel);


            TransitionController.LoadWithTransition(gameObject.scene, _node.node.scene.Path, "Overworld Transition").DontAwait();
        }

        public void FocusOn(Transform transform)
        {
            focusCamera.Follow = transform;
            focusCamera.Prioritize();
        }

        public void FocusOnPlayer() => camera.Prioritize();

        private void FixedUpdate()
        {
            var moveVector = move.action.ReadValue<Vector2>();

            _rigidbody2D.linearVelocity = moveVector * speed;
            if (Mathf.Abs(moveVector.x) > 0.35f)
            {
                _animator.Play("SideRun");
                sprite.flipX = moveVector.x < 0;
            }
            else if (Mathf.Abs(moveVector.y) > 0.05f)
                _animator.Play("Front Run");
            else
                _animator.Play("Idle");

            var count = Physics2D.OverlapCircle(transform.position, radius, mask, _results);
            var closestNode = _results.Take(count).OrderBy(e => (e.transform.position - transform.position).sqrMagnitude).FirstOrDefault();
            SetNode(closestNode != null ? closestNode.gameObject.GetComponent<OverworldUINode>() : null);
        }

        public void SetNode(OverworldUINode node)
        {
            if (_node == node) return;
            if(_node != null)
                _node.Blur();
            
            if(node != null)
                node.Select();
            _node = node;
            
        }
        
        public static string GetLastPathSegment(string path)
        {
            if (string.IsNullOrEmpty(path)) 
                return path;

            int lastSlash = path.LastIndexOf('/');
            string lastSegment = (lastSlash < 0) ? path : path.Substring(lastSlash + 1);

            // Remove the ".unity" extension if it exists
            if (lastSegment.EndsWith(".unity", System.StringComparison.OrdinalIgnoreCase))
                lastSegment = lastSegment.Substring(0, lastSegment.Length - 6);

            return lastSegment;
        }
    }
}
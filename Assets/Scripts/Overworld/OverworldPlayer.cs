using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        public float radius = 3;
        public ContactFilter2D mask;
        public float speed = 0.5f;
        public InputActionReference move;
        public InputActionReference confirm;

        public new CinemachineVirtualCameraBase camera;
        public CinemachineVirtualCameraBase focusCamera;
        public CinemachineVirtualCameraBase zoomedCamera;

        private readonly List<Collider2D> _results = new();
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

        private void OnEnable()
        {
            move.action.Enable();
            confirm.action.Enable();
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
            Debug.Log("Node name: " + _node.node.path);
            string levelName = GetLastPathSegment(_node.node.path);
            Debug.Log("Level Name: " + levelName);
            var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelName);
            if(currentLevel != null)
                currentLevel.UpdateOnLevelEntry(currentLevel);
            TransitionController.LoadWithTransition(gameObject.scene, _node.node.path, "Overworld Transition").DontAwait();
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

            var count = Physics2D.OverlapCircle(transform.position, radius, mask, _results);
            var closestNode = _results.Take(count).OrderBy(e => (e.transform.position - transform.position).sqrMagnitude).FirstOrDefault();
            SetNode(closestNode != null ? closestNode.gameObject.GetComponent<OverworldUINode>() : null);
        }

        public void SetNode(OverworldUINode node)
        {
            if (_node != null)
                _node.Blur();

            _node = node;

            if (_node != null)
                _node.Select();
        }
        
        public static string GetLastPathSegment(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;

            int lastSlash = path.LastIndexOf('/');
            if (lastSlash < 0) return path; // no slash found, return whole string

            return path.Substring(lastSlash + 1);
        }
    }
}

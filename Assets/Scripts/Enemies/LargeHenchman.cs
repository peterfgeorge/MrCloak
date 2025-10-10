using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FMODUnity;
using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Light;
using MrCloak.Utilities.Extensions;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MrCloak.Enemies
{
    public class LargeHenchman : MonoBehaviour
    {
        public static List<LargeHenchman> Henchmen = new();
        public static List<LargeHenchman> ChasingHenchmen = new();
        private GameObject target;
        public bool chasing = false;
        public Animator animator;
        public bool combineLightsAndProximityDetection;
        public List<LightDetection> lights = new ();
        public EventReference footsteps;
        public float footstepTimer = 0.3f;
        [HideIf("@(lights.Count != 0 && !combineLightsAndProximityDetection)")]
        public float detectionRange = 15;
        public const float DefaultAlertRange = 25f;
        private bool hasFlipped = false;

        private Vector3 startingPosition;
        public PolygonCollider2D chaseArea;

        private IAstarAI _parentAi;
        private Seeker _parentSeeker;
        private AIDestinationSetter parentTarget;
        private float waitTimer = 0;
        private bool waiting = false;
        private GameObject tempTarget;
        private float _footstepTimer;
        
    
        private void Awake()
        {
            target = GameObject.FindWithTag("Player");
            startingPosition = transform.position;
            tempTarget = new GameObject("TempTarget");
            EventBinding<ProjectileHitEvent>.Create(e => AlertAllHenchmen(e)).Bind(this);
        }

        void Start() {
            _parentAi = GetComponent<IAstarAI>();
            _parentSeeker = GetComponent<Seeker>();
            parentTarget = GetComponent<AIDestinationSetter>();
        
        
            if (_parentAi == null)
            {
                Debug.LogError("ParentAi not found on parent GameObject!");
            }
        }

        private void OnEnable()
        {
            Henchmen.Add(this);
        }

        private void OnDisable()
        {
            ChasingHenchmen.Remove(this);
            Henchmen.Remove(this);
        }

        private void OnDestroy()
        {
            ChasingHenchmen.Remove(this);
            Henchmen.Remove(this);
        }

        // Update is called once per frame
        void Update()
        {
            float velocityX = _parentAi.velocity.x;

            if (target && chasing) {
                // Debug.Log($"Chasing {target.name}");
                animator.SetBool("IsChasing", true);
                _parentAi.canMove = true;
            }

            if (_footstepTimer > 0f)
                _footstepTimer -= Time.deltaTime;
            if (_parentAi.canMove && _footstepTimer <= 0f)
            {
                _footstepTimer = footstepTimer;
                RuntimeManager.PlayOneShot(footsteps, transform.position);
            }
        
            if (velocityX < -0.4f)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
                // transform.position = new Vector3(transform.position.x - 0.01f, transform.position.y, transform.position.z);

            }
            else if (velocityX > 0.4f)
            {
                transform.eulerAngles = Vector3.zero;
                // transform.position = new Vector3(transform.position.x + .01f, transform.position.y, transform.position.z);
            }
            if(waiting) {
                waitTimer += Time.deltaTime;
                if(waitTimer > 3) {
                    ReturnToOriginalPosition();
                    ChasingHenchmen.Remove(this);
                }
            }
            // --- Stop chasing when we reach our current target ---
            if (chasing && !waiting && parentTarget.target != null)
            {
                float distToTarget = Vector3.Distance(transform.position, parentTarget.target.position);

                // When close enough, stop and start waiting
                if (distToTarget < 0.3f)
                {
                    Debug.Log($"{name} reached chase target — waiting now");
                    HenchmanWait();
                    animator.SetBool("IsChasing", false);
                    _parentAi.canMove = false;
                    chasing = false;
                    waiting = true;
                    waitTimer = 0f;
                }
            }
            else if (Vector3.Distance(transform.position, startingPosition) < .3f && !chasing)
            {
                // Debug.Log(transform.parent.position + " " + startingPosition);
                animator.SetBool("IsChasing", false);
                chasing = false;
                waiting = false;
                _parentAi.canMove = false;
            } 
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            // Debug.Log($"Chase area? {collision.gameObject.name}");
            if (!collision.gameObject.CompareTag("Player")) return;
            Chase();
        }

        private void Chase()
        {
            waiting = false;
            waitTimer = 0;
            chasing = true;
            animator.SetBool("IsChasing", true);
            if (parentTarget.target == null)
                parentTarget.target = target.transform;
            ChasingHenchmen.Add(this);
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            // Debug.Log($"No longer chasing {collision.gameObject.name}");
            if (chaseArea != null && collision.gameObject == chaseArea.gameObject) {
                HenchmanWait();
            }
        }

        public async Awaitable<Path> GetPathTo(Vector3 point)
        {
            var abPath = ABPath.Construct(transform.position, point, null);
            AstarPath.StartPath(abPath);
            await AwaitableExtensions.WaitUntil(() => abPath.CompleteState != PathCompleteState.NotCalculated, new CancellationTokenSource(1000).Token);
            return abPath;
        }

        void HenchmanWait() {
            // Debug.Log("Henchman waiting");
            chasing = false;
            _parentAi.canMove = false;
            animator.SetBool("IsChasing", false);
            waiting = true;
        }

        void ReturnToOriginalPosition() {
            Debug.Log("Returning to original position");
            tempTarget.transform.position = startingPosition;
            target = GameObject.FindWithTag("Player");
            parentTarget.target = tempTarget.transform;
            _parentAi.canMove = true;
            animator.SetBool("IsChasing", true);
        }

        public async Awaitable Alert(float range, params LightDetection[] alertedLights)
        {
            waiting = false;
            waitTimer = 0;
            // CASE 1: Lights are provided
            if (alertedLights != null && alertedLights.Length > 0)
            {
                // If any of the henchman's known lights intersect with the alerted lights
                if (lights.Any() && lights.Intersect(alertedLights).Any())
                {
                    Chase();
                    return;
                }

                // If we're not supposed to combine lights + proximity detection, stop here
                if (lights.Any() && !combineLightsAndProximityDetection)
                    return;

                // Pick a random light and check distance
                var randomLight = alertedLights[Random.Range(0, alertedLights.Length)];
                var path = await GetPathTo(randomLight.transform.position);
                var distance = path.GetTotalLength();

                if (distance < range)
                    Chase();
                else
                    // Debug.Log($"{gameObject.name} decided not to chase, target too far ({distance} / {range})");

                return;
            }

            if (target != null)
            {
                // Take a snapshot of where the player is *right now*
                Vector3 playerPositionSnapshot = target.transform.position;

                // Move tempTarget there
                tempTarget.transform.position = playerPositionSnapshot;

                // Calculate path to that snapshot position
                var pathToPlayer = await GetPathTo(tempTarget.transform.position);
                var distanceToPlayer = pathToPlayer.GetTotalLength();

                if (distanceToPlayer < range)
                {
                    // IMPORTANT: set the AI's target to the static tempTarget
                    parentTarget.target = tempTarget.transform;

                    // Start chasing *that static position only*
                    Chase();
                }
                else
                {
                    Debug.Log($"{gameObject.name} decided not to chase player, too far ({distanceToPlayer} / {range})");
                }

                // Keep your reference to the real player for future checks
                target = GameObject.FindWithTag("Player");
            }

        }

        public static void AlertAllHenchmen()
        {
            foreach (var henchman in Henchmen)
            {
                Debug.Log("Alerting henchman");
                henchman.Alert(DefaultAlertRange, null).DontAwait();
            }
        }
        public static void AlertAllHenchmen(ProjectileHitEvent @event) => AlertAllHenchmen(null, @event._alertRange);
        public static void AlertAllHenchmen(LightDetection light, float range)
        {
            foreach (var henchman in Henchmen)
            {
                henchman.Alert(range, light).DontAwait();
            }
        }
    
        public static void AlertAllHenchmen(List<LightDetection> lights)
        {
            foreach (var henchman in Henchmen)
            {
                henchman.Alert(henchman.detectionRange, lights.ToArray()).DontAwait();
            }
        }
    }
}

using UnityEngine;
using Pathfinding;
using System.Collections.Generic;
using System.Linq;
using MrCloak.Light;
using UnityEngine.Rendering.Universal;
using System.Collections;
using UnityEngine.PlayerLoop;

namespace MrCloak.Enemies
{
    public class LargeHenchman : MonoBehaviour
    {
        public enum HenchmanState { Idle, Chasing, Returning, Searching }
        public enum AlertType { Player, Position }

        [Header("References")]
        [SerializeField] private Transform player;

        [Header("Settings")]
        [SerializeField] private float chaseRange = 6f;
        [SerializeField] private float searchDuration = 3f;
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float returnSpeed = 3f;
        [SerializeField] private float detectionRange = 8f;
        [SerializeField] private LayerMask visionMask;

        [Header("Light Detection")]
        [Tooltip("Lights that this henchman can respond to when alerted.")]
        public List<LightDetection> lights;  // 👈 your manual list of lights per henchman

        public HenchmanState currentState = HenchmanState.Idle;

        private IAstarAI ai;
        private AIDestinationSetter destinationSetter;
        private Animator animator;
        private PolygonCollider2D polyCollider;
        private Light2D detectionProximityLight;
        private Coroutine lightCoroutine;
        private Vector2 homePosition;
        private Vector2 alertedPosition;
        private float searchTimer;
        public bool playerInTrigger;
        private bool inChaseArea;
        private Vector2 velocity;
        private GameObject enemyVision;

        // --- Static Global Management ---
        private static readonly List<LargeHenchman> Henchmen = new();
        public static List<LargeHenchman> ChasingHenchmen = new();
        public static float DefaultAlertRange = 8f;
        public PolygonCollider2D chaseArea;

        private void Awake()
        {
            ai = GetComponent<IAstarAI>();
            destinationSetter = GetComponent<AIDestinationSetter>();
            animator = GetComponentInChildren<Animator>();
            detectionProximityLight = GetComponentInChildren<Light2D>();
            polyCollider = GetComponentInChildren<PolygonCollider2D>();
            polyCollider.enabled = false;
            enemyVision = detectionProximityLight.gameObject;
            detectionProximityLight.intensity = 0;
            enemyVision.SetActive(false);
            Debug.Log("set vision to inactive");

            Henchmen.Add(this);
        }

        private void OnDestroy()
        {
            Henchmen.Remove(this);
            ChasingHenchmen.Remove(this);
        }

        private void Start()
        {
            homePosition = transform.position;
            ai.canMove = false;
        }

        private void Update()
        {
            switch (currentState)
            {
                case HenchmanState.Idle: Idle(); break;
                case HenchmanState.Chasing: Chasing(); break;
                case HenchmanState.Returning: Returning(); break;
                case HenchmanState.Searching: Searching(); break;
            }

            VisionCheck();
            UpdateAnimation();
        }

        private void Idle()
        {
            ai.canMove = false;
        }

        private void Chasing()
        {
            // Always chase player
            ai.canMove = true;
            ai.maxSpeed = moveSpeed;
            destinationSetter.target = player;

            if(!inChaseArea && !playerInTrigger && ai.remainingDistance > 7)
            {
                // Debug.Log("Henchman chased outside of the radius and player outran him, searching then returning started");
                searchTimer = searchDuration;
                destinationSetter.target = null;
                alertedPosition = player.position;
                ChangeState(HenchmanState.Searching);
            }
        }

        private void Returning()
        {
            ai.destination = homePosition;
            ai.canMove = true;
            ai.maxSpeed = returnSpeed;

            if (Vector2.Distance(transform.position, homePosition) < 0.3f)
            {
                ai.canMove = false;
                ChangeState(HenchmanState.Idle);
            }
        }

        private void Searching()
        {
            // Debug.Log("velocity: " + Vector2.Distance(transform.position, alertedPosition));
            if (Vector2.Distance(transform.position, alertedPosition) < 0.3f)
            {
                ai.canMove = false;
                searchTimer -= Time.deltaTime;
                // Debug.Log("Search Timer: " + searchTimer);

                if (searchTimer <= 0)
                    ChangeState(HenchmanState.Returning);
            } else
            {
                ai.destination = alertedPosition;
                ai.canMove = true;
                ai.maxSpeed = moveSpeed;
            }
        }

        private void VisionCheck()
        {
            if (!playerInTrigger || player == null) return;

            Vector2 origin = transform.position;
            Vector2 dir = ((Vector2)player.position - origin).normalized;
            float distance = Vector2.Distance(transform.position, player.position);

            Debug.DrawRay(origin, dir * distance, Color.red);

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, distance, visionMask);

            if (hit.collider != null)
            {
                Debug.DrawLine(origin, hit.point, Color.green);

                if (hit.collider.CompareTag("Player"))
                {
                    destinationSetter.target = player;
                    ChangeState(HenchmanState.Chasing);
                }
            }
        }


        private void UpdateAnimation()
        {
            //velocity = ai.velocity;

            // Consider it "stopped" if the velocity is small
            bool isMoving = ai.canMove; // roughly > 0.22 in any direction
            // Debug.Log("velocity square magnitude: " + velocity.sqrMagnitude);

            // Update animator parameter
            animator.SetBool("IsMoving", isMoving);

            // Flip sprite based on horizontal movement
            if (velocity.x < -0.4f)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else if (velocity.x > 0.4f)
                transform.eulerAngles = Vector3.zero;
        }

        private void ChangeState(HenchmanState newState)
        {
            if (currentState == HenchmanState.Chasing)
                ChasingHenchmen.Remove(this);

            currentState = newState;

            if (currentState == HenchmanState.Chasing && !ChasingHenchmen.Contains(this))
                ChasingHenchmen.Add(this);

            // Handle enemy vision here (runs only once per state change)
            switch (currentState)
            {
                case HenchmanState.Chasing:
                case HenchmanState.Searching:
                case HenchmanState.Returning:
                    SetEnemyVisionActive(true);
                    break;
                case HenchmanState.Idle:
                    SetEnemyVisionActive(false);
                    break;
            }

            // Debug.Log($"{name} changed state to {currentState}");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                playerInTrigger = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            // Debug.Log("state: " + currentState);
            // Debug.Log("in trigger: " + playerInTrigger);
            CapsuleCollider2D myCapsule = GetComponentInChildren<CapsuleCollider2D>();
            Debug.Log($"Exited: {other.name} | Current State: {currentState} | playerInTrigger: {playerInTrigger}");
            if (other.CompareTag("Player"))
                playerInTrigger = false;
            else if (chaseArea != null && other.gameObject == chaseArea.gameObject && currentState != HenchmanState.Searching && currentState != HenchmanState.Idle && playerInTrigger == false && myCapsule.IsTouching(other))
            {
                Debug.Log("Player left the henchman's chase area");
                destinationSetter.target = null;
                alertedPosition = transform.position; // last known position
                searchTimer = searchDuration;
                ai.destination = alertedPosition;
                ai.canMove = true;
                ai.maxSpeed = moveSpeed;
                // Debug.Log("Search Timer IS THIS: " + searchTimer);
                ChangeState(HenchmanState.Searching);
            }
        }

        // --- ALERT SYSTEM ---
        public async System.Threading.Tasks.Task Alert(float range, LightDetection light, AlertType type = AlertType.Player)
        {
            if (player != null && type == AlertType.Player)
            {
                destinationSetter.target = player;
                ai.canMove = true;
                ai.maxSpeed = moveSpeed;
                ChangeState(HenchmanState.Chasing);
                return;
            }

            // Position alert (noise/light)
            alertedPosition = light != null ? (Vector2)light.transform.position : (Vector2)player.position;

            if (Vector2.Distance(transform.position, alertedPosition) > range)
                return;

            searchTimer = searchDuration;
            ai.destination = alertedPosition;
            ai.canMove = true;
            ai.maxSpeed = moveSpeed;
            ChangeState(HenchmanState.Searching);

            await System.Threading.Tasks.Task.Delay(100);
        }


        public async System.Threading.Tasks.Task Alert(float range, LightDetection[] lights, AlertType type = AlertType.Player)
        {
            foreach (var light in lights)
                await Alert(range, light, type);
        }

        // --- STATIC ALERT METHODS ---
        public static void AlertAllHenchmen()
        {
            foreach (var henchman in Henchmen)
            {
                henchman.Alert(DefaultAlertRange, (LightDetection[])null).Forget();
            }
        }

        public static void AlertAllHenchmen(LightDetection light, float range)
        {
            foreach (var henchman in Henchmen)
                henchman.Alert(range, light).Forget();
        }

        public static void AlertAllHenchmen(List<LightDetection> lights)
        {
            foreach (var henchman in Henchmen)
            {
                // ✅ Only alert henchmen whose knownLights overlap
                if (henchman.lights != null && henchman.lights.Intersect(lights).Any())
                    henchman.Alert(henchman.detectionRange, lights.ToArray()).Forget();
            }
        }
        
        // For blowhorn
        public static void AlertAllHenchmen(Vector2 noisePosition, float range)
        {
            foreach (var henchman in Henchmen)
            {
                float distance = Vector2.Distance(henchman.transform.position, noisePosition);

                if (distance <= range)
                {
                    henchman.AlertNoise(noisePosition).Forget();
                }
            }
        }
        public async System.Threading.Tasks.Task AlertNoise(Vector2 noisePosition)
        {
            // Move toward the noise location and search there
            alertedPosition = noisePosition;
            searchTimer = searchDuration;

            ai.destination = noisePosition;
            ai.canMove = true;
            ai.maxSpeed = moveSpeed;

            ChangeState(HenchmanState.Searching);

            await System.Threading.Tasks.Task.Delay(100);
        }

        public void SetEnemyVisionActive(bool active)
        {
            // Stop previous coroutine if running
            if (lightCoroutine != null)
                StopCoroutine(lightCoroutine);

            lightCoroutine = StartCoroutine(FadeEnemyLight(active));
        }

        private IEnumerator FadeEnemyLight(bool activate)
        {
            Debug.Log("running this");
            if (enemyVision.activeSelf == false && currentState == HenchmanState.Idle)
                yield return null;
            enemyVision.SetActive(true); // always enable first so we can fade
            polyCollider.enabled = true;

            float duration = 0.75f;
            float time = 0f;
            float startIntensity = detectionProximityLight.intensity;
            float targetIntensity = activate ? 0.46f : 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                detectionProximityLight.intensity = Mathf.Lerp(startIntensity, targetIntensity, time / duration);
                yield return null;
            }

            detectionProximityLight.intensity = targetIntensity;

            // Disable the gameobject only if we’re turning off
            if (!activate)
            {
                enemyVision.SetActive(false);
                polyCollider.enabled = false;
            }
                

            lightCoroutine = null;
        }
    }

    // --- Async Utility ---
    public static class TaskExtensions
    {
        public static void Forget(this System.Threading.Tasks.Task task) { }
    }
}



































// using System.Collections.Generic;
// using System.Linq;
// using System.Threading;
// using FMODUnity;
// using MrCloak.EventBus;
// using MrCloak.Events;
// using MrCloak.Light;
// using MrCloak.Utilities.Extensions;
// using Pathfinding;
// using Sirenix.OdinInspector;
// using UnityEngine;
// using Random = UnityEngine.Random;

// namespace MrCloak.Enemies
// {
//     public class LargeHenchman : MonoBehaviour
//     {
//         public static List<LargeHenchman> Henchmen = new();
//         public static List<LargeHenchman> ChasingHenchmen = new();
//         private GameObject target;
//         public bool chasing = false;
//         public Animator animator;
//         public bool combineLightsAndProximityDetection;
//         public List<LightDetection> lights = new ();
//         public EventReference footsteps;
//         public float footstepTimer = 0.3f;
//         [HideIf("@(lights.Count != 0 && !combineLightsAndProximityDetection)")]
//         public float detectionRange = 15;
//         public const float DefaultAlertRange = 25f;
//         private bool hasFlipped = false;

//         private Vector3 startingPosition;
//         public PolygonCollider2D chaseArea;

//         private IAstarAI _parentAi;
//         private Seeker _parentSeeker;
//         private AIDestinationSetter parentTarget;
//         private float waitTimer = 0;
//         private bool waiting = false;
//         private GameObject tempTarget;
//         private float _footstepTimer;
        
    
//         private void Awake()
//         {
//             target = GameObject.FindWithTag("Player");
//             startingPosition = transform.position;
//             tempTarget = new GameObject("TempTarget");
//             EventBinding<ProjectileHitEvent>.Create(e => AlertAllHenchmen(e)).Bind(this);
//         }

//         void Start() {
//             _parentAi = GetComponent<IAstarAI>();
//             _parentSeeker = GetComponent<Seeker>();
//             parentTarget = GetComponent<AIDestinationSetter>();
        
        
//             if (_parentAi == null)
//             {
//                 Debug.LogError("ParentAi not found on parent GameObject!");
//             }
//         }

//         private void OnEnable()
//         {
//             Henchmen.Add(this);
//         }

//         private void OnDisable()
//         {
//             ChasingHenchmen.Remove(this);
//             Henchmen.Remove(this);
//         }

//         private void OnDestroy()
//         {
//             ChasingHenchmen.Remove(this);
//             Henchmen.Remove(this);
//         }

//         // Update is called once per frame
//         void Update()
//         {
//             float velocityX = _parentAi.velocity.x;

//             if (target && chasing) {
//                 // Debug.Log($"Chasing {target.name}");
//                 animator.SetBool("IsChasing", true);
//                 _parentAi.canMove = true;
//             }

//             if (_footstepTimer > 0f)
//                 _footstepTimer -= Time.deltaTime;
//             if (_parentAi.canMove && _footstepTimer <= 0f)
//             {
//                 _footstepTimer = footstepTimer;
//                 RuntimeManager.PlayOneShot(footsteps, transform.position);
//             }
        
//             if (velocityX < -0.4f)
//             {
//                 transform.eulerAngles = new Vector3(0, 180, 0);
//                 // transform.position = new Vector3(transform.position.x - 0.01f, transform.position.y, transform.position.z);

//             }
//             else if (velocityX > 0.4f)
//             {
//                 transform.eulerAngles = Vector3.zero;
//                 // transform.position = new Vector3(transform.position.x + .01f, transform.position.y, transform.position.z);
//             }
//             if(waiting) {
//                 waitTimer += Time.deltaTime;
//                 if(waitTimer > 3) {
//                     ReturnToOriginalPosition();
//                     ChasingHenchmen.Remove(this);
//                 }
//             }
//             // --- Stop chasing when we reach our current target ---
//             if (chasing && !waiting && parentTarget.target != null)
//             {
//                 float distToTarget = Vector3.Distance(transform.position, parentTarget.target.position);

//                 // When close enough, stop and start waiting
//                 if (distToTarget < 0.3f)
//                 {
//                     Debug.Log($"{name} reached chase target — waiting now");
//                     HenchmanWait();
//                     animator.SetBool("IsChasing", false);
//                     _parentAi.canMove = false;
//                     chasing = false;
//                     waiting = true;
//                     waitTimer = 0f;
//                 }
//             }
//             else if (Vector3.Distance(transform.position, startingPosition) < .3f && !chasing)
//             {
//                 // Debug.Log(transform.parent.position + " " + startingPosition);
//                 animator.SetBool("IsChasing", false);
//                 chasing = false;
//                 waiting = false;
//                 _parentAi.canMove = false;
//             } 
//         }

//         public void OnTriggerEnter2D(Collider2D collision)
//         {
//             // Debug.Log($"Chase area? {collision.gameObject.name}");
//             if (!collision.gameObject.CompareTag("Player")) return;
//             Chase();
//         }

//         private void Chase()
//         {
//             waiting = false;
//             waitTimer = 0;
//             chasing = true;
//             animator.SetBool("IsChasing", true);
//             if (parentTarget.target == null)
//                 parentTarget.target = target.transform;
//             ChasingHenchmen.Add(this);
//         }

//         void OnTriggerExit2D(Collider2D collision)
//         {
//             // Debug.Log($"No longer chasing {collision.gameObject.name}");
//             if (chaseArea != null && collision.gameObject == chaseArea.gameObject) {
//                 HenchmanWait();
//             }
//         }

//         public async Awaitable<Path> GetPathTo(Vector3 point)
//         {
//             var abPath = ABPath.Construct(transform.position, point, null);
//             AstarPath.StartPath(abPath);
//             await AwaitableExtensions.WaitUntil(() => abPath.CompleteState != PathCompleteState.NotCalculated, new CancellationTokenSource(1000).Token);
//             return abPath;
//         }

//         void HenchmanWait() {
//             // Debug.Log("Henchman waiting");
//             chasing = false;
//             _parentAi.canMove = false;
//             animator.SetBool("IsChasing", false);
//             waiting = true;
//         }

//         void ReturnToOriginalPosition() {
//             Debug.Log("Returning to original position");
//             tempTarget.transform.position = startingPosition;
//             target = GameObject.FindWithTag("Player");
//             parentTarget.target = tempTarget.transform;
//             _parentAi.canMove = true;
//             animator.SetBool("IsChasing", true);
//         }

//         public async Awaitable Alert(float range, params LightDetection[] alertedLights)
//         {
//             waiting = false;
//             waitTimer = 0;
//             // CASE 1: Lights are provided
//             if (alertedLights != null && alertedLights.Length > 0)
//             {
//                 // If any of the henchman's known lights intersect with the alerted lights
//                 if (lights.Any() && lights.Intersect(alertedLights).Any())
//                 {
//                     Chase();
//                     return;
//                 }

//                 // If we're not supposed to combine lights + proximity detection, stop here
//                 if (lights.Any() && !combineLightsAndProximityDetection)
//                     return;

//                 // Pick a random light and check distance
//                 var randomLight = alertedLights[Random.Range(0, alertedLights.Length)];
//                 var path = await GetPathTo(randomLight.transform.position);
//                 var distance = path.GetTotalLength();

//                 if (distance < range)
//                     Chase();
//                 else
//                     // Debug.Log($"{gameObject.name} decided not to chase, target too far ({distance} / {range})");

//                 return;
//             }

//             if (target != null)
//             {
//                 // Take a snapshot of where the player is *right now*
//                 Vector3 playerPositionSnapshot = target.transform.position;

//                 // Move tempTarget there
//                 tempTarget.transform.position = playerPositionSnapshot;

//                 // Calculate path to that snapshot position
//                 var pathToPlayer = await GetPathTo(tempTarget.transform.position);
//                 var distanceToPlayer = pathToPlayer.GetTotalLength();

//                 if (distanceToPlayer < range)
//                 {
//                     // IMPORTANT: set the AI's target to the static tempTarget
//                     parentTarget.target = tempTarget.transform;

//                     // Start chasing *that static position only*
//                     Chase();
//                 }
//                 else
//                 {
//                     Debug.Log($"{gameObject.name} decided not to chase player, too far ({distanceToPlayer} / {range})");
//                 }

//                 // Keep your reference to the real player for future checks
//                 target = GameObject.FindWithTag("Player");
//             }

//         }

//         public static void AlertAllHenchmen()
//         {
//             foreach (var henchman in Henchmen)
//             {
//                 Debug.Log("Alerting henchman");
//                 henchman.Alert(DefaultAlertRange, null).DontAwait();
//             }
//         }
//         public static void AlertAllHenchmen(ProjectileHitEvent @event) => AlertAllHenchmen(null, @event._alertRange);
//         public static void AlertAllHenchmen(LightDetection light, float range)
//         {
//             foreach (var henchman in Henchmen)
//             {
//                 henchman.Alert(range, light).DontAwait();
//             }
//         }
    
//         public static void AlertAllHenchmen(List<LightDetection> lights)
//         {
//             foreach (var henchman in Henchmen)
//             {
//                 henchman.Alert(henchman.detectionRange, lights.ToArray()).DontAwait();
//             }
//         }
//     }
// }

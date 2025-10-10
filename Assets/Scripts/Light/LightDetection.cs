using System;
using MrCloak.Player;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Light
{
    public class LightDetection : MonoBehaviour
    {
        [Required]
        private PlayerController player;
        private GameObject lightSource;
        private GameObject parentGameObject;
        public bool hasLineOfSight = false;
        public float lightRadius = 1f;
        private Light2D light2D;
        public LayerMask targetLayer;
        private Vector2 lightPosition;
        private float lightAngleX;
        private bool hadLineOfSight = false;
        public LightSourceAngleType angleType;
        public LightSourceType lightSourceType;
        private float lightAngle;
        private Vector2 lightDirection;
        private bool inRadius = false;

        private bool _isRotated;
        private float a;
        private float b;

        private void OnValidate()
        {
            if (gameObject.name.Contains("Flashlight"))
                lightSourceType = LightSourceType.Flashlight;
            if (gameObject.name.Contains("Lighthouse"))
                lightSourceType = LightSourceType.Lighthouse;
            light2D ??= GetComponentInChildren<Light2D>();
        }
        private void OnDisable()
        {
            // Reset line-of-sight tracking
            if (hadLineOfSight)
            {
                player.OnLightExit(this); // notify player that the light is gone
                hadLineOfSight = false;
            }

            inRadius = false; // reset radius check
            hasLineOfSight = false;
        }

        private void OnEnable()
        {
            hadLineOfSight = false;
            hasLineOfSight = false;
            inRadius = false;

            light2D ??= GetComponentInChildren<Light2D>();
            lightPosition = light2D.transform.position;
            lightDirection = light2D.transform.up;

            // Check if the player is currently inside the trigger
            Collider2D myCollider = GetComponent<Collider2D>();
            if (myCollider != null)
            {
                ContactFilter2D filter = new ContactFilter2D();
                filter.SetLayerMask(targetLayer);
                filter.useTriggers = true;

                Collider2D[] results = new Collider2D[5];
                int count = myCollider.Overlap(filter, results);

                for (int i = 0; i < count; i++)
                {
                    if (results[i].CompareTag("Player"))
                    {
                        inRadius = true;
                        break;
                    }
                }
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            lightSource = transform.Find("InnerLight 2D")?.gameObject;
            parentGameObject = gameObject;
            player = GameObject.Find("Player").GetComponent<PlayerController>();
            light2D = GetComponentInChildren<Light2D>();
            if (light2D == null) throw new Exception("Light Detection should always have light 2D");

            lightAngle = angleType == LightSourceAngleType.Inner ? light2D.pointLightInnerAngle : light2D.pointLightOuterAngle;
            lightRadius = angleType == LightSourceAngleType.Inner ? light2D.pointLightInnerRadius : light2D.pointLightOuterRadius;

            var lightTransform = light2D.transform;
            lightPosition = lightTransform.position;
            lightDirection = lightTransform.up;
            lightAngleX = lightTransform.eulerAngles.x;
            _isRotated = lightTransform.rotation != Quaternion.identity;
            a = lightRadius; // Semi-major axis
            b = lightRadius * Mathf.Cos(lightAngleX * Mathf.Deg2Rad); // Semi-minor axis
        }

        // Update is called once per frame
        void Update()
        {
            if (inRadius && lightSourceType != LightSourceType.Normal)
            {
                lightPosition = light2D.transform.position;
                lightDirection = light2D.transform.up;
            }
        }


        private void FixedUpdate()
        {
            if (inRadius)
            {
                hasLineOfSight = false;
                // Calculate the player's relative position
                //todo: Throws null when player doesn't exist, also maybe should be capable of handling multiple players?
                Vector2 playerPosition = player.transform.position;
                playerPosition.y -= 0.54f; // moves the light target slightly down to target the light detection hitbox
                var relativePlayerPosition = playerPosition - lightPosition;

                if (lightSourceType == LightSourceType.Normal || lightSourceType == LightSourceType.LightBullet)
                {
                    lightDirection = transform.up;
                }

                var angleToPlayer = Vector2.Angle(lightDirection, relativePlayerPosition);
                var angleThreshold = lightAngle / 2f;
                var isWithinAngle = angleToPlayer <= angleThreshold + 1;

                Debug.DrawRay(lightPosition, Quaternion.Euler(0, 0, angleThreshold) * lightDirection * lightRadius, Color.yellow);
                Debug.DrawRay(lightPosition, Quaternion.Euler(0, 0, -angleThreshold) * lightDirection * lightRadius, Color.yellow);

                // Old code, keeping until we know we don't need it
                // // Check if the player is within the ellipse
                // float dx = relativePlayerPosition.x;
                // float dy = relativePlayerPosition.y;

                // bool isWithinEllipse;

                // if  (isTopTorch) {
                //     isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f && dy < 0;
                // } else {
                //     isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f;
                // }

                var directionToPlayer = relativePlayerPosition.normalized;
                var angleRad = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x);

                var leftRad = angleRad - 8f * Mathf.Deg2Rad;
                var rightRad = angleRad + 8f * Mathf.Deg2Rad;

                var leftDir = new Vector2(Mathf.Cos(leftRad), Mathf.Sin(leftRad));
                var rightDir = new Vector2(Mathf.Cos(rightRad), Mathf.Sin(rightRad));
                var forwardRadius = lightRadius;
                var leftRadius = forwardRadius;
                var rightRadius = forwardRadius;

                if (_isRotated)
                {
                    forwardRadius = GetEllipseRadiusAtAngle(angleRad, a, b);
                    leftRadius = GetEllipseRadiusAtAngle(leftRad, a, b);
                    rightRadius = GetEllipseRadiusAtAngle(rightRad, a, b);
                }

                if (isWithinAngle)
                {
                    PlayerRaycast forwardRay = Physics2D.Raycast(lightPosition, directionToPlayer, forwardRadius, targetLayer);
                    PlayerRaycast leftRay = Physics2D.Raycast(lightPosition, leftDir, leftRadius, targetLayer);
                    PlayerRaycast rightRay = Physics2D.Raycast(lightPosition, rightDir, rightRadius, targetLayer);

                    DrawDebugRay(lightPosition, directionToPlayer * forwardRadius, forwardRay);
                    DrawDebugRay(lightPosition, leftDir * leftRadius, leftRay);
                    DrawDebugRay(lightPosition, rightDir * rightRadius, rightRay);

                    if (forwardRay || leftRay || rightRay)
                    {
                        RaycastHit2D hitRay = default;
                        var rayValid = forwardRay.hitPlayer;
                        var leftValid = leftRay.hitPlayer;
                        var rightValid = rightRay.hitPlayer;

                        if (rayValid) hitRay = forwardRay;
                        else if (rightValid) hitRay = rightRay;
                        else if (leftValid) hitRay = leftRay;

                        hasLineOfSight = hitRay;
                        if (hasLineOfSight && !hadLineOfSight)
                        {
                            player.OnLightEnter(this);
                        }
                    }
                }

                if (hadLineOfSight && !hasLineOfSight)
                    player.OnLightExit(this);
                hadLineOfSight = hasLineOfSight;
            }
        }

        void DrawDebugRay(Vector3 origin, Vector3 direction, PlayerRaycast result)
        {
            Debug.DrawRay(origin, direction, result.hitPlayer ? Color.green : result.hitOther ? Color.red : Color.blue);
        }

        float GetEllipseRadiusAtAngle(float angleRad, float a, float b)
        {
            float cos = Mathf.Cos(angleRad);
            float sin = Mathf.Sin(angleRad);
            return (a * b) / Mathf.Sqrt((b * cos) * (b * cos) + (a * sin) * (a * sin));
        }

        bool IsDirectionWithinAngle(Vector2 direction, float angleThreshold)
        {
            float angleToPlayer = Vector2.Angle(lightDirection, direction);
            return angleToPlayer <= angleThreshold + 8;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // Debug.Log($"LightDetection: OnTriggerEnter2D {other.name}");
            if (other.CompareTag("Player"))
            {
                inRadius = true;
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                inRadius = false;
            }
        }
    }

    public enum LightSourceAngleType
    {
        Inner,
        Outer
    }

    [Serializable]
    public struct PlayerRaycast
    {
        public bool hitPlayer;
        public bool hitOther;
        public PlayerController player;
        public RaycastHit2D Hit;
        public static implicit operator PlayerRaycast(RaycastHit2D hit)
        {
            PlayerController playerComponent = null;
            bool hitResult = hit;
            if(hitResult && hit.transform.gameObject.CompareTag("Player"))
                playerComponent = hit.transform.GetComponent<PlayerController>();
            return new PlayerRaycast()
            {
                Hit = hit,
                player = playerComponent,
                hitPlayer = hitResult && playerComponent != null,
                hitOther = hitResult
            };
        }

        public static implicit operator RaycastHit2D(PlayerRaycast raycast) => raycast.Hit;

        public static implicit operator bool(PlayerRaycast raycast) => raycast.hitPlayer;
    }
}
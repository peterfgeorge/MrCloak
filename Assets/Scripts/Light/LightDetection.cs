using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightDetection : MonoBehaviour
{
    private GameObject player;
    private GameObject lightSource;
    private GameObject parentGameObject;
    private bool hasLineOfSight = false;
    public float lightRadius = 1f;
    private Light2D light2D;
    public LayerMask targetLayer;
    private Vector2 lightPosition;
    private float lightAngleX;
    private bool wasPlayerHit = false;
    public bool isTopTorch = false;
    public bool isFlashlight = false;
    public bool isLighthouse = false;
    public bool isLightBullet = false;
    private float lightAngle;
    private Vector2 lightDirection;
    
    private float a;
    private float b;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lightSource = transform.Find("InnerLight 2D")?.gameObject;
        parentGameObject = gameObject;
        player = GameObject.Find("Player");
        light2D = GetComponentInChildren<Light2D>();
        if(isLighthouse) {
            lightAngle = light2D.pointLightOuterAngle;
        } else {
            lightAngle = light2D.pointLightInnerAngle;
        }
        if (light2D != null)
        {
            if(isFlashlight || isTopTorch) {
                lightRadius = light2D.pointLightInnerRadius;
            } else {
                lightRadius = light2D.pointLightOuterRadius;
            }
            lightPosition = light2D.transform.position;
            lightAngleX = light2D.transform.eulerAngles.x;
            a = lightRadius; // Semi-major axis
            b = lightRadius * Mathf.Cos(lightAngleX * Mathf.Deg2Rad); // Semi-minor axis
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isFlashlight || isLighthouse || isLightBullet)
        {
            // Update light position
            lightPosition = light2D.transform.position;
            lightDirection = light2D.transform.up;
            // Debugging
            Debug.DrawRay(lightPosition, lightDirection, Color.yellow); // Visualize the light direction
        }
    }


    private void FixedUpdate()
    {
        // Calculate the player's relative position
        Vector2 playerPosition = player.transform.position;
        Vector2 relativePlayerPosition = playerPosition - lightPosition;

        if(!isFlashlight && !isLighthouse) {
            lightDirection = transform.up;
        }

        float angleToPlayer = Vector2.Angle(lightDirection, relativePlayerPosition);
        float angleThreshold = lightAngle / 2f;
        bool isWithinAngle = angleToPlayer <= angleThreshold;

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

        Vector2 directionToPlayer = relativePlayerPosition.normalized;
        float angleDeg = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        float angleRad = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x);

        // Offsets in degrees
        float leftAngleDeg = angleDeg - 8f;
        float rightAngleDeg = angleDeg + 8f;

        // Convert to radians
        float leftRad = leftAngleDeg * Mathf.Deg2Rad;
        float rightRad = rightAngleDeg * Mathf.Deg2Rad;

        // Directions for side rays
        Vector2 leftDir = new Vector2(Mathf.Cos(leftRad), Mathf.Sin(leftRad));
        Vector2 rightDir = new Vector2(Mathf.Cos(rightRad), Mathf.Sin(rightRad));

        // Get ellipse radius in those directions
        float leftRadius = GetEllipseRadiusAtAngle(leftRad, a, b);
        float rightRadius = GetEllipseRadiusAtAngle(rightRad, a, b);

        // Ellipse semi-axes
        float ellipseRadius = GetEllipseRadiusAtAngle(angleRad, a, b);

        // Optional: Add `dy < 0` check if top torch
        if (isTopTorch && relativePlayerPosition.y >= 0)
        {
            // Player is above, skip
            return;
        }
            // Perform the raycast
            RaycastHit2D ray = Physics2D.Raycast(lightPosition, directionToPlayer, ellipseRadius, targetLayer);
            RaycastHit2D leftRay = Physics2D.Raycast(lightPosition, leftDir, leftRadius, targetLayer);
            RaycastHit2D rightRay = Physics2D.Raycast(lightPosition, rightDir, rightRadius, targetLayer);

            if (ray.collider != null || leftRay.collider != null || rightRay.collider != null)
            {
                // Check which (if any) of the rays hit the player and are within the cone
                RaycastHit2D hitRay = default;
                bool rayValid = ray.collider != null && ray.collider.CompareTag("Player") && IsDirectionWithinAngle(directionToPlayer, angleThreshold);
                bool leftValid = leftRay.collider != null && leftRay.collider.CompareTag("Player") && IsDirectionWithinAngle(leftDir, angleThreshold);
                bool rightValid = rightRay.collider != null && rightRay.collider.CompareTag("Player") && IsDirectionWithinAngle(rightDir, angleThreshold);

                if (rayValid) hitRay = ray;
                else if (rightValid) hitRay = rightRay;
                else if (leftValid) hitRay = leftRay;

                hasLineOfSight = hitRay.collider != null;

                if (hasLineOfSight)
                {
                    Debug.DrawRay(lightPosition, directionToPlayer * ellipseRadius, Color.green); // center
                    Debug.DrawRay(lightPosition, leftDir * leftRadius, Color.green); // left
                    Debug.DrawRay(lightPosition, rightDir * rightRadius, Color.green); // right
                    Debug.Log("Collided with: " + hitRay.collider.name);

                    PlayerController playerScript = hitRay.collider.GetComponent<PlayerController>();
                    if (playerScript != null)
                    {
                        playerScript.OnRaycastHit(gameObject); // Pass the source GameObject
                        wasPlayerHit = true;
                        //Debug.Log("Player is within ellipse and ray hit the player!");
                    }
                }
                else if (wasPlayerHit) {
                    // Ray no longer hitting the player
                    PlayerController playerScript = player.GetComponent<PlayerController>();
                    if (playerScript != null)
                    {
                        playerScript.OnRaycastExit();
                        wasPlayerHit = false; // Reset the flag
                    }
                }
                else
                {
                    Debug.DrawRay(lightPosition, directionToPlayer * ellipseRadius, Color.red); // center
                    Debug.DrawRay(lightPosition, leftDir * leftRadius, Color.red); // left
                    Debug.DrawRay(lightPosition, rightDir * rightRadius, Color.red); // right
                    //Debug.Log("Player is within ellipse, but ray hit another object.");
                    if(isTopTorch) {
                        
                    }
                }
            } else {
                // Player is outside the ellipse
                hasLineOfSight = false;
                Debug.DrawRay(lightPosition, directionToPlayer * ellipseRadius, Color.blue); // center
                Debug.DrawRay(lightPosition, leftDir * leftRadius, Color.blue); // left
                Debug.DrawRay(lightPosition, rightDir * rightRadius, Color.blue);
                //Debug.Log("Player is outside the ellipse.");

                if (wasPlayerHit) {
                        // Ray no longer hitting the player
                        PlayerController playerScript = player.GetComponent<PlayerController>();
                        if (playerScript != null)
                        {
                            playerScript.OnRaycastExit();
                            wasPlayerHit = false; // Reset the flag
                        }
                }
            }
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
        return angleToPlayer <= angleThreshold;
    }
}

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
    private float lightInnerAngle;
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
        lightInnerAngle = light2D.pointLightInnerAngle;
        if (light2D != null)
        {
            if(isFlashlight) {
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
        if (isFlashlight)
        {
            // Update light position
            lightPosition = light2D.transform.position;

            if(lightSource.transform.rotation.z == 0) {
                lightDirection = lightSource.transform.up;
                Debug.Log("UP");
            } else if (lightSource.transform.rotation.z == -180) {
                lightDirection = -lightSource.transform.right;
                Debug.Log("DOWN");
            } else if(lightSource.transform.rotation.z == -90 && parentGameObject.transform.rotation.y == -180) {
                lightDirection = -lightSource.transform.up;
                Debug.Log("LEFT");
            } else {
                lightDirection = lightSource.transform.up;
                Debug.Log("RIGHT");
            }

            // Debugging
            Debug.DrawRay(lightPosition, lightDirection, Color.yellow); // Visualize the light direction
        }
    }


    private void FixedUpdate()
    {
        // Calculate the player's relative position
        Vector2 playerPosition = player.transform.position;
        Vector2 relativePlayerPosition = playerPosition - lightPosition;

        if(!isFlashlight) {
            lightDirection = transform.up;
        }

        float angleToPlayer = Vector2.Angle(lightDirection, relativePlayerPosition);
        float angleThreshold = lightInnerAngle / 2f;
        bool isWithinAngle = angleToPlayer <= angleThreshold;

        // Check if the player is within the ellipse
        float dx = relativePlayerPosition.x;
        float dy = relativePlayerPosition.y;

        bool isWithinEllipse;

        if  (isTopTorch) {
            isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f && dy < 0;
        } else {
            isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f;
        }
        

        if (isWithinEllipse && isWithinAngle)
        {
            // Perform the raycast
            RaycastHit2D ray = Physics2D.Raycast(lightPosition, relativePlayerPosition, Mathf.Infinity, targetLayer);

            if (ray.collider != null)
            {
                hasLineOfSight = ray.collider.CompareTag("Player");

                if (hasLineOfSight)
                {
                    Debug.DrawRay(lightPosition, relativePlayerPosition, Color.green);
                    Debug.Log("Collided with: " + ray.collider.name);

                    PlayerController playerScript = ray.collider.GetComponent<PlayerController>();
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
                    Debug.DrawRay(lightPosition, relativePlayerPosition, Color.red);
                    //Debug.Log("Player is within ellipse, but ray hit another object.");
                    if(isTopTorch) {
                        
                    }
                }
            }
        }
        else
        {
            // Player is outside the ellipse
            hasLineOfSight = false;
            Debug.DrawRay(lightPosition, relativePlayerPosition.normalized, Color.blue);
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
}

using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightDetection : MonoBehaviour
{
    private GameObject player;
    private bool hasLineOfSight = false;
    public float lightRadius = 1f;
    private Light2D light2D;
    public LayerMask targetLayer;
    private Vector2 lightPosition;
    private float lightAngleX;
    private bool wasPlayerHit = false;
    public bool isTopTorch = false;
    
    private float a;
    private float b;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        light2D = GetComponentInChildren<Light2D>();
        if (light2D != null)
        {
            lightRadius = light2D.pointLightOuterRadius;
            lightPosition = light2D.transform.position;
            lightAngleX = light2D.transform.eulerAngles.x;
            a = lightRadius; // Semi-major axis
            b = lightRadius * Mathf.Cos(lightAngleX * Mathf.Deg2Rad); // Semi-minor axis
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void FixedUpdate()
    {
        // Calculate the player's relative position
        Vector2 playerPosition = player.transform.position;
        Vector2 relativePlayerPosition = playerPosition - lightPosition;

        // Check if the player is within the ellipse
        float dx = relativePlayerPosition.x;
        float dy = relativePlayerPosition.y;

        bool isWithinEllipse;

        if  (isTopTorch) {
            isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f && dy < 0;
        } else {
            isWithinEllipse = (dx * dx) / (a * a) + (dy * dy) / (b * b) <= 1f;
        }
        

        if (isWithinEllipse)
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

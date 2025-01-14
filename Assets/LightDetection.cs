using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightDetection : MonoBehaviour
{
    private GameObject player;
    private bool hasLineOfSight = false;
    public float maxRayDistance = 1f;
    private Light2D light2D;
    public LayerMask targetLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        light2D = GetComponentInChildren<Light2D>();
        if (light2D != null)
        {
            maxRayDistance = light2D.pointLightInnerRadius;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void FixedUpdate() {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, player.transform.position - transform.position, maxRayDistance, targetLayer);
        if(ray.collider != null) {
            hasLineOfSight = ray.collider.CompareTag("Player");
            if(hasLineOfSight) {
                Debug.DrawRay(transform.position, player.transform.position - transform.position, Color.green);
                Debug.Log("hit!!!!!");
            } else {
                 Debug.DrawRay(transform.position, player.transform.position - transform.position, Color.red);
            }
        }
    }
}

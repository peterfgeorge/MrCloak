using System.Collections.Generic;
using UnityEngine;

public class LightBullet : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 previousVelocity;
    public Turret.FrameOption frame;
    public bool flipped = false;
    public int numberOfBounces;
    private Animator animator;
    public List<GameObject> henchmenList;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        previousVelocity = rb.linearVelocity;
    }

    public void InitVelocity(Turret.FrameOption frame) {
        if(flipped) {
            speed *= -1;
        }
        if(frame == Turret.FrameOption.Up) {
            rb.linearVelocity = -Vector2.down * speed;
        } else if(frame == Turret.FrameOption.Down) {
            rb.linearVelocity = Vector2.down * speed;
        } else if(frame == Turret.FrameOption.Right) {
            rb.linearVelocity = Vector2.right * speed;
        } else if ((frame == Turret.FrameOption.UpRight && !flipped) || (frame == Turret.FrameOption.DownRight && flipped)) {
            float angleInDegrees = 30f;
            Vector2 direction = Quaternion.Euler(0, 0, angleInDegrees) * Vector2.right;
            rb.linearVelocity = direction * speed;
        } else if ((frame == Turret.FrameOption.DownRight && !flipped) || (frame == Turret.FrameOption.UpRight && flipped)) {
            float angleInDegrees = -30f;
            Vector2 direction = Quaternion.Euler(0, 0, angleInDegrees) * Vector2.right;
            rb.linearVelocity = direction * speed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we hit is on the Player layer
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            // Do something else if it's the player
            Debug.Log("Hit the player!");
            // e.g. destroy ball, deal damage, trigger explosion, etc.
            animator.SetBool("isDead", true);
            foreach(GameObject henchman in henchmenList) {
                henchman.GetComponent<LargeHenchman>().chasing = true;
            }
            return;
        }

        if (numberOfBounces < 1) {
            animator.SetBool("isDead", true);
            return;
        }

        numberOfBounces--;

        Vector2 incidentDirection = previousVelocity.normalized;
        float speed = previousVelocity.magnitude;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;

            // Ignore bad normals (e.g., contact.normal facing same direction as velocity)
            if (Vector2.Dot(incidentDirection, normal) >= 0)
            {
                Debug.Log("Ignored invalid contact normal (dot product >= 0)");
                continue;
            }

            // Calculate correct reflected direction and apply it
            Vector2 reflectedDirection = Vector2.Reflect(incidentDirection, normal);
            Vector2 newVelocity = reflectedDirection * speed;
            rb.linearVelocity = newVelocity;

            // Debug info
            Debug.Log($"Bounce! In: {previousVelocity}, Out: {newVelocity}, Normal: {normal}");
            Debug.DrawRay(contact.point, normal, Color.green, 1f);
            Debug.DrawRay(contact.point, incidentDirection, Color.blue, 1f);
            Debug.DrawRay(contact.point, reflectedDirection, Color.red, 1f);

            break; // We handle only the first contact point
        }
    }
    
    public void destroyLightBullet() {
        Destroy(gameObject);
    }
}

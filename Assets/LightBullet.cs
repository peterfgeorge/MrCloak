using System.Collections.Generic;
using UnityEngine;

public class LightBullet : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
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

    void Update()
    {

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

        if (numberOfBounces == 1) {
            animator.SetBool("isDead", true);
            return;
        }

        numberOfBounces--;

        Vector2 currentVelocity = rb.linearVelocity;

        // Make sure the velocity is never near-zero
        if (currentVelocity.magnitude < 0.01f)
        {
            // Nudge it in a direction to escape
            currentVelocity = transform.right * 5f;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;

            // Direct reflect without normalizing or tweaking
            Vector2 reflected = Vector2.Reflect(currentVelocity, normal);

            // Apply it directly
            rb.linearVelocity = reflected;

            Debug.Log("Reflected Velocity: " + rb.linearVelocity);


            // Debug rays to visualize
            Debug.DrawRay(contact.point, normal, Color.green, 1f);
            Debug.DrawRay(contact.point, currentVelocity.normalized, Color.blue, 1f);
            Debug.DrawRay(contact.point, reflected.normalized, Color.red, 1f);

            break;
        }
    }
    
    public void destroyLightBullet() {
        Destroy(gameObject);
    }
}

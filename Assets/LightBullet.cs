using UnityEngine;

public class LightBullet : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    public Turret.FrameOption frame;
    public bool flipped = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
}

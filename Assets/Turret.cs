using UnityEngine;

public class Turret : MonoBehaviour
{
    public enum FrameOption
    {
        Right,
        UpRight,
        DownRight,
        Down
    }

    public GameObject LightBullet;
    private Transform shootPoint;
    public Sprite[] spriteFrames;
    public FrameOption selectedFrame;
    private SpriteRenderer spriteRenderer;
    public bool flipped = false;
    public float shootDelay;
    public float startDelay;
    public int numberOfBounces;
    public float bulletSpeed;
    void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        shootPoint = transform.Find("ShootPoint");
        ApplyFrame();
    }

    void Update()
    {
        
    }
    void ApplyFrame()
    {
        int index = (int)selectedFrame;
        if (spriteFrames != null && spriteFrames.Length > index)
        {
            spriteRenderer.sprite = spriteFrames[index];
        }
    }
    public void shootBullet() {
        GameObject lightBulletInstance = Instantiate(LightBullet, shootPoint.position, shootPoint.rotation);
    }
}

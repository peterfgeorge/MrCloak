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
    public Sprite[] spriteFrames;
    public FrameOption selectedFrame;
    private SpriteRenderer spriteRenderer;
    public bool flipped = false;
    public float shootDelay;
    public float startDelay;
    public int numberOfBounces;
    void Start()
    {
        spriteRenderer = transform.Find("TurretSprite")?.gameObject.GetComponent<SpriteRenderer>();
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
}

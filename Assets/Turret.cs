using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    public enum FrameOption
    {
        Right,
        UpRight,
        DownRight,
        Down,
        Up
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
    private Animator animator;
    public List<GameObject> henchmenList;
    void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        shootPoint = transform.Find("ShootPoint");
        ApplyFrame();
        animator = GetComponent<Animator>();
        animator.SetInteger("animationNum", (int)selectedFrame);

        if(flipped) {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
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
        LightBullet lightBulletScript = lightBulletInstance.GetComponent<LightBullet>();
        lightBulletScript.frame = selectedFrame;
        lightBulletScript.speed = bulletSpeed;
        lightBulletScript.flipped = flipped;
        lightBulletScript.InitVelocity(selectedFrame);
        lightBulletScript.numberOfBounces = numberOfBounces;
        lightBulletScript.henchmenList = henchmenList;

        foreach(GameObject henchman in henchmenList) {
            henchman.GetComponent<LargeHenchman>().lights.Add(lightBulletInstance);
        }
    }
}

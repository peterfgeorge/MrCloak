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
    
    public List<LargeHenchman> henchmenList = new ();
    private void Start()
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
    
    private void ApplyFrame()
    {
        int index = (int)selectedFrame;
        if (spriteFrames != null && spriteFrames.Length > index)
        {
            spriteRenderer.sprite = spriteFrames[index];
        }
    }
    public void ShootBullet() {
        var bullet = Instantiate(LightBullet, shootPoint.position, shootPoint.rotation);
        var bulletScript = bullet.GetComponent<LightBullet>();
        bulletScript.frame = selectedFrame;
        bulletScript.speed = bulletSpeed;
        bulletScript.flipped = flipped;
        bulletScript.InitVelocity(selectedFrame);
        bulletScript.numberOfBounces = numberOfBounces;
        bulletScript.henchmenList = henchmenList;
        
        foreach(var henchman in henchmenList) {
            henchman.lights.Add(bullet.GetComponent<LightDetection>());
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities;

public class Turret : MonoBehaviour
{
    public enum FrameOption
    {
        Up = 0,
        UpRight = 60,
        Right = 90,
        DownRight = 120,
        Down = 180,
        DownLeft = 240,
        Left = 270,
        UpLeft = 300,
    }

    public PrefabPool<LightProjectile> bullet;
    private Transform shootPoint;
    public Sprite[] spriteFrames;
    public FrameOption selectedFrame;
    private SpriteRenderer spriteRenderer;
    public float shootDelay;
    public float startDelay;
    public int numberOfBounces;
    public float bulletSpeed;
    private Animator _animator;
    
    public List<LargeHenchman> henchmenList = new ();
    private void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        shootPoint = transform.Find("ShootPoint");
        ApplyFrame();
        _animator = GetComponent<Animator>();
        _animator.SetInteger("animationNum", ToIndex(selectedFrame));
        // transform.eulerAngles = new Vector3(0, 0, (int)selectedFrame > 180 ? 180 : 0);
        spriteRenderer.flipX = (int)selectedFrame > 180;
        var shootPointPosition = shootPoint.localPosition;
        if ((int)selectedFrame > 180)
            shootPointPosition.x = -shootPointPosition.x;
        shootPoint.localPosition = shootPointPosition;
    }
    
    private void ApplyFrame()
    {
        int index = ToIndex(selectedFrame);
        if (spriteFrames != null && spriteFrames.Length > index)
        {
            spriteRenderer.sprite = spriteFrames[index];
        }
    }

    private int ToIndex(FrameOption frame)
    {
        return frame switch
        {
            FrameOption.Up => 4,
            FrameOption.UpRight => 1,
            FrameOption.Right => 0,
            FrameOption.DownRight => 2,
            FrameOption.Down => 3,
            FrameOption.DownLeft => 2,
            FrameOption.Left => 0,
            FrameOption.UpLeft => 1,
            _ => -1
        };
    }
    
    public void ShootBullet() {
        var bullet = this.bullet.Get();
        bullet.Item.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);
        var bulletScript = bullet.Item;
        bulletScript.speed = bulletSpeed;
        bulletScript.numberOfBounces = numberOfBounces;
        bullet.Item.poolEntry = bullet;
        var rad = (int)selectedFrame * Mathf.Deg2Rad;
        var velocity = new Vector2(Mathf.Sin(rad) * bulletSpeed, Mathf.Cos(rad) * bulletSpeed);
        bulletScript.SetVelocity(velocity);
        
        foreach(var henchman in henchmenList) {
            henchman.lights.Add(bullet.Item.GetComponent<LightDetection>());
        }
    }
}

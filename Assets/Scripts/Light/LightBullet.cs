using System;
using System.Collections.Generic;
using DefaultNamespace.Enemies;
using DefaultNamespace.EventBus;
using Events;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Utilities;
using Debug = UnityEngine.Debug;

[RequireComponent(typeof(Animator))]
public class LightBullet : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D _rb;
    private Vector2 _previousVelocity;
    public Turret.FrameOption frame;
    public bool flipped;
    public int numberOfBounces;
    private Animator _animator;
    public List<LargeHenchman> henchmenList;
    [SerializeField] private float alertRange = 15;
    
    public EventReference bulletSfx;
    public EventReference deathSfx;
    private ATTRIBUTES_3D _sfxAttributes = new();
    private EventInstance _sfxInstance;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }
    
    void OnEnable()
    {
        _sfxInstance = RuntimeManager.CreateInstance(bulletSfx);
        _sfxInstance.start();
        _sfxAttributes.up = (-transform.forward).ToFMODVector();
        _sfxAttributes.forward = transform.up.ToFMODVector();
    }

    private void OnDisable() { _sfxInstance.release(); }

    void FixedUpdate()
    {
        _previousVelocity = _rb.linearVelocity;
    }

    private void Update()
    {
        _sfxAttributes.position = transform.position.ToFMODVector();
        _sfxAttributes.velocity = ((Vector3)_rb.linearVelocity).ToFMODVector();
        _sfxInstance.set3DAttributes(_sfxAttributes);
    }

    public void InitVelocity(Turret.FrameOption frame)
    {
        if(flipped) {
            speed *= -1;
        }

        switch (frame)
        {
            case Turret.FrameOption.Up:
                _rb.linearVelocity = -Vector2.down * speed;
                break;
            case Turret.FrameOption.Down:
                _rb.linearVelocity = Vector2.down * speed;
                break;
            case Turret.FrameOption.Right:
                _rb.linearVelocity = Vector2.right * speed;
                break;
            case Turret.FrameOption.UpRight when !flipped:
            case Turret.FrameOption.DownRight when flipped:
            {
                float angleInDegrees = 30f;
                Vector2 direction = Quaternion.Euler(0, 0, angleInDegrees) * Vector2.right;
                _rb.linearVelocity = direction * speed;
                break;
            }
            case Turret.FrameOption.DownRight when !flipped:
            case Turret.FrameOption.UpRight when flipped:
            {
                float angleInDegrees = -30f;
                Vector2 direction = Quaternion.Euler(0, 0, angleInDegrees) * Vector2.right;
                _rb.linearVelocity = direction * speed;
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(frame), frame, null);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //todo: Cleanup this code
        //todo: Extract debug, put behind toggle
        //todo: Make fireball event
        //todo: Revert revert of object pooling
        // Check if the object we hit is on the Player layer
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            // Do something else if it's the player
            // Debug.Log("Hit the player!");
            // e.g. destroy ball, deal damage, trigger explosion, etc.
            _animator.SetBool("isDead", true);
            // foreach(LargeHenchman henchman in henchmenList) {
            //     henchman.chasing = true;
            // }
            
            // LargeHenchman.AlertAllHenchmen(GetComponent<LightDetection>(), alertRange);
            EventBus<LightBulletHitEvent>.Publish(new LightBulletHitEvent(alertRange));
            
            return;
        }

        if (numberOfBounces < 1) {
            _animator.SetBool("isDead", true);
            return;
        }

        numberOfBounces--;

        Vector2 incidentDirection = _previousVelocity.normalized;
        float speed = _previousVelocity.magnitude;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            Vector2 normal = contact.normal;

            // Ignore bad normals (e.g., contact.normal facing same direction as velocity)
            if (Vector2.Dot(incidentDirection, normal) >= 0)
            {
                // Debug.Log("Ignored invalid contact normal (dot product >= 0)");
                continue;
            }

            // Calculate correct reflected direction and apply it
            Vector2 reflectedDirection = Vector2.Reflect(incidentDirection, normal);
            Vector2 newVelocity = reflectedDirection * speed;
            _rb.linearVelocity = newVelocity;

            // Debug info
            // Debug.Log($"Bounce! In: {_previousVelocity}, Out: {newVelocity}, Normal: {normal}");
            Debug.DrawRay(contact.point, normal, Color.green, 1f);
            Debug.DrawRay(contact.point, incidentDirection, Color.blue, 1f);
            Debug.DrawRay(contact.point, reflectedDirection, Color.red, 1f);

            break; // We handle only the first contact point
        }
    }
    
    public void DestroyLightBullet()
    {
        _sfxInstance.release();
        RuntimeManager.PlayOneShot(deathSfx, transform.position);
        Destroy(gameObject);
    }
}

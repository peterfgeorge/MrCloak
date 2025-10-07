using FMOD;
using FMOD.Studio;
using FMODUnity;
using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Player;
using UnityEngine;

namespace MrCloak.Enemies
{
    public class Fireball : MonoBehaviour
    {
        public float speed = 20f;
        public Rigidbody2D rb;
        public EventReference fireballSfx;
        public EventReference deathSfx;
        private Animator animator;

        //public GameObject impactEffect;

        public bool right = false;
        public bool left = false;
        public bool up = false;
        public bool down = false;

        private ATTRIBUTES_3D _sfxAttributes = new();
        private EventInstance _sfxInstance;
        void Start()
        {
            animator = GetComponentInChildren<Animator>();
        }
        void OnEnable()
        {
            animator.Play("Fireball");
            _sfxInstance = RuntimeManager.CreateInstance(fireballSfx);
            _sfxInstance.start();
            _sfxAttributes.up = (transform.up).ToFMODVector();
            _sfxAttributes.forward = transform.forward.ToFMODVector();
        }

        private void OnDisable()
        {
            _sfxInstance.release();
        }

        void Update()
        {
            _sfxAttributes.position = transform.position.ToFMODVector();
            _sfxAttributes.velocity = ((Vector3)rb.linearVelocity).ToFMODVector();
            _sfxInstance.set3DAttributes(_sfxAttributes);
            if (right)
            {
                // Debug.Log("Shooting Right!");
                rb.linearVelocity = Vector2.right * speed;
            }
            else if (left)
            {
                // Debug.Log("Shooting Left!");
                rb.linearVelocity = Vector2.left * speed;
            }
            else if (up)
            {
                // Debug.Log("Shooting Up!");
                rb.linearVelocity = Vector2.up * speed;
            }
            else if (down)
            {
                // Debug.Log("Shooting Down!");
                rb.linearVelocity = Vector2.down * speed;
            }
        }

        void OnTriggerEnter2D(Collider2D hitInfo)
        {
            //Instantiate(impactEffect, transform.position, transform.rotation);
            // Debug.Log(hitInfo.name);
            RuntimeManager.PlayOneShot(deathSfx, transform.position);
            animator.Play("Fireball Explode");
        }
        void OnCollisionEnter2D(Collision2D collision)
        {
            // Debug.Log(collision.gameObject.name);

            if (collision.gameObject.TryGetComponent(out PlayerController player))
            {
                EventBus<FireballHitEvent>.Publish(new FireballHitEvent(20));
            }

            RuntimeManager.PlayOneShot(deathSfx, transform.position);
            animator.Play("Fireball Explode");

        }

        void DestroyFireball()
        {
            Destroy(gameObject);
        }
    }
}

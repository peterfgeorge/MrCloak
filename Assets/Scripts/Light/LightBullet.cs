using FMOD;
using FMOD.Studio;
using FMODUnity;
using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Utilities.Extensions;
using MrCloak.Utilities.Object_Pooling;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace MrCloak.Light
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class LightProjectile : Projectile
    {
        public PoolItem<LightProjectile> poolEntry;
    
        public float speed = 5f;
        private Rigidbody2D _rigidbody;
        private Vector2 _previousVelocity;
        public int numberOfBounces;
        private Animator _animator;
        [SerializeField] private float alertRange = 15;
    
        public EventReference bulletSfx;
        public EventReference deathSfx;
        private ATTRIBUTES_3D _sfxAttributes = new();
        private EventInstance _sfxInstance;
    
        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }
    
        void OnEnable()
        {
            _sfxInstance = RuntimeManager.CreateInstance(bulletSfx);
            _sfxInstance.start();
            _sfxAttributes.up = (-transform.forward).ToFMODVector();
            _sfxAttributes.forward = transform.up.ToFMODVector();
        }

        private void OnDisable()
        {
            _sfxInstance.release();
        }

        void FixedUpdate()
        {
            _previousVelocity = _rigidbody.linearVelocity;
        }

        private void Update()
        {
            _sfxAttributes.position = transform.position.ToFMODVector();
            _sfxAttributes.velocity = ((Vector3)_rigidbody.linearVelocity).ToFMODVector();
            _sfxInstance.set3DAttributes(_sfxAttributes);
        }

        public void SetVelocity(Vector2 velocity)
        {
            _rigidbody.linearVelocity = velocity;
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
                EventBus<LightBulletHitEvent>.Publish(new LightBulletHitEvent(alertRange));
                //LargeHenchman.AlertAllHenchmen(GetComponent<LightDetection>(), alertRange);
                DeathSequence().DontAwait();
                return;
            }

            if (numberOfBounces < 1) {
                DeathSequence().DontAwait();
                return;
            }

            numberOfBounces--;

            var incidentDirection = _previousVelocity.normalized;
            var speed = _previousVelocity.magnitude;

            foreach (var contact in collision.contacts)
            {
                var normal = contact.normal;

                if (Vector2.Dot(incidentDirection, normal) >= 0)
                    continue;

                var reflectedDirection = Vector2.Reflect(incidentDirection, normal);
                var newVelocity = reflectedDirection * speed;
                _rigidbody.linearVelocity = newVelocity;

                Debug.DrawRay(contact.point, normal, Color.green, 1f);
                Debug.DrawRay(contact.point, incidentDirection, Color.blue, 1f);
                Debug.DrawRay(contact.point, reflectedDirection, Color.red, 1f);

                break;
            }
        }

        public async Awaitable DeathSequence()
        {
            _animator.SetBool("isDead", true);
            await AwaitableExtensions.DelayTimeScaled(400);
            _sfxInstance.release();
            RuntimeManager.PlayOneShot(deathSfx, transform.position);
            poolEntry.Pool.Return(poolEntry);
        }
    }
}
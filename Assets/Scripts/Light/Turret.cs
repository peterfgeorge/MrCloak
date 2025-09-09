using System.Collections.Generic;
using System.Linq;
using MrCloak.Enemies;
using MrCloak.Utilities.Object_Pooling;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MrCloak.Light
{
    public class Turret : MonoBehaviour
    {
        public enum FrameOption
        {
            Up,
            UpRight,
            Right,
            DownRight,
            Down,
            DownLeft,
            Left,
            UpLeft,
        }

        public PrefabPool<LightProjectile> bullet;
        public Transform shootPoint;
        public FrameOption selectedFrame;
        public Vector2 shootingPointOffset = new Vector2(0, 0);
        public Vector2 shootingPointAnchorOffset = new Vector2(0, 0);
        [Range(0, 360), Unit(Units.Degree)]
        public float shootingAngle = 0;
        public float testRadius = .5f;
        private SpriteRenderer spriteRenderer;
        public float shootDelay;
        public float startDelay;
        public int numberOfBounces;
        public float bulletSpeed;
        private ContactFilter2D _filter;
        private Animator _animator;
    
        [RequiredListLength(MinLength = 1)]
        public List<LargeHenchman> henchmenList = new ();
        private RaycastHit2D[] _debugHitResults = new RaycastHit2D[1];

        private void OnValidate()
        {
            henchmenList.RemoveAll(henchmen => henchmen == null);
            shootPoint.localPosition = shootingPointOffset + 
                                       (Vector2)(Quaternion.Euler(0, 0, -shootingAngle) * shootingPointAnchorOffset);
        }

        private void Start()
        {
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            ApplyFrame();
        }
    
        private void ApplyFrame()
        {
            var normalizedTime = (((360f + shootingAngle + 22.5f) % 360f) / 360f);
            // Debug.Log(normalizedTime);
            _animator.Play("Turret", 0, normalizedTime);
            shootPoint.localPosition = shootingPointOffset + 
                                       (Vector2)(Quaternion.Euler(0, 0, -shootingAngle) * shootingPointAnchorOffset);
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
    
        public void ShootBullet()
        {
            ApplyFrame();
            var bullet = this.bullet.Get();
            bullet.Item.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);
            var bulletScript = bullet.Item;
            bulletScript.speed = bulletSpeed;
            bulletScript.numberOfBounces = numberOfBounces;
            bullet.Item.poolEntry = bullet;
            var rad = shootingAngle * Mathf.Deg2Rad;
            var velocity = new Vector2(Mathf.Sin(rad) * bulletSpeed, Mathf.Cos(rad) * bulletSpeed);
            bulletScript.SetVelocity(velocity);
     
            foreach(var henchman in henchmenList) { 
                henchman.lights.Add(bullet.Item.GetComponent<LightDetection>());
            }
        }

        public void OnDrawGizmosSelected()
        {
            if(!_filter.useLayerMask){
                _filter = new()
                {
                    useLayerMask = true,
                    layerMask = LayerMask.GetMask("Walls")
                };
            }
            if (shootPoint == null) return;
            var bounces = 0;
            var point = shootPoint.position;
            var rad = shootingAngle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
            RaycastHit2D hit;
            do
            {
                if (Physics2D.CircleCast(point, testRadius, direction, _filter, _debugHitResults, 30f) > 0)
                {
                    var origin = point;
                    hit = _debugHitResults.First();
                    point = (Vector2)point + direction * (hit.distance - testRadius);
                    Gizmos.DrawLine(origin, point);
                    direction = Vector2.Reflect(direction, hit.normal);
                }
                else break;
                bounces++;
            } while (bounces < numberOfBounces && hit.collider != null);
        }
    }
}
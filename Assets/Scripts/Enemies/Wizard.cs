using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MrCloak.Enemies
{
    public class Wizard : MonoBehaviour
    {
        public Animator animator;
        public GameObject fireballPrefab;
        private Rigidbody2D rb;
        public float initialFreezeDuration;
        public float shootDelay = 0f;
        public Transform shootPoint;
        public bool shootingConstant = false;
        public bool shootingRight = false;
        public bool shootingLeft = false;
        public bool shootingUp = false;
        public bool shootingDown = false;
    
        void Start()
        {
        
            FreezeCharacter();
            StartCoroutine(UnfreezeAfterDelay());
        }

        void Awake() {
            if(!shootingConstant && shootingRight) {
                animator.SetBool("isShootingRight", true);
            } else if (!shootingConstant && shootingLeft) {
                animator.SetBool("isShootingLeft", true);
            } else if (!shootingConstant && shootingUp) {
                animator.SetBool("isShootingUp", true);
            } else if (!shootingConstant && shootingDown) {
                animator.SetBool("isShootingDown", true);
            } else if (shootingConstant && shootingRight) {
                animator.SetBool("isShootingRight", true);
                animator.SetBool("isShootingConstant", true);
            } else if (shootingConstant && shootingLeft) {
                animator.SetBool("isShootingLeft", true);
                animator.SetBool("isShootingConstant", true);
            } else if (shootingConstant && shootingUp) {
                animator.SetBool("isShootingUp", true);
                animator.SetBool("isShootingConstant", true);
            } else if (shootingConstant && shootingDown) {
                animator.SetBool("isShootingDown", true);
                animator.SetBool("isShootingConstant", true);
            }
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        void FreezeCharacter()
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = true; // Disables physics
            }

            if (animator != null)
            {
                animator.speed = 0; // Stops animation playback
            }
        }

        IEnumerator UnfreezeAfterDelay()
        {
            yield return new WaitForSeconds(initialFreezeDuration);
        
            if (rb != null)
            {
                rb.simulated = true;
            }

            if (animator != null)
            {
                animator.speed = 1;
            }
        }

        IEnumerator UnfreezeAfterShootDelay()
        {
            yield return new WaitForSeconds(shootDelay);
        
            if (rb != null)
            {
                rb.simulated = true;
            }

            if (animator != null)
            {
                animator.speed = 1;
            }
        }

        private void ShootRight()
        {
            // Debug.Log("Shooting Right!");
            if (shootDelay > 0)
            {
                rb = GetComponent<Rigidbody2D>();
                FreezeCharacter();
                StartCoroutine(UnfreezeAfterShootDelay());
            }

            GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation);
            Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
            fireballScript.right = true;
            SceneManager.MoveGameObjectToScene(fireballInstance, gameObject.scene);
        }
        private void ShootLeft()
        {
            // Debug.Log("Shooting Left!");
            if (shootDelay > 0)
            {
                rb = GetComponent<Rigidbody2D>();
                FreezeCharacter();
                StartCoroutine(UnfreezeAfterShootDelay());
            }

            GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 0));
            Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
            fireballScript.left = true;
            SceneManager.MoveGameObjectToScene(fireballInstance, gameObject.scene);
        }
        private void ShootUp()
        {
            // Debug.Log("Shooting Up!");
            if (shootDelay > 0)
            {
                rb = GetComponent<Rigidbody2D>();
                FreezeCharacter();
                StartCoroutine(UnfreezeAfterShootDelay());
            }
            GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 270));
            Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
            fireballScript.up = true;
            SceneManager.MoveGameObjectToScene(fireballInstance, gameObject.scene);
        }
        private void ShootDown()
        {
            // Debug.Log("Shooting Down!");
            if (shootDelay > 0)
            {
                rb = GetComponent<Rigidbody2D>();
                FreezeCharacter();
                StartCoroutine(UnfreezeAfterShootDelay());
            }
            GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 90));
            Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
            fireballScript.down = true;
            SceneManager.MoveGameObjectToScene(fireballInstance, gameObject.scene);
        }
    }
}

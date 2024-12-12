using UnityEngine;

public class Wizard : MonoBehaviour
{
    public Animator animator;
    public GameObject fireballPrefab;
    public Transform shootPoint;
    public bool shootingConstant = false;
    public bool shootingRight = false;
    public bool shootingLeft = false;
    public bool shootingUp = false;
    public bool shootingDown = false;
    void Start()
    {
        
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
    private void ShootRight() {
        Debug.Log("Shooting Right!");
        GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation);
        Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
        fireballScript.right = true;
    }
    private void ShootLeft() {
        Debug.Log("Shooting Left!");
        GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 0));
        Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
        fireballScript.left = true;
    }
    private void ShootUp() {
        Debug.Log("Shooting Up!");
        GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 270));
        Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
        fireballScript.up = true;
    }
    private void ShootDown() {
        Debug.Log("Shooting Down!");
        GameObject fireballInstance = Instantiate(fireballPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, 90));
        Fireball fireballScript = fireballInstance.GetComponent<Fireball>();
        fireballScript.down = true;
    }
}

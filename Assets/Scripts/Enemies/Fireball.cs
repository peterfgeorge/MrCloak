using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 20f;
    public Rigidbody2D rb;
    //public GameObject impactEffect;

    public bool right = false;
    public bool left = false;
    public bool up = false;
    public bool down = false;
    void Start()
    {
    }

    void Update() {
        if(right) {
            // Debug.Log("Shooting Right!");
            rb.linearVelocity = Vector2.right * speed;
        } else if(left) {
            // Debug.Log("Shooting Left!");
            rb.linearVelocity = Vector2.left * speed;
        } else if(up) {
            // Debug.Log("Shooting Up!");
            rb.linearVelocity = Vector2.up * speed;
        } else if(down) {
            // Debug.Log("Shooting Down!");
            rb.linearVelocity = Vector2.down * speed;
        }
    }

    void OnTriggerEnter2D (Collider2D hitInfo) {
        //Instantiate(impactEffect, transform.position, transform.rotation);
        // Debug.Log(hitInfo.name);
        Destroy(gameObject);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Debug.Log(collision.gameObject.name);
        Destroy(gameObject);
        
    }
}

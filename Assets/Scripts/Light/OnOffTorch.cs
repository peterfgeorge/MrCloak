using UnityEngine;
using System.Collections;

public class OnOffTorch : MonoBehaviour
{
    public float initDelay = 0;
    public float onDuration = 1;
    public float offDuration = 1;
    private float timer = 0;
    private bool isOn = true;
    private LightDetection lightDetection;

    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        FreezeTorchAnim();
        StartCoroutine(UnfreezeAfterDelay());
        lightDetection = GetComponent<LightDetection>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(isOn) {
            if (timer >= onDuration)
            {
                animator.SetBool("isOn", false);
                isOn = false;
                timer = 0;
                lightDetection.enabled = false;
                Debug.Log("Torch is off");
            }
        }
        else
        {
            if (timer >= offDuration)
            {
                animator.SetBool("isOn", true);
                isOn = true;
                timer = 0;
                Invoke("EnableScript", 1.25f);
                Debug.Log("Torch is on");
            }
        }
    }

    void FreezeTorchAnim()
    {
        if (animator != null)
        {
            animator.speed = 0; // Stops animation playback
        }
    }

    IEnumerator UnfreezeAfterDelay()
    {
        yield return new WaitForSeconds(initDelay);

        if (animator != null)
        {
            animator.speed = 1;
        }
    }

    void EnableScript()
    {
        if (lightDetection != null) lightDetection.enabled = true;
    }
}

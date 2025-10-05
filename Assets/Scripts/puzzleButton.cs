using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Feedbacks;
using MrCloak.Light;

public class puzzleButton : MonoBehaviour
{
    public List<GameObject> puzzleDoors = new List<GameObject>();
    public List<GameObject> lights = new List<GameObject>();
    private List<GameObject> collisions = new List<GameObject>();
    public Animator animator;
    private MMF_Player rumbleFeedback;

    void Start()
    {
        rumbleFeedback = GameObject.Find("DoorFeedback").GetComponent<MMF_Player>();
    }


    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);
        animator.Play("Button Down");
        collisions.Add(collision.gameObject);
        if (rumbleFeedback)
            rumbleFeedback.PlayFeedbacks();
        // Debug.Log("Button Pressed");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().OpenDoors();
        }
        foreach (GameObject light in lights)
        {
            light.GetComponent<OnOffTorch>().TurnOffLight();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        collisions.Remove(collision.gameObject);
        if (collisions.Count > 0) return;

        animator.Play("Button Up");
        Debug.Log("List of all current collisions: " + collisions.Count);
        if (rumbleFeedback)
            rumbleFeedback.PlayFeedbacks();
        // Debug.Log("Button Released");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().CloseDoors();
        }
        foreach (GameObject light in lights)
        {
            light.GetComponent<OnOffTorch>().TurnOnLight();
        }
    }
}

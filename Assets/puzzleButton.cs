using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Feedbacks;

public class puzzleButton : MonoBehaviour
{
    public List<GameObject> puzzleDoors = new List<GameObject>();
    public Animator animator;
    public MMF_Player rumbleFeedback;

    void Start()
    {

    }


    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        animator.Play("Button Down");
        if(rumbleFeedback)
                    rumbleFeedback.PlayFeedbacks();
        // Debug.Log("Button Pressed");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().OpenDoors();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        animator.Play("Button Up");
        if(rumbleFeedback)
                    rumbleFeedback.PlayFeedbacks();
        // Debug.Log("Button Released");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().CloseDoors();
        }
    }
}

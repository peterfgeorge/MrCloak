using System.Collections.Generic;
using UnityEngine;

public class puzzleButton : MonoBehaviour
{
    public List<GameObject> puzzleDoors = new List<GameObject>();
    public Animator animator;

    void Start()
    {

    }


    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        animator.Play("Button Down");
        // Debug.Log("Button Pressed");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().OpenDoors();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        animator.Play("Button Up");
        // Debug.Log("Button Released");
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().CloseDoors();
        }
    }
}

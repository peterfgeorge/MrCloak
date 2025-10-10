using System.Collections.Generic;
using UnityEngine;

public class puzzleDoors : MonoBehaviour
{
    public Animator animator;

    public bool sidewaysDoor = false;
    public List<GameObject> thingsOpeningDoor = new List<GameObject>();
    public void Awake()
    {
        // Debug.Log($"PushBox Awake: {gameObject.name}");
    }

    public void OpenDoors(GameObject button)
    {
        if (!thingsOpeningDoor.Contains(button))
        {
            // Debug.Log(button + " opened the door");
            thingsOpeningDoor.Add(button);
            animator.SetBool("Open", true);
        }
    }

    public void CloseDoors(GameObject button)
    {
        if (thingsOpeningDoor.Contains(button))
            thingsOpeningDoor.Remove(button);
        if (thingsOpeningDoor.Count == 0)
        {
            animator.SetBool("Open", false);
            animator.SetBool("StartOpen", false);
        }
    }

    public void LeverDoor()
    {
        if (animator.GetBool("Open") == false)
        {
            animator.SetBool("Open", true);
        }
        else
        {
            animator.SetBool("Open", false);
            animator.SetBool("StartOpen", false);
        }
    }
}

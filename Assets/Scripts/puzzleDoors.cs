using System.Collections.Generic;
using UnityEngine;

public class puzzleDoors : MonoBehaviour
{
    public Animator animator;
    
    public bool sidewaysDoor = false;
    List<GameObject> thingsOpeningDoor = new List<GameObject>();

  public void OpenDoors(GameObject button)
    {
        thingsOpeningDoor.Add(button);
        animator.SetBool("Open", true);
    }

    public void CloseDoors(GameObject button)
    {
        if (thingsOpeningDoor.Contains(button))
            thingsOpeningDoor.Remove(button);
        if (thingsOpeningDoor.Count == 0)
        {
            animator.SetBool("Open", false);
        }
    }
}

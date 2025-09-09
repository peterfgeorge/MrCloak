using UnityEngine;


public class puzzleDoors : MonoBehaviour
{
    public Animator animator;
    
    public bool sidewaysDoor = false;

    public void OpenDoors()
    {
        if (sidewaysDoor)
        {
            animator.Play("Door Opening Sideways");         
            return;
        }
        else
        {
            animator.Play("Door Opening");
            return;
        }

    }

    public void CloseDoors()
    {
        if (sidewaysDoor)
        {
            animator.Play("Door Closing Sideways");
            return;
        }
        else
        {
            animator.Play("Door Closing");
            return;
        }
    }
}

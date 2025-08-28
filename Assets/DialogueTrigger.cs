using Ink.Parsed;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public TextAsset inkJSON;
    public bool triggerOnce = true;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DialogueManager.Instance.StartDialogue(inkJSON);
            if (triggerOnce)
            {
                Destroy(gameObject);
            }
        }
    }
}

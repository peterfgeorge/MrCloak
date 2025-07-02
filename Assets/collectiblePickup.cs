using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class collectiblePickup : MonoBehaviour
{
    [Header("UI Prompt Settings")]
    public CanvasGroup promptCanvasGroup; // Assign the canvas group of the UI prompt
    public TextMeshProUGUI promptText; // Assign your TMP text field
    public string message = "[E] Pick up Note";
    public float fadeDuration = 0.5f;

    [Header("Pickup Event")]
    public UnityEvent onPickup; // Drag functions into this in the inspector

    private bool isPlayerInRange = false;
    private bool isFading = false;

    private void Start()
    {
        GameObject gameSystems = GameObject.Find("Game Systems");
        Transform interactGroup = gameSystems.transform.Find("Canvas/Interact Group");
        promptCanvasGroup = interactGroup.GetComponent<CanvasGroup>();
        Transform promptTextTransform = interactGroup.Find("Interact Prompt");
        promptText = promptTextTransform.GetComponent<TextMeshProUGUI>();
        
        if (promptCanvasGroup != null)
        {
            promptCanvasGroup.alpha = 0f;
            promptCanvasGroup.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Picked up collectible: " + gameObject.name);
            HideCanvasGroup();
            onPickup?.Invoke();

        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            ShowPrompt();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            HidePrompt();
        }
    }

    private void ShowPrompt()
    {
        if (promptCanvasGroup == null) return;

        promptCanvasGroup.gameObject.SetActive(true);
        promptText.text = message;
        StopAllCoroutines();
        StartCoroutine(FadeCanvasGroup(promptCanvasGroup, 0f, 1f, fadeDuration));
    }

    private void HidePrompt()
    {
        if (promptCanvasGroup == null) return;

        StopAllCoroutines();
        StartCoroutine(FadeCanvasGroup(promptCanvasGroup, promptCanvasGroup.alpha, 0f, fadeDuration));
    }

    private System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float elapsed = 0f;
        cg.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        cg.alpha = to;

        if (to == 0f)
        {
            cg.gameObject.SetActive(false);
        }
    }

    private void HideCanvasGroup()
    {
        if (promptCanvasGroup != null)
        {
            promptCanvasGroup.alpha = 0f;
            promptCanvasGroup.gameObject.SetActive(false);
        }
    }
}

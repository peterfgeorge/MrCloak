using Febucci.UI;
using MrCloak.Elements;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class NoteUI : MonoBehaviour
    {
        public TMP_Text text;
        public Button closeButton;
        public CanvasGroup canvasGroup;

        private Note _note;
        private NoteGroupUI _group;

        private void Awake()
        {
            _group = gameObject.GetComponentInParent<NoteGroupUI>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.E) && gameObject.activeSelf)
            {
                Close();
                Debug.Log("Closed note");
            }
        }

        public void Close()
        {
            _group.SetLayoutHorizontal();
            gameObject.SetActive(false);
            NoteGroupUI.HideNote(_note);
            Time.timeScale = 1f;
        }

        public void EvaluateVisibility()
        {
            var parent = transform.parent;
            var childCount = parent.childCount;
            Transform lastChild;
            do
            {
                lastChild = parent.GetChild(childCount - 1);
                childCount--;
            }
            while (!lastChild.gameObject.activeSelf && childCount > 0);
            canvasGroup.interactable = transform == lastChild;
        }
    
        public void ShowNote(Note note)
        {
            _note = note;
            gameObject.SetActive(true);
            text.text = note.noteText;
            // EventSystem.current.SetSelectedGameObject(canvasGroup.GetComponentInChildren<Selectable>().gameObject);
            if (TryGetComponent(out TypewriterByCharacter typewriter))
            {
                // typewriter.ShowText(message);
                typewriter.StartShowingText();
            }
        }
    }
}
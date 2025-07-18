using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using MrCloak.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class NoteGroupUI : MonoBehaviour, ILayoutGroup
    {
        private static NoteGroupUI _instance;
        public NoteUI template;
        private List<NoteUI> _instances = new ();
    
        private float _changeTimer;
        private int _previousChildCount;
        private readonly List<Note> _shownNotes = new ();

        public void OnEnable()
        {
            if(_instance == null)
                _instance = this;
            else
                Destroy(gameObject);
        }

        private void OnDisable()
        {
            _instance = null;
        }
        public static bool IsNoteOnScreen(Note note)
        {
            return _instance._shownNotes.Contains(note);
        }

        public static void HideNote(Note note)
        {
            _instance._shownNotes.Remove(note);
        }
    
        public static void ShowNote(Note note)
        {
            if (_instance == null)
            {
                Debug.LogError("No note ui has been found.");
                return;
            }

            var freeNote = _instance._instances.FirstOrDefault(note => !note.gameObject.activeSelf);
            if (freeNote == null)
            {
                freeNote = Instantiate(_instance.template.gameObject, _instance.template.transform.parent).GetComponent<NoteUI>();
                _instance._instances.Add(freeNote);
            }
            freeNote.ShowNote(note);
            _instance._shownNotes.Add(note);
        }

        public void SetLayoutHorizontal()
        {
            var childCount = transform.childCount;
            var activeIndex = -1;
            for (var i = childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                if (child.gameObject.activeSelf)
                    activeIndex++;
                else
                    continue;
            
                if (activeIndex == 0)
                {
                    child.rotation = Quaternion.identity;
                    if(Application.isPlaying)
                        child.DORotate(Vector3.forward * 10, 0.5f).From();
                }
                else
                {
                    DOTween.Kill(child, true);
                    child.rotation = Quaternion.Euler(Vector3.forward * Mathf.Clamp(activeIndex * 10, 0, 30));
                }

                if (child.TryGetComponent(out NoteUI note))
                {
                    note.EvaluateVisibility();
                }
            }
            _previousChildCount = childCount;
        }

        public void SetLayoutVertical()
        {
        
        }
    }
}

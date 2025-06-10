using System;
using UnityEngine;

namespace DefaultNamespace.Elements
{
    public class NoteTrigger : MonoBehaviour
    {
        public Note note;
        public bool forceOneNoteInstanceOnScreen;
        public bool destroyOnPickup;

        public void ShowNote()
        {
            if (!forceOneNoteInstanceOnScreen || !NoteGroupUI.IsNoteOnScreen(note))
                NoteGroupUI.ShowNote(note);
            if (destroyOnPickup)
                Destroy(gameObject);
            Time.timeScale = 0f;
        }
    }
}

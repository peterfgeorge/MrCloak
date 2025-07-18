using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    [RequireComponent(typeof(Button))]
    public abstract class ButtonBehaviour : MonoBehaviour
    {
        public EventReference clickSfx;
        private Button _button;

        protected virtual void Awake()
        {
            _button = GetComponent<Button>();
        }

        protected virtual void OnEnable()
        {
            _button.onClick.AddListener(PlaySfx);
            _button.onClick.AddListener(ClickHandler);
        }

        protected virtual void OnDisable()
        {
            _button.onClick.RemoveListener(PlaySfx);
            _button.onClick.RemoveListener(ClickHandler);
        }

        private void PlaySfx()
        {
            RuntimeManager.PlayOneShot(clickSfx);
        }

        public abstract void ClickHandler();
    }
}
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    [RequireComponent(typeof(Button))]
    public class ContinueButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ClickHandler);
        }

        private void ClickHandler()
        {
            TransitionController.LoadWithTransition("Main Menu", "Game Scene").Forget();
        }
    }
}
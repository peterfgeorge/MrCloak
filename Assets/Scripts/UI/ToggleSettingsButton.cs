using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ToggleSettingsButton : ButtonBehaviour
    {
        public bool isSettings;
        public CanvasGroup mainMenu;
        public CanvasGroup settingsMenu;
        
        public override void ClickHandler()
        {
            ToggleSettings().Forget();
        }

        private async UniTaskVoid ToggleSettings()
        {
            if (isSettings)
            {
                await settingsMenu.DOFade(0, 0.3f);
                settingsMenu.gameObject.SetActive(false);
                mainMenu.gameObject.SetActive(true);
                mainMenu.alpha = 0f;
                await mainMenu.DOFade(1f, 0.3f);
                EventSystem.current.SetSelectedGameObject(mainMenu.GetComponentInChildren<Selectable>().gameObject);
            }
            else
            {
                await mainMenu.DOFade(0, 0.3f);
                settingsMenu.gameObject.SetActive(true);
                mainMenu.gameObject.SetActive(false);
                settingsMenu.alpha = 0f;
                await settingsMenu.DOFade(1f, 0.3f);
                EventSystem.current.SetSelectedGameObject(settingsMenu.GetComponentInChildren<Selectable>().gameObject);
            }
        }
    }
}
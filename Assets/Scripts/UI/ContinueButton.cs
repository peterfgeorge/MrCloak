using MrCloak.Saving;
using MrCloak.Utilities.Extensions;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class ContinueButton : ButtonBehaviour
    {
        public Selectable fallbackSelectable;
        public string overworld = "Scenes/Overworld";

        private void Start()
        {
            if (!SaveData.Active.data.isPlayerSavedData)
            {                
                gameObject.SetActive(false);
            
                var eventSystem = EventSystem.current;
                if (eventSystem != null && fallbackSelectable != null)
                {
                    eventSystem.SetSelectedGameObject(fallbackSelectable.gameObject);
                }
            }
        }

        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, overworld).DontAwait();
        }
    }
}
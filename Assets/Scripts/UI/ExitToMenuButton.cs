using MrCloak.Utilities.Extensions;
using UnityEngine;

namespace MrCloak.UI
{
    public class ExitToMenuButton : ButtonBehaviour
    {
        public string levelName = "Overworld";

        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, levelName).Then(() =>
            {
                Time.timeScale = 1f;
            }).DontAwait();
        }
    }
}
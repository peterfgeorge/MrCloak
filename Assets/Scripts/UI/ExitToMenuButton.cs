using DefaultNamespace;
using UnityEngine;
using Utilities;

namespace UI
{
    public class ExitToMenuButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene.name, "Main Menu").Then(() =>
            {
                Time.timeScale = 1f;
            }).DontAwait();
        }
    }
}
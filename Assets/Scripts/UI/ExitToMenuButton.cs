using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DefaultNamespace.UI
{
    public class ExitToMenuButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene.name, "Main Menu").ContinueWith(() =>
            {
                Time.timeScale = 1f;
            }).Forget();
        }
    }
}
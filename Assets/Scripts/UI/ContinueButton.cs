using DefaultNamespace;
using Utilities;

namespace UI
{
    public class ContinueButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, "Game Scene").DontAwait();
        }
    }
}
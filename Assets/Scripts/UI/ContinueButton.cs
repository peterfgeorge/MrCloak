using DefaultNamespace;
using Utilities;

namespace UI
{
    public class ContinueButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition("Main Menu", "Game Scene").DontAwait();
        }
    }
}
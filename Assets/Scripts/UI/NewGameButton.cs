using DefaultNamespace;
using Utilities;

namespace UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition("Main Menu", "Scenes/Level 1").DontAwait();
        }
    }
}
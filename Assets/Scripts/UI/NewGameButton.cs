using DefaultNamespace;
using Utilities;

namespace UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public string overworld = "Scenes/Overworld";
        
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, overworld).DontAwait();
        }
    }
}
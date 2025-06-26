using DefaultNamespace;
using Saving;
using Utilities;

namespace UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public string overworld = "Scenes/Overworld";
        
        public override void ClickHandler()
        {
            SaveSystem.NewGame();
            TransitionController.LoadWithTransition(gameObject.scene, overworld).DontAwait();
        }
    }
}
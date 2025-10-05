using MrCloak.Saving;
using MrCloak.Utilities.Extensions;

namespace MrCloak.UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public string introCutscene = "Scenes/Cutscenes/IntroCutscene";

        public override void ClickHandler()
        {
            SaveSystem.NewGame();
            TransitionController.LoadWithTransition(gameObject.scene, introCutscene, "Intro Transition").DontAwait();
        }
    }
}
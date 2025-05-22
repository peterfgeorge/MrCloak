using DefaultNamespace;
using Utilities;

namespace UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public AssetReferenceScene level1;
        
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, level1).DontAwait();
        }
    }
}
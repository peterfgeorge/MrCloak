using UnityEngine;
using Utilities;

namespace UI
{
    public class ResumeButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            HidePauseMenu().DontAwait();
        }

        private async Awaitable HidePauseMenu()
        {
            await PauseMenu.Instance.Toggle();
        }
    }
}
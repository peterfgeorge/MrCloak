using MrCloak.Utilities.Extensions;
using UnityEngine;

namespace MrCloak.UI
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
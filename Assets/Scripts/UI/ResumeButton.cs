using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace DefaultNamespace.UI
{
    public class ResumeButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            HidePauseMenu().Forget();
        }

        private async UniTaskVoid HidePauseMenu()
        {
            PauseMenu.Instance.Toggle().Forget();
        }
    }
}
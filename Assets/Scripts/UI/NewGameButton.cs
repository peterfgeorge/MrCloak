using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class NewGameButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition("Main Menu", "Scenes/Level 1").Forget();
        }
    }
}
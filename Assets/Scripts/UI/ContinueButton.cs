using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ContinueButton : ButtonBehaviour
    {
        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition("Main Menu", "Game Scene").Forget();
        }
    }
}
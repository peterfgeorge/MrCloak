using DefaultNamespace;
using UnityEngine;
using Utilities;
using System;

namespace UI
{
    public class ExitToMenuButton : ButtonBehaviour
    {
        public string levelName = "Overworld";

        public override void ClickHandler()
        {
            TransitionController.LoadWithTransition(gameObject.scene, levelName).Then(() =>
            {
                Time.timeScale = 1f;
            }).DontAwait();
        }
    }
}
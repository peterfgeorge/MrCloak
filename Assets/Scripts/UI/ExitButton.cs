using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class ExitButton : ButtonBehaviour
    {
        protected override void OnEnable()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
                gameObject.SetActive(false);
            base.OnEnable();
        }

        public override void ClickHandler()
        {
            Application.Quit();
        }
    }
}
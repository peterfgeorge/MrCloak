using UnityEngine;

namespace UI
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
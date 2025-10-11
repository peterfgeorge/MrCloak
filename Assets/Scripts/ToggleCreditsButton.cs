using MrCloak.Saving;
using MrCloak.Utilities.Extensions;
using UnityEngine;

namespace MrCloak.UI
{
    public class ToggleCreditsButton : ButtonBehaviour
    {
        public UICredits uICredits;
        void Start()
        {
            uICredits = FindFirstObjectByType<UICredits>().GetComponent<UICredits>();
        }
        public override void ClickHandler()
        {
            Debug.Log("HI");
            if(!uICredits.gameObject.activeSelf)
            {
                uICredits.FadeInCredits();
            } else
            {
                uICredits.FadeOutCredits();
            }
            
        }
    }
}
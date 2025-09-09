using System;
using UnityEngine;

namespace MrCloak.UI
{
    public class URL_Script : MonoBehaviour
    {
        public String url;
        public void OpenURL(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                Application.OpenURL(url);
            }
            else
            {
                Debug.LogWarning("Attempted to open an empty URL.");
            }
        }
    }
}

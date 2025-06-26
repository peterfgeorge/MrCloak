using System;
using UnityEngine;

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

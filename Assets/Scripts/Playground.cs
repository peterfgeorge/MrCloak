using System;
using Cysharp.Threading.Tasks;
using DefaultNamespace;
using Saving;
using UnityEngine;

public class Playground : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        SaveFile.Instance.Load(PlayerPrefsMemoryAdapter.Instance, "0");
        SaveFile.Instance.Write("testing", 1);
    }

    private void OnDisable()
    {
        SaveFile.Instance.Save(PlayerPrefsMemoryAdapter.Instance, "0");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

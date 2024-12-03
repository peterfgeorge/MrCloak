using Cysharp.Threading.Tasks;
using DefaultNamespace;
using UnityEngine;

public class Playground : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TransitionController.LoadWithTransition("MainMenu", "MainMenu").Forget();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

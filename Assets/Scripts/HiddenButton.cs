using UnityEngine;
using System.Collections.Generic;
using MrCloak.Light;

public class HiddenButton : MonoBehaviour
{
    public List<GameObject> puzzleDoors = new List<GameObject>();
    public List<GameObject> lights = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TriggerObjects()
    {
        foreach (GameObject door in puzzleDoors)
        {
            door.GetComponent<puzzleDoors>().OpenDoors(gameObject);
        }
        foreach (GameObject light in lights)
        {
            light.GetComponent<OnOffTorch>().TurnOffLight();
        }
    }
}

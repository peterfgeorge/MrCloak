using DiscordRPC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiscordRPCManager : MonoBehaviour
{
    private DiscordRpcClient client;

    void Start()
    {
        client = new DiscordRpcClient("1392607895912452197");
        client.Initialize();

        client.SetPresence(new RichPresence()
        {
            Details = "Sneaking through the labyrinth",
            //State = "Stealth mode",
            Timestamps = Timestamps.Now,
            Assets = new Assets()
            {
                LargeImageKey = "game_image",
                LargeImageText = "Cool Game"
            }
        });
        
        client.OnReady += (sender, e) =>
        {
            Debug.Log("Connected to Discord as " + e.User.Username);
        };
    }

    void OnApplicationQuit() {
        client.Dispose();
    }
}

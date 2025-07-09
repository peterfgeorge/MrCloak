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
            // State = "Stealth mode",
            Timestamps = Timestamps.Now,
            Assets = new Assets()
            {
                LargeImageKey = "mr_cloak748x896",
                LargeImageText = "Mr. Cloak"
            },
            Buttons = new DiscordRPC.Button[]
            {
                new DiscordRPC.Button()
                {
                    Label = "Wishlist on Steam",
                    Url = "https://store.steampowered.com/app/3695010/Mr_Cloak/"
                }
            },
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

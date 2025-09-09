using System;
using System.Linq;
using MrCloak.Utilities.Extensions;
using Steamworks;
using UnityEngine;

namespace MrCloak
{
    public class SteamIntegration : MonoBehaviour
    {
        public int appid = 3695010; //main 3695010, playtest 3825260
        public static SteamIntegration Instance;
    
        public void Awake()
        {
            if(!SteamClient.IsValid)
                SteamClient.Init(Convert.ToUInt32(appid));
#if !UNITY_EDITOR
        SteamClient.RestartAppIfNecessary(Convert.ToUInt32(appid));
#endif        
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void UnlockAchievement(string key)
        {
            if (!SteamClient.IsValid) return;
            SteamUserStats.Achievements.First(a => a.Identifier == key).Trigger();
            TryToStoreUntilSuccess().DontAwait();
        }

        private async Awaitable TryToStoreUntilSuccess()
        {
            while (!SteamUserStats.StoreStats())
                await AwaitableExtensions.Delay(60000);
        }
    }
}

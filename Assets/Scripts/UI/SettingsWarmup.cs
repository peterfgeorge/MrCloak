using UnityEngine;

namespace MrCloak.UI
{
    public class SettingsWarmup : MonoBehaviour
    {
        private void Awake()
        {
            foreach (var gameSetting in GetComponentsInChildren<GameSetting>(true))
            {
                gameSetting.LoadAndApply();
            }
        }
    }
}

using System;
using UnityEngine;

namespace UI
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

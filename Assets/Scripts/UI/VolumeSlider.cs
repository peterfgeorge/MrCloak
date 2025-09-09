using FMODUnity;
using MrCloak.Saving;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    [RequireComponent(typeof(Slider))]
    public class VolumeSlider : GameSetting
    {
        public string vcaPath;
        private Slider _slider;
        
        private void Awake() { 
            _slider = GetComponent<Slider>();
            _slider.onValueChanged.AddListener(SetVolume);
        }

        public void SetVolume(float volume)
        {
            RuntimeManager.GetVCA(vcaPath).setVolume(volume);
            if (_slider == null)
            {
                _slider = GetComponent<Slider>();
                _slider.SetValueWithoutNotify(volume);
            }
            else
            {
                switch (vcaPath)
                {
                    case "vca:/Master":
                        SaveData.Active.settings.masterVolume = volume;
                        break;
                    case "vca:/Music":
                        SaveData.Active.settings.musicVolume = volume;
                        break;
                    case "vca:/SFX":
                        SaveData.Active.settings.sfxVolume = volume;
                        break;
                    case "vca:/UI":
                        SaveData.Active.settings.uiVolume = volume;
                        break;
                }
            }
        }

        public override void LoadAndApply()
        {
            switch (vcaPath)
            {
                case "vca:/Master":
                    SetVolume(SaveData.Active.settings.masterVolume);
                    break;
                case "vca:/Music":
                    SetVolume(SaveData.Active.settings.musicVolume);
                    break;
                case "vca:/SFX":
                    SetVolume(SaveData.Active.settings.sfxVolume);
                    break;
                case "vca:/UI":
                    SetVolume(SaveData.Active.settings.uiVolume);
                    break;
            }
        }
    }
}

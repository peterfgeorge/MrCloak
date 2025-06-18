using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DefaultNamespace
{
    public class MusicWrapper : MonoBehaviour
    {
        public EventReference music;
        public string levelPath = "Level";
        private EventInstance _instance;
        public static MusicWrapper instance;
        private List<Scene> loadedLevels = new ();

        private void Start()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            instance = this;
            if (!_instance.isValid())
            {
                _instance = RuntimeManager.CreateInstance(music);
                _instance.start();
            }
            LargeHenchman.ChasingHenchmen.Clear();
        }

        private void Update()
        {
            loadedLevels.Clear();
            for (int i = 0; i < SceneManager.loadedSceneCount; i++)
            {
                loadedLevels.Add(SceneManager.GetSceneAt(i));
            }
            var maxLevelIndex = loadedLevels.Max(scene => scene.buildIndex);
            if (maxLevelIndex is > 4 or < 0)
            {
                RuntimeManager.StudioSystem.setParameterByNameWithLabel(levelPath, (LargeHenchman.ChasingHenchmen.Any() ? LevelMusic.DefaultChase : LevelMusic.Default).ToName());
            }
            else
            {
                RuntimeManager.StudioSystem.setParameterByNameWithLabel(levelPath, (LevelMusic.MainMenu).ToName());
            }
        }

        public enum LevelMusic
        {
            MainMenu = 0,
            PauseMenu,
            Default,
            DefaultChase
        }
    }

    public static class FmodBindings
    {
        public static string ToName(this MusicWrapper.LevelMusic level)
        {
            return level switch
            {
                MusicWrapper.LevelMusic.MainMenu => "Main Menu",
                MusicWrapper.LevelMusic.PauseMenu => "Pause Menu",
                MusicWrapper.LevelMusic.Default => "Default",
                MusicWrapper.LevelMusic.DefaultChase => "Default - Chase",
                _ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
            };
        }
    }
}
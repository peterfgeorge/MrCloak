using System;
using System.Collections;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DefaultNamespace
{
    public class MusicWrapper : MonoBehaviour
    {
        public MMSMPlaylist menuPlaylist;
        public MMSMPlaylist gamePlaylist;

        private IEnumerator Start()
        {
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            DontDestroyOnLoad(gameObject);
            yield return null;
            MMSMPlaylistManager.Instance.ChangePlaylistAndPlay(menuPlaylist);
        }

        private void OnDestroy()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        }

        private void OnActiveSceneChanged(Scene prev, Scene next)
        {
            Debug.Log($"{prev.name} {next.name}");
            if (prev.name == next.name) return;
            MMSMPlaylistManager.Instance.ChangePlaylistAndPlay(next.buildIndex == 0 ? menuPlaylist : gamePlaylist);
        }
    }
}
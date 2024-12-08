using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Saving
{
    public class PlayerPrefsMemoryAdapter : IMemoryAdapter
    {
        public static PlayerPrefsMemoryAdapter Instance = new();
        private List<string> _keys = new();
        
        private string SubPathToKey(string subPath)
        {
            return subPath/*.Replace('\\', '.').Replace('/', '.')*/;
        }
        
        public byte[] Read(string subPath)
        {
            return Convert.FromBase64String(PlayerPrefs.GetString(SubPathToKey(subPath)));
        }

        public void Write(string subPath, byte[] bytes)
        {
            Debug.Log("Saving");
            PlayerPrefs.SetString(SubPathToKey(subPath), Convert.ToBase64String(bytes));
            PlayerPrefs.Save();
        }

        public bool Delete(string subPath, bool directory = false)
        {
            var currentKey = SubPathToKey(subPath);
            var foundAnyKey = false;
            
            if (directory)
            {
                foreach (var key in _keys.Where(key => key.StartsWith(currentKey)))
                {
                    foundAnyKey |= PlayerPrefs.HasKey(key);
                    PlayerPrefs.DeleteKey(key);
                }

                _keys.RemoveAll(key => key.StartsWith(currentKey));
            }
            else
            {
                foundAnyKey = PlayerPrefs.HasKey(currentKey);
                PlayerPrefs.DeleteKey(currentKey);
            }

            return foundAnyKey;
        }

        public bool Exists(string subPath, bool directory = false)
        {
            return directory ? _keys.Any(key => key.StartsWith(SubPathToKey(subPath))) : PlayerPrefs.HasKey(SubPathToKey(subPath));
        }

        public string[] List(string subPath, bool directories = false)
        {
            return _keys.Where(key => key.StartsWith(SubPathToKey(subPath))).ToArray();
        }

        public void CreateDirectory(string subPath)
        {
            throw new System.NotImplementedException();
        }
    }
}
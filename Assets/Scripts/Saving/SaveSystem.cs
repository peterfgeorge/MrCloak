using System;
using System.IO;
using System.Linq;
using System.Text;
using DefaultNamespace;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Collections.LowLevel.Unsafe.NotBurstCompatible;
using Unity.Serialization.Binary;
using Unity.Serialization.Json;
using UnityEngine;

namespace Saving
{
    public class SaveSystem : MonoBehaviour
    {
        public SaveData defaultModel;
        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "save.json");
        private static bool _eventRegistered;

        public static SaveSystem instance;
        
        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            Load();
            
            if(!_eventRegistered)
                Application.wantsToQuit += SaveOnQuit;
            _eventRegistered = true;
        }

        private bool SaveOnQuit()
        {
            _eventRegistered = false;
            Application.wantsToQuit -= SaveOnQuit;
            // Save();
            return true;
        }

        public void Load()
        {
            if(SaveData.Active != null)
                Destroy(SaveData.Active);
            
            SaveData.Active = defaultModel != null ? Instantiate(defaultModel) : ScriptableObject.CreateInstance<SaveData>();

            if (PlayerPrefs.HasKey("mrcloak"))
            {
                JsonSerialization.FromJsonOverride(Encoding.UTF8.GetString(Convert.FromBase64String(PlayerPrefs.GetString("mrcloak"))), ref SaveData.Active.data);
            }
            // unsafe
            // {
            //     if (!File.Exists(SaveFilePath)) return;
            //     var array = File.ReadAllBytes(SaveFilePath);
            //     if (array.Length == 0) return;
            //     try
            //     {
            //         // var reader = new UnsafeAppendBuffer.Reader(UnsafeUtility.PinGCArrayAndGetDataAddress(array, out var gcHandle), array.Length);
            //         // SaveData.Active.data = BinarySerialization.FromBinary<SaveData.Data>(&reader);
            //         // UnsafeUtility.ReleaseGCObject(gcHandle);
            //         JsonSerialization.FromJsonOverride(new FileInfo(SaveFilePath), ref SaveData.Active.data);
            //     }
            //     catch (Exception e)
            //     {
            //         Debug.LogException(e);
            //     }
            // }

            EnsureTheresDefaultSave();
        }

        private void EnsureTheresDefaultSave()
        {
            if(SaveData.Active == null)
                SaveData.Active = defaultModel != null ? Instantiate(defaultModel) : ScriptableObject.CreateInstance<SaveData>();
            
            SaveData.Active.Modify(data =>
            {
                foreach (var node in defaultModel.data.revealedNodes)
                {
                    if(!data.revealedNodes.Contains(node))
                        data.revealedNodes.Add(node);
                }

                return data;
            });
        }

        public void Save()
        {
            EnsureTheresDefaultSave();

            // unsafe
            // {
            //     using var stream = new UnsafeAppendBuffer(UnsafeUtility.SizeOf<SaveData.Data>(), UnsafeUtility.AlignOf<SaveData.Data>(), Allocator.Temp);
            //     BinarySerialization.ToBinary(&stream, SaveData.Active.data);
            //     var array = (&stream)->ToBytesNBC();
            //     File.WriteAllBytes(SaveFilePath, array);
            // }

            var json = JsonSerialization.ToJson(SaveData.Active.data, new JsonSerializationParameters() { });
            // Debug.Log(json);
            // File.WriteAllBytes(SaveFilePath, Encoding.UTF8.GetBytes(json));
            PlayerPrefs.SetString("mrcloak", Convert.ToBase64String(Encoding.UTF8.GetBytes(json)));
            PlayerPrefs.Save();
        }
    }
}

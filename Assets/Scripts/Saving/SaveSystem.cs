using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using MrCloak.Overworld;
using Sirenix.OdinInspector;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Collections.LowLevel.Unsafe.NotBurstCompatible;
using Unity.Serialization.Binary;
using UnityEngine;

namespace MrCloak.Saving
{
    [DefaultExecutionOrder(-1000)]
    public class SaveSystem : MonoBehaviour
    {
        public SaveData defaultModel;
        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "save.bin");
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

            if (!_eventRegistered)
                Application.wantsToQuit += SaveOnQuit;
            _eventRegistered = true;
        }

        private bool SaveOnQuit()
        {
            _eventRegistered = false;
            Application.wantsToQuit -= SaveOnQuit;
            Save();
            return true;
        }

        [ContextMenu("Unlock All")]
        public void UnlockAll()
        {
            SaveData.Active.data.revealedNodes.AddRange(OverworldUINode.allNodes.Select(node => node.node.id).Except(SaveData.Active.data.revealedNodes));
        }

        public void Load()
        {
            if(SaveData.Active != null)
                Destroy(SaveData.Active);
            
            SaveData.Active = defaultModel != null ? Instantiate(defaultModel) : ScriptableObject.CreateInstance<SaveData>();

            // if (PlayerPrefs.HasKey("mrcloak"))
            // {
            //     JsonSerialization.FromJsonOverride(Encoding.UTF8.GetString(Convert.FromBase64String(PlayerPrefs.GetString("mrcloak"))), ref SaveData.Active.data);
            // }
            unsafe
            {
                if (File.Exists(SaveFilePath))
                {
                    var array = File.ReadAllBytes(SaveFilePath);
                    if (array.Length == 0) return;
                    try
                    {
                        var reader = new UnsafeAppendBuffer.Reader(UnsafeUtility.PinGCArrayAndGetDataAddress(array, out var gcHandle), array.Length);
                        var wrapper = BinarySerialization.FromBinary<DataWrapper>(&reader);
                        SaveData.Active.data = wrapper.data;
                        SaveData.Active.settings = wrapper.settings;
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                }
            }

            EnsureTheresDefaultSave();
        }

        private void EnsureTheresDefaultSave()
        {
            if(SaveData.Active == null)
                SaveData.Active = defaultModel != null ? Instantiate(defaultModel) : ScriptableObject.CreateInstance<SaveData>();
            
            //Add all default nodes
            foreach (var node in defaultModel.data.revealedNodes)
            {
                if(!SaveData.Active.data.revealedNodes.Contains(node))
                    SaveData.Active.data.revealedNodes.Add(node);
            }
        }

        public void Save(bool auto = true)
        {
            SaveData.Active.data.isPlayerSavedData |= !auto;
            EnsureTheresDefaultSave();

            unsafe
            {
                using var stream = new UnsafeAppendBuffer(Marshal.SizeOf<DataWrapper>(), UnsafeUtility.AlignOf<DataWrapper>(), Allocator.Temp);
                BinarySerialization.ToBinary(&stream, new DataWrapper(SaveData.Active.data, SaveData.Active.settings));
                var array = (&stream)->ToBytesNBC();
                File.WriteAllBytes(SaveFilePath, array);
            }

            // var json = JsonSerialization.ToJson(SaveData.Active.data, new JsonSerializationParameters() { });
            // Debug.Log(json);
            // File.WriteAllBytes(SaveFilePath, Encoding.UTF8.GetBytes(json));
            // PlayerPrefs.SetString("mrcloak", Convert.ToBase64String(Encoding.UTF8.GetBytes(json)));
            // PlayerPrefs.Save();
        }

        public static void NewGame()
        {
            if (instance == null) throw new Exception("SaveSystem is not present");
            Destroy(SaveData.Active);
            SaveData.Active = instance.defaultModel != null ? Instantiate(instance.defaultModel) : ScriptableObject.CreateInstance<SaveData>();
        }
    }
}

using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Saving
{
    public class StandaloneMemoryAdapter : IMemoryAdapter
    {
        public static StandaloneMemoryAdapter Instance = new();
        
        public byte[] Read(string subPath)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);
            if (!File.Exists(path))
                return Array.Empty<byte>();
            return File.ReadAllBytes(path);
        }

        public void Write(string subPath, byte[] bytes)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);
            var parentPath = Path.GetDirectoryName(path)!;
            
            if(!Directory.Exists(parentPath))
                Directory.CreateDirectory(parentPath);
            File.WriteAllBytes(path, bytes);
        }

        public bool Delete(string subPath, bool directory = false)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);
            var success = Exists(path) || Exists(path, true);
            
            if(directory)
                Directory.Delete(path, true);
            else
                File.Delete(path);

            return success;
        }

        public bool Exists(string subPath, bool directory = false)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);
            if (directory)
                return Directory.Exists(path);
            return File.Exists(path);
        }

        public string[] List(string subPath, bool directories = false)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);

            if (!Directory.Exists(path)) return Array.Empty<string>();
            
            if (directories)
                return Directory.GetDirectories(path).Select(p => Path.GetRelativePath(path, p)).ToArray();
            return Directory.GetFiles(path).Select(p => Path.GetRelativePath(path, p)).ToArray();
        }

        public void CreateDirectory(string subPath)
        {
            var path = Path.Combine(Application.persistentDataPath, subPath);

            Directory.CreateDirectory(path);
        }
    }
}
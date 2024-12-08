using System.Text;
using Unity.Serialization.Json;

namespace Saving
{
    public interface IMemoryAdapter
    {
        public byte[] Read(string subPath);
        public void Write(string subPath, byte[] bytes);
        public string ReadText(string subPath) => Encoding.UTF8.GetString(Read(subPath));
        public void WriteText(string subPath, string text) => Write(subPath, Encoding.UTF8.GetBytes(text));
        public T ReadObject<T>(string subPath, T defaultValue = default) => JsonSerialization.TryFromJson<T>(ReadText(subPath), out var value, out _) ? value : defaultValue;
        public void WriteObject<T>(string subPath, T value) => WriteText(subPath, JsonSerialization.ToJson(value));
        public bool Delete(string subPath, bool directory = false);
        public bool Exists(string subPath, bool directory = false);
        public string[] List(string subPath, bool directories = false);
        public void CreateDirectory(string subPath);
    }
}
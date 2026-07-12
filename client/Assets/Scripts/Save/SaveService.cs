using System.IO;
using Newtonsoft.Json;

namespace Game.Save
{
    /// <summary>
    /// Reads/writes SaveData as JSON on disk. Takes a plain directory path so it is
    /// testable outside Unity; the Unity-side call site passes Application.persistentDataPath.
    /// This is the single seam Milestone 2 will swap for API calls to the backend.
    /// </summary>
    public class SaveService
    {
        private readonly string _filePath;

        public SaveService(string directoryPath, string fileName = "save.json")
        {
            Directory.CreateDirectory(directoryPath);
            _filePath = Path.Combine(directoryPath, fileName);
        }

        public bool SaveExists => File.Exists(_filePath);

        public void Save(SaveData data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public SaveData Load()
        {
            if (!File.Exists(_filePath)) return null;
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<SaveData>(json);
        }
    }
}

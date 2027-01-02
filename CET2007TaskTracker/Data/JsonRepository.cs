using System.Text.Json;

namespace CET2007TaskTracker.Data
{
    public class JsonRepository<T>
    {
        private readonly string _filePath;

        public JsonRepository(string filePath)
        {
            _filePath = filePath;
        }

        public void Save(List<T> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_filePath, json);
        }

        public List<T> Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<T>();

                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<T>();

                return JsonSerializer.Deserialize<List<T>>(json)
                    ?? new List<T>();
            }
            catch (JsonException)
            {
                return new List<T>();
            }
            catch (IOException)
            {
                return new List<T>();
            }
        }
    }
}
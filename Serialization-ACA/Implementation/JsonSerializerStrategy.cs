using System.Text.Json;
using Serialization_ACA.Abstraction;

namespace Serialization_ACA.Implementation;

public class JsonSerializerStrategy : ISerializerStrategy
{
    private readonly JsonSerializerOptions _options;

    public JsonSerializerStrategy()
    {
        _options = new JsonSerializerOptions
            { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };
    }

    public void Serialize<T>(T data, Stream stream)
    {
        using (StreamWriter writer = new StreamWriter(stream))
        {
            string json = JsonSerializer.Serialize(data, _options);
            writer.Write(json);
        }
    }

    public T Deserialize<T>(Stream stream)
    {
        using (StreamReader reader = new StreamReader(stream))
        {
            string json = reader.ReadToEnd();
            return JsonSerializer.Deserialize<T>(json, _options);
        }
    }
}
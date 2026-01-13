using Serialization_ACA.Abstraction;
using Serialization_ACA.Implementation;

namespace Serialization_ACA.Factory;

public static class SerializerFactory
{
    public static ISerializerStrategy Create(string type)
    {
        return type.ToLower() switch
        {
            "json" => new JsonSerializerStrategy(),
            "xml" => new XmlSerializerStrategy(),
            _ => throw new ArgumentException("Invalid serializer type")
        };
    }
}
using System.Xml.Serialization;
using Serialization_ACA.Abstraction;

namespace Serialization_ACA.Implementation;

public class XmlSerializerStrategy : ISerializerStrategy
{
    public void Serialize<T>(T data, Stream stream)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        serializer.Serialize(stream, data);
    }

    public T Deserialize<T>(Stream stream)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));
        return (T)serializer.Deserialize(stream);
    }
}
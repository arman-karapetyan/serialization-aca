namespace Serialization_ACA.Abstraction;

public interface ISerializerStrategy
{
    void Serialize<T>(T data, Stream stream);
    T Deserialize<T>(Stream stream);
}
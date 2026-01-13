namespace Serialization_ACA.Abstraction;

public interface IStreamProvider
{
    Stream OpenWrite(string path);
    Stream OpenRead(string path);
}
using Serialization_ACA.Abstraction;

namespace Serialization_ACA.Implementation;

public class FileStreamProvider : IStreamProvider
{
    public Stream OpenWrite(string path)
    {
        return new FileStream(path, FileMode.Create, FileAccess.Write);
    }

    public Stream OpenRead(string path)
    {
        return new FileStream(path, FileMode.Open, FileAccess.Read);
    }
}
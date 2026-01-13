namespace Serialization_ACA.Abstraction;

public class Storage<TData>
{
    private readonly ISerializerStrategy _serializer;
    private readonly IStreamProvider _streamProvider;

    public Storage(ISerializerStrategy serializer, IStreamProvider streamProvider)
    {
        _serializer = serializer;
        _streamProvider = streamProvider;
    }

    public void Save(TData data, string path)
    {
        using (Stream stream = _streamProvider.OpenWrite(path))
        {
            _serializer.Serialize(data, stream);
        }
    }

    public TData Load(string path)
    {
        using (Stream stream = _streamProvider.OpenRead(path))
        {
            return _serializer.Deserialize<TData>(stream);
        }
    }
}
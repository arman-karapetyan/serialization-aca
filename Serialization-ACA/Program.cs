using Serialization_ACA.Abstraction;
using Serialization_ACA.Factory;
using Serialization_ACA.Implementation;
using Serialization_ACA.Models;

namespace Serialization_ACA;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please choose serializer type: json or xml");
        var serializerType = Console.ReadLine();
        ISerializerStrategy serializer = SerializerFactory.Create(serializerType);
        IStreamProvider streamProvider = new FileStreamProvider();

        Storage<User> userStorage = new Storage<User>(serializer, streamProvider);

        string fileName = $"user.{serializerType}";

        User user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Name = "John",
            Age = 25,
            Gender = "Male"
        };

        userStorage.Save(user, fileName);

        User loadedUser = userStorage.Load(fileName);
        Console.WriteLine(loadedUser);
    }
}
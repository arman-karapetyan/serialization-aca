namespace Serialization_ACA.Models;

public class User
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public override string ToString()
    {
        return $"{nameof(Id)}: {Id}\n{nameof(Name)}: {Name}\n{nameof(Age)}: {Age}\n{nameof(Gender)}: {Gender}";
    }
}
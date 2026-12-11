using Program.Classes;

namespace Program.Interfaces
{
    public interface IPerson
    {
        string Name { get; }
        Hobby Hobby { get; }
        string Reaction { get; }
    }
}
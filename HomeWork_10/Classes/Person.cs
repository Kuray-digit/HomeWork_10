using Program.Interfaces;

namespace Program.Classes
{
    public class Person : IPerson
    {
        public string Name { get; private set; }
        public Hobby Hobby { get; private set; }
        public string Reaction { get; private set; }

        public Person(string name, Hobby hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }

        public override string ToString()
        {
            return $"{Name} — увлечение: {Hobby}";
        }
    }
}
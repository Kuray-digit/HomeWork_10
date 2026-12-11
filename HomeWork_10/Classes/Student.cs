using Program.Interfaces;

namespace Program.Classes
{
    public class Student : IStudent
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Group { get; private set; }

        public Student(int id, string name, string group)
        {
            Id = id;
            Name = name;
            Group = group;
        }

        public override string ToString()
        {
            return $"{Id}. {Name} (группа: {Group})";
        }
    }
}
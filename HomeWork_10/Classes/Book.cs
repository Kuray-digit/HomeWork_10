using Program.Interfaces;

namespace Program.Classes
{
    public class Book : IBook
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string Publisher { get; private set; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"Название: {Title}, Автор: {Author}, Издательство: {Publisher}";
        }
    }
}
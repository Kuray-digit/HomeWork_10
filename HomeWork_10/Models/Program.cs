using System;
using Program.Classes;

namespace Program.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book[] books =
            {
                new Book("Война и мир", "Лев Толстой", "Эксмо"),
                new Book("Преступление и наказание", "Федор Достоевский", "АСТ"),
                new Book("Мастер и Маргарита", "Михаил Булгаков", "Азбука"),
                new Book("Евгений Онегин", "Александр Пушкин", "Эксмо")
            };

            BookCollection collection = new BookCollection(books);

            Console.WriteLine("Исходный список книг:");
            collection.ShowBooks();

            Console.WriteLine("\nСортировка по названию:");
            collection.Sort(BookCollection.CompareByTitle);
            collection.ShowBooks();

            Console.WriteLine("\nСортировка по автору:");
            collection.Sort(BookCollection.CompareByAuthor);
            collection.ShowBooks();

            Console.WriteLine("\nСортировка по издательству:");
            collection.Sort(BookCollection.CompareByPublisher);
            collection.ShowBooks();

            Console.ReadKey();
        }
    }
}
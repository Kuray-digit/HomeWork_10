using System;
using Program.Interfaces;

namespace Program.Classes
{
    public delegate int BookComparison(Book book1, Book book2);

    public class BookCollection
    {
        private Book[] books;

        public BookCollection(Book[] books)
        {
            this.books = books;
        }

        public void Sort(BookComparison comparison)
        {
            Array.Sort(books, (book1, book2) => comparison(book1, book2));
        }

        public static int CompareByTitle(Book book1, Book book2)
        {
            return string.Compare(
                book1.Title,
                book2.Title,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public static int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(
                book1.Author,
                book2.Author,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public static int CompareByPublisher(Book book1, Book book2)
        {
            return string.Compare(
                book1.Publisher,
                book2.Publisher,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public void ShowBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }
    }
}
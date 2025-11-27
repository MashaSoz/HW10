using System;
using TUMAKOV.DELEGATES;

namespace TUMAKOV.CLASS
{
    public class BookContainer
    {
        private Book[] books;

        public BookContainer(Book[] bookArray)
        {
            books = bookArray;
        }

        public void SortBooks(BookComparison comparison)
        {
            Array.Sort(books, (b1, b2) => comparison(b1, b2));
        }

        public void PrintBooks()
        {
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine();
        }
    }
}

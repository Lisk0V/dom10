using System.ComponentModel;
using tymakov.Classes;

namespace tymakov
{
     class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[]
            {
                new Book("Преступление и наказание","Достоевский","Альпина"),
                new Book("Капитанская дочка","Пушкин","ФГОС"),
                new Book("Вельд","Брэдбэри","Просвещение"),
                new Book("Улыбка","Брэдбэри","Альпина")

            };

            BookCollect collect = new BookCollect(books);

            Console.WriteLine("\nСортировка по названию:");
            collect.SortBooks(CompareByTitle);
            collect.PrintBooks();

            Console.WriteLine("\nСортировка по автору:");
            BookCollect.BookComparison authorComparison = new BookCollect.BookComparison(CompareByAuthor);
            collect.SortBooks(authorComparison);
            collect.PrintBooks();
          
            Console.WriteLine("\nСортировка по издательству:");
            collect.SortBooks(CompareByPublisher);
            collect.PrintBooks();



        }

        static int CompareByTitle(Book book1, Book book2)
        {
            return string.Compare(book1.Title, book2.Title);
        }

        static int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author);
        }

        static int CompareByPublisher(Book book1, Book book2)
        {
            return string.Compare(book1.Publisher, book2.Publisher);
        }

    }
}
namespace tymakov.Classes
{
    internal class BookCollect
    {
        private Book[] books;

        public delegate int BookComparison(Book book1, Book book2);

        public BookCollect(Book[] bookArray)
        {
            books = bookArray;
        }

        public void SortBooks(BookComparison comparison)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
        public void PrintBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }
    }
}

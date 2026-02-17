namespace LibrarySystem
{
    public class Library
    {
        private Book[] books = new Book[100];
        private int count = 0;

        public void AddBook(Book book)
        {
            if (count < books.Length)
            {
                books[count++] = book;
                Console.WriteLine("Book added successfully.");
            }
            else
            {
                Console.WriteLine("Library is full.");
            }
        }

        public void ViewBooks()
        {
            if (count == 0)
            {
                Console.WriteLine("No books available.");
                return;
            }

            for (int i = 0; i < count; i++)
                books[i].DisplayBookInfo();
        }

        public Book? SearchBook(string title)
        {
            for (int i = 0; i < count; i++)
            {
                if (books[i].Title.Equals(title,
                    StringComparison.OrdinalIgnoreCase))
                    return books[i];
            }
            return null;
        }

        public void DeleteBook(string title)
        {
            for (int i = 0; i < count; i++)
            {
                if (books[i].Title.Equals(title,
                    StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < count - 1; j++)
                        books[j] = books[j + 1];

                    books[--count] = null;
                    Console.WriteLine("Book deleted.");
                    return;
                }
            }
            Console.WriteLine("Book not found.");
        }

        public void UpdateBook(string title)
        {
            Book book = SearchBook(title);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.Write("New Title: ");
            book.Title = Console.ReadLine();

            Console.Write("New Author: ");
            book.Author = Console.ReadLine();

            Console.Write("New ISBN: ");
            book.ISBN = Console.ReadLine();

            Console.WriteLine("Book updated successfully.");
        }
    }
}

namespace LibrarySystem
{
    public class Student : User
    {
        public Student(string name, int id)
            : base(name, id) { }

        public void BorrowBook(Library library)
        {
            Console.Write("Enter title to borrow: ");
            string title = Console.ReadLine();

            Book book = library.SearchBook(title);

            if (book != null)
                book.BorrowBook();
            else
                Console.WriteLine("Book not found.");
        }

        public void ReturnBook(Library library)
        {
            Console.Write("Enter title to return: ");
            string title = Console.ReadLine();

            Book book = library.SearchBook(title);

            if (book != null)
                book.ReturnBook();
            else
                Console.WriteLine("Book not found.");
        }
    }
}

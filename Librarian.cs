namespace LibrarySystem
{
    public class Librarian : User
    {
        public Librarian(string name, int id)
            : base(name, id) { }

        public void AddBook(Library library)
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Author: ");
            string author = Console.ReadLine();

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();

            library.AddBook(new Book(title, author, isbn));
        }

        public void DeleteBook(Library library)
        {
            Console.Write("Enter title to delete: ");
            library.DeleteBook(Console.ReadLine());
        }

        public void UpdateBook(Library library)
        {
            Console.Write("Enter title to update: ");
            library.UpdateBook(Console.ReadLine());
        }
    }
}

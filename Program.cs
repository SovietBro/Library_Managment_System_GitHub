namespace LibrarySystem
{
    class Program
    {
        static void Main()
        {
            Library library = new Library();

            while (true)
            {
                Console.WriteLine("\nSelect Role:");
                Console.WriteLine("1. Librarian");
                Console.WriteLine("2. Student");
                Console.WriteLine("3. Exit");

                string choice = Console.ReadLine();

                if (choice == "1")
                    LibrarianMenu(new Librarian("Admin", 1), library);
                else if (choice == "2")
                    StudentMenu(new Student("User", 2), library);
                else if (choice == "3")
                    break;
            }
        }

        static void LibrarianMenu(Librarian librarian, Library library)
        {
            while (true)
            {
                Console.WriteLine("\n--- Librarian Menu ---");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. Update Book");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": librarian.AddBook(library); break;
                    case "2": library.ViewBooks(); break;
                    case "3": librarian.UpdateBook(library); break;
                    case "4": librarian.DeleteBook(library); break;
                    case "5": return;
                }
            }
        }

        static void StudentMenu(Student student, Library library)
        {
            while (true)
            {
                Console.WriteLine("\n--- Student Menu ---");
                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Borrow Book");
                Console.WriteLine("3. Return Book");
                Console.WriteLine("4. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": library.ViewBooks(); break;
                    case "2": student.BorrowBook(library); break;
                    case "3": student.ReturnBook(library); break;
                    case "4": return;
                }
            }
        }
    }
}

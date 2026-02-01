using LibraryManagementExtended.Service;
using LibraryManagementExtended.Model;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended
{
    class Program
    {
        // This is the "library" variable. It must be inside the class.
        private static LibraryService library = new LibraryService();

        static void Main(string[] args)
        {
            library.LoadData(); // Load files at start

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n1. Add Book\n2. Add Magazine\n3. Add Newspaper\n4. List Items\n5. Exit");
                Console.Write("Select: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ExecuteAddBook(); break;
                        case "2": ExecuteAddMagazine(); break;
                        case "3": ExecuteAddNewspaper(); break;
                        case "4": library.DisplayAllItems(); break;
                        case "5": exit = true; break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static void ExecuteAddBook()
        {
            Console.Write("Title: "); string t = Console.ReadLine();
            Console.Write("Publisher: "); string p = Console.ReadLine();
            Console.Write("Year: "); int y = int.Parse(Console.ReadLine());
            Console.Write("Author: "); string a = Console.ReadLine();

            library.AddItem(new Book(t, p, y, a));
        }

        static void ExecuteAddMagazine()
        {
            Console.Write("Title: "); string t = Console.ReadLine();
            Console.Write("Publisher: "); string p = Console.ReadLine();
            Console.Write("Year: "); int y = int.Parse(Console.ReadLine());
            Console.Write("Issue: "); int i = int.Parse(Console.ReadLine());

            library.AddItem(new Magazine(t, p, y, i));
        }

        static void ExecuteAddNewspaper()
        {
            Console.Write("Title: "); string t = Console.ReadLine();
            Console.Write("Publisher: "); string p = Console.ReadLine();
            Console.Write("Year: "); int y = int.Parse(Console.ReadLine());
            Console.Write("Editor: "); string e = Console.ReadLine();

            library.AddItem(new Newspaper(t, p, y, e));
        }
    }
}
using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.Utilities;

namespace LibraryManagementExtended.Model
{
    public class Book : LibraryItemBase
    {
        public string Author { get; set; }
        public Book() { }
        public Book(string title, string publisher, int year, string author)
        {
            Title = title;
            Publisher = publisher;
            PublicationYear = year;
            Author = author;
        }
        public override void DisplayInfo()
        {
            Helper.TypeWriter($"[Book] Title: {Title}, Author: {Author}");
        }
    }
}
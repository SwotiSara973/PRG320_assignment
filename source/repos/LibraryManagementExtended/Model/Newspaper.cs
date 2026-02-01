using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.Utilities;

namespace LibraryManagementExtended.Model
{
    public class Newspaper : LibraryItemBase
    {
        public string Editor { get; set; }
        public Newspaper() { }
        public Newspaper(string title, string publisher, int year, string editor)
        {
            Title = title;
            Publisher = publisher;
            PublicationYear = year;
            Editor = editor;
        }
        public override void DisplayInfo()
        {
            Helper.TypeWriter($"[Newspaper] Title: {Title}, Editor: {Editor}");
        }
    }
}
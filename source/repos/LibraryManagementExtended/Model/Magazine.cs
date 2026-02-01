using LibraryManagementExtended.Abstraction;
using LibraryManagementExtended.Utilities;

namespace LibraryManagementExtended.Model
{
    public class Magazine : LibraryItemBase
    {
        public int IssueNumber { get; set; }
        public Magazine() { }
        public Magazine(string title, string publisher, int year, int issueNumber)
        {
            Title = title;
            Publisher = publisher;
            PublicationYear = year;
            IssueNumber = issueNumber;
        }
        public override void DisplayInfo()
        {
            Helper.TypeWriter($"[Magazine] Title: {Title}, Issue: {IssueNumber}");
        }
    }
}
using LibraryManagementExtended.Interface;

namespace LibraryManagementExtended.Abstraction
{
    public abstract class LibraryItemBase : ILibraryItem
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public int PublicationYear { get; set; }
        public abstract void DisplayInfo();
    }
}
using ASSIGNMENT_WEEK3.CustomExceptions;

namespace ASSIGNMENT_WEEK3.Models
{
    public abstract class Item
    {
        private string _title;
        private string _publisher;
        private string _publicationYear;

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new InvalidItemDataException("Title is null");
                if (value.Length < 5) throw new InvalidItemDataException("Title too short");
                if (!char.IsUpper(value[0])) throw new InvalidItemDataException("Title must be Capitalized");
                _title = value;
            }
        }

        public string Publisher
        {
            get { return _publisher; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new InvalidItemDataException("Publisher is null");
                if (value.Length < 6) throw new InvalidItemDataException("Publisher too short");
                if (!char.IsUpper(value[0])) throw new InvalidItemDataException("Publisher must be Capitalized");
                _publisher = value;
            }
        }

        public string PublicationYear
        {
            get { return _publicationYear; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 4)
                    throw new InvalidItemDataException("Year must be exactly 4 digits");
                _publicationYear = value;
            }
        }

        public virtual void DisplayItems()
        {
            Console.WriteLine($"Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
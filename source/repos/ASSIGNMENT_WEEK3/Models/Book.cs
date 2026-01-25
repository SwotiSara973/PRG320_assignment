namespace ASSIGNMENT_WEEK3.Models
{
    public class Book : Item
    {
        private string _author;

        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new Exception("Author is null");
                if (value.Length < 5) throw new Exception("Author name too short");
                if (!char.IsUpper(value[0])) throw new Exception("Author must be Capitalized");
                _author = value;
            }
        }

        public override void DisplayItems()
        {
            Console.WriteLine($"[Book] Title: {Title}, Author: {Author}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
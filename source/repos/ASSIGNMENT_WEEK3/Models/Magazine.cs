namespace ASSIGNMENT_WEEK3.Models
{
    public class Magazine : Item
    {
        private string _issueNumber;

        public string IssueNumber
        {
            get { return _issueNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new Exception("Issue number is null");
                _issueNumber = value;
            }
        }

        public override void DisplayItems()
        {
            Console.WriteLine($"[Magazine] Title: {Title}, Issue: {IssueNumber}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
namespace ASSIGNMENT_WEEK3.CustomExceptions
{
    // This allows us to throw specific errors for our library data
    public class InvalidItemDataException : Exception
    {
        public InvalidItemDataException(string message) : base(message)
        {
        }
    }
}
using ASSIGNMENT_WEEK3.Models;

namespace ASSIGNMENT_WEEK3.Service
{
    public class LibraryService
    {
        private List<Item> _items = new List<Item>();

        public void AddItem(Item newItem)
        {
            // Duplicate Check Logic
            foreach (var existingItem in _items)
            {
                if (existingItem.Title == newItem.Title &&
                    existingItem.Publisher == newItem.Publisher)
                {
                    throw new Exception("Duplicate item found! This title and publisher already exist.");
                }
            }
            _items.Add(newItem);
            Console.WriteLine($"Successfully added: {newItem.Title}");
        }

        public void DisplayAll()
        {
            Console.WriteLine("\n--- Library Inventory ---");
            foreach (var item in _items)
            {
                item.DisplayItems();
            }
        }
    }
}
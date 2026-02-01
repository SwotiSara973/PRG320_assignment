using LibraryManagementExtended.CustomException;
using LibraryManagementExtended.Interface;
using LibraryManagementExtended.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace LibraryManagementExtended.Service
{
    public class LibraryService
    {
        private List<ILibraryItem> items = new List<ILibraryItem>();
        private const string FileName = "LibraryFile.json";

        public void AddItem(ILibraryItem item)
        {
            // If the list is empty, add the first item directly
            if (items.Count == 0)
            {
                items.Add(item);
            }
            else
            {
                // Check for duplicates before adding
                if (CheckForDuplicates(item))
                {
                    throw new DuplicateItemException("Item you are about to add already exists");
                }
                else
                {
                    items.Add(item);
                }
            }
            SaveData(); // Save to file after adding 
        }

        private bool CheckForDuplicates(ILibraryItem newItem)
        {
            foreach (var existing in items)
            {
                if (IsDuplicate(existing, newItem))
                    return true;
            }
            return false;
        }

        // REFACTORED IsDuplicate Method
        private bool IsDuplicate(ILibraryItem existing, ILibraryItem newItem)
        {
            // 1. Different types cannot be duplicates
            if (existing.GetType() != newItem.GetType())
                return false;

            // 2. Check base properties common to all items
            bool baseMatch = existing.Title == newItem.Title &&
                             existing.Publisher == newItem.Publisher &&
                             existing.PublicationYear == newItem.PublicationYear;

            if (!baseMatch) return false;

            // 3. Check type-specific properties
            if (existing is Book eB && newItem is Book nB)
                return eB.Author == nB.Author;

            if (existing is Magazine eM && newItem is Magazine nM)
                return eM.IssueNumber == nM.IssueNumber;

            if (existing is Newspaper eN && newItem is Newspaper nN)
                return eN.Editor == nN.Editor;

            return false;
        }

        public void SaveData()
        {
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All, // Important for polymorphism 
                Formatting = Newtonsoft.Json.Formatting.Indented
            };
            string json = JsonConvert.SerializeObject(items, settings);
            File.WriteAllText(FileName, json);
        }

        public void LoadData()
        {
            if (File.Exists(FileName))
            {
                string json = File.ReadAllText(FileName);
                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                items = JsonConvert.DeserializeObject<List<ILibraryItem>>(json, settings) ?? new List<ILibraryItem>();
            }
        }

        public void DisplayAllItems()
        {
            foreach (var item in items)
            {
                item.DisplayInfo();
            }
        }
    }
}
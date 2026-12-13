
using System;
using System.IO;

namespace FINALS_PROJECT_OOP.Services
{
    public class FileManager
    {
        // Main project Data folder
        private string dataFolder = Path.GetFullPath(
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\Data"
            )
        );

        // Create the Data folder if it does not exist
        public FileManager()
        {
            Directory.CreateDirectory(dataFolder);
        }

        // Get the path of a specific TXT file
        public string GetFilePath(string fileName)
        {
            return Path.Combine(dataFolder, fileName);
        }

        // Create a TXT file if it does not exist
        public void EnsureFileExists(string fileName)
        {
            string filePath = GetFilePath(fileName);

            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
        }

        // Read all records from a TXT file
        public string[] ReadFile(string fileName)
        {
            EnsureFileExists(fileName);

            return File.ReadAllLines(GetFilePath(fileName));
        }

        // Save records to a TXT file
        public void WriteFile(string fileName, string[] data)
        {
            EnsureFileExists(fileName);

            File.WriteAllLines(GetFilePath(fileName), data);
        }

        // Add a new record without deleting existing records
        public void AppendToFile(string fileName, string data)
        {
            EnsureFileExists(fileName);

            string filePath = GetFilePath(fileName);
            string content = File.ReadAllText(filePath);

            // Start on a new line if the last record has no line break.
            if (content.Length > 0 && !content.EndsWith("\n"))
            {
                data = Environment.NewLine + data;
            }

            File.AppendAllText(filePath, data + Environment.NewLine);
        }

        // Get the menu file belonging to a specific store
        public string GetStoreMenuPath(int storeID)
        {
            string menuFolder = Path.Combine(dataFolder, "Menus");

            Directory.CreateDirectory(menuFolder);

            return Path.Combine(
                menuFolder, "Store_" + storeID + ".txt");
        }

        // Create a store's menu file if it does not exist
        public void EnsureStoreMenuExists(int storeID)
        {
            string menuPath = GetStoreMenuPath(storeID);

            if (!File.Exists(menuPath))
            {
                File.Create(menuPath).Close();
            }
        }

        // Read a specific store's menu
        public string[] ReadStoreMenu(int storeID)
        {
            EnsureStoreMenuExists(storeID);

            return File.ReadAllLines(GetStoreMenuPath(storeID));
        }

        // Save a specific store's menu
        public void WriteStoreMenu(int storeID, string[] data)
        {
            EnsureStoreMenuExists(storeID);

            File.WriteAllLines(GetStoreMenuPath(storeID), data);
        }
    }
}

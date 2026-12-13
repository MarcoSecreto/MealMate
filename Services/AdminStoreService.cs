
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminStoreService
    {
        private FileManager fileManager;
        private StoreService storeService;

        public AdminStoreService()
        {
            fileManager = new FileManager();
            storeService = new StoreService();
        }

        // Display all registered stores.
        public void DisplayStores()
        {
            storeService.DisplayStores();
        }

        // Generate a unique Store ID.
        private int GenerateStoreID()
        {
            string[] records = fileManager.ReadFile("Stores.txt");

            int highestID = 0;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                {
                    continue;
                }

                int existingID;

                if (int.TryParse(data[0], out existingID))
                {
                    if (existingID > highestID)
                    {
                        highestID = existingID;
                    }
                }
            }

            return highestID + 1;
        }

        // Add a new food store.
        public void AddStore()
        {
            ConsoleUI.ShowHeader("Add Store");
            Console.WriteLine("Type C to cancel.");

            string storeName;

            while (true)
            {
                storeName = ConsoleUI.ReadText("Store name");

                if (storeName == null)
                {
                    Console.WriteLine("Adding store canceled.");
                    return;
                }

                bool exists = false;

                foreach (Store store in storeService.LoadStores())
                {
                    if (store.StoreName.Equals(
                        storeName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                    }
                }

                if (!exists)
                {
                    break;
                }

                ConsoleUI.ShowError("A store with that name already exists. Try another name.");
            }

            if (!ConsoleUI.Confirm("Add the store " + storeName + "?"))
            {
                Console.WriteLine("Adding store canceled.");
                return;
            }

            int storeID = GenerateStoreID();

            string record = storeID + "|" + storeName + "|Open";

            fileManager.AppendToFile("Stores.txt", record);

            // Create an empty menu file for the new store.
            fileManager.EnsureStoreMenuExists(storeID);

            ConsoleUI.ShowSuccess("Store added successfully!");
            Console.WriteLine("Store ID: " + storeID);
            Console.WriteLine("Store Name: " + storeName);
        }

        // Check whether a Concessionaire is assigned to the store.
        private bool HasAssignedConcessionaire(int storeID)
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                {
                    continue;
                }

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Delete an existing food store.
        public void DeleteStore()
        {
            ConsoleUI.ShowHeader("Delete Store");

            DisplayStores();

            int storeID = ConsoleUI.ReadNumber("Enter Store ID to delete");

            if (storeID == 0)
            {
                return;
            }

            // Prevent deletion if a Concessionaire is assigned.
            if (HasAssignedConcessionaire(storeID))
            {
                ConsoleUI.ShowError(
                    "This store cannot be deleted because a " +
                    "Concessionaire is currently assigned to it."
                );

                Console.WriteLine(
                    "Please remove the store assignment first."
                );

                return;
            }

            string[] records = fileManager.ReadFile("Stores.txt");

            List<string> updatedRecords = new List<string>();

            bool found = false;
            string storeName = "";

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                {
                    updatedRecords.Add(record);
                    continue;
                }

                int savedStoreID;

                if (!int.TryParse(data[0], out savedStoreID))
                {
                    updatedRecords.Add(record);
                    continue;
                }

                if (savedStoreID == storeID)
                {
                    found = true;
                    storeName = data[1];
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (!found)
            {
                ConsoleUI.ShowError("Store not found. Use an ID from the list.");
                return;
            }

            if (!ConsoleUI.Confirm("Permanently delete " + storeName + "?"))
            {
                Console.WriteLine("Store deletion canceled.");
                return;
            }

            fileManager.WriteFile(
                "Stores.txt",
                updatedRecords.ToArray()
            );

            ConsoleUI.ShowSuccess("Store deleted successfully.");

            // The menu file is intentionally preserved.
            // This protects historical menu data.
        }
    }
}

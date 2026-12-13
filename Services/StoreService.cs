
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class StoreService
    {
        private FileManager fileManager;

        // Constructor
        public StoreService()
        {
            fileManager = new FileManager();
        }

        // Load all stores from Stores.txt
        public List<Store> LoadStores()
        {
            List<Store> stores = new List<Store>();

            string[] records = fileManager.ReadFile("Stores.txt");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                // Expected format: 3 fields
                if (data.Length != 3)
                {
                    continue;
                }

                int storeID;

                if (!int.TryParse(data[0], out storeID))
                {
                    continue;
                }

                string storeName = data[1];
                string storeStatus = data[2];

                Store store = new Store(
                    storeID,
                    storeName,
                    storeStatus
                );

                stores.Add(store);
            }

            return stores;
        }

        // Display all stores
        public void DisplayStores()
        {
            List<Store> stores = LoadStores();

            if (stores.Count == 0)
            {
                Console.WriteLine("No stores available.");
                return;
            }

            Console.WriteLine("{0,-6}{1,-30}{2}", "ID", "Store", "Status");
            ConsoleUI.ShowLine();

            foreach (Store store in stores)
            {
                Console.WriteLine("{0,-6}{1,-30}{2}",
                    store.StoreID, store.StoreName, store.StoreStatus);
            }
        }
    }
}

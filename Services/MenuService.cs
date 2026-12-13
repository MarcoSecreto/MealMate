using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class MenuService
    {
        private FileManager fileManager;

        // Constructor
        public MenuService()
        {
            fileManager = new FileManager();
        }

        // Load menu items belonging to a specific store
        public List<MenuItem> LoadMenu(int storeID)
        {
            List<MenuItem> menuItems = new List<MenuItem>();

            string[] records = fileManager.ReadStoreMenu(storeID);

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int itemID;
                double price;
                int stock;
                bool availability;

                if (!int.TryParse(data[0], out itemID) ||
                    !double.TryParse(data[3], NumberStyles.Any,
                        CultureInfo.InvariantCulture, out price) ||
                    !int.TryParse(data[4], out stock) ||
                    !bool.TryParse(data[5], out availability))
                {
                    continue;
                }

                MenuItem item = new MenuItem(
                    itemID,
                    data[1],
                    data[2],
                    price,
                    stock,
                    availability
                );

                menuItems.Add(item);
            }

            return menuItems;
        }

        // Save menu items to the store's TXT file
        public void SaveMenu(int storeID, List<MenuItem> menuItems)
        {
            List<string> records = new List<string>();

            foreach (MenuItem item in menuItems)
            {
                string record =
                    item.ItemID + "|" +
                    item.ItemName + "|" +
                    item.Description + "|" +
                    item.Price.ToString(CultureInfo.InvariantCulture) + "|" +
                    item.Stock + "|" +
                    item.Availability.ToString().ToLowerInvariant();

                records.Add(record);
            }

            fileManager.WriteStoreMenu(storeID, records.ToArray());
        }

        // Display a store's menu
        public void DisplayMenu(int storeID)
        {
            List<MenuItem> menuItems = LoadMenu(storeID);

            if (menuItems.Count == 0)
            {
                Console.WriteLine("No menu items yet.");
                return;
            }

            Console.WriteLine("{0,-6}{1,-24}{2,9}{3,7}  {4}",
                "ID", "Name", "Price", "Stock", "Status");
            ConsoleUI.ShowLine();

            foreach (MenuItem item in menuItems)
            {
                string status = "Available";

                if (!item.Availability)
                {
                    status = "Unavailable";
                }
                else if (item.Stock == 0)
                {
                    status = "Sold Out";
                }

                Console.WriteLine("{0,-6}{1,-24}{2,9:F2}{3,7}  {4}",
                    item.ItemID, item.ItemName, item.Price, item.Stock, status);
                Console.WriteLine("      " + item.Description);
            }

            ConsoleUI.ShowLine();
        }
    }
}

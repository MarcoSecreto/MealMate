
using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireMenuService
    {
        private FileManager fileManager;
        private MenuService menuService;

        public ConcessionaireMenuService()
        {
            fileManager = new FileManager();
            menuService = new MenuService();
        }

        // Display the menu belonging to the Concessionaire's store.
        public void DisplayMenu(int storeID)
        {
            ConsoleUI.ShowHeader("Store Menu");

            menuService.DisplayMenu(storeID);
        }

        // Generate a new menu item ID.
        private int GenerateItemID(int storeID)
        {
            List<MenuItem> items = menuService.LoadMenu(storeID);

            int highestID = 0;

            foreach (MenuItem item in items)
            {
                if (item.ItemID > highestID)
                {
                    highestID = item.ItemID;
                }
            }

            string[] orderRecords = fileManager.ReadFile("Orders.txt");
            string[] orderItemRecords = fileManager.ReadFile("OrderItems.txt");

            List<int> storeOrderIDs = new List<int>();

            foreach (string record in orderRecords)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedStoreID;

                if (int.TryParse(data[0], out savedOrderID) &&
                    int.TryParse(data[2], out savedStoreID) &&
                    savedStoreID == storeID)
                {
                    storeOrderIDs.Add(savedOrderID);
                }
            }

            foreach (string record in orderItemRecords)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int savedOrderID;
                int savedItemID;

                if (int.TryParse(data[1], out savedOrderID) &&
                    int.TryParse(data[2], out savedItemID))
                {
                    if (storeOrderIDs.Contains(savedOrderID) &&
                        savedItemID > highestID)
                    {
                        highestID = savedItemID;
                    }
                }
            }

            return highestID + 1;
        }

        // Add a new food item to the store's menu.
        public void AddMenuItem(int storeID)
        {
            ConsoleUI.ShowHeader("Add Menu Item");
            Console.WriteLine("Type C at any prompt to cancel.");

            string itemName = ConsoleUI.ReadText("Food item name");

            if (itemName == null)
            {
                Console.WriteLine("Adding menu item canceled.");
                return;
            }

            string description = ConsoleUI.ReadText("Description");

            if (description == null)
            {
                Console.WriteLine("Adding menu item canceled.");
                return;
            }

            double price;

            while (true)
            {
                string priceInput =
                    ConsoleUI.ReadText("Price in PHP (example: 75 or 75.50)");

                if (priceInput == null)
                {
                    Console.WriteLine("Adding menu item canceled.");
                    return;
                }

                // Commas are not allowed, so 7,5 cannot become 75.
                if (double.TryParse(priceInput, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out price) && price > 0)
                {
                    break;
                }

                ConsoleUI.ShowError("Enter a price above 0, using a period for decimals.");
            }

            int stock;

            while (true)
            {
                string stockInput = ConsoleUI.ReadText("Available stock");

                if (stockInput == null)
                {
                    Console.WriteLine("Adding menu item canceled.");
                    return;
                }

                if (int.TryParse(stockInput, out stock) && stock >= 0)
                {
                    break;
                }

                ConsoleUI.ShowError("Stock must be a whole number, 0 or higher.");
            }

            bool availability =
                ConsoleUI.Confirm("Is this item available for ordering?");

            Console.WriteLine("\n" + itemName + " - PHP " +
                price.ToString("F2") + ", stock " + stock);

            if (!ConsoleUI.Confirm("Add this item to the menu?"))
            {
                Console.WriteLine("Adding menu item canceled.");
                return;
            }

            int itemID = GenerateItemID(storeID);

            string record =
                itemID + "|" +
                itemName + "|" +
                description + "|" +
                price.ToString(CultureInfo.InvariantCulture) + "|" +
                stock + "|" +
                availability.ToString().ToLower();

            string[] existingRecords =
                fileManager.ReadStoreMenu(storeID);

            List<string> updatedRecords =
                new List<string>(existingRecords);

            updatedRecords.Add(record);

            fileManager.WriteStoreMenu(
                storeID,
                updatedRecords.ToArray()
            );

            ConsoleUI.ShowSuccess("Menu item added successfully!");
            Console.WriteLine("New Item ID: " + itemID);
        }

        // Update the availability of an existing food item.
        public void UpdateItemAvailability(int storeID)
        {
            ConsoleUI.ShowHeader("Update Item Availability");

            menuService.DisplayMenu(storeID);

            int itemID = ConsoleUI.ReadNumber("Enter Item ID");

            if (itemID == 0)
            {
                Console.WriteLine("Update canceled.");
                return;
            }

            string[] records = fileManager.ReadStoreMenu(storeID);

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int savedItemID;

                if (!int.TryParse(data[0], out savedItemID))
                {
                    continue;
                }

                if (savedItemID == itemID)
                {
                    Console.WriteLine("\n" + data[1] + " is currently " +
                        (data[5] == "true" ? "Available." : "Unavailable."));

                    data[5] = ConsoleUI.Confirm(
                        "Should customers be able to order it?")
                        ? "true" : "false";

                    records[i] = string.Join("|", data);

                    fileManager.WriteStoreMenu(storeID, records);

                    ConsoleUI.ShowSuccess(data[1] + " is now " +
                        (data[5] == "true" ? "Available." : "Unavailable."));

                    return;
                }
            }

            ConsoleUI.ShowError("Menu item not found. Use an ID from the list.");
        }

        // Remove a food item from the store's menu.
        public void RemoveMenuItem(int storeID)
        {
            ConsoleUI.ShowHeader("Remove Menu Item");

            menuService.DisplayMenu(storeID);

            int itemID = ConsoleUI.ReadNumber("Enter Item ID to remove");

            if (itemID == 0)
            {
                Console.WriteLine("Removal canceled.");
                return;
            }

            string[] records = fileManager.ReadStoreMenu(storeID);

            List<string> updatedRecords = new List<string>();

            string removedName = null;

            foreach (string record in records)
            {
                string[] data = record.Split('|');
                int savedItemID;

                if (data.Length == 6 &&
                    int.TryParse(data[0], out savedItemID) &&
                    savedItemID == itemID)
                {
                    removedName = data[1];
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (removedName == null)
            {
                ConsoleUI.ShowError("Menu item not found. Use an ID from the list.");
                return;
            }

            if (!ConsoleUI.Confirm("Permanently remove " + removedName + "?"))
            {
                Console.WriteLine("Removal canceled.");
                return;
            }

            fileManager.WriteStoreMenu(
                storeID,
                updatedRecords.ToArray()
            );

            ConsoleUI.ShowSuccess("Menu item removed successfully!");
        }
    }
}

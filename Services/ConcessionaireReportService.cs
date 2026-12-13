
using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireReportService
    {
        private FileManager fileManager;
        private MenuService menuService;

        // Constructor
        public ConcessionaireReportService()
        {
            fileManager = new FileManager();
            menuService = new MenuService();
        }

        // DISPLAY THE STORE'S SALES REPORT
        public void DisplaySalesReport(int storeID)
        {
            string[] orders = fileManager.ReadFile("Orders.txt");

            int totalOrders = 0;
            double totalSales = 0;

            foreach (string record in orders)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedStoreID;

                if (!int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                if (savedStoreID != storeID || data[5] != "Received")
                {
                    continue;
                }

                double amount;

                if (!double.TryParse(
                    data[4],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out amount))
                {
                    continue;
                }

                totalOrders++;
                totalSales += amount;
            }

                        Console.WriteLine("Completed (Received) orders: " + totalOrders);

            Console.WriteLine(
                "Total Sales: PHP " +
                totalSales.ToString("F2", CultureInfo.InvariantCulture)
            );

        }

        // DISPLAY BEST-SELLING FOOD ITEMS
        public void DisplayBestSellingItems(int storeID)
        {
            string[] orders = fileManager.ReadFile("Orders.txt");
            string[] orderItems = fileManager.ReadFile("OrderItems.txt");

            List<MenuItem> menuItems = menuService.LoadMenu(storeID);

            Dictionary<int, int> itemSales =
                new Dictionary<int, int>();

            List<int> completedOrderIDs = new List<int>();

            // FIND COMPLETED ORDERS BELONGING TO THIS STORE
            foreach (string record in orders)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int orderID;
                int savedStoreID;

                if (!int.TryParse(data[0], out orderID) ||
                    !int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                if (savedStoreID == storeID && data[5] == "Received")
                {
                    completedOrderIDs.Add(orderID);
                }
            }

            // COUNT QUANTITIES SOLD FOR EACH ITEM
            foreach (string record in orderItems)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int orderID;
                int itemID;
                int quantity;

                if (!int.TryParse(data[1], out orderID) ||
                    !int.TryParse(data[2], out itemID) ||
                    !int.TryParse(data[3], out quantity))
                {
                    continue;
                }

                if (!completedOrderIDs.Contains(orderID))
                {
                    continue;
                }

                if (itemSales.ContainsKey(itemID))
                {
                    itemSales[itemID] += quantity;
                }
                else
                {
                    itemSales.Add(itemID, quantity);
                }
            }

            
            if (itemSales.Count == 0)
            {
                Console.WriteLine("There are no completed item sales yet.");
                return;
            }

            // SORT ITEMS FROM HIGHEST TO LOWEST QUANTITY SOLD
            List<KeyValuePair<int, int>> sortedItems =
                new List<KeyValuePair<int, int>>(itemSales);

            sortedItems.Sort(
                (first, second) =>
                    second.Value.CompareTo(first.Value)
            );

            // DISPLAY THE RANKED ITEMS
            int rank = 1;

            Console.WriteLine("{0,-6}{1,-28}{2,6}", "Rank", "Item", "Sold");
            ConsoleUI.ShowLine();

            foreach (KeyValuePair<int, int> item in sortedItems)
            {
                string itemName = "Item ID: " + item.Key;

                foreach (MenuItem menuItem in menuItems)
                {
                    if (menuItem.ItemID == item.Key)
                    {
                        itemName = menuItem.ItemName;
                        break;
                    }
                }

                Console.WriteLine("{0,-6}{1,-28}{2,6}",
                    rank, itemName, item.Value);

                rank++;
            }

            ConsoleUI.ShowLine();
        }
    }
}

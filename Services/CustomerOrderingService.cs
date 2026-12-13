using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerOrderingService
    {
        private StoreService storeService;
        private MenuService menuService;
        private OrderService orderService;
        private NotificationService notificationService;

        // Constructor
        public CustomerOrderingService()
        {
            storeService = new StoreService();
            menuService = new MenuService();
            orderService = new OrderService();
            notificationService = new NotificationService();
        }

        // MAIN ORDERING PROCESS
        public void PlaceOrder(int userID)
        {
            List<Store> stores = storeService.LoadStores();

            if (!HasOpenStore(stores))
            {
                ConsoleUI.ShowHeader("Food Stores");
                ConsoleUI.ShowWarning("There are no open stores right now.");
                Pause();
                return;
            }

            Store selectedStore = SelectStore(stores);

            if (selectedStore == null)
            {
                return;
            }

            List<MenuItem> selectedItems = new List<MenuItem>();
            List<int> quantities = new List<int>();

            string paymentMethod;
            string paymentReferenceNumber;
            List<MenuItem> latestSelectedItems;
            double totalAmount;

            // "Back" returns to the menu and keeps the selected items.
            while (true)
            {
                List<MenuItem> menuItems =
                    menuService.LoadMenu(selectedStore.StoreID);

                if (!SelectItems(
                    selectedStore,
                    menuItems,
                    selectedItems,
                    quantities))
                {
                    return;
                }

                if (!SelectPaymentDetails(
                    GetTotal(selectedItems, quantities),
                    out paymentMethod,
                    out paymentReferenceNumber))
                {
                    continue;
                }

                if (!ValidateLatestMenu(
                    selectedStore.StoreID,
                    selectedItems,
                    quantities,
                    out latestSelectedItems,
                    out totalAmount))
                {
                    continue;
                }

                DisplayOrderSummary(
                    selectedStore,
                    latestSelectedItems,
                    quantities,
                    paymentMethod,
                    paymentReferenceNumber,
                    totalAmount);

                string confirmation = ConfirmOrder();

                if (confirmation == "Y")
                {
                    break;
                }

                if (confirmation == "0" &&
                    ConsoleUI.Confirm("Discard this order?"))
                {
                    return;
                }
            }

            Order newOrder = SaveOrder(
                userID,
                selectedStore.StoreID,
                latestSelectedItems,
                quantities,
                paymentMethod,
                paymentReferenceNumber,
                totalAmount);

            notificationService.SendNotification(
                userID,
                "Your order #" + newOrder.OrderID +
                " has been submitted and is waiting for the Concessionaire's response.",
                "OrderPlaced",
                "Order"
            );

            DisplayOrderSuccess(
                newOrder,
                selectedStore,
                totalAmount);
        }

        // CHECK IF AT LEAST ONE STORE IS OPEN
        private bool HasOpenStore(List<Store> stores)
        {
            foreach (Store store in stores)
            {
                if (store.StoreStatus == "Open")
                {
                    return true;
                }
            }

            return false;
        }

        // SELECT A STORE
        private Store SelectStore(List<Store> stores)
        {
            while (true)
            {
                ConsoleUI.ShowHeader("Choose a Store");

                foreach (Store store in stores)
                {
                    if (store.StoreStatus == "Open")
                    {
                        Console.WriteLine(
                            "[" + store.StoreID + "] " + store.StoreName);
                    }
                }

                int storeID = ConsoleUI.ReadNumber("Enter Store ID");

                if (storeID == 0)
                {
                    return null;
                }

                foreach (Store store in stores)
                {
                    if (store.StoreID == storeID &&
                        store.StoreStatus == "Open")
                    {
                        return store;
                    }
                }

                ConsoleUI.ShowError("Choose a Store ID from the list.");
                ConsoleUI.Pause();
            }
        }

        // SELECT FOOD ITEMS AND QUANTITIES
        private bool SelectItems(
            Store selectedStore,
            List<MenuItem> menuItems,
            List<MenuItem> selectedItems,
            List<int> quantities)
        {
            bool hasAvailableItems = false;

            foreach (MenuItem item in menuItems)
            {
                if (item.CheckAvailability())
                {
                    hasAvailableItems = true;
                    break;
                }
            }

            if (!hasAvailableItems && selectedItems.Count == 0)
            {
                ConsoleUI.ShowHeader(selectedStore.StoreName);
                ConsoleUI.ShowWarning("There are no available food items.");
                ConsoleUI.Pause();
                return false;
            }

            while (true)
            {
                ConsoleUI.ShowHeader(selectedStore.StoreName + " - Menu");

                Console.WriteLine("{0,-6}{1,-26}{2,10}{3,8}",
                    "ID", "Food", "Price", "Stock");
                ConsoleUI.ShowLine();

                foreach (MenuItem item in menuItems)
                {
                    if (item.CheckAvailability())
                    {
                        Console.WriteLine("{0,-6}{1,-26}{2,10:F2}{3,8}",
                            item.ItemID, item.ItemName,
                            item.Price, item.Stock);
                        Console.WriteLine("      " + item.Description);
                    }
                }

                DisplaySelectedItems(selectedItems, quantities);

                Console.WriteLine("\n[Item ID] Add an item");
                Console.WriteLine("[F] Finish and choose payment");
                Console.WriteLine("[0] Cancel order");
                Console.Write("\nChoose an option: ");

                string itemInput = (Console.ReadLine() ?? "0").Trim();

                if (itemInput == "0")
                {
                    if (selectedItems.Count == 0 ||
                        ConsoleUI.Confirm("Discard your selected items?"))
                    {
                        return false;
                    }

                    continue;
                }

                if (itemInput.ToUpperInvariant() == "F")
                {
                    if (selectedItems.Count == 0)
                    {
                        ConsoleUI.ShowError("Please select at least one item first.");
                        ConsoleUI.Pause();
                        continue;
                    }

                    return true;
                }

                int itemID;

                if (!int.TryParse(itemInput, out itemID))
                {
                    ConsoleUI.ShowError("Enter an Item ID from the menu, F, or 0.");
                    Pause();
                    continue;
                }

                MenuItem selectedItem = FindMenuItem(menuItems, itemID);

                if (selectedItem == null ||
                    !selectedItem.CheckAvailability())
                {
                    ConsoleUI.ShowError("That item is not on the menu or is unavailable.");
                    Pause();
                    continue;
                }

                if (IsAlreadySelected(selectedItems, itemID))
                {
                    ConsoleUI.ShowWarning(
                        "You have already selected this item. " +
                        "Please choose another item."
                    );

                    Pause();
                    continue;
                }

                int quantity;

                if (!SelectQuantity(selectedItem, out quantity))
                {
                    continue;
                }

                selectedItems.Add(selectedItem);
                quantities.Add(quantity);

                ConsoleUI.ShowSuccess(
                    quantity + " x " + selectedItem.ItemName +
                    " added to your order.");

                Pause();
            }
        }

        // DISPLAY ITEMS ALREADY SELECTED
        private void DisplaySelectedItems(
            List<MenuItem> selectedItems,
            List<int> quantities)
        {
            ConsoleUI.ShowSection("Your Order");

            if (selectedItems.Count == 0)
            {
                Console.WriteLine("No items selected yet.");
                return;
            }

            for (int i = 0; i < selectedItems.Count; i++)
            {
                Console.WriteLine("{0,-26}{1,6}{2,12:F2}{3,6}",
                    selectedItems[i].ItemName, "x " + quantities[i],
                    selectedItems[i].Price * quantities[i], "PHP");
            }

            Console.WriteLine("Total: PHP " +
                GetTotal(selectedItems, quantities).ToString("F2"));
        }

        // ADD UP THE PRICE OF THE SELECTED ITEMS
        private double GetTotal(
            List<MenuItem> selectedItems,
            List<int> quantities)
        {
            double total = 0;

            for (int i = 0; i < selectedItems.Count; i++)
            {
                total += selectedItems[i].Price * quantities[i];
            }

            return total;
        }

        // FIND AN ITEM USING ITS ID
        private MenuItem FindMenuItem(
            List<MenuItem> menuItems,
            int itemID)
        {
            foreach (MenuItem item in menuItems)
            {
                if (item.ItemID == itemID)
                {
                    return item;
                }
            }

            return null;
        }

        // CHECK IF THE CUSTOMER ALREADY SELECTED AN ITEM
        private bool IsAlreadySelected(
            List<MenuItem> selectedItems,
            int itemID)
        {
            foreach (MenuItem item in selectedItems)
            {
                if (item.ItemID == itemID)
                {
                    return true;
                }
            }

            return false;
        }

        // SELECT QUANTITY FOR AN ITEM
        // Returns false if the customer goes back to the menu.
        private bool SelectQuantity(
            MenuItem selectedItem,
            out int quantity)
        {
            ConsoleUI.ShowHeader("Quantity");
            Console.WriteLine("Item     : " + selectedItem.ItemName);
            Console.WriteLine("Price    : PHP " +
                selectedItem.Price.ToString("F2"));
            Console.WriteLine("In stock : " + selectedItem.Stock);

            while (true)
            {
                quantity = ConsoleUI.ReadNumber("Enter quantity");

                if (quantity == 0)
                {
                    return false;
                }

                if (quantity <= selectedItem.Stock)
                {
                    return true;
                }

                ConsoleUI.ShowError("Only " + selectedItem.Stock +
                    " in stock. Enter a smaller quantity.");
            }
        }

        // SELECT PAYMENT METHOD AND REFERENCE NUMBER
        private bool SelectPaymentDetails(
            double totalAmount,
            out string paymentMethod,
            out string paymentReferenceNumber)
        {
            paymentMethod = "";
            paymentReferenceNumber = "";

            while (true)
            {
                ConsoleUI.ShowHeader("Payment Method");
                Console.WriteLine("Amount to pay: PHP " +
                    totalAmount.ToString("F2"));
                Console.WriteLine("\n[1] Cash  - Pay the Concessionaire at pickup.");
                Console.WriteLine("[2] GCash - Pay by GCash, then enter the reference number.");
                Console.WriteLine("[0] Back to menu");
                Console.Write("\nChoose payment method: ");

                string paymentChoice = (Console.ReadLine() ?? "0").Trim();

                if (paymentChoice == "0")
                {
                    return false;
                }

                if (paymentChoice == "1")
                {
                    paymentMethod = "Cash";
                    return true;
                }

                if (paymentChoice == "2")
                {
                    ConsoleUI.ShowHeader("GCash Payment");
                    Console.WriteLine("1. Send PHP " +
                        totalAmount.ToString("F2") +
                        " to the store's GCash account.");
                    Console.WriteLine("   Ask the Concessionaire for the account details.");
                    Console.WriteLine("2. Enter the reference number from your receipt.");
                    Console.WriteLine("3. The Concessionaire will verify your payment.");
                    Console.WriteLine("\nType 0 to choose another payment method.");
                    Console.Write("\nReference number: ");

                    paymentReferenceNumber =
                        (Console.ReadLine() ?? "0").Trim();

                    if (paymentReferenceNumber == "0")
                    {
                        paymentReferenceNumber = "";
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(paymentReferenceNumber) ||
                        paymentReferenceNumber.Contains("|"))
                    {
                        ConsoleUI.ShowError(
                            "Enter the reference number. It cannot be empty or contain |.");
                        Pause();
                        continue;
                    }

                    paymentMethod = "GCash";
                    return true;
                }

                ConsoleUI.ShowError("Invalid option. Enter 0, 1, or 2.");
                Pause();
            }
        }

        // RECHECK THE LATEST MENU, AVAILABILITY, AND STOCK
        private bool ValidateLatestMenu(
            int storeID,
            List<MenuItem> selectedItems,
            List<int> quantities,
            out List<MenuItem> latestSelectedItems,
            out double totalAmount)
        {
            latestSelectedItems = new List<MenuItem>();
            totalAmount = 0;

            List<MenuItem> latestMenu = menuService.LoadMenu(storeID);

            for (int i = 0; i < selectedItems.Count; i++)
            {
                MenuItem originalItem = selectedItems[i];

                MenuItem latestItem =
                    FindMenuItem(latestMenu, originalItem.ItemID);

                if (latestItem == null)
                {
                    ConsoleUI.ShowWarning(
                        originalItem.ItemName +
                        " is no longer on the menu, so it was removed from your order."
                    );
                    selectedItems.RemoveAt(i);
                    quantities.RemoveAt(i);
                    Pause();
                    return false;
                }

                if (!latestItem.CheckAvailability())
                {
                    ConsoleUI.ShowWarning(
                        latestItem.ItemName +
                        " is no longer available, so it was removed from your order."
                    );
                    selectedItems.RemoveAt(i);
                    quantities.RemoveAt(i);
                    Pause();
                    return false;
                }

                if (quantities[i] > latestItem.Stock)
                {
                    ConsoleUI.ShowWarning(
                        "Only " + latestItem.Stock + " " + latestItem.ItemName +
                        " left. It was removed so you can add it again."
                    );
                    selectedItems.RemoveAt(i);
                    quantities.RemoveAt(i);
                    Pause();
                    return false;
                }

                latestSelectedItems.Add(latestItem);

                totalAmount += latestItem.Price * quantities[i];
            }

            return true;
        }

        // DISPLAY THE FINAL ORDER SUMMARY
        private void DisplayOrderSummary(
            Store selectedStore,
            List<MenuItem> selectedItems,
            List<int> quantities,
            string paymentMethod,
            string paymentReferenceNumber,
            double totalAmount)
        {
            ConsoleUI.ShowHeader("Order Summary");
            Console.WriteLine("Store: " + selectedStore.StoreName + "\n");
            Console.WriteLine("{0,-24}{1,5}{2,10}{3,11}",
                "Item", "Qty", "Price", "Subtotal");
            ConsoleUI.ShowLine();

            for (int i = 0; i < selectedItems.Count; i++)
            {
                MenuItem item = selectedItems[i];

                Console.WriteLine("{0,-24}{1,5}{2,10:F2}{3,11:F2}",
                    item.ItemName, quantities[i], item.Price,
                    item.Price * quantities[i]);
            }

            ConsoleUI.ShowLine();
            Console.WriteLine("{0,-39}{1,11}",
                "TOTAL (PHP)", totalAmount.ToString("F2"));
            Console.WriteLine("\nPayment: " + paymentMethod);

            if (paymentMethod == "GCash")
            {
                Console.WriteLine(
                    "Reference Number: " + paymentReferenceNumber);
            }
        }

        // ASK CUSTOMER TO CONFIRM THE ORDER
        // Returns Y (place), B (back), or 0 (cancel).
        private string ConfirmOrder()
        {
            while (true)
            {
                Console.WriteLine("\n[Y] Place order");
                Console.WriteLine("[B] Back to menu");
                Console.WriteLine("[0] Cancel order");
                Console.Write("\nChoose an option: ");

                string choice =
                    (Console.ReadLine() ?? "0").Trim().ToUpperInvariant();

                if (choice == "Y" || choice == "B" || choice == "0")
                {
                    return choice;
                }

                ConsoleUI.ShowError("Type Y, B, or 0.");
            }
        }

        // SAVE ORDER, ORDER ITEMS, AND UPDATED STOCK
        private Order SaveOrder(
            int userID,
            int storeID,
            List<MenuItem> selectedItems,
            List<int> quantities,
            string paymentMethod,
            string paymentReferenceNumber,
            double totalAmount)
        {
            Order newOrder = orderService.CreateOrder(
                userID,
                storeID,
                totalAmount,
                paymentMethod,
                paymentReferenceNumber
            );

            for (int i = 0; i < selectedItems.Count; i++)
            {
                MenuItem item = selectedItems[i];

                orderService.AddOrderItem(
                    newOrder.OrderID,
                    item.ItemID,
                    quantities[i],
                    item.Price
                );

                item.UpdateStock(item.Stock - quantities[i]);
            }

            SaveUpdatedMenu(storeID, selectedItems);

            return newOrder;
        }

        // SAVE THE UPDATED MENU STOCK TO ITS TXT FILE
        private void SaveUpdatedMenu(
            int storeID,
            List<MenuItem> selectedItems)
        {
            List<MenuItem> latestMenu = menuService.LoadMenu(storeID);

            foreach (MenuItem item in latestMenu)
            {
                foreach (MenuItem selectedItem in selectedItems)
                {
                    if (item.ItemID == selectedItem.ItemID)
                    {
                        item.UpdateStock(selectedItem.Stock);
                        break;
                    }
                }
            }

            menuService.SaveMenu(storeID, latestMenu);
        }

        // DISPLAY SUCCESSFUL ORDER MESSAGE
        private void DisplayOrderSuccess(
            Order newOrder,
            Store selectedStore,
            double totalAmount)
        {
            ConsoleUI.ShowHeader("Order Placed");
            ConsoleUI.ShowSuccess("Your order has been placed!");
            Console.WriteLine("\nOrder ID: " + newOrder.OrderID);
            Console.WriteLine("Store   : " + selectedStore.StoreName);
            Console.WriteLine("Total   : PHP " + totalAmount.ToString("F2"));
            Console.WriteLine("Status  : " + newOrder.OrderStatus);
            Console.WriteLine("Payment : " + newOrder.PaymentMethod + " - " +
                ConsoleUI.FormatStatus(newOrder.PaymentStatus));
            Console.WriteLine(
                "\nPlease wait for the Concessionaire to respond.");

            Pause();
        }

        // PAUSE
        private void Pause()
        {
            ConsoleUI.Pause();
        }
    }
}

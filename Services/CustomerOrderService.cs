using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerOrderService
    {
        private FileManager fileManager;
        private NotificationService notificationService;
        private PickupDeadlineService deadlineService;
        private OrderService orderService;
        private MenuService menuService;

        public CustomerOrderService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
            deadlineService = new PickupDeadlineService();
            orderService = new OrderService();
            menuService = new MenuService();
        }

        // DISPLAY ORDERS THAT ARE READY FOR PICKUP
        public void DisplayReadyOrders(int userID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            Console.WriteLine("\n===== ORDERS READY FOR PICKUP =====");

            bool found = false;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                if (savedUserID == userID &&
                    data[5] == "ReadyForPickup")
                {
                    found = true;

                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Order #" + data[0]);
                    Console.WriteLine("Total: PHP " + data[4]);
                    Console.WriteLine("Status: " +
                        ConsoleUI.FormatStatus(data[5]));
                    Console.WriteLine("Pickup Deadline: " + data[10]);
                }
            }

            if (!found)
            {
                Console.WriteLine("You have no orders ready for pickup.");
            }

            Console.WriteLine("--------------------------------");
        }

        // CONFIRM THAT THE CUSTOMER RECEIVED THEIR ORDER
        public bool ConfirmOrderReceived(int orderID, int userID)
        {
            // Update expired orders before confirming receipt.
            deadlineService.UpdateExpiredOrders();

            string[] records = fileManager.ReadFile("Orders.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedUserID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                // Check whether the order belongs to the customer.
                if (savedOrderID == orderID && savedUserID == userID)
                {
                    if (data[5] == "Unclaimed")
                    {
                        ConsoleUI.ShowWarning(
                            "The pickup deadline has passed. " +
                            "Your order is now marked as Unclaimed."
                        );

                        return false;
                    }

                    // Only ready orders can be confirmed.
                    if (data[5] != "ReadyForPickup")
                    {
                        ConsoleUI.ShowError(
                            "This order is not ready for pickup."
                        );

                        return false;
                    }

                    // Update the order status.
                    data[5] = "Received";
                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Orders.txt", records);

                    ConsoleUI.ShowSuccess(
                        "Order successfully marked as Received!"
                    );

                    // Cash payment still needs Concessionaire confirmation.
                    if (data[6] == "Cash" && data[8] == "Unpaid")
                    {
                        Console.WriteLine(
                            "Please wait for the Concessionaire " +
                            "to confirm your cash payment."
                        );
                    }

                    return true;
                }
            }

            ConsoleUI.ShowError(
                "Order not found or does not belong to your account."
            );

            return false;
        }

        // CANCEL A PENDING ORDER AND RETURN ITS STOCK
        public bool CancelOrder(int orderID, int userID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedUserID;
                int storeID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out savedUserID) ||
                    !int.TryParse(data[2], out storeID))
                {
                    continue;
                }

                // Check whether the order belongs to the customer.
                if (savedOrderID == orderID && savedUserID == userID)
                {
                    // Only pending orders can be canceled. This also stops
                    // the stock from being restored a second time.
                    if (data[5] != "Pending")
                    {
                        ConsoleUI.ShowError(
                            "This order cannot be canceled. " +
                            "Current status: " +
                            ConsoleUI.FormatStatus(data[5])
                        );

                        return false;
                    }

                    // Save the new status before restoring the stock.
                    data[5] = "Canceled";
                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Orders.txt", records);

                    RestoreStock(orderID, storeID);

                    string message =
                        "Your order #" + orderID + " has been canceled.";

                    // GCash money was already sent by the customer.
                    if (data[6] == "GCash" && data[8] != "Rejected")
                    {
                        message +=
                            " Please contact the Concessionaire about your GCash payment.";
                    }

                    notificationService.SendNotification(
                        userID,
                        message,
                        "OrderCanceled",
                        "Order"
                    );

                    ConsoleUI.ShowSuccess(message);

                    return true;
                }
            }

            ConsoleUI.ShowError(
                "Order not found or does not belong to your account."
            );

            return false;
        }

        // ADD THE ORDERED QUANTITIES BACK TO THE STORE'S MENU
        private void RestoreStock(int orderID, int storeID)
        {
            List<OrderItem> orderItems = orderService.GetOrderItems(orderID);
            List<MenuItem> menuItems = menuService.LoadMenu(storeID);

            foreach (OrderItem orderItem in orderItems)
            {
                foreach (MenuItem menuItem in menuItems)
                {
                    // Items already removed from the menu are skipped.
                    if (menuItem.ItemID == orderItem.ItemID)
                    {
                        menuItem.UpdateStock(
                            menuItem.Stock + orderItem.Quantity
                        );
                        break;
                    }
                }
            }

            menuService.SaveMenu(storeID, menuItems);
        }
    }
}
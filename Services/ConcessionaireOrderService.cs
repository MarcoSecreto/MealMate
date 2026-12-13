
using System;
using System.Globalization;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireOrderService
    {
        private FileManager fileManager;
        private OrderService orderService;
        private NotificationService notificationService;

        // Constructor
        public ConcessionaireOrderService()
        {
            fileManager = new FileManager();
            orderService = new OrderService();
            notificationService = new NotificationService();
        }

        // Find the newest pending order for a specific store
        public Order GetNextIncomingOrder(int storeID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            Order nextOrder = null;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int orderID;
                int userID;
                int savedStoreID;
                double totalAmount;
                DateTime orderDate;

                if (!int.TryParse(data[0], out orderID) ||
                    !int.TryParse(data[1], out userID) ||
                    !int.TryParse(data[2], out savedStoreID) ||
                    !DateTime.TryParse(data[3],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out orderDate) ||
                    !double.TryParse(data[4],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out totalAmount))
                {
                    continue;
                }

                // Only show pending orders for this store
                if (savedStoreID != storeID ||
                    data[5] != "Pending")
                {
                    continue;
                }

                // Check whether this order is newer
                if (nextOrder == null ||
                    orderDate > nextOrder.OrderDate ||
                    (orderDate == nextOrder.OrderDate &&
                     orderID > nextOrder.OrderID))
                {
                    DateTime? readyForPickupAt = null;
                    DateTime? pickupDeadline = null;

                    DateTime parsedDate;

                    if (DateTime.TryParse(data[9], out parsedDate))
                    {
                        readyForPickupAt = parsedDate;
                    }

                    if (DateTime.TryParse(data[10], out parsedDate))
                    {
                        pickupDeadline = parsedDate;
                    }

                    nextOrder = new Order(
                        orderID,
                        userID,
                        savedStoreID,
                        orderDate,
                        totalAmount,
                        data[5],
                        data[6],
                        data[7],
                        data[8],
                        readyForPickupAt,
                        pickupDeadline
                    );
                }
            }

            return nextOrder;
        }

        // Display only the next incoming order
        public void DisplayNextIncomingOrder(int storeID)
        {
            Order order = GetNextIncomingOrder(storeID);

            ConsoleUI.ShowSection("Incoming Order");

            if (order == null)
            {
                Console.WriteLine("No incoming orders.");
                return;
            }

            orderService.DisplayOrder(order.OrderID);

            Console.WriteLine("\nChoose an action:");
            Console.WriteLine("[1] Accept Order");
            Console.WriteLine("[2] Reject Order");
        }

        // Update the status of an incoming order
        private bool UpdateIncomingOrderStatus(
            int orderID, int storeID, string newStatus)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            List<string> updatedRecords = new List<string>();

            bool orderFound = false;
            int customerID = 0;

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length == 11)
                {
                    int savedOrderID;
                    int savedStoreID;
                    int savedUserID;

                    if (int.TryParse(data[0], out savedOrderID) &&
                        int.TryParse(data[1], out savedUserID) &&
                        int.TryParse(data[2], out savedStoreID) &&
                        savedOrderID == orderID &&
                        savedStoreID == storeID &&
                        data[5] == "Pending")
                    {
                        data[5] = newStatus;

                        customerID = savedUserID;
                        orderFound = true;
                    }
                }

                updatedRecords.Add(string.Join("|", data));
            }

            if (orderFound)
            {
                fileManager.WriteFile(
                    "Orders.txt",
                    updatedRecords.ToArray()
                );

                // Send a notification to the customer
                if (newStatus == "Accepted")
                {
                    notificationService.SendNotification(
                        customerID,
                        "Your order #" + orderID +
                        " has been accepted by the Concessionaire.",
                        "OrderAccepted",
                        "Order"
                    );
                }
                else if (newStatus == "Rejected")
                {
                    notificationService.SendNotification(
                        customerID,
                        "Your order #" + orderID +
                        " has been rejected by the Concessionaire.",
                        "OrderRejected",
                        "Order"
                    );
                }
            }

            return orderFound;
        }

        // Accept an incoming order
        public bool AcceptOrder(int orderID, int storeID)
        {
            bool success = UpdateIncomingOrderStatus(
                orderID,
                storeID,
                "Accepted"
            );

            if (success)
            {
                ConsoleUI.ShowSuccess("Order accepted successfully!");
                Console.WriteLine("Customer has been notified.");
            }
            else
            {
                ConsoleUI.ShowError("The order could not be accepted. It may have been canceled.");
            }

            return success;
        }

        // Reject an incoming order
        public bool RejectOrder(int orderID, int storeID)
        {
            bool success = UpdateIncomingOrderStatus(
                orderID,
                storeID,
                "Rejected"
            );

            if (success)
            {
                ConsoleUI.ShowSuccess("Order rejected.");
                Console.WriteLine("Customer has been notified.");
            }
            else
            {
                ConsoleUI.ShowError("The order could not be rejected. It may have been canceled.");
            }

            return success;
        }
    }
}

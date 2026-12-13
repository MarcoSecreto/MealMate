using System;
using System.Collections.Generic;
using System.Globalization;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class OrderService
    {
        private FileManager fileManager;
        private NotificationService notificationService;

        public OrderService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
        }

        // Generate the next available Order ID
        private int GenerateOrderID()
        {
            string[] orders = fileManager.ReadFile("Orders.txt");
            int highestID = 1000;

            foreach (string record in orders)
            {
                string[] data = record.Split('|');
                int savedID;

                if (data.Length > 0 &&
                    int.TryParse(data[0], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID + 1;
        }

        // Generate the next available Order Item ID
        private int GenerateOrderItemID()
        {
            string[] items = fileManager.ReadFile("OrderItems.txt");
            int highestID = 0;

            foreach (string record in items)
            {
                string[] data = record.Split('|');
                int savedID;

                if (data.Length > 0 &&
                    int.TryParse(data[0], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID + 1;
        }

        // Create and save a new order
        public Order CreateOrder(int userID, int storeID,
                                 double totalAmount,
                                 string paymentMethod,
                                 string paymentReferenceNumber)
        {
            int orderID = GenerateOrderID();
            DateTime orderDate = DateTime.Now;

            string orderStatus = "Pending";
            string paymentStatus;

            if (paymentMethod == "Cash")
            {
                paymentStatus = "Unpaid";
            }
            else
            {
                paymentStatus = "ForVerification";
            }

            Order newOrder = new Order(
                orderID, userID, storeID, orderDate,
                totalAmount, orderStatus, paymentMethod,
                paymentReferenceNumber, paymentStatus,
                null, null
            );

            string record =
                orderID + "|" +
                userID + "|" +
                storeID + "|" +
                orderDate.ToString("O") + "|" +
                totalAmount.ToString(CultureInfo.InvariantCulture) + "|" +
                orderStatus + "|" +
                paymentMethod + "|" +
                paymentReferenceNumber + "|" +
                paymentStatus + "||";

            fileManager.AppendToFile("Orders.txt", record);

            return newOrder;
        }

        // Add a food item to an existing order
        public OrderItem AddOrderItem(int orderID, int itemID,
                                      int quantity, double unitPrice)
        {
            if (quantity <= 0 || unitPrice < 0)
            {
                ConsoleUI.ShowError("Invalid quantity or price.");
                return null;
            }

            int orderItemID = GenerateOrderItemID();

            OrderItem newItem = new OrderItem(
                orderItemID, orderID, itemID, quantity, unitPrice
            );

            string record =
                orderItemID + "|" +
                orderID + "|" +
                itemID + "|" +
                quantity + "|" +
                unitPrice.ToString(CultureInfo.InvariantCulture) + "|" +
                newItem.Subtotal.ToString(CultureInfo.InvariantCulture);

            fileManager.AppendToFile("OrderItems.txt", record);

            return newItem;
        }

        // Retrieve all food items belonging to an order
        public List<OrderItem> GetOrderItems(int orderID)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string[] records = fileManager.ReadFile("OrderItems.txt");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 6)
                {
                    continue;
                }

                int orderItemID;
                int savedOrderID;
                int itemID;
                int quantity;
                double unitPrice;

                if (!int.TryParse(data[0], out orderItemID) ||
                    !int.TryParse(data[1], out savedOrderID) ||
                    !int.TryParse(data[2], out itemID) ||
                    !int.TryParse(data[3], out quantity) ||
                    !double.TryParse(data[4], NumberStyles.Float,
                        CultureInfo.InvariantCulture, out unitPrice))
                {
                    continue;
                }

                if (savedOrderID == orderID)
                {
                    OrderItem item = new OrderItem(
                        orderItemID, savedOrderID, itemID,
                        quantity, unitPrice
                    );

                    orderItems.Add(item);
                }
            }

            return orderItems;
        }

        // Convert a TXT record into an Order object
        private Order ConvertRecordToOrder(string record)
        {
            string[] data = record.Split('|');

            if (data.Length != 11)
            {
                return null;
            }

            int orderID;
            int userID;
            int storeID;
            double totalAmount;
            DateTime orderDate;

            if (!int.TryParse(data[0], out orderID) ||
                !int.TryParse(data[1], out userID) ||
                !int.TryParse(data[2], out storeID) ||
                !DateTime.TryParse(data[3], out orderDate) ||
                !double.TryParse(data[4], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out totalAmount))
            {
                return null;
            }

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

            return new Order(
                orderID, userID, storeID, orderDate,
                totalAmount, data[5], data[6], data[7],
                data[8], readyForPickupAt, pickupDeadline
            );
        }

        // Retrieve an order using its Order ID
        public Order GetOrderByID(int orderID)
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.OrderID == orderID)
                {
                    return order;
                }
            }

            return null;
        }

        // Retrieve all orders belonging to a specific user
        public List<Order> GetOrdersByUserID(int userID)
        {
            List<Order> userOrders = new List<Order>();
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.UserID == userID)
                {
                    userOrders.Add(order);
                }
            }

            return userOrders;
        }

        // Retrieve all orders belonging to a specific store
        public List<Order> GetOrdersByStoreID(int storeID)
        {
            List<Order> storeOrders = new List<Order>();
            string[] records = fileManager.ReadFile("Orders.txt");

            foreach (string record in records)
            {
                Order order = ConvertRecordToOrder(record);

                if (order != null && order.StoreID == storeID)
                {
                    storeOrders.Add(order);
                }
            }

            return storeOrders;
        }

        // Retrieve current orders belonging to a user
        public List<Order> GetCurrentOrders(int userID)
        {
            List<Order> currentOrders = new List<Order>();
            List<Order> userOrders = GetOrdersByUserID(userID);

            foreach (Order order in userOrders)
            {
                if (order.OrderStatus == "Pending" ||
                    order.OrderStatus == "Accepted" ||
                    order.OrderStatus == "ReadyForPickup")
                {
                    currentOrders.Add(order);
                }
            }

            return currentOrders;
        }

        // Retrieve past orders belonging to a user
        public List<Order> GetPastOrders(int userID)
        {
            List<Order> pastOrders = new List<Order>();
            List<Order> userOrders = GetOrdersByUserID(userID);

            foreach (Order order in userOrders)
            {
                if (order.OrderStatus == "Received" ||
                    order.OrderStatus == "Unclaimed" ||
                    order.OrderStatus == "Rejected" ||
                    order.OrderStatus == "Canceled")
                {
                    pastOrders.Add(order);
                }
            }

            return pastOrders;
        }

        // Display current orders
        public void DisplayCurrentOrders(int userID)
        {
            DisplayOrderList(
                GetCurrentOrders(userID), "You have no current orders.");
        }

        // Display past orders
        public void DisplayPastOrders(int userID)
        {
            DisplayOrderList(
                GetPastOrders(userID), "You have no past orders.");
        }

        // Display a complete order
        public void DisplayOrder(int orderID)
        {
            Order order = GetOrderByID(orderID);

            if (order == null)
            {
                ConsoleUI.ShowError("Order not found.");
                return;
            }

            ConsoleUI.ShowSection("Order #" + order.OrderID);
            Console.WriteLine("Customer : " + GetCustomerName(order.UserID));
            Console.WriteLine("Store    : " + GetStoreName(order.StoreID));
            Console.WriteLine("Date     : " +
                order.OrderDate.ToString("MMM dd, yyyy hh:mm tt"));
            Console.WriteLine("Status   : " +
                ConsoleUI.FormatStatus(order.OrderStatus));

            if (order.PickupDeadline.HasValue)
            {
                Console.WriteLine("Pick up by: " +
                    order.PickupDeadline.Value.ToString("MMM dd, hh:mm tt"));
            }

            Console.WriteLine();
            Console.WriteLine("{0,-24}{1,5}{2,10}{3,11}",
                "Item", "Qty", "Price", "Subtotal");
            ConsoleUI.ShowLine();

            foreach (OrderItem item in GetOrderItems(orderID))
            {
                Console.WriteLine("{0,-24}{1,5}{2,10:F2}{3,11:F2}",
                    GetItemName(order.StoreID, item.ItemID),
                    item.Quantity, item.UnitPrice, item.Subtotal);
            }

            ConsoleUI.ShowLine();
            Console.WriteLine("{0,-39}{1,11}",
                "TOTAL (PHP)", order.TotalAmount.ToString("F2"));

            Console.WriteLine("\nPayment  : " + order.PaymentMethod + " - " +
                ConsoleUI.FormatStatus(order.PaymentStatus));

            if (!string.IsNullOrEmpty(order.PaymentReferenceNumber))
            {
                Console.WriteLine("Reference: " +
                    order.PaymentReferenceNumber);
            }
        }

        // Display all orders belonging to a specific user
        public void DisplayUserOrders(int userID)
        {
            DisplayOrderList(
                GetOrdersByUserID(userID), "You have no orders yet.");
        }

        // Show a short summary of each order in a list
        private void DisplayOrderList(List<Order> orders, string emptyMessage)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            foreach (Order order in orders)
            {
                Console.WriteLine("Order #" + order.OrderID + "  [" +
                    ConsoleUI.FormatStatus(order.OrderStatus) + "]");
                Console.WriteLine("  Store  : " + GetStoreName(order.StoreID));
                Console.WriteLine("  Date   : " +
                    order.OrderDate.ToString("MMM dd, yyyy hh:mm tt"));

                foreach (OrderItem item in GetOrderItems(order.OrderID))
                {
                    Console.WriteLine("  - " + item.Quantity + " x " +
                        GetItemName(order.StoreID, item.ItemID));
                }

                Console.WriteLine("  Total  : PHP " +
                    order.TotalAmount.ToString("F2"));
                Console.WriteLine("  Payment: " + order.PaymentMethod + " - " +
                    ConsoleUI.FormatStatus(order.PaymentStatus));

                if (order.OrderStatus == "ReadyForPickup" &&
                    order.PickupDeadline.HasValue)
                {
                    Console.WriteLine("  Pick up by: " +
                        order.PickupDeadline.Value.ToString("MMM dd, hh:mm tt"));
                }

                ConsoleUI.ShowLine();
            }
        }

        // Find a store name using its ID
        public string GetStoreName(int storeID)
        {
            foreach (Store store in new StoreService().LoadStores())
            {
                if (store.StoreID == storeID)
                {
                    return store.StoreName;
                }
            }

            return "Store #" + storeID;
        }

        // Find a food name, even if it was later removed from the menu
        private string GetItemName(int storeID, int itemID)
        {
            foreach (MenuItem item in new MenuService().LoadMenu(storeID))
            {
                if (item.ItemID == itemID)
                {
                    return item.ItemName;
                }
            }

            return "Removed item #" + itemID;
        }

        // Find a customer's full name using their ID
        private string GetCustomerName(int userID)
        {
            foreach (string record in fileManager.ReadFile("Users.txt"))
            {
                string[] data = record.Split('|');
                int savedID;

                if (data.Length == 8 &&
                    int.TryParse(data[0], out savedID) && savedID == userID)
                {
                    return data[3] + " " + data[4];
                }
            }

            return "User #" + userID;
        }

        // Mark an accepted order as ready for pickup
        // Only the order's assigned store can perform this action
        public bool MarkOrderReadyForPickup(
            int orderID, int storeID, int pickupMinutes)
        {
            if (pickupMinutes <= 0)
            {
                ConsoleUI.ShowError("Invalid pickup time limit.");
                return false;
            }

            string[] records = fileManager.ReadFile("Orders.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 11)
                {
                    continue;
                }

                int savedOrderID;
                int savedStoreID;
                int customerID;

                if (!int.TryParse(data[0], out savedOrderID) ||
                    !int.TryParse(data[1], out customerID) ||
                    !int.TryParse(data[2], out savedStoreID))
                {
                    continue;
                }

                if (savedOrderID == orderID &&
                    savedStoreID == storeID &&
                    data[5] == "Accepted")
                {
                    DateTime readyTime = DateTime.Now;
                    DateTime deadline = readyTime.AddMinutes(pickupMinutes);

                    data[5] = "ReadyForPickup";
                    data[9] = readyTime.ToString("O");
                    data[10] = deadline.ToString("O");

                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Orders.txt", records);

                    // Notify the customer that the order is ready
                    notificationService.SendNotification(
                        customerID,
                        "Your order #" + orderID +
                        " is ready for pickup. Please collect it before " +
                        deadline.ToString("hh:mm tt") + ".",
                        "OrderReady",
                        "Order"
                    );

                    ConsoleUI.ShowSuccess(
                        "Order #" + orderID + " is ready for pickup.");
                    Console.WriteLine("Pickup deadline: " +
                        deadline.ToString("MMM dd, hh:mm tt"));
                    Console.WriteLine("The customer has been notified.");

                    return true;
                }
            }

            ConsoleUI.ShowError(
                "Order not found, does not belong to this store, or is not accepted."
            );

            return false;
        }
    }
}
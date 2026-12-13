using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class CustomerDashboardService
    {
        private OrderService orderService;
        private CustomerOrderService customerOrderService;
        private CustomerOrderingService customerOrderingService;
        private NotificationService notificationService;
        private PickupDeadlineService deadlineService;

        public CustomerDashboardService()
        {
            orderService = new OrderService();
            customerOrderService = new CustomerOrderService();
            customerOrderingService = new CustomerOrderingService();
            notificationService = new NotificationService();
            deadlineService = new PickupDeadlineService();
        }

        public void RunDashboard(int userID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                deadlineService.UpdateExpiredOrders();

                ConsoleUI.ShowHeader("Customer Dashboard");
                Console.WriteLine("[1] Place Order");
                Console.WriteLine("[2] Current Orders");
                Console.WriteLine("[3] Past Orders");
                Console.WriteLine("[4] Notifications (" +
                    notificationService.GetUnreadCount(userID) + " unread)");
                Console.WriteLine("[0] Logout");
                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine() ?? "0";

                switch (choice.Trim())
                {
                    case "1":
                        customerOrderingService.PlaceOrder(userID);
                        break;

                    case "2":
                        HandleCurrentOrders(userID);
                        break;

                    case "3":
                        HandlePastOrders(userID);
                        break;

                    case "4":
                        HandleNotificationMessages(userID);
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Enter a number from 0 to 4.");
                        ConsoleUI.Pause();
                        break;
                }
            }
        }

        // CURRENT ORDERS
        private void HandleCurrentOrders(int userID)
        {
            while (true)
            {
                deadlineService.UpdateExpiredOrders();

                ConsoleUI.ShowHeader("Current Orders");
                orderService.DisplayCurrentOrders(userID);

                if (orderService.GetCurrentOrders(userID).Count == 0)
                {
                    ConsoleUI.Pause();
                    return;
                }

                Console.WriteLine("\n[1] Confirm Order Received (Ready for Pickup only)");
                Console.WriteLine("[2] Cancel Order (Pending only)");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                if (choice == "0")
                {
                    return;
                }

                if (choice == "1")
                {
                    HandleOrderAction(userID, "ReadyForPickup");
                }
                else if (choice == "2")
                {
                    HandleOrderAction(userID, "Pending");
                }
                else
                {
                    ConsoleUI.ShowError("Invalid option. Enter 0, 1, or 2.");
                    ConsoleUI.Pause();
                }
            }
        }

        // Show the chosen order and ask before changing it
        private void HandleOrderAction(int userID, string requiredStatus)
        {
            int orderID = ConsoleUI.ReadNumber("Enter Order ID");

            if (orderID == 0)
            {
                return;
            }

            Order order = orderService.GetOrderByID(orderID);

            if (order == null || order.UserID != userID)
            {
                ConsoleUI.ShowError("That Order ID is not one of your orders.");
            }
            else if (order.OrderStatus != requiredStatus)
            {
                ConsoleUI.ShowError("Order #" + orderID + " is " +
                    ConsoleUI.FormatStatus(order.OrderStatus) +
                    ". This action needs a " +
                    ConsoleUI.FormatStatus(requiredStatus) + " order.");
            }
            else
            {
                orderService.DisplayOrder(orderID);

                if (requiredStatus == "Pending")
                {
                    if (ConsoleUI.Confirm("Cancel this order? This cannot be undone"))
                    {
                        customerOrderService.CancelOrder(orderID, userID);
                    }
                    else
                    {
                        Console.WriteLine("Your order was kept.");
                    }
                }
                else if (ConsoleUI.Confirm("Have you received this order?"))
                {
                    customerOrderService.ConfirmOrderReceived(orderID, userID);
                }
                else
                {
                    Console.WriteLine("The order was not changed.");
                }
            }

            ConsoleUI.Pause();
        }

        // PAST ORDERS
        private void HandlePastOrders(int userID)
        {
            ConsoleUI.ShowHeader("Past Orders");
            orderService.DisplayPastOrders(userID);
            ConsoleUI.Pause();
        }

        // NOTIFICATION MESSAGES
        private void HandleNotificationMessages(int userID)
        {
            while (true)
            {
                ConsoleUI.ShowHeader("Notifications");
                notificationService.DisplayNotifications(userID);

                int notificationID = ConsoleUI.ReadNumber(
                    "Enter a notification number to mark as read");

                if (notificationID == 0)
                {
                    return;
                }

                notificationService.MarkAsRead(notificationID, userID);
                ConsoleUI.Pause();
            }
        }
    }
}

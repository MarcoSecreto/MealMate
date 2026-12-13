
using System;
using System.Collections.Generic;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class ConcessionaireDashboardService
    {
        private ConcessionaireOrderService orderQueue;
        private OrderService orderService;
        private PickupDeadlineService deadlineService;
        private ConcessionairePaymentService paymentService;
        private ConcessionaireMenuService menuService;
        private ConcessionaireReportService reportService;

        public ConcessionaireDashboardService()
        {
            orderQueue = new ConcessionaireOrderService();
            orderService = new OrderService();
            deadlineService = new PickupDeadlineService();
            paymentService = new ConcessionairePaymentService();
            menuService = new ConcessionaireMenuService();
            reportService = new ConcessionaireReportService();
        }

        // MAIN DASHBOARD
        public void RunDashboard(int storeID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                deadlineService.UpdateExpiredOrders();

                ConsoleUI.ShowHeader("Concessionaire Dashboard");
                Console.WriteLine("Store: " +
                    orderService.GetStoreName(storeID) + "\n");
                Console.WriteLine("[1] Incoming Orders (" +
                    CountOrders(storeID, "Pending") + " pending)");
                Console.WriteLine("[2] Mark Order Ready for Pickup (" +
                    CountOrders(storeID, "Accepted") + " accepted)");
                Console.WriteLine("[3] Manage Payments");
                Console.WriteLine("[4] Manage Menu");
                Console.WriteLine("[5] View Reports");
                Console.WriteLine("[0] Logout");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        HandleIncomingOrders(storeID);
                        break;

                    case "2":
                        HandleReadyForPickup(storeID);
                        break;

                    case "3":
                        HandlePayments(storeID);
                        break;

                    case "4":
                        HandleMenuManagement(storeID);
                        break;

                    case "5":
                        HandleReports(storeID);
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Enter a number from 0 to 5.");
                        ConsoleUI.Pause();
                        break;
                }
            }
        }

        private int CountOrders(int storeID, string status)
        {
            int count = 0;

            foreach (Order order in orderService.GetOrdersByStoreID(storeID))
            {
                if (order.OrderStatus == status)
                {
                    count++;
                }
            }

            return count;
        }

        // INCOMING ORDERS
        private void HandleIncomingOrders(int storeID)
        {
            while (true)
            {
                ConsoleUI.ShowHeader("Incoming Order");

                Order incomingOrder =
                    orderQueue.GetNextIncomingOrder(storeID);

                if (incomingOrder == null)
                {
                    Console.WriteLine("There are no incoming orders.");
                    ConsoleUI.Pause();
                    return;
                }

                orderService.DisplayOrder(incomingOrder.OrderID);

                Console.WriteLine("\n[1] Accept Order");
                Console.WriteLine("[2] Reject Order");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                if (choice == "0")
                {
                    return;
                }

                if (choice == "1")
                {
                    if (ConsoleUI.Confirm("Accept this order?"))
                    {
                        orderQueue.AcceptOrder(incomingOrder.OrderID, storeID);
                        ConsoleUI.Pause();
                    }
                }
                else if (choice == "2")
                {
                    if (ConsoleUI.Confirm("REJECT this order? This cannot be undone"))
                    {
                        orderQueue.RejectOrder(incomingOrder.OrderID, storeID);
                        ConsoleUI.Pause();
                    }
                }
                else
                {
                    ConsoleUI.ShowError("Invalid option. Enter 0, 1, or 2.");
                    ConsoleUI.Pause();
                }
            }
        }

        // MARK ORDER READY FOR PICKUP
        private void HandleReadyForPickup(int storeID)
        {
            ConsoleUI.ShowHeader("Accepted Orders");

            if (CountOrders(storeID, "Accepted") == 0)
            {
                Console.WriteLine("There are no accepted orders.");
                ConsoleUI.Pause();
                return;
            }

            foreach (Order order in orderService.GetOrdersByStoreID(storeID))
            {
                if (order.OrderStatus == "Accepted")
                {
                    orderService.DisplayOrder(order.OrderID);
                }
            }

            int orderID = ConsoleUI.ReadNumber("Enter Order ID");

            if (orderID == 0)
            {
                return;
            }

            if (ConsoleUI.Confirm("Mark order #" + orderID +
                " ready? The customer gets 10 minutes to pick it up"))
            {
                orderService.MarkOrderReadyForPickup(orderID, storeID, 10);
                ConsoleUI.Pause();
            }
        }

        // PAYMENT MANAGEMENT
        private void HandlePayments(int storeID)
        {
            while (true)
            {
                ConsoleUI.ShowHeader("Payment Management");

                paymentService.DisplayPendingPayments(storeID);

                Console.WriteLine("\n[1] Confirm Cash Payment");
                Console.WriteLine("[2] Verify GCash Payment");
                Console.WriteLine("[3] Reject GCash Payment");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                if (choice == "0")
                {
                    return;
                }

                if (choice != "1" &&
                    choice != "2" &&
                    choice != "3")
                {
                    ConsoleUI.ShowError("Invalid option. Enter a number from 0 to 3.");
                    ConsoleUI.Pause();
                    continue;
                }

                int orderID = ConsoleUI.ReadNumber("Enter Order ID");

                if (orderID == 0)
                {
                    continue;
                }

                Order order = orderService.GetOrderByID(orderID);

                if (order == null || order.StoreID != storeID)
                {
                    ConsoleUI.ShowError("Order not found for this store.");
                    ConsoleUI.Pause();
                    continue;
                }

                orderService.DisplayOrder(orderID);

                if (choice == "1" &&
                    ConsoleUI.Confirm("Did you receive the cash payment?"))
                {
                    paymentService.ConfirmCashPayment(orderID, storeID);
                }
                else if (choice == "2" &&
                    ConsoleUI.Confirm("Does the reference number match your GCash record?"))
                {
                    paymentService.VerifyGcashPayment(orderID, storeID);
                }
                else if (choice == "3" &&
                    ConsoleUI.Confirm("REJECT this GCash payment?"))
                {
                    paymentService.RejectGcashPayment(orderID, storeID);
                }
                else
                {
                    Console.WriteLine("No changes were made.");
                }

                ConsoleUI.Pause();
            }
        }

        // MENU MANAGEMENT
        private void HandleMenuManagement(int storeID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.ShowHeader("Menu Management");
                Console.WriteLine("[1] View Menu");
                Console.WriteLine("[2] Add Menu Item");
                Console.WriteLine("[3] Update Item Availability");
                Console.WriteLine("[4] Remove Menu Item");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        menuService.DisplayMenu(storeID);
                        ConsoleUI.Pause();
                        break;

                    case "2":
                        menuService.AddMenuItem(storeID);
                        ConsoleUI.Pause();
                        break;

                    case "3":
                        menuService.UpdateItemAvailability(storeID);
                        ConsoleUI.Pause();
                        break;

                    case "4":
                        menuService.RemoveMenuItem(storeID);
                        ConsoleUI.Pause();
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

        // REPORTS
        private void HandleReports(int storeID)
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.ShowHeader("Store Reports");
                Console.WriteLine("[1] General Sales Report");
                Console.WriteLine("[2] Best-Selling Items");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        ConsoleUI.ShowHeader("General Sales Report");
                        reportService.DisplaySalesReport(storeID);
                        ConsoleUI.Pause();
                        break;

                    case "2":
                        ConsoleUI.ShowHeader("Best-Selling Items");
                        reportService.DisplayBestSellingItems(storeID);
                        ConsoleUI.Pause();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Enter 0, 1, or 2.");
                        ConsoleUI.Pause();
                        break;
                }
            }
        }
    }
}

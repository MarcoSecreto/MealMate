
using System;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminDashboardService
    {
        private AdminStoreService storeService;
        private AdminUserService userService;
        private AdminStoreAssignmentService assignmentService;

        public AdminDashboardService()
        {
            storeService = new AdminStoreService();
            userService = new AdminUserService();
            assignmentService = new AdminStoreAssignmentService();
        }

        public void RunDashboard()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.ShowHeader("Admin Dashboard");
                Console.WriteLine("[1] Manage Stores");
                Console.WriteLine("[2] Manage Users");
                Console.WriteLine("[3] Manage Store Assignments");
                Console.WriteLine("[0] Logout");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        HandleStoreManagement();
                        break;

                    case "2":
                        HandleUserManagement();
                        break;

                    case "3":
                        HandleStoreAssignmentManagement();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Enter a number from 0 to 3.");
                        Pause();
                        break;
                }
            }
        }

        // Store Management
        private void HandleStoreManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                ConsoleUI.ShowHeader("Store Management");
                Console.WriteLine("[1] View Stores");
                Console.WriteLine("[2] Add Store");
                Console.WriteLine("[3] Delete Store");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        storeService.DisplayStores();
                        break;

                    case "2":
                        storeService.AddStore();
                        break;

                    case "3":
                        storeService.DeleteStore();
                        break;

                    case "0":
                        isManaging = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Use a number from the menu.");
                        break;
                }

                if (isManaging)
                {
                    Pause();
                }
            }
        }

        // User Management
        private void HandleUserManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                ConsoleUI.ShowHeader("User Management");
                Console.WriteLine("[1] View Users");
                Console.WriteLine("[2] Add User");
                Console.WriteLine("[3] Delete User");
                Console.WriteLine("[4] Modify User Password");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        userService.DisplayUsers();
                        break;

                    case "2":
                        userService.AddUser();
                        break;

                    case "3":
                        userService.DeleteUser();
                        break;

                    case "4":
                        userService.ModifyUserPassword();
                        break;

                    case "0":
                        isManaging = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Use a number from the menu.");
                        break;
                }

                if (isManaging)
                {
                    Pause();
                }
            }
        }

        // Store Assignment Management
        private void HandleStoreAssignmentManagement()
        {
            bool isManaging = true;

            while (isManaging)
            {
                ConsoleUI.ShowHeader("Store Assignments");

                Console.WriteLine("[1] View Store Assignments");
                Console.WriteLine("[2] Assign Concessionaire to Store");
                Console.WriteLine("[3] Reassign Concessionaire to Another Store");
                Console.WriteLine("[4] Remove Store Assignment");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoose an option: ");

                string choice = (Console.ReadLine() ?? "0").Trim();

                switch (choice)
                {
                    case "1":
                        assignmentService.DisplayAssignments();
                        break;

                    case "2":
                        assignmentService.AssignConcessionaireToStore();
                        break;

                    case "3":
                        assignmentService.ReassignConcessionaireToStore();
                        break;

                    case "4":
                        assignmentService.RemoveAssignment();
                        break;

                    case "0":
                        isManaging = false;
                        break;

                    default:
                        ConsoleUI.ShowError("Invalid option. Use a number from the menu.");
                        break;
                }

                if (isManaging)
                {
                    Pause();
                }
            }
        }

        // Wait for the user before clearing the screen.
        private void Pause()
        {
            ConsoleUI.Pause();
        }
    }
}


using System;
using System.IO;
using FINALS_PROJECT_OOP.Services;

namespace FINALS_PROJECT_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            AuthenticationService authentication =
                new AuthenticationService();

            // Return to the login screen after each logout.
            while (true)
            {
                ConsoleUI.ShowHeader("Food Manager - Login");
                Console.WriteLine("Type 0 as the username to exit.\n");

                Console.Write("Username: ");
                string username = (Console.ReadLine() ?? "0").Trim();

                if (username == "0")
                {
                    break;
                }

                if (username == "")
                {
                    ConsoleUI.ShowError("Please enter your username.");
                    ConsoleUI.Pause();
                    continue;
                }

                string password = ConsoleUI.ReadPassword("Password: ");

                int userID;
                string role;

                Console.WriteLine();

                try
                {
                    if (authentication.Login(
                        username, password, out userID, out role))
                    {
                        ConsoleUI.Pause();
                        OpenDashboard(userID, role);
                    }
                    else
                    {
                        Console.WriteLine("Check your details and try again.");
                        ConsoleUI.Pause();
                    }
                }
                catch (IOException)
                {
                    ShowFileError();
                }
                catch (UnauthorizedAccessException)
                {
                    ShowFileError();
                }
            }

            Console.WriteLine("\nThank you for using Food Manager!");
        }

        // Open the dashboard based on the user's role.
        static void OpenDashboard(int userID, string role)
        {
            switch (role)
            {
                case "Student":
                case "Faculty":
                    new CustomerDashboardService().RunDashboard(userID);
                    break;

                case "Concessionaire":
                    int storeID = new AdminStoreAssignmentService()
                        .GetAssignedStoreID(userID);

                    if (storeID <= 0)
                    {
                        ConsoleUI.ShowWarning(
                            "You are not assigned to a store. Please contact the Admin.");
                        ConsoleUI.Pause();
                        return;
                    }

                    new ConcessionaireDashboardService().RunDashboard(storeID);
                    break;

                case "Admin":
                    new AdminDashboardService().RunDashboard();
                    break;

                default:
                    ConsoleUI.ShowError("Invalid user role.");
                    ConsoleUI.Pause();
                    break;
            }
        }

        static void ShowFileError()
        {
            ConsoleUI.ShowError(
                "A data file could not be opened. Close other programs using it and try again.");
            ConsoleUI.Pause();
        }
    }
}

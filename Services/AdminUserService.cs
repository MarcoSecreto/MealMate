
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminUserService
    {
        private FileManager fileManager;

        public AdminUserService()
        {
            fileManager = new FileManager();
        }

        // Check records for previously used User IDs.
        private int CheckUserIDs(
            string fileName,
            int userIDIndex,
            int expectedFields,
            int highestID)
        {
            string[] records = fileManager.ReadFile(fileName);

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != expectedFields)
                {
                    continue;
                }

                int savedID;

                if (int.TryParse(data[userIDIndex], out savedID))
                {
                    if (savedID > highestID)
                    {
                        highestID = savedID;
                    }
                }
            }

            return highestID;
        }

        // Generate a unique User ID.
        private int GenerateUserID()
        {
            int highestID = 0;

            highestID = CheckUserIDs(
                "Users.txt", 0, 8, highestID);

            highestID = CheckUserIDs(
                "Orders.txt", 1, 11, highestID);

            highestID = CheckUserIDs(
                "Notifications.txt", 1, 7, highestID);

            highestID = CheckUserIDs(
                "StoreAssignments.txt", 1, 4, highestID);

            return highestID + 1;
        }

        // Hash password using SHA256 and Base64.
        // This MUST match AuthenticationService.
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }

        // Display all registered users.
        public void DisplayUsers()
        {
            string[] records = fileManager.ReadFile("Users.txt");

            ConsoleUI.ShowSection("Registered Users");

            bool found = false;

            Console.WriteLine("{0,-5}{1,-18}{2,-22}{3,-16}{4}",
                "ID", "Username", "Name", "Role", "Status");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                {
                    continue;
                }

                found = true;

                Console.WriteLine("{0,-5}{1,-18}{2,-22}{3,-16}{4}",
                    data[0], data[1], data[3] + " " + data[4],
                    data[6], data[7]);
                Console.WriteLine("     " + data[5]);
            }

            if (!found)
            {
                Console.WriteLine("No registered users found.");
            }

            ConsoleUI.ShowLine();
        }

        // Add a new user account.
        public void AddUser()
        {
            ConsoleUI.ShowHeader("Add User");
            Console.WriteLine("Type C at any prompt to cancel.");

            string username;

            while (true)
            {
                username = ConsoleUI.ReadText("Username");

                if (username == null)
                {
                    Console.WriteLine("Adding user canceled.");
                    return;
                }

                // 0 is used to exit at the login screen.
                if (username != "0" && !UsernameExists(username))
                {
                    break;
                }

                ConsoleUI.ShowError("That username is not available. Try another.");
            }

            string password = ReadNewPassword();

            if (password == null)
            {
                Console.WriteLine("Adding user canceled.");
                return;
            }

            string firstName = ConsoleUI.ReadText("First name");

            if (firstName == null)
            {
                Console.WriteLine("Adding user canceled.");
                return;
            }

            string lastName = ConsoleUI.ReadText("Last name");

            if (lastName == null)
            {
                Console.WriteLine("Adding user canceled.");
                return;
            }

            string email = ConsoleUI.ReadText("Email");

            if (email == null)
            {
                Console.WriteLine("Adding user canceled.");
                return;
            }

            Console.WriteLine("\nSelect User Role:");
            Console.WriteLine("[1] Student");
            Console.WriteLine("[2] Faculty");
            Console.WriteLine("[3] Concessionaire");
            Console.WriteLine("[4] Admin");

            string role = "";

            while (role == "")
            {
                switch (ConsoleUI.ReadNumber("Choose a role"))
                {
                    case 0:
                        Console.WriteLine("Adding user canceled.");
                        return;

                    case 1:
                        role = "Student";
                        break;

                    case 2:
                        role = "Faculty";
                        break;

                    case 3:
                        role = "Concessionaire";
                        break;

                    case 4:
                        role = "Admin";
                        break;

                    default:
                        ConsoleUI.ShowError("Choose a number from 1 to 4.");
                        break;
                }
            }

            if (!ConsoleUI.Confirm("Create " + role + " account " + username + "?"))
            {
                Console.WriteLine("Adding user canceled.");
                return;
            }

            int userID = GenerateUserID();
            string passwordHash = HashPassword(password);

            string newRecord =
                userID + "|" +
                username + "|" +
                passwordHash + "|" +
                firstName + "|" +
                lastName + "|" +
                email + "|" +
                role + "|" +
                "Active";

            fileManager.AppendToFile("Users.txt", newRecord);

            ConsoleUI.ShowSuccess("User account created successfully!");
            Console.WriteLine("New User ID: " + userID);
            Console.WriteLine("Assigned Role: " + role);

            if (role == "Concessionaire")
            {
                ConsoleUI.ShowWarning(
                    "Remember to assign this Concessionaire to a store.");
            }
        }

        private bool UsernameExists(string username)
        {
            foreach (string record in fileManager.ReadFile("Users.txt"))
            {
                string[] data = record.Split('|');

                if (data.Length == 8 &&
                    data[1].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // Ask for a password twice. Returns null if the user cancels.
        private string ReadNewPassword()
        {
            while (true)
            {
                string password =
                    ConsoleUI.ReadPassword("\nPassword (C to cancel): ");

                if (password.ToUpper() == "C")
                {
                    return null;
                }

                if (string.IsNullOrWhiteSpace(password) ||
                    password.Contains("|"))
                {
                    ConsoleUI.ShowError("The password cannot be empty or contain |.");
                }
                else if (ConsoleUI.ReadPassword("Retype password: ") != password)
                {
                    ConsoleUI.ShowError("The passwords do not match. Try again.");
                }
                else
                {
                    return password;
                }
            }
        }

        // Check whether a Concessionaire has an active store assignment.
        private bool HasStoreAssignment(int userID)
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                {
                    continue;
                }

                int assignedUserID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    assignedUserID == userID)
                {
                    return true;
                }
            }

            return false;
        }

        // Delete an existing user account.
        public void DeleteUser()
        {
            ConsoleUI.ShowHeader("Delete User");

            DisplayUsers();

            int userID = ConsoleUI.ReadNumber("Enter User ID to delete");

            if (userID == 0)
            {
                return;
            }

            string[] records = fileManager.ReadFile("Users.txt");

            List<string> updatedRecords = new List<string>();

            bool found = false;
            string deletedName = "";

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                {
                    updatedRecords.Add(record);
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[0], out savedUserID))
                {
                    updatedRecords.Add(record);
                    continue;
                }

                if (savedUserID == userID)
                {
                    found = true;
                    deletedName = data[3] + " " + data[4] +
                        " (" + data[6] + ")";

                    if (data[6] == "Admin")
                    {
                        ConsoleUI.ShowError(
                            "Admin accounts cannot be deleted using this option."
                        );

                        return;
                    }

                    if (data[6] == "Concessionaire" &&
                        HasStoreAssignment(userID))
                    {
                        ConsoleUI.ShowError(
                            "This Concessionaire cannot be deleted " +
                            "because they are currently assigned to a store."
                        );

                        Console.WriteLine(
                            "Please remove their store assignment first."
                        );

                        return;
                    }
                }
                else
                {
                    updatedRecords.Add(record);
                }
            }

            if (!found)
            {
                ConsoleUI.ShowError("User not found. Use an ID from the list.");
                return;
            }

            if (!ConsoleUI.Confirm("Permanently delete " + deletedName + "?"))
            {
                Console.WriteLine("User deletion canceled.");
                return;
            }

            fileManager.WriteFile(
                "Users.txt",
                updatedRecords.ToArray()
            );

            ConsoleUI.ShowSuccess("User account deleted successfully.");
        }

        // Modify an existing user's password.
        public void ModifyUserPassword()
        {
            ConsoleUI.ShowHeader("Modify User Password");

            DisplayUsers();

            int userID = ConsoleUI.ReadNumber("Enter User ID");

            if (userID == 0)
            {
                return;
            }

            string[] records = fileManager.ReadFile("Users.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 8)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[0], out savedUserID))
                {
                    continue;
                }

                if (savedUserID == userID)
                {
                    Console.WriteLine("\nNew password for " + data[1]);

                    string newPassword = ReadNewPassword();

                    if (newPassword == null ||
                        !ConsoleUI.Confirm("Change the password of " + data[1] + "?"))
                    {
                        Console.WriteLine("The password was not changed.");
                        return;
                    }

                    data[2] = HashPassword(newPassword);

                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Users.txt", records);

                    ConsoleUI.ShowSuccess("Password updated successfully.");

                    return;
                }
            }

            ConsoleUI.ShowError("User not found. Use an ID from the list.");
        }
    }
}

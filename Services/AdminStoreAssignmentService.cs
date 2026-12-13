
using System;
using System.Collections.Generic;

namespace FINALS_PROJECT_OOP.Services
{
    public class AdminStoreAssignmentService
    {
        private FileManager fileManager;

        public AdminStoreAssignmentService()
        {
            fileManager = new FileManager();
        }

        // Display all current assignments.
        public void DisplayAssignments()
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            string[] users =
                fileManager.ReadFile("Users.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            ConsoleUI.ShowSection("Current Assignments");

            bool hasAssignments = false;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int userID;
                int storeID;

                if (!int.TryParse(data[1], out userID) ||
                    !int.TryParse(data[2], out storeID))
                    continue;

                ConsoleUI.ShowLine();
                Console.WriteLine("Assignment ID: " + data[0]);
                Console.WriteLine(
                    "Concessionaire: " + GetUserName(users, userID));
                Console.WriteLine(
                    "Store: " + GetStoreName(stores, storeID));
                Console.WriteLine("Date Assigned: " + FormatDate(data[3]));

                hasAssignments = true;
            }

            if (!hasAssignments)
            {
                Console.WriteLine("No store assignments found.");
            }

            ConsoleUI.ShowLine();
        }

        // Show a saved date in a readable form.
        private string FormatDate(string saved)
        {
            DateTime date;

            return DateTime.TryParse(saved, out date)
                ? date.ToString("MMM dd, yyyy")
                : saved;
        }

        // Assign a Concessionaire to a store.
        public void AssignConcessionaireToStore()
        {
            string[] users =
                fileManager.ReadFile("Users.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            ConsoleUI.ShowHeader("Assign Concessionaire");
            ConsoleUI.ShowSection("Active Concessionaires");

            bool hasConcessionaires = false;

            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length == 8 &&
                    data[6] == "Concessionaire" &&
                    data[7] == "Active")
                {
                    Console.WriteLine(
                        "User ID: " + data[0] +
                        " | Name: " + data[3] + " " + data[4]);

                    hasConcessionaires = true;
                }
            }

            if (!hasConcessionaires)
            {
                ConsoleUI.ShowError("No active Concessionaires found.");
                return;
            }

            ConsoleUI.ShowSection("Stores");

            bool hasStores = false;

            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length == 3)
                {
                    Console.WriteLine(
                        "Store ID: " + data[0] +
                        " | Store Name: " + data[1]);

                    hasStores = true;
                }
            }

            if (!hasStores)
            {
                ConsoleUI.ShowError("No stores found.");
                return;
            }

            int userID =
                ConsoleUI.ReadNumber("Enter Concessionaire User ID");

            if (userID == 0)
                return;

            if (!IsConcessionaire(users, userID))
            {
                ConsoleUI.ShowError("The selected user is not an active Concessionaire.");
                return;
            }

            // Check whether this Concessionaire already has an assignment.
            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedUserID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    assignedUserID == userID)
                {
                    ConsoleUI.ShowError("This Concessionaire is already assigned to a store.");

                    return;
                }
            }

            int storeID = ConsoleUI.ReadNumber("Enter Store ID");

            if (storeID == 0)
                return;

            if (!StoreExists(stores, storeID))
            {
                ConsoleUI.ShowError("Store not found.");
                return;
            }

            if (IsStoreAssigned(assignments, storeID))
            {
                ConsoleUI.ShowError("This store already has an assigned Concessionaire.");

                return;
            }

            if (!ConsoleUI.Confirm("Assign " + GetUserName(users, userID) +
                " to " + GetStoreName(stores, storeID) + "?"))
            {
                Console.WriteLine("No changes were made.");
                return;
            }

            int assignmentID = GenerateAssignmentID(assignments);

            string newAssignment =
                assignmentID + "|" +
                userID + "|" +
                storeID + "|" +
                DateTime.Now.ToString("O");

            fileManager.AppendToFile(
                "StoreAssignments.txt",
                newAssignment);

            ConsoleUI.ShowSuccess("Concessionaire successfully assigned to the store!");
        }

        // Reassign an existing Concessionaire to another store.
        public void ReassignConcessionaireToStore()
        {
            ConsoleUI.ShowHeader("Reassign Concessionaire");

            DisplayAssignments();

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            string[] stores =
                fileManager.ReadFile("Stores.txt");

            int assignmentID =
                ConsoleUI.ReadNumber("Enter Assignment ID to reassign");

            if (assignmentID == 0)
                return;

            int selectedIndex = -1;
            int currentStoreID = 0;
            int assignedUserID = 0;

            for (int i = 0; i < assignments.Length; i++)
            {
                string[] data = assignments[i].Split('|');

                if (data.Length != 4)
                    continue;

                int savedAssignmentID;

                if (int.TryParse(data[0], out savedAssignmentID) &&
                    savedAssignmentID == assignmentID)
                {
                    int.TryParse(data[1], out assignedUserID);
                    int.TryParse(data[2], out currentStoreID);
                    selectedIndex = i;
                    break;
                }
            }

            if (selectedIndex == -1)
            {
                ConsoleUI.ShowError("Assignment not found.");
                return;
            }

            string[] users = fileManager.ReadFile("Users.txt");

            if (!IsConcessionaire(users, assignedUserID))
            {
                ConsoleUI.ShowError("This assignment does not belong to an active Concessionaire.");

                return;
            }

            ConsoleUI.ShowSection("Stores");

            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length == 3)
                {
                    Console.WriteLine(
                        "Store ID: " + data[0] +
                        " | Store Name: " + data[1]);
                }
            }

            int newStoreID =
                ConsoleUI.ReadNumber("Enter the new Store ID");

            if (newStoreID == 0)
                return;

            if (!StoreExists(stores, newStoreID))
            {
                ConsoleUI.ShowError("Store not found.");
                return;
            }

            if (newStoreID == currentStoreID)
            {
                ConsoleUI.ShowError("The Concessionaire is already assigned to this store.");

                return;
            }

            // Make sure another Concessionaire is not assigned to the store.
            for (int i = 0; i < assignments.Length; i++)
            {
                if (i == selectedIndex)
                    continue;

                string[] data = assignments[i].Split('|');

                if (data.Length != 4)
                    continue;

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == newStoreID)
                {
                    ConsoleUI.ShowError("This store already has an assigned Concessionaire.");

                    return;
                }
            }

            if (!ConsoleUI.Confirm("Move " +
                GetUserName(users, assignedUserID) + " from " +
                GetStoreName(stores, currentStoreID) + " to " +
                GetStoreName(stores, newStoreID) + "?"))
            {
                Console.WriteLine("No changes were made.");
                return;
            }

            string[] selectedAssignment =
                assignments[selectedIndex].Split('|');

            selectedAssignment[2] = newStoreID.ToString();
            selectedAssignment[3] = DateTime.Now.ToString("O");

            assignments[selectedIndex] =
                string.Join("|", selectedAssignment);

            fileManager.WriteFile(
                "StoreAssignments.txt",
                assignments);

            ConsoleUI.ShowSuccess("Store assignment successfully updated!");
        }

        // Remove an existing assignment.
        public void RemoveAssignment()
        {
            ConsoleUI.ShowHeader("Remove Assignment");

            DisplayAssignments();

            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            int assignmentID =
                ConsoleUI.ReadNumber("Enter Assignment ID to remove");

            if (assignmentID == 0)
                return;

            List<string> updatedAssignments =
                new List<string>();

            bool found = false;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                {
                    updatedAssignments.Add(record);
                    continue;
                }

                int existingAssignmentID;

                if (int.TryParse(data[0], out existingAssignmentID) &&
                    existingAssignmentID == assignmentID)
                {
                    found = true;
                }
                else
                {
                    updatedAssignments.Add(record);
                }
            }

            if (!found)
            {
                ConsoleUI.ShowError("Assignment not found.");
                return;
            }

            if (!ConsoleUI.Confirm("Remove assignment #" + assignmentID + "?"))
            {
                Console.WriteLine("No changes were made.");
                return;
            }

            fileManager.WriteFile(
                "StoreAssignments.txt",
                updatedAssignments.ToArray());

            ConsoleUI.ShowSuccess("Store assignment successfully removed.");
        }

        // Get a Concessionaire's assigned Store ID.
        public int GetAssignedStoreID(int userID)
        {
            string[] assignments =
                fileManager.ReadFile("StoreAssignments.txt");

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedUserID;
                int assignedStoreID;

                if (int.TryParse(data[1], out assignedUserID) &&
                    int.TryParse(data[2], out assignedStoreID) &&
                    assignedUserID == userID)
                {
                    return assignedStoreID;
                }
            }

            return 0;
        }

        // Check whether a user is an active Concessionaire.
        private bool IsConcessionaire(string[] users, int userID)
        {
            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                    continue;

                int existingUserID;

                if (int.TryParse(data[0], out existingUserID) &&
                    existingUserID == userID &&
                    data[6] == "Concessionaire" &&
                    data[7] == "Active")
                {
                    return true;
                }
            }

            return false;
        }

        // Check whether a store exists.
        private bool StoreExists(string[] stores, int storeID)
        {
            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                    continue;

                int existingStoreID;

                if (int.TryParse(data[0], out existingStoreID) &&
                    existingStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Check whether a store already has an assignment.
        private bool IsStoreAssigned(string[] assignments, int storeID)
        {
            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int assignedStoreID;

                if (int.TryParse(data[2], out assignedStoreID) &&
                    assignedStoreID == storeID)
                {
                    return true;
                }
            }

            return false;
        }

        // Generate the next Assignment ID.
        private int GenerateAssignmentID(string[] assignments)
        {
            int highestID = 0;

            foreach (string record in assignments)
            {
                string[] data = record.Split('|');

                if (data.Length != 4)
                    continue;

                int existingID;

                if (int.TryParse(data[0], out existingID) &&
                    existingID > highestID)
                {
                    highestID = existingID;
                }
            }

            return highestID + 1;
        }

        // Find a user's full name using their User ID.
        private string GetUserName(string[] users, int userID)
        {
            foreach (string record in users)
            {
                string[] data = record.Split('|');

                if (data.Length != 8)
                    continue;

                int existingUserID;

                if (int.TryParse(data[0], out existingUserID) &&
                    existingUserID == userID)
                {
                    return data[3] + " " + data[4];
                }
            }

            return "Unknown User";
        }

        // Find a store name using its Store ID.
        private string GetStoreName(string[] stores, int storeID)
        {
            foreach (string record in stores)
            {
                string[] data = record.Split('|');

                if (data.Length != 3)
                    continue;

                int existingStoreID;

                if (int.TryParse(data[0], out existingStoreID) &&
                    existingStoreID == storeID)
                {
                    return data[1];
                }
            }

            return "Unknown Store";
        }
    }
}

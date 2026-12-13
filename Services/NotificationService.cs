
using System;
using System.Collections.Generic;
using System.Globalization;

namespace FINALS_PROJECT_OOP.Services
{
    public class NotificationService
    {
        private FileManager fileManager;

        public NotificationService()
        {
            fileManager = new FileManager();
        }

        // Generate the next available Notification ID
        private int GenerateNotificationID()
        {
            string[] records = fileManager.ReadFile("Notifications.txt");

            int highestID = 0;

            foreach (string record in records)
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

        // Create and save a notification for a user
        public void SendNotification(
            int userID,
            string message,
            string notificationType,
            string notificationCategory)
        {
            if (string.IsNullOrWhiteSpace(message) ||
                string.IsNullOrWhiteSpace(notificationType) ||
                string.IsNullOrWhiteSpace(notificationCategory) ||
                message.Contains("|") ||
                notificationType.Contains("|") ||
                notificationCategory.Contains("|"))
            {
                ConsoleUI.ShowError("Invalid notification information.");
                return;
            }

            int notificationID = GenerateNotificationID();
            DateTime dateCreated = DateTime.Now;

            string record =
                notificationID + "|" +
                userID + "|" +
                message + "|" +
                "false" + "|" +
                dateCreated.ToString("O", CultureInfo.InvariantCulture) + "|" +
                notificationType + "|" +
                notificationCategory;

            fileManager.AppendToFile("Notifications.txt", record);
        }

        // Retrieve notifications belonging to a specific user
        public List<string[]> GetUserNotifications(int userID)
        {
            List<string[]> userNotifications = new List<string[]>();

            string[] records = fileManager.ReadFile("Notifications.txt");

            foreach (string record in records)
            {
                string[] data = record.Split('|');

                if (data.Length != 7)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                if (savedUserID == userID)
                {
                    userNotifications.Add(data);
                }
            }

            return userNotifications;
        }

        // Display notifications from newest to oldest
        public void DisplayNotifications(int userID)
        {
            List<string[]> notifications = GetUserNotifications(userID);

            if (notifications.Count == 0)
            {
                Console.WriteLine("You have no notifications.");
                return;
            }

            for (int i = notifications.Count - 1; i >= 0; i--)
            {
                string[] data = notifications[i];
                string date = data[4];
                DateTime created;

                if (DateTime.TryParse(data[4], CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out created))
                {
                    date = created.ToString("MMM dd, hh:mm tt");
                }

                Console.WriteLine("#" + data[0] + "  " +
                    (data[3] == "true" ? "[Read]" : "[NEW]") + "  " +
                    data[6] + "  -  " + date);
                Console.WriteLine("  " + data[2]);
                ConsoleUI.ShowLine();
            }
        }

        // Count the notifications the user has not read
        public int GetUnreadCount(int userID)
        {
            int count = 0;

            foreach (string[] data in GetUserNotifications(userID))
            {
                if (data[3] != "true")
                {
                    count++;
                }
            }

            return count;
        }

        // Mark a notification as read
        public bool MarkAsRead(int notificationID, int userID)
        {
            string[] records = fileManager.ReadFile("Notifications.txt");

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                if (data.Length != 7)
                {
                    continue;
                }

                int savedNotificationID;
                int savedUserID;

                if (!int.TryParse(data[0], out savedNotificationID) ||
                    !int.TryParse(data[1], out savedUserID))
                {
                    continue;
                }

                if (savedNotificationID == notificationID &&
                    savedUserID == userID)
                {
                    data[3] = "true";

                    records[i] = string.Join("|", data);

                    fileManager.WriteFile("Notifications.txt", records);

                    ConsoleUI.ShowSuccess("Notification marked as read.");

                    return true;
                }
            }

            ConsoleUI.ShowError("Notification not found. Use a number shown in the list.");
            return false;
        }
    }
}

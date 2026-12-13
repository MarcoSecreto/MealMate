
using System;
using System.Globalization;

namespace FINALS_PROJECT_OOP.Services
{
    public class PickupDeadlineService
    {
        private FileManager fileManager;
        private NotificationService notificationService;

        public PickupDeadlineService()
        {
            fileManager = new FileManager();
            notificationService = new NotificationService();
        }

        public void UpdateExpiredOrders()
        {
            string[] records = fileManager.ReadFile("Orders.txt");

            bool hasChanges = false;

            for (int i = 0; i < records.Length; i++)
            {
                string[] data = records[i].Split('|');

                // Make sure the order record has all 11 fields.
                if (data.Length != 11)
                {
                    continue;
                }

                // Only check orders waiting for pickup.
                if (data[5] != "ReadyForPickup")
                {
                    continue;
                }

                int orderID;
                int userID;

                if (!int.TryParse(data[0], out orderID) ||
                    !int.TryParse(data[1], out userID))
                {
                    continue;
                }

                DateTime deadline;

                if (!DateTime.TryParse(
                    data[10],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out deadline))
                {
                    continue;
                }

                // Check whether the pickup deadline has passed.
                if (DateTime.Now > deadline)
                {
                    data[5] = "Unclaimed";

                    records[i] = string.Join("|", data);

                    hasChanges = true;

                    // Notify the customer.
                    notificationService.SendNotification(
                        userID,
                        "Your order #" + orderID +
                        " has passed its pickup deadline and is now marked as Unclaimed.",
                        "PickupExpired",
                        "Order"
                    );

                    Console.WriteLine(
                        "Order #" + orderID + " is now Unclaimed."
                    );
                }
            }

            // Save all updated order records.
            if (hasChanges)
            {
                fileManager.WriteFile("Orders.txt", records);
            }
        }
    }
}

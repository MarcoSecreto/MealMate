
using System;

namespace FINALS_PROJECT_OOP.Models
{
    public class Notification
    {
        // Attributes from UML
        private int notificationID;
        private string message;
        private bool isRead;
        private DateTime dateCreated;
        private string notificationType;
        private string notificationCategory;

        // Constructor
        public Notification(int notificationID, string message,
                            bool isRead, DateTime dateCreated,
                            string notificationType,
                            string notificationCategory)
        {
            this.notificationID = notificationID;
            this.message = message;
            this.isRead = isRead;
            this.dateCreated = dateCreated;
            this.notificationType = notificationType;
            this.notificationCategory = notificationCategory;
        }

        // Getters
        public int NotificationID
        {
            get { return notificationID; }
        }

        public string Message
        {
            get { return message; }
        }

        public bool IsRead
        {
            get { return isRead; }
        }

        public DateTime DateCreated
        {
            get { return dateCreated; }
        }

        public string NotificationType
        {
            get { return notificationType; }
        }

        public string NotificationCategory
        {
            get { return notificationCategory; }
        }

        // Methods from UML
        public void SendNotification()
        {
        }

        public void MarkAsRead()
        {
            isRead = true;
        }
    }
}

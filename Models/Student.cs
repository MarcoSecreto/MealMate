
using FINALS_PROJECT_OOP.Models;

namespace FINALS_PROJECT_OOP.Models
{
    public class Student : User
    {
        // Constructor
        public Student(int userID, string username, string passwordHash,
                       string firstName, string lastName, string email,
                       string accountStatus)
            : base(userID, username, passwordHash, firstName, lastName,
                   email, "Student", accountStatus)
        {
        }

        // Student methods from UML
        public void ViewStores()
        {
        }

        public void ViewMenu()
        {
        }

        public void PlaceOrder()
        {
        }

        public void ViewOrders()
        {
        }

        public void ViewNotifications()
        {
        }

        public void ConfirmOrderReceived()
        {
        }

        public void ViewCurrentOrders()
        {
        }

        public void ViewPastOrders()
        {
        }
    }
}

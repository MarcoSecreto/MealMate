
namespace FINALS_PROJECT_OOP.Models
{
    public class Concessionaire : User
    {
        // Constructor
        public Concessionaire(int userID, string username, string passwordHash,
                              string firstName, string lastName, string email,
                              string accountStatus)
            : base(userID, username, passwordHash, firstName, lastName,
                   email, "Concessionaire", accountStatus)
        {
        }

        // Order management methods from UML
        public void ViewIncomingOrders()
        {
        }

        public void AcceptOrder()
        {
        }

        public void RejectOrder()
        {
        }

        public void ViewPendingOrders()
        {
        }

        public void MarkOrderReadyForPickup()
        {
        }

        // Menu management methods
        public void ManageMenu()
        {
        }

        public void UpdateItemAvailability()
        {
        }

        public void UpdateStock()
        {
        }

        // Store management
        public void ViewAssignedStore()
        {
        }

        // Payment management
        public void ConfirmCashPayment()
        {
        }

        public void VerifyGcashPayment()
        {
        }

        // Reports and statistics
        public void ViewReports()
        {
        }

        public void GenerateSalesReport()
        {
        }

        public void ViewBestSellingItems()
        {
        }

        public void ViewSalesStatistics()
        {
        }
    }
}

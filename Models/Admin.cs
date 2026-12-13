
namespace FINALS_PROJECT_OOP.Models
{
    public class Admin : User
    {
        // Constructor
        public Admin(int userID, string username, string passwordHash,
                     string firstName, string lastName, string email,
                     string accountStatus)
            : base(userID, username, passwordHash, firstName, lastName,
                   email, "Admin", accountStatus)
        {
        }

        // Store management methods from UML
        public void AddStore()
        {
        }

        public void DeleteStore()
        {
        }

        public void ManageStores()
        {
        }

        // User management methods
        public void AddUser()
        {
        }

        public void DeleteUser()
        {
        }

        public void ManageUsers()
        {
        }

        public void ModifyUserPassword()
        {
        }

        // Concessionaire assignment
        public void AssignConcessionaireToStore()
        {
        }

        // Account management
        public void ManageAccounts()
        {
        }
    }
}

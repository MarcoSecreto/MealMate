
namespace FINALS_PROJECT_OOP.Models
{
    public abstract class User
    {
        // Attributes from UML
        protected int userID;
        protected string username;
        protected string passwordHash;
        protected string firstName;
        protected string lastName;
        protected string email;
        protected string role;
        protected string accountStatus;

        // Constructor
        public User(int userID, string username, string passwordHash,
                    string firstName, string lastName, string email,
                    string role, string accountStatus)
        {
            this.userID = userID;
            this.username = username;
            this.passwordHash = passwordHash;
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.role = role;
            this.accountStatus = accountStatus;
        }

        // Getters
        public int UserID { get { return userID; } }
        public string Username { get { return username; } }
        public string FirstName { get { return firstName; } }
        public string LastName { get { return lastName; } }
        public string Email { get { return email; } }
        public string Role { get { return role; } }
        public string AccountStatus { get { return accountStatus; } }

        // Other UML methods - for later
        public virtual void Logout()
        {
        }

        public virtual void UpdateProfile()
        {
        }

        public virtual void ChangePassword()
        {
        }
    }
}

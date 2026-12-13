
using System;
using System.Security.Cryptography;
using System.Text;

namespace FINALS_PROJECT_OOP.Services
{
    public class AuthenticationService
    {
        private FileManager fileManager;

        // Constructor
        public AuthenticationService()
        {
            fileManager = new FileManager();
        }

        // Convert password into SHA256 hash
        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }

        // Check login credentials
        public bool Login(string username, string password,
                          out int userID, out string role)
        {
            userID = 0;
            role = "";

            // Read user records from Users.txt
            string[] users = fileManager.ReadFile("Users.txt");

            string enteredPasswordHash = HashPassword(password);

            foreach (string user in users)
            {
                string[] data = user.Split('|');

                // Expected format: 8 fields
                if (data.Length != 8)
                {
                    continue;
                }

                int savedUserID;

                if (!int.TryParse(data[0], out savedUserID))
                {
                    continue;
                }

                string savedUsername = data[1];
                string savedPassword = data[2];
                string savedRole = data[6];
                string savedStatus = data[7];

                if (savedUsername == username &&
                    savedPassword == enteredPasswordHash)
                {
                    if (savedStatus != "Active")
                    {
                        Console.WriteLine("Account is inactive.");
                        return false;
                    }

                    userID = savedUserID;
                    role = savedRole;

                    Console.WriteLine("Login successful!");
                    return true;
                }
            }

            Console.WriteLine("Invalid username or password.");
            return false;
        }
    }
}

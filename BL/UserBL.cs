using ParkNRent.DL; // Needs access to Data Layer
using ParkNRent.Models; // Needs access to Models
using System;

namespace ParkNRent.BL
{
    public class UserBL
    {
        // 1. LOGIN LOGIC
        public User Login(string username, string password)
        {
            // Basic Validation
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null; // Don't even check DB if inputs are empty
            }

            UserDL dataLayer = new UserDL();
            return dataLayer.VerifyUser(username, password);
        }

        // 2. SIGN UP LOGIC
        // Returns true if successful, false if failed
        public bool SignUp(User user)
        {
            // Validation: Ensure mandatory fields are present
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            // Specific Validation for Customers
            if (user is Customer)
            {
                Customer c = (Customer)user;
                if (string.IsNullOrWhiteSpace(c.LicenseNumber)) return false; // Must have license
            }

            // Call Data Layer
            UserDL dataLayer = new UserDL();
            return dataLayer.AddUser(user);
        }
    }
}
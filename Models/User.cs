using System;

namespace ParkNRent.Models
{
    public abstract class User
    {
        // Matches SQL: UserId INT PRIMARY KEY
        public int UserId { get; set; }

        // Matches SQL: Username NVARCHAR(50)
        public string Username { get; set; }

        // Matches SQL: Password NVARCHAR(50)
        public string Password { get; set; }

        // Matches SQL: Role NVARCHAR(20)
        public string Role { get; set; }

        // Default Constructor
        public User() { }

        // Helper Constructor
        public User(string username, string password, string role)
        {
            this.Username = username;
            this.Password = password;
            this.Role = role;
        }
    }
}
using System;

namespace ParkNRent.Models
{
    public class Admin : User
    {
        // Matches SQL: ShiftDetails
        public string ShiftDetails { get; set; }

        public Admin()
        {
            // Automatically set the Role
            this.Role = "Admin";
        }
    }
}
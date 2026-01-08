using System;

namespace ParkNRent.Models
{
    public class Customer : User
    {
        // Matches SQL: LicenseNumber
        public string LicenseNumber { get; set; }

        // Matches SQL: WalletBalance DECIMAL(18,2)
        // We use 'decimal' in C# for money to avoid rounding errors
        public decimal WalletBalance { get; set; }

        public Customer()
        {
            // Automatically set the Role when this object is created
            this.Role = "Customer";
        }
    }
}
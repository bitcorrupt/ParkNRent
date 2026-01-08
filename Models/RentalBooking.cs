using System;

namespace ParkNRent.Models
{
    public class RentalBooking
    {
        // Matches SQL: BookingId INT PRIMARY KEY
        public int BookingId { get; set; }

        // Matches SQL: CustomerId INT (Foreign Key)
        public int CustomerId { get; set; }

        // Matches SQL: VehicleId INT (Foreign Key)
        public int VehicleId { get; set; }

        // Matches SQL: RentalDate DATETIME
        public DateTime RentalDate { get; set; }

        // Matches SQL: ReturnDate DATETIME
        public DateTime ReturnDate { get; set; }

        // Matches SQL: TotalCost DECIMAL
        public decimal TotalCost { get; set; }

        // Matches SQL: IsDriverRequested BIT
        public bool IsDriverRequested { get; set; }

        // Matches SQL: Status NVARCHAR
        public string Status { get; set; }

        public RentalBooking()
        {
            // Set defaults
            Status = "Active";
            RentalDate = DateTime.Now;
        }
    }
}
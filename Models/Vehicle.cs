using System;

namespace ParkNRent.Models
{
    public class Vehicle
    {
        // Matches SQL: VehicleId INT PRIMARY KEY
        public int VehicleId { get; set; }

        // Matches SQL: PlateNumber
        public string PlateNumber { get; set; }

        // Matches SQL: ModelName
        public string ModelName { get; set; }

        // Matches SQL: VehicleType (Car, Bike, Truck)
        public string VehicleType { get; set; }

        // Matches SQL: IsAvailable BIT
        public bool IsAvailable { get; set; }

        // Matches SQL: HourlyRate DECIMAL (For Parking)
        public decimal HourlyRate { get; set; }

        // Matches SQL: DailyRate DECIMAL (For Rentals)
        public decimal DailyRate { get; set; }

        public Vehicle()
        {
            // Default to available when created
            IsAvailable = true;
        }
    }
}
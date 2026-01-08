using System;

namespace ParkNRent.Models
{
    public class Truck : Vehicle
    {
        // Matches SQL: LoadCapacity (DECIMAL)
        public decimal LoadCapacity { get; set; }

        public Truck()
        {
            // Automatically set the type
            this.VehicleType = "Truck";
        }
    }
}
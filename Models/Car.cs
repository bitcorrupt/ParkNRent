using System;

namespace ParkNRent.Models
{
    public class Car : Vehicle
    {
        // Matches SQL: HasAC (BIT -> bool)
        public bool HasAC { get; set; }

        // Matches SQL: NumberOfDoors (INT -> int)
        public int NumberOfDoors { get; set; }

        public Car()
        {
            // Automatically set the type
            this.VehicleType = "Car";
        }
    }
}
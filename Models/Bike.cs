using System;

namespace ParkNRent.Models
{
    public class Bike : Vehicle
    {
        // Matches SQL: HasHelmet (BIT -> bool)
        public bool HasHelmet { get; set; }

        public Bike()
        {
            // Automatically set the type
            this.VehicleType = "Bike";
        }
    }
}
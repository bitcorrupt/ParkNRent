using System;

namespace ParkNRent.Models
{
    public class ParkingSlot
    {
        // Matches SQL: SlotId
        public int SlotId { get; set; }

        // Matches SQL: SlotNumber ("A-1")
        public string SlotNumber { get; set; }

        // Matches SQL: IsOccupied
        public bool IsOccupied { get; set; }

        // Matches SQL: SlotType ("Car", "Bike")
        public string SlotType { get; set; }

        public ParkingSlot()
        {
            IsOccupied = false; // Default to empty
            SlotType = "Car";
        }
    }
}
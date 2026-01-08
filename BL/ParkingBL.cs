using ParkNRent.DL;
using System;
using System.Data;

namespace ParkNRent.BL
{
    public class ParkingBL
    {
        // 1. ENTER PARKING
        // Returns the message to show the user (e.g., "Park at A-1")
        public string EnterParking(string plate, string type)
        {
            if (string.IsNullOrWhiteSpace(plate)) return "Error: License Plate is required.";

            ParkingDL dataLayer = new ParkingDL();
            string slot = dataLayer.ParkVehicle(plate, type);

            if (slot != null)
            {
                return "Success: Please park at Slot " + slot;
            }
            else
            {
                return "Sorry: Parking Full for " + type + "s.";
            }
        }

        // 2. EXIT PARKING (Calculate Fee)
        public string ExitParking(string plate, decimal hourlyRate, string type)
        {
            // We need to find the entry time first to calculate cost.
            // In a real app, we'd fetch the specific ticket. 
            // For this console simplicity, we will assume a generic duration or fetch it.
            // *Optimization*: Let's fetch the Active Ticket first.

            ParkingDL dataLayer = new ParkingDL();
            DataTable dt = dataLayer.GetActiveTickets();

            DataRow targetTicket = null;
            foreach (DataRow row in dt.Rows)
            {
                if (row["LicensePlate"].ToString() == plate)
                {
                    targetTicket = row;
                    break;
                }
            }

            if (targetTicket == null) return "Error: Vehicle not found or already paid.";

            // Calculate Duration
            DateTime entry = Convert.ToDateTime(targetTicket["EntryTime"]);
            DateTime exit = DateTime.Now;
            TimeSpan duration = exit - entry;

            double hours = duration.TotalHours;
            if (hours < 1) hours = 1; // Minimum charge 1 hour

            decimal amountToPay = (decimal)hours * hourlyRate;

            // Process Payment in DB
            bool success = dataLayer.CheckoutVehicle(plate, amountToPay, type);

            if (success)
            {
                return $"Success: Payment of ${amountToPay:F2} received. Have a safe trip!";
            }
            return "Error: Payment processing failed.";
        }

        // 3. DASHBOARD DATA
        public DataTable GetStatus()
        {
            ParkingDL dataLayer = new ParkingDL();
            return dataLayer.GetSlotStatus();
        }
    }
}
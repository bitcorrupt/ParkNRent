using ParkNRent.DL;
using ParkNRent.Models;
using System;
using System.Data;

namespace ParkNRent.BL
{
    public class RentalBL
    {
        // 1. CALCULATE ESTIMATED PRICE (Helper Method)
        public decimal CalculateTotal(decimal dailyRate, DateTime start, DateTime end, bool withDriver)
        {
            TimeSpan duration = end - start;
            int days = duration.Days;

            // If rented for less than 1 day, charge for 1 day
            if (days < 1) days = 1;

            decimal baseCost = days * dailyRate;

            if (withDriver)
            {
                baseCost += (days * 50); // $50 flat fee per day for driver
            }

            return baseCost;
        }

        // 2. CREATE BOOKING
        public string ProcessBooking(RentalBooking b, decimal vehicleRate)
        {
            // A. Validate Dates
            if (b.ReturnDate <= b.RentalDate)
            {
                return "Error: Return date must be after pickup date.";
            }

            // B. Calculate Final Cost
            b.TotalCost = CalculateTotal(vehicleRate, b.RentalDate, b.ReturnDate, b.IsDriverRequested);

            // C. Save to DB
            RentalDL dataLayer = new RentalDL();
            bool success = dataLayer.CreateBooking(b);

            if (success) return "Success: Booking Confirmed!";
            else return "Error: Could not save booking. Vehicle might be unavailable.";
        }

        // 3. GET HISTORY
        public DataTable GetUserHistory(int userId)
        {
            RentalDL dataLayer = new RentalDL();
            return dataLayer.GetMyRentals(userId);
        }

        // 4. GET ALL (For Admin)
        public DataTable GetAllBookings()
        {
            RentalDL dataLayer = new RentalDL();
            return dataLayer.GetAllRentals();
        }
    }
}
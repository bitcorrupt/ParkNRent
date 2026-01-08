using ParkNRent.DL;
using ParkNRent.Models;
using System;
using System.Data;

namespace ParkNRent.BL
{
    public class VehicleBL
    {
        // 1. ADD VEHICLE
        public bool AddVehicle(Vehicle v)
        {
            // A. General Validation
            if (string.IsNullOrWhiteSpace(v.PlateNumber) || string.IsNullOrWhiteSpace(v.ModelName))
            {
                return false;
            }

            // B. Price Validation (No negative money)
            if (v.HourlyRate < 0 || v.DailyRate < 0)
            {
                return false;
            }

            // C. Specific Type Validation (Polymorphism)
            if (v is Truck)
            {
                Truck t = (Truck)v;
                if (t.LoadCapacity <= 0) return false; // A truck must have capacity
            }
            else if (v is Car)
            {
                Car c = (Car)v;
                if (c.NumberOfDoors <= 0 || c.NumberOfDoors > 6) return false; // Realistic door check
            }

            // D. Call Data Layer
            VehicleDL dataLayer = new VehicleDL();
            return dataLayer.AddVehicle(v);
        }

        // 2. GET LIST
        public DataTable GetVehicleList()
        {
            VehicleDL dataLayer = new VehicleDL();
            return dataLayer.GetAllVehicles();
        }

        // 3. DELETE VEHICLE
        public bool RemoveVehicle(int id)
        {
            if (id <= 0) return false;

            VehicleDL dataLayer = new VehicleDL();
            return dataLayer.DeleteVehicle(id);
        }
        public bool UpdateVehicle(Vehicle v)
        {
            // Basic validation
            if (v.HourlyRate < 0) return false;

            VehicleDL dataLayer = new VehicleDL();
            return dataLayer.UpdateVehicle(v);
        }
    }
}
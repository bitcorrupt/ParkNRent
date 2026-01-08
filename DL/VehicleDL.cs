using ParkNRent.Models;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ParkNRent.DL
{
    public class VehicleDL
    {
        DbConnection db = new DbConnection();

        // 1. ADD VEHICLE (The "Polymorphism" Fix)
        public bool AddVehicle(Vehicle v)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Vehicles (PlateNumber, ModelName, VehicleType, HourlyRate, DailyRate, IsAvailable, " +
                                   "HasAC, NumberOfDoors, HasHelmet, LoadCapacity) " +
                                   "VALUES (@plate, @model, @type, @hr, @dr, 1, @ac, @doors, @helmet, @load)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Common Params
                    cmd.Parameters.AddWithValue("@plate", v.PlateNumber);
                    cmd.Parameters.AddWithValue("@model", v.ModelName);
                    cmd.Parameters.AddWithValue("@type", v.VehicleType);
                    cmd.Parameters.AddWithValue("@hr", v.HourlyRate);
                    cmd.Parameters.AddWithValue("@dr", v.DailyRate);

                    // POLYMORPHIC Params (Saving the specific data)
                    if (v is Car)
                    {
                        Car c = (Car)v;
                        cmd.Parameters.AddWithValue("@ac", c.HasAC);
                        cmd.Parameters.AddWithValue("@doors", c.NumberOfDoors);
                        // Nulls for others
                        cmd.Parameters.AddWithValue("@helmet", DBNull.Value);
                        cmd.Parameters.AddWithValue("@load", DBNull.Value);
                    }
                    else if (v is Bike)
                    {
                        Bike b = (Bike)v;
                        cmd.Parameters.AddWithValue("@helmet", b.HasHelmet);
                        // Nulls for others
                        cmd.Parameters.AddWithValue("@ac", DBNull.Value);
                        cmd.Parameters.AddWithValue("@doors", DBNull.Value);
                        cmd.Parameters.AddWithValue("@load", DBNull.Value);
                    }
                    else if (v is Truck)
                    {
                        Truck t = (Truck)v;
                        cmd.Parameters.AddWithValue("@load", t.LoadCapacity);
                        // Nulls for others
                        cmd.Parameters.AddWithValue("@ac", DBNull.Value);
                        cmd.Parameters.AddWithValue("@doors", DBNull.Value);
                        cmd.Parameters.AddWithValue("@helmet", DBNull.Value);
                    }

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception)
                {
                    return false; // Likely duplicate plate number
                }
            }
        }

        // 2. GET ALL VEHICLES (Returning Correct Types)
        public DataTable GetAllVehicles()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Vehicles";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // 3. DELETE VEHICLE
        public bool DeleteVehicle(int id)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Vehicles WHERE VehicleId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 4. UPDATE VEHICLE
        public bool UpdateVehicle(Vehicle v)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                // We only update common fields + rates for simplicity in this phase
                string query = "UPDATE Vehicles SET PlateNumber=@p, ModelName=@m, HourlyRate=@hr, DailyRate=@dr " +
                               "WHERE VehicleId=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", v.VehicleId);
                cmd.Parameters.AddWithValue("@p", v.PlateNumber);
                cmd.Parameters.AddWithValue("@m", v.ModelName);
                cmd.Parameters.AddWithValue("@hr", v.HourlyRate);
                cmd.Parameters.AddWithValue("@dr", v.DailyRate);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
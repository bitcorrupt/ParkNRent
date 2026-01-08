using ParkNRent.Models;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ParkNRent.DL
{
    public class RentalDL
    {
        DbConnection db = new DbConnection();

        // 1. CREATE A NEW BOOKING
        public bool CreateBooking(RentalBooking b)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO RentalBookings (CustomerId, VehicleId, RentalDate, ReturnDate, TotalCost, IsDriverRequested, Status) " +
                                   "VALUES (@cid, @vid, @start, @end, @cost, @driver, 'Active')";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cid", b.CustomerId);
                    cmd.Parameters.AddWithValue("@vid", b.VehicleId);
                    cmd.Parameters.AddWithValue("@start", b.RentalDate);
                    cmd.Parameters.AddWithValue("@end", b.ReturnDate);
                    cmd.Parameters.AddWithValue("@cost", b.TotalCost);
                    cmd.Parameters.AddWithValue("@driver", b.IsDriverRequested);

                    int rows = cmd.ExecuteNonQuery();

                    // IF booking successful, mark vehicle as Unavailable (0)
                    if (rows > 0)
                    {
                        string updateVehicle = "UPDATE Vehicles SET IsAvailable = 0 WHERE VehicleId = @vid";
                        SqlCommand cmdUpdate = new SqlCommand(updateVehicle, conn);
                        cmdUpdate.Parameters.AddWithValue("@vid", b.VehicleId);
                        cmdUpdate.ExecuteNonQuery();
                        return true;
                    }
                    return false;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // 2. VIEW HISTORY (For a specific customer)
        public DataTable GetMyRentals(int customerId)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                // We JOIN tables to show names (Car Model) instead of just numbers (VehicleId)
                string query = "SELECT r.BookingId, v.ModelName, r.RentalDate, r.ReturnDate, r.TotalCost, r.Status " +
                               "FROM RentalBookings r " +
                               "JOIN Vehicles v ON r.VehicleId = v.VehicleId " +
                               "WHERE r.CustomerId = @cid";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cid", customerId);

                // this reads data from databses and stores back
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // 3. VIEW ALL RENTALS (For Admin)
        public DataTable GetAllRentals()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT r.BookingId, u.Username, v.ModelName, r.TotalCost, r.Status " +
                               "FROM RentalBookings r " +
                               "JOIN Users u ON r.CustomerId = u.UserId " +
                               "JOIN Vehicles v ON r.VehicleId = v.VehicleId";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
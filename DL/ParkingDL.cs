using ParkNRent.Models;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ParkNRent.DL
{
    public class ParkingDL
    {
        DbConnection db = new DbConnection();

        // 1. PARK VEHICLE (Entry)
        // Returns the Slot Number (e.g., "A-1") if successful, or null if full
        public string ParkVehicle(string plate, string type)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                // A. Check for Available Slot
                string checkSlot = "SELECT TOP 1 SlotNumber FROM ParkingSlots WHERE SlotType=@type AND IsOccupied=0";
                SqlCommand cmdCheck = new SqlCommand(checkSlot, conn);
                cmdCheck.Parameters.AddWithValue("@type", type);

                object result = cmdCheck.ExecuteScalar();

                if (result != null)
                {
                    string slotNum = result.ToString();

                    // B. Mark Slot Occupied
                    string updateSlot = "UPDATE ParkingSlots SET IsOccupied=1 WHERE SlotNumber=@slot";
                    SqlCommand cmdSlot = new SqlCommand(updateSlot, conn);
                    cmdSlot.Parameters.AddWithValue("@slot", slotNum);
                    cmdSlot.ExecuteNonQuery();

                    // C. Issue Ticket
                    string insertTicket = "INSERT INTO ParkingTickets (LicensePlate, EntryTime, Status) VALUES (@plate, GETDATE(), 'Active')";
                    SqlCommand cmdTicket = new SqlCommand(insertTicket, conn);
                    cmdTicket.Parameters.AddWithValue("@plate", plate);
                    cmdTicket.ExecuteNonQuery();

                    return slotNum; // Return "A-1" to show user
                }

                return null; // No slots available
            }
        }

        // 2. CHECKOUT VEHICLE (Exit)
        public bool CheckoutVehicle(string plate, decimal amount, string type)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                // A. Update Ticket (Close it)
                string updateTicket = "UPDATE ParkingTickets SET ExitTime=GETDATE(), AmountPaid=@amt, Status='Paid' " +
                                      "WHERE LicensePlate=@plate AND Status='Active'";

                SqlCommand cmd = new SqlCommand(updateTicket, conn);
                cmd.Parameters.AddWithValue("@plate", plate);
                cmd.Parameters.AddWithValue("@amt", amount);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    // B. Free up a Slot
                    // Since we didn't link specific tickets to slots in the DB, we just free ONE occupied slot of this type.
                    string freeSlot = "UPDATE TOP (1) ParkingSlots SET IsOccupied=0 WHERE SlotType=@type AND IsOccupied=1";
                    SqlCommand cmdFree = new SqlCommand(freeSlot, conn);
                    cmdFree.Parameters.AddWithValue("@type", type);
                    cmdFree.ExecuteNonQuery();

                    return true;
                }
                return false;
            }
        }

        // 3. GET ACTIVE TICKETS (For Admin View)
        public DataTable GetActiveTickets()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM ParkingTickets WHERE Status='Active'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // 4. GET SLOT STATUS (Visual Dashboard)
        public DataTable GetSlotStatus()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT SlotNumber, SlotType, IsOccupied FROM ParkingSlots";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
using ParkNRent.Models;
using System;
using System.Data.SqlClient;
using System.Data;

namespace ParkNRent.DL
{
    public class UserDL
    {
        DbConnection db = new DbConnection();

        // 1. LOGIN METHOD (Returns the correct Child Object)
        public User VerifyUser(string username, string password)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    User u = null;

                    // POLYMORPHISM: Create the specific object based on Role
                    if (role == "Customer")
                    {
                        Customer c = new Customer();
                        c.LicenseNumber = reader["LicenseNumber"].ToString();
                        c.WalletBalance = Convert.ToDecimal(reader["WalletBalance"]);
                        u = c;
                    }
                    else if (role == "Admin")
                    {
                        Admin a = new Admin();
                        a.ShiftDetails = reader["ShiftDetails"].ToString();
                        u = a;
                    }
                    else if (role == "Chauffeur")
                    {
                        Chauffeur ch = new Chauffeur();
                        ch.LicenseCategory = reader["LicenseCategory"].ToString();
                        ch.ExperienceYears = Convert.ToInt32(reader["ExperienceYears"]);
                        u = ch;
                    }

                    // Fill common data
                    if (u != null)
                    {
                        u.UserId = Convert.ToInt32(reader["UserId"]);
                        u.Username = reader["Username"].ToString();
                        u.Password = reader["Password"].ToString();
                        u.Role = role;
                    }
                    return u;
                }
                return null; // Login failed
            }
        }

        // 2. SIGN UP METHOD (Saves Specific Data)
        public bool AddUser(User u)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Users (Username, Password, Role, LicenseNumber, WalletBalance, ShiftDetails, LicenseCategory, ExperienceYears) " +
                                   "VALUES (@u, @p, @r, @lic, @bal, @shift, @cat, @exp)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Common params
                    cmd.Parameters.AddWithValue("@u", u.Username);
                    cmd.Parameters.AddWithValue("@p", u.Password);
                    cmd.Parameters.AddWithValue("@r", u.Role);

                    // SPECIFIC params (The "Empty Wallet" Fix)
                    if (u is Customer)
                    {
                        Customer c = (Customer)u;
                        cmd.Parameters.AddWithValue("@lic", c.LicenseNumber);
                        cmd.Parameters.AddWithValue("@bal", c.WalletBalance);
                        // Others are null
                        cmd.Parameters.AddWithValue("@shift", DBNull.Value);
                        cmd.Parameters.AddWithValue("@cat", DBNull.Value);
                        cmd.Parameters.AddWithValue("@exp", DBNull.Value);
                    }
                    else if (u is Admin)
                    {
                        Admin a = (Admin)u;
                        cmd.Parameters.AddWithValue("@shift", a.ShiftDetails);
                        // Others are null
                        cmd.Parameters.AddWithValue("@lic", DBNull.Value);
                        cmd.Parameters.AddWithValue("@bal", DBNull.Value);
                        cmd.Parameters.AddWithValue("@cat", DBNull.Value);
                        cmd.Parameters.AddWithValue("@exp", DBNull.Value);
                    }
                    else if (u is Chauffeur)
                    {
                        Chauffeur ch = (Chauffeur)u;
                        cmd.Parameters.AddWithValue("@cat", ch.LicenseCategory);
                        cmd.Parameters.AddWithValue("@exp", ch.ExperienceYears);
                        // Others are null
                        cmd.Parameters.AddWithValue("@lic", DBNull.Value);
                        cmd.Parameters.AddWithValue("@bal", DBNull.Value);
                        cmd.Parameters.AddWithValue("@shift", DBNull.Value);
                    }

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception)
                {
                    return false; // Likely duplicate username
                }
            }
        }
    }
}
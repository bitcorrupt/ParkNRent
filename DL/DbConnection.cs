using System;
using System.Data.SqlClient;

namespace ParkNRent.DL
{
    public class DbConnection
    {
        // 1. CONNECTION STRING
        // "Data Source=." maps to localhost.
        // "Initial Catalog=ParkNRent_Final" maps to the new DB we created.
        // "Integrated Security=True" uses your Windows Login.
        private string connectionString = @"Data Source=localhost;Initial Catalog=ParkNRent_Final;Integrated Security=True";

        // 2. GET CONNECTION
        // Returns a new connection object.
        // We do NOT open it here. We open it inside 'using' blocks in other DL files.
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
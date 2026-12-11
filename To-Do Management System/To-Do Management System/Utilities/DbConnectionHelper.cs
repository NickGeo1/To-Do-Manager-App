using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace To_Do_Management_System.Utilities
{
    public static class DbConnectionHelper
    {
        public static string GetConnectionString(string server, string user, string password)
        {
            return new MySqlConnectionStringBuilder
            {
                Server = server,
                UserID = user,
                Password = password,
                Database = "tododb"
            }.ConnectionString;
        }

        public static (bool connected, string message) TestConnection(string connectionString)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                }

                return (true, "");
            }
            catch (Exception e)
            {
                return (false, e.Message);
            }
        }
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using To_Do_Management_System.Entities;

namespace To_Do_Management_System.Repositories
{
    public class UserRepository
    {
        private string _connectionString;

        public UserRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public bool UserExists(User user)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(username) from users where username = @un and password = @pw";

                MySqlCommand cmd1 = new MySqlCommand(query, conn);

                cmd1.Parameters.AddWithValue("@un", user.Username);
                cmd1.Parameters.AddWithValue("@pw", user.Password);

                int count = Convert.ToInt32(cmd1.ExecuteScalar());

                return count == 1;
            }

        }

        public bool UsernameExists(string userName)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(username) from users where username = @un";

                MySqlCommand cmd1 = new MySqlCommand(query, conn);

                cmd1.Parameters.AddWithValue("@un", userName);

                int count = Convert.ToInt32(cmd1.ExecuteScalar());

                return count == 1;
            }

        }

        public bool AddUser(User user)
        {          
            if (UsernameExists(user.Username))
                return false;

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                //If user does not exist add user to db
                string query = "INSERT INTO users (username, password) VALUES (@un, @pw)";

                MySqlCommand cmd2 = new MySqlCommand(query, conn);

                cmd2.Parameters.AddWithValue("@un", user.Username);
                cmd2.Parameters.AddWithValue("@pw", user.Password);

                cmd2.ExecuteNonQuery();

                return true;

            }
        }
        
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using To_Do_Management_System.Entities;
using To_Do_Management_System.Utilities;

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

                string query = "SELECT hashedpassword,salt from users where username = @un";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@un", user.Username);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return false;

                string storedHashedPassword = reader[0].ToString();
                string storedSalt = reader[1].ToString();

                string hashedGivenPassword = PasswordHasher.GenerateHash(user.Password, storedSalt);

                return storedHashedPassword.Equals(hashedGivenPassword);
            }

        }

        public bool AddUser(User user)
        {       
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                string query = "INSERT INTO users (username, hashedpassword, salt) VALUES (@un, @pw, @slt)";

                var passwordInfo = PasswordHasher.GenerateNewHash(user.Password);

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@un", user.Username);
                cmd.Parameters.AddWithValue("@pw", passwordInfo.hash);
                cmd.Parameters.AddWithValue("@slt", passwordInfo.salt);

                try
                {
                    // Throws exception if an existing username (PK) is inserted
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (MySqlException ex)
                {
                    return false;
                }

            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;

namespace TaskManagementSystem
{
    // Registration and sign-in against the Users table
    public class UserManager
    {
        private const int MinPasswordLength = 8;
        private const int MaxUsernameLength = 50;

        public void Register(
            string username, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
                throw new ArgumentException("Please fill all fields.");

            username = username.Trim();

            if (username.Length > MaxUsernameLength)
                throw new ArgumentException(
                    "Username cannot be longer than " +
                    MaxUsernameLength + " characters.");

            if (password.Length < MinPasswordLength)
                throw new ArgumentException(
                    "Password must contain at least " +
                    MinPasswordLength + " characters.");

            if (password != confirmPassword)
                throw new ArgumentException("Passwords do not match.");

            byte[] salt = PasswordHelper.GenerateSalt();
            byte[] hash = PasswordHelper.HashPassword(password, salt);

            string query = @"INSERT INTO Users
                (Username, PasswordHash, PasswordSalt)
                VALUES (@Username, @Hash, @Salt)";

            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50)
                        .Value = username;
                    cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32)
                        .Value = hash;
                    cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16)
                        .Value = salt;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (DatabaseHelper.IsDuplicateError(ex))
                    throw new InvalidOperationException(
                        "Username already exists. Please choose another one.");

                throw;
            }
        }

        // Returns null when the username or the password is wrong
        public User SignIn(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Please fill all fields.");

            string query = @"SELECT UserId, Username, PasswordHash, PasswordSalt
                FROM Users
                WHERE Username = @Username";

            using (SqlConnection con = DatabaseHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50)
                    .Value = username.Trim();

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    byte[] hash = (byte[])reader["PasswordHash"];
                    byte[] salt = (byte[])reader["PasswordSalt"];

                    if (!PasswordHelper.VerifyPassword(password, salt, hash))
                        return null;

                    return new User(
                        Convert.ToInt32(reader["UserId"]),
                        reader["Username"].ToString());
                }
            }
        }
    }
}

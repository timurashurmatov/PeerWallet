using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using PeerWallet.Models;

namespace PeerWallet.Data
{
    public class UserRepository
    {
        Database db;

        public UserRepository(Database db)
        {
            this.db = db;
        }

        public bool UserExists(string username)
        {
            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            SELECT 1 FROM Users
            WHERE Username = @u
            LIMIT 1;
            ";

            cmd.Parameters.AddWithValue("@u", username);

            return cmd.ExecuteScalar() != null;
        }

        public User? FindUser(string username)
        {
            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            SELECT Id, Username, HashedPassword, Salt, Balance
            FROM Users
            WHERE Username = @username
            LIMIT 1;
            ";

            cmd.Parameters.AddWithValue("@username", username);

            var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return new User(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetDecimal(4)
            );

        }

        public User CreateUser(string username, string hash, string salt)
        {
            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            INSERT INTO Users (Username, HashedPassword, Salt, Balance)
            VALUES (@username, @hash, @salt, @balance);
            ";

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.Parameters.AddWithValue("@salt", salt);
            cmd.Parameters.AddWithValue("@balance", 0);

            cmd.ExecuteNonQuery();

            return new User(username, hash, salt);
        }

        public void UpdateBalance(string username, decimal balance)
        {
            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            UPDATE Users
            SET Balance = @balance
            WHERE Username = @username;
            ";

            cmd.Parameters.AddWithValue("@balance", balance);
            cmd.Parameters.AddWithValue("@username", username);

            cmd.ExecuteNonQuery();
        }
    }
}

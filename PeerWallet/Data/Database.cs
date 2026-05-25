using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace PeerWallet.Data
{
    public class Database
    {
        public string _connectionString;
        public Database(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Initialize()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                HashedPassword TEXT NOT NULL,
                Salt TEXT NOT NULL,
                Balance NUMERIC NOT NULL
            );
            ";

            cmd.ExecuteNonQuery();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Sender TEXT NOT NULL,
                Receiver TEXT NOT NULL,
                Amount NUMERIC NOT NULL,
                Type TEXT NOT NULL,
                Time TEXT NOT NULL
            );
            ";

            cmd.ExecuteNonQuery();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Friends (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                User TEXT NOT NULL,
                FriendUser TEXT NOT NULL
            );
            ";

            cmd.ExecuteNonQuery();
        }
    }
}
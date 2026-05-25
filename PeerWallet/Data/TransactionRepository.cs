using Microsoft.Data.Sqlite;
using PeerWallet.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PeerWallet.Data
{
    public class TransactionRepository
    {
        private Database db;
        
        public TransactionRepository(Database db)
        {
            this.db = db;
        }

        public void Add(Transaction transaction)
        {
            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            INSERT INTO Transactions (Sender, Receiver, Amount, Type, Time)
            VALUES (@sender, @receiver, @amount, @type, @time);
            ";

            cmd.Parameters.AddWithValue("@sender", transaction.Sender);
            cmd.Parameters.AddWithValue("@receiver", transaction.Receiver);
            cmd.Parameters.AddWithValue("@amount", transaction.Amount);
            cmd.Parameters.AddWithValue("@type", transaction.Type);
            cmd.Parameters.AddWithValue("@time", transaction.Time.ToString("o"));

            cmd.ExecuteNonQuery();
        }

        public List<Transaction> GetByUser(string username)
        {
            var transactions = new List<Transaction>();

            using var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            SELECT Id, Sender, Receiver, Amount, Type, Time
            FROM Transactions
            WHERE Sender = @username OR Receiver = @username
            ORDER BY Id DESC;
            ";

            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                transactions.Add(new Transaction
                {
                    Id = reader.GetInt32(0),
                    Sender = reader.GetString(1),
                    Receiver = reader.GetString(2),
                    Amount = reader.GetDecimal(3),
                    Type = reader.GetString(4),
                    Time = DateTime.Parse(reader.GetString(5))
                });
            }

            return transactions;
        }
    }
}

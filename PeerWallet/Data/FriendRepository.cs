using Microsoft.Data.Sqlite;
using PeerWallet.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Data
{
    public class FriendRepository
    {
        Database db;
        UserRepository userRepository;
        public FriendRepository(Database db)
        {
            this.db = db;
            userRepository = new UserRepository(db);
        }

        public bool Add(string user, string friendUser)
        {
            if (userRepository.UserExists(friendUser) == false)
                return false;

            var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            INSERT INTO Friends (User, FriendUser)
            VALUES (@user, @friendUser);
            ";

            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@friendUser", friendUser);

            cmd.ExecuteNonQuery();

            return true;
        }

        public bool AlreadyFriend(string user, string friendUser)
        {
            var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            SELECT FriendUser
            FROM Friends
            WHERE User = @user
            AND FriendUser = @friendUser
            ";

            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@friendUser", friendUser);

            var result = cmd.ExecuteScalar();
            long count = Convert.ToInt64(result ?? 0L);

            return count > 0;
        }

        public List<Friend>? GetFriends(string user)
        {
            var friends = new List<Friend>();
            var connection = new SqliteConnection(db._connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();

            cmd.CommandText = @"
            SELECT Id, FriendUser
            FROM Friends
            WHERE User = @user
            ORDER BY Id ASC;
            ";

            cmd.Parameters.AddWithValue("@user", user);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                friends.Add(new Friend
                {
                    Id = reader.GetInt32(0),
                    User = user,
                    FriendUser = reader.GetString(1)
                });
            }

            return friends;
        }
    }
}

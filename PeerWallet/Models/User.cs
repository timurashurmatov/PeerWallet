using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Models
{
    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string Hashedpassword { get; private set; }
        public string Salt { get; private set; }
        public decimal Balance { get; private set; }

        public User()
        {

        }

        public User(string username, string hash, string salt)
        {
            Username = username;
            Hashedpassword = hash;
            Salt = salt;
        }

        public User(int id, string username, string hashedpassword, string salt, decimal balance)
        {
            Id = id;
            Username = username;
            Hashedpassword = hashedpassword;
            Salt = salt;
            Balance = balance;
        }

        public void ChangeBalance(decimal amount)
        {
            Balance += amount;
        }
    }
}

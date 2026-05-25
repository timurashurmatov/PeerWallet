using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public DateTime Time { get; set; }

        public Transaction(string sender, string receiver, decimal amount, string type, DateTime time)
        {
            Sender = sender;
            Receiver = receiver;
            Amount = amount;
            Type = type;
            Time = time;
        }

        public Transaction()
        {

        }
    }
}

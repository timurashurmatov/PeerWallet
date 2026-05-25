using PeerWallet.Data;
using PeerWallet.Models;
using System;
using System.Collections.Generic;
using System.Text;
using PeerWallet.Models;

namespace PeerWallet.Services
{
    public class TransactionService
    {
        TransactionRepository transactionsRepository;
        public TransactionService(Database db)
        {
            transactionsRepository = new TransactionRepository(db);
        }

        public void AddTransaction(string sender, string receiver, decimal amount, string type)
        {
            var transaction = new Transaction(sender, receiver, amount, type, DateTime.UtcNow);
            transactionsRepository.Add(transaction);
        }

        public List<Transaction> LoadTransactions(string username)
        {
            return transactionsRepository.GetByUser(username);
        }
    }
}

using PeerWallet.Data;
using PeerWallet.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Services
{
    public class TransferService
    {
        private readonly UserRepository userRepository;

        public TransferService(Database db)
        {
            userRepository = new UserRepository(db);
        }

        public int Transfer(string transferingUsername, string username, decimal amount)
        {
            User foundUser = userRepository.FindUser(username);
            User transferingUser = userRepository.FindUser(transferingUsername);

            if (foundUser == null)
            {
                return 1;
            }

            if (amount > transferingUser.Balance || amount <= 0)
            {
                return 2;
            }

            foundUser.ChangeBalance(amount);
            userRepository.UpdateBalance(username, foundUser.Balance);

            transferingUser.ChangeBalance(-amount);
            userRepository.UpdateBalance(transferingUsername, transferingUser.Balance);

            return 0;
        }
    }
}

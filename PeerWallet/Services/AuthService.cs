using PeerWallet.Data;
using PeerWallet.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Services
{
    public class AuthService
    {
        private readonly UserRepository userRepository;

        public AuthService(Database db)
        {
            userRepository = new UserRepository(db);
        }

        public User? Register(string username, string password, out int error)
        {
            if (username.Length < 4 || username.Length > 16)
            {
                error = 1;
                return null;
            }
            if (password.Length < 8)
            {
                error = 2;
                return null;
            }
            if (userRepository.UserExists(username))
            {
                error = 3;
                return null;
            }

            string hash, salt;

            (hash, salt) = Hashing.HashPassword(password);

            error = 0;
            return userRepository.CreateUser(username, hash, salt);
        }

        public User? LogIn(string username, string password)
        {
            User? loggedUser = userRepository.FindUser(username);

            if (loggedUser == null)
            {
                return null;
            }

            bool valid = Hashing.VerifyPassword(password, loggedUser.Hashedpassword, loggedUser.Salt);

            return valid ? loggedUser : null;
        }
    }
}

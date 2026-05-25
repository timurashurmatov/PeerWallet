using PeerWallet.Models;
using PeerWallet.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Services
{
    public class FriendService
    {
        private FriendRepository friendRepository;

        public FriendService(Database db)
        {
            friendRepository = new FriendRepository(db);
        }
        public List<Friend>? LoadFriends(string user)
        {
            return friendRepository.GetFriends(user);
        }

        public int AddFriend(string user, string friendUser)
        {
            if (friendUser == null)
                return 1;
            if (friendUser == user)
                return 2;
            if (friendRepository.AlreadyFriend(user, friendUser))
                return 3;
            if (!friendRepository.Add(user, friendUser))
                return 4;

            friendRepository.Add(friendUser, user);
            return 0;
        }
    }
}

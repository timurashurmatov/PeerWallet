using System;
using System.Collections.Generic;
using System.Text;

namespace PeerWallet.Models
{
    public class Friend
    {
        public int Id { get; set; }
        public string User { get; set; }
        public string FriendUser { get; set; }

        public Friend(int id, string user, string friendUser)
        {
            Id = id;
            User = user;
            FriendUser = friendUser;
        }

        public Friend()
        {

        }
    }
}

//DEPRECATED IDEA

using System;

namespace VideoRentLib.Core.Models
{
    public class WebAccount
    {
        public int AccountId { get; set; }
        public int ClientId { get; set; }
        
        public string Username { get; set; }

        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public int PasswordIterations { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

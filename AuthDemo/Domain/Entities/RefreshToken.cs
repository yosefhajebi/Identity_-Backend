using System;

namespace AuthDemo.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public bool IsRevoked { get; set; } = false;
        public Guid UserId { get; set; }
        public User? User { get; set; } // Navigation Property
    }
}

using System;

namespace AuthDemo.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }  // شناسه کاربر
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // هش‌شده، نه رمز اصلی
        //public string Role { get; set; } = "User"; // نقش پیش‌فرض
        public Guid RoleId { get; set; }
        public Role? Role { get; set; } // Navigation Property

        public List<RefreshToken> RefreshTokens { get; set; } = new();
    }
}

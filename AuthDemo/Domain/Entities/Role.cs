using System;

namespace AuthDemo.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty; // مثلاً "Admin" یا "User"
        public string? Description { get; set; } // توضیح اختیاری برای نقش
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    }
}

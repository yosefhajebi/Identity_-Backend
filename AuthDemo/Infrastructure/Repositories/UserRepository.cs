using AuthDemo.Domain.Entities;
using AuthDemo.Domain.Interfaces;
using AuthDemo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthDemo.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) => _context = context;

        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);
        public async Task<User?> GetByEmailAsync(string email) =>
            await _context.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Email == email);

        public async Task<User?> GetByIdAsync(Guid id) =>
            await _context.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == id);

        public async Task UpdateAsync(User user) => _context.Users.Update(user);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}

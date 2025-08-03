using AuthDemo.Domain.Entities;
using AuthDemo.Domain.Interfaces;
using AuthDemo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthDemo.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        public RoleRepository(ApplicationDbContext context) => _context = context;

        public async Task<List<Role>> GetAllAsync() => await _context.Roles.ToListAsync();
        public async Task<Role?> GetByNameAsync(string name) =>
            await _context.Roles.FirstOrDefaultAsync(r => r.Name == name);
        public async Task AddAsync(Role role) => await _context.Roles.AddAsync(role);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}

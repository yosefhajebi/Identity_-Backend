using AuthDemo.Domain.Entities;

namespace AuthDemo.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllAsync();
        Task<Role?> GetByNameAsync(string name);
        Task AddAsync(Role role);
        Task SaveChangesAsync();
    }
}

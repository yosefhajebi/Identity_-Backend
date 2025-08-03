public class PermissionLoader : IPermissionLoader
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMemoryCache _cache;

    public PermissionLoader(ApplicationDbContext dbContext, IMemoryCache cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }
    // public async Task<IEnumerable<string>> LoadPermissionsAsync()
    // {
    //     return await _dbContext.Permissions
    //         .Select(p => p.Name)
    //         .ToListAsync();
    // }
    public async Task<IEnumerable<string>> LoadPermissionsAsync()
    {
        if (!_cache.TryGetValue("Permissions", out List<string> permissions))
        {
            permissions = await _dbContext.Permissions
                .Select(p => p.Name)
                .ToListAsync();

            // تنظیم کش با زمان انقضا (مثلاً 1 ساعت)
            _cache.Set("Permissions", permissions, TimeSpan.FromHours(1));
        }

        return permissions;
    }
}

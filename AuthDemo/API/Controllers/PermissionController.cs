public class PermissionController : ControllerBase
{
    private readonly IMemoryCache _cache;

    public PermissionController(IMemoryCache cache)
    {
        _cache = cache;
    }

    [HttpPost("api/permissions")]
    public async Task<IActionResult> AddPermission(PermissionDto dto)
    {
        // ذخیره‌سازی Permission جدید در دیتابیس...
        
        _cache.Remove("Permissions"); // کش رو پاک می‌کنیم

        return Ok();
    }
}

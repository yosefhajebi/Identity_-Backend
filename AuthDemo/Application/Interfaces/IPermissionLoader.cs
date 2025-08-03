public interface IPermissionLoader
{
    Task<IEnumerable<string>> LoadPermissionsAsync();
}
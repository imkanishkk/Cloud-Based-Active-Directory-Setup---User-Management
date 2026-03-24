using CloudDirectory.Api.Models;

namespace CloudDirectory.Api.Services;

public interface IRoleService
{
    IReadOnlyCollection<DirectoryRole> GetAll();
}

public sealed class RoleService : IRoleService
{
    private readonly DirectoryStore _store;

    public RoleService(DirectoryStore store)
    {
        _store = store;
    }

    public IReadOnlyCollection<DirectoryRole> GetAll()
    {
        return _store.Roles
            .OrderBy(role => role.Name)
            .ToList();
    }
}

using CloudDirectory.Api.Models;
using CloudDirectory.Api.Security;

namespace CloudDirectory.Api.Services;

public sealed class DataSeeder
{
    private readonly DirectoryStore _store;

    public DataSeeder(DirectoryStore store)
    {
        _store = store;
    }

    public void Seed()
    {
        if (_store.Roles.Count > 0)
        {
            return;
        }

        var adminRole = new DirectoryRole
        {
            Name = "Admin",
            Description = "Full directory administration access.",
            Permissions =
            {
                PermissionCatalog.ManageUsers,
                PermissionCatalog.ViewUsers,
                PermissionCatalog.ManageGroups,
                PermissionCatalog.ViewGroups,
                PermissionCatalog.ManageRoles,
                PermissionCatalog.ViewAudit,
                PermissionCatalog.ResetPasswords
            }
        };

        var managerRole = new DirectoryRole
        {
            Name = "Manager",
            Description = "Can manage team users and review access.",
            Permissions =
            {
                PermissionCatalog.ViewUsers,
                PermissionCatalog.ViewGroups,
                PermissionCatalog.ResetPasswords
            }
        };

        var auditorRole = new DirectoryRole
        {
            Name = "Auditor",
            Description = "Read-only access to security activity.",
            Permissions =
            {
                PermissionCatalog.ViewUsers,
                PermissionCatalog.ViewGroups,
                PermissionCatalog.ViewAudit
            }
        };

        var userRole = new DirectoryRole
        {
            Name = "User",
            Description = "Basic end-user access.",
            Permissions = { PermissionCatalog.ViewUsers }
        };

        _store.Roles.AddRange(new[] { adminRole, managerRole, auditorRole, userRole });

        var itGroup = new DirectoryGroup
        {
            Name = "IT",
            Permissions = { PermissionCatalog.ManageUsers, PermissionCatalog.ManageGroups, PermissionCatalog.ResetPasswords }
        };

        var hrGroup = new DirectoryGroup
        {
            Name = "HR",
            Permissions = { PermissionCatalog.ViewUsers, PermissionCatalog.ViewGroups }
        };

        _store.Groups.AddRange(new[] { itGroup, hrGroup });

        var admin = new DirectoryUser
        {
            DisplayName = "Ava Admin",
            Email = "admin@cloudlocal.test",
            PasswordHash = PasswordHasher.Hash("Admin@123456"),
            RequireMfa = true,
            Roles = new List<string> { "Admin" }
        };

        admin.GroupIds.Add(itGroup.Id);
        itGroup.MemberIds.Add(admin.Id);

        _store.Users.Add(admin);
    }
}

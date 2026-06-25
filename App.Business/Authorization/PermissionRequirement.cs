using Microsoft.AspNetCore.Authorization;

namespace App.Business.Authorization;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

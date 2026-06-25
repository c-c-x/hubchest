using System.ComponentModel.DataAnnotations.Schema;
using App.Business.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Entity;

[Table("RolePermission")]
[Comment("角色权限关联表")]
[PrimaryKey(nameof(RoleId), nameof(PermissionId))]
public class RolePermission
{
    [Comment("角色ID")]
    public long RoleId { get; set; }

    [Comment("权限ID")]
    public long PermissionId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public Role Role { get; set; } = null!;

    [ForeignKey(nameof(PermissionId))]
    public Permission Permission { get; set; } = null!;
}

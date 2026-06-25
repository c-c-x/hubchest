using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App.Business.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Entity;

[Table("Role")]
[Comment("角色表")]
public class Role : BaseEntity
{
    [Required]
    [MaxLength(50)]
    [Comment("角色标识（唯一，如 admin/user/moderator）")]
    public required string Name { get; set; }

    [Required]
    [MaxLength(50)]
    [Comment("角色显示名称")]
    public required string DisplayName { get; set; }

    [Comment("是否系统角色（系统角色不可删除）")]
    public bool IsSystem { get; set; }

    [MaxLength(200)]
    [Comment("角色描述")]
    public string? Description { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

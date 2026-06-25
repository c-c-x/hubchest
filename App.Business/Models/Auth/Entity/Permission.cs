using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App.Business.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Entity;

[Table("Permission")]
[Comment("权限表")]
public class Permission : BaseEntity
{
    [Required]
    [MaxLength(100)]
    [Comment("权限标识（唯一，如 user.create / post.delete）")]
    public required string Name { get; set; }

    [Required]
    [MaxLength(50)]
    [Comment("权限显示名称")]
    public required string DisplayName { get; set; }

    [Required]
    [MaxLength(50)]
    [Comment("权限分组（用于界面分组展示）")]
    public required string GroupName { get; set; }

    [MaxLength(200)]
    [Comment("权限描述")]
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

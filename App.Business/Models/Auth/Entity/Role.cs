using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Entity;

[Table("AspNetRoles")]
[Comment("角色表")]
public class Role : IdentityRole<long>
{
    [Required]
    [MaxLength(50)]
    [Comment("角色显示名称")]
    public required string DisplayName { get; set; }

    [Comment("是否系统角色（不可删除）")]
    public bool IsSystem { get; set; }

    [MaxLength(200)]
    [Comment("角色描述")]
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

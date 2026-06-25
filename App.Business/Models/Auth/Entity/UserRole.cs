using System.ComponentModel.DataAnnotations.Schema;
using App.Business.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Entity;

using UserEntity = App.Business.Models.User.Entity.User;

[Table("UserRole")]
[Comment("用户角色关联表")]
[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRole
{
    [Comment("用户ID")]
    public long UserId { get; set; }

    [Comment("角色ID")]
    public long RoleId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public Role Role { get; set; } = null!;
}

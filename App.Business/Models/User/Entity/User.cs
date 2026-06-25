using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.User.Entity;

/// <summary>
/// 社区用户实体，继承 IdentityUser。
/// Identity 已提供：Id, UserName, Email, PhoneNumber, PasswordHash 等认证字段
/// </summary>
[Table("AspNetUsers")]
[Comment("用户表")]
public class User : IdentityUser<long>
{
    // ---------- 个人资料 ----------

    [Required]
    [MaxLength(50)]
    [Comment("显示昵称")]
    public required string Nickname { get; set; }

    [Required]
    [MaxLength(500)]
    [Comment("头像URL")]
    public required string AvatarUrl { get; set; }

    [MaxLength(500)]
    [Comment("个人简介")]
    public string? Bio { get; set; }

    [Comment("性别（0:未知, 1:男, 2:女）")]
    public byte? Gender { get; set; }

    [Comment("出生日期")]
    public DateTime? Birthday { get; set; }

    // ---------- 社区属性 ----------

    [Comment("当前积分")]
    public int Points { get; set; }

    [Comment("用户等级")]
    public int Level { get; set; }

    [Comment("最后登录时间")]
    public DateTime? LastLoginTime { get; set; }

    [MaxLength(45)]
    [Comment("最后登录IP")]
    public string? LastLoginIp { get; set; }

    // ---------- 扩展数据 ----------

    [Comment("扩展数据（JSON格式）")]
    public string? ExtData { get; set; }

    // ---------- 审计 ----------

    [Comment("创建时间")]
    public DateTime? CreateTime { get; set; }

    [Comment("更新时间")]
    public DateTime? UpdateTime { get; set; }

    [Comment("创建人ID")]
    public long? CreateBy { get; set; }

    [Comment("更新人ID")]
    public long? UpdateBy { get; set; }
}

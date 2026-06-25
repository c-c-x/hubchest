namespace App.Business.Models.User.Entity
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using App.Business.Data;
    using App.Business.Models.Auth.Entity;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// 社区用户实体，继承自 <see cref="BaseEntity"/>。
    /// 包含身份认证、个人资料、社区属性等核心字段。
    /// </summary>
    [Table("User")]
    public class User : BaseEntity
    {
        // ---------- 身份认证 ----------

        /// <summary>
        /// 获取或设置用户的登录用户名。
        /// 必须唯一，长度不超过50个字符。
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Comment("用户名（登录用，唯一）")]
        public required string UserName { get; set; }

        /// <summary>
        /// 获取或设置用户的密码哈希值（盐值+哈希后的密文）。
        /// 使用 BCrypt / PBKDF2 / Argon2 等算法生成，长度不超过100个字符。
        /// </summary>
        [Required]
        [MaxLength(100)]
        [Comment("密码哈希（盐值+密文，不可逆）")]
        public required string PasswordHash { get; set; }

        /// <summary>
        /// 获取或设置用户的电子邮箱地址。
        /// 需符合邮箱格式，长度不超过100个字符，且在整个系统中唯一。
        /// </summary>
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Comment("电子邮箱（唯一，用于登录和找回密码）")]
        public required string Email { get; set; }

        /// <summary>
        /// 获取或设置用户的手机号码。
        /// 需符合电话号码格式，长度不超过20个字符，且在整个系统中唯一。
        /// </summary>
        [Required]
        [MaxLength(20)]
        [Phone]
        [Comment("手机号码（唯一，用于登录和接收通知）")]
        public required string PhoneNumber { get; set; }

        // ---------- 个人资料 ----------

        /// <summary>
        /// 获取或设置用户的显示昵称。
        /// 长度不超过50个字符，用于在社区中展示。
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Comment("显示昵称（用于社区展示）")]
        public required string Nickname { get; set; }

        /// <summary>
        /// 获取或设置用户头像的 URL 地址。
        /// 长度不超过500个字符，通常存储 CDN 链接。
        /// </summary>
        [Required]
        [MaxLength(500)]
        [Comment("头像URL（CDN链接）")]
        public required string AvatarUrl { get; set; }

        /// <summary>
        /// 获取或设置用户的个人简介。
        /// 长度不超过500个字符，支持纯文本或简易 Markdown。
        /// </summary>
        [Required]
        [MaxLength(500)]
        [Comment("个人简介（纯文本或Markdown）")]
        public required string Bio { get; set; }

        /// <summary>
        /// 获取或设置用户的性别。
        /// 0 = 未知，1 = 男性，2 = 女性（建议使用枚举，此处以 byte 存储）。
        /// 可为空。
        /// </summary>
        [Comment("性别（0:未知, 1:男, 2:女）")]
        public byte? Gender { get; set; }

        /// <summary>
        /// 获取或设置用户的出生日期。
        /// 可为空，用于年龄计算或个性化推荐。
        /// </summary>
        [Comment("出生日期（用于年龄计算）")]
        public DateTime? Birthday { get; set; }

        // ---------- 社区属性 ----------

        /// <summary>
        /// 获取或设置用户的当前积分。
        /// 默认值为 0，通过发帖、评论、点赞等行为累积。
        /// </summary>
        [Comment("当前积分（通过发帖、评论等累积）")]
        public int Points { get; set; } = 0;

        /// <summary>
        /// 获取或设置用户的等级。
        /// 默认值为 0，通常根据积分或其他规则自动计算。
        /// </summary>
        [Comment("用户等级（根据积分自动计算）")]
        public int Level { get; set; } = 0;

        /// <summary>
        /// 获取或设置用户最后一次登录的时间。
        /// 可为空，用于统计活跃度或安全审计。
        /// </summary>
        [Comment("最后登录时间")]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        /// 获取或设置用户最后一次登录的 IP 地址。
        /// 支持 IPv4 和 IPv6，长度不超过45个字符。
        /// </summary>
        [Required]
        [MaxLength(45)]
        [Comment("最后登录IP（支持IPv4/IPv6）")]
        public required string LastLoginIp { get; set; }

        // ---------- 扩展数据 ----------

        /// <summary>
        /// 获取或设置扩展数据，以 JSON 格式存储。
        /// 用于预留未来可能的新字段（如第三方绑定、偏好设置等），避免频繁修改表结构。
        /// </summary>
        [Required]
        [Comment("扩展数据（JSON格式，预留扩展）")]
        public required string ExtData { get; set; }

        // ---------- 导航属性 ----------

        [Comment("用户拥有的角色")]
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        // ======================================================================
        // 以下字段继承自 BaseEntity，已由基类提供：
        // Id          - 主键（自增）
        // IsDeleted   - 软删除标记
        // CreateTime  - 创建时间
        // UpdateTime  - 更新时间
        // CreateBy    - 创建人ID
        // UpdateBy    - 更新人ID
        // ======================================================================
    }
}
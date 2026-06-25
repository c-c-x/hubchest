using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Business.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "用户名（登录用，唯一）"),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "密码哈希（盐值+密文，不可逆）"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "电子邮箱（唯一，用于登录和找回密码）"),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, comment: "手机号码（唯一，用于登录和接收通知）"),
                    Nickname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "显示昵称（用于社区展示）"),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "头像URL（CDN链接）"),
                    Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "个人简介（纯文本或Markdown）"),
                    Gender = table.Column<byte>(type: "tinyint", nullable: true, comment: "性别（0:未知, 1:男, 2:女）"),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "出生日期（用于年龄计算）"),
                    Points = table.Column<int>(type: "int", nullable: false, comment: "当前积分（通过发帖、评论等累积）"),
                    Level = table.Column<int>(type: "int", nullable: false, comment: "用户等级（根据积分自动计算）"),
                    LastLoginTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "最后登录时间"),
                    LastLoginIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false, comment: "最后登录IP（支持IPv4/IPv6）"),
                    ExtData = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "扩展数据（JSON格式，预留扩展）"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, comment: "软删除"),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "创建时间"),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间"),
                    CreateBy = table.Column<long>(type: "bigint", nullable: true, comment: "创建人"),
                    UpdateBy = table.Column<long>(type: "bigint", nullable: true, comment: "更新人")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "User");
        }
    }
}

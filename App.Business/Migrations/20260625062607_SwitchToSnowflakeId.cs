using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Business.Migrations
{
    /// <inheritdoc />
    public partial class SwitchToSnowflakeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "User",
                type: "bigint",
                nullable: false,
                comment: "主键（雪花算法ID）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Role",
                type: "bigint",
                nullable: false,
                comment: "主键（雪花算法ID）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Permission",
                type: "bigint",
                nullable: false,
                comment: "主键（雪花算法ID）",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "User",
                type: "bigint",
                nullable: false,
                comment: "主键",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键（雪花算法ID）")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Role",
                type: "bigint",
                nullable: false,
                comment: "主键",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键（雪花算法ID）")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "Permission",
                type: "bigint",
                nullable: false,
                comment: "主键",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "主键（雪花算法ID）")
                .Annotation("SqlServer:Identity", "1, 1");
        }
    }
}

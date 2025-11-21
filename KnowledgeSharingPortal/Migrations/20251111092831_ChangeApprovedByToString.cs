using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnowledgeSharingPortal.Migrations
{
    /// <inheritdoc />
    public partial class ChangeApprovedByToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_AspNetUsers_ApprovedById",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_ApprovedById",
                table: "Articles");

            migrationBuilder.AlterColumn<string>(
                name: "ApprovedById",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "Articles");

            migrationBuilder.AlterColumn<string>(
                name: "ApprovedById",
                table: "Articles",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Articles_ApprovedById",
                table: "Articles",
                column: "ApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_AspNetUsers_ApprovedById",
                table: "Articles",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}

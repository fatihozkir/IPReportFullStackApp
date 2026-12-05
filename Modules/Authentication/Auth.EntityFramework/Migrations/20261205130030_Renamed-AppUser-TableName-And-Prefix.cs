using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class RenamedAppUserTableNameAndPrefix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_IPR$AppUsers",
                table: "IPR$AppUsers");

            migrationBuilder.RenameTable(
                name: "IPR$AppUsers",
                newName: "App$Users");

            migrationBuilder.RenameIndex(
                name: "IX_IPR$AppUsers_Email",
                table: "App$Users",
                newName: "IX_App$Users_Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_App$Users",
                table: "App$Users",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_App$Users",
                table: "App$Users");

            migrationBuilder.RenameTable(
                name: "App$Users",
                newName: "IPR$AppUsers");

            migrationBuilder.RenameIndex(
                name: "IX_App$Users_Email",
                table: "IPR$AppUsers",
                newName: "IX_IPR$AppUsers_Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IPR$AppUsers",
                table: "IPR$AppUsers",
                column: "Id");
        }
    }
}

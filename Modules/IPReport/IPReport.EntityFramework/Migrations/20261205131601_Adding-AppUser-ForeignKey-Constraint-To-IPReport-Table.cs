using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPReport.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddingAppUserForeignKeyConstraintToIPReportTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
               name: "FK_IPR$IPForensicsReports_App$Users_AppUser_FK",
               table: "IPR$IPForensicsReports",
               column: "AppUser_FK",
               principalTable: "App$Users",
               principalColumn: "Id",
               onDelete: ReferentialAction.Restrict
               );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IPR$IPForensicsReports_App$Users_AppUser_FK",
                table: "IPR$IPForensicsReports"
               );
        }
    }
}

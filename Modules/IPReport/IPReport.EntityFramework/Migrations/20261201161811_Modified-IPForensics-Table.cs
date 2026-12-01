using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPReport.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class ModifiedIPForensicsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbuseConfidenceScore",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "City",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "Continent",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "IPAddress",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "IsHosting",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "IsMobile",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "IsProxy",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "IsTor",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "LastReportedDate",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "Region",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "TotalReports",
                table: "IPR$IPForensicsReports");

            migrationBuilder.AddColumn<string>(
                name: "EncryptedReport",
                table: "IPR$IPForensicsReports",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "EncryptionContextId",
                table: "IPR$IPForensicsReports",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EncryptedReport",
                table: "IPR$IPForensicsReports");

            migrationBuilder.DropColumn(
                name: "EncryptionContextId",
                table: "IPR$IPForensicsReports");

            migrationBuilder.AddColumn<byte>(
                name: "AbuseConfidenceScore",
                table: "IPR$IPForensicsReports",
                type: "tinyint unsigned",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "IPR$IPForensicsReports",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Continent",
                table: "IPR$IPForensicsReports",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "IPR$IPForensicsReports",
                type: "varchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IPAddress",
                table: "IPR$IPForensicsReports",
                type: "varchar(45)",
                maxLength: 45,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsHosting",
                table: "IPR$IPForensicsReports",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMobile",
                table: "IPR$IPForensicsReports",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsProxy",
                table: "IPR$IPForensicsReports",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTor",
                table: "IPR$IPForensicsReports",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReportedDate",
                table: "IPR$IPForensicsReports",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Region",
                table: "IPR$IPForensicsReports",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "TotalReports",
                table: "IPR$IPForensicsReports",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}

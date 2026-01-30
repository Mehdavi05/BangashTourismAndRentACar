using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BangashTourismAndCarRental.Backend.Migrations
{
    /// <inheritdoc />
    public partial class FixedSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AdminUsers",
                columns: new[] { "AdminId", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Role" },
                values: new object[] { 1, new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@example.com", "Super Admin", true, "123456", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdminUsers",
                keyColumn: "AdminId",
                keyValue: 1);
        }
    }
}

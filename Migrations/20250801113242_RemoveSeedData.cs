using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AvukatApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AdSoyad", "CreatedAt", "Email", "IsActive", "PasswordHash", "Role", "UpdatedAt" },
                values: new object[] { 1, "Sistem Yöneticisi", new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@avukatapp.com", true, "$2a$11$4AYgV3WlxsihGLP4c3mRuefhYhfou12aKCHLgfv.6vVQ4ICHVqCYu", 6, null });
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AvukatApi.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$4AYgV3WlxsihGLP4c3mRuefhYhfou12aKCHLgfv.6vVQ4ICHVqCYu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 8, 1, 11, 31, 1, 122, DateTimeKind.Utc).AddTicks(7434), "$2a$11$h1xa14rWcqYh9IisN2.5jeZ.lsaV7s9qZrtTitH02WcXOd583xfGq" });
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DosyaPortali.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FileItems",
                columns: new[] { "Id", "Created", "Extension", "FileUrl", "FolderId", "IsActive", "IsDeleted", "IsStarred", "Name", "ShareToken", "Size", "Updated", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), ".pdf", "3447f431-0750-4050-9206-8103b7f7e761.pdf", 1, true, false, false, "ASP.NET Core MVC Notları", null, 52136L, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), ".txt", "8f52a7c5-e465-4d31-be24-a5326610b304.txt", 2, true, false, false, "Vize Proje Plani", null, 684L, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), ".png", "70f3bac3-8662-4e0a-9a60-f182178d95f6.png", 3, true, false, false, "Portal Logosu", null, 1095L, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FileItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FileItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FileItems",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace G_NET_82_EF04.Migrations
{
    /// <inheritdoc />
    public partial class Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "khaled@nbg.com", "Khaled Mansour", new DateTime(2015, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0100000001" },
                    { 2, "sara@nbg.com", "Sara Hassan", new DateTime(2018, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "0100000002" },
                    { 3, "omar@nbg.com", "Omar Fathy", new DateTime(2020, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "0100000003" }
                });

            migrationBuilder.InsertData(
                table: "branches",
                columns: new[] { "Code", "Address", "ManagerID", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "Corniche, Alex", 2, "Alexandria Branch", "0332222222" },
                    { "CAI-01", "Downtown, Cairo", 1, "Cairo Main Branch", "0221111111" },
                    { "GIZ-01", "Dokki, Giza", 3, "Giza Branch", "0233333333" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");

            migrationBuilder.DeleteData(
                table: "managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "managers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

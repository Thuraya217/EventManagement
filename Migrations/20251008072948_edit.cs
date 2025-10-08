using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventManagement.Migrations
{
    /// <inheritdoc />
    public partial class edit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Attendees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Date", "Description", "Location", "MaxAttendees", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual technology conference covering AI, cloud, and development.", "Muscat", 200, "Tech Conference 2025" },
                    { 2, new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "A two-day festival with live music from top artists.", "Salalah", 300, "Music Festival" }
                });

            migrationBuilder.InsertData(
                table: "Attendees",
                columns: new[] { "AttendeeId", "Email", "EventId", "FullName", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "ali@example.com", 1, "Ali Al-Busaidi", "96891234567", new DateTime(2025, 10, 8, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "fatima@example.com", 1, "Fatima Al-Harthy", "96898765432", new DateTime(2025, 10, 8, 10, 5, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Attendees",
                keyColumn: "AttendeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Attendees",
                keyColumn: "AttendeeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Attendees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}

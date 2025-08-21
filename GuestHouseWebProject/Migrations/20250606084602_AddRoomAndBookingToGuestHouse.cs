using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuestHouseWebProject.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomAndBookingToGuestHouse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BedID",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "BookingID",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "CheckInDate",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "CheckOutDate",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "GuestHouses");

            migrationBuilder.RenameColumn(
                name: "Purpose",
                table: "GuestHouses",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "GuestHouses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "GuestHouses");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "GuestHouses",
                newName: "Purpose");

            migrationBuilder.AddColumn<int>(
                name: "BedID",
                table: "GuestHouses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BookingID",
                table: "GuestHouses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckInDate",
                table: "GuestHouses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckOutDate",
                table: "GuestHouses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "GuestHouses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "GuestHouses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "GuestHouses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "GuestHouses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

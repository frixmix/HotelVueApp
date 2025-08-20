using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelVueApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class ChangedRoomType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BedCount",
                table: "RoomTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BedType",
                table: "RoomTypes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image4",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image5",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAirConditioning",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBalcony",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMinibar",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSafe",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTV",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsWifi",
                table: "RoomTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoomSize",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BedCount",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "BedType",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "Image4",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "Image5",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsAirConditioning",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsBalcony",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsMinibar",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsSafe",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsTV",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsWifi",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "RoomSize",
                table: "RoomTypes");
        }
    }
}

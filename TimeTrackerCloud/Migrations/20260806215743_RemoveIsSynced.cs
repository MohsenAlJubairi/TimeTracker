using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TimeTrackerCloud.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIsSynced : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "Processes");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "IgnoredProcesses");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "Apps");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "Sessions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "Processes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "IgnoredProcesses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "Apps",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}

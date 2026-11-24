using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SYC.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyWorkItemToTimeEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "work_item",
                table: "time_entries",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "work_item",
                table: "time_entries");
        }
    }
}

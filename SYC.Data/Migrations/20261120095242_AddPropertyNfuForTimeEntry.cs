using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SYC.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyNfuForTimeEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "nfu",
                table: "time_entries",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nfu",
                table: "time_entries");
        }
    }
}

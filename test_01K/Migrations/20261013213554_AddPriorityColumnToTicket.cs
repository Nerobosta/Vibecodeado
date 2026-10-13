using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace test_01K.Migrations
{
    /// <inheritdoc />
    public partial class AddPriorityColumnToTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "PriorityTicket",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "PriorityTicket");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixleave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "Leaves",
                newName: "ReasonEN");

            migrationBuilder.AddColumn<int>(
                name: "Day",
                table: "Leaves",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonAr",
                table: "Leaves",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Day",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "ReasonAr",
                table: "Leaves");

            migrationBuilder.RenameColumn(
                name: "ReasonEN",
                table: "Leaves",
                newName: "Reason");
        }
    }
}

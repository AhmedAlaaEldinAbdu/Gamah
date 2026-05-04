using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityTypeToStudentApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "Students");

            migrationBuilder.AddColumn<int>(
                name: "IdentityType",
                table: "StudentApplications",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityType",
                table: "StudentApplications");

            migrationBuilder.AddColumn<int>(
                name: "IdentityType",
                table: "Students",
                type: "int",
                nullable: true);
        }
    }
}

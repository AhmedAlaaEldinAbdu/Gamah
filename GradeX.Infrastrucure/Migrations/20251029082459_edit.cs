using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class edit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "AcademicSystems",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_AcademicSystems_Type",
                table: "AcademicSystems",
                newName: "IX_AcademicSystems_Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "AcademicSystems",
                newName: "Type");

            migrationBuilder.RenameIndex(
                name: "IX_AcademicSystems_Name",
                table: "AcademicSystems",
                newName: "IX_AcademicSystems_Type");
        }
    }
}

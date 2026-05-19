using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StudentApplicationUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FatherEducationalCertificatePath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherIdentityPath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherEducationalCertificatePath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherIdentityPath",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "StudentApplications",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FatherEducationalCertificatePath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "FatherIdentityPath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "MotherEducationalCertificatePath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "MotherIdentityPath",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "StudentApplications");
        }
    }
}

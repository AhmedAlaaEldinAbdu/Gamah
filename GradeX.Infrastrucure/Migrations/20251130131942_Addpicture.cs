using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Addpicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PictureProfilePath",
                table: "Teachers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "PersonalSkills",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobDescriptionEn",
                table: "JobAdvertisements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobResponsibilitiesEn",
                table: "JobAdvertisements",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PictureProfilePath",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "PersonalSkills");

            migrationBuilder.DropColumn(
                name: "JobDescriptionEn",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "JobResponsibilitiesEn",
                table: "JobAdvertisements");
        }
    }
}

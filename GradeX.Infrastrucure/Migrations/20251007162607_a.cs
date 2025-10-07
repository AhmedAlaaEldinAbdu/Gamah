using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class a : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LKCountries");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "LKCountries");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LKApplicationFeatures");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "LKApplicationFeatures");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LKCountries",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "LKCountries",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LKApplicationFeatures",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "LKApplicationFeatures",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

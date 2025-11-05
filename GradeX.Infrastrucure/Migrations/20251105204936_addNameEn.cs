using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addNameEn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AcademicSystems_Name",
                table: "AcademicSystems");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "AcademicSystems");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Schools",
                newName: "NameAr");

            migrationBuilder.RenameIndex(
                name: "IX_Schools_Name",
                table: "Schools",
                newName: "IX_Schools_NameAr");

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "Schools",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AcademicSystems",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "AcademicSystems",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schools_NameEn",
                table: "Schools",
                column: "NameEn");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSystems_NameAr",
                table: "AcademicSystems",
                column: "NameAr");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSystems_NameEn",
                table: "AcademicSystems",
                column: "NameEn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schools_NameEn",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSystems_NameAr",
                table: "AcademicSystems");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSystems_NameEn",
                table: "AcademicSystems");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AcademicSystems");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "AcademicSystems");

            migrationBuilder.RenameColumn(
                name: "NameAr",
                table: "Schools",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_Schools_NameAr",
                table: "Schools",
                newName: "IX_Schools_Name");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "AcademicSystems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSystems_Name",
                table: "AcademicSystems",
                column: "Name");
        }
    }
}

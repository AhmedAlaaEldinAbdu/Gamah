using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixx : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Classrooms");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "Classrooms",
                newName: "ImagePath");

            migrationBuilder.AlterColumn<int>(
                name: "StudentNumber",
                table: "Classrooms",
                type: "int",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "Classrooms",
                newName: "FilePath");

            migrationBuilder.AlterColumn<string>(
                name: "StudentNumber",
                table: "Classrooms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Classrooms",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PreparationTopicANDContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentAr",
                table: "Preparations");

            migrationBuilder.DropColumn(
                name: "ContentEn",
                table: "Preparations");

            migrationBuilder.RenameColumn(
                name: "TopicEn",
                table: "Preparations",
                newName: "Topic");

            migrationBuilder.RenameColumn(
                name: "TopicAr",
                table: "Preparations",
                newName: "Content");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Topic",
                table: "Preparations",
                newName: "TopicEn");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Preparations",
                newName: "TopicAr");

            migrationBuilder.AddColumn<string>(
                name: "ContentAr",
                table: "Preparations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentEn",
                table: "Preparations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

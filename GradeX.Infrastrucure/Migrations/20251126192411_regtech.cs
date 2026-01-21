using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class regtech : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKCountries_LKCountryId",
                table: "Teachers");

            migrationBuilder.RenameColumn(
                name: "LKCountryId",
                table: "Teachers",
                newName: "NationalityId");

            migrationBuilder.RenameIndex(
                name: "IX_Teachers_LKCountryId",
                table: "Teachers",
                newName: "IX_Teachers_NationalityId");

            migrationBuilder.AlterColumn<int>(
                name: "IdentityType",
                table: "Teachers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers",
                column: "NationalityId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers");

            migrationBuilder.RenameColumn(
                name: "NationalityId",
                table: "Teachers",
                newName: "LKCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_Teachers_NationalityId",
                table: "Teachers",
                newName: "IX_Teachers_LKCountryId");

            migrationBuilder.AlterColumn<int>(
                name: "IdentityType",
                table: "Teachers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKCountries_LKCountryId",
                table: "Teachers",
                column: "LKCountryId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<Guid>(
                name: "LKCountryId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "lKCountriesId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_lKCountriesId",
                table: "AspNetUsers",
                column: "lKCountriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_LKCountries_lKCountriesId",
                table: "AspNetUsers",
                column: "lKCountriesId",
                principalTable: "LKCountries",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_LKCountries_lKCountriesId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_lKCountriesId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LKCountryId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "lKCountriesId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

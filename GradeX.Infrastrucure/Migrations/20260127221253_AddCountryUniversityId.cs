using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCountryUniversityId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CountryUniversityId",
                table: "TeacherQualifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherQualifications_CountryUniversityId",
                table: "TeacherQualifications",
                column: "CountryUniversityId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherQualifications_LKCountries_CountryUniversityId",
                table: "TeacherQualifications",
                column: "CountryUniversityId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherQualifications_LKCountries_CountryUniversityId",
                table: "TeacherQualifications");

            migrationBuilder.DropIndex(
                name: "IX_TeacherQualifications_CountryUniversityId",
                table: "TeacherQualifications");

            migrationBuilder.DropColumn(
                name: "CountryUniversityId",
                table: "TeacherQualifications");
        }
    }
}

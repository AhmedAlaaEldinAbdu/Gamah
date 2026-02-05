using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLKUniversity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LKUniversityId",
                table: "TeacherQualifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LKUniversities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoutryCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UniversityType = table.Column<int>(type: "int", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    EnglishName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKUniversities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LKUniversities_LKCountries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "LKCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LKUniversities_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherQualifications_LKUniversityId",
                table: "TeacherQualifications",
                column: "LKUniversityId");

            migrationBuilder.CreateIndex(
                name: "IX_LKUniversities_CountryId",
                table: "LKUniversities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_LKUniversities_CoutryCode",
                table: "LKUniversities",
                column: "CoutryCode");

            migrationBuilder.CreateIndex(
                name: "IX_LKUniversities_CoutryCode_EnglishName",
                table: "LKUniversities",
                columns: new[] { "CoutryCode", "EnglishName" });

            migrationBuilder.CreateIndex(
                name: "IX_LKUniversities_RegionId",
                table: "LKUniversities",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherQualifications_LKUniversities_LKUniversityId",
                table: "TeacherQualifications",
                column: "LKUniversityId",
                principalTable: "LKUniversities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherQualifications_LKUniversities_LKUniversityId",
                table: "TeacherQualifications");

            migrationBuilder.DropTable(
                name: "LKUniversities");

            migrationBuilder.DropIndex(
                name: "IX_TeacherQualifications_LKUniversityId",
                table: "TeacherQualifications");

            migrationBuilder.DropColumn(
                name: "LKUniversityId",
                table: "TeacherQualifications");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class teacheer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LKQualifications_Teachers_TeacherId",
                table: "LKQualifications");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLanguageLevelId",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLevelId",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId1",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherMaterials_Materials_MaterialId1",
                table: "TeacherMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_AspNetUsers_UserId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKAdministrativePositions_LKAdministrativePositionId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKCountries_LKCountriesId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKTeacherLevels_LKTeacherLevelId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalSkills_Teachers_TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingCourses_Teachers_TeacherId1",
                table: "TrainingCourses");

            migrationBuilder.DropIndex(
                name: "IX_TrainingCourses_TeacherId1",
                table: "TrainingCourses");

            migrationBuilder.DropIndex(
                name: "IX_TechnicalSkills_TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_LKCountriesId",
                table: "Teachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeacherMaterials",
                table: "TeacherMaterials");

            migrationBuilder.DropIndex(
                name: "IX_TeacherMaterials_MaterialId1",
                table: "TeacherMaterials");

            migrationBuilder.DropIndex(
                name: "IX_TeacherLanguages_LKLanguageId1",
                table: "TeacherLanguages");

            migrationBuilder.DropIndex(
                name: "IX_TeacherLanguages_LKLevelId",
                table: "TeacherLanguages");

            migrationBuilder.DropIndex(
                name: "IX_LKQualifications_TeacherId",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "TeacherId1",
                table: "TrainingCourses");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropColumn(
                name: "LKCountriesId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "TechnicalSkillId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "MaterialId1",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "LKLanguageId1",
                table: "TeacherLanguages");

            migrationBuilder.DropColumn(
                name: "LKLevelId",
                table: "TeacherLanguages");

            migrationBuilder.DropColumn(
                name: "College",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "GraduationYear",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "QualificationStudyType",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "LKQualifications");

            migrationBuilder.DropColumn(
                name: "certificateUrl",
                table: "LKQualifications");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "TeacherMaterials",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "TeacherMaterials",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                table: "TeacherMaterials",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TeacherMaterials",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "TeacherMaterials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedById",
                table: "TeacherMaterials",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));


            migrationBuilder.AddPrimaryKey(
                name: "PK_TeacherMaterials",
                table: "TeacherMaterials",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TeacherQualifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKQualificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GraduationYear = table.Column<int>(type: "int", nullable: false),
                    College = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Specialty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    certificateUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QualificationStudyType = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherQualifications_LKQualifications_LKQualificationId",
                        column: x => x.LKQualificationId,
                        principalTable: "LKQualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherQualifications_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMaterials_TeacherId",
                table: "TeacherMaterials",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherQualifications_LKQualificationId",
                table: "TeacherQualifications",
                column: "LKQualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherQualifications_TeacherId",
                table: "TeacherQualifications",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLanguageLevelId",
                table: "TeacherLanguages",
                column: "LKLanguageLevelId",
                principalTable: "LKLanguageLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId",
                table: "TeacherLanguages",
                column: "LKLanguageId",
                principalTable: "LKLanguages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_AspNetUsers_UserId",
                table: "Teachers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKAdministrativePositions_LKAdministrativePositionId",
                table: "Teachers",
                column: "LKAdministrativePositionId",
                principalTable: "LKAdministrativePositions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers",
                column: "NationalityId",
                principalTable: "LKCountries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKTeacherLevels_LKTeacherLevelId",
                table: "Teachers",
                column: "LKTeacherLevelId",
                principalTable: "LKTeacherLevels",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers",
                column: "SchoolBrancheId",
                principalTable: "SchoolBranches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLanguageLevelId",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId",
                table: "TeacherLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_AspNetUsers_UserId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKAdministrativePositions_LKAdministrativePositionId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_LKTeacherLevels_LKTeacherLevelId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers");

            migrationBuilder.DropTable(
                name: "TeacherQualifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeacherMaterials",
                table: "TeacherMaterials");

            migrationBuilder.DropIndex(
                name: "IX_TeacherMaterials_TeacherId",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "TeacherMaterials");

            migrationBuilder.DropColumn(
                name: "LastModifiedById",
                table: "TeacherMaterials");

     

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId1",
                table: "TrainingCourses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "TechnicalSkills",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LKCountriesId",
                table: "Teachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TechnicalSkillId",
                table: "Teachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MaterialId1",
                table: "TeacherMaterials",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LKLanguageId1",
                table: "TeacherLanguages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LKLevelId",
                table: "TeacherLanguages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "College",
                table: "LKQualifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GraduationYear",
                table: "LKQualifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QualificationStudyType",
                table: "LKQualifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "LKQualifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "LKQualifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "certificateUrl",
                table: "LKQualifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeacherMaterials",
                table: "TeacherMaterials",
                columns: new[] { "TeacherId", "MaterialId" });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingCourses_TeacherId1",
                table: "TrainingCourses",
                column: "TeacherId1");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalSkills_TeacherId",
                table: "TechnicalSkills",
                column: "TeacherId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_LKCountriesId",
                table: "Teachers",
                column: "LKCountriesId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMaterials_MaterialId1",
                table: "TeacherMaterials",
                column: "MaterialId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLanguageId1",
                table: "TeacherLanguages",
                column: "LKLanguageId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLevelId",
                table: "TeacherLanguages",
                column: "LKLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_LKQualifications_TeacherId",
                table: "LKQualifications",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_LKQualifications_Teachers_TeacherId",
                table: "LKQualifications",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLanguageLevelId",
                table: "TeacherLanguages",
                column: "LKLanguageLevelId",
                principalTable: "LKLanguageLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguageLevels_LKLevelId",
                table: "TeacherLanguages",
                column: "LKLevelId",
                principalTable: "LKLanguageLevels",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId",
                table: "TeacherLanguages",
                column: "LKLanguageId",
                principalTable: "LKLanguages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherLanguages_LKLanguages_LKLanguageId1",
                table: "TeacherLanguages",
                column: "LKLanguageId1",
                principalTable: "LKLanguages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherMaterials_Materials_MaterialId1",
                table: "TeacherMaterials",
                column: "MaterialId1",
                principalTable: "Materials",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_AspNetUsers_UserId",
                table: "Teachers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKAdministrativePositions_LKAdministrativePositionId",
                table: "Teachers",
                column: "LKAdministrativePositionId",
                principalTable: "LKAdministrativePositions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKCountries_LKCountriesId",
                table: "Teachers",
                column: "LKCountriesId",
                principalTable: "LKCountries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKCountries_NationalityId",
                table: "Teachers",
                column: "NationalityId",
                principalTable: "LKCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_LKTeacherLevels_LKTeacherLevelId",
                table: "Teachers",
                column: "LKTeacherLevelId",
                principalTable: "LKTeacherLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers",
                column: "SchoolBrancheId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalSkills_Teachers_TeacherId",
                table: "TechnicalSkills",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingCourses_Teachers_TeacherId1",
                table: "TrainingCourses",
                column: "TeacherId1",
                principalTable: "Teachers",
                principalColumn: "Id");
        }
    }
}

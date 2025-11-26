using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Teachers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "College",
                table: "LKQualifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GraduationYear",
                table: "LKQualifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SchoolBrancheId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Job = table.Column<int>(type: "int", nullable: false),
                    BerthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LKCountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKAdministrativePositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LKTeacherLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdentityType = table.Column<int>(type: "int", nullable: false),
                    IdentityNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DraivingLicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SocialStatus = table.Column<int>(type: "int", nullable: true),
                    Indrodaction = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TechnicalSkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResumeFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IntroVideo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LKCountriesId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SchoolBranchesId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teachers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Teachers_LKAdministrativePositions_LKAdministrativePositionId",
                        column: x => x.LKAdministrativePositionId,
                        principalTable: "LKAdministrativePositions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Teachers_LKCountries_LKCountriesId",
                        column: x => x.LKCountriesId,
                        principalTable: "LKCountries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Teachers_LKCountries_LKCountryId",
                        column: x => x.LKCountryId,
                        principalTable: "LKCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Teachers_LKTeacherLevels_LKTeacherLevelId",
                        column: x => x.LKTeacherLevelId,
                        principalTable: "LKTeacherLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                        column: x => x.SchoolBrancheId,
                        principalTable: "SchoolBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Teachers_SchoolBranches_SchoolBranchesId",
                        column: x => x.SchoolBranchesId,
                        principalTable: "SchoolBranches",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Experainces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKTeacherLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SchoolName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experainces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Experainces_LKTeacherLevels_LKTeacherLevelId",
                        column: x => x.LKTeacherLevelId,
                        principalTable: "LKTeacherLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Experainces_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherLanguages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LKLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherLanguages_LKLanguageLevels_LKLanguageLevelId",
                        column: x => x.LKLanguageLevelId,
                        principalTable: "LKLanguageLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherLanguages_LKLanguageLevels_LKLevelId",
                        column: x => x.LKLevelId,
                        principalTable: "LKLanguageLevels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherLanguages_LKLanguages_LKLanguageId",
                        column: x => x.LKLanguageId,
                        principalTable: "LKLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherLanguages_LKLanguages_LKLanguageId1",
                        column: x => x.LKLanguageId1,
                        principalTable: "LKLanguages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherLanguages_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherMaterials",
                columns: table => new
                {
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherMaterials", x => new { x.TeacherId, x.MaterialId });
                    table.ForeignKey(
                        name: "FK_TeacherMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherMaterials_Materials_MaterialId1",
                        column: x => x.MaterialId1,
                        principalTable: "Materials",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherMaterials_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicalSkills_LKLanguageLevels_LKLanguageLevelId",
                        column: x => x.LKLanguageLevelId,
                        principalTable: "LKLanguageLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalSkills_LKLanguageLevels_LKLevelId",
                        column: x => x.LKLevelId,
                        principalTable: "LKLanguageLevels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TechnicalSkills_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainingCourses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CertificateImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingCourses_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainingCourses_Teachers_TeacherId1",
                        column: x => x.TeacherId1,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExperainceAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExperainceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperainceAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperainceAttachments_Experainces_ExperainceId",
                        column: x => x.ExperainceId,
                        principalTable: "Experainces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperainceStages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKSchoolStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExperainceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExperainceId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LKSchoolStageId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperainceStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperainceStages_Experainces_ExperainceId",
                        column: x => x.ExperainceId,
                        principalTable: "Experainces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExperainceStages_Experainces_ExperainceId1",
                        column: x => x.ExperainceId1,
                        principalTable: "Experainces",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExperainceStages_LKSchoolStages_LKSchoolStageId",
                        column: x => x.LKSchoolStageId,
                        principalTable: "LKSchoolStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExperainceStages_LKSchoolStages_LKSchoolStageId1",
                        column: x => x.LKSchoolStageId1,
                        principalTable: "LKSchoolStages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TechnicalApps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TechnicalSkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalApps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicalApps_TechnicalSkills_TechnicalSkillId",
                        column: x => x.TechnicalSkillId,
                        principalTable: "TechnicalSkills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LKQualifications_TeacherId",
                table: "LKQualifications",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceAttachments_ExperainceId",
                table: "ExperainceAttachments",
                column: "ExperainceId");

            migrationBuilder.CreateIndex(
                name: "IX_Experainces_LKTeacherLevelId",
                table: "Experainces",
                column: "LKTeacherLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Experainces_TeacherId",
                table: "Experainces",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_ExperainceId",
                table: "ExperainceStages",
                column: "ExperainceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_ExperainceId1",
                table: "ExperainceStages",
                column: "ExperainceId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_LKSchoolStageId",
                table: "ExperainceStages",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_LKSchoolStageId1",
                table: "ExperainceStages",
                column: "LKSchoolStageId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLanguageId",
                table: "TeacherLanguages",
                column: "LKLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLanguageId1",
                table: "TeacherLanguages",
                column: "LKLanguageId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLanguageLevelId",
                table: "TeacherLanguages",
                column: "LKLanguageLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_LKLevelId",
                table: "TeacherLanguages",
                column: "LKLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherLanguages_TeacherId",
                table: "TeacherLanguages",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMaterials_MaterialId",
                table: "TeacherMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMaterials_MaterialId1",
                table: "TeacherMaterials",
                column: "MaterialId1");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_LKAdministrativePositionId",
                table: "Teachers",
                column: "LKAdministrativePositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_LKCountriesId",
                table: "Teachers",
                column: "LKCountriesId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_LKCountryId",
                table: "Teachers",
                column: "LKCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_LKTeacherLevelId",
                table: "Teachers",
                column: "LKTeacherLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_SchoolBrancheId",
                table: "Teachers",
                column: "SchoolBrancheId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_SchoolBranchesId",
                table: "Teachers",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_UserId",
                table: "Teachers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalApps_TechnicalSkillId",
                table: "TechnicalApps",
                column: "TechnicalSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalSkills_LKLanguageLevelId",
                table: "TechnicalSkills",
                column: "LKLanguageLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalSkills_LKLevelId",
                table: "TechnicalSkills",
                column: "LKLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalSkills_TeacherId",
                table: "TechnicalSkills",
                column: "TeacherId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingCourses_TeacherId",
                table: "TrainingCourses",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingCourses_TeacherId1",
                table: "TrainingCourses",
                column: "TeacherId1");

            migrationBuilder.AddForeignKey(
                name: "FK_LKQualifications_Teachers_TeacherId",
                table: "LKQualifications",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LKQualifications_Teachers_TeacherId",
                table: "LKQualifications");

            migrationBuilder.DropTable(
                name: "ExperainceAttachments");

            migrationBuilder.DropTable(
                name: "ExperainceStages");

            migrationBuilder.DropTable(
                name: "TeacherLanguages");

            migrationBuilder.DropTable(
                name: "TeacherMaterials");

            migrationBuilder.DropTable(
                name: "TechnicalApps");

            migrationBuilder.DropTable(
                name: "TrainingCourses");

            migrationBuilder.DropTable(
                name: "Experainces");

            migrationBuilder.DropTable(
                name: "TechnicalSkills");

            migrationBuilder.DropTable(
                name: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_LKQualifications_TeacherId",
                table: "LKQualifications");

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
        }
    }
}

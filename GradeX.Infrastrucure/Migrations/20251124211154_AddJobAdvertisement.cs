using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobAdvertisement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LKAdministrativePositions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QualificationType = table.Column<int>(type: "int", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKAdministrativePositions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LKJobBenefits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKJobBenefits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LKLanguageLevels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKLanguageLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LKLanguages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKLanguages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LKQualifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKQualifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LKTeacherLevels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QualificationType = table.Column<int>(type: "int", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    ArabicName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LKTeacherLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QualificationType = table.Column<int>(type: "int", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    JobResponsibilities = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NoticePeriod = table.Column<int>(type: "int", nullable: false),
                    NoticePeriodDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdvertisementStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdvertisementEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Nationality = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<int>(type: "int", nullable: false),
                    MinimumSalary = table.Column<int>(type: "int", nullable: true),
                    MaximumSalary = table.Column<int>(type: "int", nullable: true),
                    TeacherGender = table.Column<int>(type: "int", nullable: false),
                    YearsExperience = table.Column<int>(type: "int", nullable: false),
                    WorkShedule = table.Column<int>(type: "int", nullable: false),
                    WorkStartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    WorkEndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    TechnicalSkills = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PersonalSkills = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LKAdministrativePositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKTeacherLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisements_LKAdministrativePositions_LKAdministrativePositionId",
                        column: x => x.LKAdministrativePositionId,
                        principalTable: "LKAdministrativePositions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobAdvertisements_LKTeacherLevels_LKTeacherLevelId",
                        column: x => x.LKTeacherLevelId,
                        principalTable: "LKTeacherLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobAdvertisements_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementBenefits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKJobBenefitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementBenefits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementBenefits_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementBenefits_LKJobBenefits_LKJobBenefitId",
                        column: x => x.LKJobBenefitId,
                        principalTable: "LKJobBenefits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementCountries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKCountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementCountries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementCountries_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementCountries_LKCountries_LKCountryId",
                        column: x => x.LKCountryId,
                        principalTable: "LKCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementGrades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementGrades_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementGrades_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementLanguages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKLanguageLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementLanguages_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementLanguages_LKLanguageLevels_LKLanguageLevelId",
                        column: x => x.LKLanguageLevelId,
                        principalTable: "LKLanguageLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementLanguages_LKLanguages_LKLanguageId",
                        column: x => x.LKLanguageId,
                        principalTable: "LKLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementQualifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKQualificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementQualifications_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementQualifications_LKQualifications_LKQualificationId",
                        column: x => x.LKQualificationId,
                        principalTable: "LKQualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertisementSchoolStages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LKSchoolStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertisementSchoolStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementSchoolStages_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertisementSchoolStages_LKSchoolStages_LKSchoolStageId",
                        column: x => x.LKSchoolStageId,
                        principalTable: "LKSchoolStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertismentMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertismentMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentMaterials_JobAdvertisements_JobAdvertisementId",
                        column: x => x.JobAdvertisementId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementBenefits_JobAdvertisementId",
                table: "JobAdvertisementBenefits",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementBenefits_LKJobBenefitId",
                table: "JobAdvertisementBenefits",
                column: "LKJobBenefitId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementCountries_JobAdvertisementId",
                table: "JobAdvertisementCountries",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementCountries_LKCountryId",
                table: "JobAdvertisementCountries",
                column: "LKCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementGrades_GradeId",
                table: "JobAdvertisementGrades",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementGrades_JobAdvertisementId",
                table: "JobAdvertisementGrades",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementLanguages_JobAdvertisementId",
                table: "JobAdvertisementLanguages",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementLanguages_LKLanguageId",
                table: "JobAdvertisementLanguages",
                column: "LKLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementLanguages_LKLanguageLevelId",
                table: "JobAdvertisementLanguages",
                column: "LKLanguageLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementQualifications_JobAdvertisementId",
                table: "JobAdvertisementQualifications",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementQualifications_LKQualificationId",
                table: "JobAdvertisementQualifications",
                column: "LKQualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisements_LKAdministrativePositionId",
                table: "JobAdvertisements",
                column: "LKAdministrativePositionId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisements_LKTeacherLevelId",
                table: "JobAdvertisements",
                column: "LKTeacherLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisements_MaterialId",
                table: "JobAdvertisements",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementSchoolStages_JobAdvertisementId",
                table: "JobAdvertisementSchoolStages",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementSchoolStages_LKSchoolStageId",
                table: "JobAdvertisementSchoolStages",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentMaterials_JobAdvertisementId",
                table: "JobAdvertismentMaterials",
                column: "JobAdvertisementId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentMaterials_MaterialId",
                table: "JobAdvertismentMaterials",
                column: "MaterialId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobAdvertisementBenefits");

            migrationBuilder.DropTable(
                name: "JobAdvertisementCountries");

            migrationBuilder.DropTable(
                name: "JobAdvertisementGrades");

            migrationBuilder.DropTable(
                name: "JobAdvertisementLanguages");

            migrationBuilder.DropTable(
                name: "JobAdvertisementQualifications");

            migrationBuilder.DropTable(
                name: "JobAdvertisementSchoolStages");

            migrationBuilder.DropTable(
                name: "JobAdvertismentMaterials");

            migrationBuilder.DropTable(
                name: "LKJobBenefits");

            migrationBuilder.DropTable(
                name: "LKLanguageLevels");

            migrationBuilder.DropTable(
                name: "LKLanguages");

            migrationBuilder.DropTable(
                name: "LKQualifications");

            migrationBuilder.DropTable(
                name: "JobAdvertisements");

            migrationBuilder.DropTable(
                name: "LKAdministrativePositions");

            migrationBuilder.DropTable(
                name: "LKTeacherLevels");
        }
    }
}

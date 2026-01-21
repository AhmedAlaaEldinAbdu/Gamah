using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreatePersonalSkills : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobAdvertisementGrades");

            migrationBuilder.DropColumn(
                name: "QualificationType",
                table: "LKTeacherLevels");

            migrationBuilder.DropColumn(
                name: "QualificationType",
                table: "LKAdministrativePositions");

            migrationBuilder.DropColumn(
                name: "PersonalSkills",
                table: "JobAdvertisements");

            migrationBuilder.DropColumn(
                name: "TechnicalSkills",
                table: "JobAdvertisements");

            migrationBuilder.AlterColumn<Guid>(
                name: "LKTeacherLevelId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "LKAdministrativePositionId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateTable(
                name: "JobAdvertismentTechnicalSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertismentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TechnicalAppId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertismentTechnicalSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentTechnicalSkills_JobAdvertisements_JobAdvertismentId",
                        column: x => x.JobAdvertismentId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentTechnicalSkills_TechnicalApps_TechnicalAppId",
                        column: x => x.TechnicalAppId,
                        principalTable: "TechnicalApps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonalSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalSkills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobAdvertismentPersonalSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertismentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonalSkillsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobAdvertismentPersonalSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentPersonalSkills_JobAdvertisements_JobAdvertismentId",
                        column: x => x.JobAdvertismentId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobAdvertismentPersonalSkills_PersonalSkills_PersonalSkillsId",
                        column: x => x.PersonalSkillsId,
                        principalTable: "PersonalSkills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentPersonalSkills_JobAdvertismentId",
                table: "JobAdvertismentPersonalSkills",
                column: "JobAdvertismentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentPersonalSkills_PersonalSkillsId",
                table: "JobAdvertismentPersonalSkills",
                column: "PersonalSkillsId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentTechnicalSkills_JobAdvertismentId",
                table: "JobAdvertismentTechnicalSkills",
                column: "JobAdvertismentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertismentTechnicalSkills_TechnicalAppId",
                table: "JobAdvertismentTechnicalSkills",
                column: "TechnicalAppId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobAdvertismentPersonalSkills");

            migrationBuilder.DropTable(
                name: "JobAdvertismentTechnicalSkills");

            migrationBuilder.DropTable(
                name: "PersonalSkills");

            migrationBuilder.AddColumn<int>(
                name: "QualificationType",
                table: "LKTeacherLevels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QualificationType",
                table: "LKAdministrativePositions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "LKTeacherLevelId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "LKAdministrativePositionId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonalSkills",
                table: "JobAdvertisements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalSkills",
                table: "JobAdvertisements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobAdvertisementGrades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertisementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementGrades_GradeId",
                table: "JobAdvertisementGrades",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_JobAdvertisementGrades_JobAdvertisementId",
                table: "JobAdvertisementGrades",
                column: "JobAdvertisementId");
        }
    }
}

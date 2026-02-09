using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixApplicationsJobAdvertisement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropTable(
                name: "TeacherApplicationJobs");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationsJobAdvertisements_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "ExperienceYears",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "TransferDuration",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "WorksInAnotherSchool",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.RenameColumn(
                name: "WorkShedule",
                table: "ApplicationsJobAdvertisements",
                newName: "NoticePeriod");

            migrationBuilder.RenameColumn(
                name: "MeetingLink",
                table: "ApplicationsJobAdvertisements",
                newName: "Note");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicationStatus",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NoticePeriodDate",
                table: "ApplicationsJobAdvertisements",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoticePeriodDate",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.RenameColumn(
                name: "NoticePeriod",
                table: "ApplicationsJobAdvertisements",
                newName: "WorkShedule");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "ApplicationsJobAdvertisements",
                newName: "MeetingLink");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicationStatus",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ExperienceYears",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferDuration",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WorksInAnotherSchool",
                table: "ApplicationsJobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TeacherApplicationJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertismentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NoticePeriod = table.Column<int>(type: "int", nullable: false),
                    NoticePeriodDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResumeFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    UseProfileResume = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherApplicationJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherApplicationJobs_JobAdvertisements_JobAdvertismentId",
                        column: x => x.JobAdvertismentId,
                        principalTable: "JobAdvertisements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherApplicationJobs_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsJobAdvertisements_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplicationJobs_JobAdvertismentId",
                table: "TeacherApplicationJobs",
                column: "JobAdvertismentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplicationJobs_TeacherId_JobAdvertismentId",
                table: "TeacherApplicationJobs",
                columns: new[] { "TeacherId", "JobAdvertismentId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateTeacherApplicationJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeacherApplicationJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobAdvertismentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoticePeriod = table.Column<int>(type: "int", nullable: false),
                    NoticePeriodDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UseProfileResume = table.Column<bool>(type: "bit", nullable: false),
                    ResumeFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                name: "IX_TeacherApplicationJobs_JobAdvertismentId",
                table: "TeacherApplicationJobs",
                column: "JobAdvertismentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplicationJobs_TeacherId_JobAdvertismentId",
                table: "TeacherApplicationJobs",
                columns: new[] { "TeacherId", "JobAdvertismentId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeacherApplicationJobs");
        }
    }
}

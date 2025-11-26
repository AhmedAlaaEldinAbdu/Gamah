using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ApplicationsJobAdvertisement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "ResumeFile",
                table: "ApplicationsJobAdvertisements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferDuration",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseProfileResume",
                table: "ApplicationsJobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WorkShedule",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "WorksInAnotherSchool",
                table: "ApplicationsJobAdvertisements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsJobAdvertisements_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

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
                name: "ResumeFile",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "TransferDuration",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "UseProfileResume",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "WorkShedule",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "WorksInAnotherSchool",
                table: "ApplicationsJobAdvertisements");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRelationsWithStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicCalendars_LKSchoolStages_LKSchoolStageId",
                table: "AcademicCalendars");

            migrationBuilder.DropForeignKey(
                name: "FK_Preparations_LKSchoolStages_LKSchoolStageId",
                table: "Preparations");

            migrationBuilder.DropForeignKey(
                name: "FK_SchoolTasks_LKSchoolStages_LKSchoolStageId",
                table: "SchoolTasks");

            migrationBuilder.DropIndex(
                name: "IX_SchoolTasks_LKSchoolStageId",
                table: "SchoolTasks");

            migrationBuilder.DropIndex(
                name: "IX_Preparations_LKSchoolStageId",
                table: "Preparations");

            migrationBuilder.DropIndex(
                name: "IX_AcademicCalendars_LKSchoolStageId",
                table: "AcademicCalendars");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "SchoolTasks");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "Preparations");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "AcademicCalendars");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "SchoolTasks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "Preparations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "AcademicCalendars",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolTasks_LKSchoolStageId",
                table: "SchoolTasks",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_Preparations_LKSchoolStageId",
                table: "Preparations",
                column: "LKSchoolStageId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicCalendars_LKSchoolStageId",
                table: "AcademicCalendars",
                column: "LKSchoolStageId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicCalendars_LKSchoolStages_LKSchoolStageId",
                table: "AcademicCalendars",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Preparations_LKSchoolStages_LKSchoolStageId",
                table: "Preparations",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolTasks_LKSchoolStages_LKSchoolStageId",
                table: "SchoolTasks",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

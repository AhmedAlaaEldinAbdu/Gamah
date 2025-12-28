using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditLessonGrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_LKSchoolStages_LKSchoolStageId",
                table: "Lessons");

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "Lessons",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_GradeId",
                table: "Lessons",
                column: "GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Grades_GradeId",
                table: "Lessons",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_LKSchoolStages_LKSchoolStageId",
                table: "Lessons",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Grades_GradeId",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_LKSchoolStages_LKSchoolStageId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_GradeId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Lessons");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_LKSchoolStages_LKSchoolStageId",
                table: "Lessons",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}

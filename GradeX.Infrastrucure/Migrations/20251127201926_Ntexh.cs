using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Ntexh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_Grades_GradeId1",
                table: "TeacherAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_Teachers_TeacherId1",
                table: "TeacherAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherAssignments_GradeId1",
                table: "TeacherAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherAssignments_TeacherId1",
                table: "TeacherAssignments");

            migrationBuilder.DropColumn(
                name: "GradeId1",
                table: "TeacherAssignments");

            migrationBuilder.DropColumn(
                name: "TeacherId1",
                table: "TeacherAssignments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GradeId1",
                table: "TeacherAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId1",
                table: "TeacherAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAssignments_GradeId1",
                table: "TeacherAssignments",
                column: "GradeId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAssignments_TeacherId1",
                table: "TeacherAssignments",
                column: "TeacherId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_Grades_GradeId1",
                table: "TeacherAssignments",
                column: "GradeId1",
                principalTable: "Grades",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_Teachers_TeacherId1",
                table: "TeacherAssignments",
                column: "TeacherId1",
                principalTable: "Teachers",
                principalColumn: "Id");
        }
    }
}

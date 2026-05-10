using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Student_Relation_Casced : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyReportStudents_DailyReports_DailyReportId",
                table: "DailyReportStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyReportStudents_Students_StudentId",
                table: "DailyReportStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageStudents_Students_StudentId",
                table: "MessageStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_NoteStudents_Students_StudentId",
                table: "NoteStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentInterviews_Students_StudentId",
                table: "StudentInterviews");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskStudents_Students_StudentId",
                table: "TaskStudents");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_StudentId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Invoices");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReportStudents_DailyReports_DailyReportId",
                table: "DailyReportStudents",
                column: "DailyReportId",
                principalTable: "DailyReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReportStudents_Students_StudentId",
                table: "DailyReportStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageStudents_Students_StudentId",
                table: "MessageStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NoteStudents_Students_StudentId",
                table: "NoteStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentInterviews_Students_StudentId",
                table: "StudentInterviews",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskStudents_Students_StudentId",
                table: "TaskStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyReportStudents_DailyReports_DailyReportId",
                table: "DailyReportStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyReportStudents_Students_StudentId",
                table: "DailyReportStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageStudents_Students_StudentId",
                table: "MessageStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_NoteStudents_Students_StudentId",
                table: "NoteStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentInterviews_Students_StudentId",
                table: "StudentInterviews");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskStudents_Students_StudentId",
                table: "TaskStudents");

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                table: "Invoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_StudentId",
                table: "Invoices",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReportStudents_DailyReports_DailyReportId",
                table: "DailyReportStudents",
                column: "DailyReportId",
                principalTable: "DailyReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReportStudents_Students_StudentId",
                table: "DailyReportStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Students_StudentId",
                table: "Invoices",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageStudents_Students_StudentId",
                table: "MessageStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NoteStudents_Students_StudentId",
                table: "NoteStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentInterviews_Students_StudentId",
                table: "StudentInterviews",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskStudents_Students_StudentId",
                table: "TaskStudents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

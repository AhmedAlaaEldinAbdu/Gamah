using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CodeSchoolCity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicsystemSubSystems_AcademicSubSystems_AcademicSubSystemId",
                table: "AcademicsystemSubSystems");

            migrationBuilder.DropForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId",
                table: "Grades");

            migrationBuilder.DropForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId1",
                table: "Grades");

            migrationBuilder.DropIndex(
                name: "IX_Grades_AcademicSubSystemId1",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "AcademicSubSystemId1",
                table: "Grades");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "SchoolBranches",
                type: "decimal(9,6)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "SchoolBranches",
                type: "decimal(9,6)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)");

            migrationBuilder.AddColumn<string>(
                name: "CodeSchoolCity",
                table: "SchoolBranches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicsystemSubSystems_AcademicSubSystems_AcademicSubSystemId",
                table: "AcademicsystemSubSystems",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId",
                table: "Grades",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicsystemSubSystems_AcademicSubSystems_AcademicSubSystemId",
                table: "AcademicsystemSubSystems");

            migrationBuilder.DropForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "CodeSchoolCity",
                table: "SchoolBranches");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "SchoolBranches",
                type: "decimal(9,6)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "SchoolBranches",
                type: "decimal(9,6)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,6)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicSubSystemId1",
                table: "Grades",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grades_AcademicSubSystemId1",
                table: "Grades",
                column: "AcademicSubSystemId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicsystemSubSystems_AcademicSubSystems_AcademicSubSystemId",
                table: "AcademicsystemSubSystems",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId",
                table: "Grades",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_AcademicSubSystems_AcademicSubSystemId1",
                table: "Grades",
                column: "AcademicSubSystemId1",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id");
        }
    }
}

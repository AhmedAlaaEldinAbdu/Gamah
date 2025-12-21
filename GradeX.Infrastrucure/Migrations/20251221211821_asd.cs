using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class asd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "TeacherAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAssignments_SchoolBranchesId",
                table: "TeacherAssignments",
                column: "SchoolBranchesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAssignments_SchoolBranches_SchoolBranchesId",
                table: "TeacherAssignments",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAssignments_SchoolBranches_SchoolBranchesId",
                table: "TeacherAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherAssignments_SchoolBranchesId",
                table: "TeacherAssignments");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "TeacherAssignments");
        }
    }
}

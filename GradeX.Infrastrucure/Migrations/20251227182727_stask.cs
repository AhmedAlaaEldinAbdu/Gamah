using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class stask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "SchoolTasks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SchoolTasks_SchoolBranchesId",
                table: "SchoolTasks",
                column: "SchoolBranchesId");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolTasks_SchoolBranches_SchoolBranchesId",
                table: "SchoolTasks",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolTasks_SchoolBranches_SchoolBranchesId",
                table: "SchoolTasks");

            migrationBuilder.DropIndex(
                name: "IX_SchoolTasks_SchoolBranchesId",
                table: "SchoolTasks");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "SchoolTasks");
        }
    }
}

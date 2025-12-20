using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSchoolBranchesIdColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBranchesId",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_SchoolBranchesId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "Teachers");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers",
                column: "SchoolBrancheId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers");

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "Teachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_SchoolBranchesId",
                table: "Teachers",
                column: "SchoolBranchesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBrancheId",
                table: "Teachers",
                column: "SchoolBrancheId",
                principalTable: "SchoolBranches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_SchoolBranches_SchoolBranchesId",
                table: "Teachers",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id");
        }
    }
}

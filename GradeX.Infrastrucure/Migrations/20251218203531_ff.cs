using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplicationOffers_OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "StudentApplicationOffers");

            migrationBuilder.AddColumn<Guid>(
                name: "GradeId1",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SchoolBranchesId",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId1",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TuitionFeesId1",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_GradeId1",
                table: "StudentApplications",
                column: "GradeId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_SchoolBranchesId",
                table: "StudentApplications",
                column: "SchoolBranchesId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_StudentId1",
                table: "StudentApplications",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_TuitionFeesId1",
                table: "StudentApplications",
                column: "TuitionFeesId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_Grades_GradeId1",
                table: "StudentApplications",
                column: "GradeId1",
                principalTable: "Grades",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_SchoolBranches_SchoolBranchesId",
                table: "StudentApplications",
                column: "SchoolBranchesId",
                principalTable: "SchoolBranches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_Students_StudentId1",
                table: "StudentApplications",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_TuitionFees_TuitionFeesId1",
                table: "StudentApplications",
                column: "TuitionFeesId1",
                principalTable: "TuitionFees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_Grades_GradeId1",
                table: "StudentApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_SchoolBranches_SchoolBranchesId",
                table: "StudentApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_Students_StudentId1",
                table: "StudentApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_TuitionFees_TuitionFeesId1",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_GradeId1",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_SchoolBranchesId",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_StudentId1",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_TuitionFeesId1",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "GradeId1",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "SchoolBranchesId",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "TuitionFeesId1",
                table: "StudentApplications");

            migrationBuilder.AddColumn<Guid>(
                name: "OfferId1",
                table: "StudentApplicationOffers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplicationOffers_OfferId1",
                table: "StudentApplicationOffers",
                column: "OfferId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplicationOffers_Offers_OfferId1",
                table: "StudentApplicationOffers",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");
        }
    }
}

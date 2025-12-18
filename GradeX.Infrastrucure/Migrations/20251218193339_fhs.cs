using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fhs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InstallmentPlanId",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstallmentPlanId1",
                table: "StudentApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_InstallmentPlanId",
                table: "StudentApplications",
                column: "InstallmentPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_InstallmentPlanId1",
                table: "StudentApplications",
                column: "InstallmentPlanId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_InstallmentPlans_InstallmentPlanId",
                table: "StudentApplications",
                column: "InstallmentPlanId",
                principalTable: "InstallmentPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentApplications_InstallmentPlans_InstallmentPlanId1",
                table: "StudentApplications",
                column: "InstallmentPlanId1",
                principalTable: "InstallmentPlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_InstallmentPlans_InstallmentPlanId",
                table: "StudentApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentApplications_InstallmentPlans_InstallmentPlanId1",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_InstallmentPlanId",
                table: "StudentApplications");

            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_InstallmentPlanId1",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "InstallmentPlanId",
                table: "StudentApplications");

            migrationBuilder.DropColumn(
                name: "InstallmentPlanId1",
                table: "StudentApplications");
        }
    }
}

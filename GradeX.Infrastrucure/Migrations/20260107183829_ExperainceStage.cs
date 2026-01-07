using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExperainceStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExperainceStages_Experainces_ExperainceId1",
                table: "ExperainceStages");

            migrationBuilder.DropForeignKey(
                name: "FK_ExperainceStages_LKSchoolStages_LKSchoolStageId1",
                table: "ExperainceStages");

            migrationBuilder.DropIndex(
                name: "IX_ExperainceStages_ExperainceId1",
                table: "ExperainceStages");

            migrationBuilder.DropIndex(
                name: "IX_ExperainceStages_LKSchoolStageId1",
                table: "ExperainceStages");

            migrationBuilder.DropColumn(
                name: "ExperainceId1",
                table: "ExperainceStages");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId1",
                table: "ExperainceStages");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ExperainceId1",
                table: "ExperainceStages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId1",
                table: "ExperainceStages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_ExperainceId1",
                table: "ExperainceStages",
                column: "ExperainceId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExperainceStages_LKSchoolStageId1",
                table: "ExperainceStages",
                column: "LKSchoolStageId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ExperainceStages_Experainces_ExperainceId1",
                table: "ExperainceStages",
                column: "ExperainceId1",
                principalTable: "Experainces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExperainceStages_LKSchoolStages_LKSchoolStageId1",
                table: "ExperainceStages",
                column: "LKSchoolStageId1",
                principalTable: "LKSchoolStages",
                principalColumn: "Id");
        }
    }
}

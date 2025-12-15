using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTuitionFees_LKSchoolStage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TuitionFees_LKSchoolStages_LKSchoolStageId",
                table: "TuitionFees");

            migrationBuilder.DropIndex(
                name: "IX_TuitionFees_LKSchoolStageId",
                table: "TuitionFees");

            migrationBuilder.DropColumn(
                name: "LKSchoolStageId",
                table: "TuitionFees");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LKSchoolStageId",
                table: "TuitionFees",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TuitionFees_LKSchoolStageId",
                table: "TuitionFees",
                column: "LKSchoolStageId");

            migrationBuilder.AddForeignKey(
                name: "FK_TuitionFees_LKSchoolStages_LKSchoolStageId",
                table: "TuitionFees",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}

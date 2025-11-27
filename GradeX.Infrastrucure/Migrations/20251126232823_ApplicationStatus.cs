using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ApplicationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.AlterColumn<Guid>(
                name: "LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationStatus",
                table: "ApplicationsJobAdvertisements",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.DropColumn(
                name: "ApplicationStatus",
                table: "ApplicationsJobAdvertisements");

            migrationBuilder.AlterColumn<Guid>(
                name: "LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationsJobAdvertisements_LKSchoolStages_LKSchoolStageId",
                table: "ApplicationsJobAdvertisements",
                column: "LKSchoolStageId",
                principalTable: "LKSchoolStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

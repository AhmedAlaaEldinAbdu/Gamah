using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTechnicalAppSkill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_TechnicalApps_TechnicalAppId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_TechnicalSkills_TechnicalSkillId",
                table: "Teachers");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalSkills_Teachers_TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropIndex(
                name: "IX_TechnicalSkills_TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_TechnicalAppId",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_TechnicalSkillId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "TechnicalSkills");

            migrationBuilder.DropColumn(
                name: "TechnicalAppId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "TechnicalSkillId",
                table: "Teachers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TeacherId",
                table: "TechnicalSkills",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TechnicalAppId",
                table: "Teachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TechnicalSkillId",
                table: "Teachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalSkills_TeacherId",
                table: "TechnicalSkills",
                column: "TeacherId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_TechnicalAppId",
                table: "Teachers",
                column: "TechnicalAppId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_TechnicalSkillId",
                table: "Teachers",
                column: "TechnicalSkillId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_TechnicalApps_TechnicalAppId",
                table: "Teachers",
                column: "TechnicalAppId",
                principalTable: "TechnicalApps",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_TechnicalSkills_TechnicalSkillId",
                table: "Teachers",
                column: "TechnicalSkillId",
                principalTable: "TechnicalSkills",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalSkills_Teachers_TeacherId",
                table: "TechnicalSkills",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

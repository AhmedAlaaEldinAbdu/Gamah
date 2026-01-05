using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixmetral : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "MaterialId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicSubSystemId",
                table: "Experainces",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Experainces_AcademicSubSystemId",
                table: "Experainces",
                column: "AcademicSubSystemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Experainces_AcademicSubSystems_AcademicSubSystemId",
                table: "Experainces",
                column: "AcademicSubSystemId",
                principalTable: "AcademicSubSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Experainces_AcademicSubSystems_AcademicSubSystemId",
                table: "Experainces");

            migrationBuilder.DropIndex(
                name: "IX_Experainces_AcademicSubSystemId",
                table: "Experainces");

            migrationBuilder.DropColumn(
                name: "AcademicSubSystemId",
                table: "Experainces");

            migrationBuilder.AlterColumn<Guid>(
                name: "MaterialId",
                table: "JobAdvertisements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}

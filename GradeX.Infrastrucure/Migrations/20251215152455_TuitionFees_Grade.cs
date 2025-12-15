using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradeX.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TuitionFees_Grade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GradeId",
                table: "TuitionFees",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TuitionFees_GradeId",
                table: "TuitionFees",
                column: "GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TuitionFees_Grades_GradeId",
                table: "TuitionFees",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TuitionFees_Grades_GradeId",
                table: "TuitionFees");

            migrationBuilder.DropIndex(
                name: "IX_TuitionFees_GradeId",
                table: "TuitionFees");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "TuitionFees");
        }
    }
}
